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

    /// <summary>Home and the four Users-group pages are Arabic-only (RTL shell + Arabic content).</summary>
    public bool CP_IsArabic { get { return CP_AppMenu.IsArabicPath(Request.Path); } }

    public string CP_HtmlDir { get { return CP_IsArabic ? "rtl" : "ltr"; } }
    public string CP_HtmlLang { get { return CP_IsArabic ? "ar" : "en"; } }

    public string T(string english, string arabic)
    {
        return CP_IsArabic ? arabic : english;
    }

    /// <summary>Extra shell class used to scope page-level UI theme rolls out by section.</summary>
    public string CP_AppThemeClass
    {
        get
        {
            if (!CP_IsArabic) { return ""; }
            string path = (Request.Path ?? "").ToLowerInvariant();
            if (path.Contains("/home/")) { return "cp-arabic"; }
            return "cp-users-theme cp-arabic";
        }
    }

    public CP_AppMenuNode CP_CurrentNode
    {
        get { return CP_AppMenu.FindCurrent(config_AdminsPrivileges, Request.Path); }
    }

    public bool CP_IsChangePasswordPage
    {
        get
        {
            string path = (Request.Path ?? "").ToLowerInvariant();
            return path.Contains("/change-login/") || path.Contains("/change-password/");
        }
    }

    public string CP_CurrentGroupTitle
    {
        get
        {
            if (CP_IsChangePasswordPage) { return T("Account", "إدارة الحساب"); }
            CP_AppMenuNode current = CP_CurrentNode;
            if (current != null)
            {
                List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
                for (int i = 0; i < groups.Count; i++)
                {
                    for (int j = 0; j < groups[i].Children.Count; j++)
                    {
                        if (groups[i].Children[j].Key == current.Key)
                        {
                            return CP_AppMenu.LocalTitle(groups[i], CP_IsArabic);
                        }
                    }
                }
            }
            return (Request.Path ?? "").ToLowerInvariant().Contains("/home/")
                ? T("Home", "الرئيسية")
                : T("Administration", "الإدارة");
        }
    }

    public bool CP_CanViewUsers
    {
        get
        {
            List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
            for (int i = 0; i < groups.Count; i++)
            {
                if (groups[i].Key == "users") { return true; }
            }
            return false;
        }
    }

    public string CP_CurrentIcon
    {
        get
        {
            if (CP_IsChangePasswordPage) { return CP_AppMenu.Icon("password"); }
            CP_AppMenuNode current = CP_CurrentNode;
            return current != null ? CP_AppMenu.Icon(current.Icon) : CP_AppMenu.Icon("home");
        }
    }

    public string CP_CurrentTitle
    {
        get
        {
            if (CP_IsChangePasswordPage) { return T("Change password", "تغيير كلمة المرور"); }
            CP_AppMenuNode current = CP_CurrentNode;
            if (current != null) { return CP_AppMenu.LocalTitle(current, CP_IsArabic); }
            return (Request.Path ?? "").ToLowerInvariant().Contains("/home/")
                ? T("Home", "الرئيسية")
                : T("Administration", "الإدارة");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic=new Basic();
        DataSet DS;
        config_AdminsPrivileges = (bool[])Session["config_AdminsPrivileges"];

        string logOutLabel = T("Log out", "تسجيل الخروج");
        btn_LogOut.Attributes["title"] = logOutLabel;
        btn_LogOut.Attributes["aria-label"] = logOutLabel;
        btn_Drawer_LogOut.Attributes["title"] = logOutLabel;
        btn_Drawer_LogOut.Attributes["aria-label"] = logOutLabel;
        ltr_Drawer_LogOut.Text = logOutLabel;

        if (!Page.IsPostBack)
        {
            string adminName = Basic.f_Cookie_Get("Admin_Name","").ToString();
            lnk_Admin_Name.Text = adminName;
            lnk_Drawer_Admin_Name.Text = adminName;
        }
        //lnk_AdminName.Text += Session["Admin_Name"].ToString();        
    }
    protected void btn_LogOut_Click(object sender, EventArgs e)
    {
        Basic_Admin.f_LogOut();
        Response.Redirect("../Login/?retURL=" + Server.UrlEncode(Request.RawUrl));
    }
}
