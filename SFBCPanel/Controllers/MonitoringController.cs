using cpanel.Models;
using Newtonsoft.Json.Linq;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace SFBCPanel.Controllers
{
    public class MonitoringController : Controller
    {
        DataSource ds = new DataSource();
        Connecttocore connect = new Connecttocore();
        // GET: Monitoring
        public ActionResult Monitoring()
        {
            //List<CustomerTransferReportViewModel> creditapitransactions = ds.GetCurrentCreditAPITransaction();
            List<CustomerTransferReportViewModel> creditapitransactions = new List<CustomerTransferReportViewModel>();

            //foreach (CustomerTransferReportViewModel transaction in creditapitransactions)
            //{
            //    dynamic requestdata = JObject.Parse(transaction.TranFullReq);
            //    dynamic responsedata = JObject.Parse(transaction.TranFullResp);
            //    transaction.TranReqAmount = requestdata.tranamount;
            //    transaction.PAN = requestdata.PAN;
            //    transaction.TranFromAccount = requestdata.Fromaccount;
            //    transaction.CustomerName = requestdata.customerName;
            //    transaction.ResponseStatus = responsedata.responseStatus;
            //    transaction.RRN = responsedata.RRN;
            //    string word = responsedata.status;
            //    string[] words = word.Split(':');
            //    transaction.FT = words[1];
            //    string amorpm = transaction.TranDate.Substring(transaction.TranDate.Length - 2);
            //    transaction.TranDate = transaction.TranDate.Substring(0, 15) + " " + amorpm;
            //}

            creditapitransactions.Add(new CustomerTransferReportViewModel() {
               
               
                TranFromAccount = "12334",
                PAN = "test",
                TranReqAmount = "2000",
               
                ResponseStatus = "failed",
               
                TranDate = "03/01/2022"

            });
            Session["creditapitransactions"] = creditapitransactions;

            //string response = Connecttocore.GetHeartBeat();
            //JObject jobj = new JObject();
            //jobj = JObject.Parse(response);
            //dynamic result = jobj;
            List<biller> connections = new List<biller>();
            connections.Add(new biller
            {
                name = "EBS",
                connectivity = "faild",
                last_cnnection = "01/01/2022"
            });
            connections.Add(new biller
            {
                name = "AZ",
                connectivity = "Failed",
                last_cnnection = "03/01/2022"
            });
            

         
            ViewData["connections"] = connections;
            return View();
        }

        public JsonResult AJAXMonitoring()
        {
            List<CustomerTransferReportViewModel> creditapitransactions = ds.GetCurrentCreditAPITransaction();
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

            return data;
        }

        public ActionResult Update()
        {
            List<LatestTransactions> transactions = new List<LatestTransactions>();
            transactions = ds.getAllTransactions();
            ViewData["transactions"] = transactions;
            return PartialView(transactions);
        }
    }
}