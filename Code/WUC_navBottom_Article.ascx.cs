using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class WUC_navBottom_Article : BASE_UserControl
{
    public DataSet DS;

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        Basic_Common ref_Basic_Common;
        ref_Basic_Common = new Basic_Common();
        string str_ArticleID=Request.Params["ArticleID"];



        if (!string.IsNullOrEmpty(str_ArticleID))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(((BASE_Page)this.Page).config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(((BASE_Page)this.Page).config_User_ID) ? Basic.secureInt(((BASE_Page)this.Page).config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(((BASE_Page)this.Page).config_MembershipType_ID) ? Basic.secureInt(((BASE_Page)this.Page).config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()



            DECLARE @Article_ID  bigint
            SET @Article_ID = " + Basic.secureInt(str_ArticleID) + @"


            SELECT  *,
                    dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
            FROM    [dbo].[Articles]
            WHERE   [ID]=dbo.[f_Articles__ID_next]( @Article_ID
                                                    ,@User_ID
                                                    ,@User_MembershipType_ID
                                                    ,@User_OnAt                )


            SELECT  *,
                    dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
            FROM    [dbo].[Articles]
            WHERE   [ID]=dbo.[f_Articles__ID_prev]( @Article_ID
                                                    ,@User_ID
                                                    ,@User_MembershipType_ID
                                                    ,@User_OnAt                )



                                            ");
            
        }
    }

}