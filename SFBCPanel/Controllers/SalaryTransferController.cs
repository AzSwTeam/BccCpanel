using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json.Linq;
using SFBCPanel.Context;
using SFBCPanel.Helper;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml;



namespace SFBCPanel.Controllers
{
    public class SalaryTransferController : Controller
    {
        DataSource ds = new DataSource();
        // GET: SalaryTransfer
        public static int countrow = 0, secccount = 0;
        public static double totalamount = 0.0;
        DataSource data = new DataSource();
        Connecttocore obj = new Connecttocore();
        //
        // GET: /SalaryTransfer/
        public ActionResult SalaryTransfer()
        {
            //ModelState.Clear();
            //if (Session["username"] == null)
            //{
            //    return RedirectToAction("Login", "Login");
            //}
            //if (Session["ResetPassword"] == null)
            //{
            //    return RedirectToAction("Login", "Login");
            //}
            //if (Session["ResetPassword"].ToString() != "F")
            //{
            //    return RedirectToAction("ResetPassword", "FirstLogin");
            //}

            
            countrow = 0; secccount = 0;
            totalamount = 0.0;
           // string user_id = Session["UserID"].ToString();
           // model.AccountNo = dataObj.populateAccounts(user_id);
            
            //List<SelectListItem> AccountList = new List<SelectListItem>();

            //if (CultureHelper.IsRighToLeft())
            //{
            //    foreach (var item in pcontent)
            //    {
            //        var AccountNumber = Convert.ToInt32(item.AccountNo.Substring(13));
            //        var AccountType = "accounttype";
            //        var BranchName = "branch";

            //        AccountList.Add(new SelectListItem
            //        {
            //            Text = BranchName + " - " + AccountType + " - " + AccountNumber,
            //            Value = item.AccountNo.ToString()
            //        });
            //    }
            //}
            //else
            //{
            //    foreach (var item in pcontent)
            //    {
            //        var AccountNumber = Convert.ToInt32(item.AccountNo.Substring(13));
            //        var AccountType = data.getaccounttype(item.AccountNo.ToString().Substring(5, 5));
            //        var BranchName = data.getbranchnameenglish(item.AccountNo.ToString().Substring(2, 3));

            //        AccountList.Add(new SelectListItem
            //        {
            //            Text = BranchName + " - " + AccountType + " - " + AccountNumber,
            //            Value = item.AccountNo.ToString()
            //        });
            //    }
            //}


            //ViewBag.clientList = AccountList;
            ViewBag.showData = false;
            SalaryTransferViewModel model = new SalaryTransferViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult SalaryTransfer(SalaryTransferViewModel model)
        {
            List<SalaryTransferViewModel> accas = new List<SalaryTransferViewModel>();

            string user_id = Session["UserID"].ToString();
            //model.AccountNo = dataObj.populateAccounts(user_id);
            //List<AccountStatementViewModel> pcontent = new List<AccountStatementViewModel>();
            //{
            //    pcontent = data.DropStatementClient(user_id);
            //};
            //List<SelectListItem> AccountList = new List<SelectListItem>();
            //foreach (var item in pcontent)
            //{
            //    var AccountNumber = Convert.ToInt32(item.AccountNo.Substring(13));
            //    var AccountType = data.getaccounttype(item.AccountNo.ToString().Substring(5, 5));
            //    var BranchName = data.getbranchnameenglish(item.AccountNo.ToString().Substring(2, 3));

            //    AccountList.Add(new SelectListItem
            //    {
            //        Text = BranchName + " - " + AccountType + " - " + AccountNumber,
            //        Value = item.AccountNo.ToString()
            //    });
            //}

            //ViewBag.clientList = AccountList;
            if (ModelState.IsValid)
            {
                ViewBag.showData = true;

                //model.AccountNumber = Request["Clients"];
                string fileName = Request.Files["file"].FileName;
                Session["excelFileName"] = fileName;
                if (!fileName.Equals(""))
                {
                    DataSet ds = new DataSet();
                    if (Request.Files["file"].ContentLength > 0)
                    {
                        string fileExtension =
                            System.IO.Path.GetExtension(Request.Files["file"].FileName);

                        if (fileExtension == ".xls" || fileExtension == ".xlsx")
                        {

                            string fileLocation = Server.MapPath("~/Content/") + Request.Files["file"].FileName;
                            if (System.IO.File.Exists(fileLocation))
                            {
                                ModelState.AddModelError("", "File Already Uploaded");
                                //System.IO.File.Delete(fileLocation);

                            }
                            else
                            {
                                Request.Files["file"].SaveAs(fileLocation);
                                string excelConnectionString = string.Empty;
                                excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                                                        fileLocation +
                                                        ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                                //connection String for xls file format.
                                if (fileExtension == ".xls")
                                {
                                    excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                                                            fileLocation +
                                                            ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                                }
                                //connection String for xlsx file format.
                                else if (fileExtension == ".xlsx")
                                {
                                    excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                                                            fileLocation +
                                                            ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                                }
                                //Create Connection to Excel work book and add oledb namespace
                                //data.insertfilesalary(user_id, fileName);
                                OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                                excelConnection.Open();
                                DataTable dt = new DataTable();

                                dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                if (dt == null)
                                {
                                    return null;
                                }

                                String[] excelSheets = new String[dt.Rows.Count];
                                int t = 0;
                                //excel data saves in temp file here.
                                foreach (DataRow row in dt.Rows)
                                {
                                    excelSheets[t] = row["TABLE_NAME"].ToString();
                                    t++;
                                }
                                OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);


                                string query = string.Format("Select * from [{0}]", excelSheets[0]);
                                using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                                {
                                    dataAdapter.Fill(ds);
                                }
                            }

                        }
                        else
                        {
                            ModelState.AddModelError("", "Please Choose An Excel File");
                            ModelState.AddModelError("", "Please Choose An Excel File");
                            ViewBag.showData = false;
                            return View();
                        }


                        if (fileExtension.ToString().ToLower().Equals(".xml"))
                        {
                            string fileLocation = Server.MapPath("~/Content/") + Request.Files["FileUpload"].FileName;
                            if (System.IO.File.Exists(fileLocation))
                            {
                                System.IO.File.Delete(fileLocation);
                            }

                            Request.Files["FileUpload"].SaveAs(fileLocation);
                            XmlTextReader xmlreader = new XmlTextReader(fileLocation);
                             //DataSet ds = new DataSet();
                            ds.ReadXml(xmlreader);
                            xmlreader.Close();
                        }


                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                //string conn = ConfigurationManager.ConnectionStrings["dbconnection"].ConnectionString;
                                string conn = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                                //SqlConnection con = new SqlConnection(conn);
                                OracleConnection con = new OracleConnection(conn);
                               // string query = "Insert into agent_schedule( id,agent_id,SCHEDULE_DATE) Values( schedule_id_seq.nextval,'" + ds.Tables[0].Rows[i][0].ToString() + "','" + ds.Tables[0].Rows[i][1].ToString() +"')";
                               // string query = "INSERT INTO agent_schedule (ID,CREATE_BY,CREATION_DATE,SCHEDULE_DATE,STATUS,AGENT_ID) VALUES(schedule_id_seq.nextval, 'admin', SYSDATE, '" + ds.Tables[0].Rows[i][0].ToString() + "', 0, '" + ds.Tables[0].Rows[i][0].ToString() + "')";
                                string  query = "insert into agent(id,agent_code,username, mobile, agent_type,delegator_name,group_id, status) values(agent_id_seq.nextval,'" + ds.Tables[0].Rows[i][0].ToString() + "','" + ds.Tables[0].Rows[i][1].ToString() + "' ,'" + ds.Tables[0].Rows[i][2].ToString() + "','Corporate','" + ds.Tables[0].Rows[i][3].ToString() + "',0,2) ";
                                //string query = "insert into agent(id,agent_code, username,mobile, agent_type,group_id, status) values(agent_id_seq.nextval,'" + ds.Tables[0].Rows[i][0].ToString() + "', '" + ds.Tables[0].Rows[i][1].ToString() + "','" + ds.Tables[0].Rows[i][2].ToString() + "','" + Commercial register + "',0,2) ";

                                con.Open();
                                //SqlCommand cmd = new SqlCommand(query, con);
                                OracleCommand cmd = new OracleCommand(query, con);
                                //cmd.ExecuteNonQuery();
                                con.Close();
                                countrow = countrow + 1;

                                int resp = -1;
                                String agentcode = ds.Tables[0].Rows[i][0].ToString();
                                String agentname = ds.Tables[0].Rows[i][1].ToString();
                                String phone = ds.Tables[0].Rows[i][2].ToString();
                                String delegatorname = ds.Tables[0].Rows[i][3].ToString();
                                //String ACC_TYPE = ds.Tables[0].Rows[i][2].ToString();
                                //String ACC_number = ds.Tables[0].Rows[i][3].ToString(); //Remeber to validate currency and acttype and branch...
                                //String Amount = ds.Tables[0].Rows[i][4].ToString();
                                //String Direction = "cr";//ds.Tables[0].Rows[i][5].ToString();
                                //String status = "N";//ds.Tables[0].Rows[i][9].ToString();
                                //String Narration = ds.Tables[0].Rows[i][5].ToString();
                                //String Currency = "736";//ds.Tables[0].Rows[i][16].ToString();
                                //totalamount = totalamount + Convert.ToDouble(Amount);
                                ///*resp= data.insertNileBankfilesalaryitems(user_id, fileName, ACC, Amount, model.AccountNumber);*/
                                //if (!status.Equals("N"))
                                //{
                                //    ModelState.AddModelError("", "Invalid File, please check the status column");
                                //    ViewBag.showData = false;
                                //    return View();
                                //}

                                //if (Currency.Length > 3)
                                //{
                                //    ModelState.AddModelError("", "Invalid File, please check the Currency column");
                                //    ViewBag.showData = false;
                                //    return View();
                                //}
                                //if (branch.IsNullOrEmpty() || branch.Length < 2)
                                //if (branch.Length < 2)
                                //{
                                //    ModelState.AddModelError("", "Invalid File, please check the Branch column");
                                //    ViewBag.showData = false;
                                //    return View();
                                //}




                                /////
                                //string Date = DateTime.Parse(date).ToString();
                                //string[] readydate = date.Split(' ');

                               // resp =  data.insertAgentScheduleitems( agentcode, agentname,phone,delegatorname);

                                if (resp == 1)
                                {
                                    secccount = secccount + 1;

                                }

                            }
                            //data.updatefilesalaryitems(user_id, fileName, countrow, totalamount, model.AccountNumber);
                        }

                    }
                    else
                    {
                        ModelState.AddModelError("", "Error While processing File");
                        return View();
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Error While processing File");
                    ViewBag.showData = false;
                    return View();
                }
            }
            else
            {
                ModelState.AddModelError("", "Please Check Your choise");
                return View();

            }
            totalamount = data.TotalAmount();
            ViewBag.TotalAmount = totalamount;
            ViewBag.CountRows = countrow;
            ViewBag.SuccessfulCount = secccount;
            return View();
        }

        public ActionResult DoSalaryTransfer(SalaryTransferViewModel model)  //SalaryTransferViewModel
        {

            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }

            

            if (Session["username"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            string user_id = Session["UserID"].ToString();
            string fileName = Session["excelFileName"].ToString();
            List<SalaryTransferViewModel> accas = new List<SalaryTransferViewModel>();
            //accas = data.GetAllAgentSchedule();
            accas = data.GetAllAgentFile();
            Session["salarylist"] = accas;


            //get file ID
            //String FileID = data.getSalaryFileID(user_id, fileName);

            //ViewBag.FileID = FileID;


            return View(accas);
        }

        public ActionResult Deactivate(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean records = ds.update_Agent_D(id);
            if (records.Equals(true))
            {

                String message = "Agent Schedule Deactiveted Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("DoSalaryTransfer", "SalaryTransfer");
            }
            else
            {
                ModelState.AddModelError("", "Can not Deactivate user");
                return View("DoSalaryTransfer");
            }
            // return View("Index");
        }

        public ActionResult Activate(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean records = ds.update_Agent_A(id);
            if (records.Equals(true))
            {
               
                String message = "Agent Schedule Activeted Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("DoSalaryTransfer", "SalaryTransfer");
            }
            else
            {
                ModelState.AddModelError("", "Can not Activate user");
                return View("DoSalaryTransfer");
            }
            // return View("Index");
        }

        public ActionResult Delete(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean records = ds.update_Agent_DD(id);
            if (records.Equals(true))
            {

                String message = "Agent Schedule Deleted Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("DoSalaryTransfer", "SalaryTransfer");
            }
            else
            {
                ModelState.AddModelError("", "Can not Deleted user");
                return View("DoSalaryTransfer");
            }
            // return View("Index");
        }

        public ActionResult MultiTransfer(SalaryTransferViewModel model)
        {
            if (Session["username"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            string user_id = Session["UserID"].ToString();
            string tel = Session["UserTel"].ToString();
            string fileName = Session["excelFileName"].ToString();
            List<SalaryTransferViewModel> accas = new List<SalaryTransferViewModel>();
            accas = (List<SalaryTransferViewModel>)Session["salarylist"];

            String actto = "", actfrom = "", amount = "";
            foreach (var item in accas)
            {
                actto = actto + "-" + item.salary_account_no;
                amount = amount + "-" + item.salary_amount;
                actfrom = item.salary_comp_act;
            }

            List<SalaryTransferViewModel> successfulTrans = new List<SalaryTransferViewModel>();
            try
            { 
                string res = obj.DomultiAccountTransfer(user_id, tel, actfrom, actto.Substring(1), amount.Substring(1), model.salary_file_name);
                JObject jobj = new JObject();
                jobj = JObject.Parse(res);
                dynamic result = jobj;


                var errorCode = result.errorcode;
                var errormsg = result.errormsg;
                var tranRes = result.status;

                string[] separators = { "-" };
                string value = tranRes;
                string[] acc = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);


                for (var i = 0; i < acc.Length; i++)
                {
                    String act, status;
                    act = acc[i];

                    status = acc[i + 1];
                    successfulTrans.Add(
                        new SalaryTransferViewModel
                        {
                            successfulAccount = act,
                            successfulStatus = status

                        });
                    data.updatesalaryFile(user_id, fileName, act, status);
                    i = i + 1;
                }

                //insert into TranLog
                string req = actfrom + actto.Substring(1) + amount.Substring(1);
                data.InsertTranLog(user_id, "SalaryTransfer", req, res, errormsg.ToString(), tranRes.ToString(), amount.Substring(1), "N/A");



                if (tranRes != null)
                {
                    ModelState.AddModelError("", tranRes.ToString());
                }


            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                ModelState.AddModelError("", "Sorry, Connectivity issues.. Please try again later");
                //insert into TranLog
                string req = actfrom + actto.Substring(1) + amount.Substring(1);
                data.InsertTranLog(user_id, "SalaryTransfer", req, "", "failed", "", amount.Substring(1), "N/A");
            }

            return View(successfulTrans);
        }

        public FilePathResult SalaryTemplate(String FileName)
        {
            return new FilePathResult(String.Format(@"~\template\{0}", FileName + ".xls"), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        public ActionResult DownlaodTemplate(string filename)
        {
            if (Path.GetExtension(filename) == ".xls" || Path.GetExtension(filename) == ".xlsx")
            {
                string fullPath = Path.Combine(Server.MapPath("~/template/"), filename);
                //                return File(fullPath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return File(fullPath, "application/vnd.ms-excel");
            }
            else
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.Forbidden);
            }
        }





        public FileResult CreatePdf()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("AgentReport" + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(4);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_To_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 20, 20, 35, 20};  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top


            List<SalaryTransferViewModel> agentreport = new List<SalaryTransferViewModel>();
            agentreport = (List<SalaryTransferViewModel>)Session["salarylist"];

            DateTime dTime = DateTime.Now;
            //string UserName = Session["name"].ToString();
            //string AccNo = Session["AccNo"].ToString();
            //string fromDate = Session["fromDate"].ToString();
            //string toDate = Session["toDate"].ToString();
            //string AccountNumber = AccNo.Substring(13);
            //string AccountType = data.getaccounttype(AccNo.ToString().Substring(5, 5));
            //string BranchName = data.getbranchnameenglish(AccNo.ToString().Substring(2, 3));
            //string currency = data.GetCurrencyName(AccNo.Substring(10, 3));
            //String oDate = DateTime.ParseExact(fromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy");

            //paragraphs
            Paragraph Title = new Paragraph("BCC -  Berber Cement  Cpanel",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            Paragraph Title2 = new Paragraph("Agents Schedule Report For All Agents",
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            /*Paragraph From = new Paragraph("Statement of Account From  : " + DateTime.ParseExact(fromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy") + " To " + DateTime.ParseExact(toDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/
            Chunk c = new Chunk("Total of Customers Registered : total",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Empty = new Paragraph("Empty",
            new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);

            /*Paragraph AccountNo = new Paragraph("Account No : " + AccountNumber,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /* Paragraph Currency = new Paragraph("Currency : " + currency,
                 new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /*Paragraph customerName = new Paragraph("User Name:" + UserName,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            //Adding Cells
            Paragraph empty = new Paragraph("\n",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {
                Colspan = 4,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,

                BackgroundColor = new BaseColor(67, 160, 106),
                // BackgroundColor = new BaseColor(255, 255, 255),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            {
                Colspan = 4,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                // BackgroundColor = new BaseColor(255, 255, 255),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            {
                Colspan = 2,
                PaddingRight = 10,
                Border = 0,
                PaddingBottom = 10,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_LEFT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            {
                Colspan = 2,
                PaddingLeft = 10,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 10,
                PaddingTop = 5,

                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_RIGHT
            });


            tableLayout.AddCell(new PdfPCell(new Phrase(empty))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                PaddingTop = 15,
                HorizontalAlignment = Element.ALIGN_LEFT
            });




            //List<userlist> userlist = ds.GetAllusers();


            //tableLayout.AddCell(new PdfPCell(new Phrase("Users Report", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0)))) { Colspan = 12, Border = 0, PaddingBottom = 5, HorizontalAlignment = Element.ALIGN_CENTER });


            ////Add header
            AddCellToHeader(tableLayout, "ID");
            AddCellToHeader(tableLayout, "Agent ID");
            AddCellToHeader(tableLayout, "Schedule Date");
            //AddCellToHeader(tableLayout, "Bank");
            //AddCellToHeader(tableLayout, "Amount");
            AddCellToHeader(tableLayout, "Status");


            ////Add body




            foreach (var user in agentreport)
            {

                AddCellToBody(tableLayout, user.id.ToString());
                AddCellToBody(tableLayout, user.agent_id);
                AddCellToBody(tableLayout, user.date);
                //AddCellToBody(tableLayout, user.bank);
                //AddCellToBody(tableLayout, user.amount);
                AddCellToBody(tableLayout, user.status);

            }

            return tableLayout;
        }

        private static void AddCellToHeader(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(67, 184, 120) });
        }

        // Method to add single cell to the body
        private static void AddCellToBody(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255) });
        }
    }
}