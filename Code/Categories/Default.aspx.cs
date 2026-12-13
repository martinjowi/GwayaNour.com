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
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                                1
                                ,"+(!Basic.isNULL(var_CategoryID)?Basic.secureInt(var_CategoryID):"0")+@"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Banner = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            ival_Banner = ref_Publisher.formHTML_ListCategories(config_Lang_ID, config_LTR, config_MembershipType_ID,var_CategoryID);
        }
        #endregion
    }
}