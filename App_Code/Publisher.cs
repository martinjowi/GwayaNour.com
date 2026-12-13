using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class Publisher
{
    Basic ref_Basic = new Basic();

    public static string var_HTML_CategoryInList=@"";

    public Publisher()
    {
	}

    public string formHTML_MenuCategories(object _LangID, object _MembershipTypeID)
    {
        string varRET = "";

        string str_SQL = "";

        //----------------------
        string str_URL = HttpContext.Current.Request.RawUrl;

        string str_ArticleID = Basic.f_URL_getParam(str_URL, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(str_URL, "CategoryID");
        string str_Srch = HttpContext.Current.Server.UrlDecode(Basic.f_URL_getParam(str_URL, "Srch"));
        //---------------------


        DataSet DS = null;

        #region SQL
        str_SQL = "";
        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        #region Categories
        str_SQL += @"

            SELECT      [ID]
                        ,dbo.[f_Categories_Name]([ID],@Lang_ID)as [Name]
                        ,[Parent_ID]
                        ,[isClickable]
                        ,[isShowInMenu]
                        ,[List_StructureType_ID]
                        ,dbo.[f_Categories_isParent]([ID]) as [__isParent]
            FROM        [dbo].[Categories]
            WHERE       [isShowInMenu]=1 and 
                        dbo.[f_Categories__isShow](     [ID]
                                                        ,[Parent_ID]
                                                        ,[From_OnAt]
                                                        ,[To_OnAt]
                                                        ,[isActive]
                                                        ,[isActive_sys]
                                                        ,[isShowInMenu]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt
                                                        ,NULL                       )>=0 and 
                        EXISTS (    
                                    SELECT  top 1 [ID]
                                    FROM    [dbo].[Articles]
                                    WHERE   [isActive]=1 and 
                                            [isActive_sys]=1 and 
                                            dbo.[f_Categories_BelongsTo](   
                                                                            dbo.[f_Articles__CategoryID](   [dbo].[Articles].[ID]
                                                                                                            ,[dbo].[Articles].[Category_ID]
                                                                                                            ,[dbo].[Articles].[Parent_ID]
                                                                                                            ,1
                                                                                                            ,999                            )
                                                                            ,[dbo].[Categories].[ID]                                            
                                                                        )=1
                                )
            ORDER BY    [Parent_ID] asc,
                        [Order] asc     

                ";
        #endregion

        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form Menu
        varRET = "";
        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            if (!Basic.bool_isTrue(DR["isShowInMenu"]))
                continue;
            //--------------

            if (varRET.IndexOf("<!--*" + DR["Parent_ID"].ToString() + "-->") >= 0)
            {
                varRET = varRET.Replace("--DropDown-" + DR["Parent_ID"].ToString() + "--", "dropdown")
                                .Replace("<!--*" + DR["Parent_ID"].ToString() + "-->", "<ul class='sub-menu'>" + "<!--+" + DR["Parent_ID"].ToString() + "-->" + "</ul>");
            }
            //------------------
            if (varRET.IndexOf("<!--+" + DR["Parent_ID"].ToString() + "-->") >= 0)
            {
                varRET = varRET.Replace("<!--+" + DR["Parent_ID"].ToString() + "-->",
                    "<!--+++-->"
                    + "<!--+" + DR["Parent_ID"].ToString() + "-->");
            }
            else
            {
                varRET += "<!--+++-->";
            }
            varRET = varRET.Replace("<!--+++-->",
                "<li id='menu-item-" + DR["ID"].ToString() + @"' class='--DropDown-" + DR["ID"].ToString() + "-- menu-item menu-item-type-post_type menu-item-object-page __" + DR["ID"].ToString() + @"-_current__'>
                        <a " + (Basic.bool_isTrue(DR["isClickable"]) || !Basic.bool_isTrue(DR["__isParent"]) ? "[--href--] class='ajax'" : "") + ">" + DR["Name"].ToString() + @"</a>
                        <!--*" + DR["ID"].ToString() + @"-->
                     </li>");
            //str_Menu_Upper = str_Menu_Upper.Replace("[--href--]", "href='" + (Convert.ToInt32(DR["ID"]) != -1 ? "../[--List-Page--]/?CategoryID=" + DR["ID"].ToString() : "../") + "'");
            varRET = varRET.Replace("[--href--]", "href='[--List-URL--]'");
            varRET = varRET.Replace("[--List-URL--]", Basic_Common.CategoryLink(DR["ID"], DR["List_StructureType_ID"]));
        }
        #endregion

        #region Save published HTML
        ref_Basic.DBAcc.CommandExc(@"

            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=11 and 
                    [Lang_ID]=" + Basic.secureInt(_LangID) 
                        +(!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID):@" and 
                    [MembershipsType_ID]=0") + @"



            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (11
                ,0
                ," + Basic.secureInt(_LangID) + @"
                ,"+(!Basic.isNULL(_MembershipTypeID)?Basic.secureInt(_MembershipTypeID):"0")+ @"
                ,dbo.[DateTime_NtoMax](NULL)
                ,N'" + Basic.secureStr(varRET)+@"')

                                    ");
        #endregion

        return varRET;
    }

    public string formHTML_SocialMedia(object _LangID, object _LangSymbol, object _LTR, object _MembershipTypeID)
    {
        string varRET = "";

        string str_SQL = "";

        //----------------------


        DataSet DS = null;

        #region SQL
        str_SQL = "";
        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        #region Social Media 
        str_SQL+= @"

            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID],@Lang_ID) as [Title]
                        ,[CustomSlot_ID]
                        ,[Image_ext]
                        ,[SVG]
                        ,[Link_URL]
                        ,[Link_Target]
                        ,NULL as [*Type]
            FROM        [dbo].[CustomSlots_Articles]
            WHERE       [CustomSlot_ID]=2 and 
                        [isHPshow]=1 and 
                        dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                ,[CustomSlot_ID]
                                                                ,[From_OnAt]
                                                                ,[To_OnAt]
                                                                ,[isActive]
                                                                ,1
                                                                ,@User_ID
                                                                ,@User_MembershipType_ID
                                                                ,@User_OnAt
                                                                ,NULL                       )>=0
            ORDER BY    [Order] asc   

                    ";
        #endregion

        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form Social Media
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            varRET = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                varRET += Basic_Common.HTMLvals(@"

                                <li>
                                    <a [--Link_URL--] [--Link_Target--] >
                                            <!--SVG*
                                        <i class='-_icon'>[--SVG--]</i>
                                            *SVG-->
                                            <!--Image*
                                        <img class='-_icon' src='[--Image_CA_S--]' />
                                            *Image-->
                                    </a>
                                </li>

                                                            ", DR, _LangSymbol, _LTR);
            }
        }
        #endregion

        #region Save published HTML
        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=12 and 
                    [Lang_ID]=" + Basic.secureInt(_LangID)
                        + (!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"


            DECLARE @ExpirationOnAt_From smalldatetime
            SET @ExpirationOnAt_From =  (
                        SELECT      MIN([From_OnAt]) as [From_OnAt]
                        FROM        [dbo].[CustomSlots_Articles]
                        WHERE       [CustomSlot_ID]=2 and 
                                    [isHPshow]=1 and 
                                    dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                            ,[CustomSlot_ID]
                                                                            ,NULL
                                                                            ,[To_OnAt]
                                                                            ,[isActive]
                                                                            ,1
                                                                            ,@User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,@User_OnAt
                                                                            ,NULL                       )>=0  and 
                                    (
                                        [From_OnAt] is not NULL and 
                                        [From_OnAt] > @User_OnAt 
                                    )
                                        )

            DECLARE @ExpirationOnAt_To smalldatetime
            SET @ExpirationOnAt_To =  (
                        SELECT      MIN([To_OnAt]) as [To_OnAt]
                        FROM        [dbo].[CustomSlots_Articles]
                        WHERE       [CustomSlot_ID]=2 and 
                                    [isHPshow]=1 and 
                                    dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                            ,[CustomSlot_ID]
                                                                            ,[From_OnAt]
                                                                            ,[To_OnAt]
                                                                            ,[isActive]
                                                                            ,1
                                                                            ,@User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,@User_OnAt
                                                                            ,NULL                       )>=0  
                                        )

            DECLARE @ExpirationOnAt smalldatetime
            SET @ExpirationOnAt =  dbo.[DateTime__selectEarlier](   @ExpirationOnAt_From,
                                                                    @ExpirationOnAt_To          )

            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (12
                ,0
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](@ExpirationOnAt)
                ,N'" + Basic.secureStr(varRET) + @"')

                                    ");
        #endregion

        return varRET;
    }

    public string formHTML_ListCategories(object _LangID, object _LTR, object _MembershipTypeID, object _ParentID)
    {
        string varRET = "";

        string str_SQL = "";

        //----------------------

        string str_Temp = "";
        DataSet DS = null;

        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(_LangID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()



            SELECT      ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo]
                        ,*
            FROM        (   SELECT      [ID]
                                        ,dbo.[f_Categories_Name](   [ID]
                                                                    ,@Lang_ID   ) as [Title]
                                        ,dbo.[f_Categories_Description](    [ID]
                                                                            ,@Lang_ID   ) as [Description]
                                        ,dbo.[f_Categories_LinkTxt](    [ID]
                                                                        ,@Lang_ID   ) as [LinkTxt]
                                        ,[List_StructureType_ID]
                                        ,[Type_ID]
                                        ,[bannerH_ext]
                                        ,[bannerV_ext]
                                        ,[isShowInHP]
                                        ,[Order]
                                        ,[Parent_ID]
                                        ,dbo.[f_Categories_isParent]([ID]) as [isParent]
                                        ,dbo.[f_Categories__isShow](    [ID]
                                                                        ,[Parent_ID]
                                                                        ,[From_OnAt]
                                                                        ,[To_OnAt]
                                                                        ,[isActive]
                                                                        ,[isActive_sys]
                                                                        ,[isShowInMenu]
                                                                        ,1
                                                                        ,@User_ID
                                                                        ,@User_MembershipType_ID
                                                                        ,@User_OnAt
                                                                        ,NULL                       ) as [__isShow]
                            FROM        [dbo].[Categories]
                            WHERE       1=1"
                                          + (!Basic.isNULL(_ParentID) ? @" and 
                                        [Parent_ID]=" + Basic.secureInt(_ParentID) : @" and 
                                        [Parent_ID] is NULL") + @" and 
                                        EXISTS (    
                                                    SELECT  top 1 [ID]
                                                    FROM    [dbo].[Articles]
                                                    WHERE   [isActive]=1 and 
                                                            [isActive_sys]=1 and 
                                                            dbo.[f_Categories_BelongsTo](   
                                                                                            dbo.[f_Articles__CategoryID](   [dbo].[Articles].[ID]
                                                                                                                            ,[dbo].[Articles].[Category_ID]
                                                                                                                            ,[dbo].[Articles].[Parent_ID]
                                                                                                                            ,1
                                                                                                                            ,999                            )
                                                                                            ,[dbo].[Categories].[ID]                                            
                                                                                        )=1
                                                )
                        ) AS [_]
            WHERE       [isShowInHP]=1 and 
                        [__isShow]>=0

                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form Banner
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            varRET = "";

            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                #region TXTs
                str_Temp = @"

                    <div class='swiper-slide hov_zoom'>
                            <!--bannerV*
                        <div class='bg'  data-bg='/Photos/Categories/[--ID--]/bannerV/_.[--bannerV_ext--]' data-swiper-parallax='10%'></div>
                            *bannerV-->
                        <div class='overlay'></div>
                        <div class='grid-carousel-title'>
                                <!--Title*
							<h3><a href='[--LinkURL--]' class='ajax'  target='_blank'>[--Title--]</a></h3>
                                *Title-->
							<div class='clearfix'></div>
                                <!--Description*
                            <h4>[--Description--]</h4>
                                *Description-->
                                <!--LinkTxt*
			                <a href='[--LinkURL--]' class='btn ajax  fl-btn   color-bg' ><span>[--LinkTxt--]</span></a>
                                *LinkTxt-->
						</div>
                            <!--*
                        <div class='carousle-item-number'><span>[--RowNo--]</span></div>
                            *-->
                        <div class='carousle-item-dec'></div>
                    </div>

                                    ";

                varRET += formHTML_ListCategories_HTMLvals(str_Temp, DR, _LangID, _LTR);
                #endregion
            }
        }
        #endregion

        #region Save published HTML
        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=1 and 
                    [Lang_ID]=" + Basic.secureInt(_LangID)
                        + (!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"


            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (1
                ,"+(!Basic.isNULL(_ParentID)?Basic.secureInt(_ParentID):"0")+@"
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](NULL)
                ,N'" + Basic.secureStr(varRET) + @"')

                                    ");
        #endregion

        return varRET;
    }
    protected string formHTML_ListCategories_HTMLvals(string _HTML, DataRow _valsDR, object _LanSymbol, object _configLTR)
    {
        string retVal = _HTML;
        #region Vals

        if (_valsDR.Table.Columns.Contains("Title")
            && !Basic.isNULL(_valsDR["Title"]))
        {
            retVal = retVal.Replace("<!--Title*", "")
                            .Replace("*Title-->", "");
            retVal = retVal.Replace("[--Title--]", _valsDR["Title"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Description")
            && !Basic.isNULL(_valsDR["Description"]))
        {
            retVal = retVal.Replace("<!--Description*", "")
                            .Replace("*Description-->", "");
            retVal = retVal.Replace("[--Description--]", _valsDR["Description"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("LinkTxt")
            && !Basic.isNULL(_valsDR["LinkTxt"]))
        {
            retVal = retVal.Replace("<!--LinkTxt*", "")
                            .Replace("*LinkTxt-->", "");
            retVal = retVal.Replace("[--LinkTxt--]", _valsDR["LinkTxt"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("bannerV_ext")
            && !Basic.isNULL(_valsDR["bannerV_ext"]))
        {
            retVal = retVal.Replace("<!--bannerV*", "")
                            .Replace("*bannerV-->", "");

            retVal = retVal.Replace("[--bannerV_ext--]", _valsDR["bannerV_ext"].ToString());
        }

        retVal = retVal.Replace("[--RowNo--]", _valsDR["RowNo"].ToString());
        retVal = retVal.Replace("[--ID--]", _valsDR["ID"].ToString());
        if (Basic.bool_isTrue(_valsDR["isParent"]))
        {
            retVal = retVal.Replace("[--LinkURL--]", Basic.f_URL_addParam("CategoryID", _valsDR["ID"].ToString()));
        }
        else
        {
            retVal = retVal.Replace("[--LinkURL--]", Basic_Common.CategoryLink(_valsDR["ID"], _valsDR["List_StructureType_ID"]));
        }

        #endregion
        return retVal;
    }

    public string formHTML_CategoriesLinks_inList(int _Style, object _LangID, object _MembershipTypeID, object _CategoryID_curr)
    {
        string varRET = "";

        string str_SQL = "";

        //----------------------

        string str_Temp = "";
        DataSet DS = null;

        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(_LangID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()




            DECLARE @Current_Parent_ID bigint
            SET @Current_Parent_ID=dbo.[f_Categories_ParentID](" + Basic.secureInt(_CategoryID_curr) + @") 




            SELECT      ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo]
                        ,*
            FROM        (   SELECT      [ID]
                                        ,dbo.[f_Categories_Name](   [ID]
                                                                    ,@Lang_ID   ) as [Title]
                                        ,dbo.[f_Categories_Description](    [ID]
                                                                            ,@Lang_ID   ) as [Description]
                                        ,dbo.[f_Categories_LinkTxt](    [ID]
                                                                        ,@Lang_ID   ) as [LinkTxt]
                                        ,[List_StructureType_ID]
                                        ,[Type_ID]
                                        ,[bannerH_ext]
                                        ,[bannerV_ext]
                                        ,[isShowInHP]
                                        ,[Order]
                                        ,[Parent_ID]
                                        ,dbo.[f_Categories__isShow](    [ID]
                                                                        ,[Parent_ID]
                                                                        ,[From_OnAt]
                                                                        ,[To_OnAt]
                                                                        ,[isActive]
                                                                        ,[isActive_sys]
                                                                        ,[isShowInMenu]
                                                                        ,1
                                                                        ,@User_ID
                                                                        ,@User_MembershipType_ID
                                                                        ,@User_OnAt
                                                                        ,NULL                       ) as [__isShow]
                            FROM        [dbo].[Categories]
                        ) AS [_]
            WHERE       (
                            (   @Current_Parent_ID is NULL and 
                                [Parent_ID] is NULL             )
                            or 
                            (   @Current_Parent_ID is not NULL and 
                                [Parent_ID]=@Current_Parent_ID          )
                        ) and 
                        [isShowInHP]=1 and 
                        [__isShow]>=0


                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form HTML
        if (!Basic.f_DS_isEmpty(DS))
        {
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                varRET += formHTML_CategoriesLinks_inList_HTML(1, DR, _CategoryID_curr);
            }
        }
        #endregion

        #region Save published HTML
        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=3 and 
                    [Lang_ID]=" + Basic.secureInt(_LangID)
                        + (!Basic.isNULL(_CategoryID_curr)?@" and 
                    [rel_ID]="+Basic.secureInt(_CategoryID_curr):@" and 
                    [rel_ID]=0")
                        + (!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"


            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (3
                ," + (!Basic.isNULL(_CategoryID_curr) ? Basic.secureInt(_CategoryID_curr) : "0") + @"
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](NULL)
                ,N'" + Basic.secureStr(varRET) + @"')

                                    ");
        #endregion

        return varRET;
    }
    protected string formHTML_CategoriesLinks_inList_HTML(int _Style, DataRow _DR, object _CategoryID_curr)
    {
        string varRet = "";
        varRet += @"

            <a [--href--] class='gallery-filter ajax [--currClass--]' data-filter='.web-design'>" + _DR["Title"].ToString() + @"</a>

                ";
        varRet = varRet.Replace("[--href--]", "href='[--List-URL--]'");
        varRet = varRet.Replace("[--List-URL--]", Basic_Common.CategoryLink(_DR["ID"], _DR["List_StructureType_ID"]));
        varRet = varRet.Replace("[--currClass--]", Convert.ToInt32(_DR["ID"]) == Convert.ToInt32(_CategoryID_curr) ? "gallery-filter-active" : "");

        return varRet;
    }

    public string formHTML_ListArticles(int _Type, object _LangID, object _LangSymb, object _LTR, object _MembershipTypeID, object _CategoryID)
    {
        string varRET = "";

        string str_SQL = "";

        //----------------------

        string str_Temp = "";
        DataSet DS = null;

        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(_LangID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

            DECLARE @Category_ID bigint
            SET @Category_ID=" + Basic.secureInt(_CategoryID) + @"

            DECLARE @Category__ui_showVisited bigint
            SET @Category__ui_showVisited = (   SELECT  [ui_showVisited]
                                                FROM    [dbo].[Categories]
                                                WHERE   [ID]=@Category_ID   )

            DECLARE @Category__ui_showQuizesDone bigint
            SET @Category__ui_showQuizesDone = (    SELECT  [ui_showQuizesDone]
                                                    FROM    [dbo].[Categories]
                                                    WHERE   [ID]=@Category_ID       )
            






            SELECT      ROW_NUMBER() OVER (ORDER BY [From_OnAt] desc) as [RowNo]
                        ,*
                        ,@User_ID as [User_ID]
                        ,@User_MembershipType_ID as [User_MembershipType_ID]
                        ,CAST(@Category__ui_showVisited as int) as [Category__ui_showVisited]
                        ,CAST(@Category__ui_showQuizesDone as int) as [Category__ui_showQuizesDone]
            FROM        (   SELECT      [ID]
                                        ,dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
                                        ,dbo.[f_Articles_Description]([ID],@Lang_ID) as [Description]
                                        ,[Image_ext]
                                        ,[List_Image_ext]
                                        ,[Shows]
                                        ,[Clicks]
                                        ,[Weight]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[Status]
                                        ,[Category_ID]
                                        ,[Parent_ID]
                                        ,[isActive]
                                        ,[KeyWords]
                                        ,[Order]
                                        ,[isShowInMaster]
                                        ,[isDirectItems]
                                        ,[by_Admin_Id]
                                        ,0 as [*Type]
                                        ,CASE
                                            WHEN [isDirectItems]=1 THEN dbo.[f_Articles__LinkTarget]([ID])
                                            ELSE NULL 
                                            END as [Link_Target]
                                        ,CASE
                                            WHEN [isDirectItems]=1 THEN dbo.[f_Articles__LinkURL]([ID])
                                            WHEN [isDirectItems]=0 THEN '../Content-Gallery/?ArticleID='+CAST([ID] as varchar(20))
                                            ELSE NULL 
                                            END as [Link_URL]
                                        ,dbo.[f_Articles__isShow](  [ID]
                                                                    ,[From_OnAt]
                                                                    ,[To_OnAt]
                                                                    ,[Status]
                                                                    ,[Category_ID]
                                                                    ,[Parent_ID]
                                                                    ,[isActive]
                                                                    ,[isActive_sys]
                                                                    ,[Order]
                                                                    ,1
                                                                    ,@User_ID
                                                                    ,@User_MembershipType_ID
                                                                    ,@User_OnAt
                                                                    ,1
                                                                    ,NULL
                                                                    ,1
                                                                    ,1              ) as [__isShow]
                            FROM        [dbo].[Articles]
                            WHERE       1=1"
                                            + (!Basic.isNULL(_CategoryID) ? @" and 
                                        dbo.[f_Categories_BelongsTo](   [Category_ID]
                                                                        ,@Category_ID   )=1 " : "") + @"
                        ) AS [_]
            WHERE       [__isShow]>=0



                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form HTML
        if (!Basic.f_DS_isEmpty(DS))
        {
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                varRET += formHTML_ListArticles_HTML(_Type, DR, _LangSymb, _LTR);
            }
        }
        #endregion

        #region Save published HTML
        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=2 and 
                    [Lang_ID]=" + Basic.secureInt(_LangID)
                        + (!Basic.isNULL(_CategoryID) ? @" and 
                    [rel_ID]=" + Basic.secureInt(_CategoryID) : @" and 
                    [rel_ID]=0")
                        + (!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"




            DECLARE @ExpirationOnAt_From smalldatetime
            SET @ExpirationOnAt_From =  (
                        SELECT      MIN([From_OnAt]) as [From_OnAt]
                        FROM        (   SELECT      [From_OnAt]
                                                    ,dbo.[f_Articles__isShow](  [ID]
                                                                                ,NULL
                                                                                ,[To_OnAt]
                                                                                ,[Status]
                                                                                ,[Category_ID]
                                                                                ,[Parent_ID]
                                                                                ,[isActive]
                                                                                ,[isActive_sys]
                                                                                ,[Order]
                                                                                ,1
                                                                                ,@User_ID
                                                                                ,@User_MembershipType_ID
                                                                                ,@User_OnAt
                                                                                ,1
                                                                                ,NULL
                                                                                ,1
                                                                                ,1              ) as [__isShow]
                                        FROM        [dbo].[Articles]
                                        WHERE       1=1  and 
                                                    (
                                                        [From_OnAt] is not NULL and 
                                                        [From_OnAt] > @User_OnAt 
                                                    )"
                                                        + (!Basic.isNULL(_CategoryID) ? @" and 
                                                    dbo.[f_Categories_BelongsTo](   [Category_ID]
                                                                                    ," + Basic.secureInt(_CategoryID) + @"  )=1 " : "") + @"
                                    ) AS [_]
                        WHERE       [__isShow]>=0
                                        )




            DECLARE @ExpirationOnAt_To smalldatetime
            SET @ExpirationOnAt_To =  (
                        SELECT      MIN([To_OnAt]) as [To_OnAt]
                        FROM        (   SELECT      [To_OnAt]
                                                    ,dbo.[f_Articles__isShow](  [ID]
                                                                                ,[From_OnAt]
                                                                                ,[To_OnAt]
                                                                                ,[Status]
                                                                                ,[Category_ID]
                                                                                ,[Parent_ID]
                                                                                ,[isActive]
                                                                                ,[isActive_sys]
                                                                                ,[Order]
                                                                                ,1
                                                                                ,@User_ID
                                                                                ,@User_MembershipType_ID
                                                                                ,@User_OnAt
                                                                                ,1
                                                                                ,NULL
                                                                                ,1
                                                                                ,1              ) as [__isShow]
                                        FROM        [dbo].[Articles]
                                        WHERE       1=1"
                                                        + (!Basic.isNULL(_CategoryID) ? @" and 
                                                    dbo.[f_Categories_BelongsTo](   [Category_ID]
                                                                                    ," + Basic.secureInt(_CategoryID) + @"  )=1 " : "") + @"
                                    ) AS [_]
                        WHERE       [__isShow]>=0
                                        )




            DECLARE @ExpirationOnAt smalldatetime
            SET @ExpirationOnAt =  dbo.[DateTime__selectEarlier](   @ExpirationOnAt_From,
                                                                    @ExpirationOnAt_To          )


            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (2
                ," + (!Basic.isNULL(_CategoryID) ? Basic.secureInt(_CategoryID) : "0") + @"
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](@ExpirationOnAt)
                ,N'" + Basic.secureStr(varRET) + @"')

                                    ");
        #endregion

        return varRET;
    }
    protected string formHTML_ListArticles_HTML(int _Type, DataRow _DR, object _LangSymb, object _LTR)
    {
        string varRET = "";
        string str_Temp = "";

        if (_Type == 1)
        {
            //Grid
            str_Temp = @"

            <div id='article_[--Article_ID--]' class='gallery-item  photo  [--FirstItem-Class--]'>
                <div class='grid-item-holder hov_zoom'>
                        <!--Image*
                    <img  src='[--ListImage__--]'>
                        *Image-->
                    <div class='grid-det'>
                            <!--Image*
					    <a href='[--Image__--]' class='grid-media-zoom  image-popup'><i class='far fa-search'></i></a>
                            *Image-->
                            <!--Description*
		                <div class='grid-det_category'><a [--Link_URL--] [--Link_Target--] class='ajax'>[--Description--]</a></div>
                            *Description-->
                            <!--Title*
                        <div class='grid-det-item'>
                            <a [--Link_URL--] [--Link_Target--] class='ajax grid-det_link'>
                                [--Title--]
                                <i class='fal fa-long-arrow-right'></i>
                                <div class='__userArticleStatus -_Type" + _Type.ToString() + @"'>
                                    <div class='lds-ripple'><div></div><div></div></div>
                                </div>
                            </a>
                        </div>
                            *Title-->
                    </div>
                </div>
            </div>

                    ";
            //<!--<div class='-_Status -_" + _Type.ToString()+@"'>"+"<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"check\" class=\"svg-inline--fa fa-check fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z\"></path></svg>"+ @"</div>-->
        }
        else if (_Type == 2)
        {
            //Details
            str_Temp += @"            

            <div id='article_[--Article_ID--]' class='gallery-item product type-product post-319 status-publish last instock product_cat-desserts product_cat-starter product_tag-main-dishes product_tag-starter has-post-thumbnail shipping-taxable purchasable product-type-simple'>
            <div class='grid-item-holder hov_zoom'>
                    <!--Image*
                <div class='grid-post-media fl-wrap'>
	                <a href='[--Image__--]' class='box-media-zoom   image-popup'><i class='fal fa-search'></i></a>
		            <a [--Link_URL--] [--Link_Target--]  class='ajax'>
	                <img width='800' height='560' src='[--ListImage__--]' class='attachment-woocommerce_thumbnail size-woocommerce_thumbnail' alt='' loading='lazy' srcset='[--Image__--] 800w, [--Image__--] 300w, [--Image__--] 768w' sizes='(max-width: 800px) 100vw, 800px' />	</a>
	            </div>
                    *Image-->
	            <div class='post-det fl-wrap'>
                        <!--Title*
	                <h3><a [--Link_URL--] [--Link_Target--] class='ajax'>[--Title--]</a></h3>
                    <div class='__userArticleStatus -_Type" + _Type.ToString() + @"'>
                        <div class='lds-ripple'><div></div><div></div></div>
                    </div>
                        *Title-->
                        <!--Description*
		            <p>[--Description--]</p>
                        *Description-->
		            <div class='grid-item_price'>	
	                    <span class='price'>
                        <span class='woocommerce-Price-amount amount'>
                        <bdi>
                        <span class='woocommerce-Price-currencySymbol'>
                                <!--From_OnAt*
                            <table border=0 cellpadding=0 cellspacing=0>
                            <tr>
                            <td><i class='fa fa-calendar'></i></td>
                            <td>&nbsp;</td>
                            <td>[--From_On--]</td>
                            </tr>
                            </table>
                                *From_OnAt-->
                        </span>
                        </bdi>
                        </span>
                        </span>	
                            <!--//Link*
	                    <a [--Link_URL--] [--Link_Target--]  data-quantity='1' class='button product_type_simple add_to_cart_button ajax_add_to_cart add_cart ajax' data-product_id='319' data-product_sku='' aria-label='[--Link_Txt--]' rel='nofollow'>[--Link_Txt--]</a>
                            *//Link-->
	                </div>	
                </div>
            </div>
            </div>

                        ";
            //<!--<div class='-_Status -_" + _Type.ToString() + @"'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"check\" class=\"svg-inline--fa fa-check fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z\"></path></svg>" + @"</div>-->
        }
        else if (_Type == 3)
        {
            //Carousel
            str_Temp = @"


            <div id='article_[--Article_ID--]' class='swiper-slide hov_zoom'>
                    <!--Image*
                <img  src='[--Image__--]'   alt=''>
				<a href='[--Image__--]' class='box-media-zoom   popup-image'><i class='fal fa-search'></i></a>
                    *Image-->
				<span class='slide-numb'><a [--Link_URL--] [--Link_Target--] class='ajax'><i class='fa fa-arrow-circle-left'></i></a></span>
				<div class='show-info'>
                        <!--
                    <span>Info</span>
                        -->
                    <div class='tooltip-info'>
                            <!--Title*
                        <h5>[--Title--]</h5>
                        <div class='__userArticleStatus -_Type" + _Type.ToString() + @"'>
                            <div class='lds-ripple'><div></div><div></div></div>
                        </div>
                            *Title-->
                            <!--Description*
                        <p>[--Description--]</p>
                            *Description-->
                    </div>
                </div>										        
            </div>

            
                    ";
            //<!--<div class='-_Status -_" + _Type.ToString() + @"'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"check\" class=\"svg-inline--fa fa-check fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z\"></path></svg>" + @"</div>-->
        }

        str_Temp += (                        
                        Basic.bool_isTrue(_DR["Category__ui_showVisited"])
                        ||
                        Basic.bool_isTrue(_DR["Category__ui_showQuizesDone"])
                        ?
                        @"
                            <script>
                                $(function(){
                                    List__getShow_UserArticleStatus(" + _DR["ID"].ToString() + "," + (_DR["User_MembershipType_ID"]!=Convert.DBNull?_DR["User_MembershipType_ID"].ToString():"0") + "," + _DR["Category__ui_showVisited"].ToString() + "," + _DR["Category__ui_showQuizesDone"].ToString() + "," + _Type.ToString() + @");
                                });
                            </script>
                        "
                        :
                        ""
                );

        varRET += Basic_Common.HTMLvals(str_Temp, _DR, _LangSymb, _LTR);
        varRET = varRET.Replace("[--FirstItem-Class--]", Convert.ToInt32(_DR["RowNo"]) == 1 ? "Xgallery-item-second" : "");

        
        return varRET;
    }

    public string[] formHTML_HomepageSlider(object _LangID, object _LangSymb, object _LTR, object _MembershipTypeID, object _LinkTxt)
    {
        string []varRET = new string[2];

        string str_SQL = "";

        //----------------------

        string str_Temp = "";
        DataSet DS = null;


        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(_LangID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()



            SELECT      [ID]
                        ,NULL as [subTitle]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID],@Lang_ID) as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID],@Lang_ID) as [Description]
                        ,dbo.[f_CustomSlotsArticles_Content]([ID],@Lang_ID) as [Content]
                        ,dbo.[f_CustomSlotsArticles_LinkTxt]([ID],@Lang_ID) as [LinkTxt]
                        ,[Image_ext] as [Image_ext_CA]
                        ,NULL as [Image_ext]
                        ,NULL as [List_Image_ext]
                        ,[Link_URL]
                        ,[Link_Target]
                        ,[From_OnAt]
                        ,NULL as [isShowInMaster]
                        ,NULL as [*Type]
            FROM        (   SELECT  *
                                    ,dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                            ,[CustomSlot_ID]
                                                                            ,[From_OnAt]
                                                                            ,[To_OnAt]
                                                                            ,[isActive]
                                                                            ,1
                                                                            ,@User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,@User_OnAt
                                                                            ,NULL                       ) as [__isShow]
                            FROM    [dbo].[CustomSlots_Articles]
                            WHERE   [CustomSlot_ID]=11 
                        ) AS [_]
            WHERE       [__isShow]>=0
                        
            UNION
                        
            SELECT      [ID]
                        ,dbo.[f_Categories_FullName]([__CategoryID],@Lang_ID) as [subTitle]
                        ,dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
                        ,dbo.[f_Articles_Description]([ID],@Lang_ID) as [Description]
                        ,NULL as [Content]
                        ,N'" + Basic.secureStr(_LinkTxt) + @"' as [LinkTxt]
                        ,NULL as [Image_ext_CA]
                        ,[Image_ext] as [Image_ext]
                        ,[List_Image_ext]
                        ,CASE
                            WHEN [isDirectItems]=1 THEN '../Content-Video/?ArticleID='+CAST([ID] as varchar(20))
                            WHEN [isDirectItems]=0 THEN '../Content-Gallery/?ArticleID='+CAST([ID] as varchar(20))
                            ELSE NULL 
                            END as [Link_URL]
                        ,NULL as [Link_Target]
                        ,[From_OnAt]
                        ,[isShowInMaster]
                        ,0 as [*Type]
            FROM        (   SELECT      *
                                        ,dbo.[f_Articles__CategoryID](  [ID]
                                                                        ,[Category_ID]
                                                                        ,[Parent_ID]
                                                                        ,1
                                                                        ,999            ) as [__CategoryID]
                                        ,dbo.[f_Articles__isShow](  [ID]
                                                                    ,[From_OnAt]
                                                                    ,[To_OnAt]
                                                                    ,[Status]
                                                                    ,[Category_ID]
                                                                    ,[Parent_ID]
                                                                    ,[isActive]
                                                                    ,[isActive_sys]
                                                                    ,[Order]
                                                                    ,1
                                                                    ,@User_ID
                                                                    ,@User_MembershipType_ID
                                                                    ,@User_OnAt
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL                       ) as [__isShow]
                            FROM        (   SELECT  [Article_ID]
                                                    ,[Order] as [CustomSlots_Order]
                                            FROM    [dbo].[CustomSlots-Articles-Refs]
                                            WHERE   [CustomSlot_ID]=11 and 
                                                    dbo.[f_CustomSlotsArticlesRefs__isShow](    [ID]
                                                                                                ,[Article_ID]
                                                                                                ,[From_OnAt]
                                                                                                ,[To_OnAt]
                                                                                                ,[isActive]
                                                                                                ,1
                                                                                                ,@User_ID
                                                                                                ,@User_MembershipType_ID
                                                                                                ,@User_OnAt
                                                                                                ,1                      )>=0 
                                        ) AS [CustomSlots-Articles-Refs]
                                        INNER JOIN dbo.Articles  
                                            ON [CustomSlots-Articles-Refs].[Article_ID] = dbo.[Articles].[ID]
                        ) AS [_]
            WHERE       [__isShow]>=0
                        
            ORDER BY    [From_OnAt] desc

                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form Banner
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            varRET[0]="";
            varRET[1]="";

            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                #region IMGs
                str_Temp = @"
                    
                    <div class='swiper-slide'>
                            <!--Image_CA*
                        <div class='bg'  data-bg='[--Image_CA__--]' data-swiper-parallax='20%'></div>
                            *Image_CA-->
                            <!--Image*
                        <div class='bg'  data-bg='[--Image__--]' data-swiper-parallax='20%'></div>
                            *Image-->
                        <div class='overlay'></div>
                    </div>

                                    ";

                varRET[0] += Basic_Common.HTMLvals(str_Temp, DR, _LangSymb, _LTR);
                #endregion

                #region TXTs
                str_Temp = @"

                    <div class='swiper-slide'>
                        <div class='half-hero-wrap'>

                                <!--subTitle*
							<div class='hhw_header'>[--subTitle--]</div>
                                *subTitle-->

                                <!--Description*
							<h3>[--Description--]</h3>
                                *Description-->

                                <!--Title*
							<h1>[--Title--]</h1>
                                *Title-->

                                <!--Content*
							<h4>[--Content--]</h4>
                                *Content-->

							<div class='clearfix'></div>

                                <!--Link*
			                <a [--Link_URL--] target=_blank [--Link_Target--] class='btn ajax  fl-btn color-bg' ><span>[--Link_Txt--]</span></a>
                                *Link-->

						</div>
                    </div>

                                    ";

                varRET[1] += Basic_Common.HTMLvals(str_Temp, DR, _LangSymb, _LTR);
                #endregion
            }
        }
        #endregion


        #region Save published HTML
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(_LangID) ? Basic.secureInt(_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type] in (21,22) and 
                    [Lang_ID]=" + Basic.secureInt(_LangID) + @" and 
                    [rel_ID]=0"
                            + (!Basic.isNULL(_MembershipTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(_MembershipTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"




            DECLARE @ExpirationOnAt_From smalldatetime
            SET @ExpirationOnAt_From =  (
                        SELECT      MIN([From_OnAt]) as [From_OnAt]
                        FROM        (                        
                                        SELECT      [From_OnAt]
                                        FROM        (   SELECT  [From_OnAt]
                                                                ,dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                                                        ,[CustomSlot_ID]
                                                                                                        ,NULL
                                                                                                        ,[To_OnAt]
                                                                                                        ,[isActive]
                                                                                                        ,1
                                                                                                        ,@User_ID
                                                                                                        ,@User_MembershipType_ID
                                                                                                        ,@User_OnAt
                                                                                                        ,NULL                       ) as [__isShow]
                                                        FROM    [dbo].[CustomSlots_Articles]
                                                        WHERE   [CustomSlot_ID]=11 
                                                    ) AS [_]
                                        WHERE       (
                                                        [From_OnAt] is not NULL and 
                                                        [From_OnAt] > @User_OnAt 
                                                    ) and 
                                                    [__isShow]>=0
                        
                                        UNION
                        
                                        SELECT      [From_OnAt]
                                        FROM        (   SELECT      [From_OnAt]
                                                                    ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                                    ,[Category_ID]
                                                                                                    ,[Parent_ID]
                                                                                                    ,1
                                                                                                    ,999            ) as [__CategoryID]
                                                                    ,dbo.[f_Articles__isShow](  [ID]
                                                                                                ,NULL
                                                                                                ,[To_OnAt]
                                                                                                ,[Status]
                                                                                                ,[Category_ID]
                                                                                                ,[Parent_ID]
                                                                                                ,[isActive]
                                                                                                ,[isActive_sys]
                                                                                                ,[Order]
                                                                                                ,1
                                                                                                ,@User_ID
                                                                                                ,@User_MembershipType_ID
                                                                                                ,@User_OnAt
                                                                                                ,NULL
                                                                                                ,NULL
                                                                                                ,NULL
                                                                                                ,NULL                       ) as [__isShow]
                                                        FROM        (   SELECT  [Article_ID]
                                                                                ,[Order] as [CustomSlots_Order]
                                                                        FROM    [dbo].[CustomSlots-Articles-Refs]
                                                                        WHERE   [CustomSlot_ID]=11 and 
                                                                                (
                                                                                    [From_OnAt] is not NULL and 
                                                                                    [From_OnAt] > @User_OnAt 
                                                                                ) and 
                                                                                dbo.[f_CustomSlotsArticlesRefs__isShow](    [ID]
                                                                                                                            ,[Article_ID]
                                                                                                                            ,NULL
                                                                                                                            ,[To_OnAt]
                                                                                                                            ,[isActive]
                                                                                                                            ,1
                                                                                                                            ,@User_ID
                                                                                                                            ,@User_MembershipType_ID
                                                                                                                            ,@User_OnAt
                                                                                                                            ,1                      )>=0 
                                                                    ) AS [CustomSlots-Articles-Refs]
                                                                    INNER JOIN dbo.Articles  
                                                                        ON [CustomSlots-Articles-Refs].[Article_ID] = dbo.[Articles].[ID]
                                                        WHERE       (
                                                                        [From_OnAt] is not NULL and 
                                                                        [From_OnAt] > @User_OnAt 
                                                                    )
                                                    ) AS [_]
                                        WHERE       (
                                                        [From_OnAt] is not NULL and 
                                                        [From_OnAt] > @User_OnAt 
                                                    ) and 
                                                    [__isShow]>=0
                                    ) AS [_]
                                        )




            DECLARE @ExpirationOnAt_To smalldatetime
            SET @ExpirationOnAt_To =  (                        
                        SELECT      MIN([To_OnAt]) as [To_OnAt]
                        FROM        (                        
                                        SELECT      [To_OnAt]
                                        FROM        (   SELECT  [To_OnAt]
                                                                ,dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                                                        ,[CustomSlot_ID]
                                                                                                        ,[From_OnAt]
                                                                                                        ,[To_OnAt]
                                                                                                        ,[isActive]
                                                                                                        ,1
                                                                                                        ,@User_ID
                                                                                                        ,@User_MembershipType_ID
                                                                                                        ,@User_OnAt
                                                                                                        ,NULL                       ) as [__isShow]
                                                        FROM    [dbo].[CustomSlots_Articles]
                                                        WHERE   [CustomSlot_ID]=11 
                                                    ) AS [_]
                                        WHERE       [__isShow]>=0
                        
                                        UNION
                        
                                        SELECT      [To_OnAt]
                                        FROM        (   SELECT      [To_OnAt]
                                                                    ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                                    ,[Category_ID]
                                                                                                    ,[Parent_ID]
                                                                                                    ,1
                                                                                                    ,999            ) as [__CategoryID]
                                                                    ,dbo.[f_Articles__isShow](  [ID]
                                                                                                ,[From_OnAt]
                                                                                                ,[To_OnAt]
                                                                                                ,[Status]
                                                                                                ,[Category_ID]
                                                                                                ,[Parent_ID]
                                                                                                ,[isActive]
                                                                                                ,[isActive_sys]
                                                                                                ,[Order]
                                                                                                ,1
                                                                                                ,@User_ID
                                                                                                ,@User_MembershipType_ID
                                                                                                ,@User_OnAt
                                                                                                ,NULL
                                                                                                ,NULL
                                                                                                ,NULL
                                                                                                ,NULL                       ) as [__isShow]
                                                        FROM        (   SELECT  [Article_ID]
                                                                                ,[Order] as [CustomSlots_Order]
                                                                        FROM    [dbo].[CustomSlots-Articles-Refs]
                                                                        WHERE   [CustomSlot_ID]=11 and 
                                                                                dbo.[f_CustomSlotsArticlesRefs__isShow](    [ID]
                                                                                                                            ,[Article_ID]
                                                                                                                            ,[From_OnAt]
                                                                                                                            ,[To_OnAt]
                                                                                                                            ,[isActive]
                                                                                                                            ,1
                                                                                                                            ,@User_ID
                                                                                                                            ,@User_MembershipType_ID
                                                                                                                            ,@User_OnAt
                                                                                                                            ,1                      )>=0 
                                                                    ) AS [CustomSlots-Articles-Refs]
                                                                    INNER JOIN dbo.Articles  
                                                                        ON [CustomSlots-Articles-Refs].[Article_ID] = dbo.[Articles].[ID]
                                                    ) AS [_]
                                        WHERE       [__isShow]>=0
                                    ) AS [_]
                                        )




            DECLARE @ExpirationOnAt smalldatetime
            SET @ExpirationOnAt =  dbo.[DateTime__selectEarlier](   @ExpirationOnAt_From,
                                                                    @ExpirationOnAt_To          )


            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (21
                ,0
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](@ExpirationOnAt)
                ,N'" + Basic.secureStr(varRET[0]) + @"')


            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (22
                ,0
                ," + Basic.secureInt(_LangID) + @"
                ," + (!Basic.isNULL(_MembershipTypeID) ? Basic.secureInt(_MembershipTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](@ExpirationOnAt)
                ,N'" + Basic.secureStr(varRET[1]) + @"')

                                    ");
        }
        #endregion

        return varRET;
    }

}

