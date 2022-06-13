using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;

namespace SFBCPanel.Models
{

   


    public class Agent
    {
        public List<SelectListItem> Agent_Type { get; set; }
        public List<SelectListItem> Agent_Group { get; set; }


        public List<SelectListItem> Bank_By { get; set; }

        public List<SelectListItem> GroupShareAgent{ get; set; }
        public List<SelectListItem> PeriodShareAgent{ get; set; }
        public List<SelectListItem> banks { get; set; }
        public List<SelectListItem> bankname { get; set; }
        public List<SelectListItem> AgentGroups { get; set; }

        public List<Agent> agents { get; set; }
        public List<pageparameter> pages { get; set; }
        public int[] pagesid { get; set; }

        public string placeholder { get; set; }
        public List<SelectListItem> agentsName { get; set; }

        public List<Agent> agentsAcc { get; set; }


        //[Display(Name = "Card Name")]
        //public string cardname { get; set; }

        [Display(Name = "Submition Date")]
        public string submitiondate { get; set; }
        [Display(Name = "Creation Date")]
        public string date { get; set; }

        [Display(Name = "Share")]
        public string share { get; set; }
        [Display(Name = "Driver Name")]
        public string drivername { get; set; }
        [Display(Name = "Car Paylet")]
        public string carplate { get; set; }

        [Display(Name = "Creation Date")]
        public string create_date { get; set; }

        [Display(Name = "Next Share")]
        public string next_share { get; set; }

        [Display(Name = "Agent Type")]
        public string agenttype { get; set; }
        [Display(Name = "Message")]
        public string message { get; set; }



        [Display(Name = "Start Date")]
        public string insert_date { get; set; }
        public string Group { get; set; }
        public string Period { get; set; }
        [Display(Name = "Agent Type")]
        public string agentType { get; set; }
        [Display(Name = "Agent Group")]
        public string agentGroup { get; set; }
        [Display(Name = "Agent Code")]
        public string agent_code { get; set; }
        [Display(Name = "Agent Codes")]
        public string agent_codes { get; set; }
        [Display(Name = "Name")]
        public string name { get; set; }
        [Display(Name = "Phone No")]
        public string phone_no { get; set; }
        [Display(Name = "Delegator Name")]
        public string delegator_name { get; set; }
        [Display(Name = "Status")]
        public string status { get; set; }

        public String BranchCode { get; set; }
        public String CategoryCode { get; set; }
        [Display(Name = "Quantity")]
        public String quantity { get; set; }
        [Display(Name = "Operator")]
        public String Operator { get; set; }

        [Display(Name = "Action")]
        public String action { get; set; }

        [Display(Name = "Group")]
        public String group { get; set; }

        [Display(Name = "Period")]
        public String period { get; set; }

        [Display(Name = "Agent Name")]
        public String agent_name { get; set; }

        [Display(Name = "Full Name")]
        public string full_name { get; set; }

        public bool IsSelected { get; set; }

        public string authsts { get; set; }
        public string rjtsts { get; set; }

        [Display(Name = "Bank")]
        public string bank { get; set; }
        [Display(Name = "Amount")]
        public string amount { get; set; }
        [Display(Name = "Bank")]
        public string bank_name { get; set; }

        [Display(Name = "Company Name")]
        public string companyname { get; set; }

        [Display(Name = "From Date")]
        public String fromdate { get; set; }
        [Display(Name = "To Date")]
        public String todate { get; set; }
        public string lblconfirm { get; set; }

        public string pass { get; set; }

        [Display(Name = "Account Number")]
        public String account { get; set; }

        [Display(Name = "Account_NO Serial")]
        public string account_no { get; set; }

        [Display(Name = "Card Number")]
        public String card { get; set; }

        [Display(Name = "Bank Code")]
        public int bank_id { get; set; }


        [Display(Name = "Bank By")]
        public String bank_by { get; set; }

        
        [Display(Name = "ID")]
        public int id { get; set; }
        [Display(Name = " Group ID")]
        public int group_id { get; set; }

        [Display(Name = "Create By")]
        public string create_by { get; set; }

        [Display(Name = "Phone NO")]
        public string phone { get; set; }

        [Display(Name = "Email")]
        public string email { get; set; }


        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Display(Name = "Role Id")]
        public string RoleId { get; set; }

        [Display(Name = "User Id")]
        public string UserId { get; set; }

        [Display(Name = "User Status")]
        public string UserStatus { get; set; }

        [Display(Name = "From Account")]
        public string fromaccount { get; set; }


        [Display(Name = "To Account")]
        public string toaccount { get; set; }

        [Display(Name = "Transaction REF")]
        public string tranreference { get; set; }
    }
}