using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Categories_Default : __Content
{
    public string ival_Banner = null;

    protected void Page_Load(object sender, EventArgs e)
    {

        formContent();
    }
    public void formContent()
    {
        string str_SQL = "";
        string str_Temp = "";
        DataSet DS = null;

        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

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
                                        ,dbo.[f_Categories__isShow](    [ID]
                                                                        ,[Parent_ID]
                                                                        ,[From_OnAt]
                                                                        ,[To_OnAt]
                                                                        ,[isActive]
                                                                        ,[isShowInMenu]
                                                                        ,1
                                                                        ,@User_ID
                                                                        ,@User_MembershipType_ID
                                                                        ,@User_OnAt
                                                                        ,NULL                       ) as [__isShow]
                            FROM        [dbo].[Categories]
                        ) AS [_]
            WHERE       [isShowInHP]=1 and 
                        [__isShow]>=0

                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Form Banner
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            ival_Banner = "";

            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                #region TXTs
                str_Temp = @"

                    <div class='swiper-slide hov_zoom'>
                            <!--bannerV*
                        <div class='bg'  data-bg='../../Photos/Categories/[--ID--]/bannerV/_.[--bannerV_ext--]' data-swiper-parallax='10%'></div>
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

                ival_Banner += HTMLvals(str_Temp, DR, config_Lang_Symb, config_LTR);
                #endregion
            }
        }
        #endregion
    }

    static protected string HTMLvals(string _HTML, DataRow _valsDR, object _LanSymbol, object _configLTR)
    {
        string retVal = _HTML;
        #region Vals
        
        if (_valsDR.Table.Columns.Contains("Title")
            && !Basic.isNULL(_valsDR["Title"]))
        {
            retVal = retVal .Replace("<!--Title*", "")
                            .Replace("*Title-->", "");
            retVal = retVal .Replace("[--Title--]", _valsDR["Title"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Description")
            && !Basic.isNULL(_valsDR["Description"]))
        {
            retVal = retVal .Replace("<!--Description*", "")
                            .Replace("*Description-->", "");
            retVal = retVal .Replace("[--Description--]", _valsDR["Description"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("LinkTxt")
            && !Basic.isNULL(_valsDR["LinkTxt"]))
        {
            retVal = retVal .Replace("<!--LinkTxt*", "")
                            .Replace("*LinkTxt-->", "");
            retVal = retVal .Replace("[--LinkTxt--]", _valsDR["LinkTxt"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("bannerV_ext")
            && !Basic.isNULL(_valsDR["bannerV_ext"]))
        {
            retVal = retVal .Replace("<!--bannerV*", "")
                            .Replace("*bannerV-->", "");

            retVal = retVal .Replace("[--bannerV_ext--]", _valsDR["bannerV_ext"].ToString());
        }

        retVal = retVal.Replace("[--RowNo--]", _valsDR["RowNo"].ToString());
        retVal = retVal.Replace("[--ID--]", _valsDR["ID"].ToString());
        retVal = retVal.Replace("[--LinkURL--]", "../List/?CategoryID=" + _valsDR["ID"].ToString());

        #endregion
        return retVal;
    }
}