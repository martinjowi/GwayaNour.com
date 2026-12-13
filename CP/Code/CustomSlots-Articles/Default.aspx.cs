using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_CustomSlotsArticles_Default : BASE_AdminPage
{
    public string str_FilesFolder = "/Photos/CustomSlots-Articles";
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
            f_LoadDDLs();
            lnk_New.NavigateUrl += "?1=1"
                + (ddl_srch_CustomSlot_ID.SelectedIndex > 0 ? "&CustomSlotID="+ddl_srch_CustomSlot_ID.SelectedValue : "")
                +"&retURL=" + Server.UrlEncode(Request.RawUrl);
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

        #region Load CustomSlot_ID
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_CustomSlots_Name*]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                                        FROM    [dbo].[CustomSlots]
                                        WHERE   [isActive]=1
                                    ) AS [_]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_srch_CustomSlot_ID.Items[0];
        ddl_srch_CustomSlot_ID.DataSource = DS;
        ddl_srch_CustomSlot_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_CustomSlot_ID.DataTextField = "Name";
        ddl_srch_CustomSlot_ID.DataValueField = "ID";
        ddl_srch_CustomSlot_ID.DataBind();
        ddl_srch_CustomSlot_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["CustomSlotID"]))
        {
            try
            {
                ddl_srch_CustomSlot_ID.SelectedValue = Request.Params["CustomSlotID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load On_From
        if (Request.Params["OnFrom"] != null && Request.Params["OnFrom"].Trim() != "")
        {
            try
            {
                txt_On_From.Text = Server.UrlDecode(Request.Params["OnFrom"]);
            }
            catch { }
        }
        #endregion

        #region Load On_To
        if (Request.Params["OnTo"] != null && Request.Params["OnTo"].Trim() != "")
        {
            try
            {
                txt_On_To.Text = Server.UrlDecode(Request.Params["OnTo"]);
            }
            catch { }
        }
        #endregion
    }

    void getall()
    {
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            SELECT  *
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                * 
                        FROM    (   
                                    SELECT  [ID]
                                            ,NULL as [Article_ID]
                                            ,dbo.[f_CustomSlotsArticles_Title]([ID],@Lang_ID) as [Title]
                                            ,dbo.[f_CustomSlotsArticles_Description]([ID],@Lang_ID) as [Description]
                                            ,[SVG]
                                            ,[Image_ext]
                                            ,[CustomSlot_ID]
                                            ,[Weight]
                                            ,[Shows]
                                            ,[Clicks]
                                            ,[From_OnAt]
                                            ,[To_OnAt]
                                            ,[Order]
                                            ,[Link_URL]
                                            ,[Link_Target]
                                            ,[isActive]
                                            ,0 as [_Type]
                                    FROM    [dbo].[CustomSlots_Articles]
                                    WHERE   1=1" +
                                                (ddl_srch_CustomSlot_ID.SelectedIndex > 0 ? @" and 
                                            [CustomSlot_ID]="+Basic.secureInt(ddl_srch_CustomSlot_ID.SelectedValue) : "") + @"
                                ) AS [_] 
                        WHERE   [isActive] is not NULL" +
                                    (txt_On_From.Text.Trim() != "" ? @" and 
                                [To_OnAt]>='"+Basic.secureDate(txt_On_From.Text)+@"'":"")+
                                    (txt_On_To.Text.Trim() != "" ? @" and 
                                [From_OnAt]<='"+Basic.secureDate(txt_On_To.Text)+@"'":"")+ @"
                    ) AS [_]





            SELECT dbo.[f_CustomSlots_canCustomArticles]("+(ddl_srch_CustomSlot_ID.SelectedIndex>0?Basic.secureInt(ddl_srch_CustomSlot_ID.SelectedValue):"NULL")+@")


                                            ");
        
        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_List.Items)
        {
            if (c.FindControl("btn_X0") != null)
            {
                LinkButton lnkB = (LinkButton)c.FindControl("btn_X0");
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confiem Deletion');";
            }
            if (c.FindControl("btn_X1") != null)
            {
                LinkButton lnkB = (LinkButton)c.FindControl("btn_X1");
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confiem Deletion');";
            }
        }
        #endregion

        if (!Basic.f_DS_isEmpty(DS, 1)
            && Basic.bool_isTrue(DS.Tables[1].Rows[0][0]))
        {
            lnk_New.Visible = true;
        }
        else
        {
            lnk_New.Visible = false;
        }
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
                        FROM    [dbo].[CustomSlots_Articles] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                    //-----
                    if (System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "\\" + e.CommandArgument.ToString().Trim()))
                    {
                        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "\\" + e.CommandArgument.ToString().Trim(), true);
                    }
                    //-----
                }
                catch
                {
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

        //CustomSlot_ID
        if (ddl_srch_CustomSlot_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "CustomSlotID", Server.UrlEncode(ddl_srch_CustomSlot_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "CustomSlotID");
        }

        //OnFrom
        if (txt_On_From.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "OnFrom", Server.UrlEncode(txt_On_From.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "OnFrom");
        }

        //On_To
        if (txt_On_To.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "OnTo", Server.UrlEncode(txt_On_To.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "OnTo");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}