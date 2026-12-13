using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersQuizzesAnswers_Default : BASE_AdminPage
{
    public bool config_Admin_canEdit = false;
    //public string str_FilesFolder = "/Files/Users/[UserID]/Quizzes-Answers/[UserQuizID]-[QuestionID]";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion


        
        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            //if (Request.Params["T"] != null && Request.Params["T"].Trim() == "1")
            //{
                getall();
                Script.InnerHtml = "<script>f_ListSearch_Hide();</script>";
            //}
        }
    }

    protected void f_LoadDDLs()
    {
        DataSet DS;
        ListItem li;

        string str_SQL = "";

        #region Load HEADER
        str_SQL = @"    

                        DECLARE @Lang_ID as bigint
                        SET @Lang_ID=" + config_Lang_ID.ToString() + @"

                        SELECT  dbo.[f_User_Name]( dbo.[f_UsersQuizzes_UserID](" + Basic.secureInt(Request.Params["UserQuizID"]) + @") )
                                ,dbo.[f_Quizzes_Title]( dbo.[f_UsersQuizzes_QuizID](" + Basic.secureInt(Request.Params["UserQuizID"]) + @"),@Lang_ID )

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        lnk_header_User.HRef = "";
        lnk_header_User.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][0].ToString())?DS.Tables[0].Rows[0][0].ToString():"<";

        lnk_header_Quiz.HRef = "";
        lnk_header_Quiz.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][1].ToString()) ? DS.Tables[0].Rows[0][1].ToString() : "<";

        lnk_Back.HRef = Server.UrlDecode(Request.Params["retURL"]);
        #endregion
        
    }


    void getall()
    {
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"
        
            DECLARE @UserQuiz_ID as bigint
            SET @UserQuiz_ID="+Basic.secureInt(Request.Params["UserQuizID"])+ @"
        
            DECLARE @isQuiz as bit
            SET @isQuiz=dbo.[f_Quizzes_isQuiz]  (
                                dbo.[f_UsersQuizzes_QuizID](@UserQuiz_ID)
                                                )



            SELECT  ROW_NUMBER() OVER (ORDER BY [Question_Order] ASC) as [RowNo]
                    ,[UsersQuizzes_Title]
                    ,[UserQuiz_ID]
                    ,[Question_ID]
                    ,[Questions_Title]
                    ,[Question_TypeID]
                    ,[QuestionOption_ID]
                    ,CASE 
                        WHEN [Question_TypeID]=1 THEN dbo.[f_QuestionsOptions_Title]( [QuestionOption_ID] , @Lang_ID )
                        ELSE [Answer]
                     END as [Answer]
                    ,[Mark]
                    ,dbo.[f_Questions_Mark]( [Question_ID] ) as [Question_Mark]
                    ,dbo.[f_UsersQuizzes_UserID]([UserQuiz_ID]) as [User_ID]
                    ,dbo.[f_UsersQuizzes_QuizID]([UserQuiz_ID]) as [Quiz_ID]
                    ,@isQuiz as [isQuiz]
                    ,dbo.[f_Admins_Name]([CorrectedBy_Admin_ID]) as [Admin_Name]
            FROM    (       SELECT  * 
                                    ,dbo.[f_Questions_Title]( [Question_ID] , @Lang_ID ) as [Questions_Title]
                                    ,dbo.[f_Questions_Order]([Question_ID]) as [Question_Order]
                            FROM    (   SELECT  *
                                                ,dbo.[f_Questions_TypeID]([Question_ID]) as [Question_TypeID]
                                        FROM    (
                                                    SELECT  [UserQuiz_ID]
                                                            ,dbo.[f_UsersQuizzes_Title]([UserQuiz_ID],@Lang_ID) as [UsersQuizzes_Title]
                                                            ,[QuestionOption_ID]
                                                            ,dbo.[f_QuestionsOptions_QuestionID]([QuestionOption_ID]) as [Question_ID]
                                                            ,[Answer]
                                                            ,[Mark]
                                                            ,[CorrectedBy_Admin_ID]
                                                    FROM    [dbo].[UsersQuizzes_Answers]
                                                    WHERE   1=1"
                                                                + (!string.IsNullOrEmpty(Request.Params["UserQuizID"])?@" and 
                                                            [UserQuiz_ID]="+Basic.secureInt(Request.Params["UserQuizID"]):"") + @"
                                                ) AS [_]
                                    ) AS [_] 
                        ) AS [_]






            SELECT  dbo.[f_Articles__isSupervisedBy_forUser](   
                            dbo.[f_ArticlesStructure_ArticleID] (
                                    dbo.[f_Quizzes_ArticleStructureID]( 
                                            dbo.[f_UsersQuizzes_QuizID]( @UserQuiz_ID ) )
                                                                )
                            ,dbo.[f_UsersQuizzes_OnAt](@UserQuiz_ID)
                            ,dbo.[f_UsersQuizzes_UserID](@UserQuiz_ID)
                            ," + Basic.secureInt(config_AdminID) + @"
                            ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @" 
                                                            ) as [__isSupervisedBy]



                                            ");

        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_List.Items)
        {
            if (c.FindControl("btn_X") != null)
            {
                LinkButton lnkB = (LinkButton)c.FindControl("btn_X");
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confiem Deletion');";
            }
        }
        #endregion

        #region set config_Admin_canEdit
        if (!Basic.f_DS_isEmpty(DS, 1)
            && Convert.ToInt32(DS.Tables[1].Rows[0][0]) == 111)
        {
            config_Admin_canEdit = true;
        }
        else
        {
            config_Admin_canEdit = false;
        }
        #endregion
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        string str_SQL = "";

        str_SQL += @"

                    DECLARE @Admin_ID bigint
                    SET @Admin_ID=" + Basic.secureInt(config_AdminID) + @"

                    DECLARE @UserQuiz_ID bigint
                    SET @UserQuiz_ID=" + Basic.secureInt(e.CommandArgument.ToString().Split(new char[] { ',' })[0]) + @"

                    ";

        switch (e.CommandName)
        {
            case "Mark_Clear":
                #region
                str_SQL+= @"    

                    UPDATE  [dbo].[UsersQuizzes_Answers]
                    SET     [Mark]=NULL,
                            [CorrectedBy_Admin_ID]=@Admin_ID 
                    WHERE   [UserQuiz_ID] = @UserQuiz_ID and 
                            [QuestionOption_ID] = " + Basic.secureInt(e.CommandArgument.ToString().Split(new char[] { ',' })[1]) + @"

                        ";
                #endregion
                break;
            case "Mark_Set":
                #region
                string str_Mark=((TextBox)rptr_List.Items[Convert.ToInt32(e.CommandArgument.ToString().Split(new char[]{','})[2])-1].FindControl("txt_Mark")).Text;

                if (string.IsNullOrEmpty(str_Mark))
                    return;

                str_Mark = string.IsNullOrEmpty(str_Mark) ? "NULL" : Basic.secureInt(str_Mark);

                str_SQL+=@"    

                    UPDATE  [dbo].[UsersQuizzes_Answers]
                    SET     [Mark]=dbo.[ints_<=](
                                                    " + str_Mark + @", 
                                                    dbo.[f_Questions_Mark](
                                                            dbo.[f_QuestionsOptions_QuestionID]([QuestionOption_ID])
                                                                          )
                                                ),  
                            [CorrectedBy_Admin_ID]=@Admin_ID 
                    WHERE   [UserQuiz_ID] = @UserQuiz_ID and 
                            [QuestionOption_ID] = " + Basic.secureInt(e.CommandArgument.ToString().Split(new char[] { ',' })[1]) + @"

                        ";
                #endregion
                break;
        }

        str_SQL += @"

                    DECLARE @User_ID bigint
                    SET @User_ID = dbo.[f_UsersQuizzes_UserID](@UserQuiz_ID)

                    
                    DECLARE @isPassed_Pre bit
                    SET @isPassed_Pre = dbo.[f_UsersQuizzes_isPassed](@UserQuiz_ID)


                    DECLARE @isPassed_Post bit
                    SET @isPassed_Post = dbo.[f_UsersQuizzes__isPassed](    @UserQuiz_ID
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,NULL
                                                                            ,0
                                                                            ,NULL           )


                    IF( dbo.[bits_=](@isPassed_Pre,@isPassed_Post)=0 )
                    BEGIN

                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [isPassed]=@isPassed_Post
                        WHERE   [ID] = @UserQuiz_ID


                        DECLARE @User_MembershipType_ID bigint
                        SET @User_MembershipType_ID = dbo.[f_User__Memberships_TypeID](     @User_ID
                                                                                            ,NULL
                                                                                            ,1          )


                        EXECUTE dbo.[sp_Users-Certificates__autoCancel]     @User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,NULL


                        EXECUTE dbo.[sp_Users-Certificates__autoAdd]        @User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,NULL

                        EXECUTE dbo.[sp_Alerts__Add]    5
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@UserQuiz_ID

                    END




                    ";

        if (!string.IsNullOrEmpty(str_SQL))
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
        }

        Response.Redirect(Request.RawUrl);
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}