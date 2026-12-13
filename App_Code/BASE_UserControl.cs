using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

/// <summary>
/// Summary description for BASE_AdminPage
/// </summary>
public class BASE_UserControl : System.Web.UI.UserControl
{
    public Basic ref_Basic;
    public BASE_UserControl()
    {
    }
    public void Page_Load(object sender, EventArgs e)
    {
        ref_Basic=((BASE_Page)this.Page).ref_Basic;
    }

}

