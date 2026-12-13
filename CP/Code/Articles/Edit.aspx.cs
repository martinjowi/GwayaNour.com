using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Articles_Edit : BASE_AdminPage
{
    public string ival_Nav_Parents = null;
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
        btn_Image_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        btn_ListImage_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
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
            else
            {
                InsertNew();
            }
            f_dealWith_isDirectItems();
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

        #region Set Parent Link
        string str_Parent_ID=null;
        if (string.IsNullOrEmpty(Request.Params["Prnt"]))
        {
        }
        else
        {
            ui_Category.Visible = false;
            //--------
            if (Request.Params["Prnt"].IndexOf(";") > 0)
            {
                str_Parent_ID = Request.Params["Prnt"].Remove(0, Request.Params["Prnt"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Parent_ID = Request.Params["Prnt"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Articles_FullTitle](" + str_Parent_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?Prnt=" + str_Parent_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                    i++;
                }
            }
        }
        #endregion

        #region Load Categories
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Categories_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories]
                                        WHERE   [canArticles]=1 and 
                                                dbo.[f_Categories_isParent]([ID])=0 and 
                                                dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID)+@"
                                                                                    ,[ID]                                       )=1 
                                    ) AS [_]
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

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
            ddl_Category_ID.SelectedValue = Request.Params["CategoryID"];
            ddl_Category_ID_SelectedIndexChanged(null, null);
        }
        #endregion
        #endregion
    }
    protected void f_LoadDDL_Classification_ID()
    {
        if (ddl_Category_ID.SelectedIndex <= 0)
        {
            ui_Classification_ID.Visible = false; return;
        }

        //xxxxxxxxxxxxxxx

        string str_SQL = "";
        DataSet DS;
        ListItem li;

        #region Load Classifications
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_Classifications_FullName]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Classifications]
                                        WHERE   [isActive]=1 and 
                                                [Category_ID] in (  SELECT  [ID]
                                                                    FROM    [dbo].[Categories]
                                                                    WHERE   dbo.[f_Categories_BelongsTo]("+Basic.secureInt(ddl_Category_ID.SelectedValue)+@",[ID])=1    )
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        if (Basic.f_DS_isEmpty(DS))
        {
            ui_Classification_ID.Visible = false; 
            return;
        }

        //xxxxxxxxx

        ui_Classification_ID.Visible = true;

        /////////////////////////////////
        li = ddl_Classification_ID.Items[0];
        ddl_Classification_ID.DataSource = DS;
        ddl_Classification_ID.DataMember = DS.Tables[0].TableName;
        ddl_Classification_ID.DataTextField = "Name";
        ddl_Classification_ID.DataValueField = "ID";
        ddl_Classification_ID.DataBind();
        ddl_Classification_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["ClassificationID"]))
        {
            ddl_Classification_ID.SelectedValue = Request.Params["ClassificationID"];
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

        string str_Category_ID = ui_Category.Visible && ddl_Category_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Category_ID.SelectedValue) : "NULL";
        string str_Classification_ID = ui_Classification_ID.Visible && ddl_Classification_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Classification_ID.SelectedValue) : null;
        string str_Weight = txt_Weight.Text.Trim() != "" ? Basic.secureInt(txt_Weight.Text) : "NULL";
        string str_From_OnAt = txt_From_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_OnAt.Text) + "'") : "NULL";
        string str_To_OnAt = txt_To_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_OnAt.Text) + "'") : "NULL";
        string str_KeyWords = txt_KeyWords.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_KeyWords.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";
        string str_isShowInMaster = ddl_isShowInMaster.SelectedIndex > 0 ? Basic.secureInt(ddl_isShowInMaster.SelectedValue) : "NULL";


        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[Articles] )
                                                    )+1 

                            INSERT INTO [dbo].[Articles]
                                ([ID]
                                ,[Parent_ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ," + str_Parent_ID+@"
                                ,dbo.[int_NtoMin](3,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[Articles]   )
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
                            UPDATE  [dbo].[Articles]
                            SET     [Category_ID] = " + str_Category_ID + @"
                                    ,[isDirectItems] = dbo.[f_Categories_isDirectItems](" + str_Category_ID + @")
                                    ,[Weight] = " + str_Weight + @"
                                    ,[From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
                                    ,[KeyWords] = " + str_KeyWords + @"
                                    ,[isShowInMaster] = " + str_isShowInMaster + @"
                            WHERE   [ID] = @ID  and 
                                    dbo.[f_AdminsCategories__EXISTS](   
                                                                        " + Basic.secureInt(config_AdminID) + @"
                                                                        ,"+str_Category_ID+ @"
                                                                    ) =1 



                            UPDATE  [dbo].[Articles]
                            SET     [isDirectItems]=dbo.[f_Categories_isDirectItems]([Category_ID])
                            WHERE   [ID] = @ID



                            UPDATE  [dbo].[Articles]
                            SET     [isActive] = " + str_isActive + @"
                            WHERE   [ID] = @ID and 
                                    dbo.[f_AdminsCategories__EXISTS](   
                                                                        "+Basic.secureInt(config_AdminID)+ @"
                                                                        ,dbo.[f_Articles__CategoryID](  [ID]
                                                                                                        ,NULL
                                                                                                        ,NULL
                                                                                                        ,0
                                                                                                        ,999    )
                                                                    )=1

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
                            WHERE   [rel_Type] in (31,32) and 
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
                        ,31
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
                        ,32
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        #region apply inheritance
        str_SQL += @"

                            UPDATE  [dbo].[Articles]
                            SET     [isActive_sys]= dbo.[bit_Nto1](
                                                    dbo.[F_intToBit]((
                                                            SELECT      MIN(dbo.[F_bitToInt]([isActive]))
                                                            FROM        (
                                                                            SELECT  [isActive]
                                                                            FROM    [dbo].[Categories]
                                                                            WHERE   dbo.[f_Categories_BelongsTo](   dbo.[f_Articles__CategoryID](   [dbo].[Articles].[ID]
                                                                                                                                                    ,[dbo].[Articles].[Category_ID]
                                                                                                                                                    ,[dbo].[Articles].[Parent_ID]
                                                                                                                                                    ,1
                                                                                                                                                    ,999                                )
                                                                                                                    ,[ID]                                                                   )=1
                                                                            UNION
                                                                            SELECT  [isActive]
                                                                            FROM    [dbo].[Articles] AS [SRC]
                                                                            WHERE   dbo.[f_Articles_BelongsTo](     [dbo].[Articles].[ID]
                                                                                                                    ,[SRC].[ID]             )=1
                                                                            UNION
                                                                            SELECT  [isActive]
                                                                            FROM    [dbo].[Classifications]
                                                                            WHERE   [ID] in (   SELECT  [Classification_ID]
                                                                                                FROM    [dbo].[Articles-Classifications]
                                                                                                WHERE   [Article_ID]=[dbo].[Articles].[ID]  )
                                                                        ) AS [_]
                                                                    ))
                                                                 )
                            WHERE   dbo.[f_Articles_BelongsTo]( [ID]
                                                                ,@ID    )=1

                    ";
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

                UPDATE  [dbo].[Articles]
                SET     [Image_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_Image.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        if (file_ListImage.PostedFile != null && file_ListImage.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/list-image"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/list-image");
            }
            file_ListImage.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/list-image/" + "_." + ref_Basic.f_FileExtension(file_ListImage.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[Articles]
                SET     [List_Image_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_ListImage.PostedFile.FileName)) + @"' 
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

        if (WUC_Edit1.Visible)
        {
            WUC_Edit1.Save();
        }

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

                            SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_Articles_Title]([ID]," + config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Articles_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Articles_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[Image_ext]
                                        ,[List_Image_ext]
                                        ,[Shows]
                                        ,[Clicks]
                                        ,[Weight]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[Status]
                                        ,[Category_ID]
                                        ,[Parent_ID]
                                        ,[isActive]
                                        ,[KeyWords]
                                        ,[Order]
                                        ,CAST([isShowInMaster] as int) as [isShowInMaster]
                                        ,[isDirectItems]
                                        ,dbo.[F_bitToInt]([isDirectItems]) as [isDirectItems_int]
                                        ,dbo.[f_ArticlesSpecial_Exists]([ID],1) as [isStarter]
                                        ,dbo.[f_Articles__ClassificationID]([ID]) as [Classification_ID]
                            FROM        [dbo].[Articles]
                            WHERE       [ID]=@ID



                            SELECT      [MembershipType_ID]
                                        ,[isNeedPermission]
                                        ,[isSerialSub]
                            FROM        [dbo].[Articles-MembershipsTypes]
                            WHERE       [Article_ID]=@ID



                            SELECT      [Certificate_ID]
                                        ,[Article_ID]
                            FROM        [dbo].[Certificates-Articles]
                            WHERE       [Article_ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            if (row["isDirectItems_int"]!=Convert.DBNull
                && Convert.ToInt32(row["isDirectItems_int"])>1
                && !Basic.f_URL_hasParam(Request.RawUrl, "isDirectItems"))
            {
                Response.Redirect(Basic.f_URL_addParam(Request.RawUrl, "isDirectItems", row["isDirectItems_int"].ToString()));
            }

            //---------------------------

            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            if (row["Image_ext"] != Convert.DBNull)
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/image/_." + row["Image_ext"].ToString();
            }

            if (row["List_Image_ext"] != Convert.DBNull)
            {
                ui_ListImage.Visible = true;
                img_ListImage.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/list-image/_." + row["List_Image_ext"].ToString();
            }

            ui_Category.Visible = Basic.isNULL(row["Parent_ID"]) ? true : false;
            ddl_Category_ID.SelectedValue = row["Category_ID"] != Convert.DBNull ? row["Category_ID"].ToString() : ddl_Category_ID.Items[0].Value;
            ddl_Category_ID_SelectedIndexChanged(null, null);
            ddl_Classification_ID.SelectedValue = row["Classification_ID"] != Convert.DBNull ? row["Classification_ID"].ToString() : ddl_Classification_ID.Items[0].Value;
            txt_Weight.Text = row["Weight"] != Convert.DBNull ? row["Weight"].ToString() : "";
            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            txt_KeyWords.Text = row["KeyWords"] != Convert.DBNull ? row["KeyWords"].ToString() : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);
            ddl_isShowInMaster.SelectedValue = row["isShowInMaster"] != Convert.DBNull ? row["isShowInMaster"].ToString() : ddl_isShowInMaster.Items[0].Value;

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

            WUC_Edit1.LoadAll(hdn_ID.Text, null, null);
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
                                                FROM    [dbo].[Articles] 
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

            UPDATE  [dbo].[Articles]
            SET     [Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }

    protected void btn_ListImage_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[Articles]
            SET     [List_Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/list-image", true);
        //-----
        ui_ListImage.Visible = false;
    }


    protected void ddl_Category_ID_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Category_ID.SelectedIndex <= 0)
        {
            return;
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx



        f_LoadDDL_Classification_ID();


        if (!string.IsNullOrEmpty(hdn_ID.Text))
        {
            ref_Basic.DBAcc.CommandExc(@"

                DECLARE @Category_ID as bigint
                SET @Category_ID = " + Basic.secureInt(ddl_Category_ID.SelectedValue) + @" 

                UPDATE  [dbo].[Articles]
                SET     [Category_ID]=@Category_ID,
                        [isDirectItems]=dbo.[f_CategoriesTypes_isDirectItems](
                                                dbo.[f_Categories_TypeID](@Category_ID)
                                                                             )
                WHERE   [ID] = " + Basic.secureInt(hdn_ID.Text)+@"

                                        ");

            f_dealWith_isDirectItems();
        }











        return;
        //***************************************************************




        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [ID]
                    ,dbo.[F_bitToInt]([isDirectItems]) as [isDirectItems]
                    ,[ListIcon_SVG]
                    ,[ArticlesStructureType_ID]
                    ,[ArticlesStructureItem_LinkType]
            FROM    [dbo].[Categories_Types]
            WHERE   [ID]=dbo.[f_Categories_TypeID](" + Basic.secureInt(ddl_Category_ID.SelectedValue) + @")

                                                ");
        //xxxxxx
        /*
        if (Basic.f_DS_isEmpty(DS)
            || Basic.isNULL(DS.Tables[0].Rows[0][0]))
        {
            Response.Redirect(Basic.f_URL_addParam(Request.RawUrl, "isDirectItems", "0"));
        }
        */ 
        //xxxxxx

        DataRow DR=DS.Tables[0].Rows[0];

        if (!Basic.string_isEqual(Basic.f_URL_getParam(Request.RawUrl, "isDirectItems"),DR["isDirectItems"])
            || !Basic.string_isEqual(Basic.f_URL_getParam(Request.RawUrl, "sysStructureTypeID"),DR["ArticlesStructureType_ID"])
            || !Basic.string_isEqual(Basic.f_URL_getParam(Request.RawUrl, "sysLinkType"),DR["ArticlesStructureItem_LinkType"]))
        {
            string str_URL = Request.RawUrl;

            if (!Basic.isNULL(DR["isDirectItems"]))
                str_URL = Basic.f_URL_addParam(str_URL, "isDirectItems", Convert.ToInt32(DR["isDirectItems"]).ToString());
            else
                str_URL = Basic.f_URL_removeParam(str_URL, "isDirectItems");

            if (!Basic.isNULL(DR["ArticlesStructureType_ID"]))
                str_URL = Basic.f_URL_addParam(str_URL, "sysStructureTypeID", Convert.ToInt32(DR["ArticlesStructureType_ID"]).ToString());
            else
                str_URL = Basic.f_URL_removeParam(str_URL, "sysStructureTypeID");

            if (!Basic.isNULL(DR["ArticlesStructureItem_LinkType"]))
                str_URL = Basic.f_URL_addParam(str_URL, "sysLinkType", Convert.ToInt32(DR["ArticlesStructureItem_LinkType"]).ToString());
            else
                str_URL = Basic.f_URL_removeParam(str_URL, "sysLinkType");


            Response.Redirect(str_URL);
        }
        
    }

    public void InsertNew()
    {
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

        DataSet DS;
        string str_SQL = "";

        str_SQL += @"

                --Delete Prev not complete
                DELETE 
                FROM    [dbo].[Articles]
                WHERE   [isActive] is NULL and 
                        [by_Admin_ID]=" + config_AdminID.ToString() + @"



                DECLARE @ID as bigint
                SET @ID=dbo.int_NtoMin (3,
                        (   SELECT MAX([ID]) FROM [dbo].[Articles]     )
                                        )+1 

                INSERT INTO [dbo].[Articles]
                    ([ID]
                    ,[Category_ID]
                    ,[Order]
                    ,[by_Admin_ID]
                    ,[Parent_ID])
                VALUES
                    (@ID
                    ," + (ddl_Category_ID.SelectedIndex>0?Basic.secureInt(ddl_Category_ID.SelectedValue):"NULL")+@"
                    ,dbo.[int_NtoMin](2,
                                (   SELECT  MAX([Order]) 
                                    FROM    [dbo].[Articles]    )
                                     )+1
                    ," + config_AdminID.ToString() + @"
                    ," + str_Parent_ID + @")



                UPDATE  [dbo].[Articles]
                SET     [isDirectItems]=dbo.[f_Categories_isDirectItems]([Category_ID])
                WHERE   [ID] = @ID

                                                        ";

        str_SQL += @"
                            
                SELECT @ID

                        ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        hdn_ID.Text = DS.Tables[0].Rows[0][0].ToString();
        f_dealWith_isDirectItems();
    }

    protected void f_dealWith_isDirectItems()
    {
        if (string.IsNullOrEmpty(hdn_ID.Text))
            return;

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx


        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                        SELECT  [ID]
                                ,[isDirectItems]
                                ,[ListIcon_SVG]
                                ,[ArticlesStructureItem_LinkType]
                        FROM    [dbo].[Categories_Types]
                        WHERE   [ID]=dbo.[f_Categories_TypeID]  (
                                            dbo.[f_Articles_CategoryID] (
                                                    dbo.[f_Articles__ID_top](" + Basic.secureInt(hdn_ID.Text) + @")
                                                                        )
                                                                )

                                                ");

        if (Basic.f_DS_isEmpty(DS))
            return;

        DataRow DR=DS.Tables[0].Rows[0];
        if (Basic.isNULL(DR["isDirectItems"]))
            return;

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        ui_isShowInMaster.Visible = false;
        ui_Weight.Visible = false;
        /*ui_CertificatesArticles.Visible = false;*/

        //----------------------

        WUC_Edit1.Visible = true;
        WUC_Edit1.LoadAll(hdn_ID.Text, null, 1);










        return;
        //*******************************************************************


        if (string.IsNullOrEmpty(Request.Params["isDirectItems"])
            || Convert.ToInt32(Request.Params["isDirectItems"])<=1)
        {
            return;
        }

        //xxxxxxxxxxxxxxxxxxxxxxx

        if (string.IsNullOrEmpty(hdn_ID.Text))
            InsertNew();

        //xxxxxxxxxxxxxxxxxxxxxxx

        ui_isShowInMaster.Visible = false;
        ui_Weight.Visible = false;
        /*ui_CertificatesArticles.Visible = false;*/

        //----------------------

        WUC_Edit1.Visible = true;
        WUC_Edit1.LoadAll(hdn_ID.Text, null, 1);

    }
}
