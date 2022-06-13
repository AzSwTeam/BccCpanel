using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json.Linq;
using SFBCPanel.Models;
using SIBCPanel.Context;

namespace SFBCpanel.Controllers
{

    //old
    public class CustomerReportController : Controller
    {
        DataSource ds = new DataSource();
        //
        // GET: /CustomerReport/
        public ActionResult CustomersReport()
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
            String userbranch = Session["user_branch"].ToString();


            model.Branches = ds.PopulateBranchs();
            model.catgories = ds.GetGatgories();
            model.CustomerStatus = ds.PopulateCustStatus();

            Session["CustReport"] = model;

            return View(model);
        }

        [HttpPost]
        public ActionResult CustomersReport(Custreport model)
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

                string formatedFromDate = DateTime.Parse(model.fromdate).ToString();
                string formatedtodate = DateTime.Parse(model.todate).ToString();
                string[] words1 = formatedFromDate.Split(' ');
                formatedFromDate = words1[0];
                words1 = formatedtodate.Split(' ');
                formatedtodate = words1[0];
                model.Branches = ds.PopulateBranchs();
                model.catgories = ds.GetGatgories();
                model.CustomerStatus = ds.PopulateCustStatus();

                var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                var selectedCategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                var selectedStatus = model.CustomerStatus.Find(p => p.Value == model.StatusCode.ToString());

                if (selectedBranch != null)
                {
                    selectedBranch.Selected = true;

                }
                if (selectedCategory != null)
                {
                    selectedCategory.Selected = true;

                }
                if (selectedStatus != null)
                {
                    selectedStatus.Selected = true;

                }


                if (ModelState.IsValid)
                {
                    List<Custreport> accass = new List<Custreport>();

                    accass = ds.GetBranchUsersComplete(model.BranchCode, model.CategoryCode, model.StatusCode, formatedFromDate, formatedtodate);
                    if (accass.Count > 0)
                    {
                        if (model.BranchCode == "000")
                        {
                            Session["Branchname"] = "All Branches";
                        }
                        else
                        {
                            Session["Branchname"] = ds.getbranchnameenglish(model.BranchCode);
                        }

                        //if (model.BranchCode != "0")
                        //    //Session["Branchname"] = ds.getbranchnameenglish(model.BranchCode);
                        //else
                        //    Session["Branchname"] = "All Branches";
                        Session["BranchUsers"] = accass;
                        return RedirectToAction("ViewReport");
                    }


                    else
                    {
                        message = "No Customer Registered";
                        ModelState.AddModelError("", message);
                        return View(model);
                    }
                }
                else
                {
                    message = "Please Contact us for Support";
                    ModelState.AddModelError("", "Something is missing" + message);
                    return View(model);
                }

            }
            catch (Exception e)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);
                return View(model);
            }
        }


        public ActionResult CardAuthouization()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            Custreport model = new Custreport();
            List<CustomerTransferReportViewModel> CardAuthorization = new List<CustomerTransferReportViewModel>();
            // actions = data.getactionslog();
            CardAuthorization.Add(new CustomerTransferReportViewModel()
            {
                agent_code = "AB123",
                companyname = "AZ company",
                cardname = "AZ technology",
                submitiondate = "02/01/2022 12:16:59 PM",
                status = "Active",


            });
            Session["CardAuthorization"] = CardAuthorization;
            return View(model);
        }

        public ActionResult UpcomingShareDrivers()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            CustomerTransferReportViewModel model = new CustomerTransferReportViewModel();
            List<CustomerTransferReportViewModel> UpComingShareDrivers = new List<CustomerTransferReportViewModel>();
           

            UpComingShareDrivers = ds.UpComingShareDriver();
            Session["UpComingShareDrivers"] = UpComingShareDrivers;
            return View(model);
        }
        public ActionResult Gateoperator()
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

            CustomerTransferReportViewModel model = new CustomerTransferReportViewModel();
            List<CustomerTransferReportViewModel> UpComingShareDrivers = new List<CustomerTransferReportViewModel>();
          

            UpComingShareDrivers = ds.GateOperator();

          Session["UpComingShareDrivers"] = UpComingShareDrivers;
            return View(model);
        }


        public ActionResult Edit(string carplate)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
         
            Boolean res = ds.UpdateGateOperator( carplate);
            if (res.Equals(true))
            {
                String message = "change status In Successfully";
                Session["agentresult"] = message;

                return RedirectToAction("Gateoperator");
            }
            else
            {
                String message = "can not change status In Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("Gateoperator");
            }

            //return RedirectToAction("Gateoperator", "CustomersReport");
            //return View(model);
        }



        public ActionResult backoperate()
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
            CustomerTransferReportViewModel model = new CustomerTransferReportViewModel();
            List<CustomerTransferReportViewModel> UpComingShareDrivers = new List<CustomerTransferReportViewModel>();


            UpComingShareDrivers = ds.BackOperator();
            Session["UpComingShareDrivers"] = UpComingShareDrivers;
            return View(model);
        }


        public ActionResult EditBack( string carplate)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean res = ds.UpdateBackOperator(carplate);
            if (res.Equals(true))
            {
                String message = "change status Out Successfully";
                Session["agentresult"] = message;

                return RedirectToAction("backoperate");
            }
            else
            {
                String message = "can not change status Out Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("backoperate");
            }

            //return RedirectToAction("backoperate", "CustomersReport");
           // return View(model);
        }

        public ActionResult UpcomingShares()
        {


            if (Session["agentresult"] != null)
            {
                ViewBag.SuccessMessage = Session["agentresult"].ToString();
                Session["agentresult"] = null;
            }
            Custreport model = new Custreport();

            model.transactions_names = ds.GetGroupName();

            List<CustomerTransferReportViewModel> upcommingshare = new List<CustomerTransferReportViewModel>();

            List<CustomerTransferReportViewModel> upcommingsharenonasign = new List<CustomerTransferReportViewModel>();
            List<CustomerTransferReportViewModel> addshare = new List<CustomerTransferReportViewModel>();
            addshare = (List<CustomerTransferReportViewModel>)Session["addupcommingshare"];
            upcommingshare = ds.upcomingshare();
            upcommingsharenonasign = ds.upcomingsharenonasign();
            addshare = ds.AddShare();
            Session["upcommingshares"] = upcommingshare;
            Session["upcommingsharesnonasign"] = upcommingsharenonasign;
            Session["addupcommingshare"] = addshare;
            return View(model);

        }


      
        public ActionResult UpdateAddShare()
        {
            Custreport model = new Custreport();

            //model.transactions_names = ds.GetGroupName();
            //Boolean res = ds.SubmitAddShare(id, name, group, share, period, nextshare);

            List<CustomerTransferReportViewModel> upcommingshare = new List<CustomerTransferReportViewModel>();

            

            //List<CustomerTransferReportViewModel> addshare = new List<CustomerTransferReportViewModel>();
            //addshare = (List<CustomerTransferReportViewModel>)Session["addupcommingshare"];


            //Boolean res = ds.UpdateAddShare( addshare);
            Boolean res = ds.UpdateAddShare();
            if (res.Equals(true))
            {
                String message = "Up Coming Share  send Successfully";
                Session["agentresult"] = message;

                return RedirectToAction("UpcomingShares");
            }
            else
            {
                String message = "Up Coming Share  Can Not send Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("UpcomingShares");
            }
            //Session["upcommingshares"] = upcommingshare;
            //Session["upcommingsharesnonasign"] = upcommingsharenonasign;

            // return View(model);
            return RedirectToAction("UpcomingShares");

        }



        [HttpGet]
        public ActionResult Add(string id, string name, string group, string share, string period, string nextshare)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            //Agent model;
            //Agent model1 = new Agent();
            Custreport model = new Custreport();
           

            Boolean res = ds.SubmitAddShare(id, name, group, share, period, nextshare);
            if (res.Equals(true))
            {


                return RedirectToAction("UpcomingShares");
            }
            else
            {
                String message = " Add Share Can Not Add Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("UpcomingShares");
            }
         
        }




        //[HttpGet]
        //public ActionResult Delete(string id, string name, string group, string share, string period, string nextshare)
        //{
        //    if (Session["user_name"] == null)
        //    {
        //        return RedirectToAction("Login", "Login");
        //    }
        //    if (Session["user_department"] == null)
        //    {
        //        return RedirectToAction("Login", "Login");
        //    }
        //    //Agent model;
        //    //Agent model1 = new Agent();
        //    Custreport model = new Custreport();
        //    List<CustomerTransferReportViewModel> addshare = new List<CustomerTransferReportViewModel>();
        //    addshare.(new CustomerTransferReportViewModel
        //    {
        //        agent_code = id,
        //        name = name,
        //        agent_group = group,
        //        share = share,
        //        Period = period,
        //        nextshare = nextshare



        //    });
        //    Session["addupcommingshare"] = addshare;
        //    // model = ds.getuserdata(id);
        //    //String userdepartment = Session["user_department"].ToString();
        //    return RedirectToAction("UpcomingShares");
        //    //return View(model);
        //}


        [HttpGet]
        public ActionResult Delete(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            //Agent model;
            //Agent model1 = new Agent();
            Custreport model = new Custreport();
           


            Boolean res = ds.DeleteTemp(id);
            if (res.Equals(true))
            {


                return RedirectToAction("UpcomingShares");
            }
            else
            {
                String message = "Can Not Delete Successfully";
                Session["agentresult"] = message;
                return RedirectToAction("UpcomingShares");
            }
            //Session["addupcommingshare"] = addshare;
            // model = ds.getuserdata(id);
            //String userdepartment = Session["user_department"].ToString();
            //return RedirectToAction("UpcomingShares");
            //return View(model);
        }






        public ActionResult ViewSettlement_TransactionsReport()
        {

            //    List<UsersMangementViewModel> accas = new List<UsersMangementViewModel>();
            //    accas = (List<UsersMangementViewModel>)Session["CustomerLog"];
            //    Session["customerscount"] = accas.Count;

            //    return View(accas);




            ////
            ///
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            CustSettreport model = new CustSettreport();

            List<CustSettreport> accas = new List<CustSettreport>();
            accas = ds.GetSettlement_Transactions();

            Session["SettlementLog"] = accas;

            // return RedirectToAction("ViewCustomerReport");
            return View(accas);

        }


        public ActionResult ViewSettlement_TransactionsDetails(string settlement_file)
        {

            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            //string[] words = customerid

            //string settfile = Request.Params["Settlement_File"];
            List<CustSettreport> details = new List<CustSettreport>();
            details = ds.GetSettlement_Transactions_Report_Details(settlement_file);
            //customer.linkedAccounts = ds.GetCustomerLinkedAccounts(biller_name);

            Session["SettlementDetailsLog"] = details;
            Session["settlement_file"] = settlement_file;
            // customer.channels = ds.GetCustomerChannels(biller_name);
            return View(details);
        }

        public ActionResult ViewSettlement_TempsDetails(string settlement_file)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            //string[] words = customerid

            CustSettreport customer = new CustSettreport();
            List<CustSettreport> tempsdetails = new List<CustSettreport>();
            tempsdetails = ds.GetSettlement_Temps_Report_Details(settlement_file);
            //customer.linkedAccounts = ds.GetCustomerLinkedAccounts(biller_name);
            Session["SettlementTempsLog"] = tempsdetails;
            // customer.channels = ds.GetCustomerChannels(biller_name);
            return View(tempsdetails);
        }


        public JsonResult FilterDateSettlement_Transactions_Report(string fromdate, string todate)
        {
            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');
            List<CustSettreport> GetSettlement_Transactions = new List<CustSettreport>();
            GetSettlement_Transactions = ds.TotalSettlement_TransactionsPerDate(readyfromdate[0], readytodate[0]);

            Session["SettlementLog"] = GetSettlement_Transactions;

            JsonResult data = Json(new { data = GetSettlement_Transactions }, JsonRequestBehavior.AllowGet);
            return data;
        }



        public JsonResult FilterAccountSettlement_Transactions_Report(string fromaccount, string toaccount)
        {
            //string formatedFromDate = DateTime.Parse(fromaccount).ToString();
            //string formatedtodate = DateTime.Parse(fromaccount).ToString(
            //string[] readyfromdate = formatedFromDate.Split(' ');
            //string[] readytodate = formatedtodate.Split(' ');

            List<CustSettreport> GetSettlement_Transactions = new List<CustSettreport>();
            //string settfile = Request.Params["Settlement_File"];
            string settlement_file = Session["settlement_file"].ToString();


            GetSettlement_Transactions = ds.TotalSettlement_TransactionsPerAccount(settlement_file, fromaccount, toaccount);

            Session["SettlementLog"] = GetSettlement_Transactions;

            JsonResult data = Json(new { data = GetSettlement_Transactions }, JsonRequestBehavior.AllowGet);
            return data;
        }

        public ActionResult CustomersCountReport()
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
            String userbranch = Session["user_branch"].ToString();


            model.Branches = ds.PopulateBranchs();
            model.catgories = ds.GetGatgories();
            model.CustomerStatus = ds.PopulateCustStatus();

            Session["CustReport"] = model;

            return View(model);
        }


        [HttpPost]
        public ActionResult CustomersCountReport(Custreport model)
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

                string formatedFromDate = DateTime.Parse(model.fromdate).ToString();
                string formatedtodate = DateTime.Parse(model.todate).ToString();
                string[] words1 = formatedFromDate.Split(' ');
                formatedFromDate = words1[0];
                words1 = formatedtodate.Split(' ');
                formatedtodate = words1[0];
                model.Branches = ds.PopulateBranchs();
                model.catgories = ds.GetGatgories();
                model.CustomerStatus = ds.PopulateCustStatus();

                //var selectedBranch = model.Branches.Find(p => p.Value == model.BranchCode.ToString());
                var selectedCategory = model.catgories.Find(p => p.Value == model.CategoryCode.ToString());
                var selectedStatus = model.CustomerStatus.Find(p => p.Value == model.StatusCode.ToString());

                //if (selectedBranch != null)
                //{
                //    selectedBranch.Selected = true;

                //}
                //if (selectedCategory != null)
                //{
                //    selectedCategory.Selected = true;

                //}
                //if (selectedStatus != null)
                //{
                //    selectedStatus.Selected = true;

                //}


                if (ModelState.IsValid)
                {
                    List<Custreport> accass = new List<Custreport>();

                    accass = ds.GetBranchUsers(model.BranchCode, model.CategoryCode, model.StatusCode, formatedFromDate, formatedtodate);
                    if (accass.Count > 0)
                    {
                        if (model.BranchCode == "000")
                        {
                            Session["Branchname"] = "All Branches";
                        }
                        else
                        {
                            Session["Branchname"] = ds.getbranchnameenglish(model.BranchCode);
                        }

                        //if (model.BranchCode != "0")
                        //    //Session["Branchname"] = ds.getbranchnameenglish(model.BranchCode);
                        //else
                        //    Session["Branchname"] = "All Branches";
                        Session["BranchUsersCount"] = accass;
                        return RedirectToAction("ViewCountReport");
                    }


                    else
                    {
                        message = "No Customer Registered";
                        ModelState.AddModelError("", message);
                        return View(model);
                    }
                }
                else
                {
                    message = "Please Contact us for Support";
                    ModelState.AddModelError("", "Something is missing" + message);
                    return View(model);
                }

            }
            catch (Exception e)
            {
                message = "Please Contact for Support";
                ModelState.AddModelError("", "Something is missing" + message);
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult IssueDispute(CustomerTransferReportViewModel model)
        {
            CustomerTransferReportViewModel detailedtransaction = (CustomerTransferReportViewModel)Session["detailedtransaction"];
            detailedtransaction.TranID = Session["transactionid"].ToString();
            detailedtransaction.Comment = model.Comment;
            detailedtransaction.selected_dispute = model.selected_dispute;
            int disputeresult = ds.InsertDispute(detailedtransaction, Session["user_name"].ToString());
            if (disputeresult != -1)
            {
                TempData["disputecreated"] = "dispute created";
                detailedtransaction.dispute_id = disputeresult.ToString();
                int commentresult = ds.InsertComment(detailedtransaction, Session["user_name"].ToString());
            }

            return RedirectToAction("Disputes", "CustomerReport");
        }


        [HttpPost]
        public ActionResult UpdateDispute(CustomerTransferReportViewModel model)
        {
            string dispute_id = Session["disputetoedit"].ToString();
            model.dispute_id = dispute_id;
            model.Comment = model.Comment;
            model.selected_action = model.selected_action;
            model.TranStatus = ds.GetActionStatus(model.selected_action);
            int commentinsertresult = ds.InsertActionComment(model, Session["user_name"].ToString());
            if (commentinsertresult != -1)
            {
                ds.UpdateDispute(dispute_id, Session["user_name"].ToString());
                TempData["disputecreated"] = "Action logged.";
            }

            return RedirectToAction("Disputes", "CustomerReport");
        }

        public ActionResult Disputes()
        {
            List<Dispute> disputes = new List<Dispute>();
            disputes = ds.GetAllDisputes();
            return View(disputes);
        }


        public ActionResult DisputeDetails(string dispute_id)
        {
            //getting dispute details data
            Dispute dispute_details = new Dispute();
            dispute_details = ds.GetDispute(dispute_id);
            //getting dispute comments
            dispute_details.Comments = ds.GetDisputeComments(dispute_id);
            Session["disputetoedit"] = dispute_id;

            //getting transaction data
            CustomerTransferReportViewModel transaction = ds.GetTransactionDetails(dispute_details.TRANSACTIONID);
            transaction.dispute_reasons = ds.GetDisputeReasons();
            transaction.dispute_actions = ds.GetDisputeActions();
            List<SelectListItem> dispute_action_list = new List<SelectListItem>();
            foreach (Dispute_Action_Model action in transaction.dispute_actions)
            {
                dispute_action_list.Add(new SelectListItem
                {
                    Value = action.id,
                    Text = action.action
                });
            }
            transaction.dispute_actions_list = dispute_action_list;

            //setting transaction model fields based on which transactions type it is
            dynamic requestdata = JObject.Parse(transaction.TranFullReq);
            dynamic responsedata = JObject.Parse(transaction.TranFullResp);
            if (requestdata.PAN != null)
            {
                //accounttocard
                transaction.TranToAccount = requestdata.PAN;
                transaction.TranFromAccount = requestdata.Fromaccount;
                transaction.TranReqAmount = requestdata.tranamount;
                transaction.PAN = requestdata.PAN;
                transaction.TranFromAccount = requestdata.Fromaccount;
                //transaction.CustomerName = requestdata.customerName;
                transaction.ResponseStatus = responsedata.responseStatus;
                transaction.RRN = responsedata.RRN;
                string word = responsedata.status;
                string[] words = word.Split(':');
                transaction.FT = words[1];
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            else
            {
                //accounttoaccount
                transaction.TranFromAccount = requestdata.accountfrom;
                transaction.TranToAccount = requestdata.accountto;
                //transaction.Customername = requestdata.FromAccountName;
                //transaction.CustomerName = requestdata.recipientName;
                transaction.ResponseStatus = responsedata.status;
                if (responsedata.status != "")
                {
                    if (transaction.ResponseStatus.ToString() != "00")
                    {
                        string word = transaction.ResponseStatus;
                        string[] words = word.Split(':');
                        transaction.FT = words[1];
                    }
                }
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            Session["detailedtransaction"] = transaction;
            Session["dispute_details"] = dispute_details;
            return View(transaction);
        }

        [HttpGet]
        public ActionResult EPort()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult EPort(EPortReceipt receipt)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            EPortReceipt filledreceipt = ds.GetEPortReceipt(receipt.tran_payserviceid);
            if (filledreceipt.tran_bankode != null)
            {
                Session["eport_receipt"] = filledreceipt;
                return RedirectToAction("GetEPortReceipt", "CustomerReport");
            }
            else
            {
                string message = "No receipt found";
                ModelState.AddModelError("", message);
                return View(filledreceipt);
            }
        }

        public ActionResult GetEPortReceipt()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            EPortReceipt receipt = new EPortReceipt();
            receipt = (EPortReceipt)Session["eport_receipt"];
            return View(receipt);
        }

        [HttpPost]
        public ActionResult CustomersReportprocess(Custreport passedmodel)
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
            if (passedmodel.Branch != null)
            {
                model = new Custreport();
                String userbranch = Session["user_branch"].ToString();
                model = ds.GetCustomerReportData(passedmodel.Branch);
                model.catgories = ds.GetGatgories();
                model.CustomerStatus = ds.PopulateCustStatus(passedmodel.Branch);
                model.Branches = ds.PopulateBranchs(model.BranchCode, passedmodel.Branch);
                model.catgories = ds.GetGatgories();
                //model.catgories.RemoveAt(0);
                return View("CustomersReport", model);
            }
            else
            {
                String userbranch = Session["user_branch"].ToString();


                model.Branches = ds.PopulateBranchs(userbranch);
                model.catgories = ds.GetGatgories();
                model.CustomerStatus = ds.PopulateCustStatus();

                Session["CustReport"] = model;

                return View("CustomersReport", model);
            }
        }

        public ActionResult CustomersRegistrationReport(Custreport model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            string adminbranch = Session["user_branch"].ToString();
            List<Custreport> customers = ds.getbranchcustomers(adminbranch);
            return View(customers);
        }

        public ActionResult ViewReport()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            List<Custreport> accass = new List<Custreport>();
            accass = (List<Custreport>)Session["BranchUsers"];
            ViewBag.Total = accass.Count;
            ViewBag.Date = DateTime.Now.ToString("dd-MMM-yyyy");
            //  ViewBag.Username = DateTime.Now.ToString("HH:mm:ss");
            ViewBag.Time = DateTime.Now.ToString("HH:mm:ss");
            ViewBag.Branchname = Session["Branchname"].ToString();
            Session["totalcustomer"] = accass.Count;
            return View(accass);
        }

        public ActionResult ViewCountReport()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            List<Custreport> accass = new List<Custreport>();
            accass = (List<Custreport>)Session["BranchUsersCount"];
            ViewBag.Total = accass.Count;
            ViewBag.Date = DateTime.Now.ToString("dd-MMM-yyyy");
            //  ViewBag.Username = DateTime.Now.ToString("HH:mm:ss");
            ViewBag.Time = DateTime.Now.ToString("HH:mm:ss");
            ViewBag.Branchname = Session["Branchname"].ToString();
            Session["totalcustomer"] = accass.Count;
            return View(accass);
        }

        public ActionResult CreditAPIReport()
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
            model.Branches = ds.PopulateBranchs();

            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "All", Value = "All" });
            transaction_names_list.Add(new SelectListItem { Text = "AccountToCardTransfer", Value = "AccountToCardTransfer" });
            transaction_names_list.Add(new SelectListItem { Text = "To Bank Customer Transfer", Value = "To Bank Customer Transfer" });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "All", Value = "All" });
            transactions_statuses.Add(new SelectListItem { Text = "Successful", Value = "Secussfully" });
            transactions_statuses.Add(new SelectListItem { Text = "Failed", Value = "Failed" });

            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;

            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();
            // List<CustomerTransferReportViewModel> Printcreditapitransactions = new List<CustomerTransferReportViewModel>();
            //Printcreditapitransactions = ds.Printcreditapitransactions("000", "All", "All", "All");
            Session["creditapitransactions"] = creditapitransactions;

            // Session["Printcreditapitransactions"] = Printcreditapitransactions;
            return View(model);
        }

        public ActionResult TransactionDetails(string TransactionID)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            string[] words2 = TransactionID.Split('?');
            TransactionID = words2[0];
            Session["transactionid"] = TransactionID;

            //getting transaction details
            CustomerTransferReportViewModel transaction = ds.GetTransactionDetails(TransactionID);
            transaction.dispute_reasons = ds.GetDisputeReasons();
            transaction.dispute_actions = ds.GetDisputeActions();
            List<SelectListItem> dispute_action_list = new List<SelectListItem>();
            foreach (Dispute_Action_Model action in transaction.dispute_actions)
            {
                dispute_action_list.Add(new SelectListItem
                {
                    Value = action.id,
                    Text = action.action
                });
            }
            // this is dispute actions list retrival #2
            //transaction.dispute_actions_list = dispute_action_list;
            //setting transaction model fields based on which transactions type it is
            dynamic requestdata = JObject.Parse(transaction.TranFullReq);
            dynamic responsedata = JObject.Parse(transaction.TranFullResp);
            if (requestdata.PAN != null)
            {
                //accounttocard
                transaction.TranToAccount = requestdata.PAN;
                transaction.TranFromAccount = requestdata.Fromaccount;
                transaction.TranReqAmount = requestdata.tranamount;
                transaction.PAN = requestdata.PAN;
                transaction.TranFromAccount = requestdata.Fromaccount;
                //transaction.CustomerName = requestdata.customerName;
                transaction.ResponseStatus = responsedata.responseStatus;
                transaction.RRN = responsedata.RRN;
                string word = responsedata.status;
                string[] words = word.Split(':');
                transaction.FT = words[1];
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            else
            {
                //accounttoaccount
                transaction.TranFromAccount = requestdata.accountfrom;
                transaction.TranToAccount = requestdata.accountto;
                //transaction.Customername = requestdata.FromAccountName;
                //transaction.CustomerName = requestdata.recipientName;
                transaction.ResponseStatus = responsedata.status;
                if (responsedata.status != "")
                {
                    if (transaction.ResponseStatus != null)
                    {
                        if (transaction.ResponseStatus.ToString() != "00")
                        {
                            string word = transaction.ResponseStatus;
                            string[] words = word.Split(':');
                            transaction.FT = words[1];
                        }
                    }
                }
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            Session["detailedtransaction"] = transaction;
            return View(transaction);
        }

        [HttpGet]
        public JsonResult DateFilteredCreditAPIReport(string fromdate, string todate)
        {
            string formatedFromDate = DateTime.Parse(fromdate).ToString().Substring(0, 10);
            string formatedtodate = DateTime.Parse(todate).ToString().Substring(0, 10);

            List<CustomerTransferReportViewModel> creditapitransactions = ds.DateFilteredGetCreditAPITransaction(formatedFromDate, formatedtodate);
            foreach (CustomerTransferReportViewModel transaction in creditapitransactions)
            {
                dynamic requestdata = JObject.Parse(transaction.TranFullReq);
                dynamic responsedata = JObject.Parse(transaction.TranFullResp);
                transaction.TranFromAccount = requestdata.Fromaccount;
                transaction.PAN = requestdata.PAN;
                transaction.TranReqAmount = requestdata.tranamount;
                transaction.ResponseStatus = responsedata.responseStatus;
                transaction.RRN = responsedata.RRN;
                string word = responsedata.status;
                string[] words2 = word.Split(':');
                transaction.FT = words2[1];
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
                //transaction.CustomerName = requestdata.customerName;
            }

            JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
            return data;
        }

        public ActionResult TransactionsInfo()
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
            model.Branches = ds.PopulateBranchs();

            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "All", Value = "All" });
            transaction_names_list.Add(new SelectListItem { Text = "AccountToCardTransfer", Value = "AccountToCardTransfer" });
            transaction_names_list.Add(new SelectListItem { Text = "To Bank Customer Transfer", Value = "To Bank Customer Transfer" });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "All", Value = "All" });
            transactions_statuses.Add(new SelectListItem { Text = "Successful", Value = "Secussfully" });
            transactions_statuses.Add(new SelectListItem { Text = "Failed", Value = "Failed" });

            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;

            List<CustomerTransferReportViewModel> transactionsinfo = new List<CustomerTransferReportViewModel>();
            Session["transactionsinfo"] = transactionsinfo;

            return View(model);
        }

        [HttpGet]
        public JsonResult FilteredTransactionsInfo(string fromdate, string todate, string branch, string status, string accountnumber, string toaccount)
        {
            string formatedFromDate = "", formatedtodate = "";

            formatedFromDate = DateTime.Parse(fromdate).ToString();
            formatedtodate = DateTime.Parse(todate).ToString();
            string[] words = formatedFromDate.Split(' ');
            formatedFromDate = words[0];
            words = formatedtodate.Split(' ');
            formatedtodate = words[0];

            List<CustomerTransferReportViewModel> filteredtransactions = new List<CustomerTransferReportViewModel>();
            filteredtransactions = ds.FilteredTransactionsInfo(formatedFromDate, formatedtodate, branch, status, accountnumber, toaccount);

            foreach (CustomerTransferReportViewModel transaction in filteredtransactions)
            {
                dynamic requestdata = JObject.Parse(transaction.TranFullReq);
                //dynamic responsedata = JObject.Parse(transaction.TranFullResp);
                if (requestdata.PAN != null)
                {
                    transaction.TranToAccount = requestdata.PAN;
                    transaction.TranFromAccount = requestdata.Fromaccount;
                }
                else
                {
                    transaction.TranToAccount = requestdata.accountto;
                    transaction.TranFromAccount = requestdata.accountfrom;
                }
            }

            Session["transactionsinfo"] = filteredtransactions;
            JsonResult data = Json(new { data = filteredtransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }

        //customer registration report pdf
        public FileResult CreatePdf()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("UsersRegistrationReport" + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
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
            doc.Add(Add_Content_To_PDF2(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_PDF2(PdfPTable tableLayout)
        {
            float[] headers = { 10, 15, 17, 25, 13, 10, 10 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top

            //List<userlist> userlist = ds.GetAllusers();
            string adminbranch = Session["user_branch"].ToString();
            List<Custreport> customers = ds.getbranchcustomers(adminbranch);

            tableLayout.AddCell(new PdfPCell(new Phrase("Customers Registration Report", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0)))) { Colspan = 12, Border = 0, PaddingBottom = 5, HorizontalAlignment = Element.ALIGN_CENTER });


            ////Add header
            AddCellToHeader2(tableLayout, "CUstomerID");
            AddCellToHeader2(tableLayout, "CustomerFullName");
            AddCellToHeader2(tableLayout, "CustomerUsername");
            AddCellToHeader2(tableLayout, "AccountNumber");
            AddCellToHeader2(tableLayout, "PhoneNumber");
            AddCellToHeader2(tableLayout, "Address");
            AddCellToHeader2(tableLayout, "CreatedBy");

            ////Add body




            foreach (var customer in customers)
            {
                AddCellToBody2(tableLayout, customer.CustomerID);
                AddCellToBody2(tableLayout, customer.customerfullname);
                AddCellToBody2(tableLayout, customer.CustomerName);
                AddCellToBody2(tableLayout, customer.AccountNumber);
                AddCellToBody2(tableLayout, customer.phonenumber);
                AddCellToBody2(tableLayout, customer.address);
                AddCellToBody2(tableLayout, customer.createdby);
            }

            return tableLayout;
        }

        // Method to add single cell to the Header
        private static void AddCellToHeader2(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(36, 41, 94) });
        }

        // Method to add single cell to the body
        private static void AddCellToBody2(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255) });
        }

        // end of pdf preperation

        public FileResult SavePDF()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("CustomerReport For " + Session["Branchname"].ToString() + dTime.ToString("ddMMMyyyyHHmmss") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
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

        public FileResult SavePDF2()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("CustomerCountReport For " + Session["Branchname"].ToString() + dTime.ToString("ddMMMyyyyHHmmss") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
            PdfPTable tableLayout = new PdfPTable(2);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF   

            doc.Add(Add_Content_To_PDF3(tableLayout));

            // Closing the document  
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_PDF3(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 60, 40 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 95; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 1;

            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > ();  
            List<Custreport> UserLog = new List<Custreport>();
            UserLog = (List<Custreport>)Session["BranchUsersCount"];

            DateTime dTime = DateTime.Now;

            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Customer Report For " + Session["Branchname"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("Total of Customers Registered : " + Session["totalcustomer"].ToString(),
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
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
                BackgroundColor = new BaseColor(67, 160, 106),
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
                BackgroundColor = new BaseColor(67, 160, 106),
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

            ////Add header 

            AddCellToHeader(tableLayout, "Branch");
            AddCellToHeader(tableLayout, "Count");
            //AddCellToHeader(tableLayout, "Account");
            //AddCellToHeader(tableLayout, "Branch");

            ////Add body  

            foreach (var emp in UserLog)
            {

                AddCellToBody(tableLayout, emp.Branch.ToString());
                AddCellToBody(tableLayout, emp.Count.ToString());
                //AddCellToBody(tableLayout, emp.AccountNumber.ToString());
                //AddCellToBody(tableLayout, emp.Branch.ToString());

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(empty))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                PaddingTop = 20,

                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT

            });
            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        public FileResult SavePDF4()
        {



            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("CustomerCountReport For " /*+ Session["totalbillercustomer"].ToString() */+ dTime.ToString("ddMMMyyyyHHmmss") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
            PdfPTable tableLayout = new PdfPTable(8);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);

            PdfWriter.GetInstance(doc, workStream).CloseStream = false;

            doc.Open();

            //Add Content to PDF   

            doc.Add(Add_Content_To_PDF4(tableLayout));

            // Closing the document  
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_PDF4(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 25, 24, 45, 30, 30, 30, 25, 25 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 95; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 1;

            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > (); 
            //List<SelectListItem> billers = Session["bilers"] as List<SelectListItem>;
            //List<CustomerTransferReportViewModel> req_res_data_biller = new List<CustomerTransferReportViewModel>();
            //req_res_data_biller = (List<CustomerTransferReportViewModel>)Session["billersreport"];

            List<req_res_model> req_res_data_biller = new List<req_res_model>();
            req_res_data_biller = (List<req_res_model>)Session["billersreport"];

            DateTime dTime = DateTime.Now;

            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Customer Report For " + "bilers".ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Empty = new Paragraph("Empty",
            new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            //Chunk c = new Chunk("Total of Customers Registered : " + Session["totalbillercustomer"].ToString(),
            //    new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            //Paragraph Total = new Paragraph(c);
            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //Adding Cells
            //tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            //{
            //    Colspan = 5,
            //    PaddingLeft = 30,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 5,
            //    PaddingTop = 5,
            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_CENTER
            //});

            //tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            //{
            //    Colspan = 5,
            //    PaddingLeft = 30,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 5,
            //    PaddingTop = 5,
            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_CENTER
            //});

            //tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            //{
            //    Colspan = 2,
            //    PaddingRight = 10,
            //    Border = 0,
            //    PaddingBottom = 10,
            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_LEFT
            //});

            //tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            //{
            //    Colspan = 6,
            //    PaddingLeft = 10,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 10,
            //    PaddingTop = 5,

            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    HorizontalAlignment = Element.ALIGN_RIGHT
            //});


            //tableLayout.AddCell(new PdfPCell(new Phrase(Empty))
            //{
            //    Colspan = 8,
            //    PaddingLeft = 60,
            //    Rowspan = 1,
            //    Border = 0,
            //    PaddingBottom = 15,
            //    PaddingTop = 15,
            //    HorizontalAlignment = Element.ALIGN_LEFT
            //});
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {
                Colspan = 8,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            {
                Colspan = 8,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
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
                Colspan = 6,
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
                Colspan = 8,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                PaddingTop = 15,
                HorizontalAlignment = Element.ALIGN_LEFT
            });



            //Add header 

            AddCellToHeader4(tableLayout, "Biller id");
            AddCellToHeader4(tableLayout, "Transaction date");
            AddCellToHeader4(tableLayout, "Biller name");
            //AddCellToHeader4(tableLayout, "Customer name");
            AddCellToHeader4(tableLayout, "Voucher");
            AddCellToHeader4(tableLayout, "Bill amount");
            AddCellToHeader4(tableLayout, "Biller response");
            AddCellToHeader(tableLayout, "Bank reference");
            AddCellToHeader4(tableLayout, "Trace number");

            ////Add body  

            foreach (var emp in req_res_data_biller)
            {

                AddCellToBody4(tableLayout, emp.ID.ToString());
                AddCellToBody4(tableLayout, emp.TRAN_Data.ToString());
                AddCellToBody4(tableLayout, emp.Biller_Name.ToString());
                AddCellToBody4(tableLayout, emp.BILLER_VOUCHER.ToString());
                AddCellToBody4(tableLayout, emp.BILL_AMOUNT.ToString());
                AddCellToBody4(tableLayout, emp.BBL_BILLERRESPONSE.ToString());
                AddCellToBody4(tableLayout, emp.BBL_BNKREFRENCE.ToString());
                AddCellToBody4(tableLayout, emp.BBL_SYS_TRACENO.ToString());





                //AddCellToBody4(tableLayout, emp.bbl_id.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_trandate.ToString());
                //AddCellToBody4(tableLayout, emp.bil_name.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_customername.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_billervoucher.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_billamount.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_sys_traceno.ToString());
                //AddCellToBody4(tableLayout, emp.bbl_response.ToString());


                //AddCellToBody(tableLayout, emp.Bank_response.ToString());

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(empty))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                PaddingTop = 20,

                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT

            });
            //tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            //{
            //    Colspan = 4,
            //    PaddingLeft = 60,
            //    Rowspan = 3,
            //    Border = 1,
            //    PaddingTop = 5,
            //    BackgroundColor = new BaseColor(67, 160, 106),
            //    PaddingBottom = 5,
            //    HorizontalAlignment = Element.ALIGN_CENTER
            //});

            return tableLayout;
        }

        //Add Content
        protected PdfPTable Add_Content_To_PDF(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 40, 20, 40, 20 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 95; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 1;

            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > ();  
            List<Custreport> UserLog = new List<Custreport>();
            UserLog = (List<Custreport>)Session["BranchUsers"];

            DateTime dTime = DateTime.Now;

            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Customer Report For " + Session["Branchname"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("Total of Customers Registered : " + Session["totalcustomer"].ToString(),
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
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
                BackgroundColor = new BaseColor(67, 160, 106),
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
                BackgroundColor = new BaseColor(67, 160, 106),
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

            ////Add header 

            AddCellToHeader(tableLayout, "Name");
            AddCellToHeader(tableLayout, "Status");

            AddCellToHeader(tableLayout, "Branch");
            AddCellToHeader(tableLayout, "Account");

            ////Add body  

            foreach (var emp in UserLog)
            {

                AddCellToBody(tableLayout, emp.CustomerName.ToString());
                AddCellToBody(tableLayout, emp.CustStatus.ToString());

                AddCellToBody(tableLayout, emp.Branch.ToString());
                AddCellToBody(tableLayout, emp.AccountNumber.ToString());

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(empty))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                PaddingTop = 20,

                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT

            });
            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        //Header Cells:
        // Method to add single cell to the Header  
        private static void AddCellToHeader(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(67, 160, 106))))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                Border = Rectangle.BOX,
                BorderWidth = 1,
                BorderWidthLeft = 0,
                BorderWidthRight = 0,
                BorderWidthTop = 0,

                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
            });
        }

        // Method to add single cell to the body  
        private static void AddCellToBody(PdfPTable tableLayout, string cellText)
        {

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);

            const string regex_match_arabic_hebrew = @"[\u0600-\u06FF\u0590-\u05FF]+";
            if (Regex.IsMatch(cellText, regex_match_arabic_hebrew, RegexOptions.IgnoreCase))
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 5,
                    Border = Rectangle.BOX,
                    BorderWidth = 1,
                    BorderWidthLeft = 0,
                    BorderWidthRight = 0,
                    BorderWidthTop = 0,
                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
            else
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_LTR;

                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Padding = 5,
                    Border = Rectangle.BOX,
                    BorderWidth = 1,
                    BorderWidthLeft = 0,
                    BorderWidthRight = 0,
                    BorderWidthTop = 0,

                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
        }

        private static void AddCellToHeader4(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(67, 160, 106))))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                Border = Rectangle.BOX,
                BorderWidth = 1,
                BorderWidthLeft = 0,
                BorderWidthRight = 0,
                BorderWidthTop = 0,

                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
            });
        }

        // Method to add single cell to the body  
        private static void AddCellToBody4(PdfPTable tableLayout, string cellText)
        {

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);

            const string regex_match_arabic_hebrew = @"[\u0600-\u06FF\u0590-\u05FF]+";
            if (Regex.IsMatch(cellText, regex_match_arabic_hebrew, RegexOptions.IgnoreCase))
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 5,
                    Border = Rectangle.BOX,
                    BorderWidth = 1,
                    BorderWidthLeft = 0,
                    BorderWidthRight = 0,
                    BorderWidthTop = 0,
                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
            else
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_LTR;

                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Padding = 5,
                    Border = Rectangle.BOX,
                    BorderWidth = 1,
                    BorderWidthLeft = 0,
                    BorderWidthRight = 0,
                    BorderWidthTop = 0,

                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
        }

        public ActionResult OverviewReport()
        {
            Custreport model = new Custreport();
            model.Branches = ds.PopulateBranchs();

            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "All", Value = "All" });
            list.Add(new SelectListItem { Text = "AccountToCardTransfer", Value = "AccountToCardTransfer" });
            list.Add(new SelectListItem { Text = "To Bank Customer Transfer", Value = "To Bank Customer Transfer" });

            model.transactions_names = list;

            List<CustomerTransferReportViewModel> accumulativereport = ds.TotalTransactionsAmountsPerBranch("000");
            Session["accumulativereport"] = accumulativereport;

            List<CustomerTransferReportViewModel> transactionperbranch = ds.GetTransactionPerBranch("All");
            Session["transactionperbranch"] = transactionperbranch;

            return View(model);
        }

        public ActionResult BillersReport()
        {
            ////List<CustomerTransferReportViewModel> billerstransactions = new List<CustomerTransferReportViewModel>();
            ////billerstransactions = ds.GetBillersReport();
            ////Session["billersreport"] = billerstransactions;
            //List<req_res_model> req_res_data = new List<req_res_model>();
            //dynamic requestdata = null, responsedata = null;
            //req_res_data = ds.getreq_res_log();
            //List<SelectListItem> billers = new List<SelectListItem>();
            //billers.Add(new SelectListItem
            //{
            //    Text = "All",
            //    Value = "All"
            //});
            //billers.Add(new SelectListItem
            //{
            //    Text = "NMSF",
            //    Value = "NMSF"
            //});
            //billers.Add(new SelectListItem
            //{
            //    Text = "EPORTS",
            //    Value = "EPORTS"
            //});
            //Session["bilers"] = billers;

            //List<CustomerTransferReportViewModel> billersreport = new List<CustomerTransferReportViewModel>();
            //foreach (req_res_model transaction in req_res_data)
            //{
            //    //depacking json request and response
            //    if (transaction.Request_Data != "" && transaction.Request_Data != null)
            //    {
            //        requestdata = JObject.Parse(transaction.Request_Data);
            //    }
            //    if (transaction.Response_Data != "" && transaction.Response_Data != null)
            //    {
            //        responsedata = JObject.Parse(transaction.Response_Data);
            //    }
            //    if (requestdata.PayOrgID != null && requestdata.PayCustomerCode != null)
            //    {
            //        string biller_id = "N/A", biller_name = "N/A", bill_voucher = "N/A", bill_amount = "N/A", customername = "N/A", bankresponse = "N/A", reversalstatus = "0", sys_traceno = "N/A", billerresponse = "N/A";
            //        if (requestdata.PayOrgID == "2")
            //        {
            //            biller_id = "8";
            //            biller_name = "NMSF";
            //        }
            //        if (responsedata != null && responsedata.PaymentVoucherNo != null)
            //        {
            //            bill_voucher = responsedata.PaymentVoucherNo;
            //        }
            //        if (responsedata != null && responsedata.RequiredAmount != null)
            //        {
            //            bill_amount = responsedata.RequiredAmount;
            //        }
            //        if (responsedata != null && responsedata.TranNo != null)
            //        {
            //            sys_traceno = responsedata.TranNo;
            //        }
            //        if (responsedata != null && responsedata.PayCustomerName != null)
            //        {
            //            customername = responsedata.PayCustomerName;
            //        }
            //        if (responsedata != null && responsedata.OrderStatus != null)
            //        {
            //            billerresponse = responsedata.OrderStatus;
            //        }

            //        billersreport.Add(new CustomerTransferReportViewModel
            //        {
            //            bbl_id = biller_id,
            //            bbl_trandate = transaction.RESPONSE_DATE,
            //            bil_name = biller_name,
            //            bbl_billervoucher = bill_voucher,
            //            bbl_billamount = bill_amount,
            //            bbl_sys_traceno = sys_traceno,
            //            bbl_reversalstatus = reversalstatus,
            //            bbl_customername = customername,
            //            bbl_response = billerresponse
            //        });
            //    }
            //}
            //Session["billersreport"] = billersreport;
            //return View();



            List<req_res_model> req_res_data = new List<req_res_model>();
            req_res_model model = new req_res_model();
            dynamic requestdata = null, responsedata = null;

            req_res_data = ds.getreq_res_log();
            Session["billersreport"] = req_res_data;
            List<SelectListItem> billers = new List<SelectListItem>();

            billers = ds.billers_statuses();


            //});
            Session["bilers"] = billers;

            return View();

        }

        public JsonResult FilteredBillersReport(string fromdate, string todate, string biller)
        {


            //string formatedFromDate = DateTime.Parse(fromdate).ToString();
            //string formatedtodate = DateTime.Parse(todate).ToString();
            //string[] readyfromdate = formatedFromDate.Split(' ');
            //string[] readytodate = formatedtodate.Split(' ');
            //List<req_res_model> req_res_data = new List<req_res_model>();
            //dynamic requestdata = null, responsedata = null;
            //req_res_data = ds.getfilteredreq_res_log(fromdate, todate, biller);
            //List<CustomerTransferReportViewModel> billersreport = new List<CustomerTransferReportViewModel>();

            //foreach (req_res_model transaction in req_res_data)
            //{
            //    //depacking json request and response
            //    if (transaction.Request_Data != null && transaction.Request_Data != "")
            //    {
            //        requestdata = JObject.Parse(transaction.Request_Data);
            //    }
            //    if (transaction.Response_Data != null && transaction.Response_Data != "")
            //    {
            //        responsedata = JObject.Parse(transaction.Response_Data);
            //    }
            //    if (requestdata != null && requestdata.PayOrgID != null && requestdata.PayCustomerCode != null)
            //    {
            //        string biller_id = "N/A", biller_name = "N/A", bill_voucher = "N/A", bill_amount = "N/A", customername = "N/A", bankresponse = "N/A", reversalstatus = "0", sys_traceno = "N/A", billerresponse = "N/A";
            //        if (requestdata.PayOrgID == "2")
            //        {
            //            biller_id = "8";
            //            biller_name = "NMSF";
            //        }
            //        if (responsedata != null && responsedata.PaymentVoucherNo != null)
            //        {
            //            bill_voucher = responsedata.PaymentVoucherNo;
            //        }
            //        if (responsedata != null && responsedata.RequiredAmount != null)
            //        {
            //            bill_amount = responsedata.RequiredAmount;
            //        }
            //        if (responsedata != null && responsedata.TranNo != null)
            //        {
            //            sys_traceno = responsedata.TranNo;
            //        }
            //        if (responsedata != null && responsedata.PayCustomerName != null)
            //        {
            //            customername = responsedata.PayCustomerName;
            //        }
            //        if (responsedata != null && responsedata.OrderStatus != null)
            //        {
            //            billerresponse = responsedata.OrderStatus;
            //        }

            //        billersreport.Add(new CustomerTransferReportViewModel
            //        {
            //            bbl_id = biller_id,
            //            bbl_trandate = transaction.RESPONSE_DATE,
            //            bil_name = biller_name,
            //            bbl_billervoucher = bill_voucher,
            //            bbl_billamount = bill_amount,
            //            bbl_sys_traceno = sys_traceno,
            //            bbl_reversalstatus = reversalstatus,
            //            bbl_customername = customername,
            //            bbl_response = billerresponse
            //        });
            //    }

            //}
            //Session["billersreport"] = billersreport;
            //JsonResult data = Json(new { data = billersreport }, JsonRequestBehavior.AllowGet);
            //data.MaxJsonLength = int.MaxValue;
            //return data;



            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');
            List<req_res_model> req_res_data = new List<req_res_model>();


            req_res_data = ds.getfilteredreq_res_log(fromdate, todate, biller);
            List<req_res_model> billersreport = new List<req_res_model>();

            billersreport = req_res_data;
            Session["billersreport"] = billersreport;
            JsonResult data = Json(new { data = billersreport }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }

        public ActionResult Accounttoaccountreport()
        {
            Custreport model = new Custreport();
            model.Branches = ds.PopulateBranchs();

            List<SelectListItem> transaction_names_list = new List<SelectListItem>();
            transaction_names_list.Add(new SelectListItem { Text = "All", Value = "All" });
            transaction_names_list.Add(new SelectListItem { Text = "AccountToCardTransfer", Value = "AccountToCardTransfer" });
            transaction_names_list.Add(new SelectListItem { Text = "To Bank Customer Transfer", Value = "To Bank Customer Transfer" });
            List<SelectListItem> transactions_statuses = new List<SelectListItem>();
            transactions_statuses.Add(new SelectListItem { Text = "All", Value = "All" });
            transactions_statuses.Add(new SelectListItem { Text = "Successful", Value = "Secussfully" });
            transactions_statuses.Add(new SelectListItem { Text = "Failed", Value = "Failed" });

            model.transactions_names = transaction_names_list;
            model.transactions_statuses = transactions_statuses;



            List<CustomerTransferReportViewModel> accounttranfertransactions = new List<CustomerTransferReportViewModel>();


            Session["accounttranfertransactions"] = accounttranfertransactions;

            return View(model);
        }

        public JsonResult FilterAccountToAccountReport(string branch_code, string status, string fromdate, string todate, int pageNumber)
        {
            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');



            List<CustomerTransferReportViewModel> accounttranfertransactions = new List<CustomerTransferReportViewModel>();
            List<CustomerTransferReportViewModel> Printaccounttranfertransactions = new List<CustomerTransferReportViewModel>();
            accounttranfertransactions = ds.FilteredAccountToAccountTransactions(branch_code, status, readyfromdate[0], readytodate[0], pageNumber);
            Printaccounttranfertransactions = ds.FilteredAccountToAccountPrintTransactions(branch_code, status, readyfromdate[0], readytodate[0]);
            foreach (CustomerTransferReportViewModel transaction in accounttranfertransactions)
            {
                dynamic requestdata = JObject.Parse(transaction.TranFullReq);
                dynamic responsedata = JObject.Parse(transaction.TranFullResp);
                // transaction.TranReqAmount = requestdata.tranamount;
                transaction.TranFromAccount = requestdata.accountfrom;
                transaction.TranToAccount = requestdata.accountto;
                transaction.alsocustomername = requestdata.FromAccountName;
                transaction.CustomerName = requestdata.recipientName;
                transaction.ResponseStatus = responsedata.status;
                if (responsedata.status != "")
                {
                    if (transaction.ResponseStatus.ToString() != "00")
                    {
                        string word = transaction.ResponseStatus;
                        string[] words = word.Split(':');
                        transaction.FT = words[1];
                    }
                }
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }

            foreach (CustomerTransferReportViewModel transaction in Printaccounttranfertransactions)
            {
                dynamic requestdata = JObject.Parse(transaction.TranFullReq);
                dynamic responsedata = JObject.Parse(transaction.TranFullResp);
                //transaction.TranReqAmount = requestdata.tranamount;
                transaction.TranFromAccount = requestdata.accountfrom;
                transaction.TranToAccount = requestdata.accountto;
                transaction.alsocustomername = requestdata.FromAccountName;
                transaction.CustomerName = requestdata.recipientName;
                transaction.ResponseStatus = responsedata.status;
                if (responsedata.status != "")
                {
                    if (transaction.ResponseStatus.ToString() != "00")
                    {
                        string word = transaction.ResponseStatus;
                        string[] words = word.Split(':');
                        transaction.FT = words[1];
                    }
                }
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            Session["accounttranfertransactions"] = accounttranfertransactions;
            Session["Printaccounttranfertransactions"] = Printaccounttranfertransactions;
            JsonResult data = Json(new { data = accounttranfertransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }




        public ActionResult CustomersByAdmin()
        {
            CustomerReportModel customer = new CustomerReportModel();
            customer.admins = ds.populateadmins();

            List<CustomerReportModel> customers = new List<CustomerReportModel>();
            List<CustomerReportModel> Printcustomers = new List<CustomerReportModel>();
            customers = ds.GetCustomersByAdmin("All", "All", "All", 0);
            Printcustomers = ds.PrintGetCustomersByAdmin("All", "All", "All");
            Session["customersbyadmin"] = customers;
            Session["Printcustomersbyadmin"] = Printcustomers;

            return View(customer);
        }

        public JsonResult FilteredCustomersByAdmin(string admin, string fromdate, string todate, int PageNumber)
        {
            List<CustomerReportModel> customers = new List<CustomerReportModel>();
            List<CustomerReportModel> Printcustomers = new List<CustomerReportModel>();
            if (fromdate == "" || todate == "")
            {
                customers = ds.GetCustomersByAdmin("All", "All", "All", PageNumber);
            }
            else
            {
                string formatedFromDate = DateTime.Parse(fromdate).ToString();//.Substring(0,9);
                                                                              // string parsedDate = DateTime.Parse(todate).ToString();
                string formatedtodate = DateTime.Parse(todate).ToString();
                string[] readyfromdate = formatedFromDate.Split(' ');
                string[] readytodate = formatedtodate.Split(' ');//.Substring(0, 9);

                //List<CustomerReportModel> customers = new List<CustomerReportModel>();
                // List<CustomerReportModel> Printcustomers = new List<CustomerReportModel>();
                customers = ds.GetCustomersByAdmin(admin, readyfromdate[0], readytodate[0], PageNumber);
            }

            //customers = ds.GetCustomersByAdmin(admin, formatedFromDate, formatedtodate, PageNumber);
            // Printcustomers = ds.PrintGetCustomersByAdmin(admin, readyfromdate[0], readytodate[0]);
            Session["customersbyadmin"] = customers;
            // Session["Printcustomersbyadmin"] = Printcustomers;
            JsonResult data = Json(new { data = customers }, JsonRequestBehavior.AllowGet);
            return data;
        }





        public JsonResult FilteredOverviewReport(string branch_code)
        {

            List<CustomerTransferReportViewModel> accumulativereport = ds.TotalTransactionsAmountsPerBranch(branch_code);
            Session["accumulativereport"] = accumulativereport;
            JsonResult data = Json(new { data = accumulativereport }, JsonRequestBehavior.AllowGet);
            return data;
        }

        public JsonResult FilteredDateOverviewReport(string branch_code, string fromdate, string todate)
        {

            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');
            List<CustomerTransferReportViewModel> accumulativereport = ds.TotalTransactionsAmountsPerBranch(branch_code, readyfromdate[0], readytodate[0]);
            Session["accumulativereport"] = accumulativereport;
            JsonResult data = Json(new { data = accumulativereport }, JsonRequestBehavior.AllowGet);
            return data;

        }

        public JsonResult FilterTransactionsPerBranches(string transaction_name)
        {


            List<CustomerTransferReportViewModel> accumulativereport = ds.GetTransactionPerBranch(transaction_name);


            Session["transactionperbranch"] = accumulativereport;
            JsonResult data = Json(new { data = accumulativereport }, JsonRequestBehavior.AllowGet);
            return data;
        }

        public JsonResult FilterTransactionsDatePerBranches(string transaction_name, string fromdate, string todate)
        {

            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');
            List<CustomerTransferReportViewModel> accumulativereport = ds.GetTransactionPerBranch(transaction_name, readyfromdate[0], readytodate[0]);


            Session["transactionperbranch"] = accumulativereport;
            JsonResult data = Json(new { data = accumulativereport }, JsonRequestBehavior.AllowGet);
            return data;
        }

        public JsonResult FilterCreditAPIReport(string branch_code, string status, string fromdate, string todate, int pageNumber)
        {
            string formatedFromDate = DateTime.Parse(fromdate).ToString();
            string formatedtodate = DateTime.Parse(todate).ToString();
            string[] readyfromdate = formatedFromDate.Split(' ');
            string[] readytodate = formatedtodate.Split(' ');


            List<CustomerTransferReportViewModel> creditapitransactions = ds.GetCreditAPITransaction(branch_code, status, readyfromdate[0], readytodate[0], pageNumber);
            foreach (CustomerTransferReportViewModel transaction in creditapitransactions)
            {
                dynamic requestdata = JObject.Parse(transaction.TranFullReq);
                dynamic responsedata = JObject.Parse(transaction.TranFullResp);
                transaction.TranReqAmount = requestdata.tranamount;
                transaction.PAN = requestdata.PAN;
                transaction.TranFromAccount = requestdata.Fromaccount;
                transaction.CustomerName = requestdata.customerName;
                transaction.ResponseStatus = responsedata.responseStatus;
                transaction.RRN = responsedata.RRN;
                string word = responsedata.status;
                string[] words = word.Split(':');
                transaction.FT = words[1];
                string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
                transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            }
            Session["creditapitransactions"] = creditapitransactions;
            JsonResult data = Json(new { data = creditapitransactions }, JsonRequestBehavior.AllowGet);
            data.MaxJsonLength = int.MaxValue;
            return data;
        }



        //public JsonResult FilterAccounttoaccountReport(string branch_code, string status)
        //{
        //    List<CustomerTransferReportViewModel> accounttranfertransactions = ds.GetAccountTransferTransactions(branch_code, status);
        //    foreach (CustomerTransferReportViewModel transaction in accounttranfertransactions)
        //    {
        //        dynamic requestdata = JObject.Parse(transaction.TranFullReq);
        //        dynamic responsedata = JObject.Parse(transaction.TranFullResp);
        //        //transaction.TranReqAmount = requestdata.tranamount;
        //        transaction.TranFromAccount = requestdata.accountfrom;
        //        transaction.TranToAccount = requestdata.accountto;
        //        transaction.Customername = requestdata.FromAccountName;
        //        transaction.CustomerName = requestdata.recipientName;
        //        transaction.ResponseStatus = responsedata.status;
        //        if (responsedata.status != "")
        //        {
        //            string word = transaction.ResponseStatus;
        //            string[] words = word.Split(':');
        //            transaction.FT = words[1];
        //        }
        //        string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
        //        transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
        //    }

        //    Session["accounttranfertransactions"] = accounttranfertransactions;
        //    JsonResult data = Json(new { data = accounttranfertransactions }, JsonRequestBehavior.AllowGet);
        //    return data;
        //}

        [HttpPost]
        public FileResult saveaccounttoaccountreport(Custreport model)
        {
            string transtatus = "";
            string branchname = "";
            Session["transtatus"] = transtatus;
            if (model.BranchCode != null)
            {
                branchname = ds.getbranchnameenglish(model.BranchCode);
                Session["bname"] = branchname;
            }
            else
            {
                branchname = "All";
                Session["bname"] = branchname;
            }
            if (model.CategoryCode != null)
            {
                transtatus = model.CategoryCode;
                Session["transtatus"] = transtatus;
            }
            else
            {
                transtatus = "All";
                Session["transtatus"] = transtatus;
            }

            Session["Branchname"] = branchname;
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Account To Account Report For " + branchname + " With Status " + transtatus + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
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
            doc.Add(Add_Content_To_Account_To_Account_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_Account_To_Account_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 30, 15, 10, 10, 10, 15, 10 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;

            DateTime dTime = DateTime.Now;

            //paragraphs
            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Account To Account Report For " + Session["Branchname"].ToString() + " With Status " + Session["transtatus"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("NAS ALBAIT MOBILE - Account To Account Report",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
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



            ////Add header
            AddCellToHeaderRefined(tableLayout, "From Account");
            AddCellToHeaderRefined(tableLayout, "To Account");
            AddCellToHeaderRefined(tableLayout, "Amount");
            AddCellToHeaderRefined(tableLayout, "Recipient Name");
            AddCellToHeaderRefined(tableLayout, "Status");
            AddCellToHeaderRefined(tableLayout, "FT");
            AddCellToHeaderRefined(tableLayout, "Date");

            List<CustomerTransferReportViewModel> creditapireport = new List<CustomerTransferReportViewModel>();
            creditapireport = (List<CustomerTransferReportViewModel>)Session["Printaccounttranfertransactions"];

            foreach (var report in creditapireport)
            {


                //AddCellToBodyRefined(tableLayout, report.CustomerName);
                AddCellToBodyRefined(tableLayout, report.alsocustomername);
                AddCellToBodyRefined(tableLayout, report.TranToAccount);
                AddCellToBodyRefined(tableLayout, report.TranReqAmount);
                AddCellToBodyRefined(tableLayout, report.CustomerName);
                AddCellToBodyRefined(tableLayout, report.TranStatus);
                AddCellToBodyRefined(tableLayout, report.FT);
                AddCellToBodyRefined(tableLayout, report.TranDate);

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(" "))
            {
                Colspan = 7,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                //BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {

                Colspan = 7,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        [HttpPost]
        public FileResult savecreditapireport(Custreport model) //Custreport    CustomerTransferReportViewModel
        {
            string transtatus = "";
            string branchname = "";
            Session["transtatus"] = transtatus;
            if (model.BranchCode != null)
            {
                branchname = ds.getbranchnameenglish(model.BranchCode);
                Session["bname"] = branchname;
            }
            else
            {
                branchname = "All";
                Session["bname"] = branchname;
            }
            if (model.CategoryCode != null)
            {
                transtatus = model.CategoryCode;
                Session["transtatus"] = transtatus;
            }
            else
            {
                transtatus = "All";
                Session["transtatus"] = transtatus;
            }

            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Account To Card Report For " + branchname + " With Status " + transtatus + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(7);
            //doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table
            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);
            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();
            //Add Content to PDF 
            doc.Add(Add_Content_To_Account_To_Card_PDF(tableLayout));
            // Closing the document
            doc.Close();
            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;
            return File(workStream, "application/pdf", strPDFFileName);
        }

        protected PdfPTable Add_Content_To_Account_To_Card_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 15, 15, 15, 10, 15, 20, 10 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;

            DateTime dTime = DateTime.Now;

            //paragraphs
            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Account To Card Report For " + Session["bname"].ToString() + " With Status " + Session["transtatus"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("NAS ALBAIT MOBILE - Account To Card Report",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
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


            ////Add header
            AddCellToHeaderRefined(tableLayout, "From Account");
            AddCellToHeaderRefined(tableLayout, "PAN");
            AddCellToHeaderRefined(tableLayout, "Amount");
            AddCellToHeaderRefined(tableLayout, "Status");
            AddCellToHeaderRefined(tableLayout, "RRN");
            AddCellToHeaderRefined(tableLayout, "FT");
            AddCellToHeaderRefined(tableLayout, "Date");

            List<CustomerTransferReportViewModel> creditapireport = new List<CustomerTransferReportViewModel>();
            // creditapireport = (List<CustomerTransferReportViewModel>)Session["Printcreditapitransactions"];
            creditapireport = (List<CustomerTransferReportViewModel>)Session["creditapitransactions"];


            foreach (var report in creditapireport)
            {


                AddCellToBodyRefined(tableLayout, report.TranFromAccount.ToString());
                AddCellToBodyRefined(tableLayout, report.PAN.ToString());
                AddCellToBodyRefined(tableLayout, report.TranReqAmount.ToString());
                AddCellToBodyRefined(tableLayout, report.ResponseStatus.ToString());
                AddCellToBodyRefined(tableLayout, report.RRN);
                AddCellToBodyRefined(tableLayout, report.FT.ToString());
                AddCellToBodyRefined(tableLayout, report.TranDate.ToString());

            }


            tableLayout.AddCell(new PdfPCell(new Phrase(" "))
            {
                Colspan = 7,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                //BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 7,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        [HttpPost]
        public FileResult savecustomersbyadminsreport(CustomerReportModel model)
        {


            string branchname = "";

            if (branchname == "Admin")
            {
                branchname = "All Users";
                Session["Branchname"] = branchname;
            }

            if (model.BranchCode != null)
            {
                branchname = model.BranchCode;

                Session["Branchname"] = branchname;
            }
            else
            {
                branchname = "All";
                Session["Branchname"] = branchname;
            }


            //
            //  string branchname = model.BranchCode;



            Session["Branchname"] = branchname;
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Registered Customers By " + branchname + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(8);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_To_Customer_By_Admins_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_Customer_By_Admins_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 20, 12, 10, 12, 10, 10, 16, 10 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;

            DateTime dTime = DateTime.Now;

            //paragraphs
            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Registered Customers By " + Session["Branchname"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("NAS ALBAIT MOBILE - Registered Customers By Users",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
            //Adding Cells
            Paragraph empty = new Paragraph("\n\n",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {
                Colspan = 8,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Title2))
            {
                Colspan = 8,
                PaddingLeft = 30,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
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
                Colspan = 8,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                PaddingTop = 15,
                HorizontalAlignment = Element.ALIGN_LEFT
            });


            ////Add header
            AddCellToHeaderRefined(tableLayout, "Customer Name");
            AddCellToHeaderRefined(tableLayout, "Customer Log");
            AddCellToHeaderRefined(tableLayout, "E-Mail");
            AddCellToHeaderRefined(tableLayout, "Mobile");
            AddCellToHeaderRefined(tableLayout, "Address");
            AddCellToHeaderRefined(tableLayout, "Status");
            AddCellToHeaderRefined(tableLayout, "Account Number");
            AddCellToHeaderRefined(tableLayout, "Create By");

            List<CustomerReportModel> Printcustomers = new List<CustomerReportModel>();
            //Printcustomers = (List<CustomerReportModel>)Session["customersbyadmin"];
            Printcustomers = (List<CustomerReportModel>)Session["Printcustomersbyadmin"];
            // customersbyadmin
            foreach (var customer in Printcustomers)
            {

                AddCellToBodyRefined(tableLayout, customer.CustomerName.ToString());
                AddCellToBodyRefined(tableLayout, customer.CustomerLog.ToString());
                AddCellToBodyRefined(tableLayout, customer.Email.ToString());
                AddCellToBodyRefined(tableLayout, customer.mobile.ToString());
                AddCellToBodyRefined(tableLayout, customer.address.ToString());
                AddCellToBodyRefined(tableLayout, customer.CustStatus.ToString());
                AddCellToBodyRefined(tableLayout, customer.AccountNumber.ToString());
                AddCellToBodyRefined(tableLayout, customer.created_by.ToString());

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(" "))
            {
                Colspan = 8,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                //BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 8,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        [HttpPost]
        public FileResult saveaccumulativereport(Custreport model)
        {

            string branchname = "";
            if (model.BranchCode != "000")
            {
                branchname = ds.getbranchnameenglish(model.BranchCode);
                Session["Branchname"] = branchname;
            }
            else
            {
                branchname = "All";
                Session["Branchname"] = branchname;
            }

            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Accumulative Report For " + branchname + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(3);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_To_Accumulative_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_Accumulative_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 40, 30, 30 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;

            DateTime dTime = DateTime.Now;

            //paragraphs
            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Customer Report For " + Session["Branchname"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("NAS ALBAIT MOBILE - Accumulative Report",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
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
                BackgroundColor = new BaseColor(67, 160, 106),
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
                BackgroundColor = new BaseColor(67, 160, 106),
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


            ////Add header
            AddCellToHeaderRefined(tableLayout, "Service");
            AddCellToHeaderRefined(tableLayout, "Transactions Count");
            AddCellToHeaderRefined(tableLayout, "Accumulitive Amount");
            //AddCellToHeader(tableLayout, "Role");
            //AddCellToHeader(tableLayout, "Status");


            List<CustomerTransferReportViewModel> accumulativereport = new List<CustomerTransferReportViewModel>();
            accumulativereport = (List<CustomerTransferReportViewModel>)Session["accumulativereport"];

            foreach (var report in accumulativereport)
            {

                AddCellToBodyRefined(tableLayout, report.TranResult.ToString());
                AddCellToBodyRefined(tableLayout, report.CurrencyCode);
                AddCellToBodyRefined(tableLayout, report.TranReqAmount);
                //AddCellToBody(tableLayout, user.rolename);
                //AddCellToBody(tableLayout, user.user_status);

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(" "))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                //BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        [HttpPost]
        public FileResult savetransactionperbranchreport(Custreport model)
        {
            string service = "";
            if (model.BranchCode != "All")
            {
                service = model.BranchCode;
                Session["service"] = service;
            }
            else
            {
                service = "All";
                Session["service"] = service;
            }


            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created 
            string strPDFFileName = string.Format("Transaction Per Branch Report For " + model.BranchCode + dTime.ToString("yyyyMMdd") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 5 columns
            PdfPTable tableLayout = new PdfPTable(3);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table

            //file will created in this path
            string strAttachment = Server.MapPath("~/Downloads/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF 
            doc.Add(Add_Content_To_Transaction_Per_Branch_PDF(tableLayout));

            // Closing the document
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        protected PdfPTable Add_Content_To_Transaction_Per_Branch_PDF(PdfPTable tableLayout)
        {

            float[] headers = { 40, 30, 30 };  //Header Widths
            tableLayout.SetWidths(headers);        //Set the pdf headers
            tableLayout.WidthPercentage = 95;       //Set the PDF File witdh percentage
            tableLayout.HeaderRows = 1;

            DateTime dTime = DateTime.Now;

            //paragraphs
            //paragraphs
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Title2 = new Paragraph("Transaction Per Branch Report For " + Session["service"].ToString(),
               new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 5, 1, iTextSharp.text.BaseColor.WHITE));
            Chunk c = new Chunk("NAS ALBAIT MOBILE - Transaction Per Branch Report",
                new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE));

            Paragraph Total = new Paragraph(c);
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
                BackgroundColor = new BaseColor(67, 160, 106),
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
                BackgroundColor = new BaseColor(67, 160, 106),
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



            ////Add header
            AddCellToHeaderRefined(tableLayout, "Branch Name");
            AddCellToHeaderRefined(tableLayout, "Transactions Count");
            AddCellToHeaderRefined(tableLayout, "Accumulative Amount");
            //AddCellToHeader(tableLayout, "Role");
            //AddCellToHeader(tableLayout, "Status");


            List<CustomerTransferReportViewModel> accumulativereport = new List<CustomerTransferReportViewModel>();
            accumulativereport = (List<CustomerTransferReportViewModel>)Session["transactionperbranch"];

            foreach (var report in accumulativereport)
            {

                AddCellToBodyRefined(tableLayout, report.TranResult.ToString());
                AddCellToBodyRefined(tableLayout, report.CurrencyCode);
                AddCellToBodyRefined(tableLayout, report.TranReqAmount);
                //AddCellToBody(tableLayout, user.rolename);
                //AddCellToBody(tableLayout, user.user_status);

            }

            tableLayout.AddCell(new PdfPCell(new Phrase(" "))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                //BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Total))
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 3,
                Border = 1,
                Top = 5,
                PaddingTop = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return tableLayout;
        }

        // Method to add single cell to the Header
        private static void AddCellToHeaderRefined(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.WHITE))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(67, 184, 120) });
        }

        // Method to add single cell to the body
        private static void AddCellToBodyRefined(PdfPTable tableLayout, string cellText)
        {

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);

            // const string regex_match_arabic_hebrew = @"[\u0600-\u06FF\u0590-\u05FF]+";
            //if (Regex.IsMatch(cellText, regex_match_arabic_hebrew, RegexOptions.IgnoreCase))
            //{
            tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
            {
                HorizontalAlignment = Element.ALIGN_RIGHT,
                Padding = 5,
                Border = Rectangle.BOX,
                BorderWidth = 1,
                BorderWidthLeft = 0,
                BorderWidthRight = 0,
                BorderWidthTop = 0,
                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)


            });
            // }
            //else
            //{
            tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_LTR;
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK))) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5, BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255) });

            // }
        }





        public FileResult SaveSettlementFilePDF()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("UserLogPdf" + dTime.ToString("ddMMMyyyy") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
            PdfPTable tableLayout = new PdfPTable(6);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF   

            doc.Add(Add_Content_Settlement_To_PDF(tableLayout));

            // Closing the document  
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        //Add Content
        protected PdfPTable Add_Content_Settlement_To_PDF(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();
            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 20, 30, 30, 20, 20, 30 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 4;
            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > ();  
            List<CustSettreport> UserLog = new List<CustSettreport>();
            UserLog = (List<CustSettreport>)Session["SettlementLog"];

            DateTime dTime = DateTime.Now;


            //paragraphs  (67, 160, 106)
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE - Settlement File Log",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            Paragraph Empty = new Paragraph("",
               new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));



            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {

                Colspan = 5,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            {
                Colspan = 2,
                PaddingRight = 10,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_LEFT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            {
                Colspan = 5,
                PaddingLeft = 8,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 10,
                // BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_LEFT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Empty)) //Empty
            {
                Colspan = 4,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT
            });



            ////Add header 

            AddCellToHeader3(tableLayout, "ID");
            AddCellToHeader3(tableLayout, "Create Date");
            AddCellToHeader3(tableLayout, "Status");
            AddCellToHeader3(tableLayout, "Number OF Record");
            AddCellToHeader3(tableLayout, "Number OF Settlement Record");
            AddCellToHeader3(tableLayout, "Settlement File");

            ////Add body  

            foreach (var emp in UserLog)
            {

                AddCellToBody3(tableLayout, emp.sbf_sett_id.ToString());
                AddCellToBody3(tableLayout, emp.sbf_create_date.ToString());
                AddCellToBody3(tableLayout, emp.sbf_sattus.ToString());
                AddCellToBody3(tableLayout, emp.sbf_no_rec.ToString());
                AddCellToBody3(tableLayout, emp.sbf_no_sett_rec.ToString());
                AddCellToBody3(tableLayout, emp.Settlement_File.ToString());

            }

            return tableLayout;
        }




        public FileResult SaveSettlementDetailsPDF()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("UserLogPdf" + dTime.ToString("ddMMMyyyy") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
            PdfPTable tableLayout = new PdfPTable(11);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF   

            doc.Add(Add_Content_SettlementDetails_To_PDF(tableLayout));

            // Closing the document  
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        //Add Content
        protected PdfPTable Add_Content_SettlementDetails_To_PDF(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();
            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20 }; //Header Widths  
                                                                              // float[] headers = { 20, 20, 20, 20, 20, 20 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 4;
            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > ();  
            List<CustSettreport> UserLog = new List<CustSettreport>();
            UserLog = (List<CustSettreport>)Session["SettlementDetailsLog"];

            DateTime dTime = DateTime.Now;


            //paragraphs  (67, 160, 106)
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE - Settlement Details Log",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            Paragraph Empty = new Paragraph("",
               new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));



            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {

                Colspan = 11,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            {
                Colspan = 5,
                PaddingRight = 10,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_LEFT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Time))
            {
                Colspan = 6,
                PaddingLeft = 10,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 10,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_RIGHT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Empty)) //Empty
            {
                Colspan = 11,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT
            });


            ////Add header 

            AddCellToHeader3(tableLayout, "Advice Number");
            AddCellToHeader3(tableLayout, "Create Date");
            AddCellToHeader3(tableLayout, "Settlement File Name");
            AddCellToHeader3(tableLayout, "Biller Name");
            AddCellToHeader3(tableLayout, "Transaction Type");
            AddCellToHeader3(tableLayout, "Amount");
            AddCellToHeader3(tableLayout, "From Account");
            AddCellToHeader3(tableLayout, "To Account");
            AddCellToHeader3(tableLayout, "CB Date");
            AddCellToHeader3(tableLayout, "CB FT");
            AddCellToHeader3(tableLayout, "Status");

            ////Add body  

            foreach (var emp in UserLog)
            {

                AddCellToBody3(tableLayout, emp.sbt_advice_no.ToString());
                AddCellToBody3(tableLayout, emp.sbt_create_date.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_file.ToString());
                AddCellToBody3(tableLayout, emp.bil_name.ToString());
                AddCellToBody3(tableLayout, emp.sbt_type.ToString());
                AddCellToBody3(tableLayout, emp.sbt_amount.ToString());
                AddCellToBody3(tableLayout, emp.sbt_source_account.ToString());
                AddCellToBody3(tableLayout, emp.sbt_destination_account.ToString());
                AddCellToBody3(tableLayout, emp.sbt_destination_date.ToString());
                AddCellToBody3(tableLayout, emp.sbt_authorization_number.ToString());
                AddCellToBody3(tableLayout, emp.sbt_status.ToString());

            }

            return tableLayout;
        }


        public FileResult SaveSettlementTempDetailsPDF()
        {
            MemoryStream workStream = new MemoryStream();
            StringBuilder status = new StringBuilder("");
            DateTime dTime = DateTime.Now;
            //file name to be created   
            string strPDFFileName = string.Format("UserLogPdf" + dTime.ToString("ddMMMyyyy") + "-" + ".pdf");
            Document doc = new Document();
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table with 6 columns  
            /*PdfPTable tableLayout = new PdfPTable(5);*/
            PdfPTable tableLayout = new PdfPTable(9);
            doc.SetMargins(0f, 0f, 0f, 0f);
            //Create PDF Table  

            //file will created in this path  
            string strAttachment = Server.MapPath("~/Downloadss/" + strPDFFileName);


            PdfWriter.GetInstance(doc, workStream).CloseStream = false;
            doc.Open();

            //Add Content to PDF   

            doc.Add(Add_Content_SettlementTempDetails_To_PDF(tableLayout));

            // Closing the document  
            doc.Close();

            byte[] byteInfo = workStream.ToArray();
            workStream.Write(byteInfo, 0, byteInfo.Length);
            workStream.Position = 0;


            return File(workStream, "application/pdf", strPDFFileName);

        }

        //Add Content
        protected PdfPTable Add_Content_SettlementTempDetails_To_PDF(PdfPTable tableLayout)
        {



            PdfPTableHeader tableHeader = new PdfPTableHeader();
            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            float[] headers = { 20, 30, 30, 30, 30, 20, 20, 20, 20 }; //Header Widths  
                                                                      // float[] headers = { 20, 20, 20, 20, 20, 20 }; //Header Widths  
            tableLayout.SetWidths(headers); //Set the pdf headers  
            tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 4;
            //Add Title to the PDF file at the top  

            //List < Employee > UserLog = _context.UserLog.ToList < Employee > ();  
            List<CustSettreport> UserLog = new List<CustSettreport>();
            UserLog = (List<CustSettreport>)Session["SettlementTempsLog"];

            DateTime dTime = DateTime.Now;


            //paragraphs  (67, 160, 106)
            Paragraph Title = new Paragraph("FCB - NAS ALBAIT MOBILE - Settlement Temp Details Log",
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            //new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Date = new Paragraph("Date: " + dTime.ToString("dd-MMM-yyyy"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));

            Paragraph Time = new Paragraph("TIME:" + dTime.ToString("HH:mm:ss"),
                new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));
            Paragraph Empty = new Paragraph("",
               new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(0, 0, 0)));



            //Adding Cells
            tableLayout.AddCell(new PdfPCell(new Phrase(Title))
            {

                Colspan = 9,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Date))
            {
                Colspan = 5,
                PaddingRight = 10,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 15,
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
                BackgroundColor = new BaseColor(67, 160, 106),
                HorizontalAlignment = Element.ALIGN_RIGHT
            });

            tableLayout.AddCell(new PdfPCell(new Phrase(Empty)) //Empty
            {
                Colspan = 9,
                PaddingLeft = 60,
                Rowspan = 1,
                Border = 0,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT
            });


            ////Add header 



            AddCellToHeader3(tableLayout, "Settlement Biller ID");
            AddCellToHeader3(tableLayout, "Settlement Transaction Date");
            AddCellToHeader3(tableLayout, "Settlement Transaction ID");
            AddCellToHeader3(tableLayout, "Settlement Bank Refrence");
            AddCellToHeader3(tableLayout, "Settlement Trace Number");
            AddCellToHeader3(tableLayout, "Settlement Transaction Refrence");
            AddCellToHeader3(tableLayout, "Settlement Amount");
            AddCellToHeader3(tableLayout, "Settlement Fees");
            AddCellToHeader3(tableLayout, "Settlement Biller Response");


            ////Add body  

            foreach (var emp in UserLog)
            {

                AddCellToBody3(tableLayout, emp.sbt_sett_biller_id.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_transaction_date.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_transaction_id.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_bank_ref.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_trace_number.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_transaction_ref.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_amount.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_fees.ToString());
                AddCellToBody3(tableLayout, emp.sbt_sett_biller_response.ToString());


            }

            return tableLayout;
        }

        //Header Cells:
        // Method to add single cell to the Header  
        private static void AddCellToHeader3(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, new BaseColor(67, 160, 106))))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                // BackgroundColor = new iTextSharp.text.BaseColor(128, 128, 128)
                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
            });
        }


        // Method to add single cell to the body  
        private static void AddCellToBody3(PdfPTable tableLayout, string cellText)
        {

            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\times.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);

            const string regex_match_arabic_hebrew = @"[\u0600-\u06FF\u0590-\u05FF]+";
            if (Regex.IsMatch(cellText, regex_match_arabic_hebrew, RegexOptions.IgnoreCase))
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 5,
                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
            else
            {
                tableLayout.RunDirection = PdfWriter.RUN_DIRECTION_LTR;

                tableLayout.AddCell(new PdfPCell(new Phrase(cellText,
                    new Font(basefont, 8, 1, iTextSharp.text.BaseColor.BLACK)))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Padding = 5,
                    BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
                });
            }
        }

    }
}