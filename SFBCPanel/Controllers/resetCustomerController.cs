using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json.Linq;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Cpanel.Controllers
{
    public class resetCustomerController : Controller
    {
        DataSource ds = new DataSource();
        Connecttocore core = new Connecttocore();
        //
        // GET: /resetCustomer/
        public ActionResult ResetCust()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String userbranch = Session["user_department"].ToString();


            Agent model = new Agent();
            //model.Branches = ds.PopulateBranchs(userbranch);
            //model.AccTypes = ds.PopulateAccountTypes();
            //model.Currencies = ds.PopulateCurrencies();
            //model.catgories = ds.GetGatgories();

            Session["regmodel"] = model;
            return View(model);
        }

        [HttpPost]
        public ActionResult ResetCust(string agent_code , string name)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            resetpass restmodel = new resetpass();

            Agent model = new Agent();
            string message = "";
            try
            {
                String userbranch = Session["user_department"].ToString();





                if (ModelState.IsValid)
                {
                    custinfo infomodel = new custinfo();

                    String response;
                    // String fullaccountnumber = "22" + model.AccountNumber;
                    infomodel = ds.getagentinfo(agent_code);
                    
                    response = infomodel.lblconfirm;

                    if (response.Equals("This Agent is Already exist") && infomodel.status.ToString().Equals("1"))
                    {
                        //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode +
                        //    model.AccountNumber;
                        //String Accountnumber = "22" + model.AccountNumber;

                        //String Accountnumber = restmodel.account;
                        List<resetpass> result = new List<resetpass>();
                        result = ds.Resetpassword(agent_code);
                        foreach (var item in result)
                        {
                            if (item.lblconfirm == "Successfully")
                            {
                                restmodel.name = item.name;
                                restmodel.agent_code = item.agent_code;
                                restmodel.phone = item.phone;
                                restmodel.status = item.status;
                                restmodel.pass = item.pass;
                                Session["presetpassresult"] = restmodel;
                                return RedirectToAction("Print", "resetCustomer");
                            }
                            else
                            {
                                ModelState.AddModelError("", item.lblconfirm);
                            }
                        }


                        return View(model);
                    }

                    else
                    {
                        message = "All Fields are required ";
                        ModelState.AddModelError("", "Something is missing" + message);

                    }
                }
            }
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);

            }
            return View(model);



        }

        [HttpPost]
        public ActionResult ResetCustprocess(string agent_code)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Agent model = new Agent();

            model = new Agent();
            String userdepartment = Session["user_department"].ToString();
            model = ds.GetUserinfoData(agent_code);
           // model.name = Session["agentname"].ToString();

            return View("ResetCust", model);


        }

        public ActionResult smspassword(string password,string agentcode)
        {
            //custinfo customerinformations = ds.getagentinfo(agentcode);
            resetpass model1 = new resetpass();
            model1 = (resetpass)Session["presetpassresult"];
            
            //string msg = "Your Account temporery password is : "+password;
            string msg = "تم إعادة تعين كلمه المرور الخاص بك. ويمكنك الدخول عن طريق كلمة السر : " + password + " .";
            //string response = core.SendSMS( password,"3", customerinformations.phone);

             string response = core.SendSMS(msg, model1.phone);
           // string response = "{\"Response\":\"{\\\"success\\\":true,\\\"info\\\":\\\"unexpected_error\\\",\\\"details\\\":null}\",\"Request\":{\"flag\":\"Internetbanking\",\"Message\":\"تم إعادة تعين كلمه المرور الخاص بك. ويمكنك الدخول عن طريق كلمة السر : 68940957 .\",\"Authentication\":\"Card\",\"Channel\":\"InternetBanking\",\"lang\":1,\"uuid\":\"ba4d3c30-350f-44f7-8e84-4400430eb204\",\"Phone_No\":null}}";
            JObject jobj = new JObject();
            jobj = JObject.Parse(response);
            dynamic result = jobj;

            var errorCode = result.errorcode;
            var errormsg = result.errormsg;
            string res = result.Response;
            var res1 = result.Request;
            JObject jobj2 = new JObject();
            jobj2 = JObject.Parse(res);
            dynamic result2 = jobj2;
            // var Status = result.success;
            var Status = result2.success;

            if (Status == "true")
            {
                //string custname = customerinformations.name;
                //string customeraccount = account;
                //string usershorSthand = "23" + customeraccount.Substring(3, 3) + customeraccount.Substring(13);
                //string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                // ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Reset password sent to customer vis sms", usershorSthand + " - " + custname, DateTime.Now.ToString());

                Agent model = new Agent();
                // model = (Agent)Session["model"];
                model.UserName = Session["user_name"].ToString();
                model.RoleId = Session["user_roleid"].ToString();
                model.UserId = Session["UserId"].ToString();
                model.UserStatus = Session["user_status"].ToString();


                string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
               // ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Reset password sent to customer vis sms", customerinformations.agentcode + " - " + customerinformations.agentname, DateTime.Now.ToString());
                ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Reset password sent to customer vis sms", agentcode + " - " + model1.name, DateTime.Now.ToString());


                TempData["Success"] = true;
                ViewBag.ResponseStat = "Successful";
                ViewBag.ResponseMSG = "Password sent to customer via sms successfully";
                ViewBag.SuccessMessage = "Password sent to customer via SMS.";
                TempData["successful"] = "Password sent to customer via sms successfully";
                return RedirectToAction("ResetCust");
            }
            else
            {
                TempData["Success"] = true;
                ViewBag.ResponseStat = "Not Successful";
                ViewBag.ResponseMSG = "Faild to send password sms, please try again.";
                ViewBag.SuccessMessage = "Message was not sent to customer, Please try again.";
                TempData["failed"] = "Failed to send password sms, please try again.";
                return RedirectToAction("ResetCust");
            }
        }

        public ActionResult Print()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            resetpass model = new resetpass();

            model = (resetpass)Session["presetpassresult"];
          

            return View(model);
        }

        public FileResult SavePDF()
        {
            //List < Employee > employees = _context.employees.ToList < Employee > ();  
            resetpass model = new resetpass();

            model = (resetpass)Session["presetpassresult"];

            string custname = model.name;
            string customeraccount = model.account;
            string usershorSthand = "22" + customeraccount.Substring(13);
            string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
            ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Reset password printed to customer", usershorSthand + " - " + custname, DateTime.Now.ToString());


            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("Customerpassword - " + model.account.ToString() + " - " + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns  
            PdfPTable tableLayout = new PdfPTable(4);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);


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

            float[] headers = { 25, 25, 25, 25 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top  




            tableLayout.AddCell(new PdfPCell(new Phrase("FCB CPanel", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0))))
            {
                Colspan = 12,
                Border = 0,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });


            ////Add header 

            AddCellToHeader(tableLayout, "Customer Account");
            //AddCellToHeader(tableLayout, "Customer Branch");
            AddCellToHeader(tableLayout, "Customer Name");
            AddCellToHeader(tableLayout, "Customer Password");
            AddCellToHeader(tableLayout, "Date");

            ////Add body  

            resetpass model = new resetpass();

            model = (resetpass)Session["presetpassresult"];


            AddCellToBody(tableLayout, model.account.ToString());
            //AddCellToBody(tableLayout, model.branchname.ToString());
            AddCellToBody(tableLayout, model.name.ToString());
            AddCellToBody(tableLayout, model.pass.ToString());
            AddCellToBody(tableLayout, DateTime.Now.ToString());



            return tableLayout;
        }

        // Method to add single cell to the Header  
        private static void AddCellToHeader(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                BackgroundColor = new iTextSharp.text.BaseColor(128, 128, 128)
            });
        }

        // Method to add single cell to the body  
        private static void AddCellToBody(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
            });
        }

    }
}