using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Categories_Edit : BASE_AdminPage
{
    public string ival_Nav_Parents = null;
    public string str_FilesFolder = "../../../Photos/Categories";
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
        btn_bannerH_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        btn_bannerV_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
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
        DataSet DS;


        if (f_URL_Back_nav() != null)
            lnk_Back_nav.HRef = f_URL_Back_nav();

        if (f_URL_Back_btn() != null)
            lnk_Back_btn.HRef = f_URL_Back_btn();

        #region Set Parent Link
        string str_Parent_ID;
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
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Categories_FullName](" + str_Parent_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Parents = "";
                int i=0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[]{'|'}))
                {
                    ival_Nav_Parents += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " onclick=\"document.location='./?Prnt=" + str_Parent_ID + "'\"" : "") + "><a>" + str + "</a></li>";
                    i++;
                }
            }
        }
        #endregion
    }

    protected void f_LoadDDLs()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;

        #region Load Type_ID
        str_SQL = @"    

                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_CategoriesTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                        FROM    [dbo].[Categories_Types]
                                    ) AS [_]
                        ORDER BY    [Name] asc

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Type_ID.Items[0];
        ddl_Type_ID.DataSource = DS;
        ddl_Type_ID.DataMember = DS.Tables[0].TableName;
        ddl_Type_ID.DataTextField = "Name";
        ddl_Type_ID.DataValueField = "ID";
        ddl_Type_ID.DataBind();
        ddl_Type_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["Type_ID"]))
        {
            ddl_Type_ID.SelectedValue = Request.Params["Type_ID"];
        }
        #endregion
        #endregion

        #region Load ArticlesStructure_Types
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_ArticlesStructureTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                                ,[Order]
                                        FROM    [dbo].[ArticlesStructure_Types]
                                        WHERE   [ID] in (11,21,31)
                                    ) AS [ArticlesStructure_Types]
                        ORDER BY    [Order] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_List_StructureType_ID.Items[0];
        ddl_List_StructureType_ID.DataSource = DS;
        ddl_List_StructureType_ID.DataMember = DS.Tables[0].TableName;
        ddl_List_StructureType_ID.DataTextField = "Name";
        ddl_List_StructureType_ID.DataValueField = "ID";
        ddl_List_StructureType_ID.DataBind();
        ddl_List_StructureType_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["List_StructureType_ID"]))
        {
            ddl_List_StructureType_ID.SelectedValue = Request.Params["List_StructureType_ID"];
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
                                            ( SELECT MAX([ID]) FROM [dbo].[Categories] )
                                                    )+1 

                            INSERT INTO [dbo].[Categories]
                                ([ID]
                                ,[Parent_ID]
                                ,[Type_ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ," + str_Parent_ID + @"
                                ,dbo.[f_Categories_TypeID](" + str_Parent_ID + @")
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[Categories]   )
                                                 )+1) 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        string str_From_OnAt = txt_From_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_OnAt.Text) + "'") : "NULL";
        string str_To_OnAt = txt_To_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_OnAt.Text) + "'") : "NULL";
        string str_isShowInMenu = cb_isShowInMenu.Checked ? "1" : "NULL";
        string str_isShowInHP = cb_isShowInHP.Checked ? "1" : "NULL";
        string str_isClickable = cb_isClickable.Checked ? "1" : "NULL";
        string str_ui_showVisited = cb_ui_showVisited.Checked ? "1" : "0";
        string str_ui_showQuizesDone = cb_ui_showQuizesDone.Checked ? "1" : "0";
        string str_isActive = cb_isActive.Checked ? "1" : "0";
        string str_Type_ID = ddl_Type_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Type_ID.SelectedValue) : "NULL";
        string str_List_StructureType_ID = ddl_List_StructureType_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_List_StructureType_ID.SelectedValue) : "NULL";

        str_SQL += @"

                            UPDATE  [dbo].[Categories]
                            SET     [From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
                                    ,[isShowInMenu] = " + str_isShowInMenu + @"
                                    ,[isShowInHP] = " + str_isShowInHP + @"
                                    ,[isClickable] = " + str_isClickable + @"
                                    ,[ui_showVisited] = " + str_ui_showVisited + @"
                                    ,[ui_showQuizesDone] = " + str_ui_showQuizesDone + @"
                                    ,[isActive] = " + str_isActive + @"
                                    ,[Type_ID] = " + str_Type_ID + @"
                                    ,[List_StructureType_ID] = " + str_List_StructureType_ID + @"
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
                            WHERE   [rel_Type] in (21,22,23) and 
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
                        ,21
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
                        ,22
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region LinkTxt
            if (ui_LinkTxt.Visible)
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
                        ,23
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_LinkTxt_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        #region apply inheritance
        str_SQL += @"

                            UPDATE  [dbo].[Categories]
                            SET     [isActive_sys]= dbo.[bit_Nto1](
                                                    dbo.[F_intToBit]((
                                                            SELECT      MIN(dbo.[F_bitToInt]([isActive]))
                                                            FROM        [dbo].[Categories] AS [SRC]
                                                            WHERE       dbo.[f_Categories_BelongsTo](   [dbo].[Categories].[ID]
                                                                                                        ,[SRC].[ID]                 )=1
                                                                    ))
                                                                  )
                            WHERE   dbo.[f_Categories_BelongsTo](   [ID]
                                                                    ,@ID    )=1






                            UPDATE  [dbo].[Classifications] 
                            SET     [isActive_sys]=dbo.[f_Categories_isActiveSys]([Category_ID])
                            WHERE   [Category_ID]=@ID

                            UPDATE  [DEST]
                            SET     [DEST].[isActive_sys]=[SRC].[isActive_sys]
                            FROM    [dbo].[Classifications] AS [DEST]
                                    INNER JOIN [dbo].[Classifications] AS [SRC]
                                        ON dbo.[f_Classifications_BelongsTo](   [DEST].[ID]
                                                                                ,[SRC].[ID]     )=1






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
                            WHERE   dbo.[f_Categories_BelongsTo](  dbo.[f_Articles__CategoryID](    [ID]
                                                                                                    ,[Category_ID]
                                                                                                    ,[Parent_ID]
                                                                                                    ,1
                                                                                                    ,999            )
                                                                    ,@ID                                                )=1


                    ";
        #endregion

        str_SQL +=@"
                            SELECT @ID 
                ";

        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        str_SQL += @"

                DECLARE @ID as bigint
                SET @ID=" + str_ID + @" 

                    ";

        #region Save bannerH

        if (file_bannerH.PostedFile != null && file_bannerH.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH");
            }
            file_bannerH.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH/" + "_." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName));
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH/" + "_." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerH/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH/" + "_." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerH/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH/" + "_." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerH/");
            //System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerH/" + "_." + ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[Categories]
                SET     [bannerH_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_bannerH.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        #endregion

        #region Save bannerV

        if (file_bannerV.PostedFile != null && file_bannerV.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV");
            }
            file_bannerV.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV/" + "_." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName));
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV/" + "_." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerV/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV/" + "_." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerV/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV/" + "_." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName), str_FilesFolder + "/" + str_ID + "/bannerV/");
            //System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + str_ID + "/bannerV/" + "_." + ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[Categories]
                SET     [bannerV_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_bannerV.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        #endregion

        

        

        //-------------------------------

        if (str_SQL.Trim() != "")
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
        }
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
                            SET     @ID = " + Basic.secureInt(Request.Params["ID"]) + @"

                            SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_Categories_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Categories_Name]([ID]," + DR[0].ToString() + @") as [Name_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Categories_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Categories_LinkTxt]([ID]," + DR[0].ToString() + ") as [LinkTxt_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[isShowInMenu]
                                        ,[isShowInHP]
                                        ,[isClickable]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[isActive]
                                        ,[canEdit]
                                        ,[canDelete]
                                        ,[Type_ID]
                                        ,[List_StructureType_ID]
                                        ,dbo.[f_Categories_hasArticles]([ID]) as [hasArticles]
                                        ,[bannerH_ext]
                                        ,[bannerV_ext]
                                        ,[ui_showVisited]
                                        ,[ui_showQuizesDone]
                            FROM        [dbo].[Categories] 
                            WHERE       [ID]=@ID



                            SELECT      [MembershipType_ID]
                            FROM        [dbo].[Categories-MembershipsTypes]
                            WHERE       [Category_ID]=@ID

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";
            ui_Title_Nav.Visible = true;
            lnk_Title_Nav.InnerText = row["Name"].ToString();


            if (row["bannerH_ext"] != Convert.DBNull)
            {
                ui_bannerH.Visible = true;
                img_bannerH.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/bannerH/_." + row["bannerH_ext"].ToString();
            }


            if (row["bannerV_ext"] != Convert.DBNull)
            {
                ui_bannerV.Visible = true;
                img_bannerV.ImageUrl = str_FilesFolder + "/" + row["ID"].ToString() + "/bannerV/_." + row["bannerV_ext"].ToString();
            }

            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            cb_isShowInMenu.Checked = row["isShowInMenu"] != Convert.DBNull && Convert.ToBoolean(row["isShowInMenu"]) ? true : false;
            cb_isShowInHP.Checked = row["isShowInHP"] != Convert.DBNull && Convert.ToBoolean(row["isShowInHP"]) ? true : false;
            cb_isClickable.Checked = row["isClickable"] != Convert.DBNull && Convert.ToBoolean(row["isClickable"]) ? true : false;
            cb_ui_showVisited.Checked = row["ui_showVisited"] != Convert.DBNull && Convert.ToBoolean(row["ui_showVisited"]) ? true : false;
            cb_ui_showQuizesDone.Checked = row["ui_showQuizesDone"] != Convert.DBNull && Convert.ToBoolean(row["ui_showQuizesDone"]) ? true : false;
            cb_isActive.Checked = row["isActive"] != Convert.DBNull && Convert.ToBoolean(row["isActive"]) ? true : false;
            ddl_Type_ID.SelectedValue = row["Type_ID"] != Convert.DBNull ? row["Type_ID"].ToString() : ddl_Type_ID.Items[0].Value;
            ddl_List_StructureType_ID.SelectedValue = row["List_StructureType_ID"] != Convert.DBNull ? row["List_StructureType_ID"].ToString() : ddl_List_StructureType_ID.Items[0].Value;

            btn_Save.Visible = Basic.bool_isTrue(row["canEdit"]);
            btn_Delete.Visible = Basic.bool_isTrue(row["canDelete"]);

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
                if (((HtmlControl)cph.FindControl("ui_LinkTxt_" + i.ToString())).Visible)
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
                                                FROM    [dbo].[Categories] 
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

    protected void btn_bannerH_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[Categories]
            SET     [bannerH_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/bannerH", true);
        //-----
        ui_bannerH.Visible = false;
    }

    protected void btn_bannerV_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[Categories]
            SET     [bannerV_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(str_FilesFolder) + "/" + hdn_ID.Text.Trim() + "/bannerV", true);
        //-----
        ui_bannerV.Visible = false;
    }


}
