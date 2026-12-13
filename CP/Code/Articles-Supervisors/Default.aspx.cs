using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ArticlesSupervisors_Default : BASE_AdminPage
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
            lnk_New.NavigateUrl += "?"
                + "retURL=" + Server.UrlEncode(Request.RawUrl)
                + (!string.IsNullOrEmpty(Request.Params["ArticleID"]) ? "&ArticleID=" + Request.Params["ArticleID"] : "")
                + (!string.IsNullOrEmpty(Request.Params["AdminID"]) ? "&AdminID=" + Request.Params["AdminID"] : "");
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

        #region //Load HEADER
        /*
        str_SQL = @"    

                        SELECT  dbo.[f_Articles_Title]( " + Basic.secureInt(Request.Params["ArticleID"]) + @"
                                                        ,"+config_Lang_ID.ToString()+ @"                             )
                                ,dbo.[f_Articles_ParentIDs](" + Basic.secureInt(Request.Params["ArticleID"]) + @",0)

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        lnk_header_Articles.HRef = "../Articles/"
            +(DS.Tables[0].Rows[0][1]!=Convert.DBNull?"?Prnt="+DS.Tables[0].Rows[0][1].ToString().Replace(",",";"):"");
        lnk_header_Articles.InnerText = DS.Tables[0].Rows[0][0].ToString();
        */
        #endregion

        #region set UP
        lnk_Parent_Up.Visible = false;
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            lnk_Parent_Up.Visible = true;
            lnk_Parent_Up.HRef = "../Articles/";
        }
        else if (!string.IsNullOrEmpty(Request.Params["AdminID"]))
        {
            lnk_Parent_Up.Visible = true;
            lnk_Parent_Up.HRef = "../Supervisors/";
        }
        #endregion

        #region Load Admins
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
        li = ddl_srch_Admin_ID.Items[0];
        ddl_srch_Admin_ID.DataSource = DS;
        ddl_srch_Admin_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_Admin_ID.DataTextField = "Name";
        ddl_srch_Admin_ID.DataValueField = "ID";
        ddl_srch_Admin_ID.DataBind();
        ddl_srch_Admin_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["AdminID"]))
        {
            try
            {
                ddl_srch_Admin_ID.SelectedValue = Request.Params["AdminID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load Name
        if (Request.Params["ArticleID"] != null && Request.Params["ArticleID"].Trim() != "")
        {
            try
            {
                txt_srch_Article_ID.Text = Server.UrlDecode(Request.Params["ArticleID"]);
            }
            catch { }
        }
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
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"
        
            DECLARE @OnAt as smalldatetime
            SET @OnAt=dbo.[OnAt-Now]()


            SELECT      * 
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                    * 
                            FROM    (   SELECT  [ID]
                                                ,[Article_ID]
                                                ,dbo.[f_Admins_Name]([Supervisor_Admin_ID]) as [Name]
                                                ,[From_On]
                                                ,[To_On]
                                                ,@OnAt as [OnAt-Now]
                                        FROM    [dbo].[Articles-Supervisors]
                                        WHERE   1=1"
                                                    + (ddl_srch_Admin_ID.SelectedIndex > 0 ? @" and 
                                                [Supervisor_Admin_ID]=" + Basic.secureInt(ddl_srch_Admin_ID.SelectedValue) : "")
                                                    + (!string.IsNullOrEmpty(txt_srch_Article_ID.Text) ? @" and 
                                                [Article_ID]=" + Basic.secureInt(txt_srch_Article_ID.Text) : "")
                                                    + (!string.IsNullOrEmpty(txt_srch_From_On.Text) ? @" and 
                                                (   [To_On] is NULL or 
                                                    [To_On]>=" + "'" + Basic.secureDate(txt_srch_From_On.Text) + "'" + "    )" : "")
                                                    + (!string.IsNullOrEmpty(txt_srch_To_On.Text) ? @" and 
                                                (   [From_On] is NULL or 
                                                    [From_On]<=" + "'" + Basic.secureDate(txt_srch_To_On.Text) + "'" + "    )" : "") + @"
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
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confiem Cancelation');";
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
                        FROM    [dbo].[Articles-Supervisors]
                        WHERE   (   [From_On] is not NULL and 
                                    [From_On]>dbo.[OnAt-Now]()   ) and 
                                [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @"



                        UPDATE  [dbo].[Articles-Supervisors]
                        SET     [To_On]=dbo.[OnAt-Now]()
                        WHERE   (   [From_On] is NULL or 
                                    [From_On]<=dbo.[OnAt-Now]()   ) and 
                                [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @"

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

        //AdminID
        if (ddl_srch_Admin_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "AdminID", Server.UrlEncode(ddl_srch_Admin_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "AdminID");
        }

        //Name
        if (txt_srch_Article_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "ArticleID", Server.UrlEncode(txt_srch_Article_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "ArticleID");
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