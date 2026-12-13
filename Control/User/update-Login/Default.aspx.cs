using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_updateLogin_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic_Common ref_Basic_Common = new Basic_Common();

        //xxxxxxxxxxxxxxxx
        if (!ref_Basic_Common.f_isLoggedIn(false))
        {
            ref_Basic_Common.f_goto_Login();
            return;
        }
        //xxxxxxxxxxxxxxxx


        string str_SQL = "";




        string str_Username = Request.Form["userForm_UserName"];
        string str_Password = Request.Form["userForm_Password"];
        string str_NewUserName = !string.IsNullOrEmpty(Request.Form["userForm_NewUserName"]) ? "N'" + Basic.secureStr(Request.Form["userForm_NewUserName"]) + "'" : "NULL";
        string str_NewPassword = !string.IsNullOrEmpty(Request.Form["userForm_NewPassword"]) ? "N'" + Basic.secureStr(Request.Form["userForm_NewPassword"]) + "'" : "NULL";



        //xxxxxxxxxxxxxxxxx
        object obj_UserID = ref_Basic_Common.f_Check_LogIn(str_Username, str_Password);
        if (obj_UserID == null)
        {
            Response.Redirect(Basic.f_URL_addParam(Request.Form["retURL"], "updateLoginStatus", "-11"));
            return;
        }
        //xxxxxxxxxxxxxxxxx



        str_SQL += @"


            DECLARE @ID as bigint
            SET @ID=" + Basic.secureInt(obj_UserID) + @"


            UPDATE  [dbo].[Users]
            SET     [Username] = " + str_NewUserName + @"
                    ,[Password] = " + str_NewPassword + @"
            WHERE   [ID] = @ID

                    ";

        ref_Basic.DBAcc.CommandExc(str_SQL);

        Response.Redirect(Basic.f_URL_addParam(Request.Form["retURL"], "updateLoginStatus", "1"));

    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}