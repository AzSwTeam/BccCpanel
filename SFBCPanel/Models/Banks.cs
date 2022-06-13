using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SFBCPanel.Models
{
    public class Banks
    {
        public List<SelectListItem> catgories { get; set; }

        public List<SelectListItem> bankname { get; set; }
        [Display(Name = "ID")]
        public int id { get; set; }
        [Display(Name = "Bank Code")]
        public string bank_code { get; set; }

        [Display(Name = "Bank")]
        public string bank_name { get; set; }
        [Display(Name = "Bank Description")]
        public string bank_description { get; set; }
        [Display(Name = "Action")]
        public string action { get; set; }

        [Display(Name = "Status")]
        public string status { get; set; }
        [Display(Name = "Role")]
        public string roleid { get; set; }
        [Display(Name = "Bank Card")]
        public string card { get; set; }
        [Display(Name = " Bank Account")]
        public string account { get; set; }


        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Display(Name = "Role Id")]
        public string RoleId { get; set; }

        [Display(Name = "User Id")]
        public string UserId { get; set; }

        [Display(Name = "User Status")]
        public string UserStatus { get; set; }
    }
}