using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage_Inner : BASE_MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Page_PreLoad(null, null);
        ((MasterPage)this.Master).Load();

        #region Mirror Data
        str_ContactInfo_Main = ((MasterPage)this.Master).str_ContactInfo_Main;
        str_ContactInfo_Page = ((MasterPage)this.Master).str_ContactInfo_Page;
        str_Langs_Nav = ((MasterPage)this.Master).str_Langs_Nav;
        str_Menu_ContactUs = ((MasterPage)this.Master).str_Menu_ContactUs;
        str_SocialInfo = ((MasterPage)this.Master).str_SocialInfo;
        str_Menu_Upper = ((MasterPage)this.Master).str_Menu_Upper;
        str_Menu_Sticky = ((MasterPage)this.Master).str_Menu_Sticky;
        #endregion
    }
}
