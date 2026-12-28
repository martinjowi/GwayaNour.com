using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_MasterPage : System.Web.UI.MasterPage
{
    public string config_Lang_Symb = "en";
    public bool[] config_AdminsPrivileges;

    /// <summary>Extra shell class used to scope page-level UI theme rolls out by section.</summary>
    public string CP_AppThemeClass
    {
        get
        {
            string path = (Request.Path ?? "").ToLowerInvariant();
            if (path.Contains("/users/")
                || path.Contains("/users-articles/")
                || path.Contains("/users-quizzes/")
                || path.Contains("/users-coinsupdates/"))
            {
                return "cp-users-theme";
            }
            return "";
        }
    }

    public CP_AppMenuNode CP_CurrentNode
    {
        get { return CP_AppMenu.FindCurrent(config_AdminsPrivileges, Request.Path); }
    }

    public string CP_CurrentGroupTitle
    {
        get
        {
            CP_AppMenuNode current = CP_CurrentNode;
            if (current == null) { return "Administration"; }
            List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
            for (int i = 0; i < groups.Count; i++)
            {
                for (int j = 0; j < groups[i].Children.Count; j++)
                {
                    if (groups[i].Children[j].Key == current.Key) { return groups[i].Title; }
                }
            }
            return "Administration";
        }
    }

    public bool CP_CanViewUsers
    {
        get
        {
            List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
            for (int i = 0; i < groups.Count; i++)
            {
                if (groups[i].Key == "Users") { return true; }
            }
            return false;
        }
    }

    public string CP_CurrentIcon
    {
        get
        {
            CP_AppMenuNode current = CP_CurrentNode;
            return current != null ? CP_AppMenu.Icon(current.Icon) : CP_AppMenu.Icon("home");
        }
    }

    public string CP_CurrentTitle
    {
        get
        {
            CP_AppMenuNode current = CP_CurrentNode;
            if (current != null) { return current.Title; }
            return (Request.Path ?? "").ToLowerInvariant().Contains("/home/") ? "Home" : "Administration";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic=new Basic();
        DataSet DS;
        config_AdminsPrivileges = (bool[])Session["config_AdminsPrivileges"];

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
