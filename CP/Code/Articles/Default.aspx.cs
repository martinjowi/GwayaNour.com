using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Articles_Default : BASE_AdminPage
{
    protected bool config_showAll = false;
    public bool config_isHPpublisher = true;

    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "../../../Photos/Articles";

    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion

        #region Set config_showAll
        config_showAll = true;
        config_isHPpublisher = config_showAll;
        #endregion

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            lnk_New.NavigateUrl += "?1=1"
                + (ddl_srch_Category_ID.SelectedIndex > 0 ? "&CategoryID=" + ddl_srch_Category_ID.SelectedValue : "")
                + (!string.IsNullOrEmpty(Request.Params["Prnt"]) ? "&Prnt=" + Request.Params["Prnt"] : "")
                + (!string.IsNullOrEmpty(Request.Params["TypeID"]) ? "&TypeID=" + Request.Params["TypeID"] : "")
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

        #region //Set Parent Link
        /*
        string str_Parent_ID = "NULL";
        if (Request.Params["Prnt"] == null || Request.Params["Prnt"] == "")
        {
            ui_Parent.Visible = false;
            lnk_Parent_Up.Visible = false;
        }
        else
        {
            ui_Parent.Visible = true;
            lnk_Parent_Up.Visible = true;
            /////////////////////////////
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
            /////////////////////////////
            lbl_Parent.InnerText = ref_Basic.DBAcc.DataSetSel("select dbo.[f_Articles_FullTitle](" + str_Parent_ID + "," + config_Lang_ID.ToString() + @")").Tables[0].Rows[0][0].ToString();
            /////////////////////////////
            lnk_Parent_Up.HRef = "../Articles/";
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                lnk_Parent_Up.HRef += "?Prnt=" + Request.Params["Prnt"].Substring(0, Request.Params["Prnt"].LastIndexOf(";"));
            }
        }
        */
        #endregion

        string str_SQL = "";

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                        WHERE   [canArticles]=1"
                                                    + (!config_showAll?@" and 
                                                dbo.[f_AdminsCategories__EXISTS](   "+Basic.secureInt(config_AdminID)+@"
                                                                                    ,[ID]                                       )=1 " : "")+@"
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
    }

    void getall()
    {
        DataSet DS;
        int int_rowsPerPage = 30;

        #region Set Parent Link
        string str_Parent_ID = null;
        if (string.IsNullOrEmpty(Request.Params["Prnt"]))
        {
            lnk_Parent_Up.Visible = false;
        }
        else
        {
            lnk_Parent_Up.Visible = true;
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Parent_ID bigint
                    SET @Parent_ID=" + str_Parent_ID + @"

                    SELECT dbo.[f_Articles_FullTitle](@Parent_ID," + config_Lang_ID.ToString() + @")

                    SELECT  dbo.[f_Articles__CategoryID](    @Parent_ID
                                                            ,NULL
                                                            ,NULL
                                                            ,0
                                                            ,999        )

                                            ");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?T=1&Prnt=" + str_Parent_ID +"&CategoryID="+DS.Tables[1].Rows[0][0].ToString()+ "'\"" : "") + "><a>" + str + "</a></li>";
                    i++;
                }
            }
            /////////////////////////////
            lnk_Parent_Up.HRef = "./?T=1" + "&CategoryID=" + DS.Tables[1].Rows[0][0].ToString();
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                lnk_Parent_Up.HRef += "&Prnt=" + Request.Params["Prnt"].Substring(0, Request.Params["Prnt"].LastIndexOf(";"));
            }
        }
        #endregion
        
        DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            DECLARE @OnAt as smalldatetime
            SET @OnAt=dbo.[OnAt-Now]()


            SELECT      * 
                        ,dbo.[ID_forUI]([ID]) as [ID_forUI]
                        ,dbo.[f_CustomSlotsArticlesRefs__COUNT](NULL,[ID],@OnAt,@OnAt,1) as [CustomSlotsRefs__COUNT]
                        ,dbo.[f_Categories_FullName]([__CategoryID]," + Basic.secureInt(config_Lang_ID) + @") as [Category_FullName]
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                    *
                                    ,dbo.[f_AdminsCategories__EXISTS](  " + Basic.secureInt(config_AdminID) + @"
                                                                        ,[Category_ID]                              ) as [AdminsCategories__EXISTS]
                            FROM    (   SELECT  [ID]
                                                ,dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
                                                ,dbo.[f_Articles_Description]([ID],@Lang_ID) as [Description]
                                                ,[Image_ext]
                                                ,[Shows]
                                                ,[Clicks]
                                                ,[From_OnAt]
                                                ,[To_OnAt]
                                                ,[Status]
                                                ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                ,[Category_ID]
                                                                                ,[Parent_ID]
                                                                                ,1
                                                                                ,999            ) as [Category_ID]
                                                ,[Parent_ID]
                                                ,[isActive]
                                                ,[KeyWords]
                                                ,[Order]
                                                ,dbo.[F_bitToInt]([isDirectItems]) as [isDirectItems_int]
                                                ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                ,[Category_ID]
                                                                                ,[Parent_ID]
                                                                                ,1
                                                                                ,999            ) as [__CategoryID]
                                        FROM    [dbo].[Articles]
                                        WHERE   [isActive] is not NULL
                                    ) AS [Articles] 
                            WHERE   1=1" +
                                        (ddl_srch_Category_ID.SelectedIndex > 0 ? @" and 
                                    dbo.[f_Categories_BelongsTo]([Category_ID]," + Basic.secureInt(ddl_srch_Category_ID.SelectedValue)+")=1" : "") +
                                        (txt_srch_Name.Text.Trim() != "" ? @" and 
                                    (
                                        dbo.[f_Articles_Title__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1 or 
                                        dbo.[f_Articles_Description__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1 
                                    )" : "") +
                                        (!Basic.isNULL(str_Parent_ID) ? (@" and 
                                    [Parent_ID]=" + str_Parent_ID) : @" and 
                                    [Parent_ID] is NULL") + @"
                        ) AS [Articles]
            WHERE       1=1 "
                            +(!config_showAll?@" and 
                        [AdminsCategories__EXISTS]=1" : "") + @"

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
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    return;
                //xxxxxxxxxx
                ui_err_DeleteFailed.Visible = false;
                try
                {
                    ref_Basic.DBAcc.CommandExc(@"    

                        DELETE  
                        FROM    [dbo].[Articles] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" and 
                                dbo.[f_AdminsCategories__EXISTS](   
                                                                    "+Basic.secureInt(config_AdminID)+ @"
                                                                    ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                                    ,NULL
                                                                                                    ,NULL
                                                                                                    ,0
                                                                                                    ,999    )
                                                                ) =1 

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
            case "ShowInHP":
                #region vvv
                if (!config_isHPpublisher)
                    return;
                //xxxxxxxxxx
                ref_Basic.DBAcc.CommandExc(@"    

                        DECLARE @Article_ID bigint
                        SET @Article_ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                        DECLARE @CustomSlot_ID tinyint
                        SET @CustomSlot_ID = 11

                        EXECUTE dbo.[sp_CustomSlotsArticlesRefs_Add]    @CustomSlot_ID
                                                                        ," + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                        ");
                #endregion
                break;
            case "HideInHP":
                #region vvv
                if (!config_isHPpublisher)
                    return;
                //xxxxxxxxxx
                ref_Basic.DBAcc.CommandExc(@"    

                        DECLARE @Article_ID bigint
                        SET @Article_ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                        EXECUTE dbo.[sp_CustomSlotsArticlesRefs_DelStop]    NULL
                                                                            ,NULL
                                                                            ,@Article_ID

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
        if (txt_srch_Name.Text.Trim()!="")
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