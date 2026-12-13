using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_QuestionsOptions_Default : BASE_AdminPage
{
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
            lnk_New.NavigateUrl += "?"
                + "ArticleID=" + Request.Params["ArticleID"]
                + "&StructureID=" + Request.Params["StructureID"]
                + "&QuestionID=" + Request.Params["QuestionID"]
                + "&retURL=" + Server.UrlEncode(Request.RawUrl);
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

                        SELECT  dbo.[f_Articles_Title]( " + Basic.secureInt(Request.Params["ArticleID"]) + @"
                                                        ," + config_Lang_ID.ToString() + @"                             )
                                ,dbo.[f_Articles_ParentIDs](" + Basic.secureInt(Request.Params["ArticleID"]) + @",0)
                                ,dbo.[f_ArticlesStructure_Title](" + Basic.secureInt(Request.Params["StructureID"]) + @"," + config_Lang_ID.ToString() + @")
                                ,dbo.[f_Questions_Title](" + Basic.secureInt(Request.Params["QuestionID"]) + @"," + config_Lang_ID.ToString() + @")

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        lnk_header_Articles.HRef = "../Articles/"
            + (DS.Tables[0].Rows[0][1] != Convert.DBNull ? "?Prnt=" + DS.Tables[0].Rows[0][1].ToString().Replace(",", ";") : "");
        lnk_header_Articles.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][0].ToString()) ? DS.Tables[0].Rows[0][0].ToString() : "<";

        lnk_header_ArticlesStructure.HRef = "../ArticlesStructure/?ArticleID=" + Request.Params["ArticleID"];
        lnk_header_ArticlesStructure.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][2].ToString()) ? DS.Tables[0].Rows[0][2].ToString() : "<";

        lnk_header_Question.HRef = "../Questions/?ArticleID=" + Request.Params["ArticleID"] + "&StructureID=" + Request.Params["StructureID"];
        lnk_header_Question.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][3].ToString()) ? DS.Tables[0].Rows[0][3].ToString() : "<";
        #endregion
        
    }

    void getall()
    {
        int int_rowsPerPage = 30;

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            SELECT  * 
            FROM    (       SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                    * 
                            FROM    (   SELECT  [ID]
                                                ,dbo.[f_QuestionsOptions_Title]([ID],@Lang_ID) as [Title]
                                                ,[Question_ID]
                                                ,[Order]
                                                ,[isCorrect]
                                                ,[isSystem]
                                                ,[isActive]
                                        FROM    [dbo].[Questions_Options]
                                    ) AS [_] 
                            WHERE   [isActive] is not NULL and 
                                    [isSystem] is NULL and 
                                    [Question_ID]=" + Basic.secureInt(Request.Params["QuestionID"]) + @"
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
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confiem Deletion');";
            }
        }
        #endregion
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        switch (e.CommandName)
        {
            case "Delete":
                #region Delete Item
                ui_err_DeleteFailed.Visible = false;
                try
                {
                    ref_Basic.DBAcc.CommandExc(@"    

                        DELETE  
                        FROM    [dbo].[Questions_Options] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
                #endregion
                break;
            case "isCorrect_setOn":
                #region _
                ref_Basic.DBAcc.CommandExc(@"    

                    UPDATE  [dbo].[Questions_Options]
                    SET     [isCorrect]=1
                    WHERE   [ID]=" + Basic.secureInt(e.CommandArgument) + @"

                                        ");
                #endregion
                break;
            case "isCorrect_setOff":
                #region _
                ref_Basic.DBAcc.CommandExc(@"    

                    UPDATE  [dbo].[Questions_Options]
                    SET     [isCorrect]=0
                    WHERE   [ID]=" + Basic.secureInt(e.CommandArgument) + @"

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