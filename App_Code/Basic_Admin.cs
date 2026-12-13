using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class Basic_Admin
{
    Basic ref_Basic;
    public object config_Admin_ID;
    public string config_Admin_Name = "";
    public string config_Admin_OrganizationID = null;
    public int config_Admin_Level = -1;
    public double config_Admin_TimeCorrection = 0;
    public bool[] config_Admin_Privileges = new bool[50];
    public bool[] config_Admin_Categories;

    public bool bool_isLogged;

    public Basic_Admin(Basic _refBasic)
    {
        ref_Basic = _refBasic;
        DataSet DS;
        HttpRequest Request = HttpContext.Current.Request;
        
        bool_isLogged = f_isLoggedIn();

        if (bool_isLogged)
        {
            config_Admin_ID = Convert.ToDouble(Basic.f_Cookie_Get("Admin_ID", null));
            config_Admin_TimeCorrection = Basic.f_Cookie_Exists("Admin_TimeCorrection") ? 
                                            Convert.ToDouble(Basic.f_Cookie_Get("Admin_TimeCorrection",null)) 
                                            : 
                                            0;

            if (Basic.f_Cookie_Exists("Admin_Name"))
                config_Admin_Name = Basic.f_Cookie_Get("Admin_Name","").ToString();

            #region Form Admins-Rels
            //if (Basic.f_Cookie_Exists("Admin_Permissions"))
            //{
                DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [Privilege_ID]
                FROM    [dbo].[Admins-Privileges]
                WHERE   [Admin_ID]=" + Basic.secureInt(config_Admin_ID) + @"

                SELECT  [Category_ID]
                FROM    [dbo].[Admins-Categories]
                WHERE   [Category_ID]<0 and 
                        [Admin_ID]=" + Basic.secureInt(config_Admin_ID) + @"

                SELECT  MIN([Category_ID])
                FROM    [dbo].[Admins-Categories]
                WHERE   [Category_ID]<0 and 
                        [Admin_ID]=" + Basic.secureInt(config_Admin_ID) + @"

                                        ");

                foreach (DataRow DR in DS.Tables[0].Rows)
                {
                    config_Admin_Privileges[Convert.ToInt32(DR[0])] = true;
                }
                HttpContext.Current.Session["config_AdminsPrivileges"] = config_Admin_Privileges;

                if (!Basic.f_DS_isEmpty(DS, 1))
                {
                    config_Admin_Categories = new Boolean[(Convert.ToInt32(DS.Tables[2].Rows[0][0]) >= 0 ? Convert.ToInt32("11" + DS.Tables[2].Rows[0][0].ToString()) : Convert.ToInt32(DS.Tables[2].Rows[0][0]) * -1) + 1];
                    foreach (DataRow DR in DS.Tables[1].Rows)
                    {
                        config_Admin_Categories[Convert.ToInt32(DR[0]) >= 0 ? Convert.ToInt32("11" + DR[0].ToString()) : Convert.ToInt32(DR[0]) * -1] = true;
                    }
                    HttpContext.Current.Session["config_AdminsCategories"] = config_Admin_Categories;
                }
            //}
            #endregion
        }
    }


    public Boolean f_isLoggedIn()
    {
        bool bool_isLogged = false;
        DataSet DS;

        if (!Basic.f_Cookie_Exists("Admin_ID"))
        {
            bool_isLogged = false;
        }
        else
        {
            bool_isLogged = true;
        }

        if (bool_isLogged &&
            config_Admin_ID != null &&
            config_Admin_Level != -1)
        {

            if (ref_Basic == null)
            {
                ref_Basic = new Basic();
            }

            #region Check isActive
            DS = ref_Basic.DBAcc.DataSetSel(@"  

                                            SELECT  top 1 [ID]
                                            FROM    [dbo].[Admins]
                                            WHERE   [ID]=" + config_Admin_ID.ToString() + @" and 
                                                    [Level]=" + config_Admin_Level.ToString() + @" and       
                                                    [isActive]=1

                                        ");
            if (Basic.f_DS_isEmpty(DS))
            {
                f_LogOut();
                bool_isLogged = false;
            }
            #endregion
        }

        return bool_isLogged;
        /*
        if (Session["Admin_ID"] == null || Session["Admin_ID"].ToString().Trim() == "")  //Admin logged in
        {
            return false;
        }
        else
        {
            return true;
        }
        return false;
        */
    }
    public static object f_Logged_ID()
    {
        return Basic.f_Cookie_Get("Admin_ID", null);
    }
    public static void f_LogOut()
    {
        HttpRequest Request = HttpContext.Current.Request;
        HttpResponse Response = HttpContext.Current.Response;

        HttpCookie Cookie;

        Basic.f_Cookie_Delete("Admin_ID");
        Basic.f_Cookie_Delete("Admin_Name");
        Basic.f_Cookie_Delete("Admin_Level");
        Basic.f_Cookie_Delete("Admin_Privileges");
        Basic.f_Cookie_Delete("Admin_OrganizationID");
    }
    public Boolean f_hasPrivilege(object _PrivilegeID, bool _fromServer)
    {
        return config_Admin_Privileges[(int)_PrivilegeID];
        //XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX

        bool bool_retVal = false;
        DataSet DS;
        object obj_Privileges;

        //-------------
        obj_Privileges = Basic.f_Session_Val("Admin_Privileges");
        if (obj_Privileges == null)
        {
            obj_Privileges = Basic.f_Cookie_Get("Admin_Privileges", null);
        }
        if (obj_Privileges == null)
            bool_retVal = false;
        else
        {
            if (Convert.ToString("," + obj_Privileges.ToString() + ",").IndexOf("," + _PrivilegeID.ToString() + ",") >= 0)
            {
                bool_retVal = true;
            }
            else
            {
                bool_retVal = false;
            }
        }
        //-------------


        return bool_retVal;
    }
    public Boolean f_hasOrganization(object _OrganizationID, bool _fromServer)
    {
        bool bool_retVal = false;
        DataSet DS;
        object obj_Organizations;

        //-------------
        obj_Organizations = Basic.f_Session_Val("Admin_Organizations");
        if (obj_Organizations == null)
        {
            obj_Organizations = Basic.f_Cookie_Get("Admin_Organizations", null);
        }
        if (obj_Organizations == null)
            bool_retVal = false;
        else
        {
            if (Convert.ToString("," + obj_Organizations.ToString() + ",").IndexOf("," + _OrganizationID.ToString() + ",") >= 0)
            {
                bool_retVal = true;
            }
            else
            {
                bool_retVal = false;
            }
        }
        //-------------


        return bool_retVal;
    }
}
