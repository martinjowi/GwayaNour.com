using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Certificates_Default : BASE_AdminPage
{
    public bool config_isHPpublisher = false;
    public string str_FilesFolder = "../../../Photos/Certificates";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion
        
        #region Set config_showAll
        config_isHPpublisher = Basic.bool_isTrue(
                            ref_Basic.DBAcc.DataSetSel(@"
            
            SELECT dbo.[f_AdminsCategories__EXISTS] (   " + Basic.secureInt(config_AdminID) + @"
                                                        ,-1                                         )

                                                        ").Tables[0].Rows[0][0]
                                                );
        #endregion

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
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo]
                                ,*
                        FROM    (   SELECT  [ID]
                                            ,dbo.[f_Certificates_Title]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,[hasImage]
                                            ,[From_On]
                                            ,[To_On]
                                            ,[isShowInHP]
                                            ,[isActive]
                                    FROM    [dbo].[Certificates]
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
                        FROM    [dbo].[Certificates] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
                #endregion
                break;
            case "ShowInHP":
                #region vvv
                ref_Basic.DBAcc.CommandExc(@"    

                        DECLARE @ID bigint
                        SET @ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                        UPDATE  [dbo].[Certificates]
                        SET     [isShowInHP] = 1
                        WHERE   [ID] = @ID

                                        ");
                #endregion
                break;
            case "HideInHP":
                #region vvv
                ref_Basic.DBAcc.CommandExc(@"

                        DECLARE @ID bigint
                        SET @ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                        UPDATE  [dbo].[Certificates]
                        SET     [isShowInHP] = NULL
                        WHERE   [ID] = @ID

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