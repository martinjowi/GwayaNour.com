using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP__ArticlesSelect_Default : BASE_AdminPage
{
    protected int config_Type = 0;
    public bool bool_useSubs=false;
    protected string config_TableName, config_ArticleCol, config_Where;
    public string str_FilesFolder = "../../../Photos/Articles";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion

        config_Type = !string.IsNullOrEmpty(Request.Params["Type"]) ? Convert.ToInt32(Request.Params["Type"]) : config_Type;
        config_TableName = Server.UrlDecode(Request.Params["TableName"]);
        config_ArticleCol = Server.UrlDecode(Request.Params["ArticleCol"]);
        config_Where = Server.UrlDecode(Request.Params["Where"]);
        bool_useSubs = !string.IsNullOrEmpty(Request.Params["useSubs"]) ? Basic.bool_isTrue(Request.Params["useSubs"]) : false;

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            //if (Request.Params["T"] != null && Request.Params["T"].Trim() == "1")
            //{
                getall();
            //}
        }
    }

    protected void f_LoadDDLs()
    {
        DataSet DS;
        ListItem li;

        #region Set Parent Link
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
        #endregion

        string str_SQL = "";

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                        WHERE   1=1"
                                                    +(config_Type==1? @" and 
                                                dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                                    ,[ID]                                           )=1" : "")
                                                    + (!string.IsNullOrEmpty(config_TableName) && config_TableName.ToLower() == "classes-articles" ? @" and 
                                                dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                                    ,[ID]                                           )=1" : "") + @"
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
        int int_rowsPerPage = 30;
        
        #region Set Parent Link
        string str_Parent_ID = "NULL";
        if (Request.Params["Prnt"] == null || Request.Params["Prnt"] == "")
        {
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
        }
        #endregion

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            SELECT      * 
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [relCOUNT] DESC) as [RowNo],
                                    * 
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
                                                ,"
                                                    + (!string.IsNullOrEmpty(config_TableName) ? @"
                                                dbo.[int_Nto0] (
                                                        (  
                                                            SELECT  COUNT([" + config_ArticleCol + @"])
                                                            FROM    dbo.[" + config_TableName + @"]
                                                            WHERE   dbo.[" + config_TableName + @"].[" + config_ArticleCol + @"]=[dbo].[Articles].[ID] and " +
                                                                    config_Where.Replace("&", " and ") + @"
                                                         )
                                                                )" : @"
                                                0") + @"
                                                    as [relCOUNT]
                                        FROM    [dbo].[Articles]
                                        WHERE   [isDirectItems] is NULL
                                    ) AS [_] 
                            WHERE   1=1" +
                                        (ddl_srch_Category_ID.SelectedIndex > 0 ? @" and 
                                    dbo.[f_Categories_BelongsTo]([Category_ID]," + Basic.secureInt(ddl_srch_Category_ID.SelectedValue)+")=1" : "") +
                                        (txt_srch_Name.Text.Trim() != "" ? @" and 
                                    (
                                        dbo.[f_Articles_Title__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1 or 
                                        dbo.[f_Articles_Description__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1 
                                    )" : "") +
                                        (str_Parent_ID != "NULL" ? (@" and 
                                    [Parent_ID]=" + str_Parent_ID) : @" and 
                                    [Parent_ID] is NULL") + @"
                        ) AS [_]
            WHERE       1=1"
                            + (config_Type == 1 ? @" and 
                        dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                            ,[Category_ID]                                  )=1" : "")
                            + (!string.IsNullOrEmpty(config_TableName) && config_TableName.ToLower() == "classes-articles" ? @" and 
                        dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                            ,[Category_ID]                                  )=1" : "")
                            +(string.IsNullOrEmpty(Request.Params["T"])?@" and 
                        [relCOUNT]>0" : "") + @"

                                            ");

        //xxxxxxxxxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
        {
            return;
        }
        //xxxxxxxxxxxxxxxx

        Script.InnerHtml = "<script>f_ListSearch_Hide();</script>";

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

        string str_SQL = "";
        
        switch (e.CommandName)
        {
            case "Select":
                if (!string.IsNullOrEmpty(Request.Params["isGet"]))
                {
                    if (config_Type == 1)
                    {
                        Response.Redirect(Basic.f_URL_addParam(Server.UrlDecode(Request.Params["retURL"]), "ArticleID", e.CommandArgument.ToString()));
                    }
                }
                else
                {
                    #region Insert
                    string[] arr_Where = config_Where.Split(new char[] { '&' });
                    str_SQL += @"

                    INSERT INTO [dbo].[" + config_TableName + @"]
                        ([" + config_ArticleCol + @"]

                            ";

                    foreach (string str in arr_Where)
                    {
                        str_SQL += ",[" + str.Split(new char[] { '=' })[0] + "]";
                    }

                    str_SQL += @"
                        )
                    VALUES
                        (" + Basic.secureInt(e.CommandArgument.ToString()) + @"                           
                        ";

                    foreach (string str in arr_Where)
                    {
                        str_SQL += "," + Basic.secureStr(str.Split(new char[] { '=' })[1]);
                    }

                    str_SQL += @"
                        )

                            ";
                    ref_Basic.DBAcc.CommandExc(str_SQL);
                    #endregion
                }
                break;
            case "deSelect":
                #region Delete
                ref_Basic.DBAcc.CommandExc(@"    

                    DELETE  
                    FROM    [dbo].[" + config_TableName + @"] 
                    WHERE   [" + config_ArticleCol + @"]=" + Basic.secureInt(e.CommandArgument.ToString())+ @" and "+
                            config_Where.Replace("&", " and ") + @" 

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