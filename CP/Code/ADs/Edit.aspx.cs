using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ADs_Edit : BASE_AdminPage
{
    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "../../../Photos/ADs";
    public void Page_Load(object sender, EventArgs e)
    {
        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        btn_Logo_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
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
                f_GetIDret();
                btn_Delete.Visible = true;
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
    }

    protected void LoadLanguages()
    {
        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@" 

            SELECT      [ID]
                        ,[Symbol] as [Name]
            FROM        [dbo].[Languages]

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

        DataSet DS;
        string str_SQL = "";

        string str_ShowMode = ddl_ShowMode.SelectedIndex > 0 ? Basic.secureInt(ddl_ShowMode.SelectedValue) : "NULL";
        string str_DeviceType = ddl_DeviceType.SelectedIndex > 1 ? Basic.secureInt(ddl_DeviceType.SelectedValue) : "NULL";
        string str_ShowOn_From = txt_ShowOn_From.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_ShowOn_From.Text) + "'") : "NULL";
        string str_ShowOn_To = txt_ShowOn_To.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_ShowOn_To.Text) + "'") : "NULL";
        string str_isImmediate = cb_isImmediate.Checked ? "1" : "NULL";
        string str_URL = txt_URL.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_URL.Text) + "'") : "NULL";
        string str_URL_Target = ddl_URL_Target.SelectedIndex > 0 ? Basic.secureInt(ddl_URL_Target.SelectedValue) : "NULL";
        string str_Shows_Max = txt_Shows_Max.Text.Trim() != "" ? Basic.secureInt(txt_Shows_Max.Text) : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";
        string str_audiance_hasMembership = ddl_audiance_hasMembership.SelectedIndex > 1 ? Basic.secureInt(ddl_audiance_hasMembership.SelectedValue) : "NULL";
        string str_audiance_Age_From = txt_audiance_Age_From.Text.Trim() != "" ? Basic.secureInt(txt_audiance_Age_From.Text) : "NULL";
        string str_audiance_Age_To = txt_audiance_Age_To.Text.Trim() != "" ? Basic.secureInt(txt_audiance_Age_To.Text) : "NULL";
        string str_audiance_Gender = rbl_audiance_Gender.SelectedIndex > 0 ? Basic.secureInt(rbl_audiance_Gender.SelectedValue) : "NULL";



        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[ADs] )
                                                    )+1 

                            INSERT INTO [dbo].[ADs]
                                ([ID]
                                ,[Tracking_ID])
                            VALUES
                                (@ID
                                ,dbo.[int_NtoMin](3,
                                            (   SELECT  MAX([Tracking_ID]) 
                                                FROM    [dbo].[ADs]   )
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
                            UPDATE  [dbo].[ADs]
                            SET     [ShowMode] = "+str_ShowMode+@"
                                    ,[Admin_ID] = "+config_AdminID.ToString()+@"
                                    ,[DeviceType] = "+str_DeviceType+@"
                                    ,[On] = GETDATE()
                                    ,[ShowOn_From] = "+str_ShowOn_From+@"
                                    ,[ShowOn_To] = "+str_ShowOn_To+@"
                                    ,[isImmediate] = "+str_isImmediate+@"
                                    ,[URL] = "+str_URL+@"
                                    ,[URL_Target] = "+str_URL_Target+@"
                                    ,[Shows_Max] = "+str_Shows_Max+@"
                                    ,[isActive] = "+str_isActive+@"
                                    ,[audiance_hasMembership] = "+str_audiance_hasMembership+@"
                                    ,[audiance_Age_From] = "+str_audiance_Age_From+@"
                                    ,[audiance_Age_To] = "+str_audiance_Age_To+@"
                                    ,[audiance_Gender] = "+str_audiance_Gender+@"
                            WHERE   [ID] = @ID  
                    ";


        #region Set Tracking_ID
        if (hdn_curr_ShowOn_From.Text.Trim() != txt_ShowOn_From.Text.Trim())
        {
            if (string.IsNullOrEmpty(txt_ShowOn_From.Text))
            {
                str_SQL += @"

                            UPDATE  [dbo].[ADs]
                            SET     [Tracking_ID]=null
                            WHERE   [ID]=@ID

                            ";

            }
            else
            {
                DS = ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  MIN([Tracking_ID])
                            FROM    [dbo].[ADs]
                            WHERE   [ShowOn_From]>CAST(" + str_ShowOn_From + @" as date)

                            SELECT  dbo.[int_NtoMin](   3
                                                        ,(  SELECT  MAX([Tracking_ID])
                                                            FROM    [dbo].[ADs]         )   )+1

                                                ");
                if (Basic.f_DS_isEmpty(DS, 0))
                {
                    double dbl_Tracking_ID = Convert.ToDouble(DS.Tables[1].Rows[0][0]);
                    str_SQL += @"
    
                            UPDATE  [dbo].[ADs]
                            SET     [Tracking_ID] = " + dbl_Tracking_ID.ToString() + @"
                            WHERE   [ID] = @ID

                                ";
                }
                else
                {
                    double dbl_Tracking_ID = Convert.ToDouble(DS.Tables[0].Rows[0][0]);
                    str_SQL += @"
    
                            UPDATE  [dbo].[ADs]
                            SET     [Tracking_ID] = "+dbl_Tracking_ID.ToString()+@"
                            WHERE   [ID] = @ID

                                ";

                    DS = ref_Basic.DBAcc.DataSetSel(@"

                            SELECT      [ID]
                            FROM        [dbo].[ADs]
                            WHERE       [ShowOn_From]>CAST(" + str_ShowOn_From + @" as date)
                            ORDER BY    [ShowOn_From] asc, 
                                        [Tracking_ID] asc

                                                ");
                    foreach (DataRow DR in DS.Tables[0].Rows)
                    {
                        dbl_Tracking_ID++;
                        str_SQL += @"

                            UPDATE  [dbo].[ADs]
                            SET     [Tracking_ID]="+dbl_Tracking_ID.ToString()+@"
                            WHERE   [ID] = "+DR["ID"].ToString()+@"

                                    ";
                    }
                }
            }
        }
        #endregion


        #region Vals

        #region Get Langs
        DataSet DS_Langs = ref_Basic.DBAcc.DataSetSel(@" 
                                                        SELECT  [ID]
                                                        FROM    [dbo].[Languages]
                                                            ");
        #endregion

        //Delete
        str_SQL += @"
                            Delete 
                            FROM    [dbo].[TXTs] 
                            WHERE   [rel_Type] in (231,232) and 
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
                        ,231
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
                        ,232
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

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

        if (file_Logo.PostedFile != null && file_Logo.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo");
            }
            file_Logo.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo/" + "_." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName));
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo/" + "_." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Logo/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo/" + "_." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Logo/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo/" + "_." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Logo/");
            //System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Logo/" + "_." + ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[ADs]
                SET     [Logo_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_Logo.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        if (file_Image.PostedFile != null && file_Image.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image");
            }
            file_Image.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/Image/");
            //System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/Image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[ADs]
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

                                                        ");
        #endregion

        string str_SQL = "";
        str_SQL += @"       

                            DECLARE @ID as bigint
                            SET @ID = " + Basic.secureInt(Request.Params["ID"]) + @"

                            SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_ADs_Title]([ID]," + config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_ADs_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ADs_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[ShowMode]
                                        ,[Admin_ID]
                                        ,[DeviceType]
                                        ,[On]
                                        ,[ShowOn_From]
                                        ,[ShowOn_To]
                                        ,[isImmediate]
                                        ,[URL]
                                        ,[URL_Target]
                                        ,[Logo_ext]
                                        ,[Image_ext]
                                        ,[Shows_count]
                                        ,[Shows_Max]
                                        ,[Visits_count]
                                        ,[isActive]
                                        ,[audiance_hasMembership]
                                        ,[audiance_Age_From]
                                        ,[audiance_Age_To]
                                        ,[audiance_Gender]
                            FROM        [dbo].[ADs]
                            WHERE       [ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            if (row["Logo_ext"] != Convert.DBNull)
            {
                ui_Logo.Visible = true;
                img_Logo.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/Logo/M." + row["Logo_ext"].ToString();
            }

            if (row["Image_ext"] != Convert.DBNull)
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/image/M." + row["Image_ext"].ToString();
            }




            ddl_ShowMode.SelectedValue = row["ShowMode"] != Convert.DBNull ? Convert.ToInt32(row["ShowMode"]).ToString() : ddl_ShowMode.Items[0].Value;
            ddl_DeviceType.SelectedValue = row["DeviceType"] != Convert.DBNull ? Convert.ToInt32(row["DeviceType"]).ToString() : ddl_DeviceType.Items[1].Value;
            txt_ShowOn_From.Text = row["ShowOn_From"] != Convert.DBNull ? Basic.f_Date_format_forEntry(row["ShowOn_From"]) : "";
            txt_ShowOn_To.Text = row["ShowOn_To"] != Convert.DBNull ? Basic.f_Date_format_forEntry(row["ShowOn_To"]) : "";
            cb_isImmediate.Checked = Basic.bool_isTrue(row["isImmediate"]);
            txt_URL.Text = row["URL"] != Convert.DBNull ? row["URL"].ToString() : "";
            ddl_URL_Target.SelectedValue = row["URL_Target"] != Convert.DBNull ? Convert.ToInt32(row["URL_Target"]).ToString() : ddl_URL_Target.Items[0].Value;
            txt_Shows_Max.Text = row["Shows_Max"] != Convert.DBNull ? row["Shows_Max"].ToString() : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);
            ddl_audiance_hasMembership.SelectedValue = row["audiance_hasMembership"] != Convert.DBNull ? Convert.ToInt32(row["audiance_hasMembership"]).ToString() : ddl_audiance_hasMembership.Items[1].Value;
            txt_audiance_Age_From.Text = row["audiance_Age_From"] != Convert.DBNull ? row["audiance_Age_From"].ToString() : "";
            txt_audiance_Age_To.Text = row["audiance_Age_To"] != Convert.DBNull ? row["audiance_Age_To"].ToString() : "";
            rbl_audiance_Gender.SelectedValue = row["audiance_Gender"] != Convert.DBNull ? Convert.ToInt32(row["audiance_Gender"]).ToString() : rbl_audiance_Gender.Items[0].Value;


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
                if (((HtmlControl)cph.FindControl("ui_Title_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_Title_" + i.ToString())).Text = row["Title_" + ((Label)cph.FindControl("hdn_Title_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_Description_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text = row["Description_" + ((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text].ToString();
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
                                                FROM    [dbo].[ADs] 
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

    protected void btn_Logo_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[ADs]
            SET     [Logo_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/Logo_ext", true);
        //-----
        ui_Image.Visible = false;
    }

    protected void btn_Image_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[ADs]
            SET     [Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }

}
