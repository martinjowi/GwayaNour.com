using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ContentFull_Default : __Content
{
    Publisher_Article ref_Publisher_Article = new Publisher_Article();

    protected void Page_Load(object sender, EventArgs e)
    {
        Init();

        DataSet DS;

        Load();

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                                34
                                ," + Basic.secureInt(config_ArticleID) + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )            AS [Published_HTML]

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Banner = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            if (!Basic.isNULL(DR_Article))
            {
                ival_Banner = @"

                    <div class='fixed-column-wrap'>
                    <div class='fixed-column-wrap-content'>
                        <!--Image*
			        <div class='bg' data-bg='[--Image__--]'></div>
                        *Image-->
			        <div class='overlay'></div>
                    <div class='progress-bar-wrap bot-element'>
                        <div class='progress-bar'></div>
                    </div>
                    <div class='fixed-column-wrap_title first-tile_load'>
                            <!--Title*
                        <h2>[--Title--]</h2>
                            *Title-->
                            <!--Description*
                        <p>[--Description--]</p>
                            *Description-->
			        </div>
                    <div class='fixed-column-dec'></div>
                    <div class='fixed-column-linedec'></div>   
                    </div>
                    </div>

                        ";
                ival_Banner = Basic_Common.HTMLvals(ival_Banner, DR_Article, config_Lang_Symb, config_LTR);

                #region Save Publish HTML
                ref_Basic.DBAcc.CommandExc(@"

                    DECLARE @Lang_ID bigint
                    SET @Lang_ID=" + (!Basic.isNULL(config_Lang_ID) ? Basic.secureInt(config_Lang_ID) : "NULL") + @"

                    DECLARE @User_ID bigint
                    SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

                    DECLARE @User_MembershipType_ID bigint
                    SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

                    DECLARE @User_OnAt smalldatetime
                    SET @User_OnAt=dbo.[OnAt-Now]()


                    DELETE 
                    FROM    [dbo].[Published_HTML]
                    WHERE   [rel_Type]=34 and 
                            [Lang_ID]=" + Basic.secureInt(config_Lang_ID)+@" and 
                            [rel_ID]="+Basic.secureInt(config_ArticleID)
                                + (!Basic.isNULL(config_MembershipType_ID) ? @" and 
                            [MembershipsType_ID]=" + Basic.secureInt(config_MembershipType_ID) : @" and 
                            [MembershipsType_ID]=0") + @"


                    INSERT INTO [dbo].[Published_HTML]
                        ([rel_Type]
                        ,[rel_ID]
                        ,[Lang_ID]
                        ,[MembershipsType_ID]
                        ,[ExpirationOnAt]
                        ,[HTML])
                    VALUES
                        (34
                        ," + (!Basic.isNULL(config_ArticleID) ? Basic.secureInt(config_ArticleID) : "0") + @"
                        ," + Basic.secureInt(config_Lang_ID) + @"
                        ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                        ,dbo.[DateTime_NtoMax]  (
                                dbo.[f_Articles_ToOnAt](" + Basic.secureInt(config_ArticleID) + @")
                                                )
                        ,N'" + Basic.secureStr(ival_Banner) + @"')

                                    ");
                #endregion
            }
        }
        #endregion
    }
}