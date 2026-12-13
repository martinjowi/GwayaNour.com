using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_CustomSlotsArticles_EditRefs : BASE_AdminPage
{
    public string str_FilesFolder = "../../../Photos/Articles";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            Response.Redirect("../Home/");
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

        #region Load CustomSlots
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,[Name]
                                        FROM    [dbo].[CustomSlots]
                                        WHERE   [canCustomArticles]=0 and 
                                                [isActive]=1
                                    ) AS [_]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_CustomSlot_ID.Items[0];
        ddl_CustomSlot_ID.DataSource = DS;
        ddl_CustomSlot_ID.DataMember = DS.Tables[0].TableName;
        ddl_CustomSlot_ID.DataTextField = "Name";
        ddl_CustomSlot_ID.DataValueField = "ID";
        ddl_CustomSlot_ID.DataBind();
        ddl_CustomSlot_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["CustomSlotID"]))
        {
            ddl_CustomSlot_ID.SelectedValue = Request.Params["CustomSlotID"];
        }
        #endregion
        #endregion

        #region Load CustomSlots
        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            str_SQL = @"    
                        SELECT  " + Basic.secureInt(Request.Params["ArticleID"]) + @" as [ID],
                                dbo.[f_Articles_Title](" + Basic.secureInt(Request.Params["ArticleID"]) + @"," + config_Lang_ID.ToString() + @") as [Name]
                    ";
            
            DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

            /////////////////////////////////
            li = ddl_Article_ID.Items[0];
            ddl_Article_ID.DataSource = DS;
            ddl_Article_ID.DataMember = DS.Tables[0].TableName;
            ddl_Article_ID.DataTextField = "Name";
            ddl_Article_ID.DataValueField = "ID";
            ddl_Article_ID.DataBind();
            ddl_Article_ID.Items.Insert(0, li);
            /////////////////////////////////
            ddl_Article_ID.SelectedValue = Request.Params["ArticleID"];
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

        string str_CustomSlot_ID = ddl_CustomSlot_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_CustomSlot_ID.SelectedValue) : "NULL";
        string str_Article_ID = ddl_Article_ID.SelectedIndex >= 0 ? Basic.secureInt(ddl_Article_ID.SelectedValue) : "NULL";
        string str_Weight = txt_Weight.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Weight.Text) + "'") : "NULL";
        string str_From_OnAt = txt_From_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_OnAt.Text) + "'") : "NULL";
        string str_To_OnAt = txt_To_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_OnAt.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";


        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"

                            SET @ID=dbo.[int_NtoMin](2,
                                            ( SELECT MAX([ID]) FROM [dbo].[CustomSlots-Articles-Refs] )
                                                    )+1 

                            INSERT INTO [dbo].[CustomSlots-Articles-Refs]
                                ([ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[CustomSlots-Articles-Refs]
                                                WHERE   [CustomSlot_ID]="+str_CustomSlot_ID+@"  )
                                                 )+1 ) 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        str_SQL += @"
                            UPDATE  [dbo].[CustomSlots-Articles-Refs]
                            SET     [CustomSlot_ID] = " + str_CustomSlot_ID + @"
                                    ,[Article_ID] = " + str_Article_ID + @"
                                    ,[Weight] = " + str_Weight + @"
                                    ,[From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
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
        str_SQL += @"       SELECT      [ID]                      
                                        ,[CustomSlot_ID]
                                        ,[Article_ID]
                                        ,dbo.[f_Articles_Title]([Article_ID]," + config_Lang_ID.ToString() + @") as [Articles_Title]
                                        ,[Weight]
                                        ,[Shows]
                                        ,[Clicks]
                                        ,[isActive]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[Order]
                            FROM        [dbo].[CustomSlots-Articles-Refs]
                            WHERE       [ID]=" + Basic.secureInt(Request.Params["ID"]);
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            ddl_CustomSlot_ID.SelectedValue = row["CustomSlot_ID"] != Convert.DBNull ? row["CustomSlot_ID"].ToString() : ddl_CustomSlot_ID.Items[0].Value;
            ddl_Article_ID.Items.Clear();
            ddl_Article_ID.Items.Add(new ListItem());
            ddl_Article_ID.Items[0].Value = row["Article_ID"].ToString();
            ddl_Article_ID.Items[0].Text = row["Articles_Title"].ToString();
            txt_Weight.Text = row["Weight"] != Convert.DBNull ? row["Weight"].ToString() : "";
            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);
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
                                                FROM    [dbo].[CustomSlots-Articles-Refs]
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ");
            //-----
            if (System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "\\" + Basic.secureInt(hdn_ID.Text)))
            {
                System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "\\" + Basic.secureInt(hdn_ID.Text), true);
            }
            //-----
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
