using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Classes_Edit : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level > 1)
        {
            f_GoTo_Back(null);
        }
        #endregion


        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();

            lbl_Title_isNew.Visible = false;
            lbl_Title_isEdit.Visible = false;

            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                lbl_Title_isEdit.Visible = true;

                hdn_ID.Text = Request.Params["ID"];
                GetData();
                f_GetIDret();
                btn_Delete.Visible = true;
            }
            else
            {
                lbl_Title_isNew.Visible = true;
                //f_InsertNew();
            }
            f_set_Back_Hrefs();
        }
    }

    public void f_set_Back_Hrefs()
    {
        if (f_URL_Back_nav() != null)
            lnk_Back_nav.HRef = f_URL_Back_nav();

        if (f_URL_Back_btn() != null)
            lnk_Back_btn.HRef = f_URL_Back_btn();
    }

    protected void f_LoadDDLs()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;

        #region Load Supervisors
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,[Name]
                                        FROM    [dbo].[Admins]
                                        WHERE   dbo.[f_AdminsPrivileges__EXISTS]([ID],3)=1
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Supervisor_Admin_ID.Items[0];
        ddl_Supervisor_Admin_ID.DataSource = DS;
        ddl_Supervisor_Admin_ID.DataMember = DS.Tables[0].TableName;
        ddl_Supervisor_Admin_ID.DataTextField = "Name";
        ddl_Supervisor_Admin_ID.DataValueField = "ID";
        ddl_Supervisor_Admin_ID.DataBind();
        ddl_Supervisor_Admin_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["AdminID"]))
        {
            try
            {
                ddl_Supervisor_Admin_ID.SelectedValue = Request.Params["AdminID"];
            }
            catch { }
        }
        #endregion
        #endregion
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        #region Validation
        bool bool_Valid = true;
        if (!bool_Valid)
        {
            return;
        }
        #endregion

        string str_SQL = "";

        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](2,
                                            ( SELECT MAX([ID]) FROM [dbo].[Classes] )
                                                    )+1 

                            INSERT INTO [dbo].[Classes]
                                ([ID])
                            VALUES
                                (@ID) 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        string str_Supervisor_Admin_ID = ddl_Supervisor_Admin_ID.Text.Trim() != "" ? Basic.secureInt(ddl_Supervisor_Admin_ID.SelectedValue) : "NULL";
        string str_From_On = txt_From_On.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_On.Text) + "'") : "NULL";
        string str_To_On = txt_To_On.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_On.Text) + "'") : "NULL";
        string str_auto_isActive = cb_auto_isActive.Checked ? "1" : "0";
        string str_auto_Max = txt_auto_Max.Text.Trim() != "" ? Basic.secureInt(txt_auto_Max.Text) : "NULL";
        string str_auto_From_On = txt_auto_From_On.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_auto_From_On.Text) + "'") : "NULL";
        string str_auto_To_On = txt_auto_To_On.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_auto_To_On.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"

                            UPDATE  [dbo].[Classes]
                            SET     [Supervisor_Admin_ID] = " + str_Supervisor_Admin_ID + @"
                                    ,[From_On] = " + str_From_On + @"
                                    ,[To_On] = " + str_To_On + @"
                                    ,[auto_isActive] = " + str_auto_isActive + @"
                                    ,[auto_Max] = " + str_auto_Max + @"
                                    ,[auto_From_On] = " + str_auto_From_On + @"
                                    ,[auto_To_On] = " + str_auto_To_On + @"
                                    ,[isActive] = " + str_isActive + @"
                            WHERE   [ID] = @ID 
                        
                    ";
        
        str_SQL +=@"
                            SELECT @ID 
                ";

        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        //-------------------------------------------------

        f_GoTo_Back(hdn_ID.Text);
    }

    public void GetData()
    {
        DataSet DSSelectA = new DataSet();
        DataSet DS;
        //lbl_msg.Text = "";

        string str_SQL = "";
        str_SQL += @"       

                            DECLARE @ID as bigint
                            SET @ID=" + Basic.secureInt(Request.Params["ID"])+ @"

                            SELECT  [ID]
                                    ,[Supervisor_Admin_ID]
                                    ,[From_On]
                                    ,[To_On]
                                    ,[auto_isActive]
                                    ,[auto_Max]
                                    ,[auto_From_On]
                                    ,[auto_To_On]
                                    ,[isActive]
                            FROM    [dbo].[Classes]
                            WHERE   [ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            ddl_Supervisor_Admin_ID.SelectedValue = row["Supervisor_Admin_ID"] != Convert.DBNull ? row["Supervisor_Admin_ID"].ToString() : ddl_Supervisor_Admin_ID.Items[0].Value;
            txt_From_On.Text = row["From_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_On"]) : "";
            txt_To_On.Text = row["To_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_On"]) : "";
            cb_auto_isActive.Checked = row["auto_isActive"] != Convert.DBNull && Convert.ToBoolean(row["auto_isActive"]) ? true : false;
            txt_auto_Max.Text = row["auto_Max"] != Convert.DBNull ? row["auto_Max"].ToString() : "";
            txt_auto_From_On.Text = row["auto_From_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["auto_From_On"]) : "";
            txt_auto_To_On.Text = row["auto_To_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["auto_To_On"]) : "";
            cb_isActive.Checked = row["isActive"] != Convert.DBNull && Convert.ToBoolean(row["isActive"]) ? true : false;
        }
    }

    protected void btn_Delete_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        ui_err_DeleteFailed.Visible = false;
        //-------------------------------------------------
        try
        {
            ref_Basic.DBAcc.CommandExc(@"   
                                                DELETE  
                                                FROM    [dbo].[Classes] 
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ") ;
            f_GoTo_Back(null);
        }
        catch
        {
            ui_err_DeleteFailed.Visible = true;
        }
    }

    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }
}
