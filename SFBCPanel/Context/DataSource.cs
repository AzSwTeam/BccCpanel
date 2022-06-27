using System.Collections.Generic;
using System.Web.Mvc;
using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using cpanel.Models;
using SFBCPanel.Models;
using SFBCPanel;
using SFBCpanel.Models;
using FCBCPanel.Models;
using System.Data.OracleClient;
using System.Globalization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using iTextSharp.text;

namespace SIBCPanel.Context
{
    public class DataSource
    {
        //ConnectionString....
        private string conString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        //private string conString = "";

        //-----------------------GET chq------------------------------------------------------
        //
        public int updatechqsts(int id, string sts)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update cheque_reqs set req_status='" + sts + "'  where request_id=" + id;
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public int deleteprofile(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from tbl_rolemaster where roleid = '" + roleid + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int getprofileuserscount(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select count(user_log) as userscount from users where roleid = '" + roleid + "'", con);
                int count = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        count = int.Parse(dr[0].ToString());
                    }
                }
                return count;
            }
        }
        public string getbankid(String name)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select bankcode  from banks where bank_name = '" + name + "'", con);
                string code = "";
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        code = dr[0].ToString();
                    }
                }
                return code;
            }
        }

        public string getagentid(String name)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select agent_code  from agent where username = '" + name + "'", con);
                string code = "";
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        code = dr[0].ToString();
                    }
                }
                return code;
            }
        }

        public int getgroupid(String name)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id  from agent_groups where group_name = '" + name + "'", con);
                int id = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        id = int.Parse(dr[0].ToString());
                    }
                }
                return id;
            }
        }


        public int getagentusernameid(String name)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id  from agent where username = '" + name + "'", con);
                int id = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        id = int.Parse(dr[0].ToString());
                    }
                }
                return id;
            }
        }
        public int updatecard(int id, string sts)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update  card_reqs set req_status='" + sts + "'  where request_id=" + id;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public Boolean refreshcustomer(int userid, string customername, string phonenumber)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update users set user_mobile = '" + phonenumber + "',user_name =  '" + customername + "'  where user_id = " + userid + "";

                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public EPortReceipt GetEPortReceipt(string portsnotice)
        {
            EPortReceipt receipt = new EPortReceipt();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from EPORT where tran_payserviceid = '" + portsnotice + "'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    receipt.tran_id = dr["tranid"].ToString();
                    receipt.tran_paycustomercode = dr["tran_paycustomercode"].ToString();
                    receipt.tran_payserviceid = dr["tran_payserviceid"].ToString();
                    receipt.tran_bankode = dr["tran_bankode"].ToString();
                    receipt.tran_amount = dr["tran_amount"].ToString();
                    receipt.tran_customername = dr["tran_customername"].ToString();
                    receipt.tran_eportresponse = dr["tran_eportresponse"].ToString();
                    receipt.tran_plcno = dr["tran_plcno"].ToString();
                    receipt.tran_curr = dr["tran_curr"].ToString();
                    receipt.tran_bankvoucher = dr["tran_bankvoucher"].ToString();
                    receipt.tran_service = dr["tran_service"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return receipt;
        }

        public List<CustomerTransferReportViewModel> GetAllTransactions()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString(),
                        AccountType = dr["tran_name"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public CustomerTransferReportViewModel GetTransactionDetails(string tran_id)
        {
            CustomerTransferReportViewModel transaction = new CustomerTransferReportViewModel();
            using (OracleConnection connection = new OracleConnection(conString))
            {
                OracleCommand command = new OracleCommand("select * from trans_log inner join users on users.user_id = trans_log.user_id where tran_id = '" + tran_id + "'", connection);
                connection.Open();
                OracleDataReader dr = command.ExecuteReader();

                while (dr.Read())
                {
                    transaction.TranID = dr["tran_id"].ToString();
                    transaction.TranFullReq = dr["tran_req"].ToString();
                    transaction.TranFullResp = dr["tran_resp"].ToString();
                    transaction.TranDate = dr["tran_resp_date"].ToString();
                    transaction.TranStatus = dr["tran_status"].ToString();
                    transaction.TranResult = dr["tran_resp_result"].ToString();
                    transaction.TranAmount = dr["tran_amount"].ToString();
                    transaction.TranName = dr["tran_name"].ToString();
                    transaction.CustomerName = dr["user_name"].ToString();
                    transaction.User_log = dr["user_log"].ToString();
                }
                dr.Close();
                connection.Close();
            }
            return transaction;
        }

        public List<CustomerTransferReportViewModel> GetBillersReport()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select billers_payment_log.bbl_id,billers_payment_log.bbl_trandate,billers_statuses.bil_name,BILLERS_PAYMENT_LOG.bbl_billervoucher,BILLERS_PAYMENT_LOG.bbl_billamount,BILLERS_PAYMENT_LOG.bbl_bnkresponse,BILLERS_PAYMENT_LOG.bbl_reversalstatus,BILLERS_PAYMENT_LOG.bbl_sys_traceno from billers_payment_log inner join BILLERS_STATUSES on BILLERS_PAYMENT_LOG.bbl_billerid = BILLERS_STATUSES.bil_billerid", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        bbl_id = dr["bbl_id"].ToString(),
                        bbl_trandate = dr["bbl_trandate"].ToString(),
                        bil_name = dr["bil_name"].ToString(),
                        bbl_billervoucher = dr["bbl_billervoucher"].ToString(),
                        bbl_billamount = dr["bbl_billamount"].ToString(),
                        bbl_bnkresponse = dr["bbl_bnkresponse"].ToString(),
                        bbl_reversalstatus = dr["bbl_reversalstatus"].ToString(),
                        bbl_sys_traceno = dr["bbl_sys_traceno"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<req_res_model> getreq_res_log()
        {
            List<req_res_model> transactions = new List<req_res_model>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select BBL_ID,BBL_TRANDATE,BIL_NAME,BBL_BILLERVOUCHER,BBL_BILLAMOUNT,decode(BBL_BILLERRESPONSE,'-1','COMPLETED_FAIL', '-2','TO_BE_REVERSED','-3','REVERSED ','-4','REVERSAL_FAILED','0','COMPLETED_SUCCESFUL','1','TO_BE_PENDDED',BBL_BILLERRESPONSE)  BBL_BILLERRESPONSE,BBL_BNKREFRENCE,BBL_SYS_TRACENO from billers_payment_log inner join billers_statuses on billers_payment_log.BBL_BILLERID = billers_statuses.bil_billerid order by bbl_trandate desc", con);
                //OracleCommand cmd = new OracleCommand("select * from billers_payment_log inner join billers_statuses on billers_payment_log.BBL_BILLERID = billers_statuses.bil_billerid order by bbl_trandate desc", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();
                //String bnkRefernce;
                while (dr.Read())
                {

                    //dynamic jsonRequesrt = JsonConvert.DeserializeObject(dr["bbl_bnkrefrence"].ToString());
                    //bnkRefernce = jsonRequesrt["reference"];

                    transactions.Add(new req_res_model
                    {
                        //ID = dr["ID"].ToString(),
                        //Request_Data = dr["REQUEST_DATA"].ToString(),
                        //Response_Data = dr["RESPONSE_DATA"].ToString(),
                        //CONNECTION_RESPONSE = dr["CONNECTION_RESPONSE"].ToString(),
                        //RESPONSE_DATE = dr["RESPONSE_DATE"].ToString()




                        ID = dr["BBL_ID"].ToString(),
                        TRAN_Data = dr["BBL_TRANDATE"].ToString(),
                        Biller_Name = dr["BIL_NAME"].ToString(),
                        BILLER_VOUCHER = dr["BBL_BILLERVOUCHER"].ToString(),
                        BILL_AMOUNT = dr["BBL_BILLAMOUNT"].ToString(),
                        BBL_BILLERRESPONSE = dr["BBL_BILLERRESPONSE"].ToString(),
                        BBL_BNKREFRENCE = dr["BBL_BNKREFRENCE"].ToString(),
                        //BBL_BNKREFRENCE = bnkRefernce.ToString(),
                        BBL_SYS_TRACENO = dr["BBL_SYS_TRACENO"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<req_res_model> getfilteredreq_res_log(string fromdate, string todate, string biller)
        {
            string sqlbiller = "";

            List<req_res_model> transactions = new List<req_res_model>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select BBL_ID,BBL_TRANDATE,BIL_NAME,BBL_BILLERVOUCHER,BBL_BILLAMOUNT,decode(BBL_BILLERRESPONSE,'-1','COMPLETED_FAIL', '-2','TO_BE_REVERSED','-3','REVERSED ','-4','REVERSAL_FAILED','0','COMPLETED_SUCCESFUL','1','TO_BE_PENDDED',BBL_BILLERRESPONSE)  BBL_BILLERRESPONSE,BBL_BNKREFRENCE,BBL_SYS_TRACENO from billers_payment_log inner join billers_statuses on billers_payment_log.BBL_BILLERID = billers_statuses.bil_billerid  where BBL_BILLERID = '" + biller + "' and to_date(substr(bbl_trandate,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','yyyy-mm-dd') and to_date(substr(bbl_trandate,0,9),'dd-mon-yy') <= to_date('" + todate + "','yyyy-mm-dd') order by bbl_trandate desc ", con);
                //OracleCommand cmd = new OracleCommand("select * from billers_payment_log where BBL_BILLERID = '" + biller + "' and to_date(substr(bbl_trandate,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','yyyy-mm-dd') and to_date(substr(bbl_trandate,0,9),'dd-mon-yy') <= to_date('" + todate + "','yyyy-mm-dd') order by bbl_trandate desc ", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();
                //String bnkRefernce;
                while (dr.Read())
                {

                    transactions.Add(new req_res_model
                    {

                        ID = dr["BBL_ID"].ToString(),
                        TRAN_Data = dr["BBL_TRANDATE"].ToString(),
                        Biller_Name = dr["BIL_NAME"].ToString(),
                        BILLER_VOUCHER = dr["BBL_BILLERVOUCHER"].ToString(),
                        BILL_AMOUNT = dr["BBL_BILLAMOUNT"].ToString(),
                        BBL_BILLERRESPONSE = dr["BBL_BILLERRESPONSE"].ToString(),
                        BBL_BNKREFRENCE = dr["BBL_BNKREFRENCE"].ToString(),
                        // BBL_BNKREFRENCE = bnkRefernce.ToString(),
                        BBL_SYS_TRACENO = dr["BBL_SYS_TRACENO"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetAllAccountToAccountTransactions()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'To Bank Customer Transfer'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        UserId = dr["user_id"].ToString(),
                        AccountType = dr["tran_name"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetCreditAPITransaction()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'AccountToCardTransfer'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetCurrentCreditAPITransaction()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'AccountToCardTransfer' and rownum <= 30 order by tran_resp_date desc", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetCreditAPITransaction(string branch, string status)
        {
            string sqlbranch = ""; string sqlstatus = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'AccountToCardTransfer' " + sqlbranch + " " + sqlstatus + "", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetCreditAPITransaction(string branch, string status, string fromdate, string todate, int pageNumber)
        {
            string sqlbranch = ""; string sqlstatus = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";

            String sqlinc = "";
            int offset = pageNumber * 500;
            sqlinc = " OFFSET " + offset + "  ROWS FETCH NEXT 500 ROWS ONLY ";
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'AccountToCardTransfer' " + sqlbranch + " " + sqlstatus + " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy')>= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')" + sqlinc + "", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetAccountTransferTransactions(string branch, string status)
        {
            string sqlbranch = ""; string sqlstatus = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'To Bank Customer Transfer' " + sqlbranch + " " + sqlstatus + " ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> FilteredAccountToAccountTransactions(string branch, string status, string fromdate, string todate, int pageNumber)
        {
            string sqlbranch = ""; string sqlstatus = ""; String sqlinc = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";

            int offset = pageNumber * 500;
            sqlinc = " OFFSET " + offset + "  ROWS FETCH NEXT 500 ROWS ONLY ";


            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'To Bank Customer Transfer' " + sqlbranch + " " + sqlstatus + " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') " + sqlinc + " ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {

                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()


                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> FilteredAccountToAccountAllTransactions(string branch, string status, int pageNumber)
        {
            string sqlbranch = ""; string sqlstatus = ""; String sqlinc = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";

            int offset = pageNumber * 500;
            sqlinc = " OFFSET " + offset + "  ROWS FETCH NEXT 500 ROWS ONLY ";


            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                // OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'To Bank Customer Transfer' " + sqlbranch + " " + sqlstatus + " " + sqlinc + " ", con);
                OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'To Bank Customer Transfer' " + sqlbranch + " " + sqlstatus + " " + sqlinc + " ", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {

                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()


                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> FilteredAccountToAccountPrintTransactions(string branch, string status, string fromdate, string todate)
        {
            string sqlbranch = ""; string sqlstatus = ""; String sqlinc = "";

            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";




            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'To Bank Customer Transfer' " + sqlbranch + " " + sqlstatus + " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }


        public List<CustomerTransferReportViewModel> TotalTransactionsAmountsPerBranch(string branch_code, string fromdate, string todate)
        {
            string sqlbranch = "";
            if (branch_code != "000")
                sqlbranch = " where substr(users.account,3,3) = '" + branch_code + "'";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select tran_name as transaction_type,count(tran_name) as count,sum(tran_amount) as amount from trans_log inner join users on users.user_id = trans_log.user_id " + sqlbranch + " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') group by tran_name", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranResult = dr["transaction_type"].ToString(),
                        CurrencyCode = dr["count"].ToString(),
                        TranReqAmount = dr["amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> TotalTransactionsAmountsPerBranch(string branch_code)
        {
            string sqlbranch = "";
            if (branch_code != "000")
                sqlbranch = " where substr(users.account,3,3) = '" + branch_code + "' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select tran_name as transaction_type,count(tran_name) as count,sum(tran_amount) as amount from trans_log inner join users on users.user_id = trans_log.user_id " + sqlbranch + "  group by tran_name", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranResult = dr["transaction_type"].ToString(),
                        CurrencyCode = dr["count"].ToString(),
                        TranReqAmount = dr["amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<UsersMangementViewModel> TotalCustomerLogbPerDate(string fromdate, string todate)
        {


            List<UsersMangementViewModel> transactions = new List<UsersMangementViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select user_log,last_login,decode(user_status,'A','Active','D','Deactive','DE','Deleted','U','Unauthorized','P','Pending','N/A') as status ,decode(catogry,'1','Personal','2','Operator','3','Authorizor','N/A') as category,last_log_ip,user_id from users where to_date(substr(CREATED_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(CREATED_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new UsersMangementViewModel
                    {
                        Username = dr["user_log"].ToString(),
                        LoginTime = dr["last_login"].ToString(),
                        IpAddress = dr["last_log_ip"].ToString(),
                        UserStatus = dr["status"].ToString(),
                        Category = dr["category"].ToString(),
                        UserID = dr["user_id"].ToString()
                    });

                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }




        public List<CustSettreport> TotalSettlement_TransactionsPerDate(string fromdate, string todate)
        {


            List<CustSettreport> transactions = new List<CustSettreport>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select sbf_sett_id ,sbf_create_date ,sbf_sattus ,sbf_no_rec,sbf_no_sett_rec, substr(sbf_sett_file,16,8) as Settlement_File from settlement_biller_files where to_date(substr(sbf_create_date,0,11),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(sbf_create_date,0,11),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);
                // OracleCommand cmd = new OracleCommand("select sbf_sett_id ,sbf_create_date ,sbf_sattus ,sbf_no_rec,sbf_no_sett_rec, substr(sbf_sett_file,16,8) as Settlement_File from settlement_biller_files where to_date(substr(sbf_create_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(sbf_create_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustSettreport
                    {
                        sbf_sett_id = dr[0].ToString(),
                        sbf_create_date = dr[1].ToString(),
                        sbf_sattus = dr[2].ToString(),
                        sbf_no_rec = dr[3].ToString(),
                        sbf_no_sett_rec = dr[4].ToString(),
                        Settlement_File = dr[5].ToString(),
                    });

                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustSettreport> TotalSettlement_TransactionsPerAccount(string settlement_file, string fromaccount, string toaccount)
        {


            List<CustSettreport> transactions = new List<CustSettreport>();


            using (OracleConnection con = new OracleConnection(conString))
            {
                // OracleCommand cmd = new OracleCommand(" select  sbt_advice_no,bil_name,sbt_type,sbt_create_date,SUBSTR(sbt_sett_file,16,8) as sbt_sett_file from settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid where to_date(substr(SBT_CREATE_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(SBT_CREATE_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);  //and substr(sbt_sett_file,16,8) = '" + settlement_file + "'
                // OracleCommand cmd = new OracleCommand(" select  sbt_advice_no,bil_name,sbt_type,sbt_create_date,SUBSTR(sbt_sett_file,16,8) as sbt_sett_file from settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid ", con);
                OracleCommand cmd = new OracleCommand("SELECT sbt_advice_no , sbt_create_date , substr(sbt_sett_file,16,8) as sbt_sett_file , bil_name , sbt_type , sbt_amount , sbt_source_account , sbt_destination_account , sbt_destination_date , sbt_authorization_number , sbt_status FROM settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid and substr(sbt_sett_file,16,8) = '" + settlement_file + "'  and sbt_source_account = '" + fromaccount + "' and sbt_destination_account = '" + toaccount + "'", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustSettreport
                    {
                        sbt_advice_no = dr[0].ToString(),
                        sbt_create_date = dr[1].ToString(),
                        sbt_sett_file = dr[2].ToString(),
                        bil_name = dr[3].ToString(),
                        sbt_type = dr[4].ToString(),
                        sbt_amount = dr[5].ToString(),
                        sbt_source_account = dr[6].ToString(),
                        sbt_destination_account = dr[7].ToString(),
                        sbt_destination_date = dr[8].ToString(),
                        sbt_authorization_number = dr[9].ToString(),
                        sbt_status = dr[10].ToString(),
                    });

                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }


        public List<CustSettreport> GetSettlement_Transactions_Report_Details(string settlement_file)
        {


            List<CustSettreport> transactions = new List<CustSettreport>();


            using (OracleConnection con = new OracleConnection(conString))
            {
                // OracleCommand cmd = new OracleCommand(" select  sbt_advice_no,bil_name,sbt_type,sbt_create_date,SUBSTR(sbt_sett_file,16,8) as sbt_sett_file from settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid where to_date(substr(SBT_CREATE_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(SBT_CREATE_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);
                // OracleCommand cmd = new OracleCommand(" select  sbt_advice_no,bil_name,sbt_type,sbt_create_date,SUBSTR(sbt_sett_file,16,8) as sbt_sett_file from settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid ", con);
                OracleCommand cmd = new OracleCommand("SELECT sbt_advice_no , sbt_create_date , substr(sbt_sett_file,16,8) as sbt_sett_file , bil_name , sbt_type , sbt_amount , sbt_source_account , sbt_destination_account , sbt_destination_date , sbt_authorization_number , sbt_status FROM settlement_biller_transactions inner join billers_statuses   on  settlement_biller_transactions.SBT_BILLER_ID =  billers_statuses.bil_billerid and substr(sbt_sett_file,16,8) = '" + settlement_file + "' ", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustSettreport
                    {

                        sbt_advice_no = dr[0].ToString(),
                        sbt_create_date = dr[1].ToString(),
                        sbt_sett_file = dr[2].ToString(),
                        bil_name = dr[3].ToString(),
                        sbt_type = dr[4].ToString(),
                        sbt_amount = dr[5].ToString(),
                        sbt_source_account = dr[6].ToString(),
                        sbt_destination_account = dr[7].ToString(),
                        sbt_destination_date = dr[8].ToString(),
                        sbt_authorization_number = dr[9].ToString(),
                        sbt_status = dr[10].ToString(),
                    });


                }

                dr.Close();
                con.Close();
            }

            return transactions;
        }




        public List<CustSettreport> GetSettlement_Temps_Report_Details(string settlement_file)
        {


            List<CustSettreport> transactions = new List<CustSettreport>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select sbt_sett_biller_id, sbt_sett_transaction_date, sbt_sett_transaction_id, sbt_sett_bank_ref, sbt_sett_trace_number, sbt_sett_transaction_ref, sbt_sett_amount, sbt_sett_fees, sbt_sett_biller_response from settlement_biller_temp where substr(sbt_sett_file, 16, 8)  = '" + settlement_file + "' ", con);

                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustSettreport
                    {
                        sbt_sett_biller_id = dr[0].ToString(),
                        sbt_sett_transaction_date = dr[1].ToString(),
                        sbt_sett_transaction_id = dr[2].ToString(),
                        sbt_sett_bank_ref = dr[3].ToString(),
                        sbt_sett_trace_number = dr[4].ToString(),
                        sbt_sett_transaction_ref = dr[5].ToString(),
                        sbt_sett_amount = dr[6].ToString(),
                        sbt_sett_fees = dr[7].ToString(),
                        sbt_sett_biller_response = dr[8].ToString(),

                    });

                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }



        public List<CustomerTransferReportViewModel> GetTransactionPerBranch(string transaction_name, string fromdate, string todate)
        {
            string sqldate = "";// sqlbranch = "";
            //if (fromdate != "")
            //    sqldate = "  and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') ";

            string sqltransactionname = "";
            if (transaction_name != "All")
                sqltransactionname = " and tran_name = '" + transaction_name + "' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select branch_name,count(tran_amount) as count,sum(tran_amount) as amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where substr(users.account,3,3) = branch_code " + sqltransactionname + " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') group by branch_name", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranResult = dr["branch_name"].ToString(),
                        CurrencyCode = dr["count"].ToString(),
                        TranReqAmount = dr["amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetTransactionPerBranch(string transaction_name)
        {
            string sqltransactionname = "";
            if (transaction_name != "All")
                sqltransactionname = " and tran_name = '" + transaction_name + "' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select branch_name,count(tran_amount) as count,sum(tran_amount) as amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where substr(users.account,3,3) = branch_code " + sqltransactionname + "  group by branch_name", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranResult = dr["branch_name"].ToString(),
                        CurrencyCode = dr["count"].ToString(),
                        TranReqAmount = dr["amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> FilteredTransactionsInfo(string fromdate, string todate, string branch, string status, string accountnumber, string toaccount)
        {
            string sqldate = "", sqlbranch = "", sqlstatus = "", sqlaccountnumber = "", sqltoaccount = "";
            if (fromdate != "")
                sqldate = "  and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') ";
            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = '" + branch + "'  ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";
            if (accountnumber != "")
                sqlaccountnumber = " and users.user_log = '" + accountnumber + "' ";
            if (toaccount != "")
                sqltoaccount = " and tran_req like '%" + toaccount + "%' ";

            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log inner join users on trans_log.user_id = users.user_id where users.user_id > 0 " + sqldate + " " + sqlbranch + " " + sqlstatus + " " + sqlaccountnumber + " " + sqltoaccount + " ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_req_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        ResponseStatus = dr["tran_resp_result"].ToString(),
                        TranName = dr["tran_name"].ToString(),
                        TranAmount = dr["tran_amount"].ToString(),
                        CustomerName = dr["user_name"].ToString(),
                        AccountNumber = dr["user_log"].ToString(),
                        UserMobile = dr["user_mobile"].ToString(),
                        TranID = dr["tran_id"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> DateFilteredGetCreditAPITransaction(string fromdate, string todate)
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'AccountToCardTransfer' and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> DateFilteredGetviewcusTransaction(string fromdate, string todate)
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'AccountToCardTransfer' and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }

                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetAlternativeAccountTransferReport()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name = 'AccountToCardTransfer'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public List<CustomerTransferReportViewModel> GetAccountTransferReport()
        {
            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select * from trans_log where tran_name <> 'AccountToCardTransfer'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public string GetCurrencyName(string CurrencyCode)
        {
            string branchs = "", CurrencyName = "";

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandText = "select curr_name from currency where curr_code = '" + CurrencyCode + "'";

                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        if (dataReader["curr_name"] != DBNull.Value)
                        {
                            CurrencyName = (string)dataReader["curr_name"];
                        }
                    }
                    //branchs = branchs.Substring(1);
                    return CurrencyName;
                }
            }
        }
        public Boolean AuthorizeAccountType(string account_type_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update act_types set act_sts = '1' where act_type_code = '" + account_type_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean AuthorizeBranch(string branch_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update branchs set branch_sts = '1' where branch_code = '" + branch_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean AuthorizeDepartment(string department_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update departments set department_sts = '1' where department_code = '" + department_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean RejectAccountType(string account_type_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from act_types where act_type_code = '" + account_type_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean RejectBranch(string branch_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from branchs where branch_code = '" + branch_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        public Boolean RejectDepartment(string department_code)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from departments where department_code = '" + department_code + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }
        public List<AccountTypeModel> GetAllAccountTypes()
        {
            List<AccountTypeModel> accountTypes = new List<AccountTypeModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select act_type_code,act_name,act_name_ar,act_type_id from act_types", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        accountTypes.Add(new AccountTypeModel
                        {
                            account_type_code = dr[0].ToString(),
                            account_type = dr[1].ToString(),
                            account_type_arabic = dr[2].ToString(),
                            account_type_no = dr[3].ToString(),
                        });
                    }
                }
            }
            return accountTypes;
        }

        public List<AccountTypeModel> GetAllPendingAccountTypes()
        {
            List<AccountTypeModel> accountTypes = new List<AccountTypeModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                //OracleCommand cmd = new OracleCommand("select act_type_code,act_name,act_name_ar,act_type_id from act_types where act_sts = 'P'", con);
                OracleCommand cmd = new OracleCommand("select act_type_code,act_name,act_name_ar,act_type_id from act_types where act_sts = '1'", con);

                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        accountTypes.Add(new AccountTypeModel
                        {
                            account_type_code = dr[0].ToString(),
                            account_type = dr[1].ToString(),
                            account_type_arabic = dr[2].ToString(),
                            account_type_no = dr[3].ToString(),
                        });
                    }
                }
            }
            return accountTypes;
        }

        public List<BranchModel> GetAllBranchs()
        {
            List<BranchModel> branchs = new List<BranchModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select BRANCH_CODE,BRANCH_NAME,decode(BRANCH_STS,'0','Deactive','1','Active'),BRANCH_CODE_NO,BRANCH_NAME_AR from branchs", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        branchs.Add(new BranchModel
                        {
                            department_code = dr[0].ToString(),
                            department_name = dr[1].ToString(),
                            department_status = dr[2].ToString(),
                            department_code_no = dr[3].ToString(),
                            department_name_arabic = dr[4].ToString(),
                        });
                    }
                }
            }
            return branchs;
        }

        public List<DepartmentModel> GetAllDepartments()
        {
            List<DepartmentModel> department = new List<DepartmentModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select DEPARTMENT_CODE,DEPARTMENT_NAME,decode(DEPARTMENT_STS,'0','Deactive','1','Active' ,'2','Pending'),DEPARTMENT_CODE_NO,DEPARTMENT_NAME_AR from departments", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        department.Add(new DepartmentModel
                        {
                            department_code = dr[0].ToString(),
                            department_name = dr[1].ToString(),
                            department_status = dr[2].ToString(),
                            department_code_no = dr[3].ToString(),
                            department_name_arabic = dr[4].ToString(),
                        });
                    }
                }
            }
            return department;
        }

        public List<Charter> getUsersBranchsCount()
        {
            List<Charter> users = new List<Charter>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select department_name,count(user_id) as count from users inner join departments on users.user_department = departments.department_code group by department_name", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        users.Add(new Charter
                        {
                            name = dr[0].ToString(),
                            value = dr[1].ToString()
                        });
                    }
                }
            }
            return users;
        }

        public List<Charter> getBranchsTransactionsCount()
        {
            List<Charter> users = new List<Charter>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select branchs.branch_name,count(tm.tran_id) as count from ( select * from users inner join trans_log on users.user_id = trans_log.user_id ) tm inner join branchs on substr(account,3,3) = branch_code group by branchs.branch_name", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        users.Add(new Charter
                        {
                            name = dr[0].ToString(),
                            value = dr[1].ToString()
                        });
                    }
                }
            }
            return users;
        }

        public List<Charter> getAllStatuses()
        {
            List<Charter> users = new List<Charter>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select decode(user_status,'U','Authorized','P','Pending','D','Deactivated','A','Active','B','Blocked','DE','Deleted') as status,count(user_id) as count from users group by user_status", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        users.Add(new Charter
                        {
                            name = dr[0].ToString(),
                            value = dr[1].ToString()
                        });
                    }
                }
            }
            return users;
        }

        public List<Transferlimit> GetServicesByRole(string roleid)
        {
            List<Transferlimit> branchs = new List<Transferlimit>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select transfer_limit.tran_id,services.service_name,transfer_limit.amount_limit_transaction,transfer_limit.amount_limit_day,transfer_limit.tranno_limit_day from transfer_limit inner join services on transfer_limit.service_id = services.service_id and role_id = '" + roleid + "' and service_status = '1'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        branchs.Add(new Transferlimit
                        {
                            tran_id = dr[0].ToString(),
                            servicename = dr[1].ToString(),
                            amount_limit = dr[2].ToString(),
                            daily_limit = dr[3].ToString(),
                            number_limit = dr[4].ToString(),
                        });
                    }
                }
            }
            return branchs;
        }


        public List<Transferlimit> GetAgentByGroup(int groupid)
        {
            List<Transferlimit> agents = new List<Transferlimit>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select agent_code,username,mobile,decode(status,0,'Deactive',1,'Active') as status from agent where group_id = " + groupid + " and status = 1 ", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        agents.Add(new Transferlimit
                        {
                            agent_code = dr[0].ToString(),
                            agent_name = dr[1].ToString(),
                            phone = dr[2].ToString(),
                            status = dr[3].ToString()
                            // number_limit = dr[4].ToString(),
                        });
                    }
                }
            }
            return agents;
        }

        public List<profilelist> GetGroupInfo()
        {
            List<profilelist> branchs = new List<profilelist>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select s.agent_group_id, g.group_name, s.schedule_date, s.period, count(a.id) as Count_Agents from agent_groups g inner join agent a on g.id = a.group_id inner join schedule s on s.agent_group_id = g.id and s.status = 1 group by s.agent_group_id, g.group_name, s.schedule_date, s.period", con);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();


                    OracleDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            branchs.Add(new profilelist
                            {
                                group_id = int.Parse(dr[0].ToString()),
                                name = dr[1].ToString(),
                                inserted_date = dr[2].ToString(),
                                period = dr[3].ToString(),
                                agents_count = dr[4].ToString(),
                            });
                        }
                    }
                }
            }
            return branchs;
        }

        public Transferlimit GetSingleServicesByRole(string roleid)
        {
            Transferlimit service = new Transferlimit();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select transfer_limit.tran_id,services.service_name,transfer_limit.amount_limit_transaction,transfer_limit.amount_limit_day,transfer_limit.tranno_limit_day from transfer_limit inner join services on transfer_limit.service_id = services.service_id and role_id = '" + roleid + "' and service_status = '1'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        service.tran_id = dr[0].ToString();
                        service.servicename = dr[1].ToString();
                        service.amount_limit = dr[2].ToString();
                        service.daily_limit = dr[3].ToString();
                        service.number_limit = dr[4].ToString();
                    }
                }
            }
            return service;
        }

        public Boolean updatelimit(Transferlimit model)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update transfer_limit set amount_limit_transaction = '" + model.amount_limit + "',amount_limit_day = '" + model.daily_limit + "',tranno_limit_day = '" + model.number_limit + "' where tran_id = '" + model.tran_id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public List<BranchModel> GetAllPendingBranchs()
        {
            List<BranchModel> branchs = new List<BranchModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select BRANCH_CODE,BRANCH_NAME,decode(BRANCH_STS,'0','Deactive','1','Active','P','Pending'),BRANCH_CODE_NO,BRANCH_NAME_AR from branchs where branch_sts = 'P'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        branchs.Add(new BranchModel
                        {
                            department_code = dr[0].ToString(),
                            department_name = dr[1].ToString(),
                            department_status = dr[2].ToString(),
                            department_code_no = dr[3].ToString(),
                            department_name_arabic = dr[4].ToString(),
                        });
                    }
                }
            }
            return branchs;
        }

        public List<BranchModel> GetAllPendingDepartments()
        {
            List<BranchModel> branchs = new List<BranchModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select department_code,department_name,decode(department_status,'0','Deactive','1','Active','P','Pending'),department_code_no,department_name_arabic from departments where department_sts = 'P'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        branchs.Add(new BranchModel
                        {
                            department_code = dr[0].ToString(),
                            department_name = dr[1].ToString(),
                            department_status = dr[2].ToString(),
                            department_code_no = dr[3].ToString(),
                            department_name_arabic = dr[4].ToString(),
                        });
                    }
                }
            }
            return branchs;
        }

        public List<CurrencyModel> GetAllCurrencies()
        {
            List<CurrencyModel> currencies = new List<CurrencyModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select curr_code,curr_name,curr_sumry, DECODE (curr_sts,'1','Active','DeActive') from currency", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        currencies.Add(new CurrencyModel
                        {
                            currency_code = dr[0].ToString(),
                            currency_name = dr[1].ToString(),
                            currency_summary = dr[2].ToString(),
                            currency_status = dr[3].ToString(),
                        });
                    }
                }
            }
            return currencies;
        }

        public List<LatestTransactions> getAllTransactions()
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "getdetailedtransactions";

                OracleParameter pr1 = new OracleParameter("status", OracleType.VarChar, 2000);
                pr1.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr1);
                OracleParameter pr2 = new OracleParameter("ti", OracleType.VarChar, 2000);
                pr2.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr2);
                OracleParameter pr3 = new OracleParameter("tn", OracleType.VarChar, 2000);
                pr3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr3);
                OracleParameter pr4 = new OracleParameter("tst", OracleType.VarChar, 2000);
                pr4.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr4);
                OracleParameter pr5 = new OracleParameter("trr", OracleType.VarChar, 2000);
                pr5.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr5);
                OracleParameter pr6 = new OracleParameter("tran_req", OracleType.VarChar, 2000);
                pr6.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr6);
                OracleParameter pr7 = new OracleParameter("tran_date", OracleType.VarChar, 2000);
                pr7.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr7);
                OracleParameter pr8 = new OracleParameter("tran_amount", OracleType.VarChar, 2000);
                pr8.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pr8);
                cmd.Parameters.Add("p_cr", OracleType.Cursor).Direction = ParameterDirection.Output;

                con.Open();
                List<LatestTransactions> list = new List<LatestTransactions>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        LatestTransactions obj = new LatestTransactions();

                        if (dataReader["tran_id"] != DBNull.Value)
                        {
                            //obj.AccountID = (int)dataReader["acc_id"];
                            obj.TranId = Convert.ToInt32(dataReader["tran_id"]);
                        }
                        if (dataReader["tran_name"] != DBNull.Value)
                        {
                            obj.TranName = (string)dataReader["tran_name"];
                        }
                        if (dataReader["tran_status"] != DBNull.Value)
                        {
                            obj.TranStatus = (string)dataReader["tran_status"];
                        }
                        if (dataReader["tran_resp_result"] != DBNull.Value)
                        {
                            obj.TranResult = (string)dataReader["tran_resp_result"];
                        }
                        if (dataReader["tran_req"] != DBNull.Value)
                        {
                            obj.tranreq = (string)dataReader["tran_req"];
                        }
                        if (dataReader["tran_date"] != DBNull.Value)
                        {
                            obj.trandate = (string)dataReader["tran_date"];
                        }
                        if (dataReader["tran_amount"] != DBNull.Value)
                        {
                            obj.tranamount = (string)dataReader["tran_amount"];
                        }
                        list.Add(obj);
                    }
                    return list;
                }
            }
        }

        public string getgroupmaxid()
        {
            string maxcount = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("GETGROUPMAXID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                OracleParameter p3 = new OracleParameter("status", OracleType.VarChar, 2000);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                OracleParameter p1 = new OracleParameter("maxid", OracleType.VarChar, 2000);
                p1.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p1);
                cmd.Parameters.Add("p_cr", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader dr = cmd.ExecuteReader();  

                if (dr.Read())
                {
                    maxcount = dr["MAX(ID)"].ToString();
                }

                return maxcount;
            }
        }

        public int insertservice(ServiceInsertModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("INSERT INTO SERVICES  (service_id,service_name,service_code,service_status)VALUES(SERVSEQ.nextval,'" + model.service_name + "', RPAD(SERVSEQ.currval, 5, '0'),'A')", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public BranchModel getbranch(string branchcode)
        {
            BranchModel branch = new BranchModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  branch_code,branch_name,branch_sts,branch_code_no,branch_db_link,branch_name_ar from branchs where branch_code = " + branchcode, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    branch.department_code = dr["branch_code"].ToString();
                    branch.department_name = dr["branch_name"].ToString();
                    branch.department_status = dr["branch_sts"].ToString();
                    branch.department_name_arabic = dr["branch_name_ar"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return branch;
        }


        public DepartmentModel getdepartment(string departmentcode)
        {
            DepartmentModel department = new DepartmentModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  department_code,department_name,department_sts,department_code_no,department_name_ar from departments where department_code = " + departmentcode, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    department.department_code = dr["department_code"].ToString();
                    department.department_name = dr["department_name"].ToString();
                    department.department_status = dr["department_sts"].ToString();
                    department.department_name_arabic = dr["department_name_ar"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return department;
        }


        public Agent getAgentInfo(string agentcode)
        {
            Agent info = new Agent();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  agent_code,username,status,group_id ,mobile from agent where agent_code = '" + agentcode +"' ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    info.agent_code = dr["agent_code"].ToString();
                    info.agent_name = dr["username"].ToString();
                    info.status = dr["status"].ToString();
                    info.phone_no = dr["mobile"].ToString();
                    info.group_id = int.Parse(dr["group_id"].ToString());
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return info;
        }



        public int deletebranch(string branch_code)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from branchs where branch_code = '" + branch_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int deletedepartment(string department_code)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from departments where department_code = '" + department_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int Insertbranch(string department_code, string department_name, string department_name_arabic, string department_status, string department_code_no)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "insertdepartment";

                cmd.Parameters.Add("DEPARTMENTCODE", OracleType.VarChar).Value = department_code;
                cmd.Parameters.Add("DEPARTMENTNAME", OracleType.VarChar).Value = department_name;
                cmd.Parameters.Add("DEPARTMENTSTATUS", OracleType.VarChar).Value = department_status;
                cmd.Parameters.Add("DEPARTMENTCODENO", OracleType.VarChar).Value = department_code_no;
                cmd.Parameters.Add("DEPARTMENTNAMEARABIC", OracleType.VarChar).Value = department_name_arabic;
                OracleParameter p3 = new OracleParameter("res", OracleType.Int32);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                OracleParameter p4 = new OracleParameter("errcode", OracleType.VarChar, 2000);
                p4.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p4);
                OracleParameter p5 = new OracleParameter("errmsg", OracleType.VarChar, 2000);
                p5.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p5);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }



        public int GeneratePass(string agent_code)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "genaratepasswors";

                cmd.Parameters.Add("AGENTCODE", OracleType.VarChar).Value = agent_code;
               
                OracleParameter p3 = new OracleParameter("res", OracleType.Int32);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                OracleParameter p4 = new OracleParameter("errcode", OracleType.VarChar, 2000);
                p4.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p4);
                OracleParameter p5 = new OracleParameter("errmsg", OracleType.VarChar, 2000);
                p5.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p5);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }





        public List<SelectListItem> GetDisputeReasons()
        {
            using (OracleConnection con = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                List<SelectListItem> dispute_reasons = new List<SelectListItem>();
                OracleCommand cmd = new OracleCommand("GETDISPUTEREASONS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;
                con.Open();
                IDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    SelectListItem reason = new SelectListItem();
                    reason.Text = sdr["REASON"].ToString();
                    reason.Value = sdr["ID"].ToString();
                    dispute_reasons.Add(reason);
                }
                sdr.Close();
                con.Close();
                return dispute_reasons;
            }
        }

        public List<Dispute_Action_Model> GetDisputeActions()
        {
            using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                List<Dispute_Action_Model> actions = new List<Dispute_Action_Model>();
                OracleCommand command = new OracleCommand("GETDISPUTEACTIONS", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                connection.Open();
                IDataReader idr = command.ExecuteReader();
                while (idr.Read())
                {
                    Dispute_Action_Model action = new Dispute_Action_Model();
                    action.id = idr["ID"].ToString();
                    action.action = idr["ACTION"].ToString();
                    action.action_arabic = idr["ACTION_AR"].ToString();
                    action.status = idr["STATUS"].ToString();
                    action.action_code = idr["ACTION_CODE"].ToString();
                    action.action_status = idr["ACTION_STATUS"].ToString();
                    actions.Add(action);
                }
                idr.Close();
                connection.Close();
                return actions;
            }
        }

        public List<Dispute> GetAllDisputes()
        {
            using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                List<Dispute> Disputes = new List<Dispute>();
                OracleCommand command = new OracleCommand("GETALLDISPUTES", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                connection.Open();
                IDataReader idr = command.ExecuteReader();
                while (idr.Read())
                {
                    Dispute dispute = new Dispute();
                    dispute.id = idr["ID"].ToString();
                    dispute.ACCOUNTFROM = idr["ACCOUNTFROM"].ToString();
                    //dispute.ACCOUNTFROM = getbranchnameenglish(dispute.ACCOUNTFROM.Substring(2, 3) + " - " + getaccounttype(dispute.ACCOUNTFROM.Substring(5, 5)) + " - " + dispute.ACCOUNTFROM.Substring(13));
                    dispute.ACCOUNTTO = idr["ACCOUNTTO"].ToString();
                    dispute.AMOUNT = idr["AMOUNT"].ToString();
                    dispute.DATETIME = idr["DATETIME"].ToString();
                    dispute.STATUS = idr["STATUS"].ToString();
                    dispute.USER_LOG = idr["USER_LOG"].ToString();
                    dispute.REASON = idr["REASON"].ToString();
                    dispute.USER_ENTRY = idr["USER_ENTRY"].ToString();
                    dispute.AUTHORIZOR = idr["AUTHORIZOR"].ToString();
                    dispute.FT = idr["FT"].ToString();
                    dispute.RRN = idr["RRN"].ToString();
                    dispute.NARRIATION = idr["NARRIATION"].ToString();
                    Disputes.Add(dispute);
                }
                idr.Close();
                connection.Close();
                return Disputes;
            }
        }

        public List<Comment> GetDisputeComments(string dispute_id)
        {
            using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                List<Comment> Comments = new List<Comment>();
                OracleCommand command = new OracleCommand("getdisputecomments", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("dp_id", OracleType.VarChar).Value = dispute_id;
                command.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                connection.Open();
                IDataReader idr = command.ExecuteReader();
                while (idr.Read())
                {
                    Comment comment = new Comment();
                    comment.ID = idr["ID"].ToString();
                    comment.Dispute_id = idr["DISPUTE_ID"].ToString();
                    comment.Status = idr["STATUS"].ToString();
                    comment.Comment_text = idr["COMMENTS"].ToString();
                    comment.User_entry = idr["USER_ENTRY"].ToString();
                    comment.Reason = idr["REASON"].ToString();
                    comment.Action = idr["ACTION"].ToString();
                    Comments.Add(comment);
                }
                idr.Close();
                connection.Close();
                return Comments;
            }
        }

        public int InsertDispute(CustomerTransferReportViewModel model, string admin)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "INSERTDISPUTE";

                cmd.Parameters.Add("ACCOUNTFROM", OracleType.VarChar).Value = model.TranFromAccount.ToString();
                cmd.Parameters.Add("ACCOUNTTO", OracleType.VarChar).Value = model.TranToAccount.ToString();
                cmd.Parameters.Add("AMOUNT", OracleType.VarChar).Value = model.TranAmount.ToString();
                cmd.Parameters.Add("DATETIME", OracleType.VarChar).Value = model.TranDate.ToString();
                cmd.Parameters.Add("STATUS", OracleType.VarChar).Value = model.TranStatus.ToString();
                cmd.Parameters.Add("USER_LOG", OracleType.VarChar).Value = model.User_log.ToString();
                cmd.Parameters.Add("REASON_CODE", OracleType.VarChar).Value = model.selected_dispute.ToString();
                cmd.Parameters.Add("USER_ENTRY", OracleType.VarChar).Value = admin.ToString();
                cmd.Parameters.Add("AUTHORIZOR", OracleType.VarChar).Value = "N/A";
                cmd.Parameters.Add("FT", OracleType.VarChar).Value = model.FT.ToString();
                cmd.Parameters.Add("RRN", OracleType.VarChar).Value = model.RRN.ToString();
                cmd.Parameters.Add("NARRIATION", OracleType.VarChar).Value = model.Narriation.ToString();
                cmd.Parameters.Add("COMMENTS", OracleType.VarChar).Value = model.Comment.ToString();
                cmd.Parameters.Add("TRANSACTIONID", OracleType.VarChar).Value = model.TranID.ToString();
                OracleParameter p = new OracleParameter("STATUSOUT", OracleType.VarChar, 2000);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        //public Dispute GetDispute(string dispute_id)
        //{
        //    using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
        //    {
        //        Dispute dispute = new Dispute();
        //        OracleCommand command = new OracleCommand("GETDISPUTE", connection);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.Parameters.Add("dp_id", OracleType.VarChar).Value = dispute_id;
        //        command.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

        //        connection.Open();
        //        IDataReader idr = command.ExecuteReader();
        //        while (idr.Read())
        //        {
        //            dispute.id = idr["ID"].ToString();
        //            dispute.ACCOUNTFROM = idr["ACCOUNTFROM"].ToString();
        //            //dispute.ACCOUNTFROM = getbranchnameenglish(dispute.ACCOUNTFROM.Substring(2, 3) + " - " + getaccounttype(dispute.ACCOUNTFROM.Substring(5, 5)) + " - " + dispute.ACCOUNTFROM.Substring(13));
        //            dispute.ACCOUNTTO = idr["ACCOUNTTO"].ToString();
        //            dispute.AMOUNT = idr["AMOUNT"].ToString();
        //            dispute.DATETIME = idr["DATETIME"].ToString();
        //            dispute.STATUS = idr["STATUS"].ToString();
        //            dispute.USER_LOG = idr["USER_LOG"].ToString();
        //            dispute.REASON = idr["REASON"].ToString();
        //            dispute.USER_ENTRY = idr["USER_ENTRY"].ToString();
        //            dispute.AUTHORIZOR = idr["AUTHORIZOR"].ToString();
        //            dispute.FT = idr["FT"].ToString();
        //            dispute.RRN = idr["RRN"].ToString();
        //            dispute.NARRIATION = idr["NARRIATION"].ToString();
        //            dispute.TRANSACTIONID = idr["TRANSACTIONID"].ToString();
        //        }
        //        idr.Close();
        //        connection.Close();
        //        return dispute;
        //    }
        //}

        public Dispute GetDispute(string dispute_id)
        {
            using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                Dispute dispute = new Dispute();

                OracleCommand command = new OracleCommand("GETDISPUTE", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("dp_id", OracleType.VarChar).Value = dispute_id;
                command.Parameters.Add("cur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                connection.Open();
                IDataReader idr = command.ExecuteReader();
                while (idr.Read())
                {

                    dispute.id = idr["ID"].ToString();
                    dispute.ACCOUNTFROM = idr["ACCOUNTFROM"].ToString();
                    //dispute.ACCOUNTFROM = getbranchnameenglish(dispute.ACCOUNTFROM.Substring(2, 3) + " - " + getaccounttype(dispute.ACCOUNTFROM.Substring(5, 5)) + " - " + dispute.ACCOUNTFROM.Substring(13));
                    dispute.ACCOUNTTO = idr["ACCOUNTTO"].ToString();
                    dispute.AMOUNT = idr["AMOUNT"].ToString();
                    dispute.DATETIME = idr["DATETIME"].ToString();
                    dispute.STATUS = idr["STATUS"].ToString();
                    dispute.USER_LOG = idr["USER_LOG"].ToString();
                    dispute.REASON = idr["REASON"].ToString();
                    dispute.USER_ENTRY = idr["USER_ENTRY"].ToString();
                    dispute.AUTHORIZOR = idr["AUTHORIZOR"].ToString();
                    dispute.FT = idr["FT"].ToString();
                    dispute.RRN = idr["RRN"].ToString();
                    dispute.NARRIATION = idr["NARRIATION"].ToString();
                    dispute.TRANSACTIONID = idr["TRANSACTIONID"].ToString();
                }
                idr.Close();
                connection.Close();
                return dispute;
            }
        }

        public int InsertComment(CustomerTransferReportViewModel model, string admin)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "INSERTCOMMENT";

                cmd.Parameters.Add("DISPUTE_ID", OracleType.VarChar).Value = model.dispute_id;
                cmd.Parameters.Add("STATUS", OracleType.VarChar).Value = "U";
                cmd.Parameters.Add("COMMENTS", OracleType.VarChar).Value = model.Comment.ToString();
                cmd.Parameters.Add("USER_ENTRY", OracleType.VarChar).Value = admin;
                cmd.Parameters.Add("REASON_CODE", OracleType.VarChar).Value = model.REASON_CODE.ToString();
                cmd.Parameters.Add("ACTION_CODE", OracleType.VarChar).Value = model.ACTION_CODE.ToString();
                OracleParameter p = new OracleParameter("STATUSOUT", OracleType.VarChar, 2000);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }


        public int Updatebranch(BranchModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update branchs set branch_name = '" + model.department_name + "',branch_sts = '" + model.department_status + "' ,branch_code_no = '" + model.department_code_no + "',branch_name_ar = '" + model.department_name_arabic + "'  where branch_code ='" + model.department_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public int Updatedepartment(DepartmentModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update departments set department_name = '" + model.department_name + "',department_sts = '" + model.department_status + "' ,department_code_no = '" + model.department_code_no + "',department_name_ar = '" + model.department_name_arabic + "'  where department_code ='" + model.department_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int Updateagentgroup(DepartmentModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update schedule set department_name = '" + model.department_name + "',department_sts = '" + model.department_status + "' ,department_code_no = '" + model.department_code_no + "',department_name_ar = '" + model.department_name_arabic + "'  where department_code ='" + model.department_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public int insert(string name, string user_name, string roleid, string departmentcode)
        {
            OracleCommand cmd;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (roleid == "2")
                {
                    cmd = new OracleCommand("INSERT INTO security_master (USER_LOG,USER_PASS,USER_NAME,USER_LASTLOGIN,USER_LASTWORK,USER_ID,ROLEID,USER_DEPARTMENT,USER_PAS,USER_STAT)VALUES('" + user_name + "','R6K2zyfxJqbwmXqixfkRMw==','" + name + "','T',NULL,CP_USERID.nextval,'" + roleid + "','00',NULL,'A')", con);
                }
                else
                {
                    cmd = new OracleCommand("INSERT INTO security_master (USER_LOG,USER_PASS,USER_NAME,USER_LASTLOGIN,USER_LASTWORK,USER_ID,ROLEID,USER_DEPARTMENT,USER_PAS,USER_STAT)VALUES('" + user_name + "','R6K2zyfxJqbwmXqixfkRMw==','" + name + "','T',NULL,CP_USERID.nextval,'" + roleid + "','" + departmentcode + "',NULL,'A')", con);
                }
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public int Update(userUpdateModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update security_master set user_log ='" + model.user_name + "',user_name ='" + model.name + "',roleid='" + model.roleid + "',user_department ='" + model.DepartmentCode + "' where  user_id='" + model.user_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public int UpdateService(ServiceUpdateModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update SERVICES  set service_name ='" + model.service_name + "',service_status = '" + model.service_status + "' where  service_id='" + model.service_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public userUpdateModel getuserdata(int id)
        {
            userUpdateModel updatemodel = new userUpdateModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  user_id, user_log, user_name,roleid,user_department from security_master where user_id=" + id, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {

                    updatemodel.user_id = Convert.ToInt32(dr["user_id"].ToString());
                    updatemodel.roleid = dr["roleid"].ToString();
                    updatemodel.DepartmentCode = dr["user_department"].ToString();
                    updatemodel.user_name = dr["user_log"].ToString();
                    updatemodel.name = dr["user_name"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return updatemodel;
        }
        public ServiceUpdateModel getServiccedata(int id)
        {
            ServiceUpdateModel updatemodel = new ServiceUpdateModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select service_id,service_name,service_code,service_status from SERVICES  where service_id=" + id, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {

                    updatemodel.service_id = dr["service_id"].ToString();
                    updatemodel.service_code = dr["service_code"].ToString();
                    updatemodel.service_name = dr["service_name"].ToString();
                    updatemodel.service_status = dr["service_status"].ToString();

                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return updatemodel;
        }
        public List<SelectListItem> Populatecpanelstatuses()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //using (OracleConnection con = new OracleConnection(conString))
            //{
            //    string query = "select service_id,service_status from services";

            //    using (OracleCommand cmd = new OracleCommand(query))
            //    {
            //        cmd.Connection = con;
            //        con.Open();
            //        using (OracleDataReader sdr = cmd.ExecuteReader())
            //        {
            //            while (sdr.Read())
            //            {
            //                items.Add(new SelectListItem
            //                {
            //                    Text = sdr["service_status"].ToString(),
            //                    Value = sdr["service_id"].ToString(),
            //                });
            //            }
            //        }
            //        con.Close();
            //    }
            //}
            items.Add(new SelectListItem
            {
                Text = "A",
                Value = "1",
            });
            items.Add(new SelectListItem
            {
                Text = "DE",
                Value = "2",
            });
            return items;
        }

        public List<UsersChartsModel> GetChartsData(string branchcode)
        {
            List<UsersChartsModel> list = new List<UsersChartsModel>();
            List<float> numberslist = new List<float>();
            float sum = 0; int count = 0;
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select cat_name,count(users.user_id) as users from users inner join category on users.catogry = category.cat_id inner join security_master on SUBSTR(users.account,3,3) = '" + branchcode + "' group by cat_name";
                //temp query
                string query = "select cat_name,count(users.user_id) as users from users inner join category on users.catogry = category.cat_id group by cat_name";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            list.Add(new UsersChartsModel
                            {
                                category = sdr["cat_name"].ToString(),
                                userscount = int.Parse(sdr["users"].ToString()),
                            });
                            numberslist.Add(int.Parse(sdr["users"].ToString()));
                        }
                    }
                    con.Close();
                }
                foreach (var item in numberslist)
                {
                    sum = sum + item;
                }

                for (int i = 0; i < numberslist.Count; i++)
                {
                    numberslist[i] = numberslist[i] * 100 / sum;
                }

                foreach (var item in list)
                {
                    item.userscount = numberslist[count];
                    count++;
                }
            }
            return list;
        }

        public List<TransactionsDetailsModel> GetTransactionsDetails(string branchcode)
        {
            List<TransactionsDetailsModel> result = new List<TransactionsDetailsModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select distinct trans_log.tran_name as transaction_name,count(trans_log.tran_name) as transactions_count from trans_log inner join users on trans_log.user_id = users.user_id where SUBSTR(users.def_acc,3,3) = '" + branchcode + "' group by tran_name";
                //temp query 
                string query = "select distinct trans_log.tran_name as transaction_name,count(trans_log.tran_name) as transactions_count from trans_log inner join users on trans_log.user_id = users.user_id group by tran_name";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            result.Add(new TransactionsDetailsModel
                            {
                                transactiontype = sdr["Transaction_name"].ToString(),
                                transactioncount = int.Parse(sdr["Transactions_count"].ToString())
                            });
                        }
                    }
                    con.Close();
                }
            }
            return result;
        }

        public List<TransactionsDetailsModel> GetTransactionsCountsAndAmounts()
        {
            List<TransactionsDetailsModel> result = new List<TransactionsDetailsModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select distinct trans_log.tran_name as transaction_name,count(trans_log.tran_name) as transactions_count from trans_log inner join users on trans_log.user_id = users.user_id where SUBSTR(users.def_acc,3,3) = '" + branchcode + "' group by tran_name";
                //temp query 
                string query = "select distinct trans_log.tran_name as transaction_name  ,sum( trans_log.tran_amount )as  tran_amount,count(trans_log.tran_amount) as transactions_count from trans_log inner join users on  trans_log.user_id = users.user_id group by tran_name";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            result.Add(new TransactionsDetailsModel
                            {
                                transactiontype = sdr["transaction_name"].ToString(),
                                transactioncount = int.Parse(sdr["transactions_count"].ToString()),
                                transactionamount = int.Parse(sdr["tran_amount"].ToString()),
                            });
                        }
                    }
                    con.Close();
                }
            }
            return result;
        }

        public List<TransactionStatusesModel> GetTransactionStatusesDetails(string branchcode)
        {
            List<TransactionStatusesModel> result = new List<TransactionStatusesModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select tran_status as status,count(tran_status) as statuscount from trans_log inner join users on trans_log.user_id = users.user_id where SUBSTR(users.def_acc,3,3) = '" + branchcode + "' group by tran_status";
                //temp query 
                string query = "select tran_status as status,count(tran_status) as statuscount from trans_log inner join users on trans_log.user_id = users.user_id group by tran_status";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            result.Add(new TransactionStatusesModel
                            {
                                status = sdr["status"].ToString(),
                                count = int.Parse(sdr["statuscount"].ToString())
                            });
                        }
                    }
                    con.Close();
                }
            }
            return result;
        }

        public Boolean checkadminusernameavailability(string username)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(user_log) as count from security_master where user_log = '" + username + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadmingroupnameavailability(string name)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(group_name) as count from agent_groups where group_name = '" + name + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminagentcodeavailability(string id)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(agent_code) as count from agent where agent_code = '" + id + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminbankavailability(string name, string code)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(bankcode) as count from banks where bankcode = '" + code + "' or bank_name = '" + name + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminbankaccountcardavailability(string account, string card)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(bank_id) as count from account_profile where bank_account = '" + account + "' or bank_card = '" + card + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }



        public Boolean checkadminaschedulegroupavailability(int id)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(agent_group_id) as count from schedule where agent_group_id = " + id + "";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminasharetypeavailability(int groupid)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(agent_group_id) as count from schedule where agent_group_id = " + groupid + " ";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminagentaccountavailability(string account)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(account_number) as count from agent_accounts where account_number = '" + account + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadminagentcardavailability(string card)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(card) as count from agent_accounts where card= '" + card + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public Boolean checkadmindepartmentnameavailability(string departmentcode)
        {
            Boolean result = true;
            int count = 1;

            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select count(department_code) as count from departments where department_code = '" + departmentcode + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            count = int.Parse(sdr["count"].ToString());
                        }
                    }
                    con.Close();
                }
            }

            if (count > 0)
            {
                result = false;
            }
            return result;
        }

        public List<int> GetOnlineOfflineUsers(string branchcode)
        {
            string query;
            List<int> userslist = new List<int>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (branchcode == "000")
                {
                    query = "select count(users.user_id) as users from users where users.login_status = 1 union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 1 union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 2 union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 3 union all select count(users.user_id) as users from users where users.login_status = 0 union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 1 union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 2 union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 3";
                }
                else
                {
                    query = "select count(users.user_id) as users from users where users.login_status = 1 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 1 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 2 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 1 and users.catogry = 3 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 0 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 1 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 2 and SUBSTR(users.account,3,3) = '" + branchcode + "' union all select count(users.user_id) as users from users where users.login_status = 0 and users.catogry = 3 and SUBSTR(users.account,3,3) = '" + branchcode + "' ";
                }

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            userslist.Add(int.Parse(sdr["users"].ToString()));
                        }
                    }
                    con.Close();
                }
            }
            return userslist;
        }

        //-----------------Get User with Branch, Category and Status
        public List<Custreport> GetBranchUsersComplete(string branch, string category, string status, string fromdate, string todate)
        {
            String sqlbranch = "", sqlstatus = "", sqlcategory = "";
            List<Custreport> users = new List<Custreport>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (branch != "0" && branch != "000")
                    sqlbranch = " and  substr(account,3,3)='" + branch + "'";

                if (category != "0")
                    sqlcategory = "  and catogry = '" + category + "'";

                if (status != "0" && status != "All")
                    sqlstatus = "  and user_status = '" + status + "'";

                string query = "select user_name,def_acc,branch_name,decode(user_status,'A','Active','B','Blocked','U','Authorized','P','Pending','DE','Deleted','S','Stopped','D','DeActive') as status from users inner join branchs on substr(users.account,3,3) = branchs.branch_code where user_id > 0 " + sqlstatus + " " + sqlbranch + " and to_date(substr(created_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm-dd-yyyy') and to_date(substr(created_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm-dd-yyyy') order by branch_name";

                OracleCommand cmd = new OracleCommand(query, con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        users.Add(new Custreport
                        {
                            CustomerName = dr[0].ToString(),
                            AccountNumber = dr[1].ToString(),
                            Branch = dr[2].ToString(),
                            CustStatus = dr[3].ToString()
                        });
                    }
                }
            }
            return users;
        }

        //-----------------Get User with Branch, Category and Status
        public List<Custreport> GetBranchUsers(string branch, string category, string status, string fromdate, string todate)
        {
            String sqlbranch = "", sqlstatus = "", sqlcategory = "";
            List<Custreport> users = new List<Custreport>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (branch != "0" && branch != "000")
                    sqlbranch = " and  substr(account,3,3)='" + branch + "'";

                if (category != "0")
                    sqlcategory = "  and catogry = '" + category + "'";

                if (status != "0" && status != "All")
                    sqlstatus = "  and user_status = '" + status + "'";

                string query = "select branch_name,count(user_id) as count from users inner join branchs on substr(users.account,3,3) = branchs.branch_code where user_id > 0 and to_date(substr(created_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm-dd-yyyy') and to_date(substr(created_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm-dd-yyyy') " + sqlcategory + " " + sqlbranch + " " + sqlstatus + " group by branch_name order by branch_name";

                OracleCommand cmd = new OracleCommand(query, con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        users.Add(new Custreport
                        {
                            Branch = dr[0].ToString(),
                            Count = dr[1].ToString()
                        });
                    }
                }
            }
            return users;
        }

        public List<userlist> GetAllusers()
        {
            List<userlist> users = new List<userlist>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("SELECT user_name, user_id, r.name, d.department_name, decode(user_stat, 'A', 'Active', 'DE', 'Deleted', 'D', 'Deactive') as user_status FROM security_master u left outer join  departments d on u.user_department = d.department_code  left outer join cpanel_rolemaster r on u.roleid = r.roleid", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        users.Add(new userlist
                        {
                            name = dr[0].ToString(),
                            user_id = Convert.ToInt32(dr[1].ToString()),
                            user_department = dr[3].ToString(),
                            rolename = dr[2].ToString(),
                            user_status = dr[4].ToString()
                        });
                    }
                }


            }
            return users;
        }

        public List<SalaryTransferViewModel> GetAllAgentSchedule()
        {
            List<SalaryTransferViewModel> users = new List<SalaryTransferViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("" +
                    "select ID, AGENT_ID ,SCHEDULE_DATE , decode(status,'0','Deactive','1','Active')  as status from agent_schedule", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        users.Add(new SalaryTransferViewModel
                        {
                            id = int.Parse(dr[0].ToString()),
                            agent_id = dr[1].ToString(),
                            date = dr[2].ToString(),
                            status = dr[3].ToString()

                        });
                    }
                }


            }
            return users;
        }

        public List<profilelist> GetAllProfiles()
        {
            List<profilelist> profiles = new List<profilelist>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select cpanel_rolemaster.roleid,cpanel_rolemaster.name,cpanel_rolemaster.inserted_date,count(security_master.user_log)as usercount from cpanel_rolemaster left outer join security_master on cpanel_rolemaster.roleid = security_master.roleid group by cpanel_rolemaster.roleid,cpanel_rolemaster.name,cpanel_rolemaster.inserted_date", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        profiles.Add(new profilelist
                        {

                            role_id = Convert.ToInt32(dr[0].ToString()),
                            name = dr[1].ToString(),
                            inserted_date = dr[2].ToString(),
                            usercount = dr[3].ToString()

                        });
                    }
                }


            }
            return profiles;
        }

        public List<profilelist> GetAllCustomerProfiles()
        {
            List<profilelist> profiles = new List<profilelist>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select tbl_rolemaster.name,tbl_rolemaster.roleid,count(users.user_log)as usercount from tbl_rolemaster left outer join users on tbl_rolemaster.roleid = users.roleid group by tbl_rolemaster.roleid,tbl_rolemaster.name", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        profiles.Add(new profilelist
                        {
                            name = dr[0].ToString(),
                            group_id = Convert.ToInt32(dr[1].ToString()),
                            inserted_date = dr[3].ToString(),
                            agents_count = dr[2].ToString()

                        });
                    }
                }


            }
            return profiles;
        }

        public int getcpanelprofileuserscount(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select count(user_log) as userscount from security_master where roleid = '" + roleid + "'", con);
                int count = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        count = int.Parse(dr[0].ToString());
                    }
                }
                return count;
            }
        }

        public int getcpanelagentcount(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select count(a.id) as Count_Agents from agent_groups g inner join agent a on g.id = a.group_id  where g.id = " + roleid + "", con);
                int count = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        count = int.Parse(dr[0].ToString());
                    }
                }
                return count;
            }
        }


        public int deletecpanelprofile(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from cpanel_rolemaster where roleid = '" + roleid + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int deletecpanelprofilemapping(int roleid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from cpanel_rolemenumapping where roleid = '" + roleid + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        ///
        public Boolean update_Agent_A(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_schedule set status = '1' where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_Agent_D(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_schedule set status = '0' where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        public Boolean update_Agent_DD(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from agent_schedule  where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }














        ///
        public Boolean update_sts_banks_A(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update banks set status = 1 where bankcode = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }
        public Boolean update_sts_banks_D(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update banks set status = 0 where bankcode = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }
        public Boolean deleteBank(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from banks where bankcode = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_acc_banks_A(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update account_profile set status = '1' where id = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        //public Boolean update_card_banks_A(int id)
        //{
        //    Boolean response = false;
        //    using (OracleConnection con = new OracleConnection(conString))
        //    {
        //        string query = "update card_profile set status = '1' where id = " + id + "";
        //        OracleCommand cmd = new OracleCommand(query, con);
        //        con.Open();
        //        int result = -1;
        //        result = cmd.ExecuteNonQuery();
        //        if (result == -1)
        //        {
        //            response = false;
        //        }
        //        else
        //        {
        //            response = true;
        //        }
        //    }
        //    return response;
        //}
        public Boolean update_acc_banks_D(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update account_profile set status = '0' where id = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        //public Boolean update_card_banks_D(int id)
        //{
        //    Boolean response = false;
        //    using (OracleConnection con = new OracleConnection(conString))
        //    {
        //        string query = "update card_profile set status = '0' where id = " + id + "";
        //        OracleCommand cmd = new OracleCommand(query, con);
        //        con.Open();
        //        int result = -1;
        //        result = cmd.ExecuteNonQuery();
        //        if (result == -1)
        //        {
        //            response = false;
        //        }
        //        else
        //        {
        //            response = true;
        //        }
        //    }
        //    return response;
        //}
        public Boolean deleteAccBank(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from account_profile where id = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        //public Boolean deleteCardBank(int id)
        //{
        //    Boolean response = false;
        //    using (OracleConnection con = new OracleConnection(conString))
        //    {
        //        string query = "delete from card_profile where id = " + id + "";
        //        OracleCommand cmd = new OracleCommand(query, con);
        //        con.Open();
        //        int result = -1;
        //        result = cmd.ExecuteNonQuery();
        //        if (result == -1)
        //        {
        //            response = false;
        //        }
        //        else
        //        {
        //            response = true;
        //        }
        //    }
        //    return response;
        //}


        /// <summary>
        /// Agent 
        /// </summary>
        /// <returns></returns>
        /// 


        public Boolean activegroup(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_groups set status = 1 where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean deactivegroup(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_groups set status = 0 where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }
        public Boolean deletegroup(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from agent_groups where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean deletegroupschedule(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from schedule where id = " + id + " ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean deletesharetype(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from share_type where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        public Boolean deleteAgent(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from agent where agent_code =  '" + id + "' ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_CreateAgent_A(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent set status = 1 where agent_code = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_CreateAgent_D(string id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent set status = 0 where agent_code = '" + id + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        ///agent
        public Boolean deleteAgentAcc(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "delete from agent_accounts where id =  " + id + " ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_CreateAgentAcc_A(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_accounts set status = 1 where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean update_CreateAgentAcc_D(int id)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_accounts set status = 0 where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }



        public List<Banks> GetBanks()
        {
            List<Banks> banks = new List<Banks>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select bank_name,bankcode,bank_description,decode(status,0,'Deactive',1,'Active')as  status from banks where status <> 2", con);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        banks.Add(new Banks
                        {

                            bank_name = dr[0].ToString(),
                            bank_code = dr[1].ToString(),
                            bank_description = dr[2].ToString(),
                            status = dr[3].ToString()

                        });
                    }
                }


                //con.Close();
            }

            return banks;
        }

        /// <summary>
        /// /Get Salaries item by item 
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// //-----------------------------------getSalaries---------------------
        public List<SalaryTransferViewModel> getSalaries(string user_id, string fileName)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query =
                    "select salary_account_no,salary_amount,salary_file_name,salary_comp_act from nb_salary_temp WHERE " +
                    "salary_status = 'N' and salary_user_id = '" + user_id + "' and salary_file_name = '" + fileName +
                    "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<SalaryTransferViewModel> list = new List<SalaryTransferViewModel>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        SalaryTransferViewModel obj = new SalaryTransferViewModel();
                        //if (dataReader["acc_id"] != DBNull.Value)
                        //{
                        if (dataReader["salary_account_no"] != DBNull.Value)
                        {
                            //obj.AccountID = (int)dataReader["acc_id"];
                            obj.salary_account_no = (string)dataReader["salary_account_no"];
                        }
                        if (dataReader["salary_amount"] != DBNull.Value)
                        {
                            obj.salary_amount = (string)dataReader["salary_amount"];
                        }
                        if (dataReader["salary_file_name"] != DBNull.Value)
                        {
                            obj.salary_file_name = (string)dataReader["salary_file_name"];
                        }
                        if (dataReader["salary_comp_act"] != DBNull.Value)
                        {
                            obj.salary_comp_act = (string)dataReader["salary_comp_act"];
                        }
                        list.Add(obj);
                        //}
                    }

                    return list;

                }

            }

        }



        /// //-----------------------------------getSalariesAuth---------------------
        //public List<SalaryAuthViewModel> getSalariesAuth(string user_id, string fileName)
        //{
        //    using (OracleConnection con = new OracleConnection(conString))
        //    {
        //        string query =
        //            "select salary_branch,salary_account_type,salary_account_no,salary_currency,salary_amount,salary_file_name,salary_comp_act,SALARY_ID from nb_salary_temp WHERE " +
        //            "salary_status = 'N' and salary_file_name = '" + fileName +
        //            "'";

        //        OracleCommand cmd = new OracleCommand(query, con);

        //        con.Open();

        //        List<SalaryAuthViewModel> list = new List<SalaryAuthViewModel>();
        //        using (IDataReader dataReader = cmd.ExecuteReader())
        //        {
        //            while (dataReader.Read())
        //            {
        //                SalaryAuthViewModel obj = new SalaryAuthViewModel();
        //                //if (dataReader["acc_id"] != DBNull.Value)
        //                //{
        //                if (dataReader["salary_branch"] != DBNull.Value)
        //                {
        //                    obj.salary_Branch = (string)dataReader["salary_branch"];
        //                }
        //                if (dataReader["salary_account_type"] != DBNull.Value)
        //                {
        //                    obj.salary_account_Type = (string)dataReader["salary_account_type"];
        //                }
        //                if (dataReader["salary_account_no"] != DBNull.Value)
        //                {
        //                    //obj.AccountID = (int)dataReader["acc_id"];
        //                    obj.salary_account_no = (string)dataReader["salary_account_no"];
        //                }
        //                if (dataReader["salary_currency"] != DBNull.Value)
        //                {
        //                    obj.salary_currency = (string)dataReader["salary_currency"];
        //                }
        //                if (dataReader["salary_amount"] != DBNull.Value)
        //                {
        //                    obj.salary_amount = (string)dataReader["salary_amount"];
        //                }
        //                if (dataReader["salary_file_name"] != DBNull.Value)
        //                {
        //                    obj.salary_file_name = (string)dataReader["salary_file_name"];
        //                }
        //                if (dataReader["salary_comp_act"] != DBNull.Value)
        //                {
        //                    obj.salary_comp_act = (string)dataReader["salary_comp_act"];
        //                }
        //                if (dataReader["SALARY_ID"] != DBNull.Value)
        //                {
        //                    obj.salary_id = dataReader["SALARY_ID"].ToString();
        //                }

        //                list.Add(obj);
        //                //}
        //            }

        //            return list;

        //        }

        //    }

        //}


        //---------------------------------------------------------get FileID --------------------------------//
        public String getSalaryFileID(string user_id, string fileName)
        {
            String fileID = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                /* string query = " SELECT acc_id,acc_no from user_acc_link where user_id =" + user_id +
                                " and substr(acc_no,14)=" + act;*/

                string query = "select file_id from salary_files where user_id ='" + user_id + "' and file_name ='" + fileName + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {


                        if (dataReader["file_id"] != DBNull.Value)
                        {
                            fileID = Convert.ToInt32(dataReader["file_id"]).ToString();

                        }


                    }

                    return fileID;

                }

            }

        }



        //----------------------- update FiLE SALARY ITEMS----------------------------------------------
        //
        public int updatesalaryFile(string user_id, string FILE_NAME, string acc, string sts)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update nb_salary_temp  set SALARY_STATUS ='" + sts +
                               "',SALARY_PROCESS_DATE=sysdate where SALARY_USER_ID=" + user_id +
                               "   and SALARY_FILE_NAME='" + FILE_NAME + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }



        }

        //----------------------- update FiLE SALARY ITEMS----------------------------------------------
        //
        public int updatesalaryitems(string salaryId, string user_id, string FILE_NAME, string acc, string sts)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update nb_salary_temp  set SALARY_STATUS ='" + sts +
                               "',SALARY_AUTHORIZER_ID = '" + user_id + "' ,SALARY_PROCESS_DATE=sysdate where SALARY_ID=" + salaryId +
                               "  and SALARY_FILE_NAME='" + FILE_NAME + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();

                if (sts.StartsWith("Your Transaction Complete Secussfully"))
                {
                    query = "update salary_files set NO_OF_PROCESS_ROWS= TO_NUMBER(NO_OF_PROCESS_ROWS)+1 where  no_of_process_rows < no_of_rows and status = 'RWS' and file_name ='" + FILE_NAME + "'";
                    cmd = new OracleCommand(query, con);


                    result = -1;
                    result = cmd.ExecuteNonQuery();
                }
                return result;

            }



        }

        //-----------------------------------InsertTranLog---------------------
        /// <summary>
        /// Insert into Log 
        /// all the info about each transaction
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="tranName"></param>
        /// <param name="req"></param>
        /// <param name="resp"></param>
        /// <param name="status"></param>
        /// <param name="respResult"></param>
        /// <returns></returns>
        public int InsertTranLog(string user_id, string tranName, string req, string resp, string status,
            string respResult, string tranamount, string token)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query =
                    "INSERT INTO trans_log (TRAN_ID,TRAN_REQ,TRAN_RESP,TRAN_REQ_DATE,TRAN_RESP_DATE,TRAN_STATUS,TRAN_RESP_RESULT,USER_ID,TRAN_NAME,tran_amount,tran_token)" +
                    "VALUES(tranlog.nextval,'" + req + "','" + resp + "',sysdate,sysdate,'" + status + "','" +
                    respResult + "','" + user_id + "','" + tranName + "','" + tranamount + "','" + token + "')";
                //string query = "INSERT INTO trans_log (TRAN_ID,TRAN_REQ,TRAN_RESP,TRAN_REQ_DATE,TRAN_RESP_DATE)" +
                //               "VALUES(tranlog.nextval,'" + req + "','"+ resp +"',sysdate,sysdate,sysdate)";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;

                result = cmd.ExecuteNonQuery();



                return result;

            }
        }


        //----------------------- INSERT FiLE SALARY ITEMS----------------------------------------------
        //
        public int insertNileBankfilesalaryitems(string user_id, string serial, string Branch, string accType, string acc, string amount, string direction, string status, string narration, string currency, string FILE_NAME, string acccomp)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                /*string query =
                    "INSERT INTO nb_salary_temp (SALARY_ID,SALARY_USER_ID,SALARY_ACCOUNT_NO,SALARY_AMOUNT,SALARY_STATUS,SALARY_FILE_NAME,SALARY_COMP_ACT,SALARY_PROCESS_DATE,SALARY_REQ_DATE)" +
                    "VALUES(salarytemp.nextval," + user_id + ",'" + acc + "','" + amount + "','P','" + FILE_NAME +
                    "','" + acccomp + "',sysdate,sysdate)";*/
                string query1 = "select act_type_code from act_types where act_type_id='" + accType + "'";

                currency = "736";

                OracleCommand cmd2 = new OracleCommand(query1, con);

                con.Open();
                string acctypenew = cmd2.ExecuteOracleScalar().ToString();
                con.Close();
                string query =
                    "INSERT INTO nb_salary_temp (salary_id,salary_user_id,salary_serial,salary_branch,salary_account_type,salary_account_no,salary_amount,salary_direction,salary_status,salary_narration,salary_currency,salary_file_name,salary_comp_act,salary_process_date,salary_req_date) " +
                    "Values(salarytemp.nextval," + user_id + ",'" + serial + "','" + Branch + "','" + acctypenew + "','" + acc + "','" +
                    amount + "','" + direction + "','" + status + "','" + narration + "','" + currency + "','" +
                    FILE_NAME + "','" + acccomp + "',sysdate,sysdate)";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }



        }


        public int insertAgentScheduleitems(string agentcode, string agentname,string phone,string delegatorname)
        {
            //using (OracleConnection con = new OracleConnection(conString))
            //{
            //    /*string query =
            //        "INSERT INTO nb_salary_temp (SALARY_ID,SALARY_USER_ID,SALARY_ACCOUNT_NO,SALARY_AMOUNT,SALARY_STATUS,SALARY_FILE_NAME,SALARY_COMP_ACT,SALARY_PROCESS_DATE,SALARY_REQ_DATE)" +
            //        "VALUES(salarytemp.nextval," + user_id + ",'" + acc + "','" + amount + "','P','" + FILE_NAME +
            //        "','" + acccomp + "',sysdate,sysdate)";*/
            //    string query = "INSERT INTO agent_schedule (ID,CREATE_BY,CREATION_DATE,SCHEDULE_DATE,STATUS,AGENT_ID) VALUES(schedule_id_seq.nextval, 'admin', SYSDATE, '" + date + "', 0, '" + agentcode+ "')";


            //    con.Open();
            //    OracleCommand cmd = new OracleCommand(query, con);


            //    //string acctypenew = cmd.ExecuteOracleScalar().ToString();

            //    //string query =
            //    //    "INSERT INTO nb_salary_temp (salary_id,salary_user_id,salary_serial,salary_branch,salary_account_type,salary_account_no,salary_amount,salary_direction,salary_status,salary_narration,salary_currency,salary_file_name,salary_comp_act,salary_process_date,salary_req_date) " +
            //    //    "Values(salarytemp.nextval," + user_id + ",'" + serial + "','" + Branch + "','" + acctypenew + "','" + acc + "','" +
            //    //    amount + "','" + direction + "','" + status + "','" + narration + "','" + currency + "','" +
            //    //    FILE_NAME + "','" + acccomp + "',sysdate,sysdate)";

            //   // OracleCommand cmd = new OracleCommand(query, con);

            //    //con.Open();
            //    int result = -1;
            //    result = cmd.ExecuteNonQuery();
            //    con.Close();


            //    return result;

            //}
            int result = -1;
            using (OracleConnection con = new OracleConnection(conString))
            {

                
                // string query = "INSERT INTO agent_schedule (ID,CREATE_BY,CREATION_DATE,SCHEDULE_DATE,STATUS,AGENT_ID) VALUES(schedule_id_seq.nextval, 'admin', SYSDATE, '" + date + "', 0, '" + agentcode + "')";
                
                
                
                
                //string query = "INSERT INTO agent_schedule (ID,CREATE_BY,CREATION_DATE,SCHEDULE_DATE,STATUS,AGENT_ID) VALUES(schedule_id_seq.nextval, 'admin', SYSDATE, to_date('" + date + "','dd/mm/yyyy'), 0, '" + agentcode + "')";
                string query = "insert into agent(id,agent_code,username, mobile, agent_type,delegator_name,group_id, status) values(agent_id_seq.nextval,'" + agentcode + "','" + agentname + "' ,'" + phone + "','Corporate','" + delegatorname + "',0,2) ";

                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();

                result = cmd.ExecuteNonQuery();

            }
            return result;

        }

        public int TotalAmount()
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select count(*) from agent_schedule", con);
                int count = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        count = int.Parse(dr[0].ToString());
                    }
                }
                return count;
            }

        }




        //----------------------- Reject FiLE SALARY Status----------------------------------------------
        //
        public int Rejectsalary(string user_id, string FILE_NAME)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update nb_salary_temp  set SALARY_STATUS ='Rj', SALARY_PROCESS_DATE=sysdate, salary_authorizer_id = '" + user_id + "' where SALARY_FILE_NAME='" + FILE_NAME + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                string query2 = "update salary_files  set STATUS ='Rj', salary_authorizer_id = '" + user_id + "' where FILE_NAME='" + FILE_NAME + "'";

                OracleCommand cmd2 = new OracleCommand(query2, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                result = cmd2.ExecuteNonQuery();



                return result;

            }



        }
        public List<Banks> GetAccountBanks()
        {
            List<Banks> banks = new List<Banks>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select a.id, b.bank_name, a.bank_account, a.bank_card, decode(a.status, 0, 'Deactive', 1, 'Active') as status from account_profile a left outer join banks b  on b.bankcode = a.bank_code", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        banks.Add(new Banks
                        {
                            id = int.Parse(dr[0].ToString()),
                            bank_name = dr[1].ToString(),
                            account = dr[2].ToString(),
                            card = dr[3].ToString(),
                            status = dr[4].ToString(),
                            //bank_description = dr[3].ToString(),
                            //status = dr[4].ToString()

                        });
                    }
                }



            }
            return banks;
        }

        public List<Banks> GetCardBanks()
        {
            List<Banks> banks = new List<Banks>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id, bank_id,card_number,decode(status,0,'Deactive',1,'Active')as  status from card_profile", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        banks.Add(new Banks
                        {
                            id = int.Parse(dr[0].ToString()),
                            bank_code = dr[1].ToString(),
                            card = dr[2].ToString(),
                            status = dr[3].ToString(),
                            //bank_description = dr[3].ToString(),
                            //status = dr[4].ToString()

                        });
                    }
                }



            }
            return banks;
        }
        public int check_idBank(string bankcode)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id from banks where bankcode  = '" + bankcode + "'", con);
                int id = 0;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        id = int.Parse(dr[0].ToString());
                    }
                }
                return id;
            }
        }
        public Boolean insertBank(string bankcode, string bankDes, string bankname)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {

                //insert into banks id, create_by, deleted, deleted_by, deleted_date, last_modified_by, last_modified_date, uuid, bank_description, bank_name, status, bankcode VALUES('3', '0', '0', '0', '0', '0', '0', '0', '0', '" + bankDes + "', '" + bankname + "', '0', '" + bankcode + "')
                //string query = "insert into banks id, create_by, deleted, deleted_by, deleted_date, last_modified_by, last_modified_date, uuid, bank_description, bank_name, status, bankcode )VALUES('3', '0', '0', '0', '0', '0', '0', '0', '0', '" + bankDes + "', '" + bankname + "', '0', '" + bankcode + "')";
                string query = "insert into banks(id, create_by, creation_date, bank_description, bank_name, status, bankcode)VALUES(bank_id_seq.nextval, 'admin', SYSDATE, '" + bankDes + "', '" + bankname + "', 2, '" + bankcode + "')";

                // string query = "INSERT INTO banks(ID, creation_date, create_by, deleted, deleted_by, deleted_date, last_modified_by, last_modified_date, uuid, bank_description, bank_name, status, bankcode)VALUES('2', '0', '0', '0', '0', '0', '0', '0', '0', '" + bankcode + "', '" + bankname + "', '" + bankDes + "','0'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }
        public Boolean BankCard(string id, string card)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "insert into card_profile(id, create_by, creation_date, card_number, status, bank_id) VALUES(card_profile_id_seq.nextval, 'admin', sysdate, '" + card + "', '0', '" + id + "')";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        public Boolean BankAccount(string bank, string account, string card)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (card == "")
                    card = "0";

                if (account == "")
                    account = "0";



                string query = "insert into account_profile(id, bank_code,bank_account,bank_card,status) VALUES(account_profile_id_seq.nextval,  '" + bank + "' , '" + account + "','" + card + "','0')";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }



        public List<Agent> GetAgent()
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            agentType = dr[0].ToString(),
                            agentGroup = dr[1].ToString(),
                            agent_code = dr[2].ToString(),
                            name = dr[3].ToString(),
                            phone_no = dr[4].ToString(),
                            delegator_name = dr[5].ToString(),
                            status = dr[6].ToString(),

                        });
                    }
                }



            }
            return agent;
        }

        public List<Agent> GetAllAgent()
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select a.agent_type, b.group_name, a.agent_code,a.username, a.mobile, a.delegator_name, decode(a.status, 0, 'Deactive', 1, 'Active') as status from agent a inner join agent_groups b on a.group_id = b.id and a.status <> 2 ", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            agentType = dr[0].ToString(),
                            group = dr[1].ToString(),
                            agent_code = dr[2].ToString(),
                            agent_name = dr[3].ToString(),
                            phone = dr[4].ToString(),
                            delegator_name = dr[5].ToString(),
                            status = dr[6].ToString(),

                        });
                    }
                }



            }
            return agent;
        }



        public List<pageparameter> GetAllAgentP()
        {
            List<pageparameter> agent = new List<pageparameter>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select agent_code,username ,agent_type,delegator_name from agent  where  status <> 2", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new pageparameter
                        {
                            agent_code = dr[0].ToString(),

                            agent_name = dr[1].ToString(),
                            agenttype = dr[2].ToString(),
                           
                            delegator_name = dr[3].ToString(),
                           
                        });
                    }
                }



            }
            return agent;
        }

        public List<SalaryTransferViewModel> GetAllAgentFile()
        {
            List<SalaryTransferViewModel> agent = new List<SalaryTransferViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select a.agent_type, b.group_name, a.agent_code,a.username, a.mobile, a.delegator_name, decode(a.status, 0, 'Deactive', 1, 'Active') as status from agent a inner join agent_groups b on a.group_id = b.id and a.status <> 2 ", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new SalaryTransferViewModel
                        {
                            agentType = dr[0].ToString(),
                            group = dr[1].ToString(),
                            agent_code = dr[2].ToString(),
                            agent_name = dr[3].ToString(),
                            phone = dr[4].ToString(),
                            delegator_name = dr[5].ToString(),
                            status = dr[6].ToString(),

                        });
                    }
                }



            }
            return agent;
        }

        public List<Agent> GetAllAgentAccount()
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select ac.id, ac.create_by, ac.creation_date, a.username, b.bank_name, ac.account_number, ac.card, decode(ac.status, 0, 'Deactive', 1, 'Active') as status from agent_accounts ac left outer join agent a on a.agent_code = ac.agent_id left outer join banks b on  b.bankcode = ac.bank_id", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            id = int.Parse(dr[0].ToString()),
                            create_by = dr[1].ToString(),
                            create_date = dr[2].ToString(),
                            agent_name = dr[3].ToString(),
                            bank_name = dr[4].ToString(),
                            account = dr[5].ToString(),
                            card = dr[6].ToString(),
                            status = dr[7].ToString()

                        });
                    }
                }



            }
            return agent;
        }


        public List<CustomerTransferReportViewModel> GateOperator()
        {
            List<CustomerTransferReportViewModel> agent = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select d.agent_code, d.driver_name, d.car_plate, g.quantaty_tons, s.last_share_date, decode(d.status, 0, 'Pending', 1, 'In', 2, 'Out' ,'Pending') as status from agent_drivers d inner join agent a on a.agent_code = d.agent_code inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id where d.status in (0, 1)", con);

                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new CustomerTransferReportViewModel
                        {
                            

                            agent_code = dr[0].ToString(),
                            date = dr[4].ToString(),
                            share = dr[3].ToString(),
                            drivername = dr[1].ToString(),
                            carplate = dr[2].ToString(),
                            status = dr[5].ToString(),
                           

                        });
                    }
                }



            }
            return agent;
        }

        public List<CustomerTransferReportViewModel> BackOperator()
        {
            List<CustomerTransferReportViewModel> agent = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select d.agent_code, d.driver_name, d.car_plate,  g.quantaty_tons, s.last_share_date, decode(d.status, 0, 'Pending', 1, 'In', 2, 'Out' ,'Pending') as status from agent_drivers d inner join agent a on a.agent_code = d.agent_code inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id where d.status in (1, 2)", con);

                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new CustomerTransferReportViewModel
                        {

                            agent_code = dr[0].ToString(),
                            date = dr[4].ToString(),
                            share = dr[3].ToString(),
                            drivername = dr[1].ToString(),
                            carplate = dr[2].ToString(),
                            status = dr[5].ToString(),


                        });
                    }
                }



            }
            return agent;
        }

        public List<CustomerTransferReportViewModel> UpComingShareDriver()
        {
            List<CustomerTransferReportViewModel> agent = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select d.agent_code, d.driver_name, d.phone, d.car_plate, g.quantaty_tons, s.last_share_date, decode(d.status, 0, 'Pending', 1, 'In', 2, 'Out' ,'Pending') as status from agent_drivers d inner join agent a on a.agent_code = d.agent_code inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new CustomerTransferReportViewModel
                        {


                            agent_code = dr[0].ToString(),
                            date = dr[5].ToString(),
                            share = dr[4].ToString() + "Tons",
                            drivername = dr[1].ToString(),
                            phone_no = dr[2].ToString(),
                            carplate = dr[3].ToString(),
                            status = dr[6].ToString(),


                        });
                    }
                }



            }
            return agent;
        }


        public List<SelectListItem> AgentName()
        {
            List<SelectListItem> items = new List<SelectListItem>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select username from agent";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "Select Agent Name",
                                Value = "0",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["username"].ToString(),
                                    Value = sdr["username"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }


        public List<Agent> FilterGetAgent(string Agent_Type, string Agent_Group, string Agent_Code, string Name, string Phone, string Delegator)
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            agentType = dr[0].ToString(),
                            agentGroup = dr[1].ToString(),
                            agent_code = dr[2].ToString(),
                            name = dr[3].ToString(),
                            phone_no = dr[4].ToString(),
                            delegator_name = dr[5].ToString(),
                            status = dr[6].ToString(),

                        });
                    }
                }



            }
            return agent;
        }

        public Boolean SubmitCreateAgents(int Agent_Code, string Name, string Phone, string email)
        {

            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "insert into agent(id, create_by, creation_date, email, full_name, mobile, status, username)values(" + Agent_Code + ", 'admin', sysdate, '" + email + "', '" + Name + "', '" + Phone + "', 0 ,'admin') ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }

        public Boolean SubmitAddShare(string agent_code, string agentname, string group, string share, string period, string nextshare)
        {

            Boolean response = false; string query = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
               
                    query = "insert into temp(id,name,agent_group, share_type, period,nextshare) values('" + agent_code + "','" + agentname + "' ,'" + group + "','" + share + "','" + period + "','" + nextshare + "') ";
                
               
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }



        public Boolean UpdateGateOperator( string carplate)
        {

            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_drivers set status = 1 where car_plate = '" + carplate + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }


        public Boolean UpdateBackOperator( string carplate)
        {

            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_drivers set status = 2 where car_plate = '"+carplate +"'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }



        public Boolean UpdateAddShare()    //List<CustomerTransferReportViewModel> addshare
        {
          
            Boolean response = false; string query = "";
           

            query = "select * from temp";




            string id = " ", name = "", agent_group = "", share_type = "", period = "", nextshare = "";
            int result2 = -1;
            int result = -1;
            using (OracleConnection con = new OracleConnection(conString))
            {



                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();

               
                //result = cmd.ExecuteNonQuery();

                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        id = dr[0].ToString();
                        name = dr[1].ToString();
                        agent_group = dr[2].ToString();
                        share_type = dr[3].ToString();
                        period = dr[4].ToString();
                        nextshare = dr[5].ToString();


                        OracleCommand cmd2 = new OracleCommand("insert into TempNotification(id,name,agent_group, share_type, period,nextshare) values('" + id + "','" + name + "' ,'" + agent_group + "','" + share_type + "','" + period + "','" + nextshare + "') ", con);
                        result2 = cmd2.ExecuteNonQuery();


                        

                        if (result2 == 1)
                        {
                            OracleCommand cmd3 = new OracleCommand("delete from temp where id = '" + id + "' ", con);
                             result =  cmd3.ExecuteNonQuery();
                        }
                    }
                }
                /////


                //int result = -1;
                //result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }


        public Boolean Message(List<pageparameter> listAgent , string msg)    //
        {

            Boolean response = false; string query = "";
            

            string id = " ", name = "", agent_group = "", share_type = "", period = "", nextshare = "";
            int result2 = -1;
            int result = -1;
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                foreach (var item in listAgent)
                {

                    query = "insert into MsgNotification (id,agentcode,startDT, endDT, message) values( mess_id_seq.nextval ,'" + item.agent_code + "' ,sysdate,sysdate +30,'" + msg + "') ";
                    OracleCommand cmd = new OracleCommand(query, con);
                    result = cmd.ExecuteNonQuery();

                }

                
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }


        public Boolean DeleteTemp(string agent_code)
        {

            Boolean response = false; string query = "";
            using (OracleConnection con = new OracleConnection(conString))
            {

                query = " delete from temp where id = '"+agent_code+"' ";


                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }



        public Boolean SubmitCreateAgent(string agent_code, string agentname, string phone, string delegatorname, string agentType, int groupid)
        {

            Boolean response = false; string query = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                 

                if (delegatorname != null)
                {

                    query = "insert into agent(id,agent_code,username, mobile, agent_type,delegator_name,group_id, status) values(agent_id_seq.nextval,'" + agent_code + "','" + agentname + "' ,'" + phone + "','" + agentType + "','" + delegatorname + "'," + groupid + ",2) ";

                    //query = "insert into agent(id,agent_code,username, mobile, agent_type,delegator_name,group_id) values(agent_id_seq.nextval,'" + agent_code + "','" + agentname + "' ,'" + phone + "','" + agentType + "','" + delegatorname + "'," + groupid + ") ";
                }
                else
                {

                    query = "insert into agent(id,agent_code, username,mobile, agent_type,group_id, status) values(agent_id_seq.nextval,'" + agent_code + "', '" + agentname + "','" + phone + "','" + agentType + "'," + groupid + ",2) ";
                   // query = "insert into agent(id,agent_code, username,mobile, agent_type,group_id) values(agent_id_seq.nextval,'" + agent_code + "', '" + agentname + "','" + phone + "','" + agentType + "'," + groupid + ") ";

                }
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }


        public Boolean SubmitCreateAgentAccount(string bank_code, string agent_id, string card, string account)
        {

            Boolean response = false;



            using (OracleConnection con = new OracleConnection(conString))
            {

                if (card == "")
                    card = "0";
                if (account == "")
                    account = "0";
                string query = "insert into agent_accounts(id, creation_date, status,card, account_number, bank_id,agent_id)values(agent_acc_id_seq.nextval, sysdate, 0,  '" + card + "', '" + account + "', '" + bank_code + "','" + agent_id + "')";

                // string query = "insert into agent_accounts(id, create_by, creation_date, status,card, account_number, bank_id,agent_id)values(agent_acc_id_seq.nextval, 'admin', sysdate, 0,  '" + card + "', '" + account + "', " + bank_code + "," + agent_id + ")";

                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }


            return response;
        }


        public List<Agent> GetAgentGroup()
        {
            List<Agent> agentgroup = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id, group_name, decode(status,0,'Deactive',1,'Active')  as status, quantaty_tons from agent_groups where status <> 2 ", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agentgroup.Add(new Agent
                        {
                            id = int.Parse(dr[0].ToString()),
                            name = dr[1].ToString(),
                            status = dr[2].ToString(),
                            quantity = dr[3].ToString() + " Tons",
                            //create_date = dr[2].ToString(),
                            //Operator = dr[3].ToString(),


                        });
                    }
                }



            }
            return agentgroup;
        }


        public List<Agent> GetShareAgent()
        {
            List<Agent> agentgroup = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select id, agent_group,share_type from share_type", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agentgroup.Add(new Agent
                        {
                            id = int.Parse(dr[0].ToString()),
                            group = dr[1].ToString(),
                            share = dr[2].ToString(),
                            //quantity = dr[3].ToString() + " Tons",
                            //create_date = dr[2].ToString(),
                            //Operator = dr[3].ToString(),


                        });

                    }
                }



            }
            return agentgroup;
        }

        public List<Agent> Getscheduleinsertdate()
        {
            List<Agent> agentgroup = new List<Agent>();
            Agent model = new Agent();
            String sqlperiod = "";

            using (OracleConnection con = new OracleConnection(conString))
            {
               // OracleCommand cmd = new OracleCommand("select s.id, s.schedule_date, g.group_name, s.period  from schedule s left outer join agent_groups g on  s.agent_group_id = g.id  ", con);

               // OracleCommand cmd = new OracleCommand("select s.id, to_date(s.schedule_date, 'dd/mm/yyyy') as schedule_date, g.group_name, s.period ,  to_date(s.last_share_date, 'dd/mm/yyyy') as last_share_date ,to_date(sysdate, 'dd/mm/yyyy')  as currdate from schedule s left outer join agent_groups g on  s.agent_group_id = g.id  ", con);

                OracleCommand cmd = new OracleCommand("select s.id, to_date(s.schedule_date, 'dd-mon-yy') as schedule_date, g.group_name, s.period ,  to_date(s.last_share_date, 'dd-mon-yy') as last_share_date ,to_date(sysdate, 'dd-mon-yy')  as currdate from schedule s left outer join agent_groups g on  s.agent_group_id = g.id  ", con);

                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}

                string  insert_date = "", group = "", period = "" ; int id; int num = 0;
                DateTime last_share, currdate;


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        id = int.Parse(dr[0].ToString());
                        insert_date = dr[1].ToString();
                        group = dr[2].ToString();
                        period = dr[3].ToString();
                        last_share = DateTime.Parse( dr[4].ToString());
                        currdate = DateTime.Parse( dr[5].ToString());

                        //string formatedFromDate = "";

                        //formatedFromDate = DateTime.Parse(insert_date).ToString();
                        //string[] FromDate = formatedFromDate.Split(' ');


                        if (period == "Daily")
                        {
                            num = 1;
                        }
                        if (period == "Weekly")
                        {
                            num = 7;
                        }
                        if (period == "Twice aweek")
                        {
                            num = 14;
                        }
                        if (period == "Monthly")
                        {
                            num = 30;
                        }
                       

                       while (last_share < currdate)
                        {
                            //DateTime new_last_share = last_share.AddDays(num);
                            string new_last_share = last_share.AddDays(num).ToString();
                            string[] Date = new_last_share.Split(' ');
                           // OracleCommand cmd1 = new OracleCommand("update schedule set last_share_date = to_date('"+Date[0]+"', 'dd/mm/yyyy') where id = " +id+" ", con);
                            OracleCommand cmd1 = new OracleCommand("update schedule set last_share_date = to_date('" + Date[0] + "', 'dd/mm/yyyy') where id = " + id + " ", con);

                            cmd1.ExecuteNonQuery();
                            OracleCommand cmd2 = new OracleCommand("select last_share_date from schedule where id = " + id + "  ", con);
                            OracleDataReader dr2 = cmd2.ExecuteReader();
                            while (dr2.Read())
                            {
                                last_share = DateTime.Parse(dr2[0].ToString());
                            }
                        }
                        //OracleCommand cmd1 = new OracleCommand("update agent set status ='1',agent_pwd='" + + "' , first_login='T',password='" +  + "' where  agent_code='" + agentcode + "'", con);
                        //cmd.ExecuteNonQuery();

                        agentgroup.Add(new Agent
                        {
                            id = id,
                            insert_date = insert_date,
                            group = group,
                            period = period,
                            //next_share = dr[4].ToString(),
                            //Operator = dr[3].ToString(),


                        });








                    }
                }



            }
            return agentgroup;
        }

        public List<Agent> FilterGetAgentGroup(string name, string quantity)
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            name = dr[0].ToString(),
                            quantity = dr[1].ToString(),
                            create_date = dr[2].ToString(),
                            Operator = dr[3].ToString(),


                        });
                    }
                }



            }
            return agent;
        }

        public Boolean update_Group(int id, string quantity)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent_groups set quantaty_tons = '" + quantity + "' where id = " + id + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }


        public Boolean update_Agent(string groupid ,string agent_name,string phone , string agentcode)
        {
            Boolean response = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update agent set group_id = " + groupid + ", username = '"+agent_name+"' , mobile = '"+phone+"' where agent_code = '" + agentcode + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }
            }
            return response;
        }

        public Boolean SetAgentGroup(string name, string quantity)
        {
            Boolean response = false;
            //List<Agent> agentgroup = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("insert into agent_groups (id,group_name,status,quantaty_tons)values(agent_groups_id_seq.nextval,'" + name + "',2,'" + quantity + "')", con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }



            }
            return response;
        }

        public Boolean SetShareAgent(string group, string period)
        {
            Boolean response = false;
            //List<Agent> agentgroup = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("insert into share_type (id,agent_group,share_type)values(share_type_id_seq.nextval,'" + group + "','" + period + "')", con);
                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }



            }
            return response;
        }


        public Boolean Setscheduleinsertdate(string date, string lastdate, int groupid, string period)
        {
             Boolean response = false; String sqlperiod = "";

             using (OracleConnection con = new OracleConnection(conString))
             {

                // OracleCommand cmd = new OracleCommand("insert into schedule (id,schedule_date,agent_group_id,period , status, next_share)values(schedule_id_seq.nextval,  to_date('" + date + "','mm/dd/yyyy','NLS_DATE_LANGUAGE = AMERICAN') ," + groupid + ",'" + period + "',1,'" + sqlperiod + "')", con);

                //OracleCommand cmd = new OracleCommand("insert into schedule (id,schedule_date,agent_group_id,period , status)values(schedule_id_seq.nextval,  to_date('" + date + "','dd/mm/yyyy') ," + groupid + ",'" + period + "',1)", con);
                OracleCommand cmd = new OracleCommand("insert into schedule (id, creation_date,schedule_date, last_share_date,agent_group_id,period , status)values(schedule_id_seq.nextval, sysdate, to_date('" + date + "','dd-mon-yy') ,to_date('" + lastdate + "','dd-mon-yy') ," + groupid + ",'" + period + "',1)", con);

                //OracleCommand cmd1 = new OracleCommand("insert into agent_schedule (id, creation_date,schedule_date, last_share_date,agent_group_id,period , status)values(agent_schedule_id_seq.nextval,sysdate,  to_date('" + date + "','dd/mm/yyyy') ,to_date('" + lastdate + "','dd/mm/yyyy') ," + groupid + ",'" + period + "',1)", con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (result == -1)
                {
                    response = false;
                }
                else
                {
                    response = true;
                }



            }
            return response;
        }
        public List<Agent> GetShareAgentGroup()
        {
            List<Agent> agentgroup = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agentgroup.Add(new Agent
                        {
                            Group = dr[0].ToString(),
                            Period = dr[1].ToString(),
                            create_date = dr[2].ToString(),
                            Operator = dr[3].ToString(),


                        });
                    }
                }



            }
            return agentgroup;
        }

        public List<Agent> FilterGetShareAgent(string group, string period)
        {
            List<Agent> agent = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                //if (con.State == ConnectionState.Closed)
                //{
                con.Open();
                //}


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        agent.Add(new Agent
                        {
                            Group = dr[0].ToString(),
                            Period = dr[1].ToString(),
                            create_date = dr[2].ToString(),
                            Operator = dr[3].ToString(),


                        });
                    }
                }



            }
            return agent;
        }

        public int resetpassworduser(int user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update security_master set  USER_LASTLOGIN='F',USER_PAS='admin123',USER_STAT ='A', USER_PASS='R6K2zyfxJqbwmXqixfkRMw==' where  user_id='" + user_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int deactive(int user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update security_master set  user_stat='D' where  user_id='" + user_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int Active(int user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update security_master set  user_stat='A' where  user_id='" + user_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int deleteuser(int user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                //OracleCommand cmd = new OracleCommand("Update security_master set USER_STAT ='DE' where  user_id='" + user_id + "'", con);
                OracleCommand cmd = new OracleCommand("delete from security_master where  user_id = '" + user_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int deleteservice(int service_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update SERVICES  set service_status ='DE' where  service_id='" + service_id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }
        public List<ChqRequest> Chqrequest(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            int requestid;
            String name, act, date, booksize, reqdate;
            String query1, result;
            List<ChqRequest> customer = new List<ChqRequest>();
            query1 = "select SUBSTR(def_acc,3,11) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name ,(select user_name from users where user_log = '" + bracode + "' or user_mobile = '" + bracode + "' or SUBSTR(users.def_acc,14,5) = '" + bracode + "') as user_name from users where user_log = '" + bracode + "' or user_mobile = '" + bracode + "' or SUBSTR(users.def_acc,14,5) = '" + bracode + "'";

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        requestid = Convert.ToInt32(dr[0].ToString());

                        act = dr[1].ToString();
                        booksize = dr[2].ToString();
                        date = dr[3].ToString();

                        name = dr[4].ToString();


                        customer.Add(new ChqRequest
                        {
                            request_id = requestid,
                            accountmap = act,
                            booksize = booksize,
                            name = name,
                            date = date
                        });
                    }
                }


            }


            return customer;

        }

        public List<ChqRequest> ChqrequestReport(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            int requestid;
            String name, act, accountmap, date, booksize, reqdate, status;
            String query1, result;
            List<ChqRequest> customer = new List<ChqRequest>();
            if (!bracode.Equals("000"))
            {
                //query1 = "select users.user_name||' - '||SUBSTR(cheque_reqs.account_no,14,7) as customer,cheque_reqs.requested_size,cheque_reqs.req_date,cheque_reqs.req_status from cheque_reqs inner join users on users.user_id = cheque_reqs.user_id where cheque_reqs.req_status <> 'process' and SUBSTR(cheque_reqs.account_no,3,3) = '" + bracode + "'";
                query1 = "select users.user_name,SUBSTR(cheque_reqs.account_no,14,7) as customer_account,cheque_reqs.requested_size,cheque_reqs.req_date,cheque_reqs.req_status from cheque_reqs inner join users on users.user_id = cheque_reqs.user_id where cheque_reqs.req_status <> 'process' and SUBSTR(cheque_reqs.account_no,3,3) = '" + bracode + "'";

            }
            else
            {
                //query1 = "select users.user_name||' - '||SUBSTR(cheque_reqs.account_no,14,7) as customer,cheque_reqs.requested_size,cheque_reqs.req_date,cheque_reqs.req_status from cheque_reqs inner join users on users.user_id = cheque_reqs.user_id where cheque_reqs.req_status <> 'process'";
                query1 = "select users.user_name,SUBSTR(cheque_reqs.account_no,14,7) as customer_account,cheque_reqs.requested_size,cheque_reqs.req_date,cheque_reqs.req_status from cheque_reqs inner join users on users.user_id = cheque_reqs.user_id where cheque_reqs.req_status <> 'process'";

            }

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        name = dr[0].ToString();
                        accountmap = dr[1].ToString();
                        booksize = dr[2].ToString();
                        date = dr[3].ToString();
                        status = dr[4].ToString();

                        customer.Add(new ChqRequest
                        {

                            name = name,
                            accountmap = accountmap,
                            booksize = booksize,
                            date = date,
                            status = status
                        });
                    }
                }
            }
            return customer;

        }

        public List<AtmCardModel> GetCardsRequests(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            int requestid;
            String name, act, date, booksize, reqdate, nameoncard, reason;
            String query1, result;
            List<AtmCardModel> card = new List<AtmCardModel>();
            if (!bracode.Equals("000"))
            {
                //query1 = "select c.request_id,branch_name||'-'||curr_name||'-'||act_name||'-'|| SUBSTR(c.account_no,14) account_no,c.requested_size,c.req_date,u.user_name from cheque_reqs c,users u,branchs, currency,act_types where req_status='process' and u.user_id=c.user_id and   SUBSTR(c.account_no,3,3)='" + bracode + "' and branchs.branch_code=SUBSTR(c.account_no,3,3) and act_types.act_type_code=SUBSTR(c.account_no,6,5) and  currency.CURR_STS='1' and  currency.curr_code=SUBSTR(c.account_no,11,3) order by c.request_id";
                query1 = "select c.request_id,branch_name||'-'||curr_name||'-'||act_name||'-'|| SUBSTR(c.account_no,14) account_no,c.name_on_card,c.req_date,c.req_reason,u.user_name from card_reqs c,users u,branchs, currency,act_types where req_status='process' and u.user_id=c.user_id and branchs.branch_code=SUBSTR(c.account_no,3,3) and act_types.act_type_code=SUBSTR(c.account_no,6,5) and currency.CURR_STS='1' and currency.curr_code=SUBSTR(c.account_no,11,3) and SUBSTR(c.account_no,3,3)='" + bracode + "' order by c.request_id";
            }
            else
            {
                query1 = "select c.request_id,branch_name||'-'||curr_name||'-'||act_name||'-'|| SUBSTR(c.account_no,14) account_no,c.name_on_card,c.req_date,c.req_reason,u.user_name from card_reqs c,users u,branchs, currency,act_types where req_status='process' and u.user_id=c.user_id and branchs.branch_code=SUBSTR(c.account_no,3,3) and act_types.act_type_code=SUBSTR(c.account_no,6,5) and currency.CURR_STS='1' and currency.curr_code=SUBSTR(c.account_no,11,3) order by c.request_id";
            }
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        requestid = Convert.ToInt32(dr[0].ToString());
                        act = dr[1].ToString();
                        nameoncard = dr[2].ToString();
                        date = dr[3].ToString();
                        reason = dr[4].ToString();
                        name = dr[5].ToString();


                        card.Add(new AtmCardModel
                        {
                            request_id = requestid.ToString(),
                            account_number = act,
                            name = name,
                            request_date = date,
                            name_on_card = nameoncard,
                            request_reason = reason
                        });
                    }
                }
            }
            return card;
        }

        public List<AtmCardModel> AtmCardsReport(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            int requestid;
            String name, act, date, booksize, reqdate, nameoncard, reason, status;
            String query1, result;
            List<AtmCardModel> card = new List<AtmCardModel>();
            if (!bracode.Equals("000"))
            {
                //query1 = "select c.request_id,branch_name||'-'||curr_name||'-'||act_name||'-'|| SUBSTR(c.account_no,14) account_no,c.requested_size,c.req_date,u.user_name from cheque_reqs c,users u,branchs, currency,act_types where req_status='process' and u.user_id=c.user_id and   SUBSTR(c.account_no,3,3)='" + bracode + "' and branchs.branch_code=SUBSTR(c.account_no,3,3) and act_types.act_type_code=SUBSTR(c.account_no,6,5) and  currency.CURR_STS='1' and  currency.curr_code=SUBSTR(c.account_no,11,3) order by c.request_id";
                query1 = "select users.user_name||' - '||SUBSTR(card_reqs.account_no,14,7) as customer,card_reqs.req_date,card_reqs.req_status,card_reqs.req_reason,card_reqs.name_on_card from card_reqs inner join users on users.user_id = card_reqs.user_id where card_reqs.req_status <> 'process' and SUBSTR(card_reqs.account_no,3,3) = '" + bracode + "'";
            }
            else
            {
                query1 = "select users.user_name||' - '||SUBSTR(card_reqs.account_no,14,7) as customer,card_reqs.req_date,card_reqs.req_status,card_reqs.req_reason,card_reqs.name_on_card from card_reqs inner join users on users.user_id = card_reqs.user_id where card_reqs.req_status <> 'process'";
            }
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        name = dr[0].ToString();
                        date = dr[1].ToString();
                        status = dr[2].ToString();
                        reason = dr[3].ToString();
                        nameoncard = dr[4].ToString();

                        card.Add(new AtmCardModel
                        {
                            name = name,
                            request_date = date,
                            name_on_card = nameoncard,
                            request_reason = reason,
                            request_status = status
                        });
                    }
                }
            }
            return card;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user_id"></param>
        /// <returns></returns>
        public String getaccount(string user_id)
        {
            String Accounts = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " SELECT acc_id,acc_no from user_acc_link where user_id =" + user_id;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {

                        if (dataReader["acc_id"] != DBNull.Value)
                        {

                            if (dataReader["acc_no"] != DBNull.Value)
                            {
                                Accounts = Accounts + "-" + (string)dataReader["acc_no"];
                                //Accounts = Accounts.Substring(2);
                            }

                        }
                    }
                    Accounts = Accounts.Substring(1);
                    return Accounts;

                }

            }

        }
        //---------------------------------------------------------get act --------------------------------//
        public String getspfaccount(string user_id, string act)
        {
            String Accounts = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " SELECT acc_id,acc_no from user_acc_link where user_id =" + user_id + " and substr(acc_no,14)=" + act;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {

                        if (dataReader["acc_id"] != DBNull.Value)
                        {

                            if (dataReader["acc_no"] != DBNull.Value)
                            {
                                Accounts = (string)dataReader["acc_no"];
                                //Accounts = Accounts.Substring(2);
                            }

                        }
                    }

                    return Accounts;

                }

            }

        }

        //-----------------------DropDownGET Branchs------------------------------------------------------
        //
        public List<CustomerRegBankinfo> GetBranchs()
        {
            string branchs = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select branch_code,branch_name from branchs where branch_sts = '1'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<CustomerRegBankinfo> list = new List<CustomerRegBankinfo>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        CustomerRegBankinfo obj = new CustomerRegBankinfo();

                        if (dataReader["branch_code"] != DBNull.Value)
                        {
                            obj.BranchCode = (string)dataReader["branch_code"];

                            if (dataReader["branch_name"] != DBNull.Value)
                            {
                                obj.Branch = (string)dataReader["branch_name"];

                            }

                            list.Add(obj);

                        }
                    }
                    //branchs = branchs.Substring(1);
                    return list;
                }
            }
        }

        //----------------------DropDownGet Account Type---------------------------------
        public List<CustomerRegBankinfo> GetAccountType()
        {
            string branchs = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select act_type_code,act_name from Act_types";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<CustomerRegBankinfo> list = new List<CustomerRegBankinfo>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        CustomerRegBankinfo obj = new CustomerRegBankinfo();

                        if (dataReader["act_type_code"] != DBNull.Value)
                        {
                            obj.AccountTypecode = (string)dataReader["act_type_code"];

                            if (dataReader["act_name"] != DBNull.Value)
                            {
                                obj.AccountType = (string)dataReader["act_name"];

                            }

                            list.Add(obj);

                        }
                    }
                    //branchs = branchs.Substring(1);
                    return list;
                }
            }
        }

        //------------------DropDown Get Currency---------------------------
        public List<CustomerRegBankinfo> GetCurrency()
        {
            string branchs = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select curr_code,curr_name from currency where CURR_STS='1' ";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<CustomerRegBankinfo> list = new List<CustomerRegBankinfo>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        CustomerRegBankinfo obj = new CustomerRegBankinfo();

                        if (dataReader["curr_code"] != DBNull.Value)
                        {
                            obj.CurrencyCode = (string)dataReader["curr_code"];

                            if (dataReader["curr_name"] != DBNull.Value)
                            {
                                obj.Currency = (string)dataReader["curr_name"];

                            }

                            list.Add(obj);

                        }
                    }
                    //branchs = branchs.Substring(1);
                    return list;
                }
            }
        }


        //-----------------------GET AccountTypes------------------------------------------------------
        //
        public String getaccounttype(string acctype)
        {
            String acctypename = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select act_name from act_types where act_type_code=" + acctype;
                string query2 = "select act_name from invact_types where act_type_code=" + acctype;



                OracleCommand cmd = new OracleCommand(query, con);
                OracleCommand cmd2 = new OracleCommand(query2, con);
                con.Open();


                OracleDataReader dataReader = cmd.ExecuteReader();

                if (dataReader.HasRows)
                {
                    while (dataReader.Read())
                    {
                        if (dataReader["act_name"] != DBNull.Value)
                        {
                            acctypename = (string)dataReader["act_name"];
                        }

                    }
                }
                else
                {
                    dataReader = cmd2.ExecuteReader();
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            if (dataReader["act_name"] != DBNull.Value)
                            {
                                acctypename = (string)dataReader["act_name"];
                            }

                        }
                    }
                    else
                    { acctypename = "Account Type Not Found"; }
                }



                return acctypename;

            }

        }


        //-----------------------GET BRANCH NAME English------------------------------------------------------
        //
        public String getdepartmentnameenglish(string drcode)
        {
            String drname = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select  department_name from departments where department_code=" + drcode;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["department_name"] != DBNull.Value)
                        {
                            drname = (string)dataReader["department_name"];
                        }

                    }
                }
                if (drcode == "00")
                {
                    return "Admin";
                }
                return drname;

            }

        }

        public String getbranchnameenglish(string brcode)
        {
            String brname = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select  branch_name from branchs where branch_code=" + brcode;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["branch_name"] != DBNull.Value)
                        {
                            brname = (string)dataReader["branch_name"];
                        }

                    }
                }
                if (brcode == "000")
                {
                    return "Admin";
                }
                return brname;

            }

        }
        public string getFromAccInfo(string account)
        {

            String account_info = "NULL";

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select  branch_name||'-'||act_name||'-'|| SUBSTR('" + account + "',14,11) account_info from users u,branchs,act_types where branchs.branch_code=SUBSTR('" + account + "',3,3) and act_types.act_type_code=SUBSTR('" + account + "',6,5) ";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                using (IDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {


                        if (dr["account_info"] != DBNull.Value)
                        {
                            account_info = (string)dr["account_info"];
                        }



                    }

                }
                return account_info;

            }

        }

        public String getcurrencyname(string currcode)
        {
            String curr_name = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select  curr_name from currency where CURR_STS='1' and   curr_code=" + currcode;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["curr_name"] != DBNull.Value)
                        {
                            curr_name = (string)dataReader["curr_name"];
                        }

                    }
                }

                return curr_name;

            }

        }



        //-------------------------------------DropClient for ChequeStatus Controller DropDownList--------------------------------
        //
        public List<CustomerRegBankinfo> DropClient(string user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " SELECT acc_id,acc_no from user_acc_link where user_id =" + user_id;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<CustomerRegBankinfo> list = new List<CustomerRegBankinfo>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        CustomerRegBankinfo obj = new CustomerRegBankinfo();
                        if (dataReader["acc_id"] != DBNull.Value)
                        {
                            if (dataReader["acc_id"] != DBNull.Value)
                            {
                                //obj.AccountID = (int)dataReader["acc_id"];
                                obj.CustomerID = dataReader["acc_id"].ToString();
                            }
                            if (dataReader["acc_no"] != DBNull.Value)
                            {
                                obj.AccountNumber = (string)dataReader["acc_no"];
                            }
                            list.Add(obj);
                        }
                    }

                    return list;

                }

            }

        }


        public List<CustomerRegBankinfo> checkaccount(string act)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_id,user_name from users where DEF_ACC='" + act + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<CustomerRegBankinfo> list = new List<CustomerRegBankinfo>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        CustomerRegBankinfo obj = new CustomerRegBankinfo();
                        if (dataReader["user_id"] != DBNull.Value)
                        {
                            if (dataReader["user_id"] != DBNull.Value)
                            {
                                //obj.AccountID = (int)dataReader["acc_id"];
                                obj.CustomerID = dataReader["user_id"].ToString();
                            }
                            if (dataReader["user_name"] != DBNull.Value)
                            {
                                obj.CustomerName = (string)dataReader["user_name"];
                            }
                            list.Add(obj);
                        }
                    }

                    return list;

                }

            }

        }


        //---------------------test pr--------------------------------------------------------------//
        /// <summary>
        /// 
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="FILE_NAME"></param>
        /// <returns></returns>
        public int insertfilesalary(string user_id, string FILE_NAME)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "INSERT INTO salary_files (FILE_ID,FILE_NAME,NO_OF_ROWS,STATUS,NO_OF_PROCESS_ROWS,FILE_DATE,USER_ID,FILE_TOTAL) " +
                               "VALUES(salaryfile.nextval,'" + FILE_NAME + "','0','P','0',sysdate," + user_id + ",'0')";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }



        }

        //----------------------- INSERT FiLE SALARY ITEMS----------------------------------------------
        //
        public int insertfilesalaryitems(string user_id, string FILE_NAME, string acc, string amount, string acccomp)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "INSERT INTO salary_temp (SALARY_ID,SALARY_USER_ID,SALARY_ACCOUNT_NO,SALARY_AMOUNT,SALARY_STATUS,SALARY_FILE_NAME,SALARY_COMP_ACT,SALARY_PROCESS_DATE,SALARY_REQ_DATE)" +
                               "VALUES(salarytemp.nextval," + user_id + ",'" + acc + "','" + amount + "','P','" + FILE_NAME + "','" + acccomp + "',sysdate,sysdate)";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }



        }

        //----------------------- update FiLE SALARY ITEMS----------------------------------------------
        //
        public int updatesalaryitems(string user_id, string FILE_NAME, string acc, string sts)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update salary_temp  set SALARY_STATUS ='" + sts + "', SALARY_PROCESS_DATE=sysdate where SALARY_USER_ID=" + user_id + " and SALARY_ACCOUNT_NO='" + acc + "' and SALARY_FILE_NAME='" + FILE_NAME + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }



        }


        /// updates file sallary
        /// items in a table
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="fileName"></param>
        /// <param name="countrow"></param>
        /// <param name="totalamount"></param>
        /// <param name="modelAccountNumber"></param>
        /// <returns></returns>
        /// //-----------------------------------updatefilesalaryitems---------------------
        public int updatefilesalaryitems(string userId, string fileName, int countrow, double totalamount, string modelAccountNumber)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "update  salary_files  set  NO_OF_ROWS=" + countrow + ",STATUS='RWS',FILE_TOTAL=" + totalamount +
                               " where FILE_NAME='" + fileName + "' and user_id=" + userId;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();



                return result;

            }
        }


        //-----------------------------------InsertTranLog---------------------
        /// <summary>
        /// Insert into Log 
        /// all the info about each transaction
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="tranName"></param>
        /// <param name="req"></param>
        /// <param name="resp"></param>
        /// <param name="status"></param>
        /// <param name="respResult"></param>
        /// <returns></returns>
        public int InsertTranLog(string user_id, string tranName, string req, string resp, string status, string respResult)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "INSERT INTO trans_log (TRAN_ID,TRAN_REQ,TRAN_RESP,TRAN_REQ_DATE,TRAN_RESP_DATE,TRAN_STATUS,TRAN_RESP_RESULT,USER_ID,TRAN_NAME)" +
                               "VALUES(tranlog.nextval,'" + req + "','" + resp + "',sysdate,sysdate,'" + status + "','" + respResult + "','" + user_id + "','" + tranName + "')";
                //string query = "INSERT INTO trans_log (TRAN_ID,TRAN_REQ,TRAN_RESP,TRAN_REQ_DATE,TRAN_RESP_DATE)" +
                //               "VALUES(tranlog.nextval,'" + req + "','"+ resp +"',sysdate,sysdate,sysdate)";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;

                result = cmd.ExecuteNonQuery();



                return result;

            }
        }


        public int InsertChequeReq(string user_id, string accountNo, string size)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "INSERT INTO cheque_reqs (REQUEST_ID,ACCOUNT_NO,USER_ID,REQUESTED_SIZE,REQ_DATE,REQ_STATUS,REQ_REASON) " +
                               "VALUES(cheque_req_seq.nextval,'" + accountNo + "','" + user_id + "','" + size + "',sysdate,'process', '')";


                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();
                int result = -1;

                result = cmd.ExecuteNonQuery();



                return result;

            }
        }



        public String custregcheck(String branchcode, String acttype, String acc_no, String acc_curr, String category, string subno, string subgl)
        {
            Boolean FLAG;
            String lblconfirm;
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;

            String query1 = "select count(*) from users  where DEF_ACC='23" + acc_no + "'   and catogry ='" + category + "'";

            String query2 = "select count(*) from user_acc_link where acc_no='23" + acc_no + "' and catogry ='" + category + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                dr.Read();

                counter = Convert.ToInt32(dr[0].ToString());
                dr.Close();
                con.Close();
                if ((counter == 0))
                {
                    cmd = new OracleCommand(query2, con);

                    con.Open();

                    dr = cmd.ExecuteReader();
                    dr.Read();

                    counter = Convert.ToInt32(dr[0].ToString());
                    dr.Close();
                    con.Close();
                    if ((counter != 0))
                    {
                        lblconfirm = "This Account is linked with another user";

                        return lblconfirm;
                    }
                    else
                    {
                        lblconfirm = "This Account is available";
                    }
                }
                else
                {
                    lblconfirm = "This Account is Already exist";
                }

            }
            return lblconfirm;
        }


        public String custregcheck2(String Account, String category)
        {
            Boolean FLAG;
            String lblconfirm;
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;
            String query1 = "select count(*) from users  where def_acc = '" + Account + "'";

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                dr.Read();

                counter = Convert.ToInt32(dr[0].ToString());
                dr.Close();
                con.Close();
                if ((counter == 0))
                {

                    lblconfirm = "This Account is available";

                }
                else
                {
                    lblconfirm = "This Account is Already exist";
                }

            }
            return lblconfirm;
        }


        ////////////populate List//////////////////////////////////////////////////////
        ///

        public List<SelectListItem> PopulateBranchsForAdmins()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select branch_code,branch_name from branchs where branch_sts = '1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            //items.Add(new SelectListItem
                            //{
                            //    Text = "-- Select Branch --",
                            //    Value = "0",
                            //});
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["branch_name"].ToString(),
                                    Value = sdr["branch_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateDepartmentsForAdmins()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = " select department_code,department_name from departments where department_sts = '1'";
                string query = " select department_code,department_name from departments";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            //items.Add(new SelectListItem
                            //{
                            //    Text = "-- Select Branch --",
                            //    Value = "0",
                            //});
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["department_name"].ToString(),
                                    Value = sdr["department_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> populateadmins()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select * from security_master";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "All",
                                Value = "All",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["user_name"].ToString(),
                                    Value = sdr["user_log"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }
            return items;
        }

        public List<SelectListItem> PopulateBranchs(string branchcode)
        {
            string query;
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (branchcode == "000")
                {
                    query = " select branch_code,branch_name from branchs where branch_sts = '1'";
                }
                else
                {
                    query = " select branch_code,branch_name from branchs where branch_sts = '1' and BRANCH_CODE_NO ='" + branchcode + "' ";
                }
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {


                            //items.Add(new SelectListItem
                            //{
                            //    Text = "-- Select Branch --",
                            //    Value = "0",
                            //});
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["branch_name"].ToString(),
                                    Value = sdr["branch_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateDepartments(string departmentcode)
        {
            string query;
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (departmentcode == "00")
                {
                    query = " select department_code,department_name from departments where department_sts = '1'";
                }
                else
                {
                    query = " select department_code,department_name from departments where department_sts = '1' and department_code_no ='" + departmentcode + "' ";
                }
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {


                            //items.Add(new SelectListItem
                            //{
                            //    Text = "-- Select Branch --",
                            //    Value = "0",
                            //});
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["department_name"].ToString(),
                                    Value = sdr["department_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateBranchs()
        {
            string query;
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                query = " select branch_code,branch_name from branchs where branch_sts = '1' order by branch_code";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "All Branchs",
                                Value = "000",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["branch_name"].ToString(),
                                    Value = sdr["branch_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }


        public List<SelectListItem> PopulateCurrencies()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select curr_code,curr_name from currency where CURR_STS='1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["curr_name"].ToString(),
                                Value = sdr["curr_code"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateCurrencies(string currency_code)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select curr_code,curr_name from currency where CURR_STS='1' and curr_code = '" + currency_code + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["curr_name"].ToString(),
                                Value = sdr["curr_code"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateAccountTypes()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select act_type_code,act_name from Act_types where act_sts = '1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["act_name"].ToString(),
                                Value = sdr["act_type_code"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }







        internal List<SelectListItem> PopulateProfiles()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select roleid,name  from TBL_ROLEMASTER where active='1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["name"].ToString(),
                                Value = sdr["roleid"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        internal List<SelectListItem> PopulateProfiles(int userid)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //string constr = ConfigurationManager.ConnectionStrings["Constring"].ConnectionString;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select TBL_ROLEMASTER.roleid,TBL_ROLEMASTER.name from TBL_ROLEMASTER inner join users on TBL_ROLEMASTER.ROLEID = users.roleid where TBL_ROLEMASTER.active='1' and user_id = '" + userid + "' ";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["name"].ToString(),
                                Value = sdr["roleid"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        internal List<SelectListItem> PopulatecpanelProfiles()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select roleid,name  from cpanel_rolemaster where active='1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["name"].ToString(),
                                Value = sdr["roleid"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }
            return items;
        }

        internal List<SelectListItem> PopulatecpanelProfiles(string user_department)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "";
                if (user_department == "00")
                {
                    query = "select roleid,name  from cpanel_rolemaster where active='1'";
                }
                else
                {
                    query = "select roleid,name  from cpanel_rolemaster where active='1' and name <> 'Admin'";
                }

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Text = sdr["name"].ToString(),
                                Value = sdr["roleid"].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }
            return items;
        }

        public Boolean usernameavailabilitycheck(string CustomerUsername)
        {
            Boolean result = true;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select * from security_master where user_log = '" + CustomerUsername + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            result = false;
                        }
                    }
                    con.Close();
                }
            }

            return result;
        }

        public List<CustomerReportModel> GetCustomersByAdmin(string admin, string fromdate, string todate, int PageNumber)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            String query1;
            string sqladmin = "";
            string sqldate = "";
            string sqlinc = "";

            if (admin != "All")
                sqladmin = " and created_by = '" + admin + "' ";
            // if (fromdate != "All" || fromdate != null || todate != "All" || todate != null)
            if (fromdate != "All" || todate != "All")
                sqldate = " and to_date(substr(created_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(created_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') ";


            int offset = PageNumber * 500;
            sqlinc = " OFFSET " + offset + "  ROWS FETCH NEXT 500 ROWS ONLY ";
            List<CustomerReportModel> customers = new List<CustomerReportModel>();
            query1 = "select user_name,user_log,user_email,user_mobile,user_adrs,decode(user_status,'A','Active','U','Authorized','P','Pending','D','Deactive','B','Blocked','DE','Deleted') as status,def_acc,created_by,created_date from users where user_id > 0 " + sqladmin + " " + sqldate + "  " + sqlinc + " ";
            //query1 = "select U.user_name,U.user_log,U.user_email,U.user_mobile,U.user_adrs,decode(U.user_status, 'A', 'Active', 'U', 'Authorized', 'P', 'Pending', 'D', 'Deactive', 'B', 'Blocked', 'DE', 'Deleted') as status,U.def_acc, S.user_log as created_by,created_date from users U inner join security_master S on U.user_id = S.user_id where U.user_id > 0 " + sqladmin + " " + sqldate + "  " + sqlinc + " ";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        customers.Add(new CustomerReportModel
                        {
                            CustomerName = dr[0].ToString(),
                            CustomerLog = dr[1].ToString(),
                            Email = dr[2].ToString(),
                            mobile = dr[3].ToString(),
                            address = dr[4].ToString(),
                            CustStatus = dr[5].ToString(),
                            AccountNumber = dr[6].ToString(),
                            created_by = dr[7].ToString(),
                            created_date = dr[8].ToString()
                        });
                    }
                }
            }
            return customers;
        }

        public List<CustomerReportModel> PrintGetCustomersByAdmin(string admin, string fromdate, string todate)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            String query1;
            string sqladmin = "";
            string sqldate = "";
            string sqlinc = "";

            if (admin != "All")
                sqladmin = " and created_by = '" + admin + "' ";
            if (fromdate != "All" && fromdate != null)
                sqldate = " and to_date(substr(created_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(created_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy') ";


            List<CustomerReportModel> customers = new List<CustomerReportModel>();
            query1 = "select user_name,user_log,user_email,user_mobile,user_adrs,decode(user_status,'A','Active','U','Authorized','P','Pending','D','Deactive','B','Blocked','DE','Deleted') as status,def_acc,created_by,created_date from users where user_id > 0 " + sqladmin + " " + sqldate + " ";

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        customers.Add(new CustomerReportModel
                        {
                            CustomerName = dr[0].ToString(),
                            CustomerLog = dr[1].ToString(),
                            Email = dr[2].ToString(),
                            mobile = dr[3].ToString(),
                            address = dr[4].ToString(),
                            CustStatus = dr[5].ToString(),
                            AccountNumber = dr[6].ToString(),
                            created_by = dr[7].ToString(),
                            created_date = dr[8].ToString()
                        });
                    }
                }
            }
            return customers;
        }


        public List<CustomerTransferReportViewModel> Printcreditapitransactions(string branch, string fromdate, string todate, string status)
        {

            string sqldate = "";
            string sqlbranch = ""; string sqlstatus = "";

            if (fromdate != "All" || todate != "All")
                sqldate = " and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy')>= to_date('" + fromdate + "','mm/dd/yyyy') and to_date(substr(TRAN_RESP_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm/dd/yyyy')";



            if (branch != "000")
                sqlbranch = " and substr(users.account,3,3) = " + branch + " ";
            if (status != "All")
                sqlstatus = " and tran_status = '" + status + "' ";


            List<CustomerTransferReportViewModel> transactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select distinct trans_log.tran_req,trans_log.tran_resp,trans_log.tran_resp_date,trans_log.tran_status,trans_log.tran_resp_result,trans_log.tran_amount from branchs,trans_log inner join users on users.user_id = trans_log.user_id where tran_name = 'AccountToCardTransfer' " + sqlbranch + " " + sqlstatus + " " + sqldate + " ", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    transactions.Add(new CustomerTransferReportViewModel
                    {
                        TranFullReq = dr["tran_req"].ToString(),
                        TranFullResp = dr["tran_resp"].ToString(),
                        TranDate = dr["tran_resp_date"].ToString(),
                        TranStatus = dr["tran_status"].ToString(),
                        TranResult = dr["tran_resp_result"].ToString(),
                        TranReqAmount = dr["tran_amount"].ToString()
                    });
                }
                //change here 


                dr.Close();
                con.Close();
            }
            return transactions;
        }

        public int custreg(string CustomerID, string CustomerName, string account, string userfullaccount, string username, string address, string CustomerPhone, string email, string customerprofile, string customercatgory, string CUSTOMERSERVICE, string created_by)
        {
            int result = -1;
            if (email == null) { email = "N/A"; }

            if (customercatgory == "2")
            {
                username = username + "O";
            }
            else if (customercatgory == "3")
            {
                username = username + "A";
            }

            Random random = new Random();

            if (usernameavailabilitycheck(username))
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    //String re = CreatePassword(8);  generating 8 random characters
                    String re = random.Next(10000000, 99999999).ToString(); // generating 8 random numbers

                    String enc_pwd = Encrypt(re);

                    //                string query = "INSERT INTO users (USER_ID,USER_NAME,USER_LOG,USER_PWD,USER_EMAIL,USER_MOBILE,USER_FAX,USER_ADRS,USER_STATUS,DEF_ACC,LAST_LOGIN,LAST_LOG_IP,FAILD_LOGINS,USER_CUSTID,FIRST_LOGIN,CATOGRY,USER_PAS,USER_TRANSFER,ROLEID,ACCOUNT,ACTIVE)" +
                    //"VALUES((select max( to_number(user_id))+1 from users),'" + CustomerName + "','" + username + "','" + enc_pwd + "','" + email + "','" + CustomerPhone + "','" + CustomerPhone + "','al-khaleejbank','P','" + account + "',sysdate,'127.0.0.1',0,'"+CustomerID+"','T','"+customercatgory+"','" + re + "','True','" + customerprofile + "','" + account + "','1')";

                    //                OracleCommand cmd = new OracleCommand(query, con);

                    //                con.Open();

                    //                result = cmd.ExecuteNonQuery();
                    OracleCommand cmd = new OracleCommand();
                    cmd.CommandText = "insertnewcustomer";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Connection = con;
                    con.Open();

                    cmd.Parameters.Add("CustomerName", OracleType.VarChar).Value = CustomerName;
                    cmd.Parameters.Add("username", OracleType.VarChar).Value = username;
                    cmd.Parameters.Add("enc_pwd", OracleType.VarChar).Value = enc_pwd;
                    cmd.Parameters.Add("email", OracleType.VarChar).Value = email;
                    cmd.Parameters.Add("CustomerPhone", OracleType.VarChar).Value = CustomerPhone;
                    cmd.Parameters.Add("useraccount", OracleType.VarChar).Value = account;
                    cmd.Parameters.Add("userfullaccount", OracleType.VarChar).Value = userfullaccount;
                    cmd.Parameters.Add("CustomerID", OracleType.VarChar).Value = CustomerID;
                    //cmd.Parameters.Add("CustomerPhone", OracleType.VarChar).Value = CustomerPhone;
                    //cmd.Parameters.Add("useraccount", OracleType.VarChar).Value = account;
                    cmd.Parameters.Add("customercatgory", OracleType.VarChar).Value = customercatgory;
                    cmd.Parameters.Add("re", OracleType.VarChar).Value = re;
                    cmd.Parameters.Add("customerprofile", OracleType.VarChar).Value = customerprofile;
                    cmd.Parameters.Add("CUSTOMERSERVICE", OracleType.VarChar).Value = CUSTOMERSERVICE;
                    cmd.Parameters.Add("Customeraddress", OracleType.VarChar).Value = address;
                    cmd.Parameters.Add("createdby", OracleType.VarChar).Value = created_by;
                    cmd.Parameters.Add("res", OracleType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("errcode", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("errmsg", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    String res = cmd.Parameters["res"].Value.ToString();
                    String errormsg = cmd.Parameters["errmsg"].Value.ToString();
                    String errorcode = cmd.Parameters["errcode"].Value.ToString();
                    result = Int32.Parse(res);
                }
                return result;
            }
            else
            {
                result = 2;
                return result;
            }
        }

        public List<CustomerAuthorization> PendingCustomer(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String userid, username, useract;
            String query1, result;
            List<CustomerAuthorization> customer = new List<CustomerAuthorization>();

            if (bracode != "000")
            {
                query1 = "select users.user_id,users.user_name,SUBSTR(def_acc,3,11) from users inner join security_master on created_by = security_master.user_log where user_status = 'P' and security_master.user_branch = '" + bracode + "'";
            }
            else
            {
                query1 = "select users.user_id,users.user_name,SUBSTR(def_acc,3,11) from users inner join security_master on created_by = security_master.user_log where user_status = 'P'";
            }


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userid = dr[0].ToString();
                        username = dr[1].ToString();
                        useract = dr[2].ToString();


                        customer.Add(new CustomerAuthorization
                        {
                            CustomerID = userid,
                            Customername = username,
                            Customeraccount = useract
                        });
                    }
                }


            }


            return customer;
        }


        public List<Agent> PendingAgent()
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String agent_code, username, status;
            String query1, result;
            List<Agent> Agent = new List<Agent>();


            query1 = "select agent_code ,username , decode(status,2,'Pending')  as status from agent where status = 2";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        agent_code = dr[0].ToString();
                        username = dr[1].ToString();
                        status = dr[2].ToString();


                        Agent.Add(new Agent
                        {
                            agent_code = agent_code,
                            agent_name = username,
                            status = status
                        });
                    }
                }


            }


            return Agent;
        }

        public List<Banks> PendingBank()
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String agent_code, username, status;
            String query1, result;
            List<Banks> Agent = new List<Banks>();


            query1 = "select bankcode ,bank_name , decode(status,2,'Pending')  as status from banks where status = 2";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        Agent.Add(new Banks
                        {
                            bank_code = dr[0].ToString(),
                            bank_name = dr[1].ToString(),
                            status = dr[2].ToString()
                        });
                    }
                }


            }


            return Agent;
        }


        public List<Agent> PendingGroup()
        {
            OracleCommand cmd;
            OracleDataReader dr;


            String query1, result;
            List<Agent> Agent = new List<Agent>();


            query1 = "select id ,group_name , decode(status,2,'Pending')  as status  , quantaty_tons from agent_groups where status = 2";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        Agent.Add(new Agent
                        {
                            id = int.Parse(dr[0].ToString()),
                            group = dr[1].ToString(),
                            status = dr[2].ToString(),
                            quantity = dr[3].ToString()
                        });
                    }
                }


            }


            return Agent;
        }

        public int insertadminslog(string userid, string username, string department, string userrole, string userstatus, string action, string actiononuser, string timestamp)
        {
            int result = -1;

            //if (usernameavailabilitycheck(username))
            //{
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "INSERTADMINSLOG";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                con.Open();

                cmd.Parameters.Add("user_id", OracleType.VarChar).Value = userid;
                cmd.Parameters.Add("username", OracleType.VarChar).Value = username;
                cmd.Parameters.Add("user_department", OracleType.VarChar).Value = department;
                cmd.Parameters.Add("user_role", OracleType.VarChar).Value = userrole;
                cmd.Parameters.Add("user_status", OracleType.VarChar).Value = userstatus;
                cmd.Parameters.Add("action", OracleType.VarChar).Value = action;
                cmd.Parameters.Add("action_on_user", OracleType.VarChar).Value = actiononuser;
                cmd.Parameters.Add("timedate", OracleType.VarChar).Value = timestamp;
                //cmd.Parameters.Add("timedate", OracleType.VarChar).Value = userstatus;
                OracleParameter p1 = new OracleParameter("status", OracleType.VarChar, 2000);
                p1.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p1);

                result = cmd.ExecuteNonQuery();
            }
            return result;
            // }
            //else
            //{
            //    result = 2;
            //    return result;
            //}
        }



        public List<CustomerAuthorizationinfo> CustomerAuthorizationinfo(String userid)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String username, useract;
            String query1, result;
            List<CustomerAuthorizationinfo> customer = new List<CustomerAuthorizationinfo>();
            OracleDataReader dr3;
            OracleCommand cmd3;
            string sqstr;
            string msg = "";
            string br, Sessioncurr = "";
            String acc = "";
            String acc_type = "";
            String acc_no;
            String curr;
            String curr_name = "";
            String lang;
            String brname = "";
            String acctype = "";
            String roleid = "", profilename = "";
            query1 = "select *  from users where user_id='" + userid + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd3 = new OracleCommand(query1, con);

                con.Open();


                dr3 = cmd3.ExecuteReader();
                if (dr3.Read())
                {
                    // 'lb_cust_name.Text = dr3(1)
                    OracleDataReader dr2;
                    OracleDataReader dr4;
                    OracleDataReader dr5;
                    OracleDataReader dr6;
                    OracleCommand cmd2;
                    OracleCommand cmd4;
                    OracleCommand cmd5;
                    OracleCommand cmd6;


                    acc = dr3[9].ToString();
                    roleid = dr3[18].ToString();
                    br = acc.Substring(2, 3);
                    acc_type = acc.Substring(5, 5);
                    Sessioncurr = acc.Substring(10, 3);
                    acc_no = acc.Substring(13);

                    cmd4 = new OracleCommand(("select BRANCH_NAME from BRANCHS where BRANCH_CODE_NO='" + br + "'"), con);
                    dr4 = cmd4.ExecuteReader();
                    if (dr4.Read())
                    {
                        brname = dr4[0].ToString();

                    }

                    dr4.Close();
                    //cmd5 = new OracleCommand(("select act_name from act_types where act_type_code ='" + (acc_type + "'")), con);
                    //dr5 = cmd5.ExecuteReader();
                    //if (dr5.Read())
                    //{
                    //    acctype = dr5[0].ToString();

                    //}

                    //dr5.Close();
                    cmd5 = new OracleCommand(("select act_name from act_types where act_type_code ='" + (acc_type + "'")), con);
                    dr5 = cmd5.ExecuteReader();
                    if (dr5.HasRows)
                    {
                        dr5.Read();
                        acctype = dr5[0].ToString();

                    }
                    else
                    {
                        cmd5 = new OracleCommand(("select act_name from act_types where act_type_code='" + (acc_type + "'")), con);
                        dr5 = cmd5.ExecuteReader();
                        if (dr5.HasRows)
                        {
                            dr5.Read();
                            acctype = dr5[0].ToString();

                        }
                        else
                            acctype = "Account Type Not Found";

                    }

                    dr5.Close();
                    cmd2 = new OracleCommand(("select name  from tbl_rolemaster where roleid='" + roleid + "'  "), con);
                    dr2 = cmd2.ExecuteReader();
                    if (dr2.Read())
                    {
                        profilename = dr2[0].ToString();

                    }


                    dr2.Close();
                    cmd6 = new OracleCommand(("select CURR_NAME from CURRENCY where CURR_STS='1' and  CURR_CODE = '" + Sessioncurr + "'"), con);
                    dr6 = cmd6.ExecuteReader();
                    if (dr6.Read())
                    {
                        curr_name = dr6[0].ToString();

                    }

                    dr6.Close();
                }
                customer.Add(new CustomerAuthorizationinfo
                {
                    userid = dr3[0].ToString(),
                    //Branch = brname,
                    //AccountType = acctype,
                    Customername = dr3[1].ToString(),
                    //Currency = curr_name,
                    Customeraccount = acc.Substring(2, 11),
                    UserName = dr3[2].ToString(),
                    Address = dr3[7].ToString(),
                    CustomerPhone = dr3[5].ToString(),
                    Email = dr3[4].ToString(),
                    //Profile = profilename,
                });

                dr3.Close();
            }
            return customer;

        }

        public int Insertaccounttype(string account_type_code, string account_type, string account_type_arabic, string account_type_no, string account_type_status)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "insertaccounttype";

                cmd.Parameters.Add("account_type_code", OracleType.VarChar).Value = account_type_code;
                cmd.Parameters.Add("account_type", OracleType.VarChar).Value = account_type;
                cmd.Parameters.Add("account_type_arabic", OracleType.VarChar).Value = account_type_arabic;
                cmd.Parameters.Add("account_type_no", OracleType.VarChar).Value = account_type_no;
                cmd.Parameters.Add("account_type_status", OracleType.VarChar).Value = account_type_status;
                OracleParameter p3 = new OracleParameter("res", OracleType.Int32);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                OracleParameter p4 = new OracleParameter("errcode", OracleType.VarChar, 2000);
                p4.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p4);
                OracleParameter p5 = new OracleParameter("errmsg", OracleType.VarChar, 2000);
                p5.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p5);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public AccountTypeModel getaccounttypedetails(string account_type_code)
        {
            AccountTypeModel account_type = new AccountTypeModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  act_type_code,act_name,act_name_ar,act_type_id from act_types where act_type_code = " + account_type_code, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    account_type.account_type_code = dr["act_type_code"].ToString();
                    account_type.account_type = dr["act_name"].ToString();
                    account_type.account_type_arabic = dr["act_name_ar"].ToString();
                    account_type.account_type_no = dr["act_type_id"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return account_type;
        }

        public BranchModel getbranchdetails(string branch_code)
        {
            BranchModel branch = new BranchModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  branch_code,branch_name,branch_sts,branch_code_no,branch_db_link,branch_name_ar from branchs where branch_code = " + branch_code, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    branch.department_code = dr["branch_code"].ToString();
                    branch.department_name = dr["branch_name"].ToString();
                    branch.department_status = dr["branch_sts"].ToString();
                    branch.department_code_no = dr["branch_code_no"].ToString();
                    branch.department_db_link = dr["branch_db_link"].ToString();
                    branch.department_name_arabic = dr["branch_name_ar"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return branch;
        }

        public DepartmentModel getdepartmentdetails(string department_code)
        {
            DepartmentModel department = new DepartmentModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  department_code,department_name,department_sts,department_code_no,department_name_ar from departments where department_code = " + department_code, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    department.department_code = dr["department_code"].ToString();
                    department.department_name = dr["department_name"].ToString();
                    department.department_status = dr["department_sts"].ToString();
                    department.department_code_no = dr["department_code_no"].ToString();

                    department.department_name_arabic = dr["department_name_ar"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return department;
        }

        public int deleteAccountType(string account_type_code)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from act_types where act_type_code = '" + account_type_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateAccountType(AccountTypeModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update act_types set act_name = '" + model.account_type + "',act_name_ar = '" + model.account_type_arabic + "' ,act_type_id = '" + model.account_type_no + "' where act_type_code ='" + model.account_type_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int Insertcurrency(string currency_code, string currency_name, string currency_summary, string currency_status)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "insertcurrency";

                cmd.Parameters.Add("currency_code", OracleType.VarChar).Value = currency_code;
                cmd.Parameters.Add("currency_name", OracleType.VarChar).Value = currency_name;
                cmd.Parameters.Add("currency_summary", OracleType.VarChar).Value = currency_summary;
                cmd.Parameters.Add("curreny_status", OracleType.VarChar).Value = currency_status;
                OracleParameter p3 = new OracleParameter("res", OracleType.Int32);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                OracleParameter p4 = new OracleParameter("errcode", OracleType.VarChar, 2000);
                p4.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p4);
                OracleParameter p5 = new OracleParameter("errmsg", OracleType.VarChar, 2000);
                p5.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p5);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public CurrencyModel getcurrencydetails(string currency_code)
        {
            CurrencyModel currency = new CurrencyModel();

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select  curr_code,curr_name,curr_sumry,curr_sts from currency where curr_code = " + currency_code, con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    currency.currency_code = dr["curr_code"].ToString();
                    currency.currency_name = dr["curr_name"].ToString();
                    currency.currency_summary = dr["curr_sumry"].ToString();
                    currency.currency_status = dr["curr_sts"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return currency;
        }

        public int deletecurrency(string currency_code)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("delete from currency where curr_code = '" + currency_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int updatecurrency(CurrencyModel model)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("Update currency set curr_name = '" + model.currency_name + "',curr_sumry = '" + model.currency_summary + "' ,curr_sts = '" + model.currency_status + "' where curr_code ='" + model.currency_code + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        public int updatecustomer(String userid, String status)
        {
            OracleCommand cmd;
            int result = -1;


            String query1;
            query1 = "update users set USER_STATUS='" + status + "' where user_id='" + userid + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();
                result = cmd.ExecuteNonQuery();
            }
            return result;
        }

        public int updateagent(String id, int status)
        {
            OracleCommand cmd;
            int result = -1;


            String query1;
            query1 = "update agent set STATUS=" + status + " where id='" + id + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();
                result = cmd.ExecuteNonQuery();
            }
            return result;
        }
        public int updatecustomerusingact(String account, String status)
        {
            OracleCommand cmd;
            int result = -1;


            String query1;
            query1 = "update USERS set USER_STATUS ='" + status + "',FAILD_LOGINS=0 where DEF_ACC ='" + account + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();
                result = cmd.ExecuteNonQuery();
            }
            return result;
        }

        public List<Custreport> getbranchcustomers(string branchcode)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query;
                if (branchcode == "000")
                {
                    query = "select * from users";
                }

                query = "select * from users where SUBSTR(users.def_acc,3,3) = '" + branchcode + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<Custreport> customers = new List<Custreport>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        Custreport obj = new Custreport();
                        obj.CustomerID = dataReader["USER_ID"].ToString();
                        obj.customerfullname = dataReader["USER_NAME"].ToString();
                        obj.CustomerName = dataReader["USER_LOG"].ToString();
                        obj.customeremail = dataReader["USER_EMAIL"].ToString();
                        obj.phonenumber = dataReader["USER_MOBILE"].ToString();
                        obj.address = dataReader["USER_ADRS"].ToString();
                        obj.CustStatus = dataReader["USER_STATUS"].ToString();
                        obj.AccountNumber = dataReader["DEF_ACC"].ToString();
                        obj.lastlogin = dataReader["LAST_LOGIN"].ToString();
                        obj.lastip = dataReader["LAST_LOG_IP"].ToString();
                        obj.faildlogincount = dataReader["FAILD_LOGINS"].ToString();
                        obj.category = dataReader["CATOGRY"].ToString();
                        obj.createdby = dataReader["CREATED_BY"].ToString();
                        customers.Add(obj);
                    }
                    return customers;
                }
            }
        }


        public Loginmodelresult checkuserlogin(String usrname, String password, String UserHostAddress)
        {
            Loginmodelresult model = new Loginmodelresult();
            string encpass;

            encpass = Encrypt(password);
            OracleCommand cmd;
            OracleDataReader dr;
            string Sqlstr;
            Sqlstr = "Select user_id,user_name,user_department, USER_LASTLOGIN,roleid,user_stat from security_master where user_LOG= '"
                        + usrname + "' and user_pass= '" + encpass + "' and user_stat = 'A' or user_stat = 'D' and user_LOG= '"
                        + usrname + "' and user_pass= '" + encpass + "'";
            model.Login = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(Sqlstr, con);
                try
                {
                    con.Open();
                    dr = cmd.ExecuteReader();
                    OracleCommand cmd2;
                    OracleCommand cmd3;

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {

                            cmd2 = new OracleCommand(("insert into Users_login values('"
                                            + (UserHostAddress + ("','"
                                            + (DateTime.Today.ToString() + ("','"
                                            + (usrname + "','-', 'S')")))))), con);
                            cmd2.ExecuteNonQuery();

                            model.UserId = dr[0].ToString();
                            model.user_name = dr[1].ToString();
                            model.user_department = dr[2].ToString();
                            model.USER_LASTLOGIN = dr[3].ToString();
                            model.user_roleid = dr[4].ToString();
                            model.status = dr[5].ToString();

                            if (model.status == "D")
                            {
                                model.lblconfirm = "Your account has been deactivated by admins.";
                                break;
                            }

                            model.user_log = usrname;
                            model.Login = true;


                            if ((model.USER_LASTLOGIN == "F"))
                            {
                                cmd3 = new OracleCommand(("update SECURITY_MASTER set  user_pas='',user_lastlogin='T' where user_id='"
                                                + (model.UserId + "' ")), con);
                                cmd3.ExecuteNonQuery();
                                model.lblconfirm = "change_pass";
                            }
                            else
                            {
                                model.lblconfirm = "home";
                            }
                        }
                    }
                    else
                    {
                        model.lblconfirm = "There is wrong into username or password";
                        cmd2 = new OracleCommand(("insert into Users_login values('"
                                        + (UserHostAddress + ("','"
                                        + (DateTime.Today.ToString() + ("','"
                                        + (usrname + "','-', 'F')")))))), con);
                        cmd2.ExecuteNonQuery();
                        model.lblconfirm = "Wrong input username or password";
                    }

                }
                catch (Exception ex)
                {
                    model.lblconfirm = "System Error" + ex;
                }
            }
            return model;
        }

        protected string GetIPAddress()
        {
            System.Web.HttpContext context = System.Web.HttpContext.Current;
            string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0)
                {
                    return addresses[0];
                }
            }

            return context.Request.ServerVariables["REMOTE_ADDR"];
        }


        protected string Encrypt(string clearText)
        {
            //string EncryptionKey = "IBAZ2TWTQS77898";
            //byte[] cleFCBytes = Encoding.Unicode.GetBytes(clearText);
            //using (Aes encryptor = Aes.Create())
            //{
            //    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            //    encryptor.Key = pdb.GetBytes(32);
            //    encryptor.IV = pdb.GetBytes(16);
            //    using (MemoryStream ms = new MemoryStream())
            //    {
            //        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
            //        {
            //            cs.Write(cleFCBytes, 0, cleFCBytes.Length);
            //            cs.Close();
            //        }
            //        clearText = Convert.ToBase64String(ms.ToArray());
            //    }
            //}
            CryptLib _crypt = new CryptLib();

            String key = "b16920894899c7780b5fc7161560a412";//CryptLib.SHA256("my secret key", 32); //32 bytes = 256 bit

            String iv = "e77886746a9b416d";
            //String iv = CryptLib.GenerateRandomIV(16); //16 bytes = 128 bits
            //string key = CryptLib.getHashSha256("my secret key", 31); //32 bytes = 256 bits
            String cypherText = _crypt.encrypt(clearText, key, iv);

            //Console.WriteLine("Plain text =" + _crypt.decrypt(cypherText, key, iv));
            return cypherText;
        }

        protected string Decrypt(string cipherText)
        {
            string EncryptionKey = "IBAZ2TWTQS77898";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        public String changepass(String usrname, String oldpass, String newpass)
        {
            String encpass;
            String new_encpass;
            String lblconfirm = "System Error";
            encpass = Encrypt(oldpass);
            OracleCommand cmd;
            OracleDataReader dr;
            String Sqlstr;

            Sqlstr = "Select * from security_master where user_LOG= '"
                       + usrname + "' and user_pass= '"
                       + encpass + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(Sqlstr, con);
                try
                {
                    con.Open();
                    dr = cmd.ExecuteReader();
                    OracleCommand cmd2;
                    OracleDataReader dr2;
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            new_encpass = Encrypt(newpass);
                            cmd2 = new OracleCommand("update security_master set user_pass='"
                                            + new_encpass + "' , user_pas = '"+ newpass + "' where user_log= '"
                                            + usrname + "'", con);
                            cmd2.ExecuteNonQuery();
                            lblconfirm = "Your Password was Changed Successfully";
                        }
                    }
                    else
                    {
                        lblconfirm = "Your Password was Not Changed successfully";
                    }

                }
                catch (Exception ex)
                {
                    // lblconfirm.Text = ex.Message
                    lblconfirm = "System Error";
                }
            }
            return lblconfirm;
        }


        public List<addaccount> Populatecustacts()
        {
            int i = 0; ;
            List<addaccount> items = new List<addaccount>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select  acc_no,branch_name,act_name,curr_name from USER_ACC_LINK acc,branchs br ,CURRENCY cur ,act_types cty" +
                    " where cur.CURR_STS='1' and  substr(acc.acc_no,3,3)= br.branch_code and substr(acc.acc_no,6,5)=cty.ACT_TYPE_CODE" +
                    " and substr(acc.acc_no,11,3)=cur.curr_code ";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new addaccount
                            {
                                AccountID = i + 1,
                                AccountNumber = sdr["acc_no"].ToString().Substring(12, 7),
                                AccountNumbercomplete = sdr["acc_no"].ToString(),
                                Branch = sdr["branch_name"].ToString(),
                                AccountType = sdr["act_name"].ToString(),
                                Currency = sdr["curr_name"].ToString(),
                                IsSelected = false,
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }
        public String addnewacount(String act, String account, String category)
        {
            String lblconfirm = "System Error", user_id = null;
            bool FLAG;
            OracleCommand cmd;
            OracleDataReader dr;
            using (OracleConnection con = new OracleConnection(conString))
            {
                try
                {
                    cmd = new OracleCommand("select acc_no from user_acc_link  where acc_no='" + account + "'", con);
                    OracleCommand cmd2;
                    OracleCommand cmd_acc_lnk;
                    con.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        FLAG = false;
                        lblconfirm = "These Account Already exist";
                        con.Close();
                        return lblconfirm;
                    }
                    else
                    {
                        FLAG = true;
                    }

                    if (FLAG == true)
                    {

                        string query = "select user_id,user_name from users where DEF_ACC='" + act + "'and CATOGRY='" + category + "'";

                        OracleCommand cmd3 = new OracleCommand(query, con);
                        OracleDataReader drr = cmd3.ExecuteReader();
                        if (drr.Read())
                        {
                            user_id = drr[0].ToString();
                        }
                        cmd = new OracleCommand("select count(*) from user_acc_link where acc_no='" + account + "' and user_id='" + user_id + "'", con);
                        dr = cmd.ExecuteReader();
                        dr.Read();
                        int counter;
                        counter = Convert.ToInt32(dr[0].ToString());
                        dr.Close();
                        cmd.Dispose();
                        if (counter == 0)
                        {
                            String dp_branch, dp_acc_tybe, dp_acc_curr;
                            dp_acc_tybe = account.Substring(5, 5);
                            dp_branch = account.Substring(2, 3);
                            dp_acc_curr = account.Substring(10, 3);
                            String sql2 = "select  nvl(max (acc_id),0) from user_acc_link where user_id=" + user_id;
                            cmd2 = new OracleCommand(sql2, con);
                            dr = cmd2.ExecuteReader();
                            dr.Read();
                            int ACC_ID;
                            ACC_ID = Convert.ToInt32(dr[0].ToString());
                            dr.Close();
                            cmd2.Dispose();
                            ACC_ID = ACC_ID + 1;
                            cmd_acc_lnk = new OracleCommand("INSERT INTO user_acc_link (BRANCH_CODE,ACT_TYPE,USER_ID,ACC_NO,ACC_STS,ACC_CURR,ACC_LANG,ACC_STATUS,ACC_ID,CATOGRY) values ('"
                                             + dp_branch + "','" + dp_acc_tybe + "','" + user_id + "','" + account + "','P','" + dp_acc_curr + "','AR','P','" + ACC_ID + "',  '" + category + "')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            lblconfirm = "Account Added Successfully";
                        }
                        else
                        {
                            lblconfirm = "These Account Already exist";
                        }
                        con.Close();
                    }


                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error : " + ex.Message;
                }
            }
            return lblconfirm;
        }

        public string checkaccountifbound(string accountnumber, string userid)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                cmd = new OracleCommand("select count(*) from user_acc_link where acc_no='" + accountnumber + "' and user_id='" + userid + "'", con);
                dr = cmd.ExecuteReader();
                dr.Read();
                int counter;
                counter = Convert.ToInt32(dr[0].ToString());
                con.Close();
                dr.Close();
                if (counter == 1)
                {
                    return "Account already exists";
                }
                else
                {
                    return "Account available";
                }
            }
        }

        public string getcustomerfullname(string primaryaccount)
        {
            string customername = "N/A";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_name from users where def_acc = '" + primaryaccount + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            customername = sdr["user_name"].ToString();
                        }
                    }
                    con.Close();
                }
            }
            return customername;
        }

        public List<pendingacts> Pendingacounts(String bracode)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String userid, username, useract, newuseract, newuseractcomplete;
            String query1, result;

            List<pendingacts> customer = new List<pendingacts>();

            if (!bracode.Equals("000"))
            {
                query1 = "select user_acc_link.user_id,users.user_name,b.branch_name||' - '||t.act_name||' - '||c.curr_name||' - '||SUBSTR(def_acc,2) def_acc,(select branch_name  from branchs where branch_code =SUBSTR(ACC_NO,3,3))||' - '||(select act_name  from act_types where act_type_code =SUBSTR(ACC_NO,6,5))||' - '||(select curr_name  from currency where  CURR_STS='1' and  CURR_CODE =SUBSTR(ACC_NO,11,3))||' - '||SUBSTR(ACC_NO,14) as account_to_be_added, ACC_NO from users , user_acc_link ,branchs b ,act_types t , currency c ,security_master sm where c.CURR_STS='1' and SUBSTR(account,3,3)=b.branch_code and SUBSTR(account,6,5)=t.act_type_code and SUBSTR(account,11,3)=c.CURR_CODE and ACC_STATUS='P' and user_acc_link.user_id=users.user_id and users.created_by = sm.user_log and sm.user_branch = '" + bracode + "' order by user_id";
            }
            else
            {
                query1 = "select user_acc_link.user_id,users.user_name,b.branch_name||' - '||t.act_name||' - '||c.curr_name||' - '||SUBSTR(def_acc,2) def_acc,(select branch_name  from branchs where branch_code =SUBSTR(ACC_NO,3,3))||' - '||(select act_name  from act_types where act_type_code =SUBSTR(ACC_NO,6,5))||' - '||(select curr_name  from currency where  CURR_STS='1' and  CURR_CODE =SUBSTR(ACC_NO,11,3))||' - '||SUBSTR(ACC_NO,14) as account_to_be_added, ACC_NO from users , user_acc_link ,branchs b ,act_types t , currency c ,security_master sm where c.CURR_STS='1' and SUBSTR(account,3,3)=b.branch_code and SUBSTR(account,6,5)=t.act_type_code and SUBSTR(account,11,3)=c.CURR_CODE and ACC_STATUS='P' and user_acc_link.user_id=users.user_id and users.created_by = sm.user_log order by user_id";
            }

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userid = dr[0].ToString();
                        username = dr[1].ToString();
                        useract = dr[2].ToString();
                        newuseract = dr[3].ToString();
                        newuseractcomplete = dr[4].ToString();

                        customer.Add(new pendingacts
                        {
                            USER_ID = userid,
                            USER_NAME = username,
                            DEF_ACC = useract,
                            ACC_NO = newuseract,
                            ACC_NO1 = newuseractcomplete
                        });
                    }
                }


            }


            return customer;
        }

        public List<pendingacts> AllPendingAccounts()
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String userid, username, useract, newuseract, newuseractcomplete;
            String query1, result;

            List<pendingacts> customer = new List<pendingacts>();

            query1 = "select user_acc_link.user_id,users.user_name,b.branch_name||' - '||t.act_name||' - '||c.curr_name||' - '||SUBSTR(def_acc,2) def_acc,(select branch_name  from branchs where branch_code =SUBSTR(ACC_NO,3,3))||' - '||(select act_name  from act_types where act_type_code =SUBSTR(ACC_NO,6,5))||' - '||(select curr_name  from currency where  CURR_STS='1' and  CURR_CODE =SUBSTR(ACC_NO,11,3))||' - '||SUBSTR(ACC_NO,14) as account_to_be_added, ACC_NO from users , user_acc_link ,branchs b ,act_types t , currency c where c.CURR_STS='1' and SUBSTR(account,3,3)=b.branch_code and SUBSTR(account,6,5)=t.act_type_code and SUBSTR(account,11,3)=c.CURR_CODE and ACC_STATUS='P' and user_acc_link.user_id=users.user_id order by user_id";

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userid = dr[0].ToString();
                        username = dr[1].ToString();
                        useract = dr[2].ToString();
                        newuseract = dr[3].ToString();
                        newuseractcomplete = dr[4].ToString();

                        customer.Add(new pendingacts
                        {
                            USER_ID = userid,
                            USER_NAME = username,
                            DEF_ACC = useract,
                            ACC_NO = newuseract,
                            ACC_NO1 = newuseractcomplete
                        });
                    }
                }


            }


            return customer;
        }



        public List<actAuthorizationinfo> newactAuthorizationinfo(string userid, string act)
        {

            OracleCommand cmd;
            OracleDataReader dr;

            String username, useract;
            String query1, result;
            List<actAuthorizationinfo> customer = new List<actAuthorizationinfo>();
            OracleDataReader dr3;
            OracleCommand cmd3;
            string sqstr;
            string msg = "";
            string br, Sessioncurr = "";
            String acc = "";
            String acc_type = "";
            String acc_no;
            String curr;
            String curr_name = "";
            String lang;
            String brname = "";
            String acctype = "";
            String roleid = "", profilename = "";
            query1 = "select user_acc_link.user_id,user_name,def_acc,ACC_NO from users , user_acc_link where user_acc_link.user_id='" + userid + "' and users.user_id='" + userid + "' and ACC_NO='" + act + "' and user_acc_link.acc_status='P'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd3 = new OracleCommand(query1, con);

                con.Open();


                dr3 = cmd3.ExecuteReader();
                if (dr3.HasRows)
                {
                    while (dr3.Read())
                    {
                        // 'lb_cust_name.Text = dr3(1)
                        OracleDataReader dr2;
                        OracleDataReader dr4;
                        OracleDataReader dr5;
                        OracleDataReader dr6;
                        OracleCommand cmd2;
                        OracleCommand cmd4;
                        OracleCommand cmd5;
                        OracleCommand cmd6;


                        acc = dr3[3].ToString();
                        br = acc.Substring(2, 3);
                        acc_type = acc.Substring(5, 5);
                        Sessioncurr = acc.Substring(10, 3);
                        acc_no = acc.Substring(13);

                        cmd4 = new OracleCommand(("select BRANCH_NAME from BRANCHS where BRANCH_CODE_NO='" + br + "'"), con);
                        dr4 = cmd4.ExecuteReader();
                        if (dr4.Read())
                        {
                            brname = dr4[0].ToString();

                        }

                        dr4.Close();
                        cmd5 = new OracleCommand(("select act_name from act_types where act_type_code ='" + (acc_type + "'")), con);
                        dr5 = cmd5.ExecuteReader();
                        if (dr5.HasRows)
                        {
                            dr5.Read();
                            acctype = dr5[0].ToString();

                        }
                        else
                        {
                            cmd5 = new OracleCommand(("select act_name from invact_types where act_type_code='" + (acc_type + "'")), con);
                            dr5 = cmd5.ExecuteReader();
                            if (dr5.HasRows)
                            {
                                dr5.Read();
                                acctype = dr5[0].ToString();

                            }
                            else
                                acctype = "Account Type Not Found";

                        }

                        dr5.Close();

                        cmd6 = new OracleCommand(("select CURR_NAME from CURRENCY where  CURR_STS='1' and  CURR_CODE = '" + Sessioncurr + "'"), con);
                        dr6 = cmd6.ExecuteReader();
                        if (dr6.Read())
                        {
                            curr_name = dr6[0].ToString();

                        }

                        dr6.Close();

                        customer.Add(new actAuthorizationinfo
                        {
                            userid = dr3[0].ToString(),
                            Branch = brname,
                            AccountType = acctype,
                            Customername = dr3[1].ToString(),
                            Currency = curr_name,
                            Customeraccount = acc.Substring(12, 7),
                            completeact = acc,
                        });
                    }
                    dr3.Close();
                }
            }
            return customer;
        }

        public int updateAccount(String userid, String account, String status)
        {
            OracleCommand cmd;
            int result = -1;


            String query1;
            query1 = "update user_acc_link set ACC_STATUS='" + status + "', ACC_STS='" + status + "' where  ACC_no='" + account + "' and  user_id ='" + userid + "'";
            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();
                result = cmd.ExecuteNonQuery();
            }
            return result;
        }
        public List<GETpassword> getpassword(String account)
        {
            OracleCommand cmd;
            OracleDataReader dr;
            String acttypename = "", acttype;
            List<GETpassword> list = new List<GETpassword>();
            string enc_pwd = "", br, branchname = "", lblconfirm = "System Error", pass, name = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd4, cmd5;

                OracleDataReader dr4, dr5;

                try
                {

                    br = account.Substring(2, 3);
                    acttype = account.Substring(5, 5);


                    cmd4 = new OracleCommand("select BRANCH_NAME from BRANCHS where BRANCH_CODE_NO='" + br + "'", con);
                    con.Open();
                    dr4 = cmd4.ExecuteReader();
                    if (dr4.Read())
                    {
                        branchname = dr4[0].ToString();
                    }

                    cmd5 = new OracleCommand("select act_name from act_types  where act_type_code='" + acttype + "'", con);
                    dr5 = cmd5.ExecuteReader();
                    if (dr5.Read())
                    {
                        acttypename = dr5[0].ToString();
                    }


                    cmd = new OracleCommand("select USER_PAS,DEF_ACC ,USER_NAME from users where DEF_ACC='" + account + "'", con);
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        enc_pwd = dr[0].ToString();
                        pass = enc_pwd;
                        account = dr[1].ToString().Substring(2, 11);
                        name = dr[2].ToString();
                        lblconfirm = "Successfully";
                    }
                    else
                    {
                        lblconfirm = "Wrong Customer Account";
                    }

                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
                list.Add(new GETpassword
                {
                    pass = enc_pwd,
                    name = name,
                    account = account,
                    lblconfirm = lblconfirm,
                    branchname = branchname,
                });
                return list;
            }
        }

        public List<resetpass> resetpassword(String account)
        {


            List<resetpass> list = new List<resetpass>();
            string enc_pwd = "", br, branchname = "", lblconfirm = "System Error", pass, name = "";
            OracleCommand cmd, cmd1;
            OracleDataReader dr, dr1;
            String Sqlstr, sqlstr1;
            String re = "", enc_pwd2, str;
            Random random = new Random();
            using (OracleConnection con = new OracleConnection(conString))
            {

                try
                {
                    //re = CreatePassword(8); random 8 characters
                    re = random.Next(10000000, 99999999).ToString();

                    enc_pwd = Encrypt(re);
                    enc_pwd2 = enc_pwd;
                    br = account.Substring(2, 3);

                    OracleCommand cmd4;

                    OracleDataReader dr4;

                    //cmd4 = new OracleCommand("select BRANCH_NAME from BRANCHS where BRANCH_CODE_NO='" + br + "'", con);
                    //con.Open();
                    //dr4 = cmd4.ExecuteReader();
                    //if (dr4.Read())
                    //{
                    //    branchname = dr4[0].ToString();
                    //}

                    con.Open();
                    sqlstr1 = "select DEF_ACC ,USER_NAME from users where def_acc='" + account + "'";
                    cmd1 = new OracleCommand(sqlstr1, con);
                    dr1 = cmd1.ExecuteReader();
                    if (dr1.Read())
                    {

                        account = dr1[0].ToString();
                        name = dr1[1].ToString();
                        cmd = new OracleCommand("update users set USER_STATUS='A',user_pwd='" + enc_pwd.ToString() + "' , first_login='T',USER_PAS='" + re.ToString() + "' where  def_acc='" + account + "'", con);
                        cmd.ExecuteNonQuery();
                        lblconfirm = "Successfully";


                    }
                    else
                    {
                        lblconfirm = "Pleace Check Your Account";
                    }
                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
                list.Add(new resetpass
                {
                    pass = re,
                    name = name,
                    account = account,
                    lblconfirm = lblconfirm,
                    //branchname = branchname,
                });
                return list;
            }
        }



        public List<resetpass> Resetpassword(String agentcode)
        {


            List<resetpass> list = new List<resetpass>();
            string enc_pwd = "", br, branchname = "", lblconfirm = "System Error", pass, name = "" , phone = "",status="";
            OracleCommand cmd, cmd1;
            OracleDataReader dr, dr1;
            String Sqlstr, sqlstr1;
            String re = "", enc_pwd2, str;
            Random random = new Random();
            using (OracleConnection con = new OracleConnection(conString))
            {

                try
                {
                    //re = CreatePassword(8); random 8 characters
                    re = random.Next(10000000, 99999999).ToString();

                    enc_pwd = Encrypt(re);
                    enc_pwd2 = enc_pwd;
                    //br = agentcode.Substring(2, 3);

                    OracleCommand cmd4;

                    OracleDataReader dr4;

                    //cmd4 = new OracleCommand("select BRANCH_NAME from BRANCHS where BRANCH_CODE_NO='" + br + "'", con);
                    //con.Open();
                    //dr4 = cmd4.ExecuteReader();
                    //if (dr4.Read())
                    //{
                    //    branchname = dr4[0].ToString();
                    //}

                    con.Open();
                    sqlstr1 = "select agent_code ,username,mobile ,decode(status,1 ,'Active', 2,'Deactive')  as status from agent where agent_code='" + agentcode + "'";
                    cmd1 = new OracleCommand(sqlstr1, con);
                    dr1 = cmd1.ExecuteReader();
                    if (dr1.Read())
                    {

                        agentcode = dr1[0].ToString();
                        name = dr1[1].ToString();
                        phone = dr1[2].ToString();
                        status = dr1[3].ToString();
                        //cmd = new OracleCommand("update agent set status ='1',agent_pwd='" + enc_pwd.ToString() + "' , first_login='T',password='" + re.ToString() + "' where  agent_code='" + agentcode + "'", con);
                        cmd = new OracleCommand("update agent agent_pwd='" + enc_pwd.ToString() + "' , first_login='T',password='" + re.ToString() + "' where  agent_code='" + agentcode + "'", con);

                        //cmd.ExecuteNonQuery();
                        lblconfirm = "Successfully";


                    }
                    else
                    {
                        lblconfirm = "Pleace Check Your Agent Code";
                    }
                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
                list.Add(new resetpass
                {
                    pass = re,
                    name = name,
                    agent_code = agentcode,
                    phone = phone,
                    status = status,
                    lblconfirm = lblconfirm
                    //branchname = branchname,
                });
                return list;
            }
        }



        public string CreatePassword(int length)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }


        public custinfo getcustinfo(String branchcode, String acttype, String acc_no, String acc_curr, String category, String accountnumber)
        {
            Boolean FLAG;
            String lblconfirm = "";
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;
            custinfo model = new custinfo();
            //String query1 = "select  u.user_id, u.user_name,u.user_log,u.user_pwd,u.user_email,u.user_mobile,u.user_adrs,m.name,u.user_status" +
            // " from users u, tbl_rolemaster m  where u.roleid=m.roleid and u.DEF_ACC='13" + branchcode + acttype + acc_curr + acc_no + "' and  catogry ='"+category+"'";
            String query1 = "select * from users,tbl_rolemaster where users.ROLEID = tbl_rolemaster.roleid and user_log = '" + accountnumber + "' or def_acc = '" + accountnumber + "'";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        //model.user_id = dr[0].ToString();
                        //model.user_name = dr[1].ToString();
                        //model.user_log = dr[2].ToString();
                        //model.user_pwd = dr[3].ToString();
                        //model.user_email = dr[4].ToString();
                        //model.user_adrs = dr[6].ToString();
                        //model.user_mobile = dr[5].ToString();
                        //model.name = dr[7].ToString();
                        //model.status = dr[8].ToString();
                        model.user_id = dr["USER_ID"].ToString();
                        model.user_name = dr["USER_NAME"].ToString();
                        model.user_log = dr["USER_LOG"].ToString();
                        model.user_pwd = dr["USER_PWD"].ToString();
                        model.user_email = dr["USER_EMAIL"].ToString();
                        model.user_adrs = dr["USER_ADRS"].ToString();
                        model.user_mobile = dr["USER_MOBILE"].ToString();
                        model.name = dr["USER_NAME"].ToString();
                        model.status = dr["USER_STATUS"].ToString();
                        model.def_account = dr["ACCOUNT"].ToString();
                        model.lblconfirm = "This Account is Already exist";
                    }
                }
                else
                {
                    model.lblconfirm = "This Account is available";
                }
            }
            return model;
        }


        public custinfo getagentinfo(String agentcode)
        {
            Boolean FLAG;
            String lblconfirm = "";
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;
            custinfo model = new custinfo();
            //String query1 = "select  u.user_id, u.user_name,u.user_log,u.user_pwd,u.user_email,u.user_mobile,u.user_adrs,m.name,u.user_status" +
            // " from users u, tbl_rolemaster m  where u.roleid=m.roleid and u.DEF_ACC='13" + branchcode + acttype + acc_curr + acc_no + "' and  catogry ='"+category+"'";
            String query1 = "select agent_code,username,mobile,agent_type,group_id ,status from agent  where agent_code = '"+ agentcode + "' ";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                       
                        model. agentcode= dr["agent_code"].ToString();
                        model.agentname = dr["username"].ToString();
                        model.phone = dr["mobile"].ToString();
                        model.agenttype = dr["agent_type"].ToString();
                        model.group = dr["group_id"].ToString();
                        model.status = dr["status"].ToString();
                        model.lblconfirm = "This Agent is Already exist";
                    }
                }
                else
                {
                    model.lblconfirm = "This Agent is available";
                }
            }
            return model;
        }


        public custinfo getcustinfobyid(String id)
        {
            Boolean FLAG;
            String lblconfirm = "";
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;
            custinfo model = new custinfo();
            //String query1 = "select  u.user_id, u.user_name,u.user_log,u.user_pwd,u.user_email,u.user_mobile,u.user_adrs,m.name,u.user_status" +
            // " from users u, tbl_rolemaster m  where u.roleid=m.roleid and u.DEF_ACC='13" + branchcode + acttype + acc_curr + acc_no + "' and  catogry ='"+category+"'";
            String query1 = "select * from users where user_id = '" + id + "'";


            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        //model.user_id = dr[0].ToString();
                        //model.user_name = dr[1].ToString();
                        //model.user_log = dr[2].ToString();
                        //model.user_pwd = dr[3].ToString();
                        //model.user_email = dr[4].ToString();
                        //model.user_adrs = dr[6].ToString();
                        //model.user_mobile = dr[5].ToString();
                        //model.name = dr[7].ToString();
                        //model.status = dr[8].ToString();
                        model.user_id = dr["USER_ID"].ToString();
                        model.user_name = dr["USER_NAME"].ToString();
                        model.user_log = dr["USER_LOG"].ToString();
                        model.user_pwd = dr["USER_PWD"].ToString();
                        model.user_email = dr["USER_EMAIL"].ToString();
                        model.user_adrs = dr["USER_ADRS"].ToString();
                        model.user_mobile = dr["USER_MOBILE"].ToString();
                        model.name = dr["USER_NAME"].ToString();
                        model.status = dr["USER_STATUS"].ToString();
                        model.def_account = dr["ACCOUNT"].ToString();
                        model.lblconfirm = "This Account is Already exist";
                    }
                }
                else
                {
                    model.lblconfirm = "This Account is available";
                }
            }
            return model;
        }

        public int Updatecustomer(String sts, custinfo model)
        {
            int result = -1;

            if (sts.Equals("U"))
            {
                OracleCommand cmd;
                OracleDataReader dr;
                string Sqlstr;
                string sql2;
                string re;
                try
                {

                    Sqlstr = "update USERS set USER_NAME ='" + model.user_name + "',USER_EMAIL ='"
                                + model.user_email + "',user_log ='"
                                + model.user_log + "',USER_ADRS ='"
                                + model.user_adrs + " ', ROLEID='"
                                + model.profileCode + "' where USER_ID ='" + model.user_id + "'";
                    OracleCommand cmd1;
                    OracleCommand cmd2;
                    if (model.Channel == "1")
                    {
                        sql2 = "update user_channel set USER_EBANK = 'T',USER_EMOBILE ='F' where USERID = '" + model.user_id + "'";
                        using (OracleConnection con = new OracleConnection(conString))
                        {
                            cmd = new OracleCommand(sql2, con);

                            con.Open();


                            result = cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    else if (model.Channel == "2")
                    {
                        sql2 = "update user_channel set USER_EBANK = 'F',USER_EMOBILE ='T' where USERID = '" + model.user_id + "'";
                        using (OracleConnection con = new OracleConnection(conString))
                        {
                            cmd = new OracleCommand(sql2, con);

                            con.Open();


                            result = cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    else if (model.Channel == "3")
                    {
                        sql2 = "update user_channel set USER_EBANK = 'T',USER_EMOBILE ='T' where USERID = '" + model.user_id + "'";
                        using (OracleConnection con = new OracleConnection(conString))
                        {
                            cmd = new OracleCommand(sql2, con);

                            con.Open();


                            result = cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    OracleDataReader dr1;
                    using (OracleConnection con = new OracleConnection(conString))
                    {
                        cmd = new OracleCommand(Sqlstr, con);

                        con.Open();


                        result = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    result = -2;
                }
            }
            else
            {
                try
                {

                    String Sqlstr = "update users set USER_STATUS='DE'  where USER_ID ='" + model.user_id + "'";
                    using (OracleConnection con = new OracleConnection(conString))
                    {

                        OracleCommand cmd = new OracleCommand(Sqlstr, con);
                        con.Open();
                        result = cmd.ExecuteNonQuery();
                        Sqlstr = "update USER_ACC_LINK set ACC_STS='0'  where USER_ID ='" + model.user_id + "'";
                        cmd = new OracleCommand(Sqlstr, con);
                        cmd.ExecuteNonQuery();

                        result = -3;
                    }
                }
                catch (Exception ex)
                {
                    result = -2;
                }
            }
            return result;
        }
        public List<pageparameter> PopulateProfilemangement(String categoryid)
        {
            int i = 0; ;
            List<pageparameter> items = new List<pageparameter>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select  t.menuid ,t.menuname,t.menu_ar_name , tm.menuname  parnet_name,tm.menu_ar_name parnet_name_ar,tm.menuid  parnet_id from (select  menu_ar_name,  menuname,menuid  from cpanel_menumaster where MENUPARENTId=0  ) tm ,cpanel_menumaster t    where t.MENUPARENTID<>0 and t.menuparentid=tm.menuid  and menu_category in ('" + categoryid + "','1')  order by menuid ,menuparentid";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new pageparameter
                            {
                                menuid = sdr[0].ToString(),
                                menuname = sdr[1].ToString(),
                                menuname_ar = sdr[2].ToString(),
                                Parent_menuname = sdr[3].ToString(),
                                Parent_menuname_ar = sdr[4].ToString(),

                               menuparentid = sdr[5].ToString(),
                                IsSelected = false,
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }


        public List<pageparameter> PopulateSendSMS(String categoryid)
        {
            int i = 0; ;
            List<pageparameter> items = new List<pageparameter>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select a.id, a.agent_type, b.group_name, a.agent_code,a.username, a.mobile, a.delegator_name, decode(a.status, 0, 'Deactive', 1, 'Active') as status from agent a inner join agent_groups b on a.group_id = b.id and a.status <> 2";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new pageparameter
                            {
                                id = sdr[0].ToString(),
                                agent_code = sdr[3].ToString(),
                                agent_name = sdr[4].ToString(),
                                agenttype = sdr[1].ToString(),
                                delegator_name = sdr[6].ToString(),

                                //menuparentid = sdr[5].ToString(),
                                IsSelected = false,
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public List<pageparameter> PopulateCustomerProfilemangement(String categoryid)
        {
            int i = 0; ;
            List<pageparameter> items = new List<pageparameter>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select  t.menuid ,t.menuname,t.menu_ar_name , tm.menuname  parnet_name,tm.menu_ar_name parnet_name_ar,tm.menuid  parnet_id from (select  menu_ar_name,  menuname,menuid  from tbl_menumaster where MENUPARENTId=0  ) tm ,tbl_menumaster t    where t.MENUPARENTID<>0 and t.menuparentid=tm.menuid  and menu_category in ('" + categoryid + "','0')  order by menuid ,menuparentid";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new pageparameter
                            {
                                menuid = sdr[0].ToString(),
                                menuname = sdr[1].ToString(),
                                menuname_ar = sdr[2].ToString(),
                                Parent_menuname = sdr[3].ToString(),
                                Parent_menuname_ar = sdr[4].ToString(),

                                menuparentid = sdr[5].ToString(),
                                IsSelected = false,
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }

        public int deletecustomer(string uid)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandText = "DELETECUSTOMER";
                cmd.CommandType = CommandType.StoredProcedure;

                OracleParameter p3 = new OracleParameter("status", OracleType.VarChar, 2000);
                p3.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p3);
                cmd.Parameters.Add("uid", OracleType.Int32).Value = int.Parse(uid);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                if (p3.Value.ToString() == "Fail")
                {
                    result = -1;
                }

                return result;
            }
        }

        public string getuserid(string username)
        {
            string userid = "";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_id from users where user_log = '" + username + "'";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        if (dataReader["user_id"] != DBNull.Value)
                        {
                            userid = dataReader["user_id"].ToString();
                        }
                    }
                    return userid;
                }
            }
        }


        public List<SelectListItem> GetGatgories()

        {
            List<SelectListItem> items = new List<SelectListItem>();



            int i = 0;

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select  cat_id,cat_name from category";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = " Select Customer category ",
                                Value = "0",
                            });
                            while (sdr.Read())
                            {

                                items.Add(new SelectListItem
                                {
                                    Text = sdr[1].ToString(),
                                    Value = sdr[0].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;

        }

        public String deleteaccount(String act, String account, String category)
        {
            String lblconfirm = "System Error", user_id = null;
            bool FLAG;
            OracleCommand cmd;
            OracleDataReader dr;
            OracleCommand cmd2;
            OracleCommand cmd_acc_lnk;
            OracleCommand delete_cmd;
            using (OracleConnection con = new OracleConnection(conString))
            {
                try
                {
                    con.Open();
                    user_id = getCustIDFromAcc(act);
                    cmd = new OracleCommand("select count(*) from user_acc_link where acc_no='" + account + "' and user_id='" + user_id + "'", con);
                    dr = cmd.ExecuteReader();
                    dr.Read();
                    int counter;
                    counter = Convert.ToInt32(dr[0].ToString());
                    dr.Close();
                    cmd.Dispose();
                    if (counter == 1)
                    {
                        String dp_branch, dp_acc_tybe, dp_acc_curr;
                        dp_acc_tybe = account.Substring(5, 5);
                        dp_branch = account.Substring(2, 3);
                        dp_acc_curr = account.Substring(10, 3);
                        String sql2 = "select  nvl(max (acc_id),0) from deleted_user_acc_link where user_id=" + user_id;
                        cmd2 = new OracleCommand(sql2, con);
                        dr = cmd2.ExecuteReader();
                        dr.Read();
                        int ACC_ID;
                        ACC_ID = Convert.ToInt32(dr[0].ToString());
                        dr.Close();
                        cmd2.Dispose();
                        ACC_ID = ACC_ID + 1;
                        delete_cmd = new OracleCommand("delete from user_acc_link where user_id = '" + user_id + "' and acc_no = '" + account + "'", con);
                        delete_cmd.ExecuteNonQuery();
                        cmd_acc_lnk = new OracleCommand("INSERT INTO deleted_user_acc_link (BRANCH_CODE,ACT_TYPE,USER_ID,ACC_NO,ACC_STS,ACC_CURR,ACC_LANG,ACC_STATUS,ACC_ID,CATOGRY) values ('"
                                            + dp_branch + "','" + dp_acc_tybe + "','" + user_id + "','" + account + "','D','" + dp_acc_curr + "','AR','D','" + ACC_ID + "',  '" + category + "')", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        lblconfirm = "Account Deleted Successfully";
                    }
                    else
                    {
                        lblconfirm = "These Account Already exist";
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
            }
            return lblconfirm;
        }

        public Boolean checkaccountbelongstouser(string userid, string accountnumber)
        {
            Boolean result = false;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select * from user_acc_link where user_id = '" + userid + "' and acc_no = '" + accountnumber + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            result = true;
                        }
                    }
                    con.Close();
                }
            }
            return result;
        }

        public custinfo getcustinfo(String branchcode, String acttype, String acc_no, String acc_curr, String category)
        {
            Boolean FLAG;
            String lblconfirm = "";
            OracleCommand cmd;
            OracleDataReader dr;
            int counter;
            custinfo model = new custinfo();
            String query1 = "select  u.user_id, u.user_name,u.user_log,u.user_pwd,u.user_email,u.user_mobile,u.user_adrs,m.name,u.user_status" +
            " from users u, tbl_rolemaster m  where u.roleid=m.roleid and u.DEF_ACC='23" + branchcode + acttype + acc_curr + acc_no + "' and  catogry ='" + category + "'";

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        model.user_id = dr[0].ToString();
                        model.user_name = dr[1].ToString();
                        model.user_log = dr[2].ToString();
                        model.user_pwd = dr[3].ToString();
                        model.user_email = dr[4].ToString();
                        model.user_adrs = dr[6].ToString();
                        model.user_mobile = dr[5].ToString();
                        model.name = dr[7].ToString();
                        model.status = dr[8].ToString();
                        model.lblconfirm = "This Account is Already exist";

                    }

                }


                else
                {
                    model.lblconfirm = "This Account is available";
                }




            }
            return model;
        }

        public Agent GetUserinfoData(string idorname)
        {

            Agent model = new Agent();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string name = "";
                string query = "select username from agent where agent_code = '" + idorname + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {


                        model.name = dataReader["username"].ToString();

                    }
                }
                return model;
            }

        }

        public List<SelectListItem> CPanel_GetGatgories()
        {
            List<SelectListItem> items = new List<SelectListItem>();



            int i = 0;

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select  cat_id,cat_name from CPANEL_CATEGORY";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "-- Select Customer category --",
                                Value = "0",
                            });
                            while (sdr.Read())
                            {

                                items.Add(new SelectListItem
                                {
                                    Text = sdr[1].ToString(),
                                    Value = sdr[0].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;

        }

        public Custreport GetCustomerReportData(string idorname)
        {
            Custreport usermodel = new Custreport();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name,(select curr_name from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_name, (select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,6)) as account_type,SUBSTR(def_acc,2,11) as account_number, (select cat_name from category where cat_id = users.catogry) as category_name,user_name,user_log,user_email,user_mobile,decode(user_status,'A','Active','D','Deactive','R','Rejected','P','Pending','DE','Deleted','U','Unauthorized') as user_status,last_login,wrong_password from users where user_id = '" + int.Parse(idorname) + "' or user_log = '" + idorname + "' or user_mobile = '" + idorname + "' or  SUBSTR(users.def_acc,14,5) = '" + idorname + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        usermodel.Branch = dataReader["branch_name"].ToString();
                        usermodel.Currency = dataReader["currency_name"].ToString();
                        usermodel.AccountType = dataReader["account_type"].ToString();
                        usermodel.AccountNumber = dataReader["account_number"].ToString();
                        usermodel.category = dataReader["category_name"].ToString();
                        usermodel.CustomerName = dataReader["user_name"].ToString();
                        usermodel.username = dataReader["user_log"].ToString();
                        usermodel.user_email = dataReader["user_email"].ToString();
                        usermodel.phonenumber = dataReader["user_mobile"].ToString();
                        usermodel.CustStatus = dataReader["user_status"].ToString();
                        usermodel.lastlogin = dataReader["last_login"].ToString();
                        usermodel.wrong_passwords = dataReader["wrong_password"].ToString();
                        usermodel.CustomerID = idorname;
                    }
                }
                return usermodel;
            }
        }

        public List<String> GetCustomerLinkedAccounts(string CustomerID)
        {
            List<string> stringlist = new List<string>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select decode(acc_status,'P','Pending','A','Active','B','Blocked','U','Authorized','D','Deactive','DE','Deleted','R','Rejected','N/A') as status,'-' as separator,(select branch_name from branchs where branch_code = SUBSTR(user_acc_link.acc_no,3,3)) as branch_name,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(user_acc_link.acc_no,6,5)) as account_type,SUBSTR(acc_no,14) as account_number from user_acc_link where user_id = '" + int.Parse(CustomerID) + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        stringlist.Add(dataReader["status"].ToString() + " - " + dataReader["branch_name"].ToString() + " - " + dataReader["account_type"].ToString() + " - " + dataReader["account_number"].ToString());
                    }
                }
                return stringlist;
            }
        }

        public string GetCustomerChannels(string CustomerID)
        {
            string mobileholder = "F", ibankingholder = "F";

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_ebank,user_emobile from user_channel where userid = '" + int.Parse(CustomerID) + "'";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        mobileholder = dataReader["user_ebank"].ToString();
                        ibankingholder = dataReader["user_emobile"].ToString();
                    }
                }
            }

            if (mobileholder == "T" && ibankingholder == "T")
            {
                return "3";
            }
            else if (mobileholder == "F" && ibankingholder == "T")
            {
                return "2";
            }
            else if (mobileholder == "T" && ibankingholder == "F")
            {
                return "1";
            }
            else
            {
                return "0";
            }
        }

        public List<profilesparameter> GetProfiles()
        {
            int i = 0; ;
            List<profilesparameter> items = new List<profilesparameter>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select t.roleid,name,DECODE (t.active,'1','Active','DeActive') status  from tbl_rolemaster t where t.name!='Admin' order by t.roleid";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new profilesparameter
                            {
                                profielid = sdr[0].ToString(),
                                profilename = sdr[1].ToString(),
                                profilestatus = sdr[2].ToString(),

                                IsSelected = false,
                            });
                        }
                    }
                    con.Close();
                }
            }

            return items;
        }
        public List<SelectListItem> PopulateCustStatus()
        {
            List<SelectListItem> items = new List<SelectListItem>();



            int i = 0;

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select  STATUS_CODE,STATUS_NAME from CUSTOMERSTATUS where ACTIVE='1'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "-- Select Customer Status --",
                                Value = "0",
                            });
                            items.Add(new SelectListItem
                            {
                                Text = "All Statuses",
                                Value = "All",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr[1].ToString(),
                                    Value = sdr[0].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }

            return items;

        }

        internal string cpancel_deleteexitingrole(string roleid)
        {
            string lblconfirm = "";
            OracleDataReader dr;
            OracleCommand cmd_acc_lnk;
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd;
                try
                {
                    con.Open();
                    cmd = new OracleCommand("delete from cpanel_rolemenumapping where roleid = '" + roleid + "'", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error - " + ex.Message;
                }
            }
            return lblconfirm;
        }

        public List<Menu> GetRoleMenu(string rolenumber)
        {
            /* using ado.net code */
            using (OracleConnection con = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                List<Menu> menuList = new List<Menu>();
                OracleCommand cmd = new OracleCommand("GETROLEMENUDATA", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("rolenumber", rolenumber);
                cmd.Parameters.Add("menucur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                con.Open();
                IDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    Menu menu = new Menu();
                    menu.MID = int.Parse(sdr["MID"].ToString());
                    menu.MenuName = sdr["MenuName"].ToString();
                    menu.MenuURL = sdr["MenuURL"].ToString();
                    menu.MenuIMG = sdr["MenuIMG"].ToString();
                    menu.MenuParentID = Convert.ToInt32(sdr["MenuParentID"].ToString());
                    menu.subMenuParentID = Convert.ToInt32(sdr["subMenuParentID"].ToString());
                    menuList.Add(menu);
                }
                return menuList;
            }
        }


        public string GetActionStatus(string action_code)
        {
            string status = "N/A";

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select status from dispute_actions where action_code = '" + action_code + "'", con);
                con.Open();
                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    status = dr["status"].ToString();
                }
                else
                {
                    dr.Close();
                }
                dr.Close();
                con.Close();
            }
            return status;
        }


        public int InsertActionComment(CustomerTransferReportViewModel model, string admin)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "INSERTCOMMENT";

                cmd.Parameters.Add("DISPUTE_ID", OracleType.VarChar).Value = model.dispute_id;
                cmd.Parameters.Add("STATUS", OracleType.VarChar).Value = model.TranStatus;
                cmd.Parameters.Add("COMMENTS", OracleType.VarChar).Value = model.Comment.ToString();
                cmd.Parameters.Add("USER_ENTRY", OracleType.VarChar).Value = admin;
                cmd.Parameters.Add("REASON_CODE", OracleType.VarChar).Value = model.REASON_CODE.ToString();
                cmd.Parameters.Add("ACTION_CODE", OracleType.VarChar).Value = model.selected_action.ToString();
                OracleParameter p = new OracleParameter("STATUSOUT", OracleType.VarChar, 2000);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);

                con.Open();
                int result = -1;
                result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public int UpdateDispute(string id, string authorizor)
        {

            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("update disputes set status = 'U',authorizor = '" + authorizor + "' where id = '" + id + "'", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                return cmd.ExecuteNonQuery();
            }
        }

        internal string cpanel_editprofile(string profilename, string menuid, string parnetid, string profileid)
        {
            String lblconfirm = "System Error";
            bool FLAG;
            OracleCommand cmd;
            OracleDataReader dr;
            using (OracleConnection con = new OracleConnection(conString))
            {
                try
                {
                    cmd = new OracleCommand("select * from cpanel_rolemaster where name='" + profilename + "'", con);
                    OracleCommand cmd2;
                    OracleCommand cmd_acc_lnk;

                    con.Open();
                    cmd = new OracleCommand("select   max(to_number(nvl(id,0)))+ 1 maxid from cpanel_rolemenumapping", con);

                    String id = cmd.ExecuteScalar().ToString();
                    int newid = int.Parse(id);
                    newid = newid + 1;
                    cmd = new OracleCommand("select id,roleid,menuid,active from cpanel_rolemenumapping where  menuid='" + parnetid + "' and roleid='" + profileid + "'", con);
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                           + newid + "','" + profileid + "','" + menuid + "','1')", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        lblconfirm = "Account Added Successfully";

                    }
                    else
                    {
                        cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                            + newid + "','" + profileid + "','" + parnetid + "','1')", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        int nextid = newid + 1;
                        cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                           + nextid + "','" + profileid + "','" + menuid + "','1')", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        lblconfirm = "Account Added Successfully";
                    }
                    con.Close();



                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
            }
            return lblconfirm;
        }

        public string GetCpanelprofilename(string roleid)
        {
            string profilename = "N/A";
            List<CustomerTransferReportViewModel> items = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select name from cpanel_rolemaster where roleid = '" + roleid + "'";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            profilename = dr["name"].ToString();
                        }
                        con.Close();
                    }
                }
            }

            return profilename;
        }

        public List<SelectListItem> PopulateCustStatus(string idotusername)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            char[] chararray = idotusername.ToCharArray();
            if (char.IsDigit(chararray[0]))
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    string query = "select CUSTOMERSTATUS.STATUS_CODE,CUSTOMERSTATUS.STATUS_NAME from CUSTOMERSTATUS inner join users on CUSTOMERSTATUS.STATUS_CODE = users.USER_STATUS where CUSTOMERSTATUS.ACTIVE='1' and users.user_id = '" + idotusername + "' or users.user_log = '" + idotusername + "' or users.user_mobile = '" + idotusername + "' or  SUBSTR(users.def_acc,14,5) = '" + idotusername + "'";
                    using (OracleCommand cmd = new OracleCommand(query))
                    {
                        cmd.Connection = con;
                        con.Open();
                        using (OracleDataReader sdr = cmd.ExecuteReader())
                        {
                            if (sdr.HasRows)
                            {
                                //items.Add(new SelectListItem
                                //{
                                //    Text = "-- Select Customer Status --",
                                //    Value = "0",
                                //});
                                while (sdr.Read())
                                {
                                    items.Add(new SelectListItem
                                    {
                                        Text = sdr[1].ToString(),
                                        Value = sdr[0].ToString()
                                    });
                                }
                            }
                        }
                        con.Close();
                    }
                }
            }
            else
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    string query = "select CUSTOMERSTATUS.STATUS_CODE,CUSTOMERSTATUS.STATUS_NAME from CUSTOMERSTATUS inner join users on CUSTOMERSTATUS.STATUS_CODE = users.USER_STATUS where CUSTOMERSTATUS.ACTIVE='1' and users.user_log = '" + idotusername + "' ";
                    using (OracleCommand cmd = new OracleCommand(query))
                    {
                        cmd.Connection = con;
                        con.Open();
                        using (OracleDataReader sdr = cmd.ExecuteReader())
                        {
                            if (sdr.HasRows)
                            {
                                //items.Add(new SelectListItem
                                //{
                                //    Text = "-- Select Customer Status --",
                                //    Value = "0",
                                //});
                                while (sdr.Read())
                                {
                                    items.Add(new SelectListItem
                                    {
                                        Text = sdr[1].ToString(),
                                        Value = sdr[0].ToString()
                                    });
                                }
                            }
                        }
                        con.Close();
                    }
                }
            }

            return items;
        }


        internal string addnewprofile(string profilename, string menuid, string parnetid)
        {
            String lblconfirm = "System Error", profileid = null;
            bool FLAG;
            OracleCommand cmd;
            OracleDataReader dr;
            using (OracleConnection con = new OracleConnection(conString))
            {
                try
                {
                    cmd = new OracleCommand("select * from tbl_rolemaster where name='" + profilename + "'", con);
                    OracleCommand cmd2;
                    OracleCommand cmd_acc_lnk;

                    con.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        profileid = dr[0].ToString();
                        FLAG = true;
                        lblconfirm = "These Account Already exist";

                    }
                    else
                    {

                        cmd = new OracleCommand("select max(to_number(nvl(roleid,0)))+1 from tbl_rolemaster", con);

                        profileid = cmd.ExecuteScalar().ToString();

                        cmd_acc_lnk = new OracleCommand(" INSERT INTO tbl_rolemaster (ROLEID,NAME,ACTIVE) VALUES ('"
                                            + profileid + "','" + profilename + "','1' )", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        lblconfirm = "Account Added Successfully";
                        FLAG = true;
                    }

                    if (FLAG == true)
                    {

                        cmd = new OracleCommand("select   max(to_number(nvl(id,0)))+ 1 maxid from tbl_rolemenumapping", con);

                        String id = cmd.ExecuteScalar().ToString();
                        cmd = new OracleCommand("select id,roleid,menuid,active from tbl_rolemenumapping where  menuid='" + parnetid + "' and roleid='" + profileid + "'", con);
                        dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            cmd_acc_lnk = new OracleCommand("INSERT INTO tbl_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                               + id + "','" + profileid + "','" + menuid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            lblconfirm = "Account Added Successfully";

                        }
                        else
                        {
                            cmd_acc_lnk = new OracleCommand("INSERT INTO tbl_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                                + id + "','" + profileid + "','" + parnetid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            cmd_acc_lnk = new OracleCommand("INSERT INTO tbl_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
                               + Convert.ToInt32(id) + 1 + "','" + profileid + "','" + menuid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            lblconfirm = "Account Added Successfully";
                        }
                    }
                    else
                    {
                        lblconfirm = "These Account Already exist";
                    }
                    con.Close();



                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
            }
            return lblconfirm;

        }

        //internal string cpanel_addnewprofile(string profilename, string menuid, string parnetid)
        //{
        //    String lblconfirm = "System Error", profileid = null;
        //    bool FLAG;
        //    OracleCommand cmd;
        //    OracleDataReader dr;
        //    using (OracleConnection con = new OracleConnection(conString))
        //    {
        //        try
        //        {
        //            cmd = new OracleCommand("select * from cpanel_rolemaster where name='" + profilename + "'", con);
        //            OracleCommand cmd2;
        //            OracleCommand cmd_acc_lnk;

        //            con.Open();
        //            dr = cmd.ExecuteReader();
        //            if (dr.Read())
        //            {
        //                profileid = dr[0].ToString();
        //                FLAG = true;
        //                lblconfirm = "These Account Already exist";

        //            }
        //            else
        //            {

        //                DateTime datetoday = DateTime.Now;
        //                cmd = new OracleCommand("select max(to_number(nvl(roleid,0)))+1 from cpanel_rolemaster", con);

        //                profileid = cmd.ExecuteScalar().ToString();

        //                cmd_acc_lnk = new OracleCommand(" INSERT INTO cpanel_rolemaster (ROLEID,NAME,ACTIVE,INSERTED_DATE) VALUES ('"
        //                                    + profileid + "','" + profilename + "','1','" + datetoday.ToString() + "' )", con);
        //                cmd_acc_lnk.ExecuteNonQuery();
        //                lblconfirm = "Account Added Successfully";
        //                FLAG = true;

        //            }

        //            if (FLAG == true)
        //            {

        //                cmd = new OracleCommand("select  max(to_number(nvl(id,0)))+ 1 maxid from cpanel_rolemenumapping", con);

        //                String id = cmd.ExecuteScalar().ToString();
        //                cmd = new OracleCommand("select id,roleid,menuid,active from cpanel_rolemenumapping where  menuid='" + parnetid + "' and roleid='" + profileid + "'", con);
        //                dr = cmd.ExecuteReader();
        //                if (dr.Read())
        //                {
        //                    cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
        //                       + id + "','" + profileid + "','" + menuid + "','1')", con);
        //                    cmd_acc_lnk.ExecuteNonQuery();
        //                    lblconfirm = "Account Added Successfully";

        //                }
        //                else
        //                {
        //                    cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
        //                        + id + "','" + profileid + "','" + parnetid + "','1')", con);
        //                    cmd_acc_lnk.ExecuteNonQuery();
        //                    cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('"
        //                       + Convert.ToInt32(id) + 1 + "','" + profileid + "','" + menuid + "','1')", con);
        //                    cmd_acc_lnk.ExecuteNonQuery();
        //                    lblconfirm = "Account Added Successfully";
        //                }
        //            }
        //            else
        //            {
        //                lblconfirm = "These Account Already exist";
        //            }
        //            con.Close();



        //        }
        //        catch (Exception ex)
        //        {
        //            lblconfirm = "System Error";
        //        }
        //    }
        //    return lblconfirm;

        //}


        internal string cpanel_addnewprofile(string profilename, string menuid, string parnetid)
        {
            String lblconfirm = "System Error", profileid = null;
            bool FLAG;
            OracleCommand cmd;
            OracleDataReader dr;
            using (OracleConnection con = new OracleConnection(conString))
            {
                try
                {
                    cmd = new OracleCommand("select * from cpanel_rolemaster where name='" + profilename + "'", con);
                    OracleCommand cmd2;
                    OracleCommand cmd_acc_lnk;

                    con.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        profileid = dr[0].ToString();
                        FLAG = true;
                        lblconfirm = "These Account Already exist";

                    }
                    else
                    {

                        DateTime datetoday = DateTime.Now;
                        cmd = new OracleCommand("select max(to_number(nvl(roleid,0)))+1 from cpanel_rolemaster", con);

                        profileid = cmd.ExecuteScalar().ToString();


                        cmd_acc_lnk = new OracleCommand(" INSERT INTO cpanel_rolemaster (ROLEID,NAME,ACTIVE,INSERTED_DATE) VALUES ('"
                                            + profileid + "','" + profilename + "','1','" + datetoday.ToString() + "' )", con);
                        cmd_acc_lnk.ExecuteNonQuery();
                        lblconfirm = "Account Added Successfully";
                        FLAG = true;

                    }

                    if (FLAG == true)
                    {

                        cmd = new OracleCommand("select  max(to_number(nvl(id,0)))+ 1 maxid from cpanel_rolemenumapping", con);

                        String id = cmd.ExecuteScalar().ToString();
                        cmd = new OracleCommand("select id,roleid,menuid,active from cpanel_rolemenumapping where  menuid='" + parnetid + "' and roleid='" + profileid + "'", con);
                        dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('role_mapping_id_seq.nextval','" + profileid + "','" + menuid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            lblconfirm = "Account Added Successfully";

                        }
                        else
                        {
                            cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('role_mapping_id_seq.nextval','" + profileid + "','" + parnetid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            cmd_acc_lnk = new OracleCommand("INSERT INTO cpanel_rolemenumapping (ID,ROLEID,MENUID,ACTIVE)VALUES('role_mapping_id_seq.nextval','" + profileid + "','" + menuid + "','1')", con);
                            cmd_acc_lnk.ExecuteNonQuery();
                            lblconfirm = "Account Added Successfully";
                        }
                    }
                    else
                    {
                        lblconfirm = "These Account Already exist";
                    }
                    con.Close();



                }
                catch (Exception ex)
                {
                    lblconfirm = "System Error";
                }
            }
            return lblconfirm;

        }


        public List<channel> Channels()
        {
            List<channel> AvailableItems = new List<channel>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                using (OracleCommand cmd = new OracleCommand())
                {
                    cmd.CommandText = "getchannel";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Connection = con;
                    con.Open();

                    cmd.Parameters.Add("channel_Cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("res", OracleType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("errcode", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("errmsg", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    String res = cmd.Parameters["res"].Value.ToString();
                    String errormsg = cmd.Parameters["errmsg"].Value.ToString();
                    String errorcode = cmd.Parameters["errcode"].Value.ToString();

                    using (OracleDataReader sdr = (OracleDataReader)cmd.Parameters["channel_Cursor"].Value)
                    {
                        while (sdr.Read())
                        {
                            AvailableItems.Add(new channel()
                            {
                                ID = sdr[0].ToString(),
                                Name = sdr[1].ToString()
                            });
                        }
                    }
                    con.Close();
                }
            }

            return AvailableItems;
        }
        public List<UsersMangementViewModel> GetCustomerLog(String UserName, String loginType)
        {
            List<UsersMangementViewModel> userLog = new List<UsersMangementViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "";

                if (loginType.Equals("1"))
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown'), user_id from admin_login where user_login = '" + UserName + "'";

                }
                else if (loginType.Equals("2"))
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown'), user_id from admin_login where user_login = '" + UserName + "' and login_status = 'S'";

                }
                else
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown'), user_id from admin_login where user_login = '" + UserName + "' and login_status = 'F'";

                }

                //query = "select last_log_ip,last_login,user_log,decode(user_status,'A','Active','D','Deactive','DE','Deleted','U','Unauthorized','P','Pending'),decode(catogry,'1','Personal','2','Operator','3','Authorizor'), user_id from users";
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                OracleCommand cmd = new OracleCommand(query, con);

                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        userLog.Add(new UsersMangementViewModel
                        {
                            IpAddress = dr[0].ToString(),
                            LoginTime = dr[1].ToString(),
                            //user_id = Convert.ToInt32(dr[1].ToString()),
                            UserLogin = dr[2].ToString(),
                            UserPass = dr[3].ToString(),
                            LoginStatus = dr[4].ToString(),
                            UserID = dr[5].ToString(),

                        });
                    }
                }


            }
            return userLog;
        }

        public List<UsersMangementViewModel> GetCustomersLog()
        {
            List<UsersMangementViewModel> userLog = new List<UsersMangementViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_log,last_login,decode(user_status,'A','Active','D','Deactive','DE','Deleted','U','Unauthorized','P','Pending','N/A'),decode(catogry,'1','Personal','2','Operator','3','Authorizor','N/A'),last_log_ip,user_id from users order by to_date(last_login) desc";
                if (con.State == ConnectionState.Closed)
                { con.Open(); }
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userLog.Add(new UsersMangementViewModel
                        {
                            Username = dr[0].ToString(),
                            LoginTime = dr[1].ToString(),
                            IpAddress = dr[4].ToString(),
                            UserStatus = dr[2].ToString(),
                            Category = dr[3].ToString(),
                            UserID = dr[5].ToString(),
                        });
                    }
                }
            }
            return userLog;
        }

        public List<UsersMangementViewModel> GetCustomersLog(string fromdate, string todate)
        {
            List<UsersMangementViewModel> userLog = new List<UsersMangementViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_log,last_login,decode(user_status,'A','Active','D','Deactive','DE','Deleted','U','Unauthorized','P','Pending','N/A'),decode(catogry,'1','Personal','2','Operator','3','Authorizor','N/A'),last_log_ip,user_id from users   and to_date(substr(created_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','mm-dd-yyyy') and to_date(substr(created_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','mm-dd-yyyy')";
                if (con.State == ConnectionState.Closed)
                { con.Open(); }
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userLog.Add(new UsersMangementViewModel
                        {
                            Username = dr[0].ToString(),
                            LoginTime = dr[1].ToString(),
                            IpAddress = dr[4].ToString(),
                            UserStatus = dr[2].ToString(),
                            Category = dr[3].ToString(),
                            UserID = dr[5].ToString(),
                        });
                    }
                }
            }
            return userLog;
        }

        public List<SelectListItem> billers_statuses()
        {
            List<SelectListItem> items = new List<SelectListItem>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select bil_name ,bil_billerid from billers_statuses";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = " Select Billers ",
                                Value = "0",
                            });

                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    //Text = sdr["bil_name"].ToString(),
                                    //Value = sdr["bil_billerid"].ToString()

                                    Text = sdr["bil_name"].ToString(),
                                    Value = sdr["bil_billerid"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }


            return items;
        }

        internal int insertuser(string p1, string p2, string p3, string p4)
        {
            throw new NotImplementedException();
        }


        public List<CustSettreport> GetSettlement_Transactions()
        {
            List<CustSettreport> SettlementTransactions = new List<CustSettreport>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select sbf_sett_id ,sbf_create_date ,sbf_sattus ,sbf_no_rec,sbf_no_sett_rec, substr(sbf_sett_file,16,8) as Settlement_File from settlement_biller_files";
                if (con.State == ConnectionState.Closed)
                { con.Open(); }
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        SettlementTransactions.Add(new CustSettreport
                        {
                            //advice_no = dr[0].ToString(),
                            //bil_name = dr[1].ToString(),
                            //sbt_type = dr[4].ToString(),
                            //sbt_create_date = dr[2].ToString(),
                            //sbt_sett_file = dr[3].ToString(),

                            sbf_sett_id = dr[0].ToString(),
                            sbf_create_date = dr[1].ToString(),
                            sbf_sattus = dr[2].ToString(),
                            sbf_no_rec = dr[3].ToString(),
                            sbf_no_sett_rec = dr[4].ToString(),
                            Settlement_File = dr[5].ToString(),

                        });
                    }
                }
            }
            return SettlementTransactions;
        }

        //--------------------------GET UserLog------------
        public List<UsersMangementViewModel> GetUserLog(String UserName, String loginType)
        {
            List<UsersMangementViewModel> userLog = new List<UsersMangementViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "";

                if (loginType.Equals("1"))
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown') from users_login where user_login = '" + UserName + "'";

                }
                else if (loginType.Equals("2"))
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown') from users_login where user_login = '" + UserName + "' and login_status = 'S'";

                }
                else
                {
                    query = "select ipaddress,login_time,user_login,user_pass,decode(login_status,'F','Failed','S','Succesful','unknown') from users_login where user_login = '" + UserName + "' and login_status = 'F'";

                }

                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                OracleCommand cmd = new OracleCommand(query, con);

                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        userLog.Add(new UsersMangementViewModel
                        {
                            IpAddress = dr[0].ToString(),
                            LoginTime = dr[1].ToString(),
                            //user_id = Convert.ToInt32(dr[1].ToString()),
                            UserLogin = dr[2].ToString(),
                            UserPass = dr[3].ToString(),
                            LoginStatus = dr[4].ToString(),

                        });
                    }
                }


            }
            return userLog;
        }

        //---------------------------------GetCustomerIDFromAccountNumber------------------------------------------
        /// <summary>
        /// /It Gets Customer Full Account Number
        /// and Returns the ID
        /// </summary>
        /// <param name="AccountNumber"></param>
        /// <returns>CustID</returns>
        public String getCustIDFromAcc(string AccountNumber)
        {
            int CustID = 0;
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select user_id from users where def_acc = " + AccountNumber;

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {

                        if (dataReader["user_id"] != DBNull.Value)
                        {

                            CustID = Convert.ToInt32(dataReader["user_id"]);

                        }
                    }
                    //Accounts = Accounts.Substring(1);
                    return CustID.ToString();

                }

            }

        }

        //----------------------------------------------GetTransferReport---------------------------------------------------------
        /// <summary>
        /// GetTransferReport
        /// </summary>
        /// <param name="custId"></param>
        /// <returns>List of Requests and response</returns>
        public List<CustomerTransferReportViewModel> GetTransferReport(string custId)
        {
            List<CustomerTransferReportViewModel> items = new List<CustomerTransferReportViewModel>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = " SELECT tran_req_date,tran_req,tran_resp,tran_resp_result,TRAN_STATUS from trans_log WHERE" +
                               " tran_name in('Own Transfer','To Bank Customer Transfer','To Counter Transfer') AND user_id = " + custId;

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        String amount, accountFrom, accountTo, accountFromBranch, accountFromAccType, fromAcc_Info;
                        while (dr.Read())
                        {
                            dynamic jsonRequesrt = JsonConvert.DeserializeObject(dr["tran_req"].ToString());
                            amount = jsonRequesrt["amount"];
                            accountFrom = jsonRequesrt["accountfrom"];
                            fromAcc_Info = getFromAccInfo(accountFrom);
                            // accountFromBranch = getbranchnameenglish(accountFrom.Substring(2, 3));
                            //accountFromAccType = getaccounttype(accountFrom.Substring(5, 5));
                            //accountFromNew = "Branch:  " + accountFromBranch + " " + "  Account Type:  " + accountFromAccType;
                            accountTo = jsonRequesrt["accountto"];
                            string[] reqString = null;
                            items.Add(new CustomerTransferReportViewModel
                            {
                                TranDate = dr["tran_req_date"].ToString(),
                                //TranFullReq = dr["tran_req"].ToString(),
                                TranAmount = amount.ToString(),
                                //TranFromAccount = accountFrom.ToString(),
                                TranFromAccount = fromAcc_Info.ToString(),
                                TranToAccount = accountTo.ToString(),
                                TranFullResp = dr["tran_resp"].ToString(),
                                TranResult = dr["tran_resp_result"].ToString(),
                                TranStatus = dr["TRAN_STATUS"].ToString(),

                            });
                        }
                        con.Close();
                    }
                }
            }

            return items;
        }




        public List<Agent> GetAgentTransactionReport()
        {
            List<Agent> items = new List<Agent>();
            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select at.creation_date ,at.agent_id, a.username, at.account_from,  at.account_to ,b.bank_name,at.amount,at.TRANSACTION_REFERENCE_NN, decode(at.TRANSACTION_STATUS,'11','SS','00','NS') as status " +
                               "  from agent_transactions at left outer join agent a on at.agent_id = a.agent_code left outer join banks b on at.bank_id = b.bankcode ";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {

                            items.Add(new Agent
                            {
                                date = dr[0].ToString(),
                                agent_code = dr[1].ToString(),
                                agent_name = dr[2].ToString(),
                                fromaccount = dr[3].ToString(),
                                toaccount = dr[4].ToString(),
                                bank_name = dr[5].ToString(),
                                amount = dr[6].ToString(),
                                tranreference = dr[7].ToString(),
                                status = dr[8].ToString()


                            }) ;
                        }
                        con.Close();
                    }
                }
            }

            return items;
        }

        public List<Agent> FilterGetAgentTransactionReport( string fromdate, string todate, string agent_code,string bank)
        {
            List<Agent> items = new List<Agent>();

            String query1;
            string sqladmin = "";
            string sqldate = "";
            string sqlagent = "";

            if (bank != "All")
                sqladmin = " and at.bank_id = '" + bank + "' ";

            if (agent_code != "All")
                sqlagent = " where at.agent_id = '" + agent_code + "' ";
            // if (fromdate != "All" || fromdate != null || todate != "All" || todate != null)
            if (fromdate != "" || todate != "")
                sqldate = " and to_date(substr(at.CREATION_DATE,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','yyyy-mm-dd') and to_date(substr(at.CREATION_DATE,0,9),'dd-mon-yy') <= to_date('" + todate + "','yyyy-mm-dd') ";


            using (OracleConnection con = new OracleConnection(conString))
            {

                string query = "select at.creation_date ,at.agent_id, a.username, at.account_from,  at.account_to ,b.bank_name,at.amount,at.TRANSACTION_REFERENCE_NN, decode(at.TRANSACTION_STATUS,'11','SS','00','NS') as status " +
                               "  from agent_transactions at left outer join agent a on at.agent_id = a.agent_code left outer join banks b on at.bank_id = b.bankcode  "+sqladmin+ " "+sqlagent+" "+sqldate+" ";

                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {

                            items.Add(new Agent
                            {
                                date = dr[0].ToString(),
                                agent_code = dr[1].ToString(),
                                agent_name = dr[2].ToString(),
                                fromaccount = dr[3].ToString(),
                                toaccount = dr[4].ToString(),
                                bank_name = dr[5].ToString(),
                                amount = dr[6].ToString(),
                                tranreference = dr[7].ToString(),
                                status = dr[8].ToString()


                            });
                        }
                        con.Close();
                    }
                }
            }

            return items;
        }

        public List<SelectListItem> PopulateBranchs(string branchcode, string idorusername)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //char[] chararray = idorusername.ToCharArray();
            //if (char.IsDigit(chararray[0]) && idorusername.Length == 12)
            //{
            //    using (OracleConnection con = new OracleConnection(conString))
            //    {
            //        string query = " select distinct branchs.branch_code,branchs.branch_name from branchs left outer join users on branchs.branch_code = SUBSTR(users.def_acc,3,3) where branchs.branch_sts = '1' and branchs.BRANCH_CODE_NO ='" + branchcode + "' and user_log = '" + idorusername + "'";
            //        using (OracleCommand cmd = new OracleCommand(query))
            //        {
            //            cmd.Connection = con;
            //            con.Open();
            //            using (OracleDataReader sdr = cmd.ExecuteReader())
            //            {
            //                if (sdr.HasRows)
            //                {
            //                    while (sdr.Read())
            //                    {
            //                        items.Add(new SelectListItem
            //                        {
            //                            Text = sdr["branch_name"].ToString(),
            //                            Value = sdr["branch_code"].ToString()
            //                        });
            //                    }
            //                }
            //            }
            //            con.Close();
            //        }
            //    }
            //}
            //else if (char.IsDigit(chararray[0]))
            //{
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select distinct branchs.branch_code,branchs.branch_name from branchs left outer join users on branchs.branch_code = SUBSTR(users.def_acc,3,3) where branchs.branch_sts = '1' and branchs.BRANCH_CODE_NO ='" + branchcode + "' and user_log = '" + idorusername + "' or user_mobile = '" + idorusername + "' or SUBSTR(users.def_acc,14,5) = '" + idorusername + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["branch_name"].ToString(),
                                    Value = sdr["branch_code"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }
            //}
            //else
            //{
            //    using (OracleConnection con = new OracleConnection(conString))
            //    {
            //        string query = " select distinct branchs.branch_code,branchs.branch_name from branchs left outer join users on branchs.branch_code = SUBSTR(users.def_acc,3,3) where branchs.branch_sts = '1' and branchs.BRANCH_CODE_NO ='" + branchcode + "' and user_log = '" + idorusername + "'";
            //        using (OracleCommand cmd = new OracleCommand(query))
            //        {
            //            cmd.Connection = con;
            //            con.Open();
            //            using (OracleDataReader sdr = cmd.ExecuteReader())
            //            {
            //                if (sdr.HasRows)
            //                {
            //                    while (sdr.Read())
            //                    {
            //                        items.Add(new SelectListItem
            //                        {
            //                            Text = sdr["branch_name"].ToString(),
            //                            Value = sdr["branch_code"].ToString()
            //                        });
            //                    }
            //                }
            //            }
            //            con.Close();
            //        }
            //    }
            //}

            return items;
        }

        public List<SelectListItem> PopulateAccountTypes(string idorusername)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //char[] chararray = idorusername.ToCharArray();
            //if (char.IsDigit(chararray[0]) && idorusername.Length == 12)
            //{
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select act_type_code,act_name from Act_types inner join users on act_type_code = SUBSTR(def_acc,6,5) and user_log = '" + idorusername + "' or user_mobile = '" + idorusername + "' or  SUBSTR(users.def_acc,14,5) = '" + idorusername + "'";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Insert(0, new SelectListItem
                            {
                                Text = sdr["act_name"].ToString(),
                                Value = sdr["act_type_code"].ToString(),
                            });
                        }
                    }
                    con.Close();
                }
            }



            //}
            //else if (char.IsDigit(chararray[0]))
            //{
            //    using (OracleConnection con = new OracleConnection(conString))
            //    {
            //        string query = "select act_type_code,act_name from Act_types inner join users on act_type_code = SUBSTR(def_acc,6,6) and user_id = '" + Convert.ToInt64(idorusername) + "'";
            //        using (OracleCommand cmd = new OracleCommand(query))
            //        {
            //            cmd.Connection = con;
            //            con.Open();
            //            using (OracleDataReader sdr = cmd.ExecuteReader())
            //            {
            //                while (sdr.Read())
            //                {
            //                    items.Insert(0, new SelectListItem
            //                    {
            //                        Text = sdr["act_name"].ToString(),
            //                        Value = sdr["act_type_code"].ToString(),
            //                    });
            //                }
            //            }
            //            con.Close();
            //        }
            //    }
            //}
            //else
            //{
            //    using (OracleConnection con = new OracleConnection(conString))
            //    {
            //        string query = "select act_type_code,act_name from Act_types inner join users on act_type_code = SUBSTR(def_acc,6,6) and user_log = '" + idorusername + "'";
            //        using (OracleCommand cmd = new OracleCommand(query))
            //        {
            //            cmd.Connection = con;
            //            con.Open();
            //            using (OracleDataReader sdr = cmd.ExecuteReader())
            //            {
            //                while (sdr.Read())
            //                {
            //                    items.Insert(0, new SelectListItem
            //                    {
            //                        Text = sdr["act_name"].ToString(),
            //                        Value = sdr["act_type_code"].ToString(),
            //                    });
            //                }
            //            }
            //            con.Close();
            //        }
            //    }
            //}



            return items;
        }


        public List<SelectListItem> GetGroupName()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //char[] chararray = idorusername.ToCharArray();
            //if (char.IsDigit(chararray[0]) && idorusername.Length == 12)
            //{
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select group_name  from agent_groups ";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "Select Group Name ",
                                Value = "All",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["group_name"].ToString(),
                                    Value = sdr["group_name"].ToString(),
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }
            return items;
        }


        public List<SelectListItem> GetBanksName()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            //char[] chararray = idorusername.ToCharArray();
            //if (char.IsDigit(chararray[0]) && idorusername.Length == 12)
            //{
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select bank_name  from banks  where status = '1' ";
                using (OracleCommand cmd = new OracleCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    using (OracleDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {

                            items.Add(new SelectListItem
                            {
                                Text = "Select Bank Name ",
                                Value = "All",
                            });
                            while (sdr.Read())
                            {
                                items.Add(new SelectListItem
                                {
                                    Text = sdr["bank_name"].ToString(),
                                    Value = sdr["bank_name"].ToString(),
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }
            return items;
        }

        public CustomerRegBankinfo GetUserRegistrationData(string idorname)
        {
            CustomerRegBankinfo usermodel = new CustomerRegBankinfo();
            if (idorname != null)
            {
                //char[] chararray = idorname.ToCharArray();
                //if (char.IsDigit(chararray[0]) && idorname.Length == 12)
                //{
                using (OracleConnection con = new OracleConnection(conString))
                {
                    string query = "select user_name,def_acc as account_number from users where user_log = '" + idorname + "'";

                    OracleCommand cmd = new OracleCommand(query, con);
                    con.Open();
                    using (IDataReader dataReader = cmd.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            //usermodel.BranchCode = dataReader["branch_code"].ToString();
                            //usermodel.Branch = dataReader["branch_name"].ToString();
                            //usermodel.CurrencyCode = dataReader["currency_code"].ToString();
                            //usermodel.Currency = dataReader["currency_name"].ToString();
                            //usermodel.AccountTypecode = dataReader["account_type_code"].ToString();
                            //usermodel.AccountType = dataReader["account_type"].ToString();
                            usermodel.AccountNumber = dataReader["account_number"].ToString();
                            //usermodel.CategoryCode = dataReader["category_id"].ToString();
                            //usermodel.category = dataReader["category_name"].ToString();
                            usermodel.CustomerName = dataReader["user_name"].ToString();
                            usermodel.CustomerID = idorname;
                        }
                    }
                    return usermodel;
                }
                //}
                //else if (char.IsDigit(chararray[0]))
                //{
                //    using (OracleConnection con = new OracleConnection(conString))
                //    {
                //        string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_name, SUBSTR(def_acc,6,6) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,6)) as account_type,SUBSTR(def_acc,12,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name,SUBSTR(def_acc,19,2) as subno, SUBSTR(def_acc,23,3) as subgl from users where user_id = '" + idorname + "'";

                //        OracleCommand cmd = new OracleCommand(query, con);
                //        con.Open();
                //        using (IDataReader dataReader = cmd.ExecuteReader())
                //        {
                //            while (dataReader.Read())
                //            {
                //                usermodel.BranchCode = dataReader["branch_code"].ToString();
                //                usermodel.Branch = dataReader["branch_name"].ToString();
                //                usermodel.CurrencyCode = dataReader["currency_code"].ToString();
                //                usermodel.Currency = dataReader["currency_name"].ToString();
                //                usermodel.AccountTypecode = dataReader["account_type_code"].ToString();
                //                usermodel.AccountType = dataReader["account_type"].ToString();
                //                usermodel.AccountNumber = dataReader["account_number"].ToString();
                //                usermodel.CategoryCode = dataReader["category_id"].ToString();
                //                usermodel.category = dataReader["category_name"].ToString();
                //                usermodel.SUBNO = dataReader["subno"].ToString();
                //                usermodel.SUBGL = dataReader["subgl"].ToString();
                //                usermodel.CustomerID = idorname;
                //            }
                //        }
                //        return usermodel;
                //    }
                //}
                //else
                //{
                //    using (OracleConnection con = new OracleConnection(conString))
                //    {
                //        //string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_name, SUBSTR(def_acc,6,6) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,6)) as account_type,SUBSTR(def_acc,12,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name from users where user_log = '" + idorname + "'";
                //        string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_name, SUBSTR(def_acc,6,6) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,6)) as account_type,SUBSTR(def_acc,12,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name,SUBSTR(def_acc,19,2) as subno, SUBSTR(def_acc,23,3) as subgl from users where user_log = '" + idorname + "'";
                //        OracleCommand cmd = new OracleCommand(query, con);
                //        con.Open();
                //        using (IDataReader dataReader = cmd.ExecuteReader())
                //        {
                //            while (dataReader.Read())
                //            {
                //                usermodel.BranchCode = dataReader["branch_code"].ToString();
                //                usermodel.Branch = dataReader["branch_name"].ToString();
                //                usermodel.CurrencyCode = dataReader["currency_code"].ToString();
                //                usermodel.Currency = dataReader["currency_name"].ToString();
                //                usermodel.AccountTypecode = dataReader["account_type_code"].ToString();
                //                usermodel.AccountType = dataReader["account_type"].ToString();
                //                usermodel.AccountNumber = dataReader["account_number"].ToString();
                //                usermodel.CategoryCode = dataReader["category_id"].ToString();
                //                usermodel.category = dataReader["category_name"].ToString();
                //                usermodel.SUBNO = dataReader["subno"].ToString();
                //                usermodel.SUBGL = dataReader["subgl"].ToString();
                //                usermodel.CustomerID = idorname;
                //            }
                //        }
                //        return usermodel;
                //    }
                //}
            }
            return usermodel;
        }


        //public Agent GetAgentRegistrationData(int idorname)
        //{
        //    Agent usermodel = new Agent();
        //    if (idorname != null)
        //    {
        //        //char[] chararray = idorname.ToCharArray();
        //        //if (char.IsDigit(chararray[0]) && idorname.Length == 12)
        //        //{
        //        using (OracleConnection con = new OracleConnection(conString))
        //        {
        //            string query = "select full_name  from agent where id  = " + idorname + "";

        //            OracleCommand cmd = new OracleCommand(query, con);
        //            con.Open();
        //            using (IDataReader dataReader = cmd.ExecuteReader())
        //            {
        //                while (dataReader.Read())
        //                {

        //                    usermodel.agent_name = dataReader["full_name"].ToString();

        //                    //usermodel.CustomerName = dataReader["user_name"].ToString();
        //                    //usermodel.CustomerID = idorname;
        //                }
        //            }
        //            return usermodel;
        //        }
        //        //}

        //    }
        //    return usermodel;
        //}

        public Agent GetAgentRegistrationData(string groupname)
        {
            // List<Agent> items = new List<Agent>();
            Agent model = new Agent();
            if (groupname != null)
            {

                using (OracleConnection con = new OracleConnection(conString))
                {
                    string query = "select id,group_name,quantaty_tons ,decode(status,0,'Deactive',1,'Active')  as status  from agent_groups where group_name  ='" + groupname + "'";

                    OracleCommand cmd = new OracleCommand(query, con);
                    con.Open();
                    using (IDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {

                            //items.Add(new Agent
                            //{
                            model.id = int.Parse(dr[0].ToString());
                            model.group = dr[1].ToString();
                            model.quantity = dr[2].ToString();
                            model.status = dr[3].ToString();

                            //});
                        }
                    }

                }


            }
            return model;
        }

        public CustomerTransferReportViewModel GetUserReportData(string idorname)
        {
            CustomerTransferReportViewModel usermodel = new CustomerTransferReportViewModel();
            char[] chararray = idorname.ToCharArray();
            if (char.IsDigit(chararray[0]))
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    //string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_name, SUBSTR(def_acc,6,5) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,5)) as account_type,SUBSTR(def_acc,11,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name from users where user_id = '" + int.Parse(idorname) + "'";
                    string query = "select user_name, def_acc as account_number from users where user_id = '" + idorname + "' or user_mobile = '" + idorname + "' or  SUBSTR(users.def_acc,14,7) = '" + idorname + "' or user_log = '" + idorname + "'";
                    OracleCommand cmd = new OracleCommand(query, con);
                    con.Open();
                    using (IDataReader dataReader = cmd.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            //usermodel.BranchCode = dataReader["branch_code"].ToString();
                            //usermodel.Branch = dataReader["branch_name"].ToString();
                            //usermodel.CurrencyCode = dataReader["currency_code"].ToString();
                            //usermodel.Currency = dataReader["currency_name"].ToString();
                            //usermodel.AccountTypecode = dataReader["account_type_code"].ToString();
                            //usermodel.AccountType = dataReader["account_type"].ToString();
                            usermodel.AccountNumber = dataReader["account_number"].ToString();
                            usermodel.CustomerName = dataReader["user_name"].ToString();
                            usermodel.CustomerID = idorname;
                        }
                    }
                    return usermodel;
                }
            }
            else
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,21,2)) as currency_name, SUBSTR(def_acc,6,6) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,6)) as account_type,SUBSTR(def_acc,12,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name,SUBSTR(def_acc,19,2) as subno, SUBSTR(def_acc,23,3) as subgl from users where user_log = '" + idorname + "'";
                    //string query = "select (select branch_code from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_code, (select branch_name from branchs where branch_code = SUBSTR(users.def_acc,3,3)) as branch_name, (select curr_code from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_code, (select curr_name from currency where curr_code =  SUBSTR(def_acc,11,3)) as currency_name, SUBSTR(def_acc,6,5) as account_type_code,(select act_name from act_types where ACT_TYPE_CODE = SUBSTR(def_acc,6,5)) as account_type,SUBSTR(def_acc,11,7) as account_number, (select cat_id from category where cat_id = users.catogry) as category_id,(select cat_name from category where cat_id = users.catogry) as category_name from users where user_log = '" + idorname + "'";
                    OracleCommand cmd = new OracleCommand(query, con);
                    con.Open();
                    using (IDataReader dataReader = cmd.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            usermodel.BranchCode = dataReader["branch_code"].ToString();
                            usermodel.Branch = dataReader["branch_name"].ToString();
                            usermodel.CurrencyCode = dataReader["currency_code"].ToString();
                            usermodel.Currency = dataReader["currency_name"].ToString();
                            usermodel.AccountTypecode = dataReader["account_type_code"].ToString();
                            usermodel.AccountType = dataReader["account_type"].ToString();
                            usermodel.AccountNumber = dataReader["account_number"].ToString();
                            usermodel.SUBNO = dataReader["SUBNO"].ToString();
                            usermodel.SUBGL = dataReader["SUBGL"].ToString();
                            usermodel.CustomerID = idorname;
                        }
                    }
                    return usermodel;
                }
            }
        }



        public List<Servielist> GetAllServices()
        {
            List<Servielist> service = new List<Servielist>();
            using (OracleConnection con = new OracleConnection(conString))
            {
                OracleCommand cmd = new OracleCommand("select service_id,service_name,service_code,decode(service_status,'A','Active','DE','Delete','Unknown') from SERVICES where service_status='A' ", con);
                if (con.State == ConnectionState.Closed)
                { con.Open(); }


                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {


                        service.Add(new Servielist
                        {
                            service_id = Convert.ToInt32(dr[0].ToString()),

                            name = dr[1].ToString(),
                            service_code = dr[2].ToString(),
                            service_status = dr[3].ToString()
                        });
                    }
                }


            }
            return service;
        }

        public List<ActionsLogViewModel> getactionslog()
        {
            List<ActionsLogViewModel> actions = new List<ActionsLogViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select * from admins_log ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        ActionsLogViewModel action = new ActionsLogViewModel();
                        action.user_id = dataReader["USER_ID"].ToString();
                        action.user_name = dataReader["USERNAME"].ToString();
                        action.user_role = dataReader["USER_ROLE"].ToString();
                        action.user_status = dataReader["USER_STATUS"].ToString();
                        action.action = dataReader["ACTION"].ToString();
                        action.action_on_user = dataReader["ACTION_ON_USER"].ToString();
                        action.timedate = dataReader["TIMEDATE"].ToString();
                        action.user_department = dataReader["USER_DEPARTMENT"].ToString();

                        actions.Add(action);
                    }
                }
            }
            return actions;
        }


        public List<CustomerTransferReportViewModel> upcomingshare()
        {
            List<CustomerTransferReportViewModel> upcomingshareactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select  a.agent_code , a.username , g.group_name,g.quantaty_tons , s.schedule_date, s.period ,s.last_share_date  from agent a inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id where  s.period <> '-'  and  to_date(s.last_share_date,'dd/mm/yyyy') >= to_date(sysdate, 'dd/mm/yyyy')";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {


                        upcomingshareactions.Add(new CustomerTransferReportViewModel
                        {
                            agent_code = dataReader[0].ToString(),
                            name = dataReader[1].ToString(),
                            agent_group = dataReader[2].ToString(),
                            share = dataReader[3].ToString() + " Tons",
                            schedule_date = dataReader[4].ToString(),
                            Period = dataReader[5].ToString(),
                            nextshare = dataReader[6].ToString(),

                        });
                    }
                }
            }
            return upcomingshareactions;
        }
       


        public List<CustomerTransferReportViewModel> upcomingshare( string fromdate, string todate , string group)
        {
            List<CustomerTransferReportViewModel> upcomingshareactions = new List<CustomerTransferReportViewModel>();

            String query1;
            string sqladmin = "";
            string sqldate = "";
            string sqlagent = "";

            if (group != "All")
                sqladmin = " and g.group_name = '" + group + "' ";

            //if (agent_code != "All")
            //    sqlagent = " where at.agent_id = '" + agent_code + "' ";
            //// if (fromdate != "All" || fromdate != null || todate != "All" || todate != null)
            if (fromdate != "" || todate != "")
                sqldate = " and to_date(substr( s.last_share_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','yyyy-mm-dd') and to_date(substr( s.last_share_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','yyyy-mm-dd') ";


            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select a.agent_code , a.username , g.group_name,g.quantaty_tons , s.schedule_date, s.period ,s.last_share_date  from agent a inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id where s.period <> '-'   and  to_date(s.last_share_date,'dd/mm/yyyy')>= to_date(sysdate, 'dd/mm/yyyy') " + sqldate+" "+ sqladmin + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        upcomingshareactions.Add(new CustomerTransferReportViewModel
                        {
                            agent_code = dataReader[0].ToString(),

                            name = dataReader[1].ToString(),
                            agent_group = dataReader[2].ToString(),
                            share = dataReader[3].ToString() + " Tons",
                            schedule_date = dataReader[4].ToString(),
                            Period = dataReader[5].ToString(),
                            nextshare = dataReader[6].ToString(),
                        });
                    }
                }
            }
            return upcomingshareactions;
        }

        public List<CustomerTransferReportViewModel> upcomingsharenonasign()
        {
            List<CustomerTransferReportViewModel> upcomingshareactions = new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
               // string query = "select a.agent_code , a.username , g.group_name,g.quantaty_tons , s.schedule_date, s.period from agent a inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id  where  s.period = 'Not Assign' and to_date(s.last_share_date,'dd/mm/yyyy')>= to_date(sysdate, 'dd/mm/yyyy') "; // and to_date(s.last_share_date,'dd/mm/yyyy')>= sysdate 
                string query = "select a.agent_code , a.username , g.group_name,g.quantaty_tons , s.schedule_date, s.period from agent a inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id  where  s.period = '-' and to_date(s.last_share_date,'dd/mm/yyyy')>= to_date(sysdate, 'dd/mm/yyyy') "; // and to_date(s.last_share_date,'dd/mm/yyyy')>= sysdate 


                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        upcomingshareactions.Add(new CustomerTransferReportViewModel
                        {
                            agent_code = dataReader[0].ToString(),

                            name = dataReader[1].ToString(),
                            agent_group = dataReader[2].ToString(),
                            share = dataReader[3].ToString(),
                            schedule_date = dataReader[4].ToString(),
                            Period = dataReader[5].ToString(),
                        });
                    }
                }
            }
            return upcomingshareactions;
        }

        public List<CustomerTransferReportViewModel> AddShare()
        {
            List<CustomerTransferReportViewModel> upcomingAddShare= new List<CustomerTransferReportViewModel>();

            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select id,name,agent_group,share_type,period,nextshare from temp"; 
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        upcomingAddShare.Add(new CustomerTransferReportViewModel
                        {
                            agent_code = dataReader[0].ToString(),

                            name = dataReader[1].ToString(),
                            agent_group = dataReader[2].ToString(),
                            share = dataReader[3].ToString() ,
                            Period = dataReader[4].ToString(),
                            nextshare = dataReader[5].ToString(),
                        });
                    }
                }
            }
            return upcomingAddShare;
        }
        public List<CustomerTransferReportViewModel> upcomingsharenonasign(string fromdate, string todate, string group)
        {
            List<CustomerTransferReportViewModel> upcomingshareactions = new List<CustomerTransferReportViewModel>();

            String query1;
            string sqladmin = "";
            string sqldate = "";
            string sqlagent = "";

            if (group != "All")
                sqladmin = " and g.group_name = '" + group + "' ";

            //if (agent_code != "All")
            //    sqlagent = " where at.agent_id = '" + agent_code + "' ";
            //// if (fromdate != "All" || fromdate != null || todate != "All" || todate != null)
            if (fromdate != "" || todate != "")
                sqldate = " and to_date(substr( s.last_share_date,0,9),'dd-mon-yy') >= to_date('" + fromdate + "','yyyy-mm-dd') and to_date(substr( s.last_share_date,0,9),'dd-mon-yy') <= to_date('" + todate + "','yyyy-mm-dd') ";


            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select a.agent_code , a.username , g.group_name,g.quantaty_tons , s.schedule_date, s.period ,s.last_share_date from agent a inner join agent_groups g on a.group_id = g.id left outer join schedule s on s.agent_group_id = g.id where s.period = '-'  and  to_date(s.last_share_date,'dd/mm/yyyy')>= to_date(sysdate, 'dd/mm/yyyy')  " + sqldate + " " + sqladmin + "";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        upcomingshareactions.Add(new CustomerTransferReportViewModel
                        {
                            agent_code = dataReader[0].ToString(),

                            name = dataReader[1].ToString(),
                            agent_group = dataReader[2].ToString(),
                            share = dataReader[3].ToString(),
                            schedule_date = dataReader[4].ToString(),
                            Period = dataReader[5].ToString(),
                        });
                    }
                }
            }
            return upcomingshareactions;
        }

        //-----------------------------------getTransactions---------------------
        /// <summary>
        /// Get top 5 Transactions
        /// </summary>
        /// <param name="user_id"></param>
        /// <returns></returns>
        public List<LatestTransactions> getTransactions(string user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select tran_id,tran_name,tran_status,tran_resp_result from trans_log where user_id =" + user_id + "and ROWNUM <= 5 order by rownum desc";
                string query =
                    "select * from ( select tran_id , tran_name,tran_status,tran_resp_result from trans_log where user_id = '" +
                    user_id + "' order by tran_id desc ) where rownum <= 5";


                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<LatestTransactions> list = new List<LatestTransactions>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        LatestTransactions obj = new LatestTransactions();

                        if (dataReader["tran_id"] != DBNull.Value)
                        {
                            //obj.AccountID = (int)dataReader["acc_id"];
                            obj.TranId = Convert.ToInt32(dataReader["tran_id"]);
                        }
                        if (dataReader["tran_name"] != DBNull.Value)
                        {
                            obj.TranName = (string)dataReader["tran_name"];
                        }
                        if (dataReader["tran_status"] != DBNull.Value)
                        {
                            obj.TranStatus = (string)dataReader["tran_status"];
                        }
                        if (dataReader["tran_resp_result"] != DBNull.Value)
                        {
                            obj.TranResult = (string)dataReader["tran_resp_result"];
                        }
                        list.Add(obj);
                    }

                    return list;

                }

            }

        }



        //-----------------------GET Transfer Count------------------------------------------------------
        //
        public String GetTransferCount(string user_id)
        {
            String count = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select count(*) from trans_log where    (tran_name = 'Own Transfer' or tran_name = 'To Bank Customer Transfer')";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["count(*)"] != DBNull.Value)
                        {
                            count = dataReader["count(*)"].ToString();
                        }

                    }
                }

                return count;

            }
        }

        public String GetFailedCount(string user_id)
        {
            String count = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select count(*) from trans_log where tran_status like '%Failed%' ";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["count(*)"] != DBNull.Value)
                        {
                            count = dataReader["count(*)"].ToString();
                        }

                    }
                }

                return count;

            }
        }
        public String GetSecussfullyCount(string user_id)
        {
            String count = "NULL";
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = " select count(*) from trans_log where tran_status like '%Secussfully%' ";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["count(*)"] != DBNull.Value)
                        {
                            count = dataReader["count(*)"].ToString();
                        }

                    }
                }

                return count;

            }
        }

        //-----------------------GET Accounts Count------------------------------------------------------
        //
        public String GetAccountsCount(string branchcode)
        {
            String count = "NULL", query;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (!branchcode.Equals("000"))
                {
                    query = " SELECT count(*) from user_acc_link where branch_code = " + branchcode;
                }
                else
                {
                    query = " SELECT count(*) from user_acc_link ";
                }
                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["count(*)"] != DBNull.Value)
                        {
                            count = dataReader["count(*)"].ToString();
                        }

                    }
                }

                return count;

            }
        }

        public String GetUsersCount(string branchcode)
        {
            String count = "NULL", query;
            using (OracleConnection con = new OracleConnection(conString))
            {
                if (!branchcode.Equals("000"))
                {
                    query = " SELECT count(*) from users where substr(def_acc,3,3)= " + branchcode;
                }
                else
                {
                    query = " SELECT count(*) from users ";
                }
                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();


                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {



                        if (dataReader["count(*)"] != DBNull.Value)
                        {
                            count = dataReader["count(*)"].ToString();
                        }

                    }
                }

                return count;

            }
        }

        public UserDetailsModel GetUserDetails(string IdOrName)
        {
            UserDetailsModel usermodel = new UserDetailsModel();
            using (OracleConnection con = new OracleConnection(conString))
            {
                string query = "select * from security_master where  user_log = '" + IdOrName + "' or user_name = '" + IdOrName + "' ";
                OracleCommand cmd = new OracleCommand(query, con);
                con.Open();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        usermodel.user_id = int.Parse(dataReader["user_id"].ToString());
                        usermodel.user_name = dataReader["user_name"].ToString();
                        usermodel.user_log = dataReader["user_log"].ToString();
                        //usermodel.user_pass = dataReader["user_pas"].ToString();
                        // usermodel.user_mobile = dataReader["user_mobile"].ToString();
                        usermodel.role_id = int.Parse(dataReader["roleid"].ToString());
                        //usermodel.user_address = dataReader["user_adrs"].ToString();
                        usermodel.user_status = dataReader["user_stat"].ToString();
                        //usermodel.defult_account = dataReader["def_acc"].ToString();
                        //usermodel.last_login = dataReader["last_login"].ToString();
                        //usermodel.last_login_ip = dataReader["last_log_ip"].ToString();
                        usermodel.user_department = dataReader["user_department"].ToString();
                        //usermodel.first_login = dataReader["first_login"].ToString();
                        //usermodel.category = int.Parse(dataReader["catogry"].ToString());
                        //usermodel.user_transfer = dataReader["user_transfer"].ToString();
                        //usermodel.role_id = int.Parse(dataReader["roleid"].ToString());
                        //usermodel.account = dataReader["account"].ToString();
                        //usermodel.active = dataReader["active"].ToString();
                        //usermodel.last_unssessful_login = dataReader["last_unsuccess_login"].ToString();
                        //usermodel.company_name = dataReader["company_name"].ToString();
                        //usermodel.user_custid = dataReader["user_custid"].ToString();
                        //usermodel.login_status = dataReader["login_status"].ToString();
                    }
                }
                return usermodel;
            }
        }


        //---------------------Get Transfers Only---------------------------------
        /// <summary>
        ///
        /// </summary>
        /// <param name="user_id"></param>
        /// <returns></returns>
        public List<AllTransfersViewModel> getMyTransfers(string user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select tran_id,tran_name,tran_status,tran_resp_result from trans_log where user_id =" + user_id + "and ROWNUM <= 5 order by rownum desc";
                //string query =
                //    "select * from ( select tran_id , tran_name,tran_status,tran_resp_result from trans_log where user_id = '" +
                //    user_id + "' order by tran_id desc ) where rownum <= 5";

                string query = "select tran_id, tran_name, tran_status, tran_resp_result from trans_log where  user_id =" + user_id +
                    " and (tran_name = 'Own Transfer' or tran_name = 'To Bank Customer Transfer') order by tran_id desc";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<AllTransfersViewModel> list = new List<AllTransfersViewModel>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        AllTransfersViewModel obj = new AllTransfersViewModel();

                        if (dataReader["tran_id"] != DBNull.Value)
                        {
                            //obj.AccountID = (int)dataReader["acc_id"];
                            obj.TranId = Convert.ToInt32(dataReader["tran_id"]);
                        }
                        if (dataReader["tran_name"] != DBNull.Value)
                        {
                            obj.TranName = (string)dataReader["tran_name"];
                        }
                        if (dataReader["tran_status"] != DBNull.Value)
                        {
                            obj.TranStatus = (string)dataReader["tran_status"];
                        }
                        if (dataReader["tran_resp_result"] != DBNull.Value)
                        {
                            obj.TranResult = (string)dataReader["tran_resp_result"];
                        }
                        list.Add(obj);
                    }

                    return list;

                }

            }

        }
        public List<CustomerAccounts> Custcounts(String bracode, String user_id)
        {
            OracleCommand cmd;
            OracleDataReader dr;

            String userid, username, useract, newuseract, newuseractcomplete;
            String query1, result;

            List<CustomerAccounts> customer = new List<CustomerAccounts>();

            if (!bracode.Equals("000"))
            {
                query1 = "select user_acc_link.user_id,user_name,b.branch_name||'-'||t.act_name||'-'||c.curr_name||'-'||SUBSTR(def_acc,14) def_acc,(select branch_name  from branchs where branch_code =SUBSTR(ACC_NO,3,3))||'-'||(select act_name  from act_types where act_type_code =SUBSTR(ACC_NO,6,5))||'-'||(select curr_name  from currency where  CURR_STS='1' and  CURR_CODE =SUBSTR(ACC_NO,11,3))||'-'||SUBSTR(ACC_NO,14) ,ACC_NO from users , user_acc_link ,branchs b ,act_types t , currency c    where     SUBSTR(def_acc,3,3)=b.branch_code and   SUBSTR(def_acc,6,5)=t.act_type_code and SUBSTR(def_acc,11,3)=c.CURR_CODE and   user_acc_link.user_id='" + user_id + "'and  and user_acc_link.user_id=users.user_id  and substr(def_acc,3,3)='" + bracode + "' order by user_id";
            }
            else
            {
                query1 = "select user_acc_link.user_id,user_name,b.branch_name||'-'||t.act_name||'-'||c.curr_name||'-'||SUBSTR(def_acc,14) def_acc,(select branch_name  from branchs where branch_code =SUBSTR(ACC_NO,3,3))||'-'||(select act_name  from act_types where act_type_code =SUBSTR(ACC_NO,6,5))||'-'||(select curr_name  from currency where  CURR_STS='1' and CURR_CODE =SUBSTR(ACC_NO,11,3))||'-'||SUBSTR(ACC_NO,14), ACC_NO from users , user_acc_link ,branchs b ,act_types t , currency c    where     SUBSTR(def_acc,3,3)=b.branch_code and   SUBSTR(def_acc,6,5)=t.act_type_code and SUBSTR(def_acc,11,3)=c.CURR_CODE and   user_acc_link.user_id='" + user_id + "'and   ACC_STATUS='A' and user_acc_link.user_id=users.user_id order by user_id";
            }

            using (OracleConnection con = new OracleConnection(conString))
            {
                cmd = new OracleCommand(query1, con);

                con.Open();

                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        userid = dr[0].ToString();
                        username = dr[1].ToString();
                        useract = dr[2].ToString();
                        newuseract = dr[3].ToString();
                        newuseractcomplete = dr[4].ToString();

                        customer.Add(new CustomerAccounts
                        {
                            USER_ID = userid,
                            USER_NAME = username,
                            DEF_ACC = useract,
                            ACC_NO = newuseract,
                            ACC_NO1 = newuseractcomplete
                        });
                    }
                }


            }


            return customer;
        }


        //---------------------Get All Transactions---------------------------------
        public List<AllTransfersViewModel> getAllTransactions(string user_id)
        {
            using (OracleConnection con = new OracleConnection(conString))
            {
                //string query = "select tran_id,tran_name,tran_status,tran_resp_result from trans_log where user_id =" + user_id + "and ROWNUM <= 5 order by rownum desc";
                //string query =
                //    "select * from ( select tran_id , tran_name,tran_status,tran_resp_result from trans_log where user_id = '" +
                //    user_id + "' order by tran_id desc ) where rownum <= 5";

                string query = "select tran_id, tran_name, tran_status, tran_resp_result from trans_log where  user_id =" + user_id +
                               "order by tran_id desc";

                OracleCommand cmd = new OracleCommand(query, con);

                con.Open();

                List<AllTransfersViewModel> list = new List<AllTransfersViewModel>();
                using (IDataReader dataReader = cmd.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        AllTransfersViewModel obj = new AllTransfersViewModel();

                        if (dataReader["tran_id"] != DBNull.Value)
                        {
                            //obj.AccountID = (int)dataReader["acc_id"];
                            obj.TranId = Convert.ToInt32(dataReader["tran_id"]);
                        }
                        if (dataReader["tran_name"] != DBNull.Value)
                        {
                            obj.TranName = (string)dataReader["tran_name"];
                        }
                        if (dataReader["tran_status"] != DBNull.Value)
                        {
                            obj.TranStatus = (string)dataReader["tran_status"];
                        }
                        if (dataReader["tran_resp_result"] != DBNull.Value)
                        {
                            obj.TranResult = (string)dataReader["tran_resp_result"];
                        }
                        list.Add(obj);
                    }

                    return list;

                }

            }

        }
    }//class
    public class Encryptor
    {

        public static string v;

        private static TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();

        private static char[] ekey = "jaaaoiuyndfghjytewsdaaaa".ToCharArray();

        private static byte[] Key
        {
            get
            {
                return Encoding.Default.GetBytes(ekey);
                // Return Encoding.Default.GetBytes(WindowsIdentity.GetCurrent.Name.PadRight(24, Chr(0)))
            }
        }

        public static byte[] Vector
        {
            get
            {
                return Encoding.Default.GetBytes("fjhksjf9iufjsoifhihfsgdsgsg");
            }
        }

        public static string Encrypt(string Text)
        {
            return Encryptor.Transform(Text, des.CreateEncryptor(Key, Vector));
        }

        public static string Decrypt(string encryptedText)
        {
            return Encryptor.Transform(encryptedText, des.CreateDecryptor(Key, Vector));
        }

        private static string Transform(string Text, ICryptoTransform CryptoTransform)
        {
            MemoryStream stream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(stream, CryptoTransform, CryptoStreamMode.Write);
            byte[] Input = Encoding.Default.GetBytes(Text);
            cryptoStream.Write(Input, 0, Input.Length);
            cryptoStream.FlushFinalBlock();
            return Encoding.Default.GetString(stream.ToArray());
        }
    }
}
