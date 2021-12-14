
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.ModelBinding;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ModelState = System.Web.Mvc.ModelState;

namespace SFBCPanel.Context
{

    public class Connecttocore
    {
        //Base Url
        public static string BASE_URL = "";
        public static string configip = null, configport = null, configpath = null;

        public static void getconfig()
        {
            try
            {

               using (StreamReader sr = new StreamReader("C:\\Users\\Administrator\\Desktop\\fcbcpanel\\SFBCPanel\\Configuration\\FCBconfiguration.txt"))
                //using (StreamReader sr = new StreamReader("C:\\inetpub\\wwwroot\\CPanel\\Configuration\\FCBconfiguration.txt"))
                //using (StreamReader sr = new StreamReader("E:\\AZ\\FCB\\FCBCPanel\\SFBCPanel\\Configuration\\FCBconfiguration.txt"))
                //using (StreamReader sr = new StreamReader("E:\\Dev-Apps\\fcbcpanel\\SFBCPanel\\Configuration\\FCBconfiguration.txt"))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        configip = line;
                        configport = sr.ReadLine();
                        configpath = sr.ReadLine();
                        BASE_URL = configip + ":" + configport + "/" + configpath;
                    }
                }
            }
            catch (Exception e)
            {
                String s = e.Message;
            }
        }

        public string sendotp(string userid, string sms, string phonenumber)
        {
            getconfig();

            Uri requestUri = new Uri(BASE_URL + "/SendSMS");

            dynamic dynamicJson = new ExpandoObject();
            dynamicJson.Authentication = "Card";
            dynamicJson.Channel = "InternetBanking";
            dynamicJson.userid = userid;//"130042010593883".ToString();
            dynamicJson.SMS = sms;//"10";
            dynamicJson.PhoneNumber = phonenumber;//"10";
            dynamicJson.flag = "Internetbanking";//"10";
            dynamicJson.lang = 1;
            dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            using (var objClient = new HttpClient())
            {
                try
                {

                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;
                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return responJsonText;
            }
        }

        public string sendpredefinedsms(string userid, string account, string messagecode, string phonenumber)
        {
            getconfig();

            Uri requestUri = new Uri(BASE_URL + "/PredefinedSMS");

            dynamic dynamicJson = new ExpandoObject();
            dynamicJson.Authentication = "Card";
            dynamicJson.Channel = "InternetBanking";
            dynamicJson.userid = userid;//"130042010593883".ToString();
            dynamicJson.Account = account;
            dynamicJson.Code = messagecode;
            dynamicJson.PhoneNumber = phonenumber;//"10";
            dynamicJson.flag = "Internetbanking";//"10";
            dynamicJson.lang = 1;
            dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            using (var objClient = new HttpClient())
            {
                try
                {

                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;
                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return responJsonText;
            }
        }



        public static string GetCustinfo(string account)
        {
            getconfig();
            //Uri requestUri = new Uri(BASE_URL + "/GetCustInfoByID");
           // Uri requestUri = new Uri(BASE_URL + "/GetCustinfo");
            Uri requestUri = new Uri(BASE_URL + "/getCustomerInfo");
            dynamic dynamicJson = new ExpandoObject();

            //dynamicJson.CustID = cif;//"1300420105s93883".ToString();
            dynamicJson.account = account;
            //dynamicJson.Authentication = "Card";
            //dynamicJson.ChannelID = "InternetBanking";
            dynamicJson.lang = "1";
            //dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            //responJsonText = "{  \"customerAddress\": \"\",  \"customerBranch\": \"031\", \"customerAccountType\": \"01011\",  \"blockedAmount\": \"0\",  \"customerName\": \"صلاح الدين محمد الحسن محمد\",  \"responseCode\": 200, \"customerStatus\": \"\",\"isDebitable\": \"True\",  \"isCreditable\": \"True\",\"iBAN\": \"SD6822001000010173\",\"customerBalance\": \":2.48\",\"responseMessage\": \"Customer information retrived successfully\",\"customerMobile\": \"249123821315\"}";
            using (var objClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;

                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error";
                }

                return responJsonText;
           }
        }

        public static string getCustomerInfo(string customerAccount)
        {
            getconfig();
            //Uri requestUri = new Uri(BASE_URL + "/GetCustInfoByID");
            Uri requestUri = new Uri(BASE_URL + "/getCustomerInfo");

            dynamic dynamicJson = new ExpandoObject();
            dynamicJson.account = customerAccount;
            dynamicJson.lang = "1";
            string json = json = JsonConvert.SerializeObject(dynamicJson);

            var responJsonText = "";

            using (var objClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respon = objClient.PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;
                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error " + e.Message;
                }
                return responJsonText;
            }

        }

        public static string getSDECBalance()
        {
            getconfig();
            BASE_URL = "http://192.168.40.20:8080/IBMiddleware/webresources/IBWebservices";

            Uri requestUri = new Uri(BASE_URL + "/getSDECBalance");

            var responJsonText = "";

            using (var objClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respon = objClient.GetAsync(requestUri).Result;
                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error " + e.Message;
                }
                return responJsonText;
            }
        }

        public static string GetHeartBeat()
        {
            getconfig();
            Uri requestUri = new Uri(BASE_URL + "/HeartBeat");
            dynamic dynamicJson = new ExpandoObject();

            //dynamicJson.Authentication = "Card";
            //dynamicJson.ChannelID = "InternetBanking";
            //dynamicJson.lang = "1";
            //dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            using (var objClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;

                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error";
                }

                return responJsonText;

            }

        }

        public static string GetCustinfobycif(string cif)
        {
            getconfig();
            Uri requestUri = new Uri(BASE_URL + "/GetCustInfoByID");
            dynamic dynamicJson = new ExpandoObject();

            dynamicJson.CustID = cif;//"130042010593883".ToString();
            dynamicJson.Authentication = "Card";
            dynamicJson.Channel = "InternetBanking";
            dynamicJson.lang = "1";
            dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            using (var objClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;

                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error";
                }

                return responJsonText;

            }

        }

        public static string GetCustaccounts(string accountNo)
        {
            getconfig();
            Uri requestUri = new Uri(BASE_URL + "/GetCustinfoByID");

            dynamic dynamicJson = new ExpandoObject();
            dynamicJson.account = accountNo;//"130042010593883".ToString();
            dynamicJson.Authentication = "Card";
            dynamicJson.Channel = "InternetBanking";
            dynamicJson.lang = "1";
            dynamicJson.uuid = Guid.NewGuid();

            string json = "";
            json = JsonConvert.SerializeObject(dynamicJson);
            var responJsonText = "";
            JObject JResp = new JObject();

            using (var objClient = new HttpClient())
            {
                try
                {

                    HttpResponseMessage respon = objClient
                        .PostAsync(requestUri, new StringContent(json, Encoding.UTF8, "application/json")).Result;

                    if (respon.IsSuccessStatusCode)
                    {
                        responJsonText = respon.Content.ReadAsStringAsync().Result;
                    }
                }
                catch (Exception e)
                {
                    responJsonText = "Error";
                }

                return responJsonText;

            }

        }

    }
}