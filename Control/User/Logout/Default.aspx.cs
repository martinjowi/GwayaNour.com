using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_Logout_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        (new Basic_Common()).f_LogOut();

        Response.Redirect(Request.Params["retURL"]);

    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}