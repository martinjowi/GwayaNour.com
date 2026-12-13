using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Languages_Default : BASE_AdminPage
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
            getall();
        }
    }

    void getall()
    {
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
                                                    SELECT  * 
                                                    FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                                                        * 
                                                                FROM    (   SELECT  [ID]
                                                                                    ,dbo.[f_Languages_Name]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                                                                                    ,[Symbol]
                                                                                    ,[isActive]
                                                                                    ,[isShow]
                                                                                    ,[isDefault]
                                                                            FROM    [dbo].[Languages]
                                                                            WHERE   [isActive] is not NULL 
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
                                                FROM    [dbo].[Languages] 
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
        //getall();
    }
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
        //getall();
    }
}