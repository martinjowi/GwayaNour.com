using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class __List : BASE_Page
{
    Publisher ref_Publisher = new Publisher();

    public int config_Style;
    public string ival_Title = null;
    public string ival_Banner = null;
    public string ival_List = null;
    public string ival_Categories = null;

    public DataRow DR_Category = null;

    public object config_CategoryID = null;

    public int ival_ProgressTotal = 0;
    public int ival_ProgressDone = 0;
    public int ival_ProgressPct = 0;
    public bool ival_ShowProgress = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        config_CategoryID = Request.Params["CategoryID"];
        formContent();
    }
    public void formContent()
    {
        DataSet DS = null;

        string str_SQL = "";
        string str_Temp = "";


        #region Categories - GetSet Published HTML
        //Always regenerate so new app templates render (bypass stale cache).
        ival_Categories = ref_Publisher.formHTML_CategoriesLinks_inList(config_Style, config_Lang_ID, config_MembershipType_ID, config_CategoryID);
        #endregion
        //Response.Write(config_MembershipType_ID); Response.End();
        #region List - GetSet Published HTML
        //Always regenerate so new app templates render (bypass stale cache).
        ival_List = ref_Publisher.formHTML_ListArticles(config_Style, config_Lang_ID, config_Lang_Symb, config_LTR, config_MembershipType_ID, config_CategoryID);
        #endregion



        formProgress();



        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()








            SELECT      [ID]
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
                                                        ,[isActive_sys]
                                                        ,[isShowInMenu]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt
                                                        ,NULL                       ) as [__isShow]
            FROM        [dbo].[Categories]
            WHERE       [ID]=" + Basic.secureInt(config_CategoryID) + @"

                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        if (!Basic.f_DS_isEmpty(DS))
        {
            DR_Category = DS.Tables[0].Rows[0];
        }
        else
        {
            // Safe fallback so the page still renders when CategoryID is missing/invalid.
            DataTable DT_Fallback = new DataTable();
            DT_Fallback.Columns.Add("Title", typeof(string));
            DT_Fallback.Columns.Add("bannerH_ext", typeof(string));
            DT_Fallback.Columns.Add("bannerV_ext", typeof(string));
            DataRow DR_Fallback = DT_Fallback.NewRow();
            DR_Fallback["Title"] = "المحتوى";
            DT_Fallback.Rows.Add(DR_Fallback);
            DR_Category = DT_Fallback.Rows[0];
        }
    }

    
    public void formProgress()
    {
        ival_ShowProgress = (config_Style == 2 && !Basic.isNULL(config_User_ID) && !Basic.isNULL(config_CategoryID));
        if (!ival_ShowProgress) { return; }

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @CatID bigint
            SET @CatID=" + Basic.secureInt(config_CategoryID) + @"

            DECLARE @UserID bigint
            SET @UserID=" + Basic.secureInt(config_User_ID) + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + Basic.secureInt(config_MembershipType_ID) + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

            SELECT
                COUNT(*) AS [Total],
                SUM(CASE WHEN x.[isDone] = 1 THEN 1 ELSE 0 END) AS [Done]
            FROM
            (
                SELECT
                    a.[ID],
                    CASE
                        -- Article must have at least one visible quiz
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM dbo.ArticlesStructure ast
                            INNER JOIN dbo.Quizzes q
                                ON ast.[ID] = q.[ArticleStructure_ID]
                            WHERE ast.[Article_ID] = a.[ID]
                            AND dbo.[f_ArticlesStructure__isShow](
                                    ast.[ID],
                                    ast.[Article_ID],
                                    ast.[From_OnAt],
                                    ast.[To_OnAt],
                                    ast.[isActive],
                                    1,
                                    @UserID,
                                    @User_MembershipType_ID,
                                    @User_OnAt,
                                    999
                            ) = 1
                        )
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM
                            (
                                SELECT DISTINCT q.[ID] AS [Quiz_ID]
                                FROM dbo.ArticlesStructure ast
                                INNER JOIN dbo.Quizzes q
                                    ON ast.[ID] = q.[ArticleStructure_ID]
                                WHERE ast.[Article_ID] = a.[ID]
                                AND dbo.[f_ArticlesStructure__isShow](
                                        ast.[ID],
                                        ast.[Article_ID],
                                        ast.[From_OnAt],
                                        ast.[To_OnAt],
                                        ast.[isActive],
                                        1,
                                        @UserID,
                                        @User_MembershipType_ID,
                                        @User_OnAt,
                                        999
                                ) = 1
                            ) quizzes
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.[Users-Quizzes] uq
                                WHERE uq.[User_ID] = @UserID
                                AND uq.[Quiz_ID] = quizzes.[Quiz_ID]
                                AND uq.[isPassed] = 1
                            )
                        )
                        THEN 1
                        ELSE 0
                    END AS [isDone]
                FROM dbo.[Articles] a
                WHERE a.[Category_ID] = @CatID
                AND a.[isActive] = 1
            ) x
        ");

        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            ival_ProgressTotal = DS.Tables[0].Rows[0]["Total"] == Convert.DBNull
                ? 0
                : Convert.ToInt32(DS.Tables[0].Rows[0]["Total"]);

            ival_ProgressDone = DS.Tables[0].Rows[0]["Done"] == Convert.DBNull
                ? 0
                : Convert.ToInt32(DS.Tables[0].Rows[0]["Done"]);

            ival_ProgressPct = ival_ProgressTotal > 0
                ? (int)Math.Round((ival_ProgressDone * 100.0) / ival_ProgressTotal)
                : 0;
        }
    }

}