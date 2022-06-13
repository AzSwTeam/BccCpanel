using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SFBCPanel.Models
{
    public class Transferlimit
    {
        [Display(Name = "Id")]
        public int id { get; set; }
        [Display(Name = "Agent Name")]
        public string agent_name { get; set; }

        [Display(Name = "Agent Code")]
        public string agent_code { get; set; }
        [Display(Name = "Status")]
        public string status { get; set; }
        [Display(Name = "Phone_No")]
        public string phone { get; set; }
        [Display(Name = "Number of transactions")]
        public string number_limit { get; set; }


        [Display(Name = "Amount Limit")]
        public string amount_limit { get; set; }

        public string tran_id { get; set; }
        public string servicename { get; set; }
        public string daily_limit { get; set; }
    }
}