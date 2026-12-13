using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserLogin_Default : __Content
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((new Basic_Common()).f_isLoggedIn(false))
        {
            if (Basic.f_URL_hasParam(Request.RawUrl,"retURL"))
            {
                Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
            }
            else if (Basic.f_URL_hasParam(Request.RawUrl, "retPage"))
            {
                Response.Redirect(Server.UrlDecode(Request.Params["retPage"]));
            }
            else
            {
                Response.Redirect("../");
            }
        }
    }
}