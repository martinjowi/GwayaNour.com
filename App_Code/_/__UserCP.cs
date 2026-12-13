using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class __UserCP : __Content
{
    public Basic_Common ref_Basic_Common = new Basic_Common();

    public __UserCP()
    {
    }

    public void Page_Load(object sender, EventArgs e)
    {

        //xxxxxxxxxxxxxxxx
        if (!ref_Basic_Common.f_isLoggedIn(false))
        {
            ref_Basic_Common.f_goto_Login();
            return;
        }
        //xxxxxxxxxxxxxxxx

    }
        

}

