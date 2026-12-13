using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_Login_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";

        Basic_Common ref_Basic_Common=new Basic_Common();


        string str_Username = Request.Form["userForm_UserName"];
        string str_Password = Request.Form["userForm_Password"];
        string str_DeviceID = Request.Form["DeviceID"];
        string str_OnAt = Request.Form["txt_OnAt"];
        if (string.IsNullOrEmpty(str_DeviceID))
        {
            str_DeviceID = Request.Params["DeviceID"];
        }
        string str_LangID = Basic.f_getLangID_FromSymbol(Request.Form["LangSymbol"]).ToString();
        //bool bool_isKeepLoggedin = !string.IsNullOrEmpty(Request.Form["userForm_isKeepLoggedin"]) ? true : false;
        bool bool_isKeepLoggedin = true;

        object obj_UserID=ref_Basic_Common.f_Check_LogIn(str_Username, str_Password);

        if (obj_UserID != null)
        {
            ref_Basic_Common.f_LogIn(Convert.ToDouble(obj_UserID), bool_isKeepLoggedin);


            if (!String.IsNullOrEmpty(str_LangID))
            {
                ref_Basic.DBAcc.CommandExc(@"

                            UPDATE  [dbo].[Users]
                            SET     [Lang_ID] = " + Basic.secureInt(str_LangID) + @"
                            WHERE   [ID] = " + Basic.secureInt(obj_UserID) + @"

                                            ");
            }
            if (!String.IsNullOrEmpty(str_DeviceID))
            {
                ref_Basic.DBAcc.CommandExc(@"

                            UPDATE  [dbo].[Users_Devices]
                            SET     [User_ID] = " + Basic.secureInt(obj_UserID) + @"
                                    ,[isLogged] = 1
                            WHERE   [Device_ID] = " + Basic.secureInt(str_DeviceID) + @"

                                            ");
            }

            #region Set TimeCorrection
            string str_TimeCorrection = "NULL";
            if (!string.IsNullOrEmpty(str_OnAt))
            {
                if (DateTime.Now.AddHours(26) < Convert.ToDateTime(str_OnAt))
                {
                    str_TimeCorrection = "1560";
                }
                else if (DateTime.Now.AddHours(-26) > Convert.ToDateTime(str_OnAt))
                {
                    str_TimeCorrection = "-1560";
                }
                else
                {
                    str_TimeCorrection = (Convert.ToDateTime(str_OnAt).Subtract(DateTime.Now)).TotalMinutes.ToString();
                }
            }
            ref_Basic.DBAcc.CommandExc(@"

                UPDATE  [dbo].[Users]
                SET     [TimeCorrection] = " + str_TimeCorrection + @"
                WHERE   [ID] = " + Basic.secureInt(obj_UserID) + @"

                                            ");
            #endregion

            Exit_Success();
        }
        else
        {
            Exit_Failure();
        }
    }

    protected void Exit_Success()
    {
        Response.Redirect(Basic.f_URL_addParams(Request.Form["retLogin"], "loginStatus=1&isSync=1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
    protected void Exit_Failure()
    {
        Response.Redirect(Basic.f_URL_addParams(Request.Form["retLogin"], "loginStatus=-1&isSync=-1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
}