using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SFBCPanel.Models
{
    public class Dispute
    {
        [Display(Name = "ID")]
        public string id { get; set; }
        [Display(Name = "Account from")]
        public string ACCOUNTFROM { get; set; }
        [Display(Name = "Account to")]
        public string ACCOUNTTO { get; set; }
        [Display(Name = "Amount")]
        public string AMOUNT { get; set; }
        [Display(Name = "Date/Time")]
        public string DATETIME { get; set; }
        [Display(Name = "Status")]
        public string STATUS { get; set; }
        [Display(Name = "Username")]
        public string USER_LOG { get; set; }
        [Display(Name = "Reason Code")]
        public string REASON_CODE { get; set; }
        [Display(Name = "Reason")]
        public string REASON { get; set; }
        [Display(Name = "User Entry")]
        public string USER_ENTRY { get; set; }
        [Display(Name = "Authorizor")]
        public string AUTHORIZOR { get; set; }
        [Display(Name = "FT")]
        public string FT { get; set; }
        [Display(Name = "RRN")]
        public string RRN { get; set; }
        [Display(Name = "Narriation")]
        public string NARRIATION { get; set; }
        [Display(Name = "Transaction ID")]
        public string TRANSACTIONID { get; set; }
        [Display(Name = "Comments")]
        public List<Comment> Comments { get; set; }
    }
}