using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_Quiz_Submit1_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";
        string str_UserQuiz_ID=Request.Form["UserQuiz_ID"];

        DataSet DS=ref_Basic.DBAcc.DataSetSel(@"


                        DECLARE @UserQuiz_ID as bigint
                        SET @UserQuiz_ID = " + Basic.secureInt(str_UserQuiz_ID) + @"




                        SELECT      [ID]
                                    ,[Type_ID]
                                    ,[Quiz_ID]
                                    ,[Mark]
                                    ,[Order]
                                    ,[isRequired]
                        FROM        [dbo].[Questions]
                        WHERE       [isActive]=1 and 
                                    [ID] in (   SELECT  [Question_ID]
                                                FROM    [dbo].[Users-Quizzes-Questions]
                                                WHERE   [UserQuizz_ID]=@UserQuiz_ID         )                        



                        SELECT      [User_ID]
                                    ,[Quiz_ID]
                                    ,[OnAt]
                                    ,[Duration]
                                    ,[Status]
                                    ,[isPassed]
                                    ,[isLocked]
                        FROM        [dbo].[Users-Quizzes]
                        WHERE       [ID]=@UserQuiz_ID

                                            ");

        //xxxxxxxxxxxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
            Exit_Success();
        //xxxxxxxxxxxxxxxxxx


        str_SQL += @"

                        DECLARE @UserQuiz_ID as bigint
                        SET @UserQuiz_ID = " + Basic.secureInt(Request.Form["UserQuiz_ID"]) + @"

                        DECLARE @User_ID as bigint
                        SET @User_ID = dbo.[f_UsersQuizzes_UserID](@UserQuiz_ID)

                        DECLARE @User_MembershipType_ID as bigint
                        SET @User_MembershipType_ID = dbo.[f_User__Memberships_TypeID]( @User_ID
                                                                                        ,GETDATE()
                                                                                        ,1          )

                    



                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [Status] = 1,
                                [isPassed]=0
                        WHERE   [ID]=@UserQuiz_ID



                        DELETE 
                        FROM    [dbo].[UsersQuizzes_Answers]
                        WHERE   [UserQuiz_ID]=@UserQuiz_ID

                    ";

        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            switch (Convert.ToInt32(DR["Type_ID"]))
            {
                case 1: //Selections
                    if (!string.IsNullOrEmpty(Request.Form["question"+DR["ID"].ToString()]))
                    {
                        str_SQL += @"

                        INSERT INTO [dbo].[UsersQuizzes_Answers]
                            ([UserQuiz_ID]
                            ,[QuestionOption_ID]
                            ,[Answer]
                            ,[Mark]
                            ,[CorrectedBy_Admin_ID])
                        VALUES
                            (@UserQuiz_ID
                            ," + Basic.secureInt(Request.Form["question" + DR["ID"].ToString()]) + @"
                            ,NULL
                            ,dbo.[f_UsersQuizzesAnswers__autoMark](@UserQuiz_ID," + Basic.secureInt(Request.Form["question" + DR["ID"].ToString()]) + @")
                            ,NULL)


                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [isPassed]=NULL
                        WHERE   [ID]=@UserQuiz_ID
                                    ";
                    }
                    break;
                case 2: //Text
                case 3: //Rich Content
                    if (!string.IsNullOrEmpty(Request.Form["question"+DR["ID"].ToString()]))
                    {
                        str_SQL += @"

                        INSERT INTO [dbo].[UsersQuizzes_Answers]
                            ([UserQuiz_ID]
                            ,[QuestionOption_ID]
                            ,[Answer]
                            ,[Mark]
                            ,[CorrectedBy_Admin_ID])
                        VALUES
                            (@UserQuiz_ID
                            ,dbo.[f_Questions__OptionID_system](" + DR["ID"].ToString() + @")
                            ,N'" + Basic.secureStr(Request.Form["question" + DR["ID"].ToString()]) + @"'
                            ,NULL
                            ,NULL)


                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [isPassed]=NULL
                        WHERE   [ID]=@UserQuiz_ID

                                    ";
                    }
                    break;
                case 4: //File#region Delete Current
                    if (Request.Files["question" + DR["ID"].ToString()]!=null
                        && !string.IsNullOrEmpty(Request.Files["question" + DR["ID"].ToString()].FileName))
                    {
                        string str_Folder = Server.MapPath("~/Files/Users");
                        str_Folder+="\\"+DS.Tables[1].Rows[0]["User_ID"].ToString();
                        if (!System.IO.Directory.Exists(str_Folder))
                        {
                            System.IO.Directory.CreateDirectory(str_Folder);
                        }
                        str_Folder += "\\Quizzes-Answers";
                        if (!System.IO.Directory.Exists(str_Folder))
                        {
                            System.IO.Directory.CreateDirectory(str_Folder);
                        }
                        Request.Files["question" + DR["ID"].ToString()].SaveAs(str_Folder + "\\" + str_UserQuiz_ID + "-" + DR["ID"].ToString() + "." + ref_Basic.f_FileExtension(Request.Files["question" + DR["ID"].ToString()].FileName));
                        str_SQL += @"

                        INSERT INTO [dbo].[UsersQuizzes_Answers]
                            ([UserQuiz_ID]
                            ,[QuestionOption_ID]
                            ,[Answer]
                            ,[Mark]
                            ,[CorrectedBy_Admin_ID])
                        VALUES
                            (@UserQuiz_ID
                            ,dbo.[f_Questions__OptionID_system](" + DR["ID"].ToString() + @")
                            ,N'" + Basic.secureStr(ref_Basic.f_FileExtension(Request.Files["question" + DR["ID"].ToString()].FileName)) + @"'
                            ,NULL
                            ,NULL)


                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [isPassed]=NULL
                        WHERE   [ID]=@UserQuiz_ID

                                    ";
                    }
                    break;
            }
        }

        str_SQL += @"


                        IF(dbo.[f_UsersQuizzes__isPassed](  @UserQuiz_ID
                                                            ,NULL
                                                            ,NULL
                                                            ,NULL
                                                            ,NULL
                                                            ,NULL
                                                            ,0
                                                            ,NULL           )=1)
                        BEGIN

                            EXECUTE dbo.[sp_Users-Certificates__autoAdd]    @User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,NULL

                        END

                    ";

        ref_Basic.DBAcc.CommandExc(str_SQL); str_SQL = "";

        Response.Redirect(Basic.f_URL_removeParam(Request.Form["currURL"],"QuizID"));
    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}