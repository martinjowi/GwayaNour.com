using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Classifications_Edit : BASE_AdminPage
{
    public string ival_Nav_Cats = null;
    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "/Photos/Classifications";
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
        DataSet DS;

        if (f_URL_Back_nav() != null)
            lnk_Back_nav.HRef = f_URL_Back_nav();

        if (f_URL_Back_btn() != null)
            lnk_Back_btn.HRef = f_URL_Back_btn();


        #region Set Categories Nav
        string str_Category_ID = null;
        if (string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
        }
        else
        {
            if (Request.Params["CategoryID"].IndexOf(";") > 0)
            {
                str_Category_ID = Request.Params["CategoryID"].Remove(0, Request.Params["CategoryID"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Category_ID = Request.Params["CategoryID"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Categories_FullName](" + str_Category_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Cats = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    i++;
                    ival_Nav_Cats += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='../Categories/?ID=" + str_Category_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                }
            }
        }
        #endregion

        #region Set Parent Link
        string str_Parent_ID = null;
        if (Request.Params["Prnt"] == null || Request.Params["Prnt"] == "")
        {
        }
        else
        {
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Classifications_FullName](" + str_Parent_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    i++;
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?Prnt=" + str_Parent_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                }
            }
        }
        #endregion
        
    }

    protected void f_LoadDDLs()
    {
        DataSet DS;
        ListItem li;

        string str_SQL = "";

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                        WHERE   dbo.[f_CategoriesTypes_canClassifications]([Type_ID])=1 and 
                                                dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                                    ,[ID]                                       )=1
                                    ) AS [Categories]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Category_ID.Items[0];
        ddl_Category_ID.DataSource = DS;
        ddl_Category_ID.DataMember = DS.Tables[0].TableName;
        ddl_Category_ID.DataTextField = "Name";
        ddl_Category_ID.DataValueField = "ID";
        ddl_Category_ID.DataBind();
        ddl_Category_ID.Items.Insert(0, li);
        /////////////////////////////////

        if (DS.Tables[0].Rows.Count == 1)
        {
            ddl_Category_ID.SelectedIndex = 1;
            ui_Category.Visible = false;
        }

        /////////////////////////////////
        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
            ddl_Category_ID.SelectedValue = Request.Params["CategoryID"];
        }
        #endregion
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

                ((HtmlControl)cph.FindControl("ui_Name_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_Name_LangName_" + i.ToString())).Text = DR["Name"].ToString() ;
                ((Label)cph.FindControl("hdn_Name_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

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

        #region Set Parent Link
        string str_Parent_ID = "NULL";
        if (Request.Params["Prnt"] == null || Request.Params["Prnt"] == "")
        {
        }
        else
        {
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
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
                                            ( SELECT MAX([ID]) FROM [dbo].[Classifications] )
                                                    )+1 

                            INSERT INTO [dbo].[Classifications]
                                ([ID]
                                ,[Parent_ID])
                            VALUES
                                (@ID
                                ," + str_Parent_ID + @") 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        string str_Category_ID = ddl_Category_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Category_ID.SelectedValue) : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"

                            UPDATE  [dbo].[Classifications]
                            SET     [Category_ID] = " + str_Category_ID + @"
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
                            WHERE   [rel_Type] in (91,92,93) and 
                                    [rel_ID]=@ID 
                    ";

        ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
        cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
        for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
        {
            #region Name
            if (((HtmlControl)cph.FindControl("ui_Name_" + i.ToString())).Visible &&
                ((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Text.Trim() != "")
            {
                str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_Name_LangID_" + i.ToString())).Text) + @"
                        ,91
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Text) + @"')

                            ";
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
                        ,92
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
                        ,93
                        ,@ID
                        ,N'" + Basic.secureStr(((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value) + @"')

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
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S.png", str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M.png", str_FilesFolder + "/" + str_ID + "/image/");
            f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L.png", str_FilesFolder + "/" + str_ID + "/image/");
            System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[Classifications]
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

                            SELECT      [ID]                       ";
            str_SQL += "                ,dbo.[f_Classifications_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Classifications_Name]([ID]," + DR[0].ToString() + @") as [Name_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Classifications_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Classifications_Content]([ID]," + DR[0].ToString() + ") as [Content_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[hasImage]
                                        ,[Parent_ID]
                                        ,[Category_ID]
                                        ,[isActive]
                            FROM        [dbo].[Classifications]
                            WHERE       [ID]=" + Basic.secureInt(Request.Params["ID"] + @" and 
                                        dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                            ,[Category_ID]                                  )=1


                ");
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";
            ui_Title_Nav.Visible = true;
            lnk_Title_Nav.InnerText = row["Name"].ToString();
            
            if (row["hasImage"] != Convert.DBNull && Convert.ToBoolean(row["hasImage"]))
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/image/M.png";
            }

            ddl_Category_ID.SelectedValue = row["Category_ID"] != Convert.DBNull ? row["Category_ID"].ToString() : ddl_Category_ID.Items[0].Value;
            cb_isActive.Checked = row["isActive"] != Convert.DBNull && Convert.ToBoolean(row["isActive"]) ? true : false;


            #region Show Lang Vals
            ContentPlaceHolder cph = (ContentPlaceHolder)this.Master.Master.FindControl("PH_Content_Main");
            cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
            for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
            {
                if (((HtmlControl)cph.FindControl("ui_Name_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Text = row["Name_" + ((Label)cph.FindControl("hdn_Name_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_Description_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text = row["Description_" + ((Label)cph.FindControl("hdn_Description_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_Content_" + i.ToString())).Visible)
                {
                    ((HtmlTextArea)cph.FindControl("txt_Content_" + i.ToString())).Value = row["Content_" + ((Label)cph.FindControl("hdn_Content_LangID_" + i.ToString())).Text].ToString();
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
                                                FROM    [dbo].[Classifications] 
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ");
            //-----
            if (System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "\\" + hdn_ID.Text.Trim()))
            {
                System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "\\" + hdn_ID.Text.Trim(), true);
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

            UPDATE  [dbo].[Classifications]
            SET     [hasImage] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }
}
