using SFBCPanel.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace SFBCPanel.Repository
{
    //public class MenuData
    //{
    //    public static IList<Menu> GetMenus(string usernumber, string rolenumber)
    //    {
    //        /* using ado.net code */
    //        using (OracleConnection con = new OracleConnection())
    //        {
    //            List<Menu> menuList = new List<Menu>();
    //            OracleCommand cmd = new OracleCommand("usp_GetMenuData2", con);
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add("usernumber", usernumber);
    //            cmd.Parameters.Add("rolenumber", rolenumber);
    //            cmd.Parameters.Add("menucur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

    //            // con.Open();
    //            // IDataReader sdr = cmd.ExecuteReader();
    //            //while (usernumber != null)
    //            //{
    //            //    Menu menu = new Menu();
    //            //    menu.MID = 2;
    //            //    menu.MenuName = "Register NewCustomer".ToString();
    //            //    menu.MenuURL = "CustomerRegistration/Registration".ToString();
    //            //    menu.MenuIMG = "".ToString();
    //            //    menu.MenuParentID = 1;
    //            //    menu.subMenuParentID = 0;
    //            //    menuList.Add(menu);
    //            //}
    //            //if (usernumber == "3")
    //            //{
    //            Menu menu = new Menu();
    //            if (usernumber == "3")
    //            {
    //                // Menu menu = new Menu();


    //                //for (int i = 1; i<100; i++)
    //                //{

    //                //    if(i == 1)
    //                //    {
    //                //menu.MID = 1;
    //                //menu.MenuName = "Register NewCustomer".ToString();
    //                //menu.MenuURL = "CustomerRegistration/Registration".ToString();
    //                //menu.MenuIMG = "~".ToString();
    //                //menu.MenuParentID = 0;
    //                //menu.subMenuParentID = 0;
    //                //menuList.Add(menu);

    //                //    }
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 1,
    //                    MenuName = "Customer Management".ToString(),
    //                    MenuURL = "#".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 0,
    //                    subMenuParentID = 0,
    //                    //menuList.Add(menu);

    //                }
    //                );
    //                //menuList.Add(new Menu()
    //                //{
    //                //    MID = 2,
    //                //    MenuName = "Register NewCustomer".ToString(),
    //                //    MenuURL = "CustomerRegistration/Registration".ToString(),
    //                //    MenuIMG = "~".ToString(),
    //                //    MenuParentID = 1,
    //                //    subMenuParentID = 0
    //                //    // menuList.Add(menu);
    //                //}
    //                //);


    //                //menuList.Add(new Menu()
    //                //{
    //                //    MID = 3,
    //                //    MenuName = "Registration".ToString(),
    //                //    MenuURL = "#".ToString(),
    //                //    MenuIMG = "~".ToString(),
    //                //    MenuParentID = 0,
    //                //    subMenuParentID = 0
    //                //    //menuList.Add(menu);

    //                //}
    //                //   );


    //                menuList.Add(new Menu()
    //                {
    //                    MID = 4,
    //                    MenuName = "Create Agent".ToString(),
    //                    MenuURL = "CustomerRegistration/CreateAgent".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 1,
    //                    subMenuParentID = 0,
    //                    //menuList.Add(menu)

    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 5,
    //                    MenuName = "Agent Group".ToString(),
    //                    MenuURL = "CustomerRegistration/AgentGroup".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 1,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);

    //                }
    //                );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 6,
    //                    MenuName = "Share Types".ToString(),
    //                    MenuURL = "CustomerRegistration/ShareType".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 1,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);

    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 7,
    //                    MenuName = "Agent Checker".ToString(),
    //                    MenuURL = "CustomerAuthorization/CustomerAuthorization".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 1,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //              );
                
                    
    //                //menuList.Add(new Menu()
    //                //{
    //                //    MID = 12,
    //                //    MenuName = "Delete Customer".ToString(),
    //                //    MenuURL = "DeleteCustomer/DeleteCustomer".ToString(),
    //                //    MenuIMG = "~".ToString(),
    //                //    MenuParentID = 1,
    //                //    subMenuParentID = 0
    //                //    // menuList.Add(menu);
    //                //}
    //                //);
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 13,
    //                    MenuName = "Agent Status".ToString(),
    //                    MenuURL = "#".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 0,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 14,
    //                    MenuName = "Agent Password".ToString(),
    //                    MenuURL = "getpassword/GetPassword".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 13,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //              );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 15,
    //                    MenuName = "Reset Agent Password".ToString(),
    //                    MenuURL = "resetCustomer/ResetCust".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 13,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 16,
    //                    MenuName = "Active Agent".ToString(),
    //                    MenuURL = "ActiveAccount/ActiveCustomer".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 13,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 17,
    //                    MenuName = "DeActive Agent".ToString(),
    //                    MenuURL = "DeActiveAccount/DeActiveCustomer".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 13,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //              );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 18,
    //                    MenuName = "Users".ToString(),
    //                    MenuURL = "#".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 0,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);

    //                }
    //                );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 19,
    //                    MenuName = "Users Management".ToString(),
    //                    MenuURL = "User/Users".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 18,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //                );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 20,
    //                    MenuName = "Change Password".ToString(),
    //                    MenuURL = "Changepass/ChangePass".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 18,
    //                    subMenuParentID = 0,
    //                    // menuList.Add(menu);

    //                }
    //               );
               
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 22,
    //                    MenuName = "Profiles Management".ToString(),
    //                    MenuURL = "CPanelProfileManagement/ProfileManagement".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 18,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //                );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 23,
    //                    MenuName = "Users Details".ToString(),
    //                    MenuURL = "Usersmangement/UsersDetails".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 18,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //                );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 24,
    //                    MenuName = "Users Actions Log".ToString(),
    //                    MenuURL = "ActionsLog/ActionsLog".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 18,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //                );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 25,
    //                    MenuName = "Management".ToString(),
    //                    MenuURL = "#".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 0,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //               );
    //                menuList.Add(new Menu()
    //                {
    //                    MID = 26,
    //                    MenuName = "Customer Profiles".ToString(),
    //                    MenuURL = "Profile/ProfileManagement".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //               );
    //               // menuList.Add(new Menu()
    //               // {
    //               //     MID = 27,
    //               //     MenuName = "Branch Authorization".ToString(),
    //               //     MenuURL = "Branchs/Authorize".ToString(),
    //               //     MenuIMG = "~".ToString(),
    //               //     MenuParentID = 25,
    //               //     subMenuParentID = 0
    //               //     //menuList.Add(menu);

    //               // }
    //               //);
                 

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 31,
    //                    MenuName = "Department Management".ToString(),
    //                    MenuURL = "Branchs/Branchs".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    //menuList.Add(menu);

    //                }
    //               );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 8,
    //                    MenuName = "Card Authorization".ToString(),
    //                    MenuURL = "CustomerReport/CardAuthouization".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //          );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 9,
    //                    MenuName = "Up Coming Shares".ToString(),
    //                    MenuURL = "CustomerReport/UpcomingShares".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 10,
    //                    MenuName = "Up Coming Share Drivers".ToString(),
    //                    MenuURL = "CustomerReport/UpcomingShareDrivers".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //                );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 32,
    //                    MenuName = "Transactions Report".ToString(),
    //                    MenuURL = "CustomerReport/TransactionReport".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //                );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 33,
    //                    MenuName = "Gate Operator".ToString(),
    //                    MenuURL = "CustomerReport/Gateoperator".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );

    //                menuList.Add(new Menu()
    //                {
    //                    MID = 34,
    //                    MenuName = "Packing Operator".ToString(),
    //                    MenuURL = "CustomerReport/backoperate".ToString(),
    //                    MenuIMG = "~".ToString(),
    //                    MenuParentID = 25,
    //                    subMenuParentID = 0
    //                    // menuList.Add(menu);
    //                }
    //               );





    //                // return menuList;
    //            }


    //            return menuList;
    //        }
    //    }
    //}

    public class MenuData
    {
        public static IList<Menu> GetMenus(string usernumber, string rolenumber)
        {
            /* using ado.net code */
            using (OracleConnection con = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {

                List<Menu> menuList = new List<Menu>();
                OracleCommand cmd = new OracleCommand("usp_GetMenuData2", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("usernumber", usernumber);
                cmd.Parameters.Add("rolenumber", rolenumber);
                cmd.Parameters.Add("menucur", OracleType.Cursor).Direction = System.Data.ParameterDirection.Output;

                con.Open();
                IDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    Menu menu = new Menu();
                    menu.MID = Convert.ToInt32(sdr["MID"].ToString());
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
    }
}