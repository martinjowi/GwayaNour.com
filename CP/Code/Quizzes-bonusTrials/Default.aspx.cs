using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_QuizzesBonusTrials_Default : BASE_AdminPage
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

        #region Load Name
        if (Request.Params["UserName"] != null && Request.Params["UserName"].Trim() != "")
        {
            try
            {
                txt_srch_User_Name.Text = Server.UrlDecode(Request.Params["UserName"]);
            }
            catch { }
        }
        #endregion

        #region Load Mobile
        if (Request.Params["UserMobile"] != null && Request.Params["UserMobile"].Trim() != "")
        {
            try
            {
                txt_srch_User_Mobile.Text = Server.UrlDecode(Request.Params["UserMobile"]);
            }
            catch { }
        }
        #endregion

        #region Load QuizID
        #region set Passed Value
        if (!string.IsNullOrEmpty(Request.Params["QuizID"]))
        {
            str_SQL = @"    
                        SELECT  [ID]
                                ,dbo.[f_Quizzes_Title]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                        FROM    (
                                    SELECT " + Basic.secureInt(Request.Params["QuizID"]) + @" as [ID]
                                ) AS [_]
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
            try
            {
                ddl_Quiz_ID.SelectedValue = Request.Params["QuizID"];
                ui_Quiz_ID.Visible = true;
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

        #region Load Status
        if (Request.Params["Status"] != null && Request.Params["Status"].Trim() != "")
        {
            try
            {
                ddl_Status.SelectedValue = Server.UrlDecode(Request.Params["Status"]);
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



            SELECT  ROW_NUMBER() OVER (ORDER BY [OnAt] ASC) as [RowNo],
                    *,
                    dbo.[f_Quizzes_Title]([Quiz_ID],@Lang_ID) as [Quiz_Title],
                    dbo.[f_User__Name](     [User--ID]
                                            ,[User--Name]
                                            ,[User--Gender]
                                            ,[User--Mobile]
                                            ,[User--Email]
                                            ,[User--isActive]
                                            ,1
                                            ,@Lang_ID
                                            ,1          ) as [User__Name],
                    dbo.[f_QuizzesBonusTrialsUsers__canEdit](   [ID]
                                                                ,[Quiz_ID]
                                                                ,[User_ID]
                                                                ,[OnAt]
                                                                ,[Expires_OnAt]
                                                                ,[Status]
                                                                ,[isUsed]
                                                                ,1
                                                                ,@Admin_ID      ) as [canEdit],
                    CASE 
                        WHEN [Expires_OnAt] is not NULL and [Expires_OnAt]<GETDATE() THEN 1
                        ELSE 0
                        END as [Expired]
            FROM    (   SELECT  * 
                                ,dbo.[f_Articles__isSupervisedBy_forUser](  [Article_ID]
                                                                            ,[OnAt]
                                                                            ,[User_ID]
                                                                            ,@Admin_ID
                                                                            ,@Admin_OnAt    ) as [__isSupervisedBy]
                        FROM    (   SELECT  *
                                            
                                    FROM    (   SELECT  [ID]
                                                        ,[Quiz_ID]
                                                        ,[User_ID]
                                                        ,[OnAt]
                                                        ,[Expires_OnAt]
                                                        ,[Status]
                                                        ,[isUsed]
                                                        ,dbo.[f_ArticlesStructure_ArticleID](
                                                                dbo.[f_Quizzes_ArticleStructureID]( [Quiz_ID] )
                                                                                            ) as [Article_ID]
                                                        ,Users.*
                                                FROM    [dbo].[Quizzes_bonusTrials-Users]
                                                        INNER JOIN (    SELECT  [ID] as [User--ID]
                                                                                ,[Name] as [User--Name]
                                                                                ,[Gender] as [User--Gender]
                                                                                ,[Mobile] as [User--Mobile]
                                                                                ,[Email] as [User--Email]
                                                                                ,[isActive] as [User--isActive]
                                                                        FROM    dbo.Users 
                                                                        WHERE   1=1 "
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_ID.Text) ? @" and 
                                                                                [ID]=" + Basic.secureInt(txt_srch_User_ID.Text) : "")
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_Name.Text) ? @" and 
                                                                                [Name] like N'%" + Basic.secureStr(txt_srch_User_Name.Text) + "%'" : "")
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_Mobile.Text) ? @" and 
                                                                                [Mobile]=" + Basic.secureInt(Basic.f_Mobile__ForDBuse(txt_srch_User_Mobile.Text)) : "") + @"   ) AS [Users]
                                                            ON [Quizzes_bonusTrials-Users].User_ID = Users.[User--ID]
                                                WHERE   1=1"
                                                            + (ddl_Status.SelectedIndex == 1 ? @" and 
                                                        [Status] is NULL" : "")
                                                            + (ddl_Status.SelectedIndex >= 2 && ddl_Status.SelectedIndex <= 3 ? @" and 
                                                        [Status]=" + Basic.secureInt(ddl_Status.SelectedValue) : "")
                                                            + (ddl_Status.SelectedIndex == 4 ? @" and 
                                                        [Status]=1 and 
                                                        [isUsed]=1" : "")
                                                            + (ddl_Status.SelectedIndex == 5 ? @" and 
                                                        [Status]=1 and 
                                                        [isUsed] is NULL and 
                                                        [Expires_OnAt]<GETDATE()" : "")
                                                            + (ddl_Quiz_ID.SelectedIndex > 0 ? @" and 
                                                        [Quiz_ID]=" + Basic.secureInt(ddl_Quiz_ID.SelectedValue) : "")
                                                            + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                                                        [OnAt]>=dbo.[F_Date_toFirstMinute]('" + Basic.secureDate(txt_srch_From_On.Text) + "')" : "")
                                                            + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                                                        [OnAt]<=dbo.[F_Date_toLastMinute]('" + Basic.secureDate(txt_srch_To_On.Text) + "')" : "") + @"   
                                            ) AS [_]
                                ) AS [_]
                    ) AS [_]
            WHERE   [__isSupervisedBy]>0

                                            ");

        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        string str_SQL = "";

        str_SQL += @"

                        DECLARE @ID bigint
                        SET @ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                        DECLARE @User_ID bigint
                        SET @User_ID = dbo.[f_QuizzesbonusTrialsUsers_UserID](@ID)

                    ";

        switch (e.CommandName)
        {
            case "Approve":
                #region Continue Item
                ref_Basic.DBAcc.CommandExc(
                                        str_SQL+ @"

                        DECLARE @QuizBonusTrialsExp bigint
                        SET @QuizBonusTrialsExp=dbo.[f_Modules_QuizBonusTrialsExp]()

                                        

                        UPDATE  [dbo].[Quizzes_bonusTrials-Users]
                        SET     [Status]=1 
                                ,[Approved_OnAt]=GETDATE()
                                ,[Expires_OnAt]=CASE
                                                    WHEN @QuizBonusTrialsExp is NULL THEN NULL
                                                    ELSE DATEADD(DD,@QuizBonusTrialsExp,GETDATE())
                                                    END
                        WHERE   [ID] = @ID



                        EXECUTE dbo.[sp_Alerts__Add]    9
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                                                ");
                #endregion
                break;
            case "Decline":
                #region Stop Item
                ref_Basic.DBAcc.CommandExc(
                                        str_SQL+@"

                        UPDATE  [dbo].[Quizzes_bonusTrials-Users]
                        SET     [Status]=0 
                        WHERE   [ID] = @ID



                        EXECUTE dbo.[sp_Alerts__Add]    9
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                                        ");
                #endregion
                break;
        }
        Response.Redirect(Request.RawUrl);
        //getall();
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values


        //UserID
        if (txt_srch_User_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_User_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        //UserName
        if (txt_srch_User_Name.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserName", Server.UrlEncode(txt_srch_User_Name.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserName");
        }

        //UserMobile
        if (txt_srch_User_Mobile.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserMobile", Server.UrlEncode(txt_srch_User_Mobile.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserMobile");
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

        //Status
        if (ddl_Status.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Status", Server.UrlEncode(ddl_Status.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Status");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}