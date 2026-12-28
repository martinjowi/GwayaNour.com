using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersQuizzes_Default : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            f_GoTo_Back(null);
        }
        #endregion
        
        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            if (Request.Params["T"] != null && Request.Params["T"].Trim() == "1")
            {
                getall();
                Script.InnerHtml = "<script>f_ListSearch_Hide();</script>";
            }
        }
    }

    protected void f_LoadDDLs()
    {
        DataSet DS;
        ListItem li;
        
        string str_SQL = "";

        #region Load UserID
        if (Request.Params["UserID"] != null && Request.Params["UserID"].Trim() != "")
        {
            try
            {
                txt_srch_User_ID.Text = Server.UrlDecode(Request.Params["UserID"]);
            }
            catch { }
        }
        #endregion

        #region Load Quiz_ID
        str_SQL = @"    
                    SELECT      [ID]
                                ,dbo.[f_Quizzes_Title]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                    FROM        [dbo].[Quizzes]
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Quiz_ID.Items[0];
        ddl_Quiz_ID.DataSource = DS;
        ddl_Quiz_ID.DataMember = DS.Tables[0].TableName;
        ddl_Quiz_ID.DataTextField = "Name";
        ddl_Quiz_ID.DataValueField = "ID";
        ddl_Quiz_ID.DataBind();
        ddl_Quiz_ID.Items.Insert(0, li);
        #region set Passed Value
        if (!string.IsNullOrEmpty(Request.Params["QuizID"]))
        {
            try
            {
                ddl_Quiz_ID.SelectedValue = Request.Params["QuizID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load From_On
        if (Request.Params["FromOn"] != null && Request.Params["FromOn"].Trim() != "")
        {
            try
            {
                txt_srch_From_On.Text = Server.UrlDecode(Request.Params["FromOn"]);
            }
            catch { }
        }
        #endregion

        #region Load To_On
        if (Request.Params["ToOn"] != null && Request.Params["ToOn"].Trim() != "")
        {
            try
            {
                txt_srch_To_On.Text = Server.UrlDecode(Request.Params["ToOn"]);
            }
            catch { }
        }
        #endregion
    }

    void getall()
    {
        int int_rowsPerPage = 30;

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"   
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"
            
            DECLARE @Admin_ID as bigint
            SET @Admin_ID=" + config_AdminID.ToString() + @"
            
            DECLARE @Admin_OnAt as smalldatetime
            SET @Admin_OnAt=dbo.[OnAt-Now]()

    


            SELECT      *
                        ,dbo.[f_UsersQuizzes__Mark]([ID]) as [Mark]
                        ,dbo.[f_UsersQuizzes__FullMark]([ID]) as [FullMark]
                        ,dbo.[f_User_Name]([User_ID]) as [User_Name]
                        ,dbo.[f_Articles_FullTitle](    [Article_ID]
                                                        ,@Lang_ID       ) as [Article_FullTitle]
                        ,dbo.[f_Categories_FullName] (   
                            dbo.[f_Articles__CategoryID](   [Article_ID]
                                                            ,NULL
                                                            ,NULL
                                                            ,0
                                                            ,999            ),
                            @Lang_ID
                                                    ) as [Categories_FullName]
                        ,dbo.[f_Quizzes_Title](     [Quiz_ID]
                                                    ,@Lang_ID   ) as [Quiz_Title]
            FROM        (   SELECT      [ID]
                                        ,[User_ID]  
                                        ,[Quiz_ID]
                                        ,DATEADD(mi," + Basic.secureInt(config_Admin_TimeCorrection) + @",[OnAt]) as [OnAt]
                                        ,[Duration]
                                        ,[Status]
                                        ,[isPassed]
                                        ,[isLocked]
                                        ,[bonusCoins]
                                        ,dbo.[f_ArticlesStructure_ArticleID](
                                                                dbo.[f_Quizzes_ArticleStructureID]( [Quiz_ID] )
                                                                            ) as [Article_ID]
                            FROM        [dbo].[Users-Quizzes]
                            WHERE       1=1"
                                            + (!string.IsNullOrEmpty(txt_srch_User_ID.Text) ? @" and 
                                        [User_ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_User_ID.Text)) : "")
                                            + (ddl_Quiz_ID.SelectedIndex > 0 ? @" and 
                                        [Quiz_ID]=" + Basic.secureInt(ddl_Quiz_ID.SelectedValue) : "")
                                            + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                                        [OnAt]>=dbo.[F_Date_toFirstMinute]('" + Basic.secureDate(txt_srch_From_On.Text) + "')" : "")
                                            + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                                        [OnAt]<=dbo.[F_Date_toLastMinute]('" + Basic.secureDate(txt_srch_To_On.Text) + "')" : "") + @"
                        ) AS [_]

                                            ");
        
        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_List.Items)
        {
            if (c.FindControl("btn_X") != null)
            {
                LinkButton lnkB = (LinkButton)c.FindControl("btn_X");
                lnkB.Attributes["onclick"] = "javascript:return confirm('هل تريد حذف هذا العنصر؟');";
            }
        }
        #endregion
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        Response.Redirect(Request.RawUrl);
        //getall();
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;
        
        #region add Search values

        //User ID
        if (txt_srch_User_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_User_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        //Quiz_ID
        if (ddl_Quiz_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "QuizID", Server.UrlEncode(ddl_Quiz_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "QuizID");
        }

        //From_On
        if (txt_srch_From_On.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "FromOn", Server.UrlEncode(txt_srch_From_On.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "FromOn");
        }

        //To_On
        if (txt_srch_To_On.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "ToOn", Server.UrlEncode(txt_srch_To_On.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "ToOn");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}