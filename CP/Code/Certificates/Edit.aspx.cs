using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Certificates_Edit : BASE_AdminPage
{
    public string str_FilesFolder = "../../../Photos/Certificates";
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

        #region Load Memberships_Types
        str_SQL = @"    

                    SELECT      ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                * 
                    FROM        (  SELECT   [ID]
                                            ,dbo.[f_MembershipsTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                            ,NULL as [Exists]
                                            ,NULL as [isNeedPermission]
                                    FROM    [dbo].[Memberships_Types]
                                ) AS [_]

            ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxx
        if (Basic.f_DS_isEmpty(DS))
        {
            ui_MembershipsTypes.Visible = false;
            return;
        }
        //xxxxxxx

        rptr_MembershipsTypes.DataSource = DS;
        rptr_MembershipsTypes.DataMember = DS.Tables[0].TableName;
        rptr_MembershipsTypes.DataBind();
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

                ((HtmlControl)cph.FindControl("ui_Title_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_Title_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_Title_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Title_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cph.FindControl("ui_Description_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_Description_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cph.FindControl("ui_Content_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_Content_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_Content_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
            }
        }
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
                            SET @ID=dbo.[int_NtoMin](1,
                                            ( SELECT MAX([ID]) FROM [dbo].[Certificates] )
                                                    )+1 

                            INSERT INTO [dbo].[Certificates]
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

        string str_From_On = txt_From_On.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_From_On.Text) + "'") : "NULL";
        string str_To_On = txt_To_On.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_To_On.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"

                            UPDATE  [dbo].[Certificates]
                            SET     [From_On] = " + str_From_On + @"
                                    ,[To_On] = " + str_To_On + @"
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
                            WHERE   [rel_Type] in (171,172,173) and 
                                    [rel_ID]=@ID 
                    ";

        ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
        cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
        for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
        {
            #region Title
            if (ui_Title.Visible)
            {
                if (((HtmlControl)cph.FindControl("ui_Title_" + i.ToString())).Visible &&
                    ((TextBox)cph.FindControl("txt_Title_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_Title_LangID_" + i.ToString())).Text) + @"
                        ,171
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Title_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region Description
            if (ui_Description.Visible)
            {
                if (((HtmlControl)cph.FindControl("ui_Description_" + i.ToString())).Visible &&
                    ((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text) + @"
                        ,172
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region Content
            if (ui_Content.Visible)
            {
                if (((HtmlControl)cph.FindControl("ui_Content_" + i.ToString())).Visible &&
                    ((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_Content_LangID_" + i.ToString())).Text) + @"
                        ,173
                        ,@ID
                        ,N'" + Basic.secureStr(((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        #region MembershipsTypes
        str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Certificates-MembershipsTypes]
                            WHERE   [Certificate_ID]=@ID

                    ";
        if (ui_MembershipsTypes.Visible)
        {
            foreach (RepeaterItem i in rptr_MembershipsTypes.Items)
            {
                if (((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked)
                {
                    str_SQL += @"
        
                            INSERT INTO [dbo].[Certificates-MembershipsTypes]
                                ([Certificate_ID]
                                ,[MembershipType_ID]
                                ,[isNeedPermission])
                            VALUES
                                (@ID
                                ," + Basic.secureInt(((Label)i.FindControl("lbl_MembershipType_ID")).Text) + @"
                                ," + (((CheckBox)i.FindControl("cb_isNeedApproval")).Checked ? "1" : "0") + @")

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

        #region Save File

        str_SQL += @"

                DECLARE @ID as bigint
                SET @ID=" + str_ID + @" 

                    ";

        if (file_Image.PostedFile != null && file_Image.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image");
            }
            file_Image.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S.png", str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M.png", str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L.png", str_FilesFolder + "/" + str_ID + "/image/");
            System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[Certificates]
                SET     [hasImage] = 1 
                WHERE   [ID] = @ID

                        ";
        }

        //-------------------------------

        if (str_SQL.Trim() != "")
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
        }
        str_SQL = "";

        #endregion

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
                            SET @ID=" + Basic.secureInt(Request.Params["ID"])+ @"

                            SELECT      [ID]                       
                    ";
        str_SQL += "                    ,dbo.[f_Certificates_Title]([ID]," + config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Certificates_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Certificates_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Certificates_Content]([ID]," + DR[0].ToString() + ") as [Content_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[hasImage]
                                        ,[From_On]
                                        ,[To_On]
                                        ,[isActive]
                            FROM        [dbo].[Certificates] 
                            WHERE       [ID]=@ID



                            SELECT      [MembershipType_ID]
                                        ,[isNeedPermission]
                            FROM        [dbo].[Certificates-MembershipsTypes]
                            WHERE       [Certificate_ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            if (row["hasImage"] != Convert.DBNull && Convert.ToBoolean(row["hasImage"]))
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/image/M.png";
            }

            txt_From_On.Text = row["From_On"] != Convert.DBNull ? Basic.f_Date_format_forEntry(row["From_On"]) : "";
            txt_To_On.Text = row["To_On"] != Convert.DBNull ? Basic.f_Date_format_forEntry(row["To_On"]) : "";
            cb_isActive.Checked = row["isActive"] != Convert.DBNull && Convert.ToBoolean(row["isActive"]) ? true : false;

            #region Show Lang Vals
            ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
            cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
            for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
            {
                if (((HtmlControl)cph.FindControl("ui_Title_" + i.ToString())).Visible
                    && !Basic.isNULL(row["Title_" + ((Label)cph.FindControl("hdn_Title_LangID_" + i.ToString())).Text]))
                {
                    ((TextBox)cph.FindControl("txt_Title_" + i.ToString())).Text = row["Title_" + ((Label)cph.FindControl("hdn_Title_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_Description_" + i.ToString())).Visible
                    && !Basic.isNULL(row["Description_" + ((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text]))
                {
                    ((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text = row["Description_" + ((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_Content_" + i.ToString())).Visible
                    && !Basic.isNULL(row["Content_" + ((Label)cph.FindControl("hdn_Content_LangID_" + i.ToString())).Text]))
                {
                    ((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value = row["Content_" + ((Label)cph.FindControl("hdn_Content_LangID_" + i.ToString())).Text].ToString();
                }
            }
            #endregion
            
            #region Articles-MembershipsTypes
            foreach (DataRow DR in DSSelectA.Tables[1].Rows)
            {
                foreach (RepeaterItem i in rptr_MembershipsTypes.Items)
                {
                    if (Convert.ToInt32(((Label)i.FindControl("lbl_MembershipType_ID")).Text) == Convert.ToInt32(DR["MembershipType_ID"]))
                    {
                        ((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked = true;
                        if (Basic.bool_isTrue(DR["isNeedPermission"]))
                            ((CheckBox)i.FindControl("cb_isNeedApproval")).Checked = true;
                    }
                }
            }
            #endregion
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
                                                FROM    [dbo].[Certificates] 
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

    protected void btn_Image_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[Certificates]
            SET     [hasImage] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }
}
