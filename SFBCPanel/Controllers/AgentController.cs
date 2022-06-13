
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
using System.Web.Script.Serialization;

namespace SFBCPanel.Controllers
{
    public class AgentController : Controller
    {
        // GET: Agent

        DataSource ds = new DataSource();
       

        public ActionResult CreateAgent()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["user_roleid"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Agent model = new Agent();
            //model.Branches = ds.PopulateBranchs();
            
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }

            List<SelectListItem> AgentType = new List<SelectListItem>();
            AgentType.Add(new SelectListItem { Text = "AgentType", Value = "AgentType" });
            AgentType.Add(new SelectListItem { Text = "Corporate", Value = "Corporate" });
            AgentType.Add(new SelectListItem { Text = "Commercial register", Value = "commercial register " });
            
            model.Agent_Type = AgentType;
            //model.Agent_Group = AgentGroup;
            model.Agent_Group = ds.GetGroupName();

            //model.UserName = Session["user_name"].ToString();
            //model.RoleId = Session["user_roleid"].ToString();

            model.agents = ds.GetAllAgent();
           



            return View(model);

        }



        [HttpPost]
        public ActionResult CreateAgent(  string agent_code, string agentType, string agentGroup, string name, string delegator_name, string phone_no)
        {

            Connecttocore core = new Connecttocore();
            if ( int.Parse(Session["user_roleid"].ToString() ) == 1)
            {

                int groupid = ds.getgroupid(agentGroup);
                //int agentid = ds.getagentusernameid(name);
                if (ds.checkadminagentcodeavailability(agent_code))
                {
                    Boolean res = ds.SubmitCreateAgent(agent_code,name, phone_no, delegator_name, agentType, groupid);
                    if (res.Equals(true))
                    {


                        Agent model = new Agent();
                       // model = (Agent)Session["model"];
                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Create Agent / Agent registration", agent_code + " - " + name, DateTime.Now.ToString());

                        /////generate pass
                        resetpass restmodel = new resetpass();
                        List<resetpass> result = new List<resetpass>();
                        result = ds.Resetpassword(agent_code);
                        custinfo customerinformations = ds.getagentinfo(agent_code);
                        string password = "";
                        foreach (var item in result)
                        {
                            
                                password = item.pass;
                                
                        }
                            
                        //string msg = "Your Account temporery password is : "+password;
                        string msg = "تم إعادة تعين كلمه المرور الخاص بك. ويمكنك الدخول عن طريق كلمة السر : " + password + " .";
                        //string response = core.SendSMS( password,"3", customerinformations.phone);

                        string response = core.SendSMS(msg, customerinformations.phone);
                        // string response = "{\"Response\":\"{\\\"success\\\":true,\\\"info\\\":\\\"unexpected_error\\\",\\\"details\\\":null}\",\"Request\":{\"flag\":\"Internetbanking\",\"Message\":\"تم إعادة تعين كلمه المرور الخاص بك. ويمكنك الدخول عن طريق كلمة السر : 68940957 .\",\"Authentication\":\"Card\",\"Channel\":\"InternetBanking\",\"lang\":1,\"uuid\":\"ba4d3c30-350f-44f7-8e84-4400430eb204\",\"Phone_No\":null}}";
                        JObject jobj = new JObject();
                        jobj = JObject.Parse(response);
                        dynamic result1 = jobj;

                        var errorCode = result1.errorcode;
                        var errormsg = result1.errormsg;
                        string ress = result1.Response;
                        JObject jobj2 = new JObject();
                        jobj2 = JObject.Parse(ress);
                        dynamic result2 = jobj2;
                        // var Status = result.success;
                        var Status = result2.success;

                        if (Status == "true")
                        {
                            TempData["Success"] = true;
                            ViewBag.ResponseStat = "Successful";
                            ViewBag.ResponseMSG = "Password sent to customer via sms successfully";
                            ViewBag.SuccessMessage = "Password sent to customer via SMS.";
                            TempData["successful"] = "Password sent to customer via sms successfully";
                           
                        }
                        else
                        {
                            TempData["Success"] = true;
                            ViewBag.ResponseStat = "Not Successful";
                            ViewBag.ResponseMSG = "Faild to send password sms, please try again.";
                            ViewBag.SuccessMessage = "Message was not sent to customer, Please try again.";
                            TempData["failed"] = "Failed to send password sms, please try again.";
                          
                        }

                        ////// end genarate pass

                        String message = "Agents Added Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("CreateAgent", "Agent");
                    }
                    else
                    {
                        String message = " Agent Can Not Add Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("CreateAgent");
                    }
                }
                else
                {
                    String message = "Agent Code already exist";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent");
                }
            }


            else
            {
                String message = "User don't have permission to  Add agent";
                     Session["agentresult"] = message;
                return RedirectToAction("CreateAgent");
            }
        }



        [HttpGet]
        public ActionResult Edit(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }


            Agent model;
           model = ds.getAgentInfo(id);

            return View(model);
        }



        [HttpGet]
        public ActionResult SMS()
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

            List<SelectListItem> AgentType = new List<SelectListItem>();
            AgentType.Add(new SelectListItem { Text = "For All", Value = "For All" });
            AgentType.Add(new SelectListItem { Text = "Some Agent", Value = "Some Agent" });

            Session["profilelist"] = null;
            Session["menu_category"] = null;
            model.Agent_Type = AgentType;
            model.agents = ds.GetAllAgent();
            
            Session["AllAgent"] = model.agents;


            //model = ds.getAgentInfo(id);

            return View(model);
        }



        [HttpPost]
        public ActionResult SMS( string agenttype , string message)
        {
            Agent model = new Agent();
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            model.agents = (List<Agent>)Session["AllAgent"];
            //List<SelectListItem> AgentType = new List<SelectListItem>();
            //AgentType.Add(new SelectListItem { Text = "For All", Value = "For All" });
            //AgentType.Add(new SelectListItem { Text = "Some Agent", Value = "Some Agent" });


            //model.Agent_Type = AgentType;
            var selectedcategory = model.Agent_Type.Find(p => p.Value == model.agenttype.ToString());
            if (selectedcategory != null)
            {
                selectedcategory.Selected = true;
            }
            if (model.agenttype != null)
            {
                Session["profilelist"] = true;
                Session["menu_category"] = model.agenttype;
                List<pageparameter> items = new List<pageparameter>();
                // items = data.PopulateProfilemangement(model.agenttype);
                 items= ds.GetAllAgentP();

                model.pages = items;
                return View(model);
            }
            return View(model);
        }


        public ActionResult CPanelSMS()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["addmessage"] != null)
            {
                ViewBag.SuccessMessage = Session["addmessage"].ToString();
                Session["addmessage"] = null;

            }
            Session["profilelist"] = null;
            Session["menu_category"] = null;

            List<SelectListItem> AgentType = new List<SelectListItem>();
            AgentType.Add(new SelectListItem { Text = "Select Agent", Value = "Select Agent" });
            AgentType.Add(new SelectListItem { Text = "For All", Value = "For All" });
            AgentType.Add(new SelectListItem { Text = "Some Agent", Value = "Some Agent" });

            CPanel_ProfileManagement model = new CPanel_ProfileManagement();
            
            model.catgories = AgentType;
            return View(model);
        }


        [HttpPost]
        public ActionResult CPanelSMS(CPanel_ProfileManagement model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            List<SelectListItem> AgentType = new List<SelectListItem>();
            AgentType.Add(new SelectListItem { Text = "Select Agent", Value = "Select Agent" });
            AgentType.Add(new SelectListItem { Text = "For All", Value = "For All" });
            AgentType.Add(new SelectListItem { Text = "Some Agent", Value = "Some Agent" });
            model.catgories = AgentType;
            var selectedcategory = model.catgories.Find(p => p.Value == model.menu_category.ToString());
            if (selectedcategory != null)
            {
                selectedcategory.Selected = true;
            }
            if (model.menu_category != null)
            {
                Session["profilelist"] = true;
                Session["menu_category"] = model.menu_category;
                List<pageparameter> items = new List<pageparameter>();
                items = ds.PopulateSendSMS(model.menu_category);

                model.pages = items;
                return View(model);
            }
            return View(model);
        }


        [HttpPost]
        public ActionResult SendMessage(CPanel_ProfileManagement model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            String result = "", res = "";
            String message;
            
            try
            {
                List<SelectListItem> AgentType = new List<SelectListItem>();
                AgentType.Add(new SelectListItem { Text = "Select Agent", Value = "Select Agent" });
                AgentType.Add(new SelectListItem { Text = "For All", Value = "For All" });
                AgentType.Add(new SelectListItem { Text = "Some Agent", Value = "Some Agent" });
                model.catgories = AgentType;
                List<pageparameter> lHob = new List<pageparameter>();
                List<pageparameter> lHob2 = new List<pageparameter>();
                Boolean ress = false;
                if (model.menu_category == "Some Agent")
                {

                   // List<pageparameter> lHob = new List<pageparameter>();
                    lHob = model.pages;
                    foreach (var item in lHob)
                    {
                        if (item.IsSelected == true)
                        {


                            lHob2.Add(new pageparameter()
                            {
                                agent_code = item.agent_code,
                                agent_name = item.agent_name,
                                agenttype = item.agenttype,
                                delegator_name = item.delegator_name,



                            });



                            //result = ds.cpanel_addnewprofile(model.profilename, item.menuid, item.menuparentid);
                            // res += " " + item.menuname + " : " + result;
                            //Session["addprofileresult"] = "Message Send to Some Agent Successfully";
                        }
                    }

                         ress = ds.Message(lHob2 , model.message);

                    //}

                    if (ress.Equals(true))
                    {
                        Session["addmessage"] = "Message Send to Some Agent Successfully";
                        return RedirectToAction("CPanelSMS");

                    }
                   
                }
                else
                { 
                    List<pageparameter> items = new List<pageparameter>();
                    lHob2 = ds.GetAllAgentP();

                   

                    ress = ds.Message(lHob2,model.message);
                    if (ress.Equals(true))
                    {
                        Session["addmessage"] = "Message Send to All Agent Successfully";
                        return RedirectToAction("CPanelSMS");
                    }
                       
                }
            }
            catch (Exception ex)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);
            }
            return View("CPanelSMS", model);
        }



        [HttpPost]
        public ActionResult Edit(string group_id, string agent_name , string phone_no ,string agent_code)
        {
            //if (Session["user_name"] == null)
            //{
            //    return RedirectToAction("Login", "Login");
            //}
            //if (Session["user_department"] == null)
            //{
            //    return RedirectToAction("Login", "Login");
            //}
            //updatemodel.department_code = id;
            //updatemodel.department_code_no = id;
            //ModelState.Clear();
            //if (ModelState.IsValid)
            //{
            //    int _records = ds.Updatedepartment(updatemodel);
            //    if (_records > 0)
            //    {
            //        TempData["Success"] = updatemodel.department_name + "  department updated successfuly";


            //        return RedirectToAction("Departments");
            //    }
            //    else
            //    {
            //        ModelState.AddModelError("", "Can Not Update");
            //    }
            //}
            //else
            //{
            //    ModelState.AddModelError("", "All Information Required");
            //}
            //return View(updatemodel);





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

                Boolean res = ds.update_Agent(group_id,agent_name,phone_no,agent_code);
                if (res.Equals(true))
                {

                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Update Agent/ Agent registration", agent_name + " - " + group_id + " - " + phone_no, DateTime.Now.ToString());

                    message = "Agents  Updated Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent", "Agent");
                }
                else
                {
                    message = " Agent Group Can Not Updated Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent");
                }
            }


            else
            {
                message = " User don't have permission to  Update Agent";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgent");
            }
        }




        public ActionResult CreateAgentsAccount()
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
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }


            model.bankname = ds.GetBanksName();

            model.agentsName = ds.AgentName();
            

            model.agentsAcc = ds.GetAllAgentAccount();

            //CreateAgentsAccount = ds.GetAllAgentAccount();
            //Session["CreateAgentsAccount"] = CreateAgentsAccount;


            return View(model);

        }

        [HttpPost]
        public ActionResult CreateAgentsAccount(string agent_name, string bank_name, string card, string account)
        {
            

            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                string bankid = ds.getbankid(bank_name);
                string agentid = ds.getagentid(agent_name);
                if (ds.checkadminagentaccountavailability(account) || ds.checkadminagentcardavailability(card))
                {
                    Boolean res = ds.SubmitCreateAgentAccount(bankid, agentid, card, account);
                    if (res.Equals(true))
                    {

                        Agent model = new Agent();
                        
                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Create  Agent Account/ Agent registration", agent_name + " - " + bank_name, DateTime.Now.ToString());


                        String message = "Agents Account Added Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("CreateAgentsAccount", "Agent");
                    }
                    else
                    {
                        String message = " Agent Account Can Not Add Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("CreateAgentsAccount");
                    }
                }


                else
                {
                    String message = " Agent Account or Card  already exist ";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount");
                }
            }

            else
            {
                String message = "User don't have permission to  Add agent Account";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgentsAccount");
            }
        }


       public ActionResult DeActiveAgent()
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
                return View("DeActiveAgent", model);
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
                return View("DeActiveAgent", model);
            }


        }
        [HttpGet]
        public ActionResult AgentGroup()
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
            
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }

            List<Agent> AgentGroup = new List<Agent>();
           
            AgentGroup = ds.GetAgentGroup();

            Session["AgentGroup"] = AgentGroup;
            
            return View(model);
        }
       

        [HttpPost]
        public ActionResult AgentGroup(string Name, string Quantity)
        {
           
           Agent model = new Agent();


            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                if (ds.checkadmingroupnameavailability(Name))
                {

                    Boolean res = ds.SetAgentGroup(Name, Quantity);
                    if (res.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Create Group / Agent registration", Name + " - " + Quantity, DateTime.Now.ToString());


                        String message = "Agents Group Added Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("AgentGroup", "Agent");
                    }
                    else
                    {
                        String message = " Agent Group Can Not Add Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("AgentGroup");
                    }
                }


                else
                {
                    String message = " Agent Group Name already exist";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup");
                }
            }
            else
            {
                String message = "User don't have permission to  Add Group";
                Session["agentresult"] = message;
                return RedirectToAction("AgentGroup");
            }

            
        }


        public ActionResult ShareType()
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
           

            List<SelectListItem> Periodshareagent = new List<SelectListItem>();
            Periodshareagent.Add(new SelectListItem { Text = "select period", Value = "select period" });
            Periodshareagent.Add(new SelectListItem { Text = "Daily", Value = "Daily" });
            Periodshareagent.Add(new SelectListItem { Text = "Twice aweek", Value = "Twice aweek" });
            Periodshareagent.Add(new SelectListItem { Text = "Weekly", Value = "Weekly" });
            Periodshareagent.Add(new SelectListItem { Text = "Not Assign", Value = "Not Assign" });

           // model.GroupShareAgent = Groupshareagent;
            model.GroupShareAgent = ds.GetGroupName();
            model.PeriodShareAgent = Periodshareagent;

            List<Agent> shareagent = new List<Agent>();
           
            
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }

          

            shareagent = ds.GetShareAgent();
            Session["shareagent"] = shareagent;

            
            return View(model);
        }

        [HttpPost]
        public ActionResult ShareType(string group, string period)
        {

            Agent model = new Agent();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                int groupid = ds.getgroupid(group);
                if (ds.checkadminasharetypeavailability(groupid))
                {


                    Boolean res = ds.SetShareAgent(group, period);
                    if (res.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, "Create Share Type / Agent registration", group + " - " + period, DateTime.Now.ToString());


                        String message = "Share Type Added Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ShareType", "Agent");
                    }
                    else
                    {
                        String message = "Share Type Can Not Add Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ShareType");
                    }
                }
                else
                {
                    String message = "Share Type already exist";
                    Session["agentresult"] = message;
                    return RedirectToAction("ShareType");
                }

            }


            else
            {
                String message = "User don't have permission to  Add Share Type";
                Session["agentresult"] = message;
                return RedirectToAction("ShareType");
            }

            }
               

        

        
        [HttpPost]
        public ActionResult ScheduleInsertDate(string fromdate, string group, string period)
        {

            string formatedFromDate = DateTime.Parse(fromdate).ToString("dd-MMM-yy");
            
            string[] words1 = formatedFromDate.Split(' ');
            formatedFromDate = words1[0];
          
            Agent model = new Agent();
            List<Agent> Schedulestartdate = new List<Agent>();
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                int groupid = ds.getgroupid(group);
                if (ds.checkadminaschedulegroupavailability(groupid))
                {


                    //string formatedFromDate = "";

                    //formatedFromDate = DateTime.Parse(fromdate).ToString();

                    string formatedLastDate = ""; int num = 0;
                    if (period == "Daily")
                    {
                        num = 1;
                    }
                    if (period == "Weekly")
                    {
                        num = 7;
                    }
                    if (period == "Twice aweek")
                    {
                        num = 14;
                    }
                    if (period == "Monthly")
                    {
                        num = 30;
                    }


                    formatedLastDate = DateTime.Parse(fromdate) .AddDays(num).ToString("dd-MMM-yy");

                    //string[] FromDate = formatedFromDate.Split(' ');
                    string[] LastDate = formatedLastDate.Split(' ');
                    formatedLastDate = LastDate[0];


                    //int group_id = ds.getgroupid(Group);

                   // Boolean res = ds.Setscheduleinsertdate(FromDate[0], LastDate[0], groupid, period);
                    Boolean res = ds.Setscheduleinsertdate(formatedFromDate, formatedLastDate, groupid, period);
                    if (res.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Create Schedule Group / Agent registration", group + " - " + period, DateTime.Now.ToString());

                        String message = "Schedule Group Added Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ScheduleInsertDate");

                    }
                    else
                    {
                        String message = " Schedule Group Can Not Add Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ScheduleInsertDate");
                    }
                }


                else
                {
                    String message = " Schedule Group already exist";
                    Session["agentresult"] = message;
                    return RedirectToAction("ScheduleInsertDate");


                }


            }


            else
            {
                String message = " User don't have permission to  Add Schedule Group";
                Session["agentresult"] = message;
                return RedirectToAction("ScheduleInsertDate");
            }
            

        }


        public ActionResult ScheduleInsertDate()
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


            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }


            List<SelectListItem> Periodshareagent = new List<SelectListItem>();
            Periodshareagent.Add(new SelectListItem { Text = "select period", Value = "-" });
            Periodshareagent.Add(new SelectListItem { Text = "Daily", Value = "Daily" });
            Periodshareagent.Add(new SelectListItem { Text = "Weekly", Value = "Weekly" });
            Periodshareagent.Add(new SelectListItem { Text = "Twice aweek", Value = "Twice aweek" });
            Periodshareagent.Add(new SelectListItem { Text = "Monthly", Value = "Monthly" });
            Periodshareagent.Add(new SelectListItem { Text = "Not Assign", Value = "Not Assign" });


            model.GroupShareAgent = ds.GetGroupName();
            model.PeriodShareAgent = Periodshareagent;

            List<Agent> scheduleinsertdate = new List<Agent>();
            

            scheduleinsertdate = ds.Getscheduleinsertdate();
            Session["scheduleinsertdate"] = scheduleinsertdate;


            return View(model);
        }


        public ActionResult AgentAuthorization()
        {
            
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }

            
            String departmentcode = Session["user_department"].ToString();

            List<Agent> agent_Auth = new List<Agent>();
            agent_Auth = ds.PendingAgent();
           

            return View(agent_Auth);
        }



        public ActionResult Authorize(string agentcode, String agentname)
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

               

                Boolean response = ds.update_CreateAgent_A(agentcode);  //'U to A '


                if (response.Equals(true))
                {
                    Agent model = new Agent();


                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Agent Authorization/ Agent registration", agentcode + " - " + agentname, DateTime.Now.ToString());

                    string message = "Agent Authorization Completed Successfuly";
                    Session["agentresult"] = message;

                    return RedirectToAction("AgentAuthorization");
                }
                else
                {
                    string message = "Agent Authorization failed.";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentAuthorization");
                }
            }

            else
            {
                string message = "User don't have permission to Authorize Agent.";
                Session["agentresult"] = message;
                return RedirectToAction("AgentAuthorization");
            }
        }



        public ActionResult GroupAuthorization()
        {

            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }


            String departmentcode = Session["user_department"].ToString();

            List<Agent> group_Auth = new List<Agent>();
            group_Auth = ds.PendingGroup();


            return View(group_Auth);
        }



        public ActionResult GroupAuthorize(string group, int id)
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



                Boolean response = ds.activegroup(id);  //'U to A '


                if (response.Equals(true))
                {
                    Agent model = new Agent();


                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Group Authorization/ Agent registration", id + " - " + group, DateTime.Now.ToString());

                    string message = "Group Authorization Completed Successfuly";
                    Session["agentresult"] = message;

                    return RedirectToAction("GroupAuthorization");
                }
                else
                {
                    string message = "Group Authorization failed.";
                    Session["agentresult"] = message;
                    return RedirectToAction("GroupAuthorization");
                }
            }

            else
            {
                string message = "User don't have permission to Authorize Group.";
                Session["agentresult"] = message;
                return RedirectToAction("GroupAuthorization");
            }
        }


        public ActionResult TransactionReport()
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
           

            model.banks = ds.GetBanksName();
        

            List<Agent> agentreport = new List<Agent>();
        

            agentreport = ds.GetAgentTransactionReport();
            Session["TRagentreport"] = agentreport;

            // Session["Printcreditapitransactions"] = Printcreditapitransactions;
            return View(model);
        }

        [HttpPost]
        public ActionResult TransactionReport(string fromdate, string todate, string agent_code, string bank)
        {
            Agent model = new Agent();
            model.banks = ds.GetBanksName();
            string bank_id = "";
            List<Agent> agentreport = new List<Agent>();
            if (bank != "All")
            {
                 bank_id = ds.getbankid(bank);
            }
            else
            {
                 bank_id = "All";
            }

            agentreport = ds.FilterGetAgentTransactionReport( fromdate , todate,agent_code ,bank_id);
            Session["TRagentreport"] = agentreport;

            return View(model);

        }


       


        public ActionResult DeleteAgent(string id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {



                Boolean _record = ds.deleteAgent(id);
                if (_record.Equals(true))
                {


                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " delete Agent/ Agent registration", id , DateTime.Now.ToString());

                    String message = "Agent deleted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent", "Agent");
                }
                else
                {
                    String message = " Agent Can Not Delete";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize delete Agent .";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgent");
            }

        }

        public ActionResult DeactivateAgent(string id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {


                Boolean _record = ds.update_CreateAgent_D(id);
                if (_record.Equals(true))
                {

                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " deactive Agent/ Agent registration", id, DateTime.Now.ToString());

                    String message = "Agent Deactiveted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent", "Agent");
                }
                else
                {
                    String message = " Agent Can not deactivate ";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize deactivate Agent . ";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgent");
            }

            }
       

        public ActionResult ActivateAgent(string id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.update_CreateAgent_A(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " active Agent/ Agent registration", id, DateTime.Now.ToString());


                    String message = "Agent Activeted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent", "Agent");
                }
                else
                {
                    String message = "Agent Can not Activate ";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgent");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize activate Agent . ";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgent");
            }

        }




        public ActionResult DeleteAgentAcc(int id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                Boolean _record = ds.deleteAgentAcc(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " delete Agent  account/ Agent registration", id.ToString() , DateTime.Now.ToString());


                    String message = "Agent Account deleted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount", "Agent");
                }
                else
                {
                    String message = " Agent Account Can Not Delete";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize delete Agent .";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgentsAccount");
            }

        }

        public ActionResult DeactivateAgentAcc(int id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                Boolean _record = ds.update_CreateAgentAcc_D(id);
                if (_record.Equals(true))
                {

                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " deactivate Agent  account/ Agent registration", id.ToString(), DateTime.Now.ToString());

                    String message = "Agent Account Deactiveted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount", "Agent");
                }
                else
                {
                    String message = " Agent  Account Can not deactivate ";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize deactivate Agent Account. ";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgentsAccount");
            }

        }

        public ActionResult ActivateAgentAcc(int id)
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
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                Boolean _record = ds.update_CreateAgentAcc_A(id);
                if (_record.Equals(true))
                {

                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " activate Agent  account/ Agent registration", id.ToString(), DateTime.Now.ToString());

                    String message = "Agent Account Activeted Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount", "Agent");
                }
                else
                {
                    String message = "Agent Account Can not Activate ";
                    Session["agentresult"] = message;
                    return RedirectToAction("CreateAgentsAccount");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize activate Agent Account.";
                Session["agentresult"] = message;
                return RedirectToAction("CreateAgentsAccount");
            }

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
            PdfPTable tableLayout = new PdfPTable(7);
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

            float[] headers = { 25, 24, 25, 30, 30,30 ,30};  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top


            //List<Agent> tranreport = new List<Agent>();
            //tranreport = (List<Agent>)Session["agentreport"];

            List<Agent> allagent = ds.GetAllAgent();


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
            Paragraph Title2 = new Paragraph(" All Agents Registeration",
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
                Colspan = 7,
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
                Colspan = 7,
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
                Colspan = 4,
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
                Colspan = 7,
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
            AddCellToHeader(tableLayout, "agent Type");
            AddCellToHeader(tableLayout, "Group");
            AddCellToHeader(tableLayout, "Agent Code");
            AddCellToHeader(tableLayout, "Agent Name");
            AddCellToHeader(tableLayout, "phone");
            AddCellToHeader(tableLayout, "delegator_name");
            AddCellToHeader(tableLayout, "Status");


            ////Add body




            foreach (var user in allagent)
            {

                AddCellToBody(tableLayout, user.agentType);
                AddCellToBody(tableLayout, user.group);
                AddCellToBody(tableLayout, user.agent_code);
                AddCellToBody(tableLayout, user.agent_name);
                AddCellToBody(tableLayout, user.phone);
                AddCellToBody(tableLayout, user.delegator_name);
                AddCellToBody(tableLayout, user.status);

            }

            return tableLayout;
        }



        public FileResult CreateTranPdf()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("UserReport" + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(9);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_Tran_To_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_Tran_To_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 45, 24, 30, 30, 30, 30, 30,30,30 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top


            //List<Agent> tranreport = new List<Agent>();
            //tranreport = (List<Agent>)Session["agentreport"];

            List<Agent> alltran = (List <Agent>)Session["TRagentreport"];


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
            Paragraph Title2 = new Paragraph(" All Transaction fro All Agent",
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
                Colspan = 9,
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
                Colspan = 9,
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
                Colspan = 5,
                PaddingRight = 10,
                Border = 0,
                PaddingBottom = 10,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_LEFT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            {
                Colspan = 4,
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
                Colspan = 9,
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
            AddCellToHeader(tableLayout, "Date");
            AddCellToHeader(tableLayout, "Agent Code");
            AddCellToHeader(tableLayout, "Agent Name");
            AddCellToHeader(tableLayout, "From Account");
            AddCellToHeader(tableLayout, "To Account");
            AddCellToHeader(tableLayout, "Bank Name");
            AddCellToHeader(tableLayout, "Amount");
            AddCellToHeader(tableLayout, "Tran Reference");
            AddCellToHeader(tableLayout, "Status");


            ////Add body




            foreach (var user in alltran)
            {

                AddCellToBody(tableLayout, user.date);
                AddCellToBody(tableLayout, user.agent_code);
                AddCellToBody(tableLayout, user.agent_name);
                AddCellToBody(tableLayout, user.fromaccount);
                AddCellToBody(tableLayout, user.toaccount);
                AddCellToBody(tableLayout, user.bank_name);
                AddCellToBody(tableLayout, user.amount);
                AddCellToBody(tableLayout, user.tranreference);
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



        public ActionResult DeleteGroup(int id)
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

            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                //Boolean _record = ds.deletegroup(id);
                

                int agentscount = ds.getcpanelagentcount(id);
                if (agentscount > 0)
                {
                    String message = " group Can Not Deleted while inculde agent ";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup");
                }
                else
                {
                    //Boolean record = ds.deletegroupschedule(id);
                    Boolean _record = ds.deletegroup(id);
                    if (_record.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Delete Group/ Agent registration", id.ToString(), DateTime.Now.ToString());

                        String message = "group deleted Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("AgentGroup", "Agent");
                    }
                
                    return RedirectToAction("AgentGroup", "Agent");
                }
                    
          }
            else
            {
                String message = "User don't have permission to Authorize delete Group ";
                Session["agentresult"] = message;
                return RedirectToAction("AgentGroup", "Agent");
            }


            //////



        }

        public ActionResult DeleteGroupSchedule(int id)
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

            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                //Boolean _record = ds.deletegroup(id);


                //int agentscount = ds.getcpanelagentcount(id);
                //if (agentscount > 0)
                //{
                //    String message = " group Can Not Deleted while inculde agent ";
                //    Session["agentresult"] = message;
                //    return RedirectToAction("AgentGroup");
                //}
                //else
                //{
                    Boolean _record = ds.deletegroupschedule(id);
                   // Boolean _record = ds.deletegroup(id);
                    if (_record.Equals(true))
                    {

                        model.UserName = Session["user_name"].ToString();
                        model.RoleId = Session["user_roleid"].ToString();
                        model.UserId = Session["UserId"].ToString();
                        model.UserStatus = Session["user_status"].ToString();


                        string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                        ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Delete Group Schedule/ Agent registration", id.ToString(), DateTime.Now.ToString());

                        String message = "group  Schedule deleted Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ScheduleInsertDate", "Agent");
                    }

                else
                {
                    String message = "Can not delete group  Schedule  ";
                    Session["agentresult"] = message;
                    return RedirectToAction("ScheduleInsertDate", "Agent");
                }

            }
            else
            {
                String message = "User don't have permission to Authorize delete Group ";
                Session["agentresult"] = message;
                return RedirectToAction("ScheduleInsertDate", "Agent");
            }


            //////



        }

        public ActionResult ActiveGroup(int id)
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
           
            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {

                Boolean _record = ds.activegroup(id);
                if (_record.Equals(true))
                {

                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Active Group/ Agent registration", id.ToString() , DateTime.Now.ToString());

                    String message = "Activate  group Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup", "Agent");
                }
                else
                {
                    String message = "group Can not Activated Successfully ";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup");
                }
            }
            else
            {
                String message = " User don't have permission to Authorize Activate Group ";
                Session["agentresult"] = message;
                return RedirectToAction("AgentGroup");
            }

        }

        public ActionResult DeActiveGroup(int id)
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

            if (int.Parse(Session["user_roleid"].ToString()) == 1)
            {
                Boolean _record = ds.deactivegroup(id);
                if (_record.Equals(true))
                {
                    model.UserName = Session["user_name"].ToString();
                    model.RoleId = Session["user_roleid"].ToString();
                    model.UserId = Session["UserId"].ToString();
                    model.UserStatus = Session["user_status"].ToString();


                    string admindepartment = ds.getdepartmentnameenglish(Session["user_department"].ToString());
                    ds.insertadminslog(model.UserId, model.UserName, admindepartment, model.RoleId, model.UserStatus, " Deactive Group/ Agent registration", id.ToString(), DateTime.Now.ToString());

                    String message = "Deactivate  group Successfully";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup", "Agent");
                }
                else
                {
                    String message = "group Can not Deactivated Successfully ";
                    Session["agentresult"] = message;
                    return RedirectToAction("AgentGroup");
                }
            }
            else
            {
                String message = "User don't have permission to Authorize Deactivate Group  ";
                Session["agentresult"] = message;
                return RedirectToAction("AgentGroup");
            }

        }


        public ActionResult DeleteShareType(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            // int records = ds.deleteBank(bankcode);
            // string deleteresponse = Connecttocore.delete_bank(id);
            string deleteresponse = "{ \"code\": 0, \"message\": \"\", \"data\": { \"id\": 25}, \"dateTime\": 1644421628601}";
            JObject delete_bank = new JObject();
            delete_bank = JObject.Parse(deleteresponse);
            dynamic result = delete_bank;
            //string info = result.data.ToString();
            //JObject jInfo = new JObject();
            //jInfo = JObject.Parse(info);
            //dynamic Data = jInfo;

            int responseCode = result.code;
            if (responseCode == 0)
            {

                //Boolean _record = ds.deletesharetype(id);
                //if (_record.Equals(true))
                //{
                //    // TempData["successdelete"] = "Group deleted successfully";
                //    String message = "Share Type deleted Successfully";
                //    Session["agentresult"] = message;
                //    return RedirectToAction("ShareType", "Agent");
                //}
                //else
                //{
                //    String message = " Share Type Can Not Deleted ";
                //    Session["agentresult"] = message;
                //    return View("ShareType");
                //}


                /////
                ///

                int agentscount = ds.getcpanelagentcount(id);
                if (agentscount > 0)
                {
                    String message  = "Share Type Cannot be deleted while containing Agents";
                     Session["agentresult"] = message;
                    return RedirectToAction("ShareType");
                }
                else
                {

                    Boolean _record = ds.deletesharetype(id);
                    if (_record.Equals(true))
                    {
                        // TempData["successdelete"] = "Group deleted successfully";
                        String message = "Share Type deleted Successfully";
                        Session["agentresult"] = message;
                        return RedirectToAction("ShareType", "Agent");
                    }
                    else
                    {
                        String message = " Share Type Can Not Deleted ";
                        Session["agentresult"] = message;
                        return View("ShareType");
                    }

                    //int record = ds.deletecpanelprofilemapping(id);
                    //int records = ds.deletecpanelprofile(id);
                    //if (records > 0)
                    //{
                    //    String message = "Share Type deleted successfully";
                    //    Session["agentresult"] = message;
                    //    return RedirectToAction("ShareType","Agent");
                    //}
                    //else
                    //{
                    //    ModelState.AddModelError("", "Can Not Delete");
                    //    return View("ShareType", "Agent");
                    //}
                }


                //////


            }
            else
            {
                String message = " group Can Not Deleted ";
                Session["agentresult"] = message;
                return View("AgentGroup");
            }

        }

    }
}
