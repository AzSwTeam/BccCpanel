using Newtonsoft.Json.Linq;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Protocols;

namespace SFBSPancel.Controllers
{
    public class AddAccountController : Controller
    {
        DataSource ds = new DataSource();
        Connecttocore core = new Connecttocore();
        //
        // GET: /AddAcount/
        public ActionResult Add()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String userbranch = "";
            if (Session["addaccountresult"] != null)
            {
                ViewBag.SuccessMessage = Session["addaccountresult"].ToString();
                Session["addaccountresult"] = null;
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();
            if (Session["user_branch"].ToString() != null)
            {
                userbranch = Session["user_branch"].ToString();
            }
            else
            {
                RedirectToAction("Index", "Home");
            }

            model.Branches = ds.PopulateBranchs(userbranch);
            model.AccTypes = ds.PopulateAccountTypes();
            model.Currencies = ds.PopulateCurrencies();
            model.catgories = ds.GetGatgories();
            return View(model);

        }

        [HttpPost]
        public ActionResult Add(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            ModelState.Clear();
            String message;
            //  account model;
            try
            {
                String userbranch = Session["user_branch"].ToString();
                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();
                //model.catgories.RemoveAt(0);
                //var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                //var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                //var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                //var selectedcategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                //if (selectedBranch != null)
                //{
                //    selectedBranch.Selected = true;

                //}
                //if (selectedAccType != null)
                //{
                //    selectedAccType.Selected = true;

                //}
                //if (selectedCurrency != null)
                //{
                //    selectedCurrency.Selected = true;

                //}
                //if (selectedcategory != null)
                //{
                //    selectedcategory.Selected = true;

                //}

                if (ModelState.IsValid)
                {
                    //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                    String Accountnumber =  model.AccountNumber;
                    String response = ds.custregcheck2(Accountnumber, model.CategoryCode);
                    if (response.Equals("This Account is Already exist"))
                    {
                        Session["modelCategoryCode"] = model.CategoryCode;
                        return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Please Check Customer Information");
                        TempData["Success"] = true;
                        ViewBag.ResponseStat = "Successfully Sent";
                        ViewBag.ResponseMSG = "Thank you for Contacting us";
                    }
                }
                else
                {
                    message = "All Fields are required ";
                    ModelState.AddModelError("", "Something is missing" + message);
                    TempData["Success"] = true;
                    ViewBag.ResponseStat = "Successfully Sent";
                    ViewBag.ResponseMSG = "Thank you for Contacting us";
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
        public ActionResult Addprocess(CustomerRegBankinfo passedmodel)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();
            if (passedmodel.placeholder != null)
            {
                model = new CustomerRegBankinfo();
                String userbranch = Session["user_branch"].ToString();
                model = ds.GetUserRegistrationData(passedmodel.placeholder);

                model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.placeholder);
                model.AccTypes = ds.PopulateAccountTypes(passedmodel.placeholder);
                model.Currencies = ds.PopulateCurrencies();

                model.catgories = ds.GetGatgories();
                model.Channels = ds.Channels();
                return View("Add", model);
            }
            else
            {
                String userbranch = "";
                if (Session["addaccountresult"] != null)
                {
                    ViewBag.SuccessMessage = Session["addaccountresult"].ToString();
                    Session["addaccountresult"] = null;
                }

                userbranch = Session["user_branch"].ToString();
                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();
                return View("Add", model);
            }
        }

        public ActionResult AddAction(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            model = ds.GetUserRegistrationData(model.Branch);
            if (model.AccountNumber == null)
            {
                Session["adderror"] = "This customer is not registered";
            }

            model.Branches = ds.PopulateBranchs(model.BranchCode, model.Branch);
            model.AccTypes = ds.PopulateAccountTypes(model.Branch);
            model.Currencies = ds.PopulateCurrencies();
            //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
            String Accountnumber = "11" + model.BranchCode + model.AccountTypecode + model.AccountNumber + model.SUBNO + model.CurrencyCode + model.SUBGL;
            String response = ds.custregcheck2(Accountnumber, model.CategoryCode);
            if (response.Equals("This Account is Already exist"))
            {
                Session["modelCategoryCode"] = model.CategoryCode;
                return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });
            }
            else
            {
                ModelState.AddModelError("", "Please Check Customer Information");
                TempData["Success"] = true;
                ViewBag.ResponseStat = "Successfully Sent";
                ViewBag.ResponseMSG = "Thank you for Contacting us";
            }
            return RedirectToAction("Add");
        }

        public ActionResult newCustomerAccount(String Account)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();

            Session["Accountold"] = "";
            Session["Accountold"] = Account;
            String CategoryCode = "1";

             custinfo infomodel = ds.getcustinfo(Account.Substring(2, 3), Account.Substring(5, 5), Account.Substring(13), Account.Substring(10, 3), CategoryCode, Account);
            String name = infomodel.user_name;
            String username = infomodel.user_log;
            string sourcebranch = ds.getbranchnameenglish(infomodel.def_account.Substring(2, 3));
            string sourceaccounttype = ds.getaccounttype(infomodel.def_account.Substring(5, 5));
            ViewBag.name = name;
            Session["sourcebranch"] = sourcebranch;
            Session["sourceaccounttype"] = sourceaccounttype;
            ViewBag.username = username;
            Session["Accountoldname"] = "";
            Session["Accountoldname"] = name;
            Session["Accountoldusername"] = "";
            Session["Accountoldusername"] = username;
            Session["modelCategoryCode"] = CategoryCode;


            String userbranch = Session["user_branch"].ToString();
            if (name != "")
            {
                model = ds.GetUserRegistrationData(username);

                model.Branches = ds.PopulateBranchs(model.BranchCode, username);
                model.AccTypes = ds.PopulateAccountTypes(username);
                model.Currencies = ds.PopulateCurrencies();
            }

            model.Branches = ds.PopulateBranchs(userbranch);
            model.AccTypes = ds.PopulateAccountTypes();
            model.Currencies = ds.PopulateCurrencies();
            model.catgories = ds.GetGatgories();


            return View(model);

        }

        [HttpPost]
        public ActionResult newCustomerAccount(CustomerRegBankinfo model, string command)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String CategoryCode = Session["modelCategoryCode"].ToString();
            model.CategoryCode = CategoryCode;

            ViewBag.name = Session["Accountoldname"].ToString();

            ViewBag.username = Session["Accountoldusername"].ToString();
            if (command == "Check")
            {
                String name = checknewCustomerAccount(model);
                if (name != "No Customer Found")
                {
                    // do stuff  
                    ViewBag.msg = name;
                }
                else
                    ModelState.AddModelError("", name);
                return View(model);
            }
            else
                if (command == "Add")
            {


                String message;
                //  account model;
                try
                {
                    String userbranch = Session["user_branch"].ToString();


                    //model.Branches = ds.PopulateBranchs(userbranch);
                    //model.AccTypes = ds.PopulateAccountTypes();
                    //model.Currencies = ds.PopulateCurrencies();

                    //var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                    //var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                    //var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                    //if (selectedBranch != null)
                    //{
                    //    selectedBranch.Selected = true;

                    //}
                    //if (selectedAccType != null)
                    //{
                    //    selectedAccType.Selected = true;

                    //}
                    //if (selectedCurrency != null)
                    //{
                    //    selectedCurrency.Selected = true;

                    //}


                    if (ModelState.IsValid)
                    {
                        //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                        //model.AccountNumber = model.AccountNumber.Substring(2);
                        String Accountnumber = "22" + Session["branchcode"].ToString() + Session["accounttypecode"].ToString() + "001" + model.AccountNumber;

                        String result2 = ds.addnewacount(Session["Accountold"].ToString(), Accountnumber, CategoryCode);
                        custinfo customerinformations = ds.getcustinfo("", "", "", "", "", Session["Accountold"].ToString());
                        //string response = core.sendpredefinedsms(customerinformations.user_id, model.AccountNumber,"5", customerinformations.user_mobile);
                        String res = " " + Accountnumber.Substring(13) + " : " + result2;

                        string custname = Session["Accountoldname"].ToString();//ds.getcustomerfullname(Accountnumber);
                        //string usershorthand = "11" + model.BranchCode + model.AccountNumber;
                        string usershorthand = model.AccountNumber;
                        string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                        ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Account link request", usershorthand + " - " + custname, DateTime.Now.ToString());

                        Session["addaccountresult"] = res;
                        return RedirectToAction("Add");
                        // return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });

                    }
                    else
                    {
                        message = "All Fields are required ";
                        ModelState.AddModelError("", "Something is missing" + message);

                    }
                }
                catch (Exception ex)
                {
                    message = "Please Contact for Support";
                    ModelState.AddModelError("", "Something is missing" + message);

                }
                return View(model);
            }
            else
            {
                ModelState.AddModelError("", "Please check one of buttons");
                return View(model);
            }
        }


        [HttpPost]

        public String checknewCustomerAccount(CustomerRegBankinfo model)
        {
            String message;
            //  account model;
            try
            {
                String userbranch = Session["user_branch"].ToString();


                //model.Branches = ds.PopulateBranchs(userbranch);
                //model.AccTypes = ds.PopulateAccountTypes();
                //model.Currencies = ds.PopulateCurrencies();
                //model.catgories = ds.GetGatgories();

                //var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                //var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                //var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                //     var selectedcategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                //if (selectedBranch != null)
                //{
                //    selectedBranch.Selected = true;

                //}
                //if (selectedAccType != null)
                //{
                //    selectedAccType.Selected = true;

                //}
                //if (selectedCurrency != null)
                //{
                //    selectedCurrency.Selected = true;

                //}
                //if (selectedcategory != null)
                //{
                //    selectedcategory.Selected = true;

                //}

                String CategoryCode = Session["modelCategoryCode"].ToString();
                model.CategoryCode = CategoryCode;
                if (ModelState.IsValidField("BranchCode") && ModelState.IsValidField("AccountTypecode") && ModelState.IsValidField("CurrencyCode") && ModelState.IsValidField("AccountNumber"))
                {

                    //while (model.AccountNumber.ToString().Length != 7)
                    //{
                    //    model.AccountNumber = "0" + model.AccountNumber;
                    //}
                    //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                    String Accountnumber = "22" + model.AccountNumber;


                    String response = Connecttocore.GetCustinfo(Accountnumber);
                    JObject jobj = new JObject();
                    jobj = JObject.Parse(response);
                    dynamic result = jobj;

                    string responseStatus = result.responseStatus;
                    string responseMessage = result.responseMessage;
                    string bal = result.result;
                    string[] separators = { ",", ":" };
                    string value = bal;
                    string[] acc = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    String custname;
                    String custID;
                    String custphone;
                    string custAddress;
                    string customerbranchcode = "N/A";
                    string customeraccounttypecode = "N/A";
                    string customerbranch = "N/A";
                    string customeraccounttype = "N/A";

                    if (acc.Length >= 10)
                    {
                        custID = acc[1].ToString();
                        custname = acc[2].ToString();
                        custphone = acc[4].ToString();
                        custAddress = acc[7].ToString();
                        if (acc.Length == 13)
                        {
                            customerbranchcode = acc[10].ToString();
                            customeraccounttypecode = acc[12].ToString();
                            customerbranch = ds.getbranchnameenglish(customerbranchcode);
                            customeraccounttype = ds.getaccounttype(customeraccounttypecode);
                            custphone = "0";
                        }
                        else if (acc.Length == 14)
                        {
                            //deposit account
                            customerbranchcode = acc[11].ToString();
                            customeraccounttypecode = acc[13].ToString();
                            customerbranch = ds.getbranchnameenglish(customerbranchcode);
                            customeraccounttype = ds.getaccounttype(customeraccounttypecode);
                            custphone = "0";
                        }
                        else
                        {
                            customerbranchcode = acc[9].ToString();
                            customeraccounttypecode = acc[11].ToString();
                            customerbranch = ds.getbranchnameenglish(customerbranchcode);
                            customeraccounttype = ds.getaccounttype(customeraccounttypecode);
                        }

                        Session["custID"] = custID;
                        Session["custname"] = custname;
                        Session["custphone"] = custphone;
                        Session["branchcode"] = customerbranchcode;
                        Session["accounttypecode"] = customeraccounttypecode;
                        Session["branch"] = customerbranch;
                        Session["accounttype"] = customeraccounttype;

                        ViewBag.custname = custname;
                        ViewBag.custbranch = customerbranch;
                        ViewBag.custaccounttype = customeraccounttype;

                        return custname;
                        // return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Please Check Customer Information");
                    }
                }
                else
                {
                    message = "All Fields are required ";
                    ModelState.AddModelError("", "Something is missing" + message);
                    return "No Customer Found";
                }
            }
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);
                return "No Customer Found";
            }

            return "No Customer Found";
        }

        public ActionResult Delete()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String userbranch = "";
            if (Session["deleleaccountresult"] != null)
            {
                ViewBag.SuccessMessage = Session["deleleaccountresult"].ToString();
                Session["deleleaccountresult"] = null;
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();
            if (Session["user_branch"].ToString() != null)
            {
                userbranch = Session["user_branch"].ToString();
            }
            else
            {
                RedirectToAction("Index", "Home");
            }

            model.Branches = ds.PopulateBranchs(userbranch);
            model.AccTypes = ds.PopulateAccountTypes();
            model.Currencies = ds.PopulateCurrencies();
            model.catgories = ds.GetGatgories();
            return View(model);

        }

        [HttpPost]
        public ActionResult Delete(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            ModelState.Clear();
            String message;
            //  account model;
            try
            {
                String userbranch = Session["user_branch"].ToString();
                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();
                //model.catgories.RemoveAt(0);
                var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                var selectedcategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                if (selectedBranch != null)
                {
                    selectedBranch.Selected = true;

                }
                if (selectedAccType != null)
                {
                    selectedAccType.Selected = true;

                }
                if (selectedCurrency != null)
                {
                    selectedCurrency.Selected = true;

                }
                if (selectedcategory != null)
                {
                    selectedcategory.Selected = true;

                }

                if (ModelState.IsValid)
                {
                    //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                    String Accountnumber = "22" + model.BranchCode + model.AccountTypecode + "001" + model.AccountNumber;
                    Session["accounttodeleteaccountfrom"] = Accountnumber;
                    String response = ds.custregcheck2(Accountnumber, model.CategoryCode);
                    if (response.Equals("This Account is Already exist"))
                    {
                        Session["modelCategoryCode"] = model.CategoryCode;
                        return RedirectToAction(actionName: "deleteCustomerAccount", routeValues: new { Account = Accountnumber });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Please Check Customer Information");
                        TempData["Success"] = true;
                        ViewBag.ResponseStat = "Successfully Sent";
                        ViewBag.ResponseMSG = "Thank you for Contacting us";
                    }
                }
                else
                {
                    message = "All Fields are required ";
                    ModelState.AddModelError("", "Something is missing" + message);
                    TempData["Success"] = true;
                    ViewBag.ResponseStat = "Successfully Sent";
                    ViewBag.ResponseMSG = "Thank you for Contacting us";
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
        public ActionResult Deleteprocess(CustomerRegBankinfo passedmodel)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();
            if (passedmodel.CustomerID != null)
            {
                model = new CustomerRegBankinfo();
                String userbranch = Session["user_branch"].ToString();
                model = ds.GetUserRegistrationData(passedmodel.CustomerID);

                model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.CustomerID);
                model.AccTypes = ds.PopulateAccountTypes(passedmodel.CustomerID);
                model.Currencies = ds.PopulateCurrencies();

                model.catgories = ds.GetGatgories();
                model.Channels = ds.Channels();
                return View("Delete", model);
            }
            else
            {
                String userbranch = "";
                if (Session["deleleaccountresult"] != null)
                {
                    ViewBag.SuccessMessage = Session["deleleaccountresult"].ToString();
                    Session["deleleaccountresult"] = null;
                }

                userbranch = Session["user_branch"].ToString();
                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();
                return View("Delete", model);
            }
        }

        public ActionResult DeleteAction(CustomerRegBankinfo model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            model = ds.GetUserRegistrationData(model.CustomerID);
            if (model.AccountNumber == null)
            {
                Session["deleteerror"] = "This customer is not registered.";
            }
            model.Branches = ds.PopulateBranchs(model.BranchCode, model.CustomerID);
            model.AccTypes = ds.PopulateAccountTypes(model.CustomerID);
            model.Currencies = ds.PopulateCurrencies();
            //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
            String Accountnumber = "22" + model.BranchCode + model.AccountTypecode + "001" + model.AccountNumber;
            Session["accounttodeleteaccountfrom"] = Accountnumber;
            String response = ds.custregcheck2(Accountnumber, model.CategoryCode);
            if (response.Equals("This Account is Already exist"))
            {
                Session["modelCategoryCode"] = model.CategoryCode;
                return RedirectToAction(actionName: "deleteCustomerAccount", routeValues: new { Account = Accountnumber });
            }
            else
            {
                ModelState.AddModelError("", "Please Check Customer Information");
                TempData["Success"] = true;
                ViewBag.ResponseStat = "Successfully Sent";
                ViewBag.ResponseMSG = "Thank you for Contacting us";
            }
            return RedirectToAction("Delete");
        }

        public ActionResult deleteCustomerAccount(String Account)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();

            Session["Accountold"] = "";
            Session["Accountold"] = Account;
            String CategoryCode = Session["modelCategoryCode"].ToString();

            custinfo infomodel = ds.getcustinfo(Account.Substring(2, 3), Account.Substring(5, 5), Account.Substring(13), Account.Substring(10, 3), CategoryCode, Account);
            String name = infomodel.user_name;
            String username = infomodel.user_log;
            ViewBag.name = name;
            ViewBag.username = username;
            Session["Accountoldname"] = "";
            Session["Accountoldname"] = name;
            Session["Accountoldusername"] = "";
            Session["Accountoldusername"] = username;
            Session["modelCategoryCode"] = CategoryCode;


            String userbranch = Session["user_branch"].ToString();
            if (name != "")
            {
                model = ds.GetUserRegistrationData(username);

                model.Branches = ds.PopulateBranchs(model.BranchCode, username);
                model.AccTypes = ds.PopulateAccountTypes(username);
                model.Currencies = ds.PopulateCurrencies();
            }

            model.Branches = ds.PopulateBranchs(userbranch);
            model.AccTypes = ds.PopulateAccountTypes();
            model.Currencies = ds.PopulateCurrencies();
            model.catgories = ds.GetGatgories();


            return View(model);

        }

        [HttpPost]
        public ActionResult deleteCustomerAccount(CustomerRegBankinfo model, string command)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String CategoryCode = Session["modelCategoryCode"].ToString();
            model.CategoryCode = CategoryCode;

            ViewBag.name = Session["Accountoldname"].ToString();

            ViewBag.username = Session["Accountoldusername"].ToString();
            if (command == "Check")
            {
                String name = checkdeleteCustomerAccount(model);
                if (name != "No Customer Found")
                {
                    // do stuff  
                    ViewBag.msg = name;
                    return View(model);
                }
                else
                    ModelState.AddModelError("", name);
                return View(model);
            }
            else
                if (command == "Delete")
            {


                String message;
                //  account model;
                try
                {
                    String userbranch = Session["user_branch"].ToString();


                    model.Branches = ds.PopulateBranchs(userbranch);
                    model.AccTypes = ds.PopulateAccountTypes();
                    model.Currencies = ds.PopulateCurrencies();

                    var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                    var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                    var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                    if (selectedBranch != null)
                    {
                        selectedBranch.Selected = true;

                    }
                    if (selectedAccType != null)
                    {
                        selectedAccType.Selected = true;

                    }
                    if (selectedCurrency != null)
                    {
                        selectedCurrency.Selected = true;

                    }


                    if (ModelState.IsValidField("BranchCode") && ModelState.IsValidField("AccountTypecode") && ModelState.IsValidField("CurrencyCode") && ModelState.IsValidField("AccountNumber"))
                    {
                        //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                        String Accountnumber = "22" + model.BranchCode + model.AccountTypecode + "001" + model.AccountNumber;

                        String result2 = ds.deleteaccount(Session["Accountold"].ToString(), Accountnumber, CategoryCode);
                        custinfo customerinformations = ds.getcustinfo("", "", "", "", "", Session["Accountold"].ToString());
                        string response = core.sendpredefinedsms(customerinformations.user_id, model.AccountNumber ,"7", customerinformations.user_mobile);

                        String res = " " + Accountnumber.Substring(11, 7) + " : " + result2;

                        string custname = Session["Accountoldname"].ToString();//ds.getcustomerfullname(Accountnumber);
                        //string usershorthand = "11" + model.BranchCode + model.AccountNumber;
                        string usershorthand = model.AccountNumber;
                        string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                        ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Account link request", usershorthand + " - " + custname, DateTime.Now.ToString());

                        Session["deleleaccountresult"] = res;
                        return RedirectToAction("Delete");
                        // return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });

                    }
                    else
                    {
                        message = "All Fields are required ";
                        ModelState.AddModelError("", "Something is missing" + message);

                    }
                }
                catch (Exception ex)
                {
                    message = "Please Contact for Support";
                    ModelState.AddModelError("", "Something is missing" + message);

                }
                return View(model);
            }
            else
            {
                ModelState.AddModelError("", "Please check one of buttons");
                return View(model);
            }
        }


        [HttpPost]

        public String checkdeleteCustomerAccount(CustomerRegBankinfo model)
        {

            String message;
            //  account model;
            try
            {
                String userbranch = Session["user_branch"].ToString();


                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();

                var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                //     var selectedcategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                if (selectedBranch != null)
                {
                    selectedBranch.Selected = true;

                }
                if (selectedAccType != null)
                {
                    selectedAccType.Selected = true;

                }
                if (selectedCurrency != null)
                {
                    selectedCurrency.Selected = true;

                }
                //if (selectedcategory != null)
                //{
                //    selectedcategory.Selected = true;

                //}

                String CategoryCode = Session["modelCategoryCode"].ToString();
                model.CategoryCode = CategoryCode;
                if (ModelState.IsValidField("BranchCode") && ModelState.IsValidField("AccountTypecode") && ModelState.IsValidField("CurrencyCode") && ModelState.IsValidField("AccountNumber"))
                {

                    while (model.AccountNumber.ToString().Length != 7)
                    {
                        model.AccountNumber = "0" + model.AccountNumber;
                    }
                    //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                    String Accountnumber = "22" + model.BranchCode + model.AccountTypecode + "001" + model.AccountNumber;

                    string userid = ds.getCustIDFromAcc(Session["accounttodeleteaccountfrom"].ToString());
                    Boolean doseitbelongsto = ds.checkaccountbelongstouser(userid, Accountnumber);
                    if (doseitbelongsto)
                    {
                        String response = Connecttocore.GetCustinfo(Accountnumber);
                        JObject jobj = new JObject();
                        jobj = JObject.Parse(response);
                        dynamic result = jobj;

                        string responseStatus = result.responseStatus;
                        string responseMessage = result.responseMessage;
                        string bal = result.result;
                        string[] separators = { ",", ":" };
                        string value = bal;
                        string[] acc = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        String custname;
                        String custID;
                        String custphone;
                        String custAddress;

                        if (acc.Length >= 10)
                        {
                            custID = acc[1].ToString();
                            custname = acc[3].ToString();
                            custphone = acc[5].ToString();
                            custAddress = acc[7].ToString();

                            Session["custID"] = custID;
                            Session["custname"] = custname;
                            Session["custphone"] = custphone;

                            ViewBag.custname = custname;
                            return custname;
                            // return RedirectToAction(actionName: "newCustomerAccount", routeValues: new { Account = Accountnumber });
                        }
                        else
                        {
                            ModelState.AddModelError("", "Please Check Customer Information");
                        }
                    }
                    else
                    {
                        message = " this account : '" + model.AccountNumber + "' is not added to this specific users";
                        ModelState.AddModelError("", "Something is wrong" + message);
                        return "Account not added to this specific users";
                    }
                }
                else
                {
                    message = "All Fields are required ";
                    ModelState.AddModelError("", "Something is missing" + message);
                    return "No Customer Found";
                }
            }
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);
                return "No Customer Found";
            }

            return "No Customer Found";
        }

        public ActionResult CustomerAccounts(String Account)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            try
            {
                string response = Connecttocore.GetCustaccounts(Account);
                //"{'1':{'ACT_C_NAME':'¿¿¿¿ ¿¿¿¿¿ ¿¿¿¿ ¿¿¿¿¿¿¿¿','CURRENCY_C_CODE':'001','CUST_I_NO':'467','MOBILE_C_NO':'0','BRANCH_C_CODE':'004','ACT_C_TYPE':'20102'},'tranDateTime':'180118082930','NoOfAct':2,'2':{'ACT_C_NAME':'¿¿¿¿ ¿¿¿¿¿ ¿¿¿¿ ¿¿¿¿¿¿¿¿','CURRENCY_C_CODE':'001','CUST_I_NO':'82','MOBILE_C_NO':'0','BRANCH_C_CODE':'004','ACT_C_TYPE':'20105'},'uuid':'d0088690-368a-4737-a9e0-5f330add73c1','errormsg':'Successfully','errorcode':'1'}";//Connecttocore.GetCustaccounts(Account);
                JObject jobj = new JObject();
                jobj = JObject.Parse(response);
                dynamic result = jobj;
                List<addaccount> items = new List<addaccount>();
                string errormsg = result.errormsg;
                string errorcode = result.errorcode;
                string NoOfAct = result.NoOfAct;
                if (errorcode.Equals("1") && !NoOfAct.Equals("0"))
                {
                    int index = Convert.ToInt32(NoOfAct);
                    for (int i = 1; i <= index; i++)
                    {

                        try
                        {

                            JToken singlerow = result[i.ToString()];
                            JObject newObj = new JObject();
                            dynamic singleObj = singlerow;
                            String Branchname = singleObj.BRANCH_C_CODE;
                            String AccountTypename = singleObj.ACT_C_TYPE;// ds.getaccounttype(singleObj.ACT_C_TYPE);
                            String Currencyname = singleObj.CURRENCY_C_CODE;// ds.getcurrencyname(singleObj.CURRENCY_C_CODE);
                            String accno = singleObj.CUST_I_NO;
                            if (!Account.Substring(13).Equals(accno))
                            {
                                items.Add(new addaccount
                                {
                                    AccountID = i + 1,
                                    AccountNumber = singleObj.CUST_I_NO,
                                    AccountNumbercomplete = "13" + singleObj.BRANCH_C_CODE + singleObj.ACT_C_TYPE + singleObj.CURRENCY_C_CODE + singleObj.CUST_I_NO,
                                    Branch = ds.getbranchnameenglish(Branchname),
                                    AccountType = ds.getaccounttype(AccountTypename),
                                    Currency = ds.getcurrencyname(Currencyname),
                                    IsSelected = false,
                                });
                            }
                            Session["Accountold"] = Account;
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", "System Error");

                        }



                    }

                    accountsresult accountsresult = new accountsresult();
                    accountsresult.accountSelected = items;
                    return View(accountsresult);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "System Error");

            }
            return View();
        }
        [HttpPost]
        public ActionResult CustomerAccounts(accountsresult model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            String result = "", res = "";
            List<addaccount> lHob = new List<addaccount>();
            lHob = model.accountSelected;
            foreach (var item in lHob)
            {
                if (item.IsSelected == true)
                {
                    result = ds.addnewacount(Session["Accountold"].ToString(), item.AccountNumbercomplete, Session["modelCategoryCode"].ToString());
                    res += " " + item.AccountNumbercomplete + " : " + result;

                }
                Session["addaccountresult"] = res;
            }
            return RedirectToAction("Add");
        }


        public ActionResult Authorizer()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["authresult"] != null)
            {
                ViewBag.SuccessMessage = Session["authresult"].ToString();
                Session["authresult"] = null;
            }
            String branchcode = Session["user_branch"].ToString();
            List<pendingacts> customer = new List<pendingacts>();
            customer = ds.Pendingacounts(branchcode);
            return View(customer);
        }

        public ActionResult AuthorizeAll()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["authresult"] != null)
            {
                ViewBag.SuccessMessage = Session["authresult"].ToString();
                Session["authresult"] = null;
            }
            String branchcode = Session["user_branch"].ToString();
            Session["allpending"] = true;
            List<pendingacts> customer = new List<pendingacts>();
            customer = ds.AllPendingAccounts();
            return View(customer);
        }

        public ActionResult Details(int id, String act)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            actAuthorizationinfo model = new actAuthorizationinfo();
            Session["CustomerBranchCode"] = act.Substring(2, 3);
            List<actAuthorizationinfo> customer = new List<actAuthorizationinfo>();
            customer = ds.newactAuthorizationinfo(id.ToString(), act);

            Session["customer"] = customer;
            foreach (var item in customer)
            {
                model.Branch = item.Branch;
                model.AccountType = item.AccountType;
                model.Customername = item.Customername;
                model.Currency = item.Currency;
                model.Customeraccount = item.Customeraccount;
                model.completeact = item.completeact;
                model.userid = item.userid;

            }
            model.authsts = "true";
            model.rjtsts = "false";
            Session["model"] = model;
            return View(model);
        }

        public ActionResult Authorize(int id, String act)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int response = ds.updateAccount(id.ToString(), act, "A");
            if (response != -1)
            {
                actAuthorizationinfo model = new actAuthorizationinfo();
                model = (actAuthorizationinfo)Session["model"];
                string custname = model.Customername;

                //sending customer predefined sms
                //getting customer information
                custinfo customerinformations = ds.getcustinfobyid(id.ToString());
                string response2 = core.sendpredefinedsms(customerinformations.user_id, act.Substring(13), "4", customerinformations.user_mobile);
                //
                //string usershorthand = "11" + Session["CustomerBranchCode"].ToString() + model.Customeraccount;
                string usershorthand = model.Customeraccount;
                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Authorized account link", usershorthand + " - " + custname, DateTime.Now.ToString());

                Session["authresult"] = "Account Authorization Completed Successfuly";
                TempData["authorizedsuccess"] = "Account Authorization Completed Successfully.";
                //return RedirectToAction("Index", "Home", new { area = "" });
                if (Session["allpending"] != null)
                {
                    return RedirectToAction("AuthorizeAll");
                }
                else
                {
                    return RedirectToAction("Authorizer");
                }                
            }
            else
            {
                TempData["authorizedfail"] = "Account Authorization failed.";
                return RedirectToAction(actionName: "Details", routeValues: new { id = id, act = act });

                //return RedirectToAction("Details", id, act);
            }
        }
        public ActionResult Reject(int id, String act)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int response = ds.updateAccount(id.ToString(), act, "R");
            if (response != -1)
            {
                actAuthorizationinfo model = new actAuthorizationinfo();
                model = (actAuthorizationinfo)Session["model"];
                string custname = model.Customername;
                //string usershorthand = "11" + Session["CustomerBranchCode"].ToString() + model.Customeraccount;
                string usershorthand = model.Customeraccount;
                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Rejected account link", usershorthand + " - " + custname, DateTime.Now.ToString());

                Session["authresult"] = "Reject Completed Successfully";
                TempData["rejected"] = "Rejection Completed Successfully";
                // return RedirectToAction("Index", "Home", new { area = "" });
                return RedirectToAction("Authorizer");
            }
            else
            {
                return RedirectToAction(actionName: "Details", routeValues: new { id = id, act = act });

                //return RedirectToAction("Details", id, act);
            }
        }



        public ActionResult GetACC()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["addaccountresult"] != null)
            {
                ViewBag.SuccessMessage = Session["addaccountresult"].ToString();
                Session["addaccountresult"] = null;
            }
            CustomerRegBankinfo model = new CustomerRegBankinfo();
            String userbranch = Session["user_branch"].ToString();


            model.Branches = ds.PopulateBranchs(userbranch);
            model.AccTypes = ds.PopulateAccountTypes();
            model.Currencies = ds.PopulateCurrencies();
            model.catgories = ds.GetGatgories();

            //model.catgories.RemoveAt(0);
            return View(model);

        }
        [HttpPost]
        public ActionResult GetACC(CustomerRegBankinfo model)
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
            //  account model;
            try
            {
                String userbranch = Session["user_branch"].ToString();


                model.Branches = ds.PopulateBranchs(userbranch);
                model.AccTypes = ds.PopulateAccountTypes();
                model.Currencies = ds.PopulateCurrencies();
                model.catgories = ds.GetGatgories();
                //model.catgories.RemoveAt(0);
                var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                var selectedAccType = model.AccTypes.Find(p => p.Value == model.AccountTypecode.ToString());
                var selectedCurrency = model.Currencies.Find(p => p.Value == model.CurrencyCode.ToString());
                var selectedcategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                if (selectedBranch != null)
                {
                    selectedBranch.Selected = true;

                }
                if (selectedAccType != null)
                {
                    selectedAccType.Selected = true;

                }
                if (selectedCurrency != null)
                {
                    selectedCurrency.Selected = true;

                }
                if (selectedcategory != null)
                {
                    selectedcategory.Selected = true;

                }

                if (ModelState.IsValid)
                {
                    //String Accountnumber = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                    String Accountnumber = "22" + model.BranchCode + model.AccountTypecode + "001" + model.AccountNumber;
                    String response = ds.custregcheck2(Accountnumber, model.CategoryCode);
                    if (response.Equals("This Account is Already exist"))
                    {
                        Session["modelCategoryCode"] = model.CategoryCode;
                        return RedirectToAction(actionName: "CustomerAccounts", routeValues: new { Account = Accountnumber });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Please Check Customer Information");
                    }
                }
                else
                {
                    message = "All Fields are required ";
                    ModelState.AddModelError("", "Something is missing" + message);

                }
            }
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);

            }
            return View(model);
        }
    }
}