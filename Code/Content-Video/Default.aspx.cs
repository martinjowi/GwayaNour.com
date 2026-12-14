using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ContentVideo_Default : __Content
{
    public string ival_Banner;
    public string ival_Video;
    public string ival_Gallery;
    protected void Page_Load(object sender, EventArgs e)
    {
        Init();
        f_Form_Video();
        f_Form_Gallery();
        Load();
        f_Form_Banner();
    }
    protected void f_Form_Banner()
    {
        DataSet DS;

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  TOP 0 dbo.[f_Published_HTML](
                                34
                                ," + Basic.secureInt(config_ArticleID) + @"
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
            if (!Basic.isNULL(DR_Article))
            {
                ival_Banner = @"

                    <!--Image*
                <div class='bg par-elem' data-bg='[--Image__--]' style='background-image: url(&quot;[--Image__--]&quot;);'></div>
                    *Image-->
                <div class='overlay'></div>
                <div class='half-hero-wrap'>
                        <!--From_OnAt*
                    <div class='hhw_header'>
                        <div class='rotate_text hero-decor-let'><div>[--From_On--]</div></div>
                    </div>
                        *From_OnAt-->
                        <!--Title*
				    <h1><span>[--Title--]</span></h1>
                        *Title-->
                        <!--Description*
                    <h4>[--Description--]</h4>
                        *Description-->
			        <div class='clearfix'></div>
                </div>


                    <!--Image*
                <div class='bg par-elem' data-bg='[--Image__--]' style='background-image: url(&quot;[--Image__--]&quot;);'></div>
                    *Image-->
                <div class='overlay'></div>
                <div class='half-hero-wrap'>
                        <!--From_OnAt*
                    <div class='hhw_header'>
                        <div class='rotate_text hero-decor-let'><div>[--From_On--]</div></div>
                    </div>
                        *From_OnAt-->
                        <!--Title*
				    <h1><span>[--Title--]</span></h1>
                        *Title-->
                        <!--Description*
                    <h4>[--Description--]</h4>
                        *Description-->
			        <div class='clearfix'></div>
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
                            [Lang_ID]=" + Basic.secureInt(config_Lang_ID) + @" and 
                            [rel_ID]=" + Basic.secureInt(config_ArticleID)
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
    protected void f_Form_Video()
    {
        DataSet DS;

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  TOP 0 dbo.[f_Published_HTML](
                                35
                                ," + Basic.secureInt(config_ArticleID) + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Video = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML

            DS = ref_Basic.DBAcc.DataSetSel(
                Basic_SQL()
                + (new Publisher_Article()).ArticleStructure_SQL(Request.Params["ArticleID"], 1, 3));
            DataSet DS_structure = DS;

            if (!Basic.f_DS_isEmpty(DS))
            {
                if (string.IsNullOrEmpty(config_ArticlesStructure_xcld))
                {
                    config_ArticlesStructure_xcld = DS.Tables[0].Rows[0]["ID"].ToString();
                }
                else
                {
                    config_ArticlesStructure_xcld += "," + DS.Tables[0].Rows[0]["ID"].ToString();
                }
                //-----------------------------------
                DS = ref_Basic.DBAcc.DataSetSel(
                                    Basic_SQL()
                                    + ArticleStructureItems_SQL(DS.Tables[0].Rows[0]["ID"], DS.Tables[0].Rows[0]["Article_ID"]));
                if (!Basic.f_DS_isEmpty(DS))
                {
                    ival_Video = @"

                <div class='hero_promo-wrap bot-element2'>
                    <div class='hero_promo-title'>
                            <!--Title*
                        <h4>[--Title--]</h4>
                            *Title-->
                            <!--Description*
                        <p>[--Description--]</p>
                            *Description-->
                    </div>
                    <div class='hero_promo-button'>
                            <!--Image*
					    <div class='bg' data-bg='[--Image__--]'></div>
                            *Image-->
					    <div class='overlay'></div>
                            <!--Link*
                        <a [--Link_URL--] class='image-popup'><i class='fas fa-play'></i></a>
                            *Link-->
                    </div>
                </div>

                        ";
                    ival_Video = Basic_Common.HTMLvals(ival_Video, DS.Tables[0].Rows[0], config_Lang_Symb, config_LTR);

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
                    WHERE   [rel_Type]=35 and 
                            [Lang_ID]=" + Basic.secureInt(config_Lang_ID) + @" and 
                            [rel_ID]=" + Basic.secureInt(config_ArticleID)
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
                        (35
                        ," + (!Basic.isNULL(config_ArticleID) ? Basic.secureInt(config_ArticleID) : "0") + @"
                        ," + Basic.secureInt(config_Lang_ID) + @"
                        ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                        ," + (!Basic.isNULL(DS_structure.Tables[0].Rows[0]["To_OnAt"]) ? "'" + Basic.secureDateTime(DS_structure.Tables[0].Rows[0]["To_OnAt"]) + "'" : "dbo.[DateTime_NtoMax](NULL)") + @"
                        ,N'" + Basic.secureStr(ival_Video) + @"')

                                    ");
                    #endregion
                }
            }
        }
        #endregion
    }
    protected void f_Form_Gallery()
    {
        DataSet DS;

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  TOP 0 dbo.[f_Published_HTML](
                                36
                                ," + Basic.secureInt(config_ArticleID) + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Gallery = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            DS = ref_Basic.DBAcc.DataSetSel(
                Basic_SQL()
                + (new Publisher_Article()).ArticleStructure_SQL(Request.Params["ArticleID"], 1, 11));
            DataSet DS_structure = DS;

            if (!Basic.f_DS_isEmpty(DS))
            {
                if (string.IsNullOrEmpty(config_ArticlesStructure_xcld))
                {
                    config_ArticlesStructure_xcld = DS.Tables[0].Rows[0]["ID"].ToString();
                }
                else
                {
                    config_ArticlesStructure_xcld += "," + DS.Tables[0].Rows[0]["ID"].ToString();
                }
                //-----------------------------------
                ival_Gallery = @"

                    <div class='dynamic-gal hdyn_gal' 
                        data-dynamicPath=" + "\"[<--+Item-->]\"" + @">   
                        <i class='fal fa-search'></i> 
                        <span>" + DS.Tables[0].Rows[0]["Title"].ToString() + @"</span>
                    </div>

                    ";
                DS = ref_Basic.DBAcc.DataSetSel(
                    Basic_SQL()
                    + ArticleStructureItems_SQL(DS.Tables[0].Rows[0]["ID"], DS.Tables[0].Rows[0]["Article_ID"]));
                foreach (DataRow DR in DS.Tables[0].Rows)
                {
                    ival_Gallery = ival_Gallery.Replace("<--+Item-->", Basic_Common.HTMLvals("{'src': '[--Image__--]'},<--+Item-->", DR, config_Lang_Symb, config_LTR));
                }
                ival_Gallery = ival_Gallery.Replace(",<--+Item-->", "")
                                            .Replace("<--+Item-->", "");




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
                    WHERE   [rel_Type]=36 and 
                            [Lang_ID]=" + Basic.secureInt(config_Lang_ID) + @" and 
                            [rel_ID]=" + Basic.secureInt(config_ArticleID)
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
                        (36
                        ," + (!Basic.isNULL(config_ArticleID) ? Basic.secureInt(config_ArticleID) : "0") + @"
                        ," + Basic.secureInt(config_Lang_ID) + @"
                        ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                        ," + (!Basic.isNULL(DS_structure.Tables[0].Rows[0]["To_OnAt"]) ? "'" + Basic.secureDateTime(DS_structure.Tables[0].Rows[0]["To_OnAt"]) + "'" : "dbo.[DateTime_NtoMax](NULL)") + @"
                        ,N'" + Basic.secureStr(ival_Gallery) + @"')

                                    ");
                #endregion
            }
        }
        #endregion

    }
}