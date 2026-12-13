using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Classifications_Default : BASE_AdminPage
{
    public string ival_Nav_Cats = null;
    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "/Photos/Classifications";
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
            lnk_New.NavigateUrl += "?" 
                +(ddl_srch_Category_ID.SelectedIndex>0?"CategoryID="+ddl_srch_Category_ID.SelectedValue+"&":"")
                + (!string.IsNullOrEmpty(Request.Params["Prnt"]) ? "Prnt=" + Request.Params["Prnt"] + "&" : "") + "retURL=" + Server.UrlEncode(Request.RawUrl);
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

        #region Load Name
        if (Request.Params["Name"] != null && Request.Params["Name"].Trim() != "")
        {
            try
            {
                txt_srch_Name.Text = Server.UrlDecode( Request.Params["Name"] ); 
            }
            catch { }
        }
        #endregion

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                        WHERE   dbo.[f_CategoriesTypes_canClassifications]([Type_ID])=1 and 
                                                dbo.[f_AdminsCategories__EXISTS](   "+Basic.secureInt(config_AdminID)+@"
                                                                                    ,[ID]                                       )=1
                                    ) AS [Categories]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_srch_Category_ID.Items[0];
        ddl_srch_Category_ID.DataSource = DS;
        ddl_srch_Category_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_Category_ID.DataTextField = "Name";
        ddl_srch_Category_ID.DataValueField = "ID";
        ddl_srch_Category_ID.DataBind();
        ddl_srch_Category_ID.Items.Insert(0, li);
        /////////////////////////////////

        if (DS.Tables[0].Rows.Count == 1)
        {
            ddl_srch_Category_ID.SelectedIndex = 1;
            ui_srch_Category_ID.Visible = false;
        }

        /////////////////////////////////
        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
            try
            {
                ddl_srch_Category_ID.SelectedValue = Request.Params["CategoryID"];
            }
            catch { }
        }
        #endregion
        #endregion
    }

    void getall()
    {
        DataSet DS;

        #region Set Categories Nav
        string str_Category_ID = null;
        if (string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
        }
        else
        {
            if (Request.Params["CategoryID"].IndexOf(";") > 0)
            {
                str_Category_ID = Request.Params["CategoryID"].Remove(0, Request.Params["CategoryID"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Category_ID = Request.Params["CategoryID"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Categories_FullName](" + str_Category_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Cats = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    ival_Nav_Cats += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='../Categories/?Prnt=" + str_Category_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                    i++;
                }
            }
        }
        #endregion

        #region Set Parent Link
        string str_Parent_ID = null;
        if (Request.Params["Prnt"] == null || Request.Params["Prnt"] == "")
        {
            lnk_Parent_Up.Visible = false;
        }
        else
        {
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Classifications_FullName](" + str_Parent_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    i++;
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?Prnt=" + str_Parent_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                }
            }
            /////////////////////////////
            lnk_Parent_Up.HRef = "./";
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                lnk_Parent_Up.HRef += "?Prnt=" + Request.Params["Prnt"].Substring(0, Request.Params["Prnt"].LastIndexOf(";"));
            }
        }
        #endregion
        
        
        DS = ref_Basic.DBAcc.DataSetSel(@"    


            DECLARE @OnAt as smalldatetime
            SET @OnAt=dbo.[OnAt-Now]()

   

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                * 
                                ,dbo.[f_CustomSlotsClassificationsRefs__COUNT](NULL,[ID],@OnAt,@OnAt,1) as [CustomSlotsRefs__COUNT]
                        FROM    (   SELECT  [ID]
                                            ,dbo.[f_Classifications_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,[hasImage]
                                            ,[Parent_ID]
                                            ,[Category_ID]
                                            ,[isActive]
                                    FROM    [dbo].[Classifications]
                                ) AS [_] 
                        WHERE   1=1" +
                                    (ddl_srch_Category_ID.SelectedIndex>0 ? @" and 
                                [Category_ID]=" + Basic.secureInt(ddl_srch_Category_ID.SelectedValue) : "") +
                                    (txt_srch_Name.Text.Trim()!="" ? @" and 
                                dbo.[f_Classifications_Name__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1" : "") +
                                    (!string.IsNullOrEmpty(str_Parent_ID) ? (@" and 
                                [Parent_ID]=" + str_Parent_ID) : @" and 
                                [Parent_ID] is NULL") + @"
                    ) AS [Classifications]
            WHERE   dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                        ,[Category_ID]                                       )=1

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
                        FROM    [dbo].[Classifications] 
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
            case "ShowInHP":
                #region Delete Item
                ref_Basic.DBAcc.CommandExc(@"    

                        EXECUTE dbo.[sp_CustomSlotsClassificationsRefs_Add]     13
                                                                                ," + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                        ");
                #endregion
                break;
            case "HideInHP":
                #region Delete Item
                ref_Basic.DBAcc.CommandExc(@"    

                        EXECUTE dbo.[sp_CustomSlotsClassificationsRefs_DelStop]     NULL
                                                                                    ,13
                                                                                    ," + Basic.secureInt(e.CommandArgument.ToString()) + @" 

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

        //Category_ID
        if (ddl_srch_Category_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "CategoryID", Server.UrlEncode(ddl_srch_Category_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "CategoryID");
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