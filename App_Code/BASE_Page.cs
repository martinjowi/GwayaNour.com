using System;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class BASE_Page : System.Web.UI.Page
{
    public Basic ref_Basic;

    public double config_Lang_ID = 1;
    public string config_Lang_Symb = "en";
    public bool config_LTR = true;
    public object config_User_ID = null;
    public object config_MembershipType_ID = null;



    public BASE_Page()
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    public void Page_PreLoad(object sender, EventArgs e)
    {
        ((BASE_MasterPage)this.Master.Master).Page_PreLoad(null,null);
        ref_Basic = ((BASE_MasterPage)this.Master.Master).ref_Basic;
        config_Lang_Symb = ((BASE_MasterPage)this.Master.Master).config_Lang_Symb;
        config_Lang_ID = ((BASE_MasterPage)this.Master.Master).config_Lang_ID;
        config_LTR = ((BASE_MasterPage)this.Master.Master).config_LTR;
        config_User_ID = ((BASE_MasterPage)this.Master.Master).config_User_ID;
        config_MembershipType_ID = ((BASE_MasterPage)this.Master.Master).config_MembershipType_ID;
    }
}

