using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SFBCPanel.Models
{
    public class Custreport
    {
        public List<SelectListItem> Branches { get; set; }
        /*public List<SelectListItem> AccTypes { get; set; }*/
        /*public List<SelectListItem> Currencies { get; set; }*/
        public List<SelectListItem> catgories { get; set; }
        public List<SelectListItem> CustomerStatus { get; set; }
        public List<SelectListItem> transactions_names { get; set; }
        public List<SelectListItem> transactions_statuses { get; set; }
        public List<SelectListItem> transactions_types { get; set; }



        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Display(Name = "Customer ID")]
        public String CustomerID { get; set; }

        [Display(Name = "Customer Branch")]
        public string Branch { get; set; }
        public string Count { get; set; }

        [Display(Name = "Customer Type")]
        public string CustomerType { get; set; }

        [Display(Name = "Customer Status")]
        public string CustStatus { get; set; }

        public String BranchCode { get; set; }
        public String AgentCode { get; set; }
        public String Name { get; set; }
        public String Quantity { get; set; }
        [Display(Name = "Phone NO")]
        public String Phone { get; set; }
        public String Biller { get; set; }
        public String CategoryCode { get; set; }
        public String group { get; set; }

        public String StatusCode { get; set; }
        [Display(Name = "Account Currency")]
        public string Currency { get; set; }

        [Display(Name = "Account Type")]
        public string AccountType { get; set; }


        [Display(Name = "Account Number")]
        public string AccountNumber { get; set; }
        [Display(Name = "To Account")]
        public string ToAccount { get; set; }
        [Display(Name = "From Date")]
        public string fromdate { get; set; }
        [Display(Name = "To Date")]
        public string todate { get; set; }

        public string customercreator { get; set; }
        public string customerfullname { get; set; }
        public string customeremail { get; set; }
        public string phonenumber { get; set; }
        public string address { get; set; }
        public string lastlogin { get; set; }
        public string lastip { get; set; }
        public string faildlogincount { get; set; }
        public string username { get; set; }
        public string category { get; set; }
        public string createdby { get; set; }
        public string user_email { get; set; }
        public string wrong_passwords { get; set; }
        public string channels { get; set; }
        public List<string> linkedAccounts { get; set; }

        public String delegator { get; set; }
        [Display(Name = "Agent Code ")]
        public string agent_code { get; set; }
        [Display(Name = "Agent Group ")]
        public string agent_group { get; set; }

        [Display(Name = "Company Name")]
        public string companyname { get; set; }

       

        [Display(Name = "Card Name")]
        public string cardname { get; set; }

        [Display(Name = "Submition Date")]
        public string submitiondate { get; set; }

        [Display(Name = "Status")]
        public string status { get; set; }

        [Display(Name = "Action")]
        public string action { get; set; }

        [Display(Name = "Date")]
        public string date { get; set; }

        [Display(Name = "Share")]
        public string share { get; set; }
        [Display(Name = "Driver Name")]
        public string drivername { get; set; }
        [Display(Name = "Car Plate")]
        public string carplate { get; set; }

        [Display(Name = "Period")]
        public string Period { get; set; }

        [Display(Name = "Next Share")]
        public string next_share { get; set; }

        [Display(Name = "Last Share")]
        public string last_share { get; set; }

        [Display(Name = "Name")]
        public string name { get; set; }

        [Display(Name = "Schedule Date")]
        public string schedule_date { get; set; }

      
    }
}