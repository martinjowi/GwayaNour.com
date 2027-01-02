using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_List_ArticleUserStatus : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string var_ArticleID = Request.Params["ArticleID"];
        object var_UserID = (new Basic_Common()).f_loggedUser_ID();
        string var_MembershipTypeID = Request.Params["MembershipTypeID"];
        string var_showVisited = Request.Params["showVisited"];
        string var_showQuizesDone = Request.Params["showQuizesDone"];
        string var_Type = Request.Params["Type"];

        if (Basic.isNULL(var_UserID) || string.IsNullOrEmpty(var_ArticleID))
        {
            Response.End();
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        DataSet DS = ref_Basic.DBAcc.DataSetSel(



                (Basic.bool_isTrue(var_showVisited)?@"

                        IF(EXISTS ( SELECT  top 1 [Article_ID]
                                    FROM    [dbo].[Users-Articles]
                                    WHERE   [User_ID]="+Basic.secureInt(var_UserID)+@" and 
                                            [Article_ID]=" + Basic.secureInt(var_ArticleID) + @" )   )
                        BEGIN

                            SELECT 1

                        END
                        ELSE
                        BEGIN

                            SELECT 0

                        END

                                                ":@"

                        SELECT NULL

                                                    ")
                                                     
                                                     
                                                     
                +(Basic.bool_isTrue(var_showQuizesDone)?@"

                        DECLARE @Article_ID bigint
                        SET @Article_ID = " + Basic.secureInt(var_ArticleID) + @"

                        DECLARE @User_ID bigint
                        SET @User_ID = " + Basic.secureInt(var_UserID) + @"

                        DECLARE @User_MembershipType_ID bigint
                        SET @User_MembershipType_ID = " + Basic.f_getLangID_FromSymbol(var_MembershipTypeID) + @"

                        DECLARE @User_OnAt smalldatetime
                        SET @User_OnAt=dbo.[OnAt-Now]()





                        SELECT  COUNT([__Quiz_ID]) as [Quizes_Count],
                                SUM([Passed]) as [Passed_Count]
                        FROM    (   SELECT  [__Quiz_ID],
                                            CASE 
                                                WHEN [__Quiz_ID] in (   SELECT  [Quiz_ID]
                                                                        FROM    [dbo].[Users-Quizzes]
                                                                        WHERE   [User_ID]=@User_ID and       
                                                                                [isPassed]=1                )  THEN 1
                                                ELSE 0
                                            END as [Passed]
                                    FROM    (   SELECT  DISTINCT(dbo.Quizzes.[ID]) as [__Quiz_ID]
                                                FROM    (   SELECT  *
                                                            FROM    dbo.ArticlesStructure 
                                                            WHERE   [Article_ID]=@Article_ID    ) AS [ArticlesStructure]
                                                        INNER JOIN dbo.Quizzes 
                                                            ON [ArticlesStructure].[ID] = dbo.Quizzes.ArticleStructure_ID   
                                                WHERE   dbo.[f_ArticlesStructure__isShow](  [ArticlesStructure].[ID]
                                                                                            ,[ArticlesStructure].[Article_ID]
                                                                                            ,[ArticlesStructure].[From_OnAt]
                                                                                            ,[ArticlesStructure].[To_OnAt]
                                                                                            ,[ArticlesStructure].[isActive]
                                                                                            ,1
                                                                                            ,@User_ID
                                                                                            ,@User_MembershipType_ID
                                                                                            ,@User_OnAt
                                                                                            ,999                                )=1 
                                            ) AS [_]
                                ) AS [_]




                                                        " : @"

                        SELECT NULL

                                                            ")



                                                );


        if (!Basic.f_DS_isEmpty(DS, 1)
            && Convert.ToInt32(DS.Tables[1].Rows[0]["Quizes_Count"])>0
            && Convert.ToInt32(DS.Tables[1].Rows[0]["Passed_Count"]) >= Convert.ToInt32(DS.Tables[1].Rows[0]["Quizes_Count"]))
        {
            Response.Write("<div class='-_Status -_2 -_" + var_Type.ToString() + @"' style='background:#E3F7EA;color:#1E7A46;border:1.5px solid #7ED0A0;box-sizing:border-box;box-shadow:0 2px 6px rgba(30,122,70,.14);'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"check\" class=\"svg-inline--fa fa-check fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z\"></path></svg>" + @"</div>");
        }
        else if (!Basic.f_DS_isEmpty(DS, 0)
                && Basic.bool_isTrue(DS.Tables[0].Rows[0][0]))
        {
            Response.Write("<div class='-_Status -_1 -_" + var_Type.ToString() + @"' style='background:#FFF7E0;color:#B45309;border:1px solid #F5D98B;box-sizing:border-box;'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"far\" data-icon=\"eye\" class=\"svg-inline--fa fa-eye fa-w-18\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 576 512\"><path fill=\"currentColor\" d=\"M288 144a110.94 110.94 0 0 0-31.24 5 55.4 55.4 0 0 1 7.24 27 56 56 0 0 1-56 56 55.4 55.4 0 0 1-27-7.24A111.71 111.71 0 1 0 288 144zm284.52 97.4C518.29 135.59 410.93 64 288 64S57.68 135.64 3.48 241.41a32.35 32.35 0 0 0 0 29.19C57.71 376.41 165.07 448 288 448s230.32-71.64 284.52-177.41a32.35 32.35 0 0 0 0-29.19zM288 400c-98.65 0-189.09-55-237.93-144C98.91 167 189.34 112 288 112s189.09 55 237.93 144C477.1 345 386.66 400 288 400z\"></path></svg>" + @"</div>");
        }

    }
}