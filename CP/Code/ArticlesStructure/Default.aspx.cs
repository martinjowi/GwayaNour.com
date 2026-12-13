using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ArticlesStructure_Default : BASE_AdminPage
{
    public string ival_Nav_Articles = null;
    public string str_FilesFolder = "../../../Photos/Articles";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion
        
        str_FilesFolder += "/" + Request.Params["ArticleID"].Trim() + "/Structure";

        if (!Page.IsPostBack)
        {
            f_dealWith_isDirectItems();

            //------------------------

            lnk_New.NavigateUrl += "?"
                +"ArticleID="+Request.Params["ArticleID"]
                +"&retURL=" + Server.UrlEncode(Request.RawUrl);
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

        
    }
    
    protected void f_dealWith_isDirectItems()
    {

        if (string.IsNullOrEmpty(Request.Params["isDirectItems"])
            || Convert.ToInt32(Request.Params["isDirectItems"]) <= 1)
        {
            return;
        }

        //xxxxxxxxxxxxxxxxxxxxxxx

        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT dbo.[F_bitToInt] (

                                dbo.[f_Articles_isDirectItems](" + Basic.secureInt(Request.Params["ArticleID"]) + @")

                                        )

                                        ");

        //xxxxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
            return;
        //xxxxxxxxxxx

        switch (Convert.ToInt32(DS.Tables[0].Rows[0][0]))
        {
            case 1:
                return;
                break;
            case 2:
                DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [ID]
                FROM    [dbo].[ArticlesStructure]
                WHERE   [Article_ID]=" + Basic.secureInt(Request.Params["ArticleID"]) + @"

                                                ");
                if (Basic.f_DS_isEmpty(DS))
                {
                    Response.Redirect("../Articles/Edit.aspx?ID=" + Request.Params["ArticleID"] + "&isDirectItems=" + DS.Tables[0].Rows[0][0].ToString());
                }
                else if (DS.Tables[0].Rows.Count == 1)
                {
                    Response.Redirect("../ArticlesStructure-Items/?ArticleID=" + Request.Params["ArticleID"]
                                                                    + "&StructureID="+DS.Tables[0].Rows[0][0].ToString()
                                                                    + "&isDirectItems=" + DS.Tables[0].Rows[0][0].ToString());
                }
                else
                {
                    return;
                }
                    break;
            case 3:
                Response.Redirect("../Articles/Edit.aspx?ID=" + Request.Params["ArticleID"] + "&isDirectItems=" + DS.Tables[0].Rows[0][0].ToString());
                break;
        }


        

    }

    void getall()
    {
        DataSet DS;

        #region Set Articles Nav
        string str_Article_ID = null;
        if (string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
        }
        else
        {
            if (Request.Params["ArticleID"].IndexOf(";") > 0)
            {
                str_Article_ID = Request.Params["ArticleID"].Remove(0, Request.Params["ArticleID"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Article_ID = Request.Params["ArticleID"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Article_ID bigint
                    SET @Article_ID = " + str_Article_ID + @"


                    SELECT  dbo.[f_Articles_FullTitle](@Article_ID," + config_Lang_ID.ToString() + @")

                    SELECT  dbo.[f_Articles_ParentID](@Article_ID)

                    SELECT dbo.[f_Articles__CategoryID](    @Article_ID
                                                            ,NULL
                                                            ,NULL
                                                            ,0
                                                            ,999        )

                                            ");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Articles = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    i++;
                    ival_Nav_Articles += "<li "
                                            + (i == 1 ? " onclick=\"document.location='../Articles/?T=1&CategoryID=" + DS.Tables[2].Rows[0][0].ToString() + "'\"" : "")
                                            + (i > 1 && i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='../Articles/?T=1&Prnt=" + DS.Tables[1].Rows[0][0].ToString() + "'\"" : "") 
                                            + "><a>" + str + "</a></li>";
                }
            }
        }
        #endregion

        int int_rowsPerPage = 30;
        
        DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            SELECT      * 
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                    * 
                            FROM    (   SELECT  [ID]
                                                ,[Article_ID]
                                                ,[Type_ID]
                                                ,dbo.[f_ArticlesStructureTypes_Name]([Type_ID],@Lang_ID) as [Type_Name]
                                                ,[Order]
                                                ,[Image_ext]
                                                ,[BackColor]
                                                ,[ForeColor]
                                                ,[From_OnAt]
                                                ,[To_OnAt]
                                                ,dbo.[F_bitToInt](
                                                        dbo.[f_ArticlesStructure_isDirectItems]([ID])
                                                                 ) as [isDirectItems_int]
                                        FROM    [dbo].[ArticlesStructure]
                                    ) AS [ArticlesStructure] 
                            WHERE   [Article_ID]=" + Basic.secureInt(Request.Params["ArticleID"]) + @"
                        ) AS [ArticlesStructure]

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
                        FROM    [dbo].[ArticlesStructure] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                    //-----
                    if (System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "\\" + e.CommandArgument.ToString().Trim()))
                    {
                        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "\\" + e.CommandArgument.ToString().Trim(), true);
                    }
                    //-----
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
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