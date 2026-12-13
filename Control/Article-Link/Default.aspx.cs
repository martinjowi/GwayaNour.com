using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_ArticleLink_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"


                        DECLARE @ID as bigint
                        SET @ID = "+Basic.secureInt(Request.Params["ID"])+ @"


                        UPDATE  [dbo].[Articles]
                        SET     [Clicks]=dbo.[int_Nto0]([Clicks])+1
                        WHERE   [ID] = @ID


                                ");

        Response.Redirect("../../" + Request.Params["Lang"] + "/?ArticleID=" + Request.Params["ID"]);
    }
}