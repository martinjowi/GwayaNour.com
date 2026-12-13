using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ArticlesStructureItems_Default : BASE_AdminPage
{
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
        str_FilesFolder += "/" + Request.Params["StructureID"].Trim() + "/Items";

        
        if (!Page.IsPostBack)
        {
            f_dealWith_isDirectItems();

            //------------------

            lnk_New.NavigateUrl += "?"
                + "ArticleID=" + Request.Params["ArticleID"]
                + "&StructureID=" + Request.Params["StructureID"]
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

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        /*
        lnk_header_Articles.HRef = "../Articles/"
            + (DS.Tables[0].Rows[0][1] != Convert.DBNull ? "?Prnt=" + DS.Tables[0].Rows[0][1].ToString().Replace(",", ";") : "");
        */
        lnk_header_Articles.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][0].ToString())?DS.Tables[0].Rows[0][0].ToString():"<";

        lnk_header_ArticlesStructure.HRef = "../ArticlesStructure/?ArticleID=" + Request.Params["ArticleID"];
        lnk_header_ArticlesStructure.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][2].ToString()) ? DS.Tables[0].Rows[0][2].ToString() : "<";
        #endregion
        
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

                                dbo.[f_ArticlesStructure_isDirectItems](" + Basic.secureInt(Request.Params["StructureID"]) + @")

                                        )

                                        ");

        //xxxxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
            return;
        //xxxxxxxxxxx

        switch (Convert.ToInt32(DS.Tables[0].Rows[0][0]))
        {
            case 1:
            case 2:
                return;
                break;
            case 3:
                Response.Redirect("../Articles/Edit.aspx?ID=" + Request.Params["ArticleID"] + "&isDirectItems=" + DS.Tables[0].Rows[0][0].ToString());
                break;
        }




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
                                                ,dbo.[f_ArticlesStructureItems_Title]([ID],@Lang_ID) as [Title]
                                                ,dbo.[f_ArticlesStructureItems_Description]([ID],@Lang_ID) as [Description]
                                                ,[ArticleStructure_ID]
                                                ,[Image_ext]
                                                ,[FileExtension]
                                                ,[Order]
                                                ,[Link_URL]
                                                ,[Link_Target]
                                                ,[isActive]
                                                ,[From_OnAt]
                                                ,[To_OnAt]
                                        FROM    [dbo].[ArticlesStructure_Items]
                                    ) AS [_] 
                            WHERE   [isActive] is not NULL and 
                                    [ArticleStructure_ID]=" + Basic.secureInt(Request.Params["StructureID"]) + @"
                        ) AS [CustomSlots_Articles]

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
                        FROM    [dbo].[ArticlesStructure_Items] 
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