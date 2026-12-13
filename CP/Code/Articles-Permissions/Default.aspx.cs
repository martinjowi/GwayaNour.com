using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ArticlesPermissions_Default : BASE_AdminPage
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
            if (Basic.f_URL_hasParam("ClassID"))
            {
                lnk_New.Visible = true;
                lnk_New.NavigateUrl = Basic.f_URL_addParam(Basic.f_URL_removeParam(Request.RawUrl, "ClassID"), "forClassID", Basic.f_URL_getParam("ClassID"));
            }
            else
            {
                lnk_New.Visible = false;
            }
            //getall();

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
        #region set Passed Value
        if (Request.Params["Status"] != null && Request.Params["Status"].Trim() != "")
        {
            try
            {
                ddl_Status.SelectedValue = Request.Params["Status"];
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
                txt_srch_Name.Text = Server.UrlDecode(Request.Params["Name"]);
            }
            catch { }
        }
        #endregion

        #region Load Mobile
        if (Request.Params["Mobile"] != null && Request.Params["Mobile"].Trim() != "")
        {
            try
            {
                txt_srch_Mobile.Text = Server.UrlDecode(Request.Params["Mobile"]);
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

        #region Load Classes
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Classes_Name](  [ID]
                                                                        ,[Supervisor_Admin_ID]
                                                                        ,[From_On]
                                                                        ,[To_On]
                                                                        ,[auto_isActive]
                                                                        ,[auto_Max]
                                                                        ,[auto_From_On]
                                                                        ,[auto_To_On]
                                                                        ,[isActive]
                                                                        ,1
                                                                        ," + config_Lang_ID.ToString()+@"     ) as [Name]
                                        FROM    [dbo].[Classes]
                                        WHERE   [isActive] is not NULL
                                    ) AS [_]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Class_ID.Items[0];
        ddl_Class_ID.DataSource = DS;
        ddl_Class_ID.DataMember = DS.Tables[0].TableName;
        ddl_Class_ID.DataTextField = "Name";
        ddl_Class_ID.DataValueField = "ID";
        ddl_Class_ID.DataBind();
        ddl_Class_ID.Items.Insert(0, li);
        #region set Passed Value
        if (Request.Params["ClassID"] != null && Request.Params["ClassID"].Trim() != "")
        {
            try
            {
                ddl_Class_ID.SelectedValue = Request.Params["ClassID"];
            }
            catch { }
        }
        #endregion
        #endregion
    }

    void getall()
    {

        WUC1.SET(!string.IsNullOrEmpty(Request.Params["ArticleID"])?Request.Params["ArticleID"]:null, 
                !string.IsNullOrEmpty(Request.Params["UserID"])?Request.Params["UserID"]:null, 
                !string.IsNullOrEmpty(txt_srch_Name.Text)?txt_srch_Name.Text:null, 
                !string.IsNullOrEmpty(txt_srch_Mobile.Text)?txt_srch_Mobile.Text:null, 
                ddl_Class_ID.SelectedIndex>0?ddl_Class_ID.SelectedValue:null, 
                ddl_Status.SelectedIndex>0?ddl_Status.SelectedValue:null, 
                !string.IsNullOrEmpty(txt_srch_From_On.Text)?txt_srch_From_On.Text:null, 
                !string.IsNullOrEmpty(txt_srch_To_On.Text)?txt_srch_To_On.Text:null, 
                !string.IsNullOrEmpty(Request.Params["forClassID"])?Request.Params["forClassID"]:null);

        WUC1.LOAD();
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values

        //Status
        if (ddl_Status.SelectedIndex>0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Status", Server.UrlEncode(ddl_Status.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Status");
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

        //Mobile
        if (txt_srch_Mobile.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "Mobile", Server.UrlEncode(txt_srch_Mobile.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "Mobile");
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

        //Class_ID
        if (ddl_Class_ID.SelectedIndex > 0)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "ClassID", Server.UrlEncode(ddl_Class_ID.SelectedValue));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "ClassID");
        }

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}