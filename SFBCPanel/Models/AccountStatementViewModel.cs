using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SFBCPanel.Models
{
    public class AccountStatementViewModel
    {
        [NotMapped]
        public SelectList AccountList { get; set; }
        //[Required(ErrorMessage = "*")]
        //[Display(Name = "Account #")]
        public string AccountNo { get; set; }

        public SelectList DropDownList { get; set; }

        public int? AccountID { get; set; }



        [Display(Name = "From Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        [RegularExpression(@"(^$)|(^\d{2}/\d{2}/\d{4})|(^((\d{1})|(\d{2}))/((\d{1})|(\d{2}))/(\d{4})\s((\d{1})|(\d{2}))[:]{1}((\d{1})|(\d{2}))[:]{1}((\d{1})|(\d{2}))\s((AM)|(PM)))",  ErrorMessageResourceName = "dateValidationError")]
        public string fromDate { get; set; }


        [Display(Name = "To Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        [RegularExpression(@"(^$)|(^\d{2}/\d{2}/\d{4})|(^((\d{1})|(\d{2}))/((\d{1})|(\d{2}))/(\d{4})\s((\d{1})|(\d{2}))[:]{1}((\d{1})|(\d{2}))[:]{1}((\d{1})|(\d{2}))\s((AM)|(PM)))",  ErrorMessageResourceName = "dateValidationError")]
        public string toDate { get; set; }

        //   [Remote("CheckType", "Home")]
        [Display(Name = "Number of Transaction")]
        public string tranno { get; set; }


        [Display(Name = "Transaction ID")]
        public int StateID { get; set; }

        [Display(Name = "Amount")]
        public string StateAmount { get; set; }

        [Display(Name = "TransactionType")]
        public string TranscationDirection { get; set; }

        [Display(Name = "Date")]
        public string Date { get; set; }

        [Display(Name = "Balance")]
        public string BalanceAfterTransaction { get; set; }

        //[Required(ErrorMessage = "*")]
        //[Display(Name = "Statment Type")]
        //public string StatementType { get; set; }
        [Display(Name = "Narration")]
        public string TranscationNarration { get; set; }
    }
}