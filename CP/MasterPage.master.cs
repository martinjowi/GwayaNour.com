using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_MasterPage : System.Web.UI.MasterPage
{
    public string config_Lang_Symb = "en";
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic=new Basic();
        DataSet DS;

        if (!Page.IsPostBack)
        {
            lnk_Admin_Name.Text = Basic.f_Cookie_Get("Admin_Name","").ToString();
        }
        //lnk_AdminName.Text += Session["Admin_Name"].ToString();        
    }
    protected void btn_LogOut_Click(object sender, EventArgs e)
    {
        Basic_Admin.f_LogOut();
        Response.Redirect("../Login/?retURL=" + Server.UrlEncode(Request.RawUrl));
    }
}
