using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListDetails_Default : __List
{
    protected void Page_Load(object sender, EventArgs e)
    {
        config_Style = 2;
        base.Page_Load(sender, e);
    }
}