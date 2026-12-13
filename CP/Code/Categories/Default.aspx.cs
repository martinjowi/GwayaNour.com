using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Categories_Default : BASE_AdminPage
{
    protected bool config_showAll = false;
    public bool config_isHPpublisher = true;
    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "../../../Photos/Categories";
    public void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            lnk_New.NavigateUrl += "?" + (!string.IsNullOrEmpty(Request.Params["Prnt"]) ? "Prnt=" + Request.Params["Prnt"] + "&" : "") + "retURL=" + Server.UrlEncode(Request.RawUrl);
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

        #region Set Parent Link
        string str_Parent_ID=null;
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
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Categories_FullName](" + str_Parent_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?Prnt=" + str_Parent_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                    i++;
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

            SELECT  * 
            FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                * 
                                ,dbo.[f_Categories_hasArticles]([ID]) as [hasArticles]
                        FROM    (   SELECT  [ID]
                                            ,dbo.[f_Categories_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,[Order]
                                            ,[Parent_ID]
                                            ,[From_OnAt]
                                            ,[To_OnAt]
                                            ,[isActive]
                                            ,[isClickable]
                                            ,[isShowInMenu]
                                            ,[isShowInHP]
                                            ,[canEdit]
                                            ,[canDelete]
                                            ,[canArticles]
                                            ,dbo.[f_CategoriesTypes_canClassifications]([Type_ID]) as [canClassifications]
                                            ,dbo.[f_Categories__isShow_forAdmin](   [ID]
                                                                                    ,[Parent_ID]
                                                                                    ,[From_OnAt]
                                                                                    ,[To_OnAt]
                                                                                    ,[isActive]
                                                                                    ,[isActive_sys]
                                                                                    ,[isShowInMenu]
                                                                                    ,1
                                                                                    ," + Basic.secureInt(config_AdminID) + @"
                                                                                    ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @"
                                                                                    ,NULL               ) as [__isShow]
                                    FROM    [dbo].[Categories]
                                    WHERE   1=1 " +
                                                (txt_srch_Name.Text.Trim() != "" ? @" and 
                                            dbo.[f_Categories_Name__search]([ID],N'" + Basic.secureStr(txt_srch_Name.Text) + @"')=1" : "") +
                                                (!string.IsNullOrEmpty(str_Parent_ID) ? (@" and 
                                            [Parent_ID]=" + str_Parent_ID) : @" and 
                                            [Parent_ID] is NULL") + @"
                                ) AS [_] 
                        WHERE   1=1 and 
                                [__isShow]>=0
                    ) AS [Categories]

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
                        FROM    [dbo].[Categories] 
                        WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                    //-----
                    if (System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "\\" + Basic.secureInt(e.CommandArgument.ToString())))
                    {
                        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "\\" + Basic.secureInt(e.CommandArgument.ToString()), true);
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

                        UPDATE  [dbo].[Categories]
                        SET     [isShowInHP]=1
                        WHERE   [ID] = "+Basic.secureInt(e.CommandArgument)+@"

                                        ");
                #endregion
                break;
            case "HideInHP":
                #region vvv
                if (!config_isHPpublisher)
                    return;
                //xxxxxxxxxx
                ref_Basic.DBAcc.CommandExc(@"    

                        UPDATE  [dbo].[Categories]
                        SET     [isShowInHP]=0
                        WHERE   [ID] = " + Basic.secureInt(e.CommandArgument) + @"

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