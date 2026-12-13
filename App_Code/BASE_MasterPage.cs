using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class BASE_MasterPage : System.Web.UI.MasterPage
{
    public Basic ref_Basic;

    public double config_Lang_ID = 1;
    public bool config_LTR = true;
    public string config_Lang_Symb = "en";
    public object config_User_ID = null;
    public object config_MembershipType_ID = null;


    public string str_Langs_Nav = null;
    public string str_Menu_Upper = null;
    public string str_Menu_Sticky = null;
    public string str_Menu_ContactUs = null;
    public string str_ContactInfo_Main = null;
    public string str_ContactInfo_Page = null;
    public string str_SocialInfo = null;

    public string config_ForeColor_Light = null;
    public string config_ForeColor_Dark = null;
    public string config_BackColor_Light = null;
    public string config_BackColor_Dark = null;
    public string config_ForeColor_Light_RGB = null;
    public string config_ForeColor_Dark_RGB = null;
    public string config_BackColor_Light_RGB = null;
    public string config_BackColor_Dark_RGB = null;

    public string str_colorsStyle = "";

    public BASE_MasterPage()
    {
    }

    public void Page_PreLoad(object sender, EventArgs e)
    {
        ref_Basic = new Basic();
        config_Lang_Symb = Basic.f_URL_getLangSymbol(Request.RawUrl);
        config_Lang_ID = Convert.ToDouble(Basic.f_getLangID_FromSymbol(config_Lang_Symb));
        config_LTR = ref_Basic.f_getLangLTR_FromID(config_Lang_ID);
        config_User_ID = (new Basic_Common()).f_loggedUser_ID();
        config_MembershipType_ID = (new Basic_Common()).f_loggedUser_MembershipTypeID();
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        Page_PreLoad(null, null);

        //---------------------

    }
}

