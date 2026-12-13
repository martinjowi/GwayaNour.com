using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_Register_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";




        string str_Name = !string.IsNullOrEmpty(Request.Form["userForm_Name"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Name"]) + "'" : "NULL";
        string str_Gender = !string.IsNullOrEmpty(Request.Form["userForm_Gender"]) ? Basic.secureInt(Request.Form["userForm_Gender"]) : "NULL";
        string str_Mobile = !string.IsNullOrEmpty(Request.Form["userForm_Mobile"]) ? Basic.secureInt(Basic.f_Mobile__ForDBuse(Request.Form["userForm_Mobile"])) : "NULL";
        string str_Email = !string.IsNullOrEmpty(Request.Form["userForm_Email"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Email"]) + "'" : "NULL";
        string str_Username = !string.IsNullOrEmpty(Request.Form["userForm_UserName"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Username"]) + "'" : "NULL";
        string str_Password = !string.IsNullOrEmpty(Request.Form["userForm_Password"]) ? "N'" + Basic.secureStr(Request.Form["userForm_Password"]) + "'" : "NULL";
        string str_MembershipType_ID = !string.IsNullOrEmpty(Request.Form["userForm_MembershipType_ID"]) ? Basic.secureInt(Request.Form["userForm_MembershipType_ID"]) : null;


        str_SQL += @"


            DECLARE @ID as bigint
            SET @ID=dbo.[int_NtoMin](   3
                                        ,(  SELECT  MAX([ID])
                                            FROM    [dbo].[Users]   )   )+1




            INSERT INTO [dbo].[Users]
                ([ID]
                ,[Name]
                ,[Gender]
                ,[Mobile]
                ,[Email]
                ,[Register_On]
                ,[Username]
                ,[Password]
                ,[isActive])
            VALUES
                (@ID
                ,"+str_Name+@"
                ,"+str_Gender+@"
                ,"+str_Mobile+@"
                ,"+str_Email+@"
                ,GETDATE()
                ,"+str_Username+@"
                ,"+str_Password+@"
                ,1)


                    ";


        str_SQL += @"

            SELECT  @ID

                    ";

        if (str_MembershipType_ID != null)
        {
            str_SQL += @"

            EXECUTE dbo.[sp_Memberships__Add]   @ID
                                                ,"+str_MembershipType_ID+ @"
                                                ,NULL
                                                ,NULL
                                                ,1

                    ";
        }

        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        #region Photo
        if (Request.Files["userForm_Photo"] != null
            && !string.IsNullOrEmpty(Request.Files["userForm_Photo"].FileName))
        {
            string str_Folder = Server.MapPath("~/Files/Users");
            str_Folder += "\\" + str_ID;
            if (!System.IO.Directory.Exists(str_Folder))
            {
                System.IO.Directory.CreateDirectory(str_Folder);
            }
            str_Folder += "\\Image";
            if (!System.IO.Directory.Exists(str_Folder))
            {
                System.IO.Directory.CreateDirectory(str_Folder);
            }
            Request.Files["userForm_Photo"].SaveAs(str_Folder + "\\_.png");
            str_SQL += @"

                        
                UPDATE  [dbo].[Users]
                SET     [hasPhoto]=1
                WHERE   [ID]=@ID

                                    ";
        }
        #endregion

        if(!string.IsNullOrEmpty(str_SQL))
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
            str_SQL="";
        }

        (new Basic_Common()).f_LogIn(Convert.ToDouble(str_ID), false);

        Response.Redirect(Request.Form["retURL"]);

    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}