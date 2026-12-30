using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class CP_Register_Default : BASE_AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string str_Name = !string.IsNullOrEmpty(txt_Name.Text) ? "N'" + Basic.secureStr(txt_Name.Text) + "'" : "NULL";
        string str_Admin_UserName = "N'" + Basic.secureStr(txt_Admin_UserName.Text) + "'";
        string str_Admin_Password = "N'" + Basic.secureStr(txt_Admin_Password.Text) + "'";
        string str_Organization_Name = !string.IsNullOrEmpty(txt_Organization_Name.Text) ? "N'" + Basic.secureStr(txt_Organization_Name.Text) + "'" : "NULL";
        string str_Mobile = !string.IsNullOrEmpty(txt_Mobile.Text) ? "'" + Basic.secureStr(txt_Mobile.Text) + "'" : "NULL";
        string str_Email = !string.IsNullOrEmpty(txt_Email.Text) ? "'" + Basic.secureStr(txt_Email.Text) + "'" : "NULL";

        #region Check username exists
        DataSet DS_Admin = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [ID]
            FROM    dbo.[Admins]
            WHERE   [UserName]=" + str_Admin_UserName+ @"  

                                                         ");

        if (!Basic.f_DS_isEmpty(DS_Admin))
        {
            ui_msg_usernameExists.Visible = true;
            return;
        }
        else
        {
            ui_msg_usernameExists.Visible = false;
        }
        #endregion

        bool bool_isLoggedIn=false;

        DS_Admin = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @ID bigint
            SET @ID=dbo.[int_NtoMin](   2,
                                        (   SELECT  MAX([ID])
                                            FROM    [dbo].[Admins]  )   )+1


            INSERT INTO [dbo].[Admins]
                ([ID]
                ,[Name]
                ,[Level]
                ,[UserName]
                ,[Password]
                ,[isActive]
                ,[Organization_Name]
                ,[Mobile]
                ,[Email])
            VALUES
                (@ID
                ," +str_Name+@"
                ,NULL
                ,"+str_Admin_UserName+@"
                ,"+str_Admin_Password+@"
                ,1
                ,"+str_Organization_Name+@"
                ,"+str_Mobile+@"
                ,"+str_Email+ @")


            
            INSERT INTO [dbo].[Admins-Privileges]
                ([Admin_ID]
                ,[Privilege_ID])
            VALUES
                (@ID
                ,3)



            SELECT @ID

                                                ");

        bool_isLoggedIn=true;

        //--------------------------------------------------------------------------------------

        if(bool_isLoggedIn)
        {
            int int_SessionAdmin_inMinutes = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["AdminSession_inMinutes"]);
            DateTime now = DateTime.Now;

            Basic.f_Cookie_Add("Admin_ID", DS_Admin.Tables[0].Rows[0][0].ToString(), null);
            Basic.f_Cookie_Add("Admin_Name", txt_Name.Text, null);
            Basic.f_Cookie_Add("Admin_Level", "-1", null);
            
            //-------

            if (Request.Params["retURL"] != null)
            {
                Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
            }
            else
            {
                Response.Redirect("../Home/");
            }
        }
        else
        {
        }
    }
}
