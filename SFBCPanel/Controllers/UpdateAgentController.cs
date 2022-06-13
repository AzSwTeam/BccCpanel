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
    public class UpdateAgentController : Controller
    {
        // GET: UpdateAgent
        DataSource ds = new DataSource();

        //
        // GET: /UpdateCustomer/
        [HttpGet]
        public ActionResult AgentInfo()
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
            
           

            if (Session["agentinfo"] != null)
            {
                ViewBag.SuccessMessage = Session["agentinfo"].ToString();
                Session["agentinfo"] = null;
            }


             model.AgentGroups = ds.GetGroupName();
           

            return View(model);
        }

        [HttpPost]
        public ActionResult AgentInfo(string group)
        {
            if(Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            Agent model = new Agent();

            string message;

            model = ds.GetAgentRegistrationData(group);

            Session["resultagentinfo"] = model;


            //if (ModelState.IsValid)

            //{
            //    Agent infomodel = new Agent();
            //    //String fullaccount = model.AccountNumber;
            //    //String response;

            //}
            return RedirectToAction("Detials", "UpdateAgent");
        }

        [HttpPost]
        public ActionResult GetAgentData(Agent model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }



            string message;

            model = ds.GetAgentRegistrationData(model.group);



            return RedirectToAction("AgentInfo", model);
        }

        [HttpPost]
        public ActionResult AgentInfoprocess(Agent passedmodel)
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
            if (passedmodel.id != null)
            {
                model = new Agent();
                String userbranch = Session["user_branch"].ToString();
               // model = ds.GetUserRegistrationData(passedmodel.id);
                model = ds.GetAgentRegistrationData(passedmodel.group);
                //model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.placeholder);
                //model.AccTypes = ds.PopulateAccountTypes(passedmodel.placeholder);
                //model.Currencies = ds.PopulateCurrencies();

                //model.catgories = ds.GetGatgories();
                //model.Channels = ds.Channels();
                return View("AgentInfo", model);
            }
            else
            {
                //String userbranch = "";
                //if (Session["addaccountresult"] != null)
                //{
                //ViewBag.SuccessMessage = Session["addaccountresult"].ToString();
                String message = "Can not load Group Name";
                Session["Agentinfo"] = message;
                ///}

                //userbranch = Session["user_branch"].ToString();
                //model.Branches = ds.PopulateBranchs(userbranch);
                //model.AccTypes = ds.PopulateAccountTypes();
                //model.Currencies = ds.PopulateCurrencies();
                //model.catgories = ds.GetGatgories();
               return RedirectToAction("AgentInfo", model);
            }
        }

        public ActionResult Detials()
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

            

            model = (Agent)Session["resultagentinfo"];

            return View(model);
        }
        public ActionResult Update(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["agentinfo"] != null)
            {
                ViewBag.SuccessMessage = Session["agentinfo"].ToString();
                Session["agentinfo"] = null;
            }

            Agent model = new Agent();
            model = (Agent)Session["resultagentinfo"];
           

            return View(model);
        }
        [HttpPost]
        public ActionResult Update(int id , string quantity)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            //model.Channels = ds.Channels();
             Agent model = new Agent();
             String message = "";

            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean res = ds.update_Group(id,quantity);
                if (res.Equals(true))
                {
                   
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Update Group/ Agent registration", id + " - " + quantity, DateTime.Now.ToString());

                    message = "Agents Group Updated Successfully";
                    Session["agentinfo"] = message;
                    return RedirectToAction("AgentGroup", "Agent");
                }
                else
                {
                     message = " Agent Group Can Not Updated Successfully";
                    Session["agentinfo"] = message;
                    return RedirectToAction("AgentInfo");
                }
            }


            else
            {
                 message = " User don't have permission to  Update Group";
                Session["agentinfo"] = message;
                return RedirectToAction("AgentInfo");
            }

           // return View(model);
        }
        public ActionResult Delete(String userid)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            custinfo model = new custinfo();
            String message = "";
            model = (custinfo)Session["resultcustinfo"];
            int result = ds.Updatecustomer("DE", model);
            if (result != -1)
            {
                string custname = model.user_name;
                //Customerinfopass customer = ds.GetAgentinfoData(model.user_id);
                //string usershorSthand = "23" + customer.BranchCode + customer.AccountNumber;
                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                // ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Deleted customer", usershorSthand + " - " + custname, DateTime.Now.ToString());

                Session["deletestatus"] = "These Customer Account has been Deleted";
                return RedirectToAction("CustInfo");
            }
            else
            {
                message = "Problems";
                ModelState.AddModelError("", message);

            }


            return View(model);
        }
    }
}