using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_Supervisors_Default : BASE_AdminPage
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

            DECLARE @From_On date
            SET @From_On=" + (!string.IsNullOrEmpty(txt_srch_From_On.Text) ? "'" + Basic.secureDate(txt_srch_From_On.Text) + "'" : "NULL") + @"

            DECLARE @To_On date
            SET @To_On=" + (!string.IsNullOrEmpty(txt_srch_To_On.Text) ? "'" + Basic.secureDate(txt_srch_To_On.Text) + "'" : "NULL") + @"

            SELECT      * 
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo]
                                    ,*
                                    ,dbo.[f_Admins__Classes_COUNT]( [ID]
                                                                    ,@From_On
                                                                    ,@To_On
                                                                    ,-1         ) as [Classes_COUNT]
                                    ,dbo.[f_Admins__Classes__ArticlesPermissions_COUNT_Users](    [ID]
                                                                                            ,@From_On
                                                                                            ,@To_On
                                                                                            ,1          ) as [Classes__ArticlesPermissions_COUNT_Users]
                                    ,dbo.[f_ArticlesSupervisors__COUNT_Articles](   [ID]
                                                                                    ,@From_On
                                                                                    ,@To_On
                                                                                    ,1          ) as [__COUNT_Articles]
                                    ,dbo.[f_Admins__ArticlesPermissions_COUNT_Users](   [ID]
                                                                                        ,@From_On
                                                                                        ,@To_On     ) as [__ArticlesPermissions_COUNT_Users]
                            FROM    (   SELECT  [ID]
                                                ,[Name]
                                                ,[isActive]
                                        FROM    [dbo].[Admins]
                                        WHERE   dbo.[f_AdminsPrivileges__EXISTS]([ID],3)=1 "
                                                    +(!string.IsNullOrEmpty(txt_srch_Name.Text)?@" and 
                                                (   [Name] like N'%"+Basic.secureStr(txt_srch_Name.Text)+@"%' or 
                                                    dbo.[f_Admins_Title__search]( [ID] ,N'"+Basic.secureStr(txt_srch_Name.Text)+@"' )=1    )":"")+@"
                                    ) AS [_] 
                        ) AS [ArticlesStructure]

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