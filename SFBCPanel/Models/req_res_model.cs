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
    }
}