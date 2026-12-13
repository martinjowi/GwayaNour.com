using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ArticlesPermissions_WUC : BASE_AdminUserControl
{
    public void Page_Load(object sender, EventArgs e)
    {
    }

    public void SET(object _Article_ID, object _User_ID, object _User_Name, object _User_Mobile, object _Class_ID, object _Status, object _On_From, object _On_To, object _for_Class_ID)
    {
        if (_Article_ID != null && !string.IsNullOrEmpty(_Article_ID.ToString()))
        {
            hdn_Article_ID.Text = _Article_ID.ToString();
        }
        if (_User_ID != null && !string.IsNullOrEmpty(_User_ID.ToString()))
        {
            hdn_User_ID.Text = _User_ID.ToString();
        }
        if (_User_Name != null && !string.IsNullOrEmpty(_User_Name.ToString()))
        {
            hdn_User_Name.Text = _User_Name.ToString();
        }
        if (_User_Mobile != null && !string.IsNullOrEmpty(_User_Mobile.ToString()))
        {
            hdn_User_Mobile.Text = _User_Mobile.ToString();
        }
        if (_Class_ID != null && !string.IsNullOrEmpty(_Class_ID.ToString()))
        {
            hdn_Class_ID.Text = _Class_ID.ToString();
        }
        if (_Status != null)
        {
            hdn_Status.Text = _Status.ToString();
        }
        if (_On_From != null)
        {
            hdn_On_From.Text = _On_From.ToString();
        }
        if (_On_To != null)
        {
            hdn_On_To.Text = _On_To.ToString();
        }
        if (_for_Class_ID != null)
        {
            hdn_for_Class_ID.Text = _for_Class_ID.ToString();
        }
    }
    public void LOAD()
    {

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;



        //////////////////////////////////////////////////////////////////////////////

        getall();
    }

    void getall()
    {
        int int_rowsPerPage = 30;

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       

                                                    SELECT  * 
                                                    FROM    (   SELECT  ROW_NUMBER() OVER (ORDER BY [On] ASC) as [RowNo],
                                                                        * 
                                                                        ,dbo.[f_Articles_Title]([Article_ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @") as [Article_Title]
                                                                        ,dbo.[f_Categories_FullName](dbo.[f_Articles_CategoryID]([Article_ID])," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @") as [Category_FullName]
                                                                FROM    (   SELECT  [Articles_Permissions].*, 
                                                                                    [Users].Name as [User__Name], 
                                                                                    [Users].Mobile as [User__Mobile], 
                                                                                    [Users].isActive as [User__isActive]
                                                                            FROM    (   SELECT  *
                                                                                        FROM    [dbo].[Articles_Permissions]
                                                                                        WHERE   1=1"
                                                                                                    + (!string.IsNullOrEmpty(hdn_Article_ID.Text) ? @" and 
                                                                                                [Article_ID]=" + Basic.secureInt(hdn_Article_ID.Text) : "")
                                                                                                    + (!string.IsNullOrEmpty(hdn_User_ID.Text) ? @" and 
                                                                                                [User_ID]=" + Basic.secureInt(hdn_User_ID.Text) : "")
                                                                                                    + (!string.IsNullOrEmpty(hdn_Class_ID.Text) ? @" and 
                                                                                                [Class_ID]=" + Basic.secureInt(hdn_Class_ID.Text) : "")
                                                                                                    + (!string.IsNullOrEmpty(hdn_Status.Text) && hdn_Status.Text.Trim().ToLower() == "n" ? @" and 
                                                                                                [Status] is NULL" : "")
                                                                                                    + (!string.IsNullOrEmpty(hdn_Status.Text) && hdn_Status.Text.Trim().ToLower() != "n" ? @" and 
                                                                                                [Status]=" + Basic.secureInt(hdn_Status.Text) : "")
                                                                                                    + (hdn_On_From.Text.Trim() != "" ? @" and 
                                                                                                [On]>='" + Basic.secureDate(hdn_On_From.Text) + "'" : "")
                                                                                                    + (hdn_On_To.Text.Trim() != "" ? @" and 
                                                                                                [On]<='" + Basic.secureDate(hdn_On_To.Text) + "'" : "") + @"    ) AS [Articles_Permissions]
                                                                                    INNER JOIN (    SELECT  * 
                                                                                                    FROM    dbo.Users 
                                                                                                    WHERE   1=1 "
                                                                                                                + (!string.IsNullOrEmpty(hdn_User_Name.Text) ? @" and 
                                                                                                            [Name] like N'%" + Basic.secureStr(hdn_User_Name.Text) + "%'" : "")
                                                                                                                + (!string.IsNullOrEmpty(hdn_User_Mobile.Text) ? @" and 
                                                                                                            [Mobile]=" + Basic.secureInt(Basic.f_Mobile__ForDBuse(hdn_User_Mobile.Text)) : "") + @"   ) AS [Users]
                                                                                        ON [Articles_Permissions].User_ID = [Users].ID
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
        string str_SQL = "";

        str_SQL += @"

                        DECLARE @ID bigint
                        SET @ID = " + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                        DECLARE @User_ID bigint
                        SET @User_ID = dbo.[f_ArticlesPermissions_UserID](@ID)

                    ";

        switch (e.CommandName)
        {
            case "Delete":
                #region Delete Item
                str_SQL += @"

                        DELETE  
                        FROM    [dbo].[Articles_Permissions] 
                        WHERE   [ID]=@ID


                        EXECUTE dbo.[sp_Alerts__Add]    2
                                                        ,@User_ID
                                                        ,0
                                                        ,NULL

                        ";
                #endregion
                break;
            case "Accept":
                #region 
                str_SQL += @"

                        DECLARE @ArticlesPermissionsPeriod bigint
                        SET @ArticlesPermissionsPeriod=dbo.[f_Modules_ArticlesPermissionsPeriod]()

                                        

                        UPDATE  [dbo].[Articles_Permissions]
                        SET     [Status]=1
                                ,[From_On]=GETDATE()"
                                    + (!string.IsNullOrEmpty(hdn_for_Class_ID.Text) ? @"
                                ,[Class_ID]=" + Basic.secureInt(hdn_for_Class_ID.Text) : @"
                                ,[To_On]=CASE
                                            WHEN @ArticlesPermissionsPeriod is NULL THEN NULL
                                            ELSE DATEADD(DD,@ArticlesPermissionsPeriod,GETDATE())
                                            END") + @"
                        WHERE   [ID] = @ID


                        EXECUTE dbo.[sp_Alerts__Add]    2
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                        ";

                #endregion
                break;
            case "Refuse":
                #region
                str_SQL += @"

                        UPDATE  [dbo].[Articles_Permissions]
                        SET     [Status]=0
                        WHERE   [ID] = @ID


                        EXECUTE dbo.[sp_Alerts__Add]    2
                                                        ,@User_ID
                                                        ,NULL
                                                        ,@ID

                            ";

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

}