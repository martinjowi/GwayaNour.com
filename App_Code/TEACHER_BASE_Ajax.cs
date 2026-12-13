using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class TEACHER_BASE_Ajax : System.Web.UI.Page
{
    public Basic ref_Basic;
    public TEACHER_Basic_User ref_Basic_User;



    public string config_Lang_ID = "1";


    public TEACHER_BASE_Ajax()
    {
        ref_Basic = new Basic();
        ref_Basic_User = new TEACHER_Basic_User();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    public void Page_PreLoad(object sender, EventArgs e)
    {
    }
}

