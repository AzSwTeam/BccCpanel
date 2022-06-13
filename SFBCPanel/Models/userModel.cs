using SFBCPanel.Context;
using SIBCPanel.Context;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace SFBCPanel.Models
{


    public class userInsertModel
    {
        public List<SelectListItem> Roles { get; set; }
        public List<SelectListItem> Branches { get; set; }

        public List<SelectListItem> Departmentes { get; set; }


        [Required]
        [Display(Name = "First Name:")]
        public string name { get; set; }
        [Required]
        [Display(Name = "User Name:")]
        public string user_name { get; set; }
        
        [Display(Name = "Role Name:")]
        public string rolename { get; set; }
        
        [Display(Name = "Branch Name:")]

        public string branch_name { get; set; }
        [Required]
        public string roleid { get; set; }
        [Required]
        public string BranchCode { get; set; }

        [Display(Name = "Department Name:")]

        public string department_name { get; set; }

        
        [Required]
        public string DepartmentCode { get; set; }



        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Display(Name = "Role Id")]
        public string RoleId { get; set; }

        [Display(Name = "User Id")]
        public string UserId { get; set; }

        [Display(Name = "User Status")]
        public string UserStatus { get; set; }



    }

    public class userlist {
        public int user_id { get; set; }
            
        [Display(Name =  " User Name")]
        public string name { get; set; }
             
            
        [Display(Name = "Role")]
        public string rolename { get; set; }
           
        [Display(Name = "Department")]

        public string user_department { get; set; }

        [Display(Name = "User Status")]

        public string user_status { get; set; }


        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Display(Name = "Role Id")]
        public string RoleId { get; set; }

        [Display(Name = "User Id")]
        public string UserId { get; set; }

        [Display(Name = "User Status")]
        public string UserStatus { get; set; }


    }

    public class userUpdateModel
    {
       
        public List<SelectListItem> Departmentes { get; set; }
        public List<SelectListItem> Roles { get; set; }
        DataSource ds = new DataSource();
           public int user_id { get; set; }
        [Required]
        [Display(Name = "First Name:")]
        public string name { get; set; }
         [Required]
        [Display(Name = "User Name:")]
        public string user_name { get; set; }
          
         [Display(Name = "Role Name:")]
        public string rolename {get;set;}
          
         [Display(Name = "Department Name:")]
       
        public string department_name {get;set;}
         [Required]
         public string roleid { get; set; }
         [Required]
         public string DepartmentCode { get; set; }
    }
}