using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_CustomSlotsArticlesLink_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataSet DS=ref_Basic.DBAcc.DataSetSel(@"


                        DECLARE @ID as bigint
                        SET @ID = "+Basic.secureInt(Request.Params["ID"])+ @"



                        UPDATE  [dbo].[CustomSlots_Articles]
                        SET     [Clicks]=dbo.[int_Nto0]([Clicks])+1
                        WHERE   [ID]=@ID


                        SELECT  [Link_URL]
                        FROM    [dbo].[CustomSlots_Articles]
                        WHERE   [ID]=@ID


                                                ");

        Response.Redirect(DS.Tables[0].Rows[0][0].ToString().Replace("[L]",Request.Params["Lang"]));
    }
}