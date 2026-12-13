using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Quiz_Default : BASE_Page
{
    public object var_AnswerIsCorrect = null;
    public DataRow DR_QuizResult = null;
    public DataSet DS_nextQuestion = null;

    public string __Quiz_ID;
    public string __QuestionOption_ID;
    public string __UserQuiz_ID;
    public object var_NextQuestion_ID;
    public object var_QuestionsCounter_Current;
    public object var_QuestionsCounter_Total;

    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";
        DataSet DS;

        __Quiz_ID = Request.Params["QuizID"];
        __QuestionOption_ID = Request.Params["QuestionOptionID"];
        __UserQuiz_ID = Request.Params["UserQuizID"];
        var_NextQuestion_ID = null;


        if (String.IsNullOrEmpty(__Quiz_ID)
            && String.IsNullOrEmpty(__QuestionOption_ID))
        {
            f_Exit();
        }

        //XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX

        #region //Determin Vals
        /*
        if (!string.IsNullOrEmpty(Request.Params["QuestionOptionID"]))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"
                                        
                    DECLARE @Question_ID bigint
                    SET @Question_ID=dbo.[f_QuestionsOptions_QuestionID](" + Basic.secureInt(Request.Params["QuestionOptionID"]) + @")

                    SELECT @Question_ID

                    SELECT dbo.[f_Questions_QuizID](@Question_ID)
                                            
                                            ");
            var_LastQuestion_ID = DS.Tables[0].Rows[0][0];
            var_Quiz_ID = DS.Tables[1].Rows[0][0];
        }
        else if (!string.IsNullOrEmpty(Request.Params["QuizID"]))
        {
            var_Quiz_ID = Request.Params["QuizID"];
        }
        else{
            Response.Redirect(Request.UrlReferrer.OriginalString);
        }
        */
        #endregion


        #region Deal with UserQuiz
        if(string.IsNullOrEmpty(__UserQuiz_ID))
        {
            Response.Redirect(Basic.f_URL_addParam("UserQuizID",ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @User__ID bigint
                    SET @User__ID = " + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL" ) + @"

                    DECLARE @User__MembershipType_ID bigint
                    SET @User__MembershipType_ID = " + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL" ) + @"

                    DECLARE @User__OnAt smalldatetime
                    SET @User__OnAt = GETDATE()

                    DECLARE @Quiz_ID bigint
                    SET @Quiz_ID = "+Basic.secureInt(__Quiz_ID)+ @"

                    DECLARE @UserQuiz_ID bigint
                    EXECUTE dbo.[sp_UsersQuizzes_Curr__Get-Add]      
                                    @Quiz_ID
                                    ,@User__ID
                                    ,@User__MembershipType_ID
                                    ,@User__OnAt
                                    ,1
                                    ,@retVAL = @UserQuiz_ID OUTPUT; 



                    SELECT @UserQuiz_ID



                    DELETE 
                    FROM    [dbo].[Users-Quizzes]
                    WHERE   [User_ID] = @User__ID and 
                            [Quiz_ID] = @Quiz_ID and 
                            [Status] is NULL and 
                            [ID] <> @UserQuiz_ID
                                                                                            ").Tables[0].Rows[0][0].ToString()));
        }
        else
        {
            /*
            DS=ref_Basic.DBAcc.DataSetSel(@"

                    SELECT  [ID]
                            ,[User_ID]
                            ,[Quiz_ID]
                            ,[OnAt]
                            ,[Duration]
                            ,[Status]
                            ,[isPassed]
                            ,[isLocked]
                            ,[bonusCoins]
                    FROM    [dbo].[Users-Quizzes]
                    WHERE   [ID]="+Basic.secureInt(__UserQuiz_ID)+@"

                                            ");
             */
        }
        #endregion


        #region Deal with answer
        if (!string.IsNullOrEmpty(__QuestionOption_ID))
        {
            str_SQL = @"

                    DECLARE @User__ID bigint
                    SET @User__ID = " + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

                    DECLARE @User__MembershipType_ID bigint
                    SET @User__MembershipType_ID = " + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

                    DECLARE @QuestionOption_ID bigint
                    SET @QuestionOption_ID = " + Basic.secureInt(__QuestionOption_ID) + @"

                    DECLARE @UserQuiz_ID bigint
                    SET @UserQuiz_ID = " + Basic.secureInt(__UserQuiz_ID) + @"






                    IF(NOT EXISTS(  SELECT  top 1 [UserQuiz_ID]
                                    FROM    [dbo].[UsersQuizzes_Answers]
                                    WHERE   [UserQuiz_ID]=@UserQuiz_ID and 
                                            [QuestionOption_ID]=@QuestionOption_ID  )   )
                    BEGIN
                    
                        INSERT INTO [dbo].[UsersQuizzes_Answers]
                            ([UserQuiz_ID]
                            ,[QuestionOption_ID]
                            ,[Answer]
                            ,[Mark]
                            ,[CorrectedBy_Admin_ID])
                        VALUES
                            (@UserQuiz_ID
                            ,@QuestionOption_ID
                            ,NULL
                            ,dbo.[f_UsersQuizzesAnswers__autoMark](@UserQuiz_ID,@QuestionOption_ID)
                            ,NULL)

                    END

            


                    SELECT dbo.[f_QuestionsOptions_isCorrect](@QuestionOption_ID)



                    IF(NOT EXISTS(  SELECT  top 1 
                                            [Question_ID]
                                    FROM    [dbo].[Users-Quizzes-Questions]
                                    WHERE   [UserQuizz_ID]=@UserQuiz_ID and 
                                            [Question_ID] not in (  SELECT  dbo.Questions_Options.Question_ID
                                                                    FROM    dbo.Questions_Options 
                                                                            INNER JOIN (    SELECT  *
                                                                                            FROM    [dbo].[UsersQuizzes_Answers]
                                                                                            WHERE   [UserQuiz_ID]=@UserQuiz_ID      ) AS [UsersQuizzes_Answers]
                                                                                ON [Questions_Options].[ID] = [UsersQuizzes_Answers].[QuestionOption_ID]                    )   )   )
                    BEGIN

                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [Status] = 1
                                ,[Duration]=DATEDIFF(mi,[OnAt],GETDATE())
                        WHERE   [ID] = @UserQuiz_ID

                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [isPassed]=dbo.[f_UsersQuizzes__isPassed](  [ID]
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,0
                                                                            ,NULL   )
                        WHERE   [ID] = @UserQuiz_ID




                        DECLARE @bonusCoins bigint
                        SET @bonusCoins = dbo.[f_QuizzesMembershipsTypes__bonusCoins](  dbo.[f_UsersQuizzes_QuizID](@UserQuiz_ID)
                                                                                        ,@User__MembershipType_ID    )


                        IF( @User__ID is not NULL and 
                            @bonusCoins is not NULL and 
                            dbo.[f_UsersQuizzes_isPassed](@UserQuiz_ID)=1   )
                        BEGIN


                            SET @bonusCoins = ROUND( (
			                                                (
			                                                    CAST(dbo.[f_UsersQuizzes__Mark](@UserQuiz_ID) as decimal(25,5))
			                                                    /
			                                                    CAST(dbo.[f_UsersQuizzes__FullMark](@UserQuiz_ID) as decimal(25,5))
			                                                )
			                                                * @bonusCoins
		                                                ), 0)


                            IF(dbo.[f_UsersQuizzes_bonusCoins](@UserQuiz_ID) is NULL)
                            BEGIN

                                UPDATE  [dbo].[Users-Quizzes]
                                SET     [bonusCoins]=@bonusCoins
                                WHERE   [ID] = @UserQuiz_ID
                                
                                UPDATE [dbo].[Users]
                                SET     [Coins] = dbo.[int_Nto0]([Coins]) + @bonusCoins
                                        ,[Points] = dbo.[int_Nto0]([Points]) + @bonusCoins
                                WHERE [ID] = @User__ID

                            END


                        END


                        SELECT  [ID]
                                ,[User_ID]
                                ,[Quiz_ID]
                                ,[OnAt]
                                ,[Duration]
                                ,[Status]
                                ,[isPassed]
                                ,[isLocked]
                                ,[bonusCoins]
                                ,CAST(
                                 ROUND( (
			                                (
			                                    CAST(dbo.[f_UsersQuizzes__Mark]([ID]) as decimal(25,5))
			                                    /
			                                    CAST(dbo.[f_UsersQuizzes__FullMark]([ID]) as decimal(25,5))
			                                )
			                                * 100
		                                ), 0)
                                 as bigint) as [Mark%]
                                ,dbo.[int_Nto0] (
                                        (   SELECT  COUNT([QuestionOption_ID])
                                            FROM    [dbo].[UsersQuizzes_Answers]
                                            WHERE   [UserQuiz_ID]=[dbo].[Users-Quizzes].[ID] and 
                                                    (   [Mark] is not NULL and 
                                                        [Mark]>0                )                   )
                                                ) 
                                 as [CorrectAnswers]
                                ,dbo.[int_Nto0] (
                                        (   SELECT  COUNT([Question_ID])
                                            FROM    [dbo].[Users-Quizzes-Questions]
                                            WHERE   [UserQuizz_ID]=[dbo].[Users-Quizzes].[ID]       )
                                                ) 
                                 as [Questions]
                        FROM    [dbo].[Users-Quizzes]
                        WHERE   [ID]=@UserQuiz_ID

                    END
                    ELSE
                    BEGIN

                        SELECT NULL

                    END


                                                ";
            
            DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
            var_AnswerIsCorrect = DS.Tables[0].Rows[0][0];
            DR_QuizResult = DS.Tables[1].Rows[0];
        }
        #endregion


        #region Deal with Next Question
        DS_nextQuestion = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @Lang_ID bigint
                SET @Lang_ID = " + Basic.secureInt(config_Lang_ID) + @"

                DECLARE @UserQuiz_ID bigint
                SET @UserQuiz_ID = " + Basic.secureInt(__UserQuiz_ID) + @"

                DECLARE @Question_ID_Next bigint
                SET @Question_ID_Next = (   
                                            SELECT      top 1 [Question_ID]
                                            FROM        [dbo].[Users-Quizzes-Questions]
                                            WHERE       [UserQuizz_ID]=@UserQuiz_ID and 
                                                        [Question_ID] NOT in (  SELECT  dbo.[f_QuestionsOptions_QuestionID]([QuestionOption_ID])
                                                                                FROM    [dbo].[UsersQuizzes_Answers]
                                                                                WHERE   [dbo].[UsersQuizzes_Answers].[UserQuiz_ID]=[dbo].[Users-Quizzes-Questions].[UserQuizz_ID]    ) and 
                                                        dbo.[f_Questions_isActive]([Question_ID])=1
                                            ORDER BY    dbo.[f_Questions_Order]([Question_ID])
                                        )

                DECLARE @QuestionsCounter_Current bigint
                SET @QuestionsCounter_Current = dbo.[int_Nto0]  (
                                                (   
                                            SELECT  COUNT([UserQuiz_ID])
                                            FROM    [dbo].[UsersQuizzes_Answers]
                                            WHERE   [UserQuiz_ID]=@UserQuiz_ID
                                                )
                                                                ) + 1

                DECLARE @QuestionsCounter_Total bigint
                SET @QuestionsCounter_Total = dbo.[int_Nto0] (
                                        (   
                                            SELECT      COUNT([Question_ID])
                                            FROM        [dbo].[Users-Quizzes-Questions]
                                            WHERE       [UserQuizz_ID]=@UserQuiz_ID
                                        )
                                                            )









                SELECT  dbo.[f_Questions_Title](    [ID]
                                                    ,@Lang_ID   ) as [Title]
                FROM    [dbo].[Questions]
                WHERE   [ID]=@Question_ID_Next







                SELECT      [ID]
                            ,dbo.[f_QuestionsOptions_Title](    [ID]
                                                                ,@Lang_ID   ) as [Title]
                            ,[isCorrect]
                            ,[isSystem]
                FROM        [dbo].[Questions_Options]
                WHERE       [Question_ID]=@Question_ID_Next and 
                            [isActive]=1
                ORDER BY    [Order] asc



                
                SELECT  @QuestionsCounter_Current,
                        @QuestionsCounter_Total

                                                    ");
        var_QuestionsCounter_Current = DS_nextQuestion.Tables[2].Rows[0][0];
        var_QuestionsCounter_Total = DS_nextQuestion.Tables[2].Rows[0][1];
        #endregion
    }

    protected string f_Exit_url()
    {
        DataSet DS;
        DS = ref_Basic.DBAcc.DataSetSel(@"


                    SELECT  [ID]
                            ,[isShowInMaster]
                    FROM    [dbo].[Articles]
                    WHERE   [ID]=dbo.[f_ArticlesStructure_ArticleID](
                                    dbo.[f_Quizzes_ArticleStructureID](" + Basic.secureInt(__Quiz_ID) + @")
                                                                    )

                                            ");
        return "../"+Basic_Common.ArticleLink(DS.Tables[0].Rows[0]["ID"], DS.Tables[0].Rows[0]["isShowInMaster"]).Replace("../", "");
    }
    protected void f_Exit()
    {
        Response.Redirect(f_Exit_url());
    }
}