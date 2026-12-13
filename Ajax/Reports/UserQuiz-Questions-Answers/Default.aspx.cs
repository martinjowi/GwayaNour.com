using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Ajax_Reports_UserQuizQuestionsAnswers_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";

        str_SQL += @"


            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + Basic.secureInt(Request.Params["LangID"]) + @"

            DECLARE @ID as bigint
            SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

            DECLARE @User_ID as bigint
            SET @User_ID=dbo.[f_UsersQuizzes_UserID](@ID)





            SELECT      dbo.[f_Questions_Title](Questions.ID,@Lang_ID) as [Question], 
                        Questions.Type_ID as [Questions_Type_ID],
                        CASE
                            WHEN Questions.Type_ID=1 THEN dbo.[f_QuestionsOptions_Title](UsersQuizzes_Answers.[QuestionOption_ID],@Lang_ID)
                            ELSE UsersQuizzes_Answers.[Answer]
                            END as [Answer],
                        Questions.Mark as [Question_Mark], 
                        UsersQuizzes_Answers.[Mark] as [Answer_Mark],
                        UsersQuizzes_Answers.[UserQuiz_ID],
                        UsersQuizzes_Answers.[QuestionOption_ID],
                        @User_ID as [User_ID],
                        Questions_Options.[Question_ID]
            FROM        (   SELECT  *
                            FROM    [dbo].[UsersQuizzes_Answers]
                            WHERE   [UserQuiz_ID]=@ID               ) AS [UsersQuizzes_Answers] 
                        LEFT OUTER JOIN dbo.Questions_Options 
                            ON UsersQuizzes_Answers.QuestionOption_ID = Questions_Options.ID 
                        INNER JOIN (  SELECT  [ID]
                                                    ,[Type_ID]
                                                    ,[Quiz_ID]
                                                    ,[Mark]
                                                    ,[Order]
                                                    ,[isRequired]
                                                    ,[isActive]
                                            FROM    [dbo].[Questions]   ) AS [Questions]
                            ON [Questions_Options].[Question_ID] = [Questions].[ID]
            ORDER BY    Questions.[Order] asc

                    ";
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        if (!Basic.f_DS_isEmpty(DS))
        {
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                Response.Write(@"


                    <div class='news-block-three -Q-A'>
                        <div class='row'>
                            <div class='image-box col-xl-6 col-lg-12 col-md-6 col-sm-12 -_question'>
                                <figure class='image'>
                                    <ul class='info'>
                                        <li>
                                            <i class='-icon'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"question-circle\" class=\"svg-inline--fa fa-question-circle fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M504 256c0 136.997-111.043 248-248 248S8 392.997 8 256C8 119.083 119.043 8 256 8s248 111.083 248 248zM262.655 90c-54.497 0-89.255 22.957-116.549 63.758-3.536 5.286-2.353 12.415 2.715 16.258l34.699 26.31c5.205 3.947 12.621 3.008 16.665-2.122 17.864-22.658 30.113-35.797 57.303-35.797 20.429 0 45.698 13.148 45.698 32.958 0 14.976-12.363 22.667-32.534 33.976C247.128 238.528 216 254.941 216 296v4c0 6.627 5.373 12 12 12h56c6.627 0 12-5.373 12-12v-1.333c0-28.462 83.186-29.647 83.186-106.667 0-58.002-60.165-102-116.531-102zM256 338c-25.365 0-46 20.635-46 46 0 25.364 20.635 46 46 46s46-20.636 46-46c0-25.365-20.635-46-46-46z\"></path></svg>" + @"</i> 
                                            " + DR["Question"].ToString() + @"
                                        </li>
                                    </ul>
                                </figure>
                                "
                                    + (!Basic.isNULL(DR["Answer_Mark"])?@"
                                <figure class='image -Mark'>
                                    <ul class='info'>
                                        <li>
                                            <i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='clipboard-check' class='svg-inline--fa fa-clipboard-check fa-w-12' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 384 512'><path fill='currentColor' d='M336 64h-80c0-35.3-28.7-64-64-64s-64 28.7-64 64H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h288c26.5 0 48-21.5 48-48V112c0-26.5-21.5-48-48-48zM192 40c13.3 0 24 10.7 24 24s-10.7 24-24 24-24-10.7-24-24 10.7-24 24-24zm121.2 231.8l-143 141.8c-4.7 4.7-12.3 4.6-17-.1l-82.6-83.3c-4.7-4.7-4.6-12.3.1-17L99.1 285c4.7-4.7 12.3-4.6 17 .1l46 46.4 106-105.2c4.7-4.7 12.3-4.6 17 .1l28.2 28.4c4.7 4.8 4.6 12.3-.1 17z'></path></svg></i> 
                                            <b>" + Convert.ToDouble(DR["Answer_Mark"]).ToString() + @"</b>/<small>" + Convert.ToDouble(DR["Question_Mark"]).ToString() + @"</small>
                                        </li>
                                    </ul>
                                </figure>" :"")
                                              +@"
                            </div>
                            <div class='content-box col-xl-6 col-lg-12 col-md-6 col-sm-12 -_answer'>
                                <div class='inner-box'>
                                    <div class='text'>" 
                                              +(Convert.ToInt32(DR["Questions_Type_ID"])==4?@"
                                        <a target=_blank href='"+Basic_Common.UsersQuizzes_Answers_FileLink(DR["User_ID"],DR["UserQuiz_ID"],DR["Question_ID"],DR["Answer"])+@"'>":"")
                                        + DR["Answer"].ToString()
                                              + (Convert.ToInt32(DR["Questions_Type_ID"]) == 4 ? @"
                                        </a>" : "") + @"
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                                ");
            }
        }

    }
}