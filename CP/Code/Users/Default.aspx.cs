using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using System.Drawing.Printing;

public partial class CP_Users_Default : BASE_AdminPage
{
    public string str_FilesFolder = "/Files/Users";
    private int config_PageSize = 15;
    private int var_PageIndex
    {
        get { return ViewState["PageIndex"] != null ? (int)ViewState["PageIndex"] : 1; }
        set { ViewState["PageIndex"] = value; }
    }


    private List<int> var_AllIDs
    {
        get
        {
            if (ViewState["AllIDs"] != null)
                return (List<int>)ViewState["AllIDs"];
            return new List<int>();
        }
        set
        {
            ViewState["AllIDs"] = value;
        }
    }
    private List<int> GetIDsForCurrentPage()
    {
        return var_AllIDs.Skip((var_PageIndex-1) * config_PageSize).Take(config_PageSize).ToList();
    }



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
            btn_Next.Enabled = false;
            btn_Next.Attributes.Add("disabled", "disabled");
            btn_Prev.Enabled = false;
            btn_Prev.Attributes.Add("disabled", "disabled");
            f_LoadDDLs();
            LoadAllIDs();
            if (Request.Params["T"] != null && Request.Params["T"].Trim() == "1")
            {
                getall();
            }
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
                txt_srch_Name.Text = Server.UrlDecode(Request.Params["Name"]);
            }
            catch { }
        }
        #endregion

        #region Load UserID
        if (Request.Params["UserID"] != null && Request.Params["UserID"].Trim() != "")
        {
            try
            {
                txt_srch_UserID.Text = Server.UrlDecode(Request.Params["UserID"]);
            }
            catch { }
        }
        #endregion
    }
    private void LoadAllIDs()
    {
        string str_SQL = "";
        Basic_Common ref_Basic_Common = new Basic_Common();

        str_SQL += @"       

                    DECLARE @Admin__ID bigint
                    SET @Admin__ID = " + Basic.secureInt(config_AdminID) + @"

                    DECLARE @Admin__OnAt smalldatetime
                    SET @Admin__OnAt = " + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "GETDATE()") + @"



                    SELECT      [ID] 
                    FROM        (   SELECT  [ID]
                                           ,[Name]
                                    FROM    (   SELECT  dbo.Users.*
                                                FROM    dbo.Users 

                    ";
        if ((new Basic_Admin(ref_Basic)).f_hasPrivilege(6, false)
                && Basic.isNULL(config_Admin_OrganizationID))
        {
        }
        else
        {
            str_SQL += @"
                                                    INNER JOIN (    SELECT  [User_ID]
                                                                    FROM    [dbo].[Users-Admins]
                                                                    WHERE   [Admin_ID]=@Admin__ID   "
                                                                            + ((new Basic_Admin(ref_Basic)).f_hasPrivilege(6, false)
                                                                                && !Basic.isNULL(config_Admin_OrganizationID) ? @" or 
                                                                            dbo.[f_Admins_OrganizationID]([Admin_ID])=" + Basic.secureInt(config_Admin_OrganizationID) : "") + @"   
                                                                ) AS [Users-Admins]
                                                        ON [Users].ID = [Users-Admins].User_ID
                            ";
        }
        str_SQL += @"
                                            ) AS [_] 
                                ) AS [_]
                    WHERE       1=1"
                                    + (!string.IsNullOrEmpty(txt_srch_Name.Text) ? @" and 
                                [Name] like N'%" + Basic.secureStr(txt_srch_Name.Text) + "%'" : "")
                                    + (!string.IsNullOrEmpty(txt_srch_UserID.Text) ? @" and 
                                [ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_UserID.Text)) : "") + @"
      
                    ORDER BY    [Name]
                                            ";

        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        DataTable dt = DS.Tables[0];

        List<int> list = dt.AsEnumerable().Select(r => Convert.ToInt32(r["Id"])).ToList();
        var_AllIDs = list;

        #region for pages numbers
        ddl_pageIndex.Items.Clear();
        int pageCount = Math.Max(1, (int)Math.Ceiling((double)list.Count / config_PageSize));
        for (int i = 1; i <= pageCount; i++)
        {
            ddl_pageIndex.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        if (var_PageIndex > pageCount)
            var_PageIndex = pageCount;
        ddl_pageIndex.SelectedValue = var_PageIndex.ToString();
        #endregion
    }

    void getall()
    {
        string str_SQL="";

        List<int> ids = GetIDsForCurrentPage();
        if (ids.Count == 0)
        {
            rptr_List.DataSource = null;
            rptr_List.DataBind();

            btn_Next.Enabled = false;
            btn_Next.Attributes["disabled"] = "disabled";
            btn_Prev.Enabled = var_PageIndex > 1;
            if (btn_Prev.Enabled)
                btn_Prev.Attributes.Remove("disabled");
            else
                btn_Prev.Attributes["disabled"] = "disabled";
            if (ddl_pageIndex.Items.FindByValue(var_PageIndex.ToString()) != null)
                ddl_pageIndex.SelectedValue = var_PageIndex.ToString();
            return;
        }
        string var_IDs = string.Join(",", ids);

        Basic_Common ref_Basic_Common =new Basic_Common();

        str_SQL+=@"       

                    DECLARE @Admin__ID bigint
                    SET @Admin__ID = " + Basic.secureInt(config_AdminID) + @"

                    DECLARE @Admin__OnAt smalldatetime
                    SET @Admin__OnAt = " + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "GETDATE()") + @"



                    SELECT      * 
                                ,dbo.[f_UsersArticles__COUNT](  [ID]
                                                                ,NULL
                                                                ,NULL
                                                                ,NULL   ) as [UsersArticles__COUNT]
                                ,dbo.[f_UsersQuizzes__COUNT](   [ID]
                                                                ,NULL
                                                                ,NULL
                                                                ,NULL
                                                                ,1
                                                                ,-1     ) as [UsersQuizzes__COUNT]
                                ,dbo.[f_UsersCoinsUpdates__COUNT](  [ID]
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL       ) as [UsersCoinsUpdates__COUNT]
                                ,dbo.[f_Users__Admins_SumNames](    [ID]
                                                                    ,10     ) as [Admins_SumNames]
                    FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                            * 
                                    FROM    (   SELECT  [Users].*
                                                FROM    (   SELECT  * 
                                                            FROM    dbo.[Users] 
                                                            WHERE   [ID] in ("+Basic.secureStr(var_IDs) + @")    ) AS [Users]

                    ";
        if (    (new Basic_Admin(ref_Basic)).f_hasPrivilege(6, false)
                && Basic.isNULL(config_Admin_OrganizationID)     )
        {
        }
        else
        {
                str_SQL += @"
                                                    INNER JOIN (    SELECT  [User_ID]
                                                                    FROM    [dbo].[Users-Admins]
                                                                    WHERE   [Admin_ID]=@Admin__ID   "
                                                                                +(  (new Basic_Admin(ref_Basic)).f_hasPrivilege(6, false)
                                                                                    && !Basic.isNULL(config_Admin_OrganizationID) ? @" or 
                                                                            dbo.[f_Admins_OrganizationID]([Admin_ID])=" + Basic.secureInt(config_Admin_OrganizationID) : "") + @"   
                                                                ) AS [Users-Admins]
                                                        ON [Users].ID = [Users-Admins].User_ID
                            ";
        }
        str_SQL+=@"
                                            ) AS [_] 
                                ) AS [_]
                    WHERE       1=1"
                                    +(!string.IsNullOrEmpty(txt_srch_Name.Text)?@" and 
                                [Name] like N'%" + Basic.secureStr(txt_srch_Name.Text) + "%'" : "")
                                    + (!string.IsNullOrEmpty(txt_srch_UserID.Text) ? @" and 
                                [ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_UserID.Text)) : "") + @"
                                            
                    ORDER BY    [Name]

                    ";

        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region Paging Controls
        if (var_PageIndex<ddl_pageIndex.Items.Count)
        {
            btn_Next.Enabled = true;
            btn_Next.Attributes.Remove("disabled");
        }
        else
        {
            btn_Next.Enabled = false;
            btn_Next.Attributes.Add("disabled", "disabled");
        }
        if (var_PageIndex > 1)
        {
            btn_Prev.Enabled = true;
            btn_Prev.Attributes.Remove("disabled");
        }
        else
        {
            btn_Prev.Enabled = false;
            btn_Prev.Attributes.Add("disabled", "disabled");
        }
        ddl_pageIndex.SelectedValue=var_PageIndex.ToString();
        #endregion

        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_List.Items)
        {
            if (c.FindControl("btn_X") != null)
            {
                ((LinkButton)c.FindControl("btn_X")).Attributes["onclick"] = "javascript:return confirm('هل تريد حذف هذا العنصر؟');";
            }
            if (c.FindControl("btn_resetPass") != null)
            {
                ((LinkButton)c.FindControl("btn_resetPass")).Attributes["onclick"] = "javascript:return confirm('هل تريد إعادة تعيين كلمة المرور؟');";
            }
            if (c.FindControl("btn_Update_Accept") != null)
            {
                ((LinkButton)c.FindControl("btn_Update_Accept")).Attributes["onclick"] = "javascript:return confirm('هل تريد الموافقة على التحديثات؟');";
            }
            if (c.FindControl("btn_Update_Decline") != null)
            {
                ((LinkButton)c.FindControl("btn_Update_Decline")).Attributes["onclick"] = "javascript:return confirm('هل تريد رفض التحديثات؟');";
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
                                                FROM    [dbo].[Users] 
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
            case "resetPassword":
                #region resetPassword
                ref_Basic.DBAcc.CommandExc(@"    

                                                UPDATE  [dbo].[Users] 
                                                SET     [Password]=NULL
                                                WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                #endregion
                break;
            case "Stop":
                #region Stop Item
                ref_Basic.DBAcc.CommandExc(@"

                                        UPDATE  [dbo].[Users]
                                        SET     [isActive]=0 
                                        WHERE   [ID] = " + Basic.secureInt(e.CommandArgument.ToString())+@"

                                            ");
                #endregion
                break;
            case "Continue":
                #region Continue Item
                ref_Basic.DBAcc.CommandExc(@"

                                        UPDATE  [dbo].[Users]
                                        SET     [isActive]=1 
                                        WHERE   [ID] = " + Basic.secureInt(e.CommandArgument.ToString()) + @"

                                            ");
                #endregion
                break;
            case "Clear_Relations":
                #region Continue Item
                ref_Basic.DBAcc.CommandExc(@"

                                        DELETE 
                                        FROM    [dbo].[Users-Admins]
                                        WHERE   [User_ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @"

                                            ");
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

        //Name
        if (txt_srch_Name.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Name", Server.UrlEncode(txt_srch_Name.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Name");
        }

        //UserID
        if (txt_srch_UserID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_UserID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txt_save_UserID.Text))
            return;

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        try
        {
            ref_Basic.DBAcc.CommandExc(@"

            DECLARE @User_ID bigint
            SET @User_ID = " + Basic.secureInt(Basic.f_ID__FromUI(txt_save_UserID.Text)) + @"

            DECLARE @Admin_ID bigint
            SET @Admin_ID = " + Basic.secureInt(config_AdminID) + @"

            IF(dbo.[f_UsersAdmins_EXISTS](@User_ID,@Admin_ID)=0)
            BEGIN

                INSERT INTO [dbo].[Users-Admins]
                    ([User_ID]
                    ,[Admin_ID])
                VALUES
                    (@User_ID
                    ,@Admin_ID)

            END

                                    ");
        }
        catch
        {
            ui_err_save_UserID_notExist.Visible = true;
            return;
        }

        ui_err_save_UserID_notExist.Visible = false;

        Response.Redirect(Request.RawUrl);
    }
    protected void btn_Prev_Click(object sender, EventArgs e)
    {
        var_PageIndex--;
        getall();
    }
    protected void btn_Next_Click(object sender, EventArgs e)
    {
        var_PageIndex++;
        getall();
    }
    protected void ddl_pageIndex_changed(object sender, EventArgs e)
    {
        var_PageIndex=Convert.ToInt32(ddl_pageIndex.SelectedValue);
        getall();
    }
}