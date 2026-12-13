using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_CustomSlotsArticles_Edit : BASE_AdminPage
{
    public string str_FilesFolder = "/Photos/CustomSlots-Articles";
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            Response.Redirect("../Home/");
        }
        #endregion

        if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
        {
        }
        else
        {
            #region Insert & Redirect if New
            DataSet DS;
            string str_SQL = @"

                --Delete Prev not complete
                DELETE 
                FROM    [dbo].[CustomSlots_Articles]
                WHERE   [isActive] is NULL and 
                        [by_Admin_ID]=" + config_AdminID.ToString() + @"


                DECLARE @ID as bigint
                SET @ID=dbo.[int_NtoMin](2,
                                ( SELECT MAX([ID]) FROM [dbo].[CustomSlots_Articles] )
                                        )+1 

                INSERT INTO [dbo].[CustomSlots_Articles]
                    ([ID]
                    ,[CustomSlot_ID]
                    ,[Order])
                VALUES
                    (@ID
                    ," + Basic.secureInt(Request.Params["CustomSlotID"]) + @"
                    ,dbo.[int_NtoMin](2,
                                (   SELECT  MAX([Order]) 
                                    FROM    [dbo].[CustomSlots_Articles]
                                    WHERE   [CustomSlot_ID]=" + Basic.secureInt(Request.Params["CustomSlotID"]) + @"    )
                                        )+1 ) 

                            ";

            DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [Article_Template]
                FROM    [dbo].[CustomSlots]
                WHERE   [ID]=" + Basic.secureInt(Request.Params["CustomSlotID"]) + @"

                                            ");
            if (!Basic.f_DS_isEmpty(DS))
            {
                #region Get Langs
                DataSet DS_Langs = ref_Basic.DBAcc.DataSetSel(@" 
                                                        SELECT  [ID]
                                                        FROM    [dbo].[Languages]
                                                        WHERE   [isActive]=1
                                                            ");
                #endregion
                foreach (DataRow DR in DS_Langs.Tables[0].Rows)
                {
                    str_SQL += @"

                INSERT INTO [dbo].[TXTs]
                    ([rel_Type]
                    ,[rel_ID]
                    ,[Txt]
                    ,[Lang_ID])
                VALUES
                    (13
                    ,@ID
                    ,N'"+Basic.secureStr(DS.Tables[0].Rows[0][0].ToString())+@"'
                    ,"+DR[0].ToString()+@")

                                ";
                }
            }

            str_SQL+=@"
                            
                SELECT @ID

                    ";
            DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
            Response.Redirect(Basic.f_URL_addParam(Request.RawUrl, "ID", DS.Tables[0].Rows[0][0].ToString()));
            #endregion
        }


        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        btn_Image_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            LoadLanguages();
            f_LoadDDLs();


            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                hdn_ID.Text = Request.Params["ID"];
                GetData();
                WUC_Content_Photos1.setVars(0, hdn_ID.Text);
                WUC_Content_Photos1.f_Load_Photos();
                f_GetIDret();
                btn_Delete.Visible = true;
            }
            else
            {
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
                                                ,dbo.[f_CustomSlots_Name*]([ID],"+config_Lang_ID.ToString()+ @") as [Name]
                                        FROM    [dbo].[CustomSlots]
                                        WHERE   [canCustomArticles]=1 and 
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
            f_setUI();
        }
        #endregion
        #endregion
    }
    protected void f_LoadDDL_MembershipsTypes()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;        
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

                ((HtmlControl)cph.FindControl("ui_LinkTxt_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_LinkTxt_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_LinkTxt_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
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

        string str_CustomSlot_ID = ddl_CustomSlot_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_CustomSlot_ID.SelectedValue) : "NULL";
        string str_svg = ui_SVG.Visible && txt_svg.Text.Trim() != "" ? ("'" + Basic.secureStr(txt_svg.Text) + "'") : "NULL";
        string str_Weight = txt_Weight.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Weight.Text) + "'") : "NULL";
        string str_From_OnAt = txt_From_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_OnAt.Text) + "'") : "NULL";
        string str_To_OnAt = txt_To_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_OnAt.Text) + "'") : "NULL";
        string str_Link_URL = ui_Link.Visible && txt_Link_URL.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Link_URL.Text) + "'") : "NULL";
        string str_Link_Target = ddl_Link_Target.SelectedIndex > 0 ? Basic.secureInt(ddl_Link_Target.SelectedValue) : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";
        string str_isHPshow = cb_isHPshow.Checked ? "1" : "0";


        str_SQL+=@"
                    DECLARE @ID as bigint
                ";

        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            /*
            str_SQL += @"

                            SET @ID=dbo.[int_NtoMin](2,
                                            ( SELECT MAX([ID]) FROM [dbo].[CustomSlots_Articles] )
                                                    )+1 

                            INSERT INTO [dbo].[CustomSlots_Articles]
                                ([ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[CustomSlots_Articles]   )
                                                 )+1 ) 

                        ";
            */
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        str_SQL += @"
                            UPDATE  [dbo].[CustomSlots_Articles]
                            SET     [CustomSlot_ID] = " + str_CustomSlot_ID + @"
                                    ,[svg] = " + str_svg + @"
                                    ,[Weight] = " + str_Weight + @"
                                    ,[From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
                                    ,[Link_URL] = " + str_Link_URL + @"
                                    ,[Link_Target] = " + str_Link_Target + @"
                                    ,[isActive] = " + str_isActive + @"
                                    ,[isHPshow] = " + str_isHPshow + @"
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
                            WHERE   [rel_Type] in (11,12,13,14) and 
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
                        ,11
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
                        ,12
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
                        ,13
                        ,@ID
                        ,N'" + Basic.secureStr(((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value) + @"')

                            ";
                }
            }
            #endregion
            #region LinkTxt
            if (ui_Link.Visible)
            {
                if (((HtmlControl)cph.FindControl("ui_LinkTxt_" + i.ToString())).Visible &&
                    ((TextBox)cph.FindControl("txt_LinkTxt_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text) + @"
                        ,14
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_LinkTxt_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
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
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/image/");
            //System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[CustomSlots_Articles]
                SET     [Image_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_Image.PostedFile.FileName)) + @"' 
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

                            SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_CustomSlotsArticles_Title]([ID]," + config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_CustomSlotsArticles_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_CustomSlotsArticles_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_CustomSlotsArticles_Content]([ID]," + DR[0].ToString() + ") as [Content_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_CustomSlotsArticles_LinkTxt]([ID]," + DR[0].ToString() + ") as [LinkTxt_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[CustomSlot_ID]
                                        ,[Image_ext]
                                        ,[SVG]
                                        ,[Weight]
                                        ,[Shows]
                                        ,[Clicks]
                                        ,[isActive]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[Link_URL]
                                        ,[Link_Target]
                                        ,[Order]
                                        ,[isHPshow]
                            FROM        [dbo].[CustomSlots_Articles]
                            WHERE       [ID]=@ID



                            SELECT      [MembershipType_ID]
                            FROM        [dbo].[CustomSlotsArticles-MembershipsTypes]
                            WHERE       [Article_ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            if (row["Image_ext"] != Convert.DBNull)
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/image/_." + row["Image_ext"].ToString();
            }

            ddl_CustomSlot_ID.SelectedValue = row["CustomSlot_ID"] != Convert.DBNull ? row["CustomSlot_ID"].ToString() : ddl_CustomSlot_ID.Items[0].Value;
            ddl_CustomSlot_ID_SelectedIndexChanged(null, null);
            txt_svg.Text = row["svg"] != Convert.DBNull ? row["svg"].ToString() : "";
            show_svg.InnerHtml = txt_svg.Text;
            txt_Weight.Text = row["Weight"] != Convert.DBNull ? row["Weight"].ToString() : "";
            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            txt_Link_URL.Text = row["Link_URL"] != Convert.DBNull ? row["Link_URL"].ToString() : "";
            ddl_Link_Target.SelectedValue = row["Link_Target"] != Convert.DBNull ? Convert.ToInt32(row["Link_Target"]).ToString() : ddl_Link_Target.Items[0].Value;
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);
            cb_isHPshow.Checked = row["isHPshow"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isHPshow"]) ? true : false);
            
            if (!Basic.isNULL(row["isActive"]))
            {
                ui_Title_Nav.Visible = true;
                lbl_Title_isNew.Visible = false;
                lbl_Title_isEdit.Visible = true;
                lnk_Title_Nav.InnerText = row["Title"].ToString();
            }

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
                if (((HtmlControl)cph.FindControl("ui_LinkTxt_" + i.ToString())).Visible
                    && !Basic.isNULL(row["LinkTxt_" + ((Label)cph.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text]))
                {
                    ((TextBox)cph.FindControl("txt_LinkTxt_" + i.ToString())).Text = row["LinkTxt_" + ((Label)cph.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text].ToString();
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
                                                FROM    [dbo].[CustomSlots_Articles] 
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

    protected void btn_Image_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[CustomSlots_Articles]
            SET     [Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }

    protected void ddl_CustomSlot_ID_SelectedIndexChanged(object sender, EventArgs e)
    {
        f_setUI();
    }

    protected void f_setUI()
    {
        DataSet DS;

        ui_SVG.Visible = false;
        ui_ImagePart.Visible = false;
        ui_Title.Visible = false;
        ui_Description.Visible = false;
        WUC_Content_Photos1.Visible = false;
        ui_Content.Visible = false;
        ui_Link.Visible = false;
        ui_HPshow.Visible = false;

        /////////////
        if (ddl_CustomSlot_ID.SelectedIndex <= 0)
            return;
        /////////////

        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [ID]
                        ,[Location]
                        ,dbo.[f_CustomSlots_Name*]([ID],"+config_Lang_ID.ToString()+ @") as [Name]
                        ,[hasSVG]
                        ,[hasImage]
                        ,[hasTitle]
                        ,[hasDescription]
                        ,[hasContent]
                        ,[hasLink]
                        ,[hasHPshow]
                FROM    [dbo].[CustomSlots]
                WHERE   [ID]=" + Basic.secureInt(ddl_CustomSlot_ID.SelectedValue)

                                        );

        DataRow DR = DS.Tables[0].Rows[0];

        ui_SVG.Visible = Basic.bool_isTrue(DR["hasSVG"]);
        ui_ImagePart.Visible = Basic.bool_isTrue(DR["hasImage"]);
        ui_Title.Visible = Basic.bool_isTrue(DR["hasTitle"]);
        ui_Description.Visible = Basic.bool_isTrue(DR["hasDescription"]);
        WUC_Content_Photos1.Visible = Basic.bool_isTrue(DR["hasContent"]);
        ui_Content.Visible = Basic.bool_isTrue(DR["hasContent"]);
        ui_Link.Visible = Basic.bool_isTrue(DR["hasLink"]);
        ui_HPshow.Visible = Basic.bool_isTrue(DR["hasHPshow"]);

        f_LoadDDL_MembershipsTypes();
    }

}
