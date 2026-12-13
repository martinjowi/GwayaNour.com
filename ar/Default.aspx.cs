using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class en_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic = new Basic();

        DataSet DS;
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"


                    SELECT  [ID]
                            ,[isShowInMaster]
                    FROM    [dbo].[Articles]
                    WHERE   [ID]=" + Basic.secureInt(Request.Params["ArticleID"]) + @"

                                            ");
            Response.Redirect(Basic_Common.ArticleLink(DS.Tables[0].Rows[0]["ID"], DS.Tables[0].Rows[0]["isShowInMaster"]).Replace("../",""));
        }
        else if (!string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"


                    SELECT  [ID]
                            ,[List_StructureType_ID]
                    FROM    [dbo].[Categories]
                    WHERE   [ID]=" + Basic.secureInt(Request.Params["CategoryID"]) + @"

                                            ");
            Response.Redirect(Basic_Common.CategoryLink(DS.Tables[0].Rows[0]["ID"], DS.Tables[0].Rows[0]["List_StructureType_ID"]).Replace("../", ""));
        }
        else
        {
            Response.Redirect("Categories/");
        }
    }
}