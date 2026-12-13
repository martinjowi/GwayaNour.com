using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Admins_Edit : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            f_GoTo_Back(null);
        }
        #endregion


        /////////////////////////////////////////////////////////////////////////
        btn_PasswordReset.Attributes["onclick"] = "javascript:return confirm('Confirm Password Reset');";
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            LoadLanguages();
            f_LoadDDLs();

            lbl_Title_isNew.Visible = false;
            lbl_Title_isEdit.Visible = false;

            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                lbl_Title_isEdit.Visible = true;
                hdn_ID.Text = Request.Params["ID"];
                GetData();
                f_GetIDret();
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
        DataSet DS;
        ListItem li;
        string str_SQL = "";

        #region Load Organizations
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Organizations_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                                ,[isActive]
                                        FROM    [dbo].[Organizations]
                                        WHERE   [isActive] is not NULL
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Organization_ID.Items[0];
        ddl_Organization_ID.DataSource = DS;
        ddl_Organization_ID.DataMember = DS.Tables[0].TableName;
        ddl_Organization_ID.DataTextField = "Name";
        ddl_Organization_ID.DataValueField = "ID";
        ddl_Organization_ID.DataBind();
        ddl_Organization_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["OrganizationID"]))
        {
            try
            {
                ddl_Organization_ID.SelectedValue = Request.Params["OrganizationID"];
            }
            catch { }
        }
        #endregion
        #endregion

        #region Load Memberships_Types
        str_SQL = @"    

                    SELECT      ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                * 
                    FROM        (  SELECT   [ID]
                                            ,dbo.[f_Privileges_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,NULL as [Exists]
                                            ,[SVG]
                                            ,[Order]
                                    FROM    [dbo].[Privileges]
                                ) AS [_]

            ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxx
        if (Basic.f_DS_isEmpty(DS))
        {
            ui_AdminsPrivileges.Visible = false;
            return;
        }
        //xxxxxxx

        rptr_AdminsPrivileges.DataSource = DS;
        rptr_AdminsPrivileges.DataMember = DS.Tables[0].TableName;
        rptr_AdminsPrivileges.DataBind();
        #endregion

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                    ) AS [_]
                        ORDER BY    [Name] asc

            ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxx
        if (Basic.f_DS_isEmpty(DS))
        {
            ui_AdminsCategories.Visible = false;
            return;
        }
        //xxxxxxx

        cbl_AdminsCategories.DataSource = DS;
        cbl_AdminsCategories.DataMember = DS.Tables[0].TableName;
        cbl_AdminsCategories.DataValueField = "ID";
        cbl_AdminsCategories.DataTextField = "Name";
        cbl_AdminsCategories.DataBind();
        #endregion
    }

    protected void LoadLanguages()
    {
        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@" 

            SELECT      [ID]
                        ,[Symbol] as [Name]
            FROM        [dbo].[Languages]
            WHERE       [isActive]=1

                                            ");

        if (DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
        {
            ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
            cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
            DataRow DR;
            for (int i = 1; i <= DS.Tables[0].Rows.Count; i++)
            {
                DR = DS.Tables[0].Rows[i - 1];

                ((HtmlControl)cph.FindControl("ui_NameInPublic_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_NameInPublic_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_NameInPublic_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_NameInPublic_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
            }
        }
    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        #region Validation
        bool bool_Valid = true;
        #region check username
        err_UserName.Visible = false;
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"
                SELECT  [ID]
                FROM    [dbo].[Admins] 
                WHERE   [UserName] like N'"+Basic.secureStr(txt_UserName.Text)+"'"+
                            (hdn_ID.Text.Trim() != "" && hdn_ID.Text.Trim() != "0"?@" and 
                        [ID] <> " + Basic.secureInt(hdn_ID.Text):"") + @"
                                            ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            bool_Valid = false;
            err_UserName.Visible = true;
        }
        #endregion
        if (!bool_Valid)
        {
            return;
        }
        #endregion

        string str_Parent_Category_ID = "NULL";
        
        //lbl_msg.Text = "";

        string str_SQL = "";

        str_SQL+=@"
                            DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"

                            SET @ID=dbo.[int_NtoMin](2,
                                    (   SELECT MAX([ID]) FROM [dbo].[Admins]     )
                                                    )+1 

                            INSERT INTO [dbo].[Admins]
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

        string str_Name = txt_Name.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Name.Text) + "'") : "NULL";
        string str_Organization_ID = ddl_Organization_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Organization_ID.SelectedValue) : "NULL";
        string str_UserName = txt_UserName.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_UserName.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"
                            UPDATE  [dbo].[Admins]
                            SET     [Name] = " + str_Name + @"
                                    ,[Organization_ID] = " + str_Organization_ID + @"
                                    ,[UserName] = " + str_UserName + @"
                                    ,[isActive] = " + str_isActive + @"
                            WHERE   [ID] = @ID 
                    ";

        #region Vals

        #region Get Langs
        DataSet DS_Langs = ref_Basic.DBAcc.DataSetSel(@" 
                                                        SELECT  [ID]
                                                        FROM    [dbo].[Languages]
                                                        WHERE   [isActive]=1
                                                            ");
        #endregion

        //Delete
        str_SQL += @"
                            Delete 
                            FROM    [dbo].[TXTs] 
                            WHERE   [rel_Type] in (191) and 
                                    [rel_ID]=@ID 
                    ";

        ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
        cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
        for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
        {
            #region NameInPublic
            if (ui_NameInPublic.Visible)
            {
                if (((HtmlControl)cph.FindControl("ui_NameInPublic_" + i.ToString())).Visible &&
                    ((TextBox)cph.FindControl("txt_NameInPublic_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_NameInPublic_LangID_" + i.ToString())).Text) + @"
                        ,191
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_NameInPublic_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        #region Privileges
        str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Admins-Privileges]
                            WHERE   [Admin_ID]=@ID

                    ";
        if (ui_AdminsPrivileges.Visible)
        {
            foreach (RepeaterItem i in rptr_AdminsPrivileges.Items)
            {
                if (((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked)
                {
                    str_SQL += @"
        
                            INSERT INTO [dbo].[Admins-Privileges]
                                ([Admin_ID]
                                ,[Privilege_ID])
                            VALUES
                                (@ID
                                ," + Basic.secureInt(((Label)i.FindControl("lbl_ID")).Text) + @")

                            ";
                }
            }
        }
        #endregion

        #region Categories
        str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Admins-Categories]
                            WHERE   [Admin_ID]=@ID

                    ";
        if (ui_AdminsCategories.Visible)
        {
            foreach (ListItem LI in cbl_AdminsCategories.Items)
            {
                if (LI.Selected)
                {
                    str_SQL += @"

                            INSERT INTO [dbo].[Admins-Categories]
                                ([Admin_ID]
                                ,[Category_ID])
                            VALUES
                                (@ID
                                ," + Basic.secureInt(LI.Value) + @")

                            ";
                }
            }
        }
        #endregion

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

        #region Get Langs
        DataSet DS_Langs = ref_Basic.DBAcc.DataSetSel(@" 

            SELECT  [ID]
            FROM    [dbo].[Languages]
            WHERE   [isActive]=1

                                                        ");
        #endregion

        string str_SQL = "";
        str_SQL += @"       

                            DECLARE @ID as bigint
                            SET @ID = " + Basic.secureInt(Request.Params["ID"]) + @"

                            SELECT      [ID]
                                        ,[Name]";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Admins_NameInPublic]([ID]," + DR[0].ToString() + ") as [NameInPublic_" + DR[0].ToString() + "]       ";
        }
        str_SQL+= @"
                                        ,[UserName]
                                        ,[Password]
                                        ,[Level]
                                        ,[isActive]
                                        ,[Organization_ID]
                            FROM        [dbo].[Admins]
                            WHERE       [ID]=@ID


                            SELECT      [Privilege_ID]
                            FROM        [dbo].[Admins-Privileges]
                            WHERE       [Admin_ID]=@ID


                            SELECT      [Category_ID]
                            FROM        [dbo].[Admins-Categories]
                            WHERE       [Admin_ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            txt_Name.Text = row["Name"] != Convert.DBNull ? row["Name"].ToString() : "";
            txt_UserName.Text = row["UserName"] != Convert.DBNull ? row["UserName"].ToString() : "";
            ui_PasswordReset.Visible = row["Password"] == Convert.DBNull ? false : true;
            ddl_Organization_ID.SelectedValue = row["Organization_ID"] != Convert.DBNull ? row["Organization_ID"].ToString() : ddl_Organization_ID.SelectedValue;
            //ddl_Level.SelectedValue = row["Level"] != Convert.DBNull ? Convert.ToInt32(row["Level"]).ToString() : ddl_Level.SelectedValue;
            cb_isActive.Checked = row["isActive"] != Convert.DBNull && Convert.ToBoolean(row["isActive"]) ? true : false;

            #region Show Lang Vals
            ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
            cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
            for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
            {
                if (((HtmlControl)cph.FindControl("ui_NameInPublic_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_NameInPublic_" + i.ToString())).Text = row["NameInPublic_" + ((Label)cph.FindControl("hdn_NameInPublic_LangID_" + i.ToString())).Text].ToString();
                }
            }
            #endregion

            #region Privileges
            foreach (DataRow DR in DSSelectA.Tables[1].Rows)
            {
                foreach (RepeaterItem i in rptr_AdminsPrivileges.Items)
                {
                    if (Convert.ToInt32(((Label)i.FindControl("lbl_ID")).Text) == Convert.ToInt32(DR["Privilege_ID"]))
                    {
                        ((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked = true;
                    }
                }
            }
            #endregion

            #region Categories
            foreach (DataRow DR in DSSelectA.Tables[2].Rows)
            {
                foreach (ListItem LI in cbl_AdminsCategories.Items)
                {
                    if (Convert.ToInt32(LI.Value) == Convert.ToInt32(DR["Category_ID"]))
                    {
                        LI.Selected = true;
                    }
                }
            }
            #endregion

            if (Convert.ToInt32(row["ID"]) == Convert.ToInt32(config_AdminID))
            {
                btn_Delete.Visible = false;
                ui_isActive.Visible = false;
            }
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
                                                FROM    [dbo].[Admins] 
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ") ;
            f_GoTo_Back(null);
        }
        catch
        {
            ui_err_DeleteFailed.Visible = true;
        }
    }

    protected void btn_PasswordReset_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"

                    UPDATE  [dbo].[Admins]
                    SET     [Password] = NULL
                    WHERE   [ID] = " + Basic.secureInt(hdn_ID.Text) + @"

                                    ");
        ui_PasswordReset.Visible = false;
    }
    
    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }
}
