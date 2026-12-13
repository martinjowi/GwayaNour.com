using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        /*
        if ((new Basic_Common()).f_isLoggedIn(false))
        {
            Response.Redirect("../");
        }
        */
        if ((new Basic_Common()).f_isLoggedIn(false))
        {
            string str_retURL = "../";
            if (!string.IsNullOrEmpty(Request.Params["retURL"]))
            {
                str_retURL = Server.UrlDecode(Request.Params["retURL"]);
            }
            Response.Redirect(str_retURL);
        }
    }

    protected void Exit_Success()
    {
        Response.Redirect(Basic.f_URL_addParams(!string.IsNullOrEmpty(Request.Form["retLogin"]) ? Request.Form["retLogin"] : "../", "loginStatus=1&isSync=1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
    protected void Exit_Failure()
    {
        Response.Redirect(Basic.f_URL_addParams(!string.IsNullOrEmpty(Request.Form["retLogin"]) ? Request.Form["retLogin"] : "../", "loginStatus=-1&isSync=-1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
}