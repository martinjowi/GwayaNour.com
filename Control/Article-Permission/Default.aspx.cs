using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_ArticlePermission_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"


                        DECLARE @Article_ID as bigint
                        SET @Article_ID = " + Basic.secureInt(Request.Params["ArticleID"]) + @"

                        DECLARE @User_ID as bigint
                        SET @User_ID = " + (!string.IsNullOrEmpty(Request.Params["UserID"])?Basic.secureInt(Request.Params["UserID"]):"NULL") + @"

                        DECLARE @OnAt as smalldatetime
                        SET @OnAt = dbo.[OnAt-Now]()



                        DECLARE @ArticlePermission_ID as bigint
                        SET @ArticlePermission_ID = dbo.[int_NtoMin](   3
                                                                        ,(  SELECT  MAX([ID])
                                                                            FROM    [dbo].[Articles_Permissions]    )   )+1







                        INSERT INTO [dbo].[Articles_Permissions]
                            ([ID]
                            ,[Article_ID]
                            ,[User_ID]
                            ,[On])
                        VALUES
                            (@ArticlePermission_ID
                            ,@Article_ID
                            ,@User_ID
                            ,GETDATE())






                        EXECUTE dbo.[sp_ArticlesPermissions_Classes__autoADD]   @ArticlePermission_ID
                                                                                ,@Article_ID
                                                                                ,@OnAt



                                ");

        Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
    }
}