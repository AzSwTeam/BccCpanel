using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SFBCPanel.Models
{
    public class SalaryTransferViewModel
    {
        public string AccountNumber { get; set; }
        public string excelFile { get; set; }


        [Display(Name = "Group")]
        public String group { get; set; }

        [Display(Name = "Agent Code")]
        public string agent_code { get; set; }

        [Display(Name = "Delegator Name")]
        public string delegator_name { get; set; }

        [Display(Name = "Phone NO")]
        public string phone { get; set; }

        [Display(Name = "Status")]
        public string status { get; set; }


        [Display(Name = "Agent Type")]
        public string agentType { get; set; }

        [Display(Name = "Agent Name")]
        public String agent_name { get; set; }



        [Display(Name = "SalaryAccountNo")]
        public string salary_account_no { get; set; }

        //[Display(Name = "Amount")]
        [Display(Name = "Amount")]
        public string salary_amount { get; set; }

        // [Display(Name = "From File")]
        [Display(Name = "FromFile")]
        public string salary_file_name { get; set; }

        //[Display(Name = "From Account No.")]
        [Display(Name = "FromAccountNo")]
        public string salary_comp_act { get; set; }


        //[Display(Name = "Account No.")]
        [Display(Name = "AccountNo")]
        public string successfulAccount { get; set; }


        //[Display(Name = "Status")]
        [Display(Name = "Status")]
        public string successfulStatus { get; set; }

        [Display(Name = "ID")]
        public int id { get; set; }

        [Display(Name = "Agent ID")]
        public string agent_id { get; set; }

        [Display(Name = "Schedule Date")]
        public string date { get; set; }

      
        [Display(Name = "Action")]
        public string action { get; set; }

    }
}