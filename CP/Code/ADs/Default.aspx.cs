using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ADs_Default : BASE_AdminPage
{
    protected bool config_showAll = false;
    public bool config_isHPpublisher = false;

    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "../../../Photos/ADs";

    public void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            lnk_New.NavigateUrl += "?1=1"
                + "&retURL=" + Server.UrlEncode(Request.RawUrl);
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

        #region Load ShowOnAtFrom
        if (Request.Params["ShowOnAtFrom"] != null && Request.Params["ShowOnAtFrom"].Trim() != "")
        {
            try
            {
                txt_ShowOnAt_From.Text = Server.UrlDecode(Request.Params["ShowOnAtFrom"]);
            }
            catch { }
        }
        #endregion

        #region Load ShowOnAtTo
        if (Request.Params["ShowOnAtTo"] != null && Request.Params["ShowOnAtTo"].Trim() != "")
        {
            try
            {
                txt_ShowOnAt_To.Text = Server.UrlDecode(Request.Params["ShowOnAtTo"]);
            }
            catch { }
        }
        #endregion
    }

    void getall()
    {
        DataSet DS;
        int int_rowsPerPage = 30;
        
        DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"


            SELECT      * 
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Tracking_ID] ASC) as [RowNo],
                                    *
                            FROM    (   SELECT  [ID]
                                                ,dbo.[f_ADs_Title](  [ID]
                                                                    ,@Lang_ID   ) as [Title]
                                                ,[Tracking_ID]
                                                ,[ShowMode]
                                                ,[Admin_ID]
                                                ,[DeviceType]
                                                ,[On]
                                                ,[ShowOn_From]
                                                ,[ShowOn_To]
                                                ,[isImmediate]
                                                ,[URL]
                                                ,[URL_Target]
                                                ,[Logo_ext]
                                                ,[Image_ext]
                                                ,[Shows_count]
                                                ,[Shows_Max]
                                                ,[Visits_count]
                                                ,[isActive]
                                                ,[audiance_hasMembership]
                                                ,[audiance_Age_From]
                                                ,[audiance_Age_To]
                                                ,[audiance_Gender]
                                        FROM    [dbo].[ADs]
                                        WHERE   [isActive] is not NULL
                                    ) AS [_] 
                            WHERE   1=1"
                                        + (txt_ShowOnAt_From.Text.Trim() != "" ? @" and 
                                    (
                                        [ShowOnAt_To] is NULL or 
                                        [ShowOnAt_To] >= CAST('" + Basic.secureDate(txt_ShowOnAt_From.Text) + @"' as date)
                                    )" : "")
                                        + (txt_ShowOnAt_To.Text.Trim() != "" ? @" and 
                                    (
                                        [ShowOnAt_From] is NULL or 
                                        [ShowOnAt_From] <= CAST('" + Basic.secureDate(txt_ShowOnAt_To.Text) + @"' as date)
                                    )" : "") + @"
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
                        FROM    [dbo].[ADs] 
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

        //ShowOnAt_From
        if (txt_ShowOnAt_From.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "ShowOnAtFrom", Server.UrlEncode(txt_ShowOnAt_From.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "ShowOnAtFrom");
        }

        //ShowOnAt_To
        if (txt_ShowOnAt_To.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "ShowOnAtTo", Server.UrlEncode(txt_ShowOnAt_To.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "ShowOnAtTo");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}