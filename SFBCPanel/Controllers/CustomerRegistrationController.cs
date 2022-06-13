using Newtonsoft.Json.Linq;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace SFBCpanel.Controllers
{
    public class CustomerRegistrationController : Controller
    {
        DataSource ds = new DataSource();

        //
        // GET: /CustomerRegistration/
        public ActionResult Registration()
        {
            //System.Int64 timeout = System.Web.HttpContext.Current.Session.Timeout;
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["message"] != null)
            {
                ViewBag.SuccessMessage = Session["message"].ToString();
                Session["message"] = null;
            }
            Custreport model = new Custreport();
            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "AgentType", Value = "AgentType" });
            transaction_names_list.Add(new SelectListItem { Text = "Corporate", Value = "Corporate" });
            transaction_names_list.Add(new SelectListItem { Text = "commercial register ", Value = "commercial register " });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "AgentGroup", Value = "AgentGroup" });
            transactions_statuses.Add(new SelectListItem { Text = "Successful", Value = "Secussfully" });
            transactions_statuses.Add(new SelectListItem { Text = "Failed", Value = "Failed" });

            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;
            Session["regmodel"] = model;
            return View(model);
        }

        public ActionResult CreateAgent()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Custreport model = new Custreport();
            //model.Branches = ds.PopulateBranchs();

            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "AgentType", Value = "AgentType" });
            transaction_names_list.Add(new SelectListItem { Text = "Corporate", Value = "Corporate" });
            transaction_names_list.Add(new SelectListItem { Text = "commercial register", Value = "commercial register " });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "AgentGroup", Value = "AgentGroup" });
            transactions_statuses.Add(new SelectListItem { Text = " Group A", Value = "Group A" });
            transactions_statuses.Add(new SelectListItem { Text = "Group B", Value = "Group B" });
            transactions_statuses.Add(new SelectListItem { Text = "Group C", Value = "Group C" });

            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;

            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                agent_type = "Corporate",
                agent_group = "A",
                agent_code = "0009",
                name = "AZ",
                phone_no = "0900000000",
                delegator_name = "Admin",
                status = "Authorized",

            });
            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                agent_type = "commercial register",
                agent_group = "B",
                agent_code = "0001",
                name = "AZ",
                phone_no = "0900000001",
                delegator_name = "Admin",
                status = "Pending",

            });
            Session["creditapitransactions"] = creditapitransactions;

            // Session["Printcreditapitransactions"] = Printcreditapitransactions;
            return View(model);
        }
        public JsonResult FilterCreateAgent(string Agent_Type, string Agent_Group, string Agent_Code, string Name, string Phone, string Delegator)
        {

            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
            creditapitransactions.Add(new CustomerTransferReportViewModel() {

                agent_type = Agent_Type,
                agent_group = Agent_Group,
                agent_code = Agent_Code,
                name = Name,
                phone_no = Phone,
                delegator_name = Delegator,
                status = "Authorized",
            });
            Session["creditapitransactions"] = creditapitransactions;
            JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }


        public ActionResult AgentGroup()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Custreport model = new Custreport();
            // model.Branches = ds.PopulateBranchs();

            //List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            //transaction_names_list.Add(new SelectListItem { Text = "AgentType", Value = "AgentType" });
            //transaction_names_list.Add(new SelectListItem { Text = "Corporate", Value = "Corporate" });
            //transaction_names_list.Add(new SelectListItem { Text = "commercial register ", Value = "commercial register " });
            //List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            //transactions_statuses.Add(new SelectListItem { Text = "AgentGroup", Value = "AgentGroup" });
            //transactions_statuses.Add(new SelectListItem { Text = "Successful", Value = "Secussfully" });
            //transactions_statuses.Add(new SelectListItem { Text = "Failed", Value = "Failed" });

            //model.transactions_names = transaction_names_list;
            //model.transactions_statuses = transactions_statuses;

            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                Name = "Group A",
                Quantity = "33 Tons",
                create_date = "04/01/2022",
                Operator = "Admin",

            });

            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                Name = "Group B",
                Quantity = "70 Tons",
                create_date = "03/01/2022",
                Operator = "Admin",

            });
            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                Name = "Group C",
                Quantity = "150 Tons",
                create_date = "01/01/2022",
                Operator = "Admin",

            });
            Session["creditapitransactions"] = creditapitransactions;

            // Session["Printcreditapitransactions"] = Printcreditapitransactions;
            return View(model);
        }
        public JsonResult FilterAgentGroup(string Name, string Quantity)
        {
            string creation_defult = "04/01/2022";
            string oper = "Admin";
            List <CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
            
            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                Name = Name,
                Quantity = Quantity + "Tons",
                create_date = creation_defult,
                Operator = oper,

               
            });

            
            Session["creditapitransactions"] = creditapitransactions;
            JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }


        public ActionResult ShareType()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Custreport model = new Custreport();
           // model.Branches = ds.PopulateBranchs();

            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "Select Group", Value = "Select Group" });
            transaction_names_list.Add(new SelectListItem { Text = "Group A", Value = "Group A" });
            transaction_names_list.Add(new SelectListItem { Text = "Group B", Value = "Group B" });
            transaction_names_list.Add(new SelectListItem { Text = "Group C ", Value = "Group C" });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "select period", Value = "select period" });
            transactions_statuses.Add(new SelectListItem { Text = "Daily", Value = "Daily" });
            transactions_statuses.Add(new SelectListItem { Text = "Twice aweek", Value = "Twice aweek" });
            transactions_statuses.Add(new SelectListItem { Text = "Weekly", Value = "Weekly" });
            transactions_statuses.Add(new SelectListItem { Text = "Not Assign", Value = "Not Assign" });

            //model.transactions_names = transaction_names_list;
            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;

            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
             creditapitransactions.Add(new CustomerTransferReportViewModel()
            {

                Group = "Group A",
                Period = "weekly",
                create_date = "03/01/2022",
                Operator = "Admin",
            });
             Session["creditapitransactions"] = creditapitransactions;

            // Session["Printcreditapitransactions"] = Printcreditapitransactions;
            return View(model);
        }
        //public JsonResult FilterShareTypes( string Group, string Period)
        //{
        //    string creation_defult = "04/01/2022";
        //    string oper = "Admin";

        //    List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
        //    creditapitransactions.Add(new CustomerTransferReportViewModel()
        //    {

        //        Group = Group,
        //        Period = Period,
        //        create_date = creation_defult,
        //        Operator = oper,
        //    });
        //    Session["creditapitransactions"] = creditapitransactions;
        //    JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
        //    data.MaxJsonLength = int.MaxValue;
        //    return data;
        //}

        public JsonResult FilterShareTypes(string Group, string Period)
        {
            string creation_defult = "04/01/2022";
            string oper = "Admin";
            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();

            creditapitransactions.Add(new CustomerTransferReportViewModel()
            {


                Group = Group,
                Period = Period,
                create_date = "04/01/2022",
                Operator = "Admin",

            });


            Session["creditapitransactions"] = creditapitransactions;
            JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }

        [HttpPost]
        public ActionResult Registration(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            string message = "";
            ModelState.Clear();
            try
            {
                String userbranch = Session["user_branch"].ToString();
                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();

                if (ModelState.IsValid)
                {
                    // verifying if account already exists
                    string tempnumber = model.AccountNumber;
                    string shortaccount = model.AccountNumber;
                    Session["username"] = model.AccountNumber;
                    while (tempnumber.Length != 11)
                    {
                        tempnumber = "0" + tempnumber;
                    }
                    model.AccountNumber = tempnumber;
                    String databaseresponse = ds.custregcheck(model.BranchCode, model.AccountTypecode, model.AccountNumber, model.CurrencyCode, model.CategoryCode, model.SUBNO, model.SUBGL);

                    if (databaseresponse.Equals("This Account is available"))
                    {
                        String act = "22" + model.AccountNumber;
                        Session["Account"] = act;
                        Session["branchcode"] = model.BranchCode;
                        Session["shortaccount"] = shortaccount;
                        string customerbranchcode = "N/A";
                        string customeraccounttypecode = "N/A";
                        string customerbranch = "N/A";
                        string customeraccounttype = "N/A";
                        String custname = "N/A";


                        string apiresponse = Connecttocore.getCustomerInfo(act);
                        JObject customerInfo = new JObject();
                        customerInfo = JObject.Parse(apiresponse);

                        int responseCode = int.Parse(customerInfo.GetValue("responseCode").ToString());
                        if(responseCode == 200)
                        {
                            custname = customerInfo.GetValue("customerName").ToString();
                            customerbranchcode = customerInfo.GetValue("customerBranch").ToString();
                            customeraccounttypecode = customerInfo.GetValue("customerAccountType").ToString();
                            customerbranch = ds.getbranchnameenglish(customerbranchcode);
                            customeraccounttype = ds.getaccounttype(customeraccounttypecode);
                            Session["custID"] = "";
                            Session["custname"] = custname;
                            Session["custphone"] = customerInfo.GetValue("customerMobile").ToString();
                            Session["custAddress"] = customerInfo.GetValue("customerAddress").ToString();
                            Session["customerbranch"] = customerbranch;
                            Session["customeraccounttype"] = customeraccounttype;
                            Session["fullaccountnumber"] = "22" + customerbranchcode + customeraccounttypecode + "001" + model.AccountNumber;
                            Session["custcat"] = "1";
                            Session["service"] = "3";
                            // logging activity
                            string usershorthand = model.AccountNumber;
                            string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                            ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Customer inquery", usershorthand + " - " + custname, DateTime.Now.ToString());
                            return RedirectToAction("custinfo");
                        }
                        else
                        {
                            message = "No coustomer found for this account";
                            ModelState.AddModelError("", message);
                            return View(model);
                        }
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
        public ActionResult Registrationprocess(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            return View("Registration", model);
        }

        public ActionResult custinfo()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegBankinfo2 model = new CustomerRegBankinfo2();
            model.CustomerID = Session["custID"].ToString();
            model.CustomerName = Session["custname"].ToString();
            model.CustomerPhone = Session["custphone"].ToString();
            model.CustomerAddress = Session["custAddress"].ToString();
            return View(model);
        }
        [HttpPost]
        public ActionResult custinfo(CustomerRegBankinfo2 model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            return RedirectToAction("Registrationpersonalinfo");
        }

        public ActionResult Registrationpersonalinfo()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegpersonalinfo model = new CustomerRegpersonalinfo();
            model.Profiles = ds.PopulateProfiles();
            model.phonenumber = Session["custphone"].ToString();
            model.UserName = Session["username"].ToString();
            //model.Address = Session["custAddress"].ToString();

            return View(model);
        }
        [HttpPost]
        public ActionResult Registrationpersonalinfo(CustomerRegpersonalinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            String message;
            model.Profiles = ds.PopulateProfiles();

            try
            {
                //var selectedProfile = model.Profiles.Find(p => p.Value == model.profileCode.ToString());
                //if (selectedProfile != null)
                //{
                //    selectedProfile.Selected = true;
                //}
                var selectedProfile = "1";
            }
            catch (Exception e)
            {
                message = "All Fields are required ";
                ModelState.AddModelError("", "Something is missing" + message);
                return View(model);
            }

            if (ModelState.IsValid)
            {
                String username = model.UserName;
                String email = model.Email;
                String address = model.Address;
                String account = Session["Account"].ToString();
                String customerprofile = "1"; //model.profileCode.ToString();
                String CustomerID = Session["custID"].ToString();
                String CustomerName = "N/A";
                if (Session["custnamearabic"] != null)
                {
                    CustomerName = Session["custnamearabic"].ToString();
                }
                else if (Session["custname"] != null)
                {
                    CustomerName = Session["custname"].ToString();
                }
                String CustomerPhone = model.phonenumber;//Session["custphone"].ToString();
                String customercatgory = Session["custcat"].ToString();
                String CUSTOMERSERVICE = Session["service"].ToString();
                string adminusername = Session["user_log"].ToString();
                string userfullaccount = Session["fullaccountnumber"].ToString();

                if(CustomerPhone == "0")
                {
                    message = "Cannot register customer without phone number, Please update customer phone number in core bank first.";
                    Session["message"] = message;
                    ViewBag.SuccessMessage = message;
                    return View(model);
                }

                int response = ds.custreg(CustomerID, CustomerName, account, userfullaccount, username, address, CustomerPhone, email, customerprofile, customercatgory, CUSTOMERSERVICE, adminusername);

                if (response.Equals(1))
                {
                    string usershorthand = Session["custID"].ToString();
                    string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                    ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Customer registration", usershorthand + " - " + CustomerName, DateTime.Now.ToString());
                    message = "Customer Registration Completed Successfully";
                    Session["message"] = message;
                    // ModelState.AddModelError("", message );
                    return RedirectToAction("Registration");
                }
                else if (response.Equals(2))
                {
                    message = "This customer is registered already.";
                    Session["message"] = message;
                    ViewBag.SuccessMessage = message;
                    return View(model);
                }
                else
                {
                    message = "This customer is registered already.";
                    ModelState.AddModelError("", message);
                    return View(model);
                }
            }
            else
            {
                message = "All Fields are required ";
                ModelState.AddModelError("", "Something is missing" + message);
                return View(model);
            }

        }
    }
}