using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ContactUs_Default : BASE_Page
{
    public string ival_ContactInfo;
    public string ival_SocialMedia;
    public Basic_Common ref_Basic_Common = new Basic_Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
        Load();
    }

    public void Load()
    {
        formContent();
    }

    protected void formContent()
    {
        string str_SQL = "";
        DataSet DS = null;

        #region SQL
        str_SQL = "";
        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(config_Lang_ID) ? Basic.secureInt(config_Lang_ID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        #region Social media
        str_SQL += @"

            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID],@Lang_ID) as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID],@Lang_ID) as [Description]
                        ,[CustomSlot_ID]
                        ,[Image_ext]
                        ,[SVG]
                        ,[Link_URL]
                        ,[Link_Target]
                        ,NULL as [*Type]
            FROM        [dbo].[CustomSlots_Articles]
            WHERE       [CustomSlot_ID]=1 and 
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

        #region Social media
        str_SQL += @"

            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID],@Lang_ID) as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID],@Lang_ID) as [Description]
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

        #region Form Contact Info
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            ival_ContactInfo = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                ival_ContactInfo += Basic_Common.HTMLvals(@"

                                <li>
                                        <!--Title*
                                    <span>[--Title--] :</span> 
                                        *Title-->
                                        <!--Description*
                                    <a [--Link_URL--] [--Link_Target--]>
                                        [--Description--]
                                    </a>
                                        *Description-->
                                </li>

                                                            ", DR, config_Lang_Symb, config_LTR);
            }
        }
        #endregion

        #region Form Social Media
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            ival_SocialMedia = "";
            foreach (DataRow DR in DS.Tables[1].Rows)
            {
                ival_SocialMedia += Basic_Common.HTMLvals(@"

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

                                                            ", DR, config_Lang_Symb, config_LTR);
            }
        }
        #endregion
    }
}
