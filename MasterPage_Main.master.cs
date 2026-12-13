using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage_Main : BASE_MasterPage
{
    public string str_UpperBanner = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        Page_PreLoad(null, null);
        ((MasterPage)this.Master).Load();
        formContent();

        #region Mirror Data
        str_ContactInfo_Main = ((MasterPage)this.Master).str_ContactInfo_Main;
        str_ContactInfo_Page = ((MasterPage)this.Master).str_ContactInfo_Page;
        str_Langs_Nav = ((MasterPage)this.Master).str_Langs_Nav;
        str_Menu_ContactUs = ((MasterPage)this.Master).str_Menu_ContactUs;
        str_SocialInfo = ((MasterPage)this.Master).str_SocialInfo;
        str_Menu_Upper = ((MasterPage)this.Master).str_Menu_Upper;
        str_Menu_Sticky = ((MasterPage)this.Master).str_Menu_Sticky;
        #endregion
    }

    public void formContent()
    {
        string str_CatIDs = "";

        //----------------------
        string str_URL = Request.RawUrl;
        string str_ArticleID = Basic.f_URL_getParam(str_URL, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(str_URL, "CategoryID");
        string str_Srch = HttpContext.Current.Server.UrlDecode(Basic.f_URL_getParam(str_URL, "Srch"));
        //---------------------

        
        DataSet DS = null;
        DS = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()



            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                        ,dbo.[f_CustomSlotsArticles_Content]([ID]," + config_Lang_ID.ToString() + @") as [Content]
                        ,dbo.[f_CustomSlotsArticles_LinkTxt]([ID]," + config_Lang_ID.ToString() + @") as [LinkTxt]
                        ,[CustomSlot_ID]
                        ,[hasImage]
                        ,[SVG]
                        ,[Link_URL]
                        ,[Link_Target]
                        ,NULL as [*Type]
                        ,[__isShow]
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
            ORDER BY    [Order] asc

                                        ");


        #region Form Banner
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            str_UpperBanner = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_UpperBanner += Basic_Common.HTMLvals(ui_UpperBanner_Template.InnerHtml,DR,config_Lang_Symb, config_LTR);

                #region //Vals
                /*
                str_UpperBanner = str_UpperBanner.Replace("--ID--", DR["ID"].ToString());

                if (!Basic.isNULL(DR["Link_URL"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Link*", "")
                                                        .Replace("*Link-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("[--Link_URL--]", DR["Link_URL"].ToString());
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("[--Link_URL--]", "");
                }
                if (!Basic.isNULL(DR["LinkTxt"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Link_Txt*", "")
                                                        .Replace("*Link_Txt-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("--Link_Txt--", DR["LinkTxt"].ToString());
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("--Link_Txt--", "");
                }
                str_UpperBanner = str_UpperBanner       .Replace("[--Link_Target--]", Basic.bool_isTrue(DR["Link_Target"]) ? " target=_blank " : "");


                if (Basic.bool_isTrue(DR["hasImage"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Image*", "")
                                                        .Replace("*Image-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("--Image_S--", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/S.png")
                                                        .Replace("--Image_M--", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/M.png")
                                                        .Replace("--Image_L--", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/L.png");
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("--Image_S--", "")
                                                        .Replace("--Image_M--", "")
                                                        .Replace("--Image_L--", "");
                }

                if (!Basic.isNULL(DR["Title"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Title*", "")
                                                        .Replace("*Title-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("--Title--", DR["Title"].ToString());
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("--Title--", "");
                }


                if (!Basic.isNULL(DR["Description"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Description*", "")
                                                        .Replace("*Description-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("--Description--", DR["Description"].ToString());
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("--Description--", "");
                }

                if (!Basic.isNULL(DR["Content"]))
                {
                    str_UpperBanner = str_UpperBanner   .Replace("<!--Content*", "")
                                                        .Replace("*Content-->", "");
                    str_UpperBanner = str_UpperBanner   .Replace("--Content--", DR["Content"].ToString());
                }
                else
                {
                    str_UpperBanner = str_UpperBanner   .Replace("--Content--", "");
                }

                str_UpperBanner = str_UpperBanner       .Replace("--Dir--", config_LTR ? "right" : "left");
                */
                #endregion
            }
        }
        #endregion
    }
}
