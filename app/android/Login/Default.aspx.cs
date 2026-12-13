using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class app_android_Login_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Response.Redirect("http://www.gwayanour.com/uc/");
        GO();
    }
    protected void GO()
    {
        //Response.Redirect("http://www.sam-ware.com");
        //Response.Redirect("../../../" + Request.Params["LangSymb"].Trim() + "/Login/" + Request.Url.Query);
        Response.Redirect("../../../" + Request.Params["LangSymb"].Trim());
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