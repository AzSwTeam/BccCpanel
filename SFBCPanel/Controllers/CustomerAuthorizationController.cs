using SFBCPanel.Models;
using SFBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SIBCPanel.Context;
using System.Web.Script.Serialization;

namespace SFBCPanel.Controllers
{
    public class CustomerAuthorizationController : Controller
    {
        DataSource ds = new DataSource();
        //
        // GET: /CustomerAuth/
        public ActionResult CustomerAuthorization()
        {
            //Response.AddHeader("Refresh", "5");
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["result"] != null)
            {
                ViewBag.SuccessMessage = Session["result"].ToString();
                Session["result"] = null;
            }

            //Session["bracode"] = "000";
            String branchcode = Session["user_branch"].ToString();

            List<CustomerAuthorization> customer = new List<CustomerAuthorization>();
            //customer = ds.PendingCustomer(branchcode);
            customer.Add(new CustomerAuthorization() { 
              CustomerID = "123",
              Customername = "rest",
              Customeraccount = "1234567890"
            
            });

            return View(customer);
        }

        public ActionResult CustomerAuthorizationrefresh()
        {
            if (Session["user_name"] == null)
            {
                RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                RedirectToAction("Login", "Login");
            }
            if (Session["result"] != null)
            {
                ViewBag.SuccessMessage = Session["result"].ToString();
                Session["result"] = null;
            }

            //Session["bracode"] = "000";
            String branchcode = Session["user_branch"].ToString();

            List<CustomerAuthorization> customer = new List<CustomerAuthorization>();
            // customer = ds.PendingCustomer(branchcode);
            customer.Add(new CustomerAuthorization()
            {
                CustomerID = "123",
                Customername = "rest",
                Customeraccount = "1234567890"

            });

            //var jsonresponse = new JavaScriptSerializer().Serialize(customer);
            //dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonresponse);

            JavaScriptSerializer js = new JavaScriptSerializer();
            var response = js.Serialize(customer);
            return Json(response);
        }

        public ActionResult CustomersTable()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            String branchcode = Session["user_branch"].ToString();

            List<CustomerAuthorization> customer = new List<CustomerAuthorization>();
            //customer = ds.PendingCustomer(branchcode);
            customer.Add(new CustomerAuthorization()
            {
                CustomerID = "123",
                Customername = "rest",
                Customeraccount = "1234567890"

            });
            return PartialView(customer);
        }

        public ActionResult Details(int id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            CustomerAuthorizationinfo model = new CustomerAuthorizationinfo();
            Session["user"] = id;
            List<CustomerAuthorizationinfo> customer = new List<CustomerAuthorizationinfo>();
            customer = ds.CustomerAuthorizationinfo(id.ToString());
            Session["customer"] = customer;
            foreach (var item in customer)
            {
                model.Branch = item.Branch;
                model.AccountType = item.AccountType;
                model.Customername = item.Customername;
                Session["customername"] = item.Customername;
                model.Currency = item.Currency;
                model.Customeraccount = item.Customeraccount;
                model.UserName = item.UserName;
                model.Address = item.Address;
                model.CustomerPhone = item.CustomerPhone;
                model.Email = item.Email;
                model.Profile = item.Profile;
                model.userid = item.userid;

            }
            model.authsts = "true";
            model.rjtsts = "false";
            Session["model"] = model;
            return View(model);
        }

        public ActionResult Authorize(int id, String status)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            int response = ds.updatecustomer(id.ToString(), "U");



            if (response != -1)
            {
                CustomerAuthorizationinfo model = new CustomerAuthorizationinfo();
                model = (CustomerAuthorizationinfo)Session["model"];
                //string usershorthand = "11" + model.Branch + model.Customeraccount;
                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Authorized customer registration", model.UserName + " - " + model.Customername, DateTime.Now.ToString());

                Session["result"] = "Customer Authorization Completed Successfuly";
                TempData["authorizedsuccess"] = "Customer Authorization Completed Successfully.";
                //return RedirectToAction("Index", "Home", new { area = "" });
                return RedirectToAction("CustomerAuthorization");
            }
            else
            {
                TempData["authorizedfail"] = "Customer Authorization failed.";
                return RedirectToAction("Details", id);
            }
        }
        public ActionResult Reject(int id, String status)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            int response = ds.updatecustomer(id.ToString(), "R");
            if (response != -1)
            {
                CustomerAuthorizationinfo model = new CustomerAuthorizationinfo();
                model = (CustomerAuthorizationinfo)Session["model"];
                //string usershorthand = "11" + model.Branch + model.Customeraccount;
                string adminbranch = ds.getbranchnameenglish(Session["user_branch"].ToString());
                ds.insertadminslog(Session["UserId"].ToString(), Session["user_name"].ToString(), adminbranch, Session["user_roleid"].ToString(), Session["user_status"].ToString(), "Rejected customer registration", model.UserName + " - " + model.Customername, DateTime.Now.ToString());

                Session["result"] = "Reject Completed Successfuly";
                // return RedirectToAction("Index", "Home", new { area = "" });
                return RedirectToAction("CustomerAuthorization");
            }
            else
            {

                return RedirectToAction("Details", id);
            }
        }
    }
}