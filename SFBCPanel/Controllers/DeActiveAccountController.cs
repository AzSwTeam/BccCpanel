using SFBCpanel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;

namespace SFBCpanel.Controllers
{
    public class DeActiveAccountController : Controller
    {
        //
        // GET: /DeActiveAccount/

        DataSource ds = new DataSource();
        Connecttocore core = new Connecttocore();
        //
        // GET: /ActiveAccount/
        public ActionResult DeActiveCustomer()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["deresult"] != null)
            {
                ViewBag.SuccessMessage = Session["deresult"].ToString();
                Session["deresult"] = null;
            }
            Agent model = new Agent();
            String userbranch = Session["user_branch"].ToString();

            if (Session["statusresult"] != null)
            {
                ViewBag.SuccessMessage = Session["statusresult"].ToString();
                Session["statusresult"] = null;
            }

            Session["regmodel"] = model;
            return View(model);

        }

        [HttpPost]
        public ActionResult DeActiveCustomer(CustomerRegBankinfo model)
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


                if (ModelState.IsValidField(model.AccountNumber))
                {
                    custinfo infomodel = new custinfo();

                    String response;
                    String fullnumber = model.AccountNumber;
                    infomodel = ds.getcustinfo(model.BranchCode, model.AccountTypecode, model.AccountNumber, model.CurrencyCode, model.CategoryCode,fullnumber);
                    response = infomodel.lblconfirm;
                    if (response.Equals("This Account is Already exist"))
                    {
                        //String act = "13" + model.BranchCode + model.AccountTypecode + model.CurrencyCode + model.AccountNumber;
                        String act = model.AccountNumber;
                        Session["Account"] = act;
                        if (infomodel.status.ToString().Equals("A"))
                        {
                            int result = ds.updatecustomerusingact(act, "D");
                            if (result != -1)
                            {
                                string custname = ds.getcustomerfullname(act);
                                string customeraccount = custname;
                                string usershorSthand = "22" + act.Substring(2, 11).ToString();
                                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                                custinfo customerinformations = ds.getcustinfo("", "", "", "", "", model.AccountNumber);
                                string response2 = core.sendpredefinedsms(customerinformations.user_id,  act.Substring(2, 11).ToString() ,"6", customerinformations.user_mobile);
                                ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Deactivated customer", usershorSthand + " - " + custname, DateTime.Now.ToString());
                                String s = act.Substring(2,11).ToString();


                                Session["deresult"] = "The Customer Account " + s + " DeActivated Successfully";
                                //return RedirectToAction("Index", "Home", new { area = "" });
                                return RedirectToAction("DeActiveCustomer");
                            }
                        }
                        else if (infomodel.status.ToString().Equals("P"))
                        {

                            message = "This Customer Account Is Not Authorized";
                            ModelState.AddModelError("", message);
                            return View(model);
                        }

                        else if (infomodel.status.ToString().Equals("R"))
                        {
                            message = "This Customer Account Is Rejected";
                            ModelState.AddModelError("", message);
                            return View(model);

                        }

                        else if (infomodel.status.ToString().Equals("D"))
                        {
                            message = "This Customer Account Is Deleted or Deactivated";
                            ModelState.AddModelError("", message);
                            return View(model);


                        }
                        else if (infomodel.status.ToString().Equals("S"))
                        {
                            message = "This Customer Account Is Stoped";
                            ModelState.AddModelError("", message);
                            return View(model);




                        }


                    }
                    else
                    {
                        message = "Sorry this account Not Registered ";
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
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);

            }
            return View(model);
        }

        [HttpPost]
        public ActionResult DeActiveCustomerprocess(Agent passedmodel)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Agent model = new Agent();
            if (passedmodel.agent_code != null)
            {
               // model = new CustomerRegBankinfo();
                model = new Agent();
                String userbranch = Session["user_branch"].ToString();
               // model = ds.GetAgentRegistrationData(passedmodel.agent_code);
                model = ds.GetAgentRegistrationData(passedmodel.group);

                //model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.agent_code);
                //model.AccTypes = ds.PopulateAccountTypes(passedmodel.Branch);
                //model.Currencies = ds.PopulateCurrencies(model.CurrencyCode);

                //model.catgories = ds.GetGatgories();
                //model.Channels = ds.Channels();
                if (model.agent_name != null)
                {
                    String message = "Loaded Agent Data Successfully";
                    Session["statusresult"] = message;
                }
                return View("DeActiveCustomer", model);
            }
            else
            {
                String userbranch = "";
                //if (Session["addaccountresult"] != null)
                //{
                String message = " Can not Loaded Agent Data Successfully";
                Session["statusresult"] = message;
                //Session["addaccountresult"] = null;
               // }

                //userbranch = Session["user_branch"].ToString();
                //model.Branches = ds.PopulateBranchs(userbranch);
                //model.AccTypes = ds.PopulateAccountTypes();
                //model.Currencies = ds.PopulateCurrencies();
                //model.catgories = ds.GetGatgories();
                return View("DeActiveCustomer", model);
            }
            

        }


        [HttpPost]
        public ActionResult DeActiveAgentprocess(SFBCPanel.Models.Agent passedmodel)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Agent model = new Agent();
            if (passedmodel.agent_code != null)
            {
                // model = new CustomerRegBankinfo();
                model = new Agent();
                String userbranch = Session["user_branch"].ToString();
                // model = ds.GetAgentRegistrationData(passedmodel.agent_code);
                model = ds.GetAgentRegistrationData(passedmodel.group);

                //model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.agent_code);
                //model.AccTypes = ds.PopulateAccountTypes(passedmodel.Branch);
                //model.Currencies = ds.PopulateCurrencies(model.CurrencyCode);

                //model.catgories = ds.GetGatgories();
                //model.Channels = ds.Channels();
                if (model.agent_name != null)
                {
                    String message = "Loaded Agent Data Successfully";
                    Session["statusresult"] = message;
                }
                return View("DeActiveCustomer", model);
            }
            else
            {
                String userbranch = "";
                //if (Session["addaccountresult"] != null)
                //{
                String message = " Can not Loaded Agent Data Successfully";
                Session["statusresult"] = message;
                //Session["addaccountresult"] = null;
                // }

                //userbranch = Session["user_branch"].ToString();
                //model.Branches = ds.PopulateBranchs(userbranch);
                //model.AccTypes = ds.PopulateAccountTypes();
                //model.Currencies = ds.PopulateCurrencies();
                //model.catgories = ds.GetGatgories();
                return View("DeActiveCustomer", model);
            }


        }

    }
}
