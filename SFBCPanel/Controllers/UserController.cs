using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SFBCPanel.Models;
using System.Data;
using SFBCPanel.Context;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Text;
using SIBCPanel.Context;

namespace SFBCPanel.Controllers
{
    public class UserController : Controller
    {
        DataSource ds = new DataSource();



        public ActionResult Users()
        {
            if ((Session["cpanelLogin"] == null) || !Session["cpanelLogin"].ToString().Equals("true"))
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["userresult"] != null)
            {
                ViewBag.SuccessMessage = Session["userresult"].ToString();
                Session["userresult"] = null;
            }
            //change here 
            List<userlist> users = ds.GetAllusers();
            
            // ViewBag.UserList = dataset.Tables[0];
            return View(users);
        }

        [HttpGet]
        public ActionResult Add()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            userInsertModel model = new userInsertModel();
            String userdepartment = Session["user_department"].ToString();


            model.Departmentes = ds.PopulateDepartmentsForAdmins();
            model.Roles = ds.PopulatecpanelProfiles(userdepartment);

            return View(model);

        }

        [HttpPost]
        public ActionResult Add(string name,string user_name, string roleid, string DepartmentCode)  //SFBCPanel.Models.userInsertModel insertmodel
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            userlist model = new userlist();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

               
                if (ds.checkadminusernameavailability(user_name))
                    {
                        int _records = ds.insert(name,user_name,roleid, DepartmentCode);
                        if (_records > 0)
                        {
                        
                        // model = (Agent)Session["model"];
                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();

                        
                        string admindepartment = ds.getdepartmentnameenglish(DepartmentCode);
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Add User / User Managment", user_name + " - " + admindepartment, DateTime.Now.ToString());

                        string message = "User Added successfully";
                        Session["userresult"] = message;
                            return RedirectToAction("Users", "User");
                        }
                        else
                        {
                        string message = "Can Not Insert user";
                        Session["userresult"] = message;
                        return RedirectToAction("Users");
                       }
                    }
                    else
                    {
                    string message = "Username already exist";
                    Session["userresult"] = message;
                    return RedirectToAction("Users");
                   }
                    
                }
            else
            {
                string message = "User don't have permission to  Add User";
                Session["userresult"] = message;
                return RedirectToAction("Users");
            }
        }
           
            //userInsertModel model = new userInsertModel();
            //String userdepartment = Session["user_department"].ToString();


            //model.Departmentes = ds.PopulateDepartmentsForAdmins();
            //model.Roles = ds.PopulatecpanelProfiles();
            //return View(model);
        //}

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            userUpdateModel model;
            model = ds.getuserdata(id);
            String userdepartment= Session["user_department"].ToString();


            model.Departmentes = ds.PopulateDepartmentsForAdmins();
            model.Roles = ds.PopulatecpanelProfiles();



            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(SFBCPanel.Models.userUpdateModel updatemodel, int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            updatemodel.Roles = ds.PopulatecpanelProfiles();
            String userdepartment = Session["user_department"].ToString();


            updatemodel.Departmentes = ds.PopulateDepartments(userdepartment);

            var selectedDepartment = updatemodel.Departmentes.Find(p => p.Value == updatemodel.DepartmentCode.ToString());
            if (selectedDepartment != null)
            {
                selectedDepartment.Selected = true;

            }
            var selectedRole = updatemodel.Roles.Find(p => p.Value == updatemodel.roleid.ToString());
            if (selectedRole != null)
            {
                selectedRole.Selected = true;

            }
            if (ModelState.IsValid)
            {

                int _records = ds.Update(updatemodel);
                if (_records > 0)
                {
                    return RedirectToAction("Users", "User");
                }
                else
                {
                    ModelState.AddModelError("", "Can Not Update");
                }
            }
            else
            {
                ModelState.AddModelError("", "All Information Required");
            }
            return View(updatemodel);
        }

        public ActionResult Delete(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int records = ds.deleteuser(id);
            if (records > 0)
            {
                return RedirectToAction("Users", "User");
            }
            else
            {
                ModelState.AddModelError("", "Can Not Delete");
                return View("Users");
            }
            // return View("Index");
        }

        public ActionResult Reset(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int records = ds.resetpassworduser(id);
            if (records > 0)
            {
                String message = "User Reset Password  Successfully";
                Session["userresult"] = message;
                return RedirectToAction("Users", "User");
            }
            else
            {
                ModelState.AddModelError("", "Can Not Reset Password");
                return View("Users");
            }
            // return View("Index");
        }

        public ActionResult Deactivate(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int records = ds.deactive(id);
            if (records > 0)
            {
                String message = "User Deactiveted Successfully";
                Session["userresult"] = message;
                return RedirectToAction("Users", "User");
            }
            else
            {
                ModelState.AddModelError("", "Can not deactivate user");
                return View("Users");
            }
            // return View("Index");
        }

        public ActionResult Activate(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int records = ds.Active(id);
            if (records > 0)
            {
                String message = "User Activeted Successfully";
                Session["userresult"] = message;
                return RedirectToAction("Users", "User");
            }
            else
            {
                ModelState.AddModelError("", "Can not Activate user");
                return View("Users");
            }
            // return View("Index");
        }


        public FileResult CreatePdf()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("UserReport" + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(5);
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

            float[] headers = { 25, 24, 45, 30, 30 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top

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
            Paragraph Title = new Paragraph("BCC - Bearber Cement Company",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            Paragraph Title2 = new Paragraph("Customer Report For All Users",
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));

            /*Paragraph From = new Paragraph("Statement of Account From  : " + DateTime.ParseExact(fromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy") + " To " + DateTime.ParseExact(toDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/
            Chunk c = new Chunk("Total of Customers Registered : total",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);

            /*Paragraph AccountNo = new Paragraph("Account No : " + AccountNumber,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /* Paragraph Currency = new Paragraph("Currency : " + currency,
                 new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /*Paragraph customerName = new Paragraph("User Name:" + UserName,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {
                Colspan = 5,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(255, 255, 255),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            {
                Colspan = 5,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(255, 255, 255),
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
                Colspan = 3,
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
                Colspan = 5,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                PaddingTop = 15,
                HorizontalAlignment = Element.ALIGN_LEFT
            });




            List<userlist> userlist = ds.GetAllusers();


            //tableLayout.AddCell(new PdfPCell(new Phrase("Users Report", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0)))) { Colspan = 12, Border = 0, PaddingBottom = 5, HorizontalAlignment = Element.ALIGN_CENTER });


            ////Add header
            AddCellToHeader(tableLayout, "UserID");
            AddCellToHeader(tableLayout, "Name");
            AddCellToHeader(tableLayout, "Department");
            AddCellToHeader(tableLayout, "Role");
            AddCellToHeader(tableLayout, "Status");


            ////Add body




            foreach (var user in userlist)
            {

                AddCellToBody(tableLayout, user.user_id.ToString());
                AddCellToBody(tableLayout, user.name);
                AddCellToBody(tableLayout, user.user_department);
                AddCellToBody(tableLayout, user.rolename);
                AddCellToBody(tableLayout, user.user_status);

            }

            return tableLayout;
        }

        public FileResult PrintUsersLog()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Users Log Report" + dTime.ToString("yyyyMMdd") + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(6);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_To_CustomersLog_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_CustomersLog_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 20, 20, 20, 20, 10, 10 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top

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
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            Paragraph Title2 = new Paragraph("Customers Log Report",
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK));
            //Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
            //    new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));

            //Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
            //    new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));

            /*Paragraph From = new Paragraph("Statement of Account From  : " + DateTime.ParseExact(fromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy") + " To " + DateTime.ParseExact(toDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/
            Chunk c = new Chunk("Total of Customers Registered : " + Session["customerslogcount"].ToString(),
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);

            /*Paragraph AccountNo = new Paragraph("Account No : " + AccountNumber,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /* Paragraph Currency = new Paragraph("Currency : " + currency,
                 new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            /*Paragraph customerName = new Paragraph("User Name:" + UserName,
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));*/

            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {
                Colspan = 5,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(255, 255, 255),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            {
                Colspan = 5,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(255, 255, 255),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            //tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            //{
            //    Colspan = 1,
            //    //PaddingRight = 10,
            //    Border = 0,
            //    PaddingBottom = 10,
            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_LEFT
            //});

            //tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            //{
            //    Colspan = 2,
            //    PaddingLeft = 10,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 10,
            //    PaddingTop = 5,

            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_RIGHT
            //});


            //tableLayout.AddCell(new PdfPCell(new Phrase(empty))
            //{
            //    Colspan = 4,
            //    PaddingLeft = 60,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 15,
            //    PaddingTop = 15,
            //    HorizontalAlignment = Element.ALIGN_LEFT
            //});




            List<UsersMangementViewModel> users = (List<UsersMangementViewModel>)Session["CustomerLog"];


            //tableLayout.AddCell(new PdfPCell(new Phrase("Users Report", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0)))) { Colspan = 12, Border = 0, PaddingBottom = 5, HorizontalAlignment = Element.ALIGN_CENTER });


            ////Add header
            AddCellToHeader(tableLayout, "Username");
            AddCellToHeader(tableLayout, "Login Time");
            AddCellToHeader(tableLayout, "IpAddress");
            AddCellToHeader(tableLayout, "Status");
            AddCellToHeader(tableLayout, "Category");
            AddCellToHeader(tableLayout, "User ID");

            ////Add body




            foreach (UsersMangementViewModel user in users)
            {
                AddCellToBody(tableLayout, user.Username.ToString());
                AddCellToBody(tableLayout, user.LoginTime);
                AddCellToBody(tableLayout, user.IpAddress);
                AddCellToBody(tableLayout, user.UserStatus);
                AddCellToBody(tableLayout, user.Category);
                AddCellToBody(tableLayout, user.UserID);
            }

            return tableLayout;
        }

        // Method to add single cell to the Header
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
