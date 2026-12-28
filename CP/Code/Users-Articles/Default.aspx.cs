using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersArticles_Default : BASE_AdminPage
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

        #region Load User_ID
        #region set Passed Value
        if (!string.IsNullOrEmpty(Request.Params["UserID"]))
        {
            txt_srch_User_ID.Text = Request.Params["UserID"];
        }
        #endregion
        #endregion

        #region Load Article_ID
        #region set Passed Value
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            txt_srch_Article_ID.Text = Request.Params["ArticleID"];
        }
        #endregion
        #endregion
    }

    void getall()
    {
        int int_rowsPerPage = 30;
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
            
            DECLARE @Lang_ID bigint
            SET @Lang_ID = "+config_Lang_ID.ToString()+ @"

            SELECT  ROW_NUMBER() OVER (ORDER BY [On] ASC) as [RowNo],
                    *,
                    dbo.[f_Articles_Title]([Article_ID],@Lang_ID) as [Article_Title],
                    dbo.[f_Categories_FullName] (   
                            dbo.[f_Articles__CategoryID](   [Article_ID]
                                                            ,NULL
                                                            ,NULL
                                                            ,0
                                                            ,999            ),
                            @Lang_ID
                                                ) as [Categories_FullName],
                    dbo.[f_User__Name](     [User_ID]
                                            ,NULL
                                            ,NULL
                                            ,NULL
                                            ,NULL
                                            ,NULL
                                            ,0
                                            ,@Lang_ID
                                            ,1          ) as [User_Name]
            FROM    (   SELECT  * 
                        FROM    (   SELECT  *
                                    FROM    (   SELECT  [User_ID]
                                                        ,[Article_ID]
                                                        ,[On]
                                                FROM    [dbo].[Users-Articles]
                                                WHERE   1=1"
                                                            + (!string.IsNullOrEmpty(txt_srch_User_ID.Text) ? @" and 
                                                        [User_ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_User_ID.Text)) : "")
                                                            + (!string.IsNullOrEmpty(txt_srch_Article_ID.Text) ? @" and 
                                                        [Article_ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_Article_ID.Text)) : "")
                                                            + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                                                        [On]>=dbo.[F_Date_toFirstMinute]('" + Basic.secureDate(txt_srch_From_On.Text) + "')" : "")
                                                            + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                                                        [On]<=dbo.[F_Date_toLastMinute]('" + Basic.secureDate(txt_srch_To_On.Text) + "')" : "") + @"   
                                            ) AS [_]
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
                lnkB.Attributes["onclick"] = "javascript:return confirm('هل تريد حذف هذا العنصر؟');";
            }
        }
        #endregion
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values

        //User_ID
        if (!string.IsNullOrEmpty(txt_srch_User_ID.Text))
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_User_ID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
        }

        //Article_ID
        if (!string.IsNullOrEmpty(txt_srch_Article_ID.Text))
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