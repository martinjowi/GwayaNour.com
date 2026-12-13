using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_updateInfo_Default : BASE_Ajax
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
        
        object obj_ID = ref_Basic_Common.f_loggedUser_ID();


        string str_Name = !string.IsNullOrEmpty(Request.Form["userForm_Name"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Name"]) + "'" : "NULL";
        string str_Gender = !string.IsNullOrEmpty(Request.Form["userForm_Gender"]) ? Basic.secureInt(Request.Form["userForm_Gender"]) : "NULL";
        string str_Mobile = !string.IsNullOrEmpty(Request.Form["userForm_Mobile"]) ? Basic.secureInt(Basic.f_Mobile__ForDBuse(Request.Form["userForm_Mobile"])) : "NULL";
        string str_Email = !string.IsNullOrEmpty(Request.Form["userForm_Email"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Email"]) + "'" : "NULL";
        string str_MembershipType_ID = !string.IsNullOrEmpty(Request.Form["userForm_MembershipType_ID"]) ? Basic.secureInt(Request.Form["userForm_MembershipType_ID"]) : null;


        str_SQL += @"


            DECLARE @ID as bigint
            SET @ID="+Basic.secureInt(obj_ID)+ @"





            DELETE 
            FROM    [dbo].[Users_Updates] 
            WHERE   [ID]=@ID



            INSERT INTO [dbo].[Users_Updates]
                ([ID]
                ,[Name]
                ,[Gender]
                ,[Mobile]
                ,[Email])
            VALUES
                (@ID
                ," + str_Name + @"
                ," + str_Gender + @"
                ," + str_Mobile + @"
                ," + str_Email + @")



            DECLARE @User_Memberships_TypeID_curr bigint
            SET @User_Memberships_TypeID_curr = dbo.[f_User_Memberships_TypeID](@ID)

            DECLARE @User_Memberships_TypeID_new bigint
            SET @User_Memberships_TypeID_new = " + Basic.secureInt(Request.Form["userForm_MembershipTypeID"]) + @"

            IF  (
                    (   @User_Memberships_TypeID_curr is NULL and @User_Memberships_TypeID_new is not NULL  ) or 
                    (   @User_Memberships_TypeID_curr is not NULL and @User_Memberships_TypeID_new is NULL  ) or 
                    (   @User_Memberships_TypeID_curr <> @User_Memberships_TypeID_new   ) 
                )
            BEGIN

                EXECUTE dbo.[sp_Memberships__Add]   @ID
                                                    ,@User_Memberships_TypeID_new
                                                    ,NULL
                                                    ,NULL
                                                    ,0

            END

                    ";
        
        #region Photo
        if (Request.Files["userForm_Photo"] != null
            && !string.IsNullOrEmpty(Request.Files["userForm_Photo"].FileName))
        {
            string str_Folder = Server.MapPath("~/Files/Users");
            str_Folder += "\\" + obj_ID.ToString();
            if (!System.IO.Directory.Exists(str_Folder))
            {
                System.IO.Directory.CreateDirectory(str_Folder);
            }
            str_Folder += "\\Image";
            if (!System.IO.Directory.Exists(str_Folder))
            {
                System.IO.Directory.CreateDirectory(str_Folder);
            }
            Request.Files["userForm_Photo"].SaveAs(str_Folder + "\\__.png");
            str_SQL += @"

                        
                UPDATE  [dbo].[Users_Updates]
                SET     [hasPhoto]=1
                WHERE   [ID]=@ID

                                    ";
        }
        #endregion

        ref_Basic.DBAcc.CommandExc(str_SQL);

        Exit_Success();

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