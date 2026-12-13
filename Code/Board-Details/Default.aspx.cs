using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class BoardDetails_Default : __Content
{
    public DataRow ival_DR = null;
    public object[][] arr_Sections_UIvars;

    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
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


        string str_SQL = "";
        DataSet DS = null;

        #region DATA
        str_SQL += @"

            DECLARE @ID bigint
            SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";


        #region CustomSlots
        str_SQL += @"


            SELECT      [ID]
                        ,dbo.[f_CustomSlots_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                        ,dbo.[f_CustomSlots_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                        ,[HP_hasBGImage]
                        ,[HP_BackColor]
                        ,[HP_ForeColor]
                        ,[isActive]
            FROM        [dbo].[CustomSlots]
            WHERE       [ID]=3

                    ";
        #endregion

        #region Board
        str_SQL += @"


            SELECT      *
            FROM        (
                            SELECT      [ID]
                                        ,dbo.[f_CustomSlotsArticles_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                                        ,dbo.[f_CustomSlotsArticles_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                                        ,dbo.[f_CustomSlotsArticles_Content]([ID]," + config_Lang_ID.ToString() + @") as [Content]
                                        ,[CustomSlot_ID]
                                        ,[hasImage]
                                        ,[SVG]
                                        ,[Link_URL] as [_Link_URL]
                                        ,[Link_Target]
                                        ,[Order]
                                        ,NULL as [*Type]
                            FROM        [dbo].[CustomSlots_Articles]
                            WHERE       [ID]=@ID and 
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
                        ) AS [_]

                    ";
        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion

        



        #region Form CustomSlots
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            arr_Sections_UIvars = new object[50][];
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])] = new object[5];
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][0] = !Basic.isNULL(DR["Title"]) ? DR["Title"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][1] = !Basic.isNULL(DR["Description"]) ? DR["Description"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][2] = !Basic.isNULL(DR["HP_ForeColor"]) ? DR["HP_ForeColor"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][3] = !Basic.isNULL(DR["HP_BackColor"]) ? DR["HP_BackColor"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][4] = Basic.bool_isTrue(DR["HP_hasBGImage"]) ? 1 : 0;
            }
        }
        #endregion


        #region Form Board
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            ival_DR = DS.Tables[1].Rows[0];
        }
        #endregion



    }

}