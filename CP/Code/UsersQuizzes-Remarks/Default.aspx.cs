using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersQuizzesRemarks_Default : BASE_AdminPage
{
    public bool config_Admin_canEdit=false;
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


                WUC_Content_Photos1.setVars(null, null);
                WUC_Content_Photos1.f_Load_Photos();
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


    protected void btn_Save_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        #region Validation
        bool bool_Valid = true;
        #region Remark
        if (string.IsNullOrEmpty(txt_Remark.Value))
        {
            bool_Valid = false;
        }
        #endregion
        if (!bool_Valid)
        {
            return;
        }
        #endregion

        string str_SQL = "";

        string str_Remark = "N'" + Basic.secureStr(txt_Remark.Value) + "'";


        str_SQL += @"
                    DECLARE @UserQuiz_ID as bigint
                    SET @UserQuiz_ID = " + Basic.secureInt(Request.Params["UserQuizID"]) + @"

                    DECLARE @ID as bigint
                ";

        str_SQL += @"

                        SET @ID=dbo.[int_NtoMin](3,
                                        ( SELECT MAX([ID]) FROM [dbo].[Users-Quizzes_Remarks] )
                                                )+1 

                        INSERT INTO [dbo].[Users-Quizzes_Remarks]
                            ([ID]
                            ,[UserQuiz_ID]
                            ,[Admin_ID])
                        VALUES
                            (@ID
                            ,@UserQuiz_ID
                            ," + Basic.secureInt(config_AdminID)+@") 

                        ";

        str_SQL += @"
                            UPDATE  [dbo].[Users-Quizzes_Remarks]
                            SET     [On] = GETDATE()
                                    ,[Remark] = " + str_Remark + @"
                            WHERE   [ID] = @ID 
                    ";
        

        str_SQL += @"
                            SELECT @ID 
                ";

        str_SQL += @"

                            DECLARE @Alert_Type int
                            IF(
                                dbo.[f_Quizzes_isQuiz]  (
                                        dbo.[f_UsersQuizzes_QuizID](@UserQuiz_ID)
                                                        )=1                            
                              )
                            BEGIN
                                SET @Alert_Type=5    
                            END
                            ELSE
                            BEGIN
                                SET @Alert_Type=4    
                            END


                            DECLARE @Alert_UserID int
                            SET @Alert_UserID=dbo.[f_UsersQuizzes_UserID](@UserQuiz_ID)


                            EXECUTE dbo.[sp_Alerts__Add]    @Alert_Type
                                                            ,@Alert_UserID
                                                            ,1
                                                            ,@UserQuiz_ID

                    ";


        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        
        //-------------------------------------------------

        Response.Redirect(Request.RawUrl);
    }

    void getall()
    {
        int int_rowsPerPage = 30;

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"
        
            DECLARE @UserQuiz_ID as bigint
            SET @UserQuiz_ID=" + Basic.secureInt(Request.Params["UserQuizID"]) + @"


            SELECT      [ID]
                        ,[UserQuiz_ID]
                        ,[Remark]
                        ,[Admin_ID]
                        ,dbo.[f_Admins_Name]([Admin_ID]) as [Admin_Name]
                        ,[On]
            FROM        dbo.[Users-Quizzes_Remarks] 
            WHERE       [UserQuiz_ID]=" + Basic.secureInt(Request.Params["UserQuizID"]) + @"
            ORDER BY    [On] desc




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

        ui_AddNew.Visible = config_Admin_canEdit;
        #endregion
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        switch (e.CommandName)
        {
            case "Delete":
                #region
                ref_Basic.DBAcc.CommandExc(@"    

                    DECLARE @UserQuiz_ID bigint
                    SET @UserQuiz_ID=" + Basic.secureInt(e.CommandArgument) + @"



                    DELETE  
                    FROM    [dbo].[Users-Quizzes_Remarks]
                    WHERE   [ID] = @UserQuiz_ID

                                        ");
                #endregion
                break;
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