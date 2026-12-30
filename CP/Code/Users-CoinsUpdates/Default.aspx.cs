using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_UsersCoinsUpdates_Default : BASE_AdminPage
{
    public string str_FilesFolder = "/Files/Users";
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
                string var_UserID = Server.UrlDecode(Request.Params["UserID"]);
                txt_srch_UserID.Text = var_UserID;
                txt_save_UserID.Text = var_UserID;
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
        string str_SQL="";
        int int_rowsPerPage = 30;
        Basic_Common ref_Basic_Common=new Basic_Common();
        
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"       
            
            DECLARE @Lang_ID bigint
            SET @Lang_ID = " + config_Lang_ID.ToString() + @"


            SELECT      ROW_NUMBER() OVER (ORDER BY [On] DESC) as [RowNo]
                        ,[ID]
                        ,[User_ID]
                        ,dbo.[f_User_Name]([User_ID]) as [User_Name]
                        ,[Admin_ID]
                        ,dbo.[f_Admins_Name]([Admin_ID]) as [Admin_Name]
                        ,[On]
                        ,[Coins]*-1 as [Coins]
                        ,[For]
            FROM        [dbo].[Users_CoinsUpdates]
            WHERE       1=1"
                            + (!string.IsNullOrEmpty(txt_srch_UserID.Text) ? @" and 
                        [User_ID]=" + Basic.secureInt(Basic.f_ID__FromUI(txt_srch_UserID.Text)) : "")
                            + (txt_srch_From_On.Text.Trim() != "" ? @" and 
                        [On]>='" + Basic.secureDate(txt_srch_From_On.Text) + "'" : "")
                            + (txt_srch_To_On.Text.Trim() != "" ? @" and 
                        [On]<='" + Basic.secureDate(txt_srch_To_On.Text) + "'" : "") + @"

                                            ");

        rptr_List.DataSource = DS;
        rptr_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_List.Items)
        {
            if (c.FindControl("btn_X") != null)
            {
                ((LinkButton)c.FindControl("btn_X")).Attributes["onclick"] = "javascript:return confirm('هل تريد حذف هذا العنصر؟');";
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
                                                FROM    [dbo].[Users_CoinsUpdates] 
                                                WHERE   [ID]=" + Basic.secureInt(e.CommandArgument.ToString()) + @" 

                                            ");
                }
                catch {
                    ui_err_DeleteFailed.Visible = true;
                }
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

        //UserID
        if (txt_srch_UserID.Text.Trim() != "")
        {
            str_URL = Basic.f_URL_addParam(str_URL, "UserID", Server.UrlEncode(txt_srch_UserID.Text));
        }
        else
        {
            str_URL = Basic.f_URL_removeParam(str_URL, "UserID");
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
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txt_save_UserID.Text)
            || string.IsNullOrEmpty(txt_save_Coins.Text))
            return;

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        DataSet DS;
        
        string var_Admin_ID=Basic.secureInt(config_AdminID);
        string var_User_ID=!string.IsNullOrEmpty(txt_save_UserID.Text)?Basic.secureInt(Basic.f_ID__FromUI(txt_save_UserID.Text)):"NULL";
        string var_Coins=!string.IsNullOrEmpty(txt_save_Coins.Text)?Basic.secureInt(txt_save_Coins.Text):"NULL";
        string var_For=!string.IsNullOrEmpty(txt_save_Coins.Text)?"N'"+Basic.secureStr(txt_save_For.Text)+"'":"NULL";

        #region Validation
        bool var_Valid = true;
        //---------
        #region admin Privilage
        msg_notAllowed.Visible = false;
        DS = ref_Basic.DBAcc.DataSetSel(@"

                    SELECT  top 1 
                            [Admin_ID]
                    FROM    [dbo].[Admins-Privileges]
                    WHERE   [Privilege_ID]=6 and 
                            [Admin_ID]=" + var_Admin_ID + @"

                    SELECT  top 1 
                            [Admin_ID]
                    FROM    [dbo].[Users-Admins]
                    WHERE   [Admin_ID]="+var_Admin_ID+@" and 
                            [User_ID]="+var_User_ID+@"

                                        ");
        if (Basic.f_DS_isEmpty(DS, 0)
            && Basic.f_DS_isEmpty(DS, 1))
        {
            msg_notAllowed.Visible = true;
            var_Valid = false;
        }
        #endregion
        #region User Coins
        msg_userNotFound.Visible = false;
        msg_noEnoughCoins.Visible = false;
        DS = ref_Basic.DBAcc.DataSetSel(@"

                    SELECT  [ID],
                            dbo.[int_Nto0]([Coins]) as [Coins]
                    FROM    [dbo].[Users]
                    WHERE   [isActive]=1 and 
                            [ID]=" + var_User_ID + @" 

                                        ");
        if (Basic.f_DS_isEmpty(DS, 0))
        {
            msg_userNotFound.Visible = true;
            var_Valid = false;
        }
        else
        {
            if (Convert.ToInt32(DS.Tables[0].Rows[0]["Coins"]) < Convert.ToInt32(var_Coins))
            {
                msg_noEnoughCoins.Visible = true;
                var_Valid = false;
            }
        }
        #endregion
        //---------
        if (!var_Valid)
        {
            ui_Script.InnerHtml = @"
                
                <script>
                    $(function () {
                        f_ListAdd_Show();
                    });
                </script>

                                ";
            return; Response.Redirect(Basic.f_URL_addParam("showAdd", "1"));
        }
        #endregion

        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @User_ID bigint
            SET @User_ID = " + Basic.secureInt(Basic.f_ID__FromUI(txt_save_UserID.Text)) + @"

            DECLARE @Admin_ID bigint
            SET @Admin_ID = " + Basic.secureInt(config_AdminID) + @"

            INSERT INTO [dbo].[Users_CoinsUpdates]
                ([ID]
                ,[User_ID]
                ,[Admin_ID]
                ,[On]
                ,[Coins]
                ,[For])
            VALUES
                (dbo.[int_NtoMin](  3
                                    ,(  SELECT  MAX([ID])
                                        FROM    [dbo].[Users_CoinsUpdates]  )   )+1
                ," + Basic.secureInt(Basic.f_ID__FromUI(txt_save_UserID.Text))+@"
                ,"+Basic.secureInt(config_AdminID)+@"
                ,GETDATE()
                ,-" + Basic.secureInt(txt_save_Coins.Text) + @"
                ,N'" + Basic.secureStr(txt_save_For.Text) + @"')

                                    ");
        
        Response.Redirect(Basic.f_URL_removeParam("showAdd"));
    }
}