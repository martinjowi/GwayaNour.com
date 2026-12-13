using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_CustomSlots_Default : BASE_AdminPage
{
    public string ival_Nav_Articles = null;
    public string str_FilesFolder = "/Photos/CustomSlots";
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

        
    }
    
    void getall()
    {
        DataSet DS;

        int int_rowsPerPage = 30;
        
        DS = ref_Basic.DBAcc.DataSetSel(@"       
        
            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + config_Lang_ID.ToString() + @"

            DECLARE @AdminsCategories__EXISTS_01 int
            SET @AdminsCategories__EXISTS_01 = dbo.[f_AdminsCategories__EXISTS](    "+Basic.secureInt(config_AdminID)+ @"
                                                                                    ,-1                                         )


            SELECT      * 
                        ,@AdminsCategories__EXISTS_01 as [AdminsCategories__EXISTS_01]
            FROM        (   SELECT  ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                    * 
                            FROM    (   SELECT  [ID]
                                                ,dbo.[f_CustomSlots_Name*]([ID],@Lang_ID) as [Name]
                                                ,[Order]
                                                ,[HP_hasBGImage]
                                                ,[HP_BackColor]
                                                ,[HP_ForeColor]
                                                ,[isActive]
                                        FROM    [dbo].[CustomSlots]
                                        WHERE   [HP_isSlot]=1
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

        Response.Redirect(Request.RawUrl);
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string str_URL = Request.RawUrl;

        #region add Search values

        #endregion

        str_URL = Basic.f_URL_addParam(str_URL, "T", "1");

        Response.Redirect(str_URL);
        //getall();
    }
}