using System;
using System.IO;
using System.Globalization;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_Info_Default : BASE_Ajax
{
    protected Basic_Common ref_Basic_Common = new Basic_Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";




        string str_MembershipTypeID = !string.IsNullOrEmpty(Request.Form["MembershipTypeID"]) ? Basic.secureInt(Request.Form["MembershipTypeID"]) : "NULL";
        string str_Name = !string.IsNullOrEmpty(Request.Form["userForm_Name"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Name"]) + "'" : "NULL";
        string str_Birthdate = "NULL";
        string birthdateInput = Request.Form["userForm_Birthdate"];

        if (!string.IsNullOrWhiteSpace(birthdateInput))
        {
            DateTime birthdate;

            if (!DateTime.TryParseExact(
                birthdateInput.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out birthdate))
            {
                Exit_Info_Fail(-1);
                return;
            }

            str_Birthdate = "CONVERT(datetime, '" +
                            birthdate.ToString("yyyyMMdd") +
                            "', 112)";
        }
        string str_Gender = !string.IsNullOrEmpty(Request.Form["userForm_Gender"]) ? Basic.secureInt(Request.Form["userForm_Gender"]) : "NULL";
        string str_Address = !string.IsNullOrEmpty(Request.Form["userForm_Address"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Address"]) + "'" : "NULL";
        string str_Mobile = !string.IsNullOrEmpty(Request.Form["userForm_Mobile"]) ? Basic.secureInt(Basic.f_Mobile__ForDBuse(Basic.string_numARtoEN(Request.Form["userForm_Mobile"]))) : "NULL";
        string str_Username = !string.IsNullOrEmpty(Request.Form["userForm_Mobile"]) ? "N'" + Basic.secureStr(Basic.string_numARtoEN(Request.Form["userForm_Mobile"])) + "'" : "NULL";
        string str_Password = !string.IsNullOrEmpty(Request.Form["userForm_Password"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Password"]) + "'" : "NULL";
        string str_OnAt = Request.Form["txt_OnAt"];

        string str_DeviceID = Request.Form["DeviceID"];
        if (string.IsNullOrEmpty(str_DeviceID))
        {
            str_DeviceID = Request.Params["DeviceID"];
        }
        string str_LangID = Basic.f_getLangID_FromSymbol(Request.Form["LangSymbol"]).ToString();

        #region Check on mobile existance
        if (!Basic.f_DS_isEmpty(ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [ID]
                FROM    [dbo].[Users]
                WHERE   [Mobile]=" + str_Mobile
                            + (ref_Basic_Common.f_isLoggedIn(false) ? @" and 
                        [ID]<>" + ref_Basic_Common.f_loggedUser_ID() : "") + @"

                                                            ")))
        {
            Exit_Info_Fail(-2);
        }
        #endregion

        str_SQL += @"

            DECLARE @ID as bigint


                    ";

        if (ref_Basic_Common.f_isLoggedIn(true))
        {
            str_SQL += @"

            SET @ID="+Basic.secureInt(ref_Basic_Common.f_loggedUser_ID())+@"

                ";
        }
        else
        {
            str_SQL += @"

                SET @ID = dbo.[int_NtoMin](
                    3,
                    (SELECT MAX([ID]) FROM [dbo].[Users])
                ) + 1

                INSERT INTO [dbo].[Users]
                    ([ID], [Register_On], [Username], [Mobile], [isActive])
                VALUES
                    (@ID, GETDATE(), " + str_Username + @", " + str_Mobile + @", 1)

                INSERT INTO [dbo].[Memberships]
                    ([ID], [User_ID], [Type_ID], [From_On], [To_On], [isActive])
                VALUES
                    (
                        dbo.[int_NtoMin](3, (SELECT MAX([ID]) FROM [dbo].[Memberships])) + 1,
                        @ID,
                        " + str_MembershipTypeID + @",
                        dbo.[Date_NtoMin](NULL),
                        dbo.[Date_NtoMax](NULL),
                        1
                    )

            ";
        }

        str_SQL+= @"

            UPDATE  [dbo].[Users]
            SET     [Name] = "+str_Name+@"
                    ,[Gender] = "+str_Gender+@"
                    ,[Birthdate] = "+str_Birthdate+@"
                    ,[Mobile] = "+str_Mobile+@"
                    ,[Address] = "+str_Address+@"
                    ,[Username] = "+str_Username+@"
                    ,[Password] = "+str_Password+@"
            WHERE   [ID]=@ID

                    ";


        str_SQL += @"

            SELECT  @ID

                    ";

        string str_ID=null;

       try
        {
            str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        }
        catch (Exception ex)
        {
            string logPath = Server.MapPath("~/App_Data/UserInfo-debug.log");

            File.AppendAllText(
                logPath,
                "\r\n========== " + DateTime.Now + " ==========\r\n" +
                "Exception:\r\n" + ex.ToString() +
                "\r\nGenerated SQL:\r\n" + str_SQL +
                "\r\n==========================================\r\n"
            );

            Exit_Info_Fail(null);
            return;
        }

        str_SQL = "";
                

        if(!string.IsNullOrEmpty(str_SQL))
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
            str_SQL="";
        }


        if (!String.IsNullOrEmpty(str_LangID))
        {
            ref_Basic.DBAcc.CommandExc(@"

                            UPDATE  [dbo].[Users]
                            SET     [Lang_ID] = " + Basic.secureInt(str_LangID) + @"
                            WHERE   [ID] = " + Basic.secureInt(str_ID) + @"

                                            ");
        }
        if (!String.IsNullOrEmpty(str_DeviceID))
        {
            ref_Basic.DBAcc.CommandExc(@"

                            UPDATE  [dbo].[Users_Devices]
                            SET     [User_ID] = " + Basic.secureInt(str_ID) + @"
                                    ,[isLogged] = 1
                            WHERE   [Device_ID] = " + Basic.secureInt(str_DeviceID) + @"

                                            ");
        }


        ///////////////////////////////////////////////////




        if (ref_Basic_Common.f_isLoggedIn(true))
        {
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
                WHERE   [ID] = " + Basic.secureInt(str_ID) + @"

                                            ");
            #endregion

            Exit_Info_Success();
        }
        else
        {
            ref_Basic_Common.f_LogIn(Convert.ToDouble(str_ID), true);
            Exit_Login();
        }


    }


    protected void Exit_Login()
    {
        Response.Redirect(Basic.f_URL_addParams(Request.Form["retURL"], "isSync=1"));
    }
    protected void Exit_Info_Success()
    {
        Response.Redirect(Basic.f_URL_addParams(Request.Form["retLogin"], "infoStatus=1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
    protected void Exit_Info_Fail(object _StatusCode)
    {
        Response.Redirect(Basic.f_URL_addParams(Request.Form["retLogin"], "infoStatus=" + (!Basic.isNULL(_StatusCode) ? _StatusCode.ToString() : "-1") + "&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
}