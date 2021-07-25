using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SFBCPanel.Models
{
    public class req_res_model
    {
        [Display(Name = "ID")]
        public string ID { get; set; }
        [Display(Name = "Request Data")]
        public string Request_Data { get; set; }
        [Display(Name = "Response Data")]
        public string Response_Data { get; set; }
        [Display(Name = "Connection Response")]
        public string CONNECTION_RESPONSE { get; set; }
        [Display(Name = "Request Date")]
        public string REQUEST_DATE { get; set; }
        [Display(Name = "REsponse Date")]
        public string RESPONSE_DATE { get; set; }



        [Display(Name = "Biller Id")]
        public string Biller_id { get; set; }

        [Display(Name = "Transaction Date")]
        public string Transaction_date { get; set; }

        [Display(Name = "Biller Name")]
        public string Biller_name { get; set; }

        [Display(Name = "Customer Name")]
        public string Customer_name { get; set; }

        [Display(Name = "Voucher")]
        public string Voucher { get; set; }

        [Display(Name = "Bill Amount")]
        public string Bill_amount { get; set; }

        [Display(Name = "Trace Number")]
        public string Trace_number { get; set; }

        [Display(Name = "Biller Response")]
        public string Biller_response { get; set; }

        [Display(Name = "Bank Response")]
        public string Bank_response { get; set; }


    }
}