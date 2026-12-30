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

public partial class CP_Login_Default : BASE_AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        txt_OnAt.Value = txt_OnAt.Value.Replace("at", "").Replace(",", "");
        string str_Admin_UserName = "N'" + Basic.secureStr(txt_Admin_UserName.Text) + "'";
        string str_Admin_Password = "N'" + Basic.secureStr(txt_Admin_Password.Text) + "'";

        DataSet DS_Admin = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [ID]
                    ,[Name]
                    ,CAST([Level] as int) as [Level]
                    ,[UserName]
                    ,[Password]
                    ,[isActive]
                    ,[Organization_ID]
                    ,[TimeCorrection]
                    ,dbo.[f_Admins__Privileges_SUM]([ID]) as [Privileges_SUM]
            FROM    [dbo].[Admins]
            WHERE   [UserName]=" + str_Admin_UserName+ @"  and 
                    [isActive]=1
                                                         ");

        bool bool_isLoggedIn=false;

        if (!Basic.f_DS_isEmpty(DS_Admin))
        {
            if(DS_Admin.Tables[0].Rows[0]["Password"]==Convert.DBNull)
            {
                ref_Basic.DBAcc.CommandExc(@"

                                        UPDATE  [dbo].[Admins]
                                        SET     [Password] = "+str_Admin_Password+@"
                                        WHERE   [ID] = "+DS_Admin.Tables[0].Rows[0]["ID"].ToString()+@"

                                            ");
                bool_isLoggedIn=true;
            }
            else if (DS_Admin.Tables[0].Rows[0]["Password"].ToString() == txt_Admin_Password.Text)
            {
                bool_isLoggedIn = true;
            }
            else
            {
                bool_isLoggedIn = false;
            }
        }

        //--------------------------------------------------------------------------------------

        if(bool_isLoggedIn)
        {

            #region Set TimeCorrection
            string str_TimeCorrection = "NULL";
            if (!string.IsNullOrEmpty(txt_OnAt.Value))
            {
                if (DateTime.Now.AddHours(26) < Convert.ToDateTime(txt_OnAt.Value))
                {
                    str_TimeCorrection = "1560";
                }
                else if (DateTime.Now.AddHours(-26) > Convert.ToDateTime(txt_OnAt.Value))
                {
                    str_TimeCorrection = "-1560";
                }
                else
                {
                    str_TimeCorrection = (Convert.ToDateTime(txt_OnAt.Value).Subtract(DateTime.Now)).TotalMinutes.ToString();
                }
            }
            ref_Basic.DBAcc.CommandExc(@"

                UPDATE  [dbo].[Admins]
                SET     [TimeCorrection] = " + str_TimeCorrection + @"
                WHERE   [ID] = " + DS_Admin.Tables[0].Rows[0]["ID"].ToString() + @"

                                            ");
            #endregion

            int int_SessionAdmin_inMinutes = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["AdminSession_inMinutes"]);
            DateTime now = DateTime.Now;

            Basic.f_Cookie_Add("Admin_ID", DS_Admin.Tables[0].Rows[0]["ID"].ToString(), null);
            Basic.f_Cookie_Add("Admin_Name",DS_Admin.Tables[0].Rows[0]["Name"].ToString(), null);
            Basic.f_Cookie_Add("Admin_Level",DS_Admin.Tables[0].Rows[0]["Level"].ToString(), null);
            Basic.f_Cookie_Add("Admin_TimeCorrection", !Basic.isNULL(DS_Admin.Tables[0].Rows[0]["TimeCorrection"]) ? DS_Admin.Tables[0].Rows[0]["TimeCorrection"].ToString() : "0", null);
            if (!Basic.isNULL(DS_Admin.Tables[0].Rows[0]["Organization_ID"]))
            {
                Basic.f_Cookie_Add("Admin_OrganizationID", DS_Admin.Tables[0].Rows[0]["Organization_ID"].ToString(), null);
            }

            //-------

            if (Request.Params["retURL"] != null)
            {
                Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
            }
            else
            {
                if (Basic.isNULL(DS_Admin.Tables[0].Rows[0]["Level"]))                
                    Response.Redirect("../Users/");
                else
                    Response.Redirect("../Home/");
            }
        }
        else
        {
            lbl_msg_LoginFailed.Visible = true;
        }
    }
}
