using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersMessages_Default : BASE_AdminPage
{
    public string str_ParentLinks_HTML;
    public string str_Search_HTML="";


    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion
        ////////////////////////////////////////////////////////////////////////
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

        #region Load UsersMessages_Types
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_UsersMessagesTypes_Name]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                                        FROM    [dbo].[UsersMessages_Types]
                                    ) AS [Governorates]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Type_ID.Items[0];
        ddl_Type_ID.DataSource = DS;
        ddl_Type_ID.DataMember = DS.Tables[0].TableName;
        ddl_Type_ID.DataTextField = "Name";
        ddl_Type_ID.DataValueField = "ID";
        ddl_Type_ID.DataBind();
        ddl_Type_ID.Items.Insert(0, li);
        #region set Passed Value
        if (Request.Params["Type_ID"] != null && Request.Params["Type_ID"].Trim() != "")
        {
            try
            {
                ddl_Type_ID.SelectedValue = Request.Params["Type_ID"];
            }
            catch { }
        }
        #endregion
        #endregion
    }


    void getall()
    {
        string str_SQL = "";
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       

            SELECT      *
            FROM        (   SELECT  [ID]
                                    ,[Type_ID]
                                    ,dbo.[OnAt]([OnAt]) as [OnAt]
                                    ,[Name]
                                    ,[Email]
                                    ,[Phone]
                                    ,[Message]
                                    ,[Status]
                            FROM    [dbo].[UsersMessages]
                            WHERE   1=1" +
                                        (ddl_Type_ID.SelectedIndex > 0 ? @" and 
                                    [Type_ID] = " + Basic.secureInt(ddl_Type_ID.SelectedValue) : "") + @"
                        ) AS [_]
            ORDER BY    [OnAt] DESC
                                                        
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
                //-----
                try
                {
                    ref_Basic.DBAcc.DataSetSel(@"   

                        DELETE 
                        FROM    [dbo].[UsersMessages]
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument) + @"                                                         

                                                ");
                }
                catch
                {
                    ui_err_DeleteFailed.Visible = true;
                    return;
                }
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

        //Type_ID
        if (ddl_Type_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Type_ID", Server.UrlEncode(ddl_Type_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Type_ID");
        }
        
        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}