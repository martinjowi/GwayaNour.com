using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Memberships_Default : BASE_AdminPage
{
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
            f_LoadDDLs();
            lnk_New.NavigateUrl += "?retURL=" + Server.UrlEncode(Request.RawUrl);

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

        #region Load Types
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_MembershipsTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Memberships_Types]
                                        WHERE   [isActive] is not NULL
                                    ) AS [_]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_srch_Type_ID.Items[0];
        ddl_srch_Type_ID.DataSource = DS;
        ddl_srch_Type_ID.DataMember = DS.Tables[0].TableName;
        ddl_srch_Type_ID.DataTextField = "Name";
        ddl_srch_Type_ID.DataValueField = "ID";
        ddl_srch_Type_ID.DataBind();
        ddl_srch_Type_ID.Items.Insert(0, li);
        #region set Passed Value
        if (Request.Params["TypeID"] != null && Request.Params["TypeID"].Trim() != "")
        {
            try
            {
                ddl_srch_Type_ID.SelectedValue = Request.Params["TypeID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load UserID
        if (Request.Params["UserID"] != null && Request.Params["UserID"].Trim() != "")
        {
            try
            {
                txt_srch_User_ID.Text = Server.UrlDecode(Request.Params["UserID"]);
            }
            catch { }
        }
        #endregion

        #region Load Name
        if (Request.Params["UserName"] != null && Request.Params["UserName"].Trim() != "")
        {
            try
            {
                txt_srch_User_Name.Text = Server.UrlDecode(Request.Params["UserName"]);
            }
            catch { }
        }
        #endregion

        #region Load Mobile
        if (Request.Params["UserMobile"] != null && Request.Params["UserMobile"].Trim() != "")
        {
            try
            {
                txt_srch_User_Mobile.Text = Server.UrlDecode(Request.Params["UserMobile"]);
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


                        DECLARE @Lang_ID bigint
                        SET @Lang_ID = "+config_Lang_ID.ToString()+ @"



                        SELECT  * 
                        FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [From_On] ASC) as [RowNo],
                                            * 
                                    FROM    (   SELECT  Memberships.ID, 
                                                        Memberships.Type_ID, 
                                                        Memberships.From_On, 
                                                        Memberships.To_On, 
                                                        Memberships.isActive, 
                                                        Users.Name as [User__Name], 
                                                        Users.Mobile as [User__Mobile],
                                                        dbo.[f_MembershipsTypes_Name](Memberships.Type_ID,@Lang_ID) as [Type_Name],
                                                        Users.[isActive] as [User__isActive]
                                                FROM    (   SELECT  * 
                                                            FROM    dbo.Memberships
                                                            WHERE   1=1"
                                                                        + (ddl_srch_Type_ID.SelectedIndex > 0 ? @" and 
                                                                    [Type_ID]=" + Basic.secureInt(ddl_srch_Type_ID.SelectedValue) : "")
                                                                        + (ddl_srch_Status.SelectedIndex == 1 ? @" and 
                                                                    [isActive] is NULL" : "")
                                                                        + (ddl_srch_Status.SelectedIndex > 1 ? @" and 
                                                                    [isActive]=" + Basic.secureInt(ddl_srch_Type_ID.SelectedValue) : "")
                                                                        + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                                                                    [To_On]>='" + Basic.secureDate(txt_srch_From_On.Text) + "'" : "")
                                                                        + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                                                                    [From_On]<='" + Basic.secureDate(txt_srch_To_On.Text) + "'" : "") + @"  ) AS [Memberships]
                                                        INNER JOIN (    SELECT  * 
                                                                        FROM    dbo.Users 
                                                                        WHERE   1=1 "
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_ID.Text) ? @" and 
                                                                                [ID]=" + Basic.secureInt(txt_srch_User_ID.Text) : "")
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_Name.Text) ? @" and 
                                                                                [Name] like N'%" + Basic.secureStr(txt_srch_User_Name.Text) + "%'" : "")
                                                                                    + (!string.IsNullOrEmpty(txt_srch_User_Mobile.Text) ? @" and 
                                                                                [Mobile]=" + Basic.secureInt(Basic.f_Mobile__ForDBuse(txt_srch_User_Mobile.Text)) : "") + @"   ) AS [Users]
                                                            ON Memberships.User_ID = Users.ID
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

        string str_SQL = "";

        str_SQL += @"

                        DECLARE @ID bigint
                        SET @ID=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                        DECLARE @User_ID bigint
                        SET @User_ID=dbo.[f_Memberships_UserID](@ID)

                    ";

        switch (e.CommandName)
        {
            case "Delete":
                #region Delete Item
                ui_err_DeleteFailed.Visible = false;
                str_SQL += @"

                        DELETE  
                        FROM    [dbo].[Memberships] 
                        WHERE   [ID]=@ID


                        EXECUTE dbo.[sp_Alerts__Add]    1
                                                        ,@User_ID
                                                        ,0
                                                        ,NULL

                            ";
                try
                {

                    ref_Basic.DBAcc.CommandExc(str_SQL);
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
                #endregion
                break;
            case "Stop":
                #region Stop Item
                str_SQL += @"

                        UPDATE  [dbo].[Memberships]
                        SET     [isActive]=0 
                        WHERE   [ID] = @ID


                        EXECUTE dbo.[sp_Alerts__Add]    1
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                            ";
                ref_Basic.DBAcc.CommandExc(str_SQL);
                #endregion
                break;
            case "Continue":
                #region Continue Item
                str_SQL += @"

                        UPDATE  [dbo].[Memberships]
                        SET     [isActive]=1 
                        WHERE   [ID] = @ID


                        EXECUTE dbo.[sp_Alerts__Add]    1
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                            ";
                ref_Basic.DBAcc.CommandExc(str_SQL);
                #endregion
                break;
        }

        if (!string.IsNullOrEmpty(str_SQL))
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
        }

        Response.Redirect(Request.RawUrl);
        //getall();
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values

        //Type_ID
        if (ddl_srch_Type_ID.SelectedIndex>0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "TypeID", Server.UrlEncode(ddl_srch_Type_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "TypeID");
        }

        //ID
        if (txt_srch_User_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_User_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        //Name
        if (txt_srch_User_Name.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserName", Server.UrlEncode(txt_srch_User_Name.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserName");
        }

        //Mobile
        if (txt_srch_User_Mobile.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserMobile", Server.UrlEncode(txt_srch_User_Mobile.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserMobile");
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

        //Status
        if (ddl_srch_Status.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Status", Server.UrlEncode(ddl_srch_Status.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Status");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}