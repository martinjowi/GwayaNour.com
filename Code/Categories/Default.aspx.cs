using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Categories_Default : __Content
{
    Publisher ref_Publisher = new Publisher();
    public string ival_Banner = null;

    protected void Page_Load(object sender, EventArgs e)
    {        
        formContent();
    }
    public void formContent()
    {
        DataSet DS;
        object var_CategoryID = !string.IsNullOrEmpty(Request.Params["CategoryID"]) ? Request.Params["CategoryID"] : null;

        #region GetSet Published HTML
        //Always regenerate so new app templates render (bypass stale cache).
        ival_Banner = ref_Publisher.formHTML_ListCategories(config_Lang_ID, config_LTR, config_MembershipType_ID, var_CategoryID);
        #endregion
    }
}