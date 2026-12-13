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

public partial class Login_Default : BASE_AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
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
            int int_SessionAdmin_inMinutes = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["AdminSession_inMinutes"]);
            DateTime now = DateTime.Now;

            HttpCookie cook_ie_Admin_ID = new HttpCookie(WS_Name+"_Admin_ID");
            cook_ie_Admin_ID.Value = DS_Admin.Tables[0].Rows[0]["ID"].ToString();
            cook_ie_Admin_ID.Expires = now.AddYears(10);
            Response.Cookies.Add(cook_ie_Admin_ID);

            HttpCookie cook_ie_Admin_Name = new HttpCookie(WS_Name+"_Admin_Name");
            cook_ie_Admin_Name.Value = DS_Admin.Tables[0].Rows[0]["Name"].ToString();
            cook_ie_Admin_Name.Expires = now.AddYears(10);
            Response.Cookies.Add(cook_ie_Admin_Name);

            HttpCookie cook_ie_Admin_Level = new HttpCookie(WS_Name+"_Admin_Level");
            cook_ie_Admin_Level.Value = DS_Admin.Tables[0].Rows[0]["Level"].ToString();
            cook_ie_Admin_Level.Expires = now.AddYears(10);
            Response.Cookies.Add(cook_ie_Admin_Level);

            if (!Basic.isNULL(DS_Admin.Tables[0].Rows[0]["Organization_ID"]))
            {
                HttpCookie cook_ie_Admin_OrganizationID = new HttpCookie(WS_Name+"_Admin_OrganizationID");
                cook_ie_Admin_OrganizationID.Value = DS_Admin.Tables[0].Rows[0]["Organization_ID"].ToString();
                cook_ie_Admin_OrganizationID.Expires = now.AddYears(10);
                Response.Cookies.Add(cook_ie_Admin_OrganizationID);
            }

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
            lbl_msg_LoginFailed.Visible = true;
        }
    }
}
