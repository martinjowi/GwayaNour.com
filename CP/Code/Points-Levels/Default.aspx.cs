using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_PointsLevels_Default : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {       
        if (!Page.IsPostBack)
        {
            lnk_New.NavigateUrl += "?retURL=" + Server.UrlEncode(Request.RawUrl);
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

    void getall()
    {
        DataSet DS;        
        
        DS = ref_Basic.DBAcc.DataSetSel(@"       

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Points_From] ASC) as [RowNo],
                                * 
                                ,dbo.[f_Categories_hasArticles]([ID]) as [hasArticles]
                        FROM    (   SELECT  [ID]
                                            ,dbo.[f_PointsLevels_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,[iconSVG]
                                            ,[Points_From]
                                    FROM    [dbo].[Points_Levels]
                                ) AS [_] 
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
                        FROM    [dbo].[Points_Levels] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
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

        

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}