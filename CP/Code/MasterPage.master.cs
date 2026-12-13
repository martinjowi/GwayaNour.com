using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    public bool[] config_AdminsPrivileges;
    public bool[] config_AdminsCategories;
    protected void Page_Load(object sender, EventArgs e)
    {
        config_AdminsPrivileges = (bool[])Session["config_AdminsPrivileges"];
        config_AdminsCategories = (bool[])Session["config_AdminsCategories"];
        if (!Page.IsPostBack)
        {
        }
        //lnk_AdminName.Text += Session["Admin_Name"].ToString();
    }
}
