using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class BASE_Ajax : System.Web.UI.Page
{
	public Basic ref_Basic;

    public BASE_Ajax()
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    public void Page_PreLoad(object sender, EventArgs e)
    {
        ref_Basic = new Basic();
    }
    //---------------------------------------------------------------------------------------------------
    protected string f_bridgeURL(int _Type, object _ID)
    {
        return "../bridge/?ID=" + _ID.ToString() + "&Type=" + _Type.ToString();
    }
}

