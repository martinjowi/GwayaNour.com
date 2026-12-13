using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Admins_Default : BASE_AdminPage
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
            lnk_New.NavigateUrl += "?retURL=" + Server.UrlEncode(Request.RawUrl);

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

        #region Load Organizations
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Organizations_Name]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                                                ,[isActive]
                                        FROM    [dbo].[Organizations]
                                        WHERE   [isActive] is not NULL
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_srch_Organization_ID.Items[0];
        ddl_srch_Organization_ID.DataSource = DS;
        ddl_srch_Organization_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_Organization_ID.DataTextField = "Name";
        ddl_srch_Organization_ID.DataValueField = "ID";
        ddl_srch_Organization_ID.DataBind();
        ddl_srch_Organization_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["OrganizationID"]))
        {
            try
            {
                ddl_srch_Organization_ID.SelectedValue = Request.Params["OrganizationID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load Name
        if (Request.Params["Name"] != null && Request.Params["Name"].Trim() != "")
        {
            try
            {
                txt_srch_Name.Text = Server.UrlDecode(Request.Params["Name"]);
            }
            catch { }
        }
        #endregion
    }

    void getall()
    {
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                * 
                        FROM    (   SELECT  [ID]
                                            ,[Name]
                                            ,[Level]
                                            ,[UserName]
                                            ,[Password]
                                            ,[isActive]
                                    FROM    [dbo].[Admins]
                                    WHERE   [isActive] is not NULL "
                                                + (ddl_srch_Organization_ID.SelectedIndex > 0 ? @" and 
                                            [Organization_ID]=" + Basic.secureInt(ddl_srch_Organization_ID.SelectedValue) : "")
                                                + (!string.IsNullOrEmpty(txt_srch_Name.Text) ? @" and 
                                            [Name] like N'%" + Basic.secureStr(txt_srch_Name.Text)+"%'" : "") + @"
                                ) AS [t_Admins] 
                    ) AS [t_Admins]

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
                                                --Delete Admin
                                                DELETE  
                                                FROM    [dbo].[Admins] 
                                                WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 
                                            ");
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
                #endregion
                break;
            case "Stop":
                #region Stop Item
                ref_Basic.DBAcc.CommandExc(@"
                                        UPDATE  [dbo].[Admins]
                                        SET     [isActive]=0 
                                        WHERE   [ID] = " + Basic.secureInt(e.CommandArgument.ToString()));
                #endregion
                break;
            case "Continue":
                #region Continue Item
                ref_Basic.DBAcc.CommandExc(@"
                                        UPDATE  [dbo].[Admins]
                                        SET     [isActive]=1 
                                        WHERE   [ID] = " + Basic.secureInt(e.CommandArgument.ToString()));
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

        //Organization_ID
        if (ddl_srch_Organization_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "OrganizationID", Server.UrlEncode(ddl_srch_Organization_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "OrganizationID");
        }

        //Name
        if (txt_srch_Name.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Name", Server.UrlEncode(txt_srch_Name.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Name");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}