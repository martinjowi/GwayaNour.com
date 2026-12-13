using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersCertificates_Default : BASE_AdminPage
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
            getall();
        }
    }

    protected void f_LoadDDLs()
    {
        DataSet DS;
        ListItem li;
        
        string str_SQL = "";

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

        #region Load CertificateID
        str_SQL = @"    
                
                    SELECT      *
                    FROM        (   SELECT      [ID]
                                                ,dbo.[f_Certificates_Title]([ID],"+config_Lang_ID.ToString()+@") as [Name]
                                    FROM        [dbo].[Certificates]
                                ) AS [_]
                    ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Certificate_ID.Items[0];
        ddl_Certificate_ID.DataSource = DS;
        ddl_Certificate_ID.DataMember = DS.Tables[0].TableName;
        ddl_Certificate_ID.DataTextField = "Name";
        ddl_Certificate_ID.DataValueField = "ID";
        ddl_Certificate_ID.DataBind();
        ddl_Certificate_ID.Items.Insert(0, li);
        #region set Passed Value
        if (!string.IsNullOrEmpty(Request.Params["CertificateID"]))
        {
            try
            {
                ddl_Certificate_ID.SelectedValue = Request.Params["CertificateID"];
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

        #region Load Status
        if (Request.Params["Status"] != null && Request.Params["Status"].Trim() != "")
        {
            try
            {
                ddl_Status.SelectedValue = Server.UrlDecode(Request.Params["Status"]);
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
            SET @Lang_ID="+config_Lang_ID.ToString()+ @"

            SELECT  ROW_NUMBER() OVER (ORDER BY [On] ASC) as [RowNo],
                    *,
                    dbo.[f_Certificates_Title]([Certificate_ID],@Lang_ID) as [Certificate_Name]
            FROM    (   SELECT  * 
                        FROM    (   SELECT  *
                                    FROM    (   SELECT  *
                                                FROM    (   SELECT  *
                                                            FROM    (   SELECT  *
                                                                        FROM    dbo.[Users-Certificates] 
                                                                        WHERE   1=1"
                                                                                    + (ddl_Status.SelectedIndex == 1 ? @" and 
                                                                                [Status] is NULL" : "")
                                                                                    + (ddl_Status.SelectedIndex > 1 ? @" and 
                                                                                [Status]=" + Basic.secureInt(ddl_Status.SelectedValue) : "")
                                                                                    + (ddl_Certificate_ID.SelectedIndex > 0 ? @" and 
                                                                                [Certificate_ID]=" + Basic.secureInt(ddl_Certificate_ID.SelectedValue) : "")
                                                                                    + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                                                                                [On]>='" + Basic.secureDate(txt_srch_From_On.Text) + "'" : "")
                                                                                    + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                                                                                [On]<='" + Basic.secureDate(txt_srch_To_On.Text) + "'" : "") + @"               ) AS [Users-Certificates]
                                                                    INNER JOIN (    SELECT  [ID] as [Users-ID],
                                                                                            dbo.[f_User__Name] (    [ID]
                                                                                                                    ,[Name]
                                                                                                                    ,[Gender]
                                                                                                                    ,[Mobile]
                                                                                                                    ,[Email]
                                                                                                                    ,[isActive]
                                                                                                                    ,1
                                                                                                                    ,@Lang_ID
                                                                                                                    ,1          ) as [User__Name]
                                                                                    FROM    dbo.Users 
                                                                                    WHERE   1=1 "
                                                                                                + (!string.IsNullOrEmpty(txt_srch_User_ID.Text) ? @" and 
                                                                                            [ID]=" + Basic.secureInt(txt_srch_User_ID.Text) : "")
                                                                                                + (!string.IsNullOrEmpty(txt_srch_User_Name.Text) ? @" and 
                                                                                            [Name] like N'%" + Basic.secureStr(txt_srch_User_Name.Text) + "%'" : "")
                                                                                                + (!string.IsNullOrEmpty(txt_srch_User_Mobile.Text) ? @" and 
                                                                                            [Mobile]=" + Basic.secureInt(Basic.f_Mobile__ForDBuse(txt_srch_User_Mobile.Text)) : "") + @"   ) AS [Users]
                                                                        ON [Users-Certificates].User_ID = Users.[Users-ID]
                                                        ) AS [_]
                                            ) AS [_]
                                ) AS [_]
                    ) AS [_]

                                            ");

        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        
    }

    protected void rptr_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        string str_SQL = @"

                        DECLARE @ID bigint
                        SET @ID=" + Basic.secureInt(e.CommandArgument.ToString())+ @"


                        DECLARE @User_ID bigint
                        SET @User_ID = dbo.[f_UsersCertificates_UserID](@ID)

                        ";

        switch (e.CommandName)
        {
            case "Approve":
                #region Continue Item
                ref_Basic.DBAcc.CommandExc(
                                        str_SQL+@"

                                        UPDATE  [dbo].[Users-Certificates]
                                        SET     [Status]=1 
                                        WHERE   [ID] = @ID


                                        EXECUTE dbo.[sp_Alerts__Add]    3
                                                                        ,@User_ID
                                                                        ,NULL
                                                                        ,@ID

                                            ");
                #endregion
                break;
            case "Decline":
                #region Stop Item
                ref_Basic.DBAcc.CommandExc(
                                        str_SQL+ @"

                                        UPDATE  [dbo].[Users-Certificates]
                                        SET     [Status]=0 
                                        WHERE   [ID] = @ID


                                        EXECUTE dbo.[sp_Alerts__Add]    3
                                                                        ,@User_ID
                                                                        ,NULL
                                                                        ,@ID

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

        //User ID
        if (txt_srch_User_ID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_User_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        //User Name
        if (txt_srch_User_Name.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserName", Server.UrlEncode(txt_srch_User_Name.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserName");
        }

        //User Mobile
        if (txt_srch_User_Mobile.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserMobile", Server.UrlEncode(txt_srch_User_Mobile.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserMobile");
        }

        //Certificate_ID
        if (ddl_Certificate_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "CertificateID", Server.UrlEncode(ddl_Certificate_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "CertificateID");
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
        if (ddl_Status.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Status", Server.UrlEncode(ddl_Status.SelectedValue));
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