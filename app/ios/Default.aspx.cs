using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class app_ios_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        GO();
        

        /*
        if (!string.IsNullOrEmpty(Request.Params["build"])
            && Request.Params["build"].Trim() == "2")
        {
            Response.Redirect("../../app_ios/");
        }
        else if (!string.IsNullOrEmpty(Request.Params["vercode"])
            && Request.Params["vercode"].Trim() == "2")
        {
            Response.Redirect("../../app_ios/");
        }
        else
        {
            GO();
        }
        */
    }
    protected void GO()
    {
        Response.Redirect("../../" + Request.Params["LangSymb"].Trim());
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        (new Basic_Common()).f_LogOut();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        GO();
    }
}