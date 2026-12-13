using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Classes_Default : BASE_AdminPage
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

        #region Load Supervisors
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,[Name]
                                        FROM    [dbo].[Admins]
                                        WHERE   dbo.[f_AdminsPrivileges__EXISTS]([ID],3)=1
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_srch_Supervisor_Admin_ID.Items[0];
        ddl_srch_Supervisor_Admin_ID.DataSource = DS;
        ddl_srch_Supervisor_Admin_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_Supervisor_Admin_ID.DataTextField = "Name";
        ddl_srch_Supervisor_Admin_ID.DataValueField = "ID";
        ddl_srch_Supervisor_Admin_ID.DataBind();
        ddl_srch_Supervisor_Admin_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["AdminID"]))
        {
            try
            {
                ddl_srch_Supervisor_Admin_ID.SelectedValue = Request.Params["AdminID"];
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
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [From_On] ASC) as [RowNo]
                                ,*
                        FROM    (   SELECT  [ID]
                                            ,[Supervisor_Admin_ID]
                                            ,dbo.[f_Admins_Name]([Supervisor_Admin_ID]) as [Supervisor_Admin_Name]
                                            ,[From_On]
                                            ,[To_On]
                                            ,[auto_isActive]
                                            ,[auto_Max]
                                            ,[auto_From_On]
                                            ,[auto_To_On]
                                            ,[isActive]
                                    FROM    [dbo].[Classes]
                                    WHERE   [isActive] is not NULL and 
                                            dbo.[f_Classes__isShow_forAdmin](   [ID]
                                                                                ,[Supervisor_Admin_ID]
                                                                                ,[From_On]
                                                                                ,[To_On]
                                                                                ,[isActive]
                                                                                ,1
                                                                                ," + Basic.secureInt(config_AdminID) + @"
                                                                                ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @"   )>0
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
                        FROM    [dbo].[Classes] 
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

        #region add Search values

        //Admin_ID
        if (ddl_srch_Supervisor_Admin_ID.SelectedValue.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "AdminID", Server.UrlEncode(ddl_srch_Supervisor_Admin_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "AdminID");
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