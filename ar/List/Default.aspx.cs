using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class List_Default : __List
{
    protected void Page_Load(object sender, EventArgs e)
    {
        config_Style = 2;
        base.Page_Load(sender, e);
    }
}
