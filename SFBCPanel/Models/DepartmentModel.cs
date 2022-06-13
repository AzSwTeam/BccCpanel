using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SFBCPanel.Models
{
    public class DepartmentModel
    {
        [Required]
        [Display(Name = "Department Code")]
        public string department_code { get; set; }
        [Required]
        [Display(Name = "Department Name")]
        public string department_name { get; set; }
        [Required]
        [Display(Name = "Department Status")]
        public string department_status { get; set; }
        [Display(Name = "Department Code No")]
        public string department_code_no { get; set; }
        [Required]
        [Display(Name = "Department Name Arabic")]
        public string department_name_arabic { get; set; }
        [Display(Name = "Department Database Link")]
        public string department_db_link { get; set; }
    }
}