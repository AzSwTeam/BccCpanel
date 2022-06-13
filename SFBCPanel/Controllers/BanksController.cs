
using Newtonsoft.Json.Linq;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SFBCPanel.Controllers
{
    public class BanksController : Controller
    {
        // GET: Banks
        DataSource ds = new DataSource();
        // GET: Banks
        public ActionResult Add()
        {
            Banks model = new Banks();
            return View(model);
        }

        [HttpPost]
        public ActionResult Add(string bank_name, string bank_code, string bank_description)
        {
            Banks model = new Banks();
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }


            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                if (ds.checkadminbankavailability(bank_name, bank_code))
                {

                    Boolean _record = ds.insertBank(bank_code, bank_description, bank_name);
                    if (_record.Equals(true))
                    {
                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Add Bank/ Bank registration", bank_code + " - " + bank_name, DateTime.Now.ToString());

                        String message = "Bank insert Successfully";
                        Session["bankresult"] = message;
                        return RedirectToAction("BankProfile", "Banks");
                    }
                    else
                    {
                        String message = " Bank Can Not insert";
                        Session["bankresult"] = message;
                        return RedirectToAction("BankProfile");
                    }


                }
                else
                {
                    String message = " Bank Code or Name already exist";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile");
                }



            }
            else
            {
                String message = " User don't have permission to  Add Bank";
                Session["bankresult"] = message;
                return RedirectToAction("BankProfile");
            }
        }


        public ActionResult BankProfile()
        {


            if (Session["bankresult"] != null)
            {
                ViewBag.SuccessMessage = Session["bankresult"].ToString();
                Session["bankresult"] = null;
            }
            List<Banks> banks = new List<Banks>();
            banks = ds.GetBanks();


            return View(banks);

        }


        public ActionResult BankAuthorization()
        {

            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["bankresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["bankresult"] = null;
            }


            String departmentcode = Session["user_department"].ToString();

            List<Banks> bank_Auth = new List<Banks>();
            bank_Auth = ds.PendingBank();


            return View(bank_Auth);
        }



        public ActionResult Authorize(string code, String name)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }


            if (int.Parse(Session["user_roleid"].ToString()) == 3)
            {



                Boolean response = ds.update_sts_banks_A(code);  //'U to A '


                if (response.Equals(true))
                {
                    Banks model = new Banks();


                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Bank Authorization/ Bank registration", code + " - " + name, DateTime.Now.ToString());

                    string message = "Bank Authorization Completed Successfuly";
                    Session["bankresult"] = message;

                    return RedirectToAction("BankProfile");
                }
                else
                {
                    string message = "Bank Authorization failed.";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile");
                }
            }

            else
            {
                string message = "User don't have permission to Authorize Bank.";
                Session["bankresult"] = message;
                return RedirectToAction("BankProfile");
            }
        }

        [HttpGet]


        public ActionResult BankAccount()
        {


            if (Session["bankresult"] != null)
            {
                ViewBag.SuccessMessage = Session["bankresult"].ToString();
                Session["bankresult"] = null;
            }
            Banks model = new Banks();
            model.bankname = ds.GetBanksName();
            List<Banks> banks = new List<Banks>();
            banks = ds.GetAccountBanks();
            Session["BankAcc"] = banks;
            return View(model);

        }

        [HttpPost]
        public ActionResult BankAccount(string bank_name, string account, string card)
        {


            if (Session["bankresult"] != null)
            {
                ViewBag.SuccessMessage = Session["bankresult"].ToString();
                Session["bankresult"] = null;
            }

            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                if (ds.checkadminbankavailability(account, card))
                {
                    string bankid = ds.getbankid(bank_name);
                    Boolean _record = ds.BankAccount(bankid, account, card);
                    if (_record.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Add Bank Account/ Bank registration", bank_name + " - " + account + "/"+ card, DateTime.Now.ToString());


                        String message = "Bank Account Add Account  Successfully";
                        Session["bankresult"] = message;
                        return RedirectToAction("BankAccount", "Banks");
                    }
                    else
                    {
                        String message = " Bank Account Can Not Add Account";
                        Session["bankresult"] = message;
                        return RedirectToAction("BankAccount");
                    }
                }
                else
                {
                    String message = " Bank Account or Card already exist";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize Account or Card.";
                Session["bankresult"] = message;
                return RedirectToAction("BankAccount");
            }

        }

       


        public ActionResult DeleteBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.deleteBank(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " delete Bank/ Bank registration", id + " - " + "", DateTime.Now.ToString());

                    String message = "Bank deleted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile", "Banks");
                }
                else
                {
                    String message = " Bank Can Not Delete";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize delete Bank.";
                Session["bankresult"] = message;
                return RedirectToAction("BankProfile");
            }

        }

        public ActionResult DeactivateBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                Boolean _record = ds.update_sts_banks_D(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " deactivate Bank / Bank registration", id + " - " + "", DateTime.Now.ToString());

                    String message = "Bank Deactiveted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile", "Banks");
                }
                else
                {
                    String message = "Bank Can not deactivate ";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize deactive Bank. ";
                Session["bankresult"] = message;
                return RedirectToAction("BankProfile");
            }

        }

        public ActionResult ActivateBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.update_sts_banks_A(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " activate Bank / Bank registration", id + " - " + "", DateTime.Now.ToString());

                    String message = "Bank Activeted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile", "Banks");
                }
                else
                {
                    String message = " Bank Can not Activate ";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankProfile");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize active Bank. ";
                Session["bankresult"] = message;
                return RedirectToAction("BankProfile");
            }

        }


        public ActionResult DeleteAccBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {


                Boolean _record = ds.deleteAccBank(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " delete Bank / Bank registration", id + " - " + "", DateTime.Now.ToString());

                    String message = "Bank Account deleted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount", "Banks");
                }
                else
                {
                    String message = " Bank Account Can Not Delete";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize delete Bank Account.";
                Session["bankresult"] = message;
                return RedirectToAction("BankAccount");
            }

        }

        public ActionResult DeactivateAccBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.update_acc_banks_D(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " deactivate Bank / Bank registration", id + " - " + "", DateTime.Now.ToString());

                    String message = "Bank Account Deactiveted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount", "Banks");
                }
                else
                {
                    String message = "Can not deactivate Bank Account";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize deactive Bank Account.";
                Session["bankresult"] = message;
                return RedirectToAction("BankAccount");
            }

        }

        public ActionResult ActivateAccBank(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Banks model = new Banks();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.update_acc_banks_A(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Activate Account Bank / Bank registration", id + " - " + "" , DateTime.Now.ToString());

                    String message = "Bank Account Activeted Successfully";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount", "Banks");
                } 
                else
                {
                    String message = "Can not Activate Bank Account";
                    Session["bankresult"] = message;
                    return RedirectToAction("BankAccount");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize active Bank Account.";
                Session["bankresult"] = message;
                return RedirectToAction("BankAccount");
            }

        }




    }
}