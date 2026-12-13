using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ArticlesStructureItems_WUC_Edit : BASE_AdminUserControl
{
    public string str_checkToggle_append = "_WUC_Edit1";
    public bool bool_isNew = true;
    public string str_Title = "";
    //public string str_FilesFolder = "../../../Photos/Articles";
    public void Page_Load(object sender, EventArgs e)
    {
    }

    public void InsertNew()
    {
        DataSet DS;
        string str_SQL = "";

        str_SQL += @"

                DECLARE @StructureID as bigint
                SET @StructureID = " + Basic.secureInt(hdn_Structure_ID.Text) + @"

                --Delete Prev not complete
                DELETE 
                FROM    [dbo].[ArticlesStructure_Items]
                WHERE   [isActive] is NULL and 
                        [by_Admin_ID]=" + ((BASE_AdminPage)this.Page).config_AdminID.ToString() + @"



                DECLARE @ID as bigint
                SET @ID=dbo.int_NtoMin (3,
                        (   SELECT MAX([ID]) FROM [dbo].[ArticlesStructure_Items]     )
                                        )+1 

                INSERT INTO [dbo].[ArticlesStructure_Items]
                    ([ID]
                    ,[ArticleStructure_ID]
                    ,[Order]
                    ,[by_Admin_ID])
                VALUES
                    (@ID
                    ,@StructureID
                    ,dbo.[int_NtoMin](2,
                                (   SELECT  MAX([Order]) 
                                    FROM    [dbo].[ArticlesStructure_Items]
                                    WHERE   [ArticleStructure_ID]=@StructureID      )
                                     )+1

                    ," + ((BASE_AdminPage)this.Page).config_AdminID.ToString() + @")

                                                        ";

        #region deal with templates
        DS = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @StructureID as bigint
                SET @StructureID = " + Basic.secureInt(hdn_Structure_ID.Text) + @"

                SELECT  [Item_Content_Template]
                FROM    [dbo].[ArticlesStructure_Types]
                WHERE   [ID]=dbo.[f_ArticlesStructure_TypeID](@StructureID)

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
                    (43
                    ,@ID
                    ,N'" + Basic.secureStr(DS.Tables[0].Rows[0][0].ToString()) + @"'
                    ," + DR[0].ToString() + @")

                                ";
            }
        }
        #endregion


        str_SQL += @"
                            
                SELECT @ID

                        ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        hdn_ID.Text=DS.Tables[0].Rows[0][0].ToString();
    }
    public void LoadAll(object _Article_ID, object _Structure_ID, object _ID, object _Level)
    {
        DataSet DS;

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;



        //////////////////////////////////////////////////////////////////////////////


        if (_Article_ID!=null && !string.IsNullOrEmpty(_Article_ID.ToString()))
        {
            hdn_Article_ID.Text = _Article_ID.ToString();
        }
        if (_Structure_ID!=null && !string.IsNullOrEmpty(_Structure_ID.ToString()))
        {
            hdn_Structure_ID.Text = _Structure_ID.ToString();
        }
        if (_ID != null && !string.IsNullOrEmpty(_ID.ToString()))
        {
            hdn_ID.Text = _ID.ToString();
        }
        if (_Level != null)
        {
            hdn_Level.Text = _Level.ToString();
        }


        //-------------------------------


        hdn_FilesFolder.Text = "../../../Photos/Articles";
        hdn_FilesFolder.Text += "/" +hdn_Article_ID.Text.Trim() + "/Structure";
        hdn_FilesFolder.Text += "/" + hdn_Structure_ID.Text.Trim() + "/Items";


        //-------------------------------
        

        if (!string.IsNullOrEmpty(hdn_Level.Text))
        {
            for (int i = 1; i < Convert.ToInt32(hdn_Level.Text); i++)
            {
                str_checkToggle_append += str_checkToggle_append;
            }
        }
        
        /////////////////////////////////////////////////////////////////////////
        btn_Image_Remove.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////
        
        LoadLanguages();
        f_LoadDDLs();

        //-------------------------------

        if (!string.IsNullOrEmpty(hdn_Structure_ID.Text))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_ArticlesStructure_TypeID](" + Basic.secureInt(hdn_Structure_ID.Text) + @")

                                        ");
            if (!Basic.f_DS_isEmpty(DS))
            {
                hdn_Structure_TypeID.Text = DS.Tables[0].Rows[0][0].ToString();
            }
            f_setUI();
            WUC_Content_Photos1.f_Load_Photos();
        }

        //-------------------------------

        if (!string.IsNullOrEmpty(hdn_ID.Text))
        {
            GetData();
        }




        //-------------------------------------
        //-------------------------------------
        //-------------------------------------




        if (string.IsNullOrEmpty(hdn_Structure_ID.Text)
            || string.IsNullOrEmpty(hdn_Article_ID.Text))
            return;
        //xxxxxx


        DS = ref_Basic.DBAcc.DataSetSel(@"


                    DECLARE @Article_ID bigint
                    SET @Article_ID = " + Basic.secureInt(hdn_Article_ID.Text) + @"




                    SELECT  [ID]
                            ,[Name*]
                            ,[isDirectItems]
                            ,[ListIcon_SVG]
                            ,[ArticlesStructureItem_LinkType]
                    FROM    [dbo].[Categories_Types]
                    WHERE   [ID]=dbo.[f_Categories_TypeID]  (
                                        dbo.[f_Articles_CategoryID] (
                                                dbo.[f_Articles__ID_top](@Article_ID)
                                                                    )
                                                            )


                    SELECT  [ID]
                    FROM    [dbo].[ArticlesStructure_Items]
                    WHERE   [isActive]=1 and 
                            [ArticleStructure_ID]=" + Basic.secureInt(hdn_Structure_ID.Text) + @"





                    SELECT dbo.[f_Categories__TypeID](  
                                                        dbo.[f_Articles_CategoryID] (
                                                                        dbo.[f_Articles__ID_top](@Article_ID)
                                                                                    )
                                                        ,NULL
                                                        ,NULL
                                                        ,0
                                                        ,999
                                                    )
                                            ");

        if (Basic.f_DS_isEmpty(DS))
        {
            //resetUI();
            return;
        }


        //xxxxxxxxxxxxxx

        DataRow DR = DS.Tables[0].Rows[0];

        if (Basic.isNULL(DR["isDirectItems"])
            || Convert.ToInt32(DS.Tables[0].Rows[0]["isDirectItems"]) < 1)
        {
        }
        else
        {
            if (string.IsNullOrEmpty(hdn_ID.Text)
                && !Basic.f_DS_isEmpty(DS, 1))
            {
                hdn_ID.Text = DS.Tables[1].Rows[0][0].ToString();
                GetData();
            }
            else
            {
                //InsertNew(); 
            }

            hdn_isDirectItems.Text = Convert.ToInt32(DS.Tables[0].Rows[0]["isDirectItems"]).ToString();
            resetUI();
            f_dealWith_isDirectItems();
        }

    }
    protected void f_LoadDDLs()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;
    }

    protected void LoadLanguages()
    {
        if (string.IsNullOrEmpty(hdn_Level.Text))
            return;

        //xxxxxxxxxxxxxxxxxxxxxxx

        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@" 

            SELECT      [ID]
                        ,[Symbol] as [Name]
            FROM        [dbo].[Languages]
            WHERE       [isActive]=1

                                            ");

        if (DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
        {
            ContentPlaceHolder cph = (ContentPlaceHolder)this.Page.Master.Master.FindControl("PH_Content_Main");
            cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
            UserControl cntrl = (UserControl)cph.FindControl("WUC_Edit1");
            for (int i = 1; i < Convert.ToInt32(hdn_Level.Text); i++)
            {
                cntrl = (UserControl)cntrl.FindControl("WUC_Edit1");
            }
            DataRow DR;
            for (int i = 1; i <= DS.Tables[0].Rows.Count; i++)
            {
                DR = DS.Tables[0].Rows[i - 1];

                ((HtmlControl)cntrl.FindControl("ui_Title_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_Title_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_Title_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_Title_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cntrl.FindControl("ui_Title2_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_Title2_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_Title2_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_Title2_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cntrl.FindControl("ui_Description_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_Description_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_Description_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cntrl.FindControl("ui_Content_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_Content_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_Content_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((HtmlTextArea)cntrl.FindControl("txt_Content_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cntrl.FindControl("ui_LinkTxt_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_LinkTxt_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_LinkTxt_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cntrl.FindControl("ui_LinkTxt_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_LinkTxt_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_LinkTxt_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
            }
        }
    }
    public void Structure_TypeID_Set(object _Val)
    {
        hdn_Structure_TypeID.Text = _Val.ToString();
    }
    public void Save()
    {

        #region Validation
        bool bool_Valid = true;
        if (!bool_Valid)
        {
            return;
        }
        #endregion

        string str_SQL = "";

        string str_ArticleStructure_ID = Basic.secureInt(hdn_Structure_ID.Text);
        string str_Link_URL = ui_Link.Visible && txt_Link_URL.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Link_URL.Text) + "'") : "NULL";
        string str_Link_Target = ddl_Link_Target.SelectedIndex > 0 ? Basic.secureInt(ddl_Link_Target.SelectedValue) : "NULL";
        string str_Link_Type = ddl_Link_Type.SelectedIndex > 0 ? Basic.secureInt(ddl_Link_Type.SelectedValue) : "NULL";
        string str_From_OnAt = txt_From_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_From_OnAt.Text) + "'") : "NULL";
        string str_To_OnAt = txt_To_OnAt.Text.Trim() != "" ? ("'" + Basic.secureDateTime(txt_To_OnAt.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";


        str_SQL += @"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[ArticlesStructure_Items] )
                                                    )+1 

                            INSERT INTO [dbo].[ArticlesStructure_Items]
                                ([ID]
                                ,[ArticleStructure_ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ," + str_ArticleStructure_ID + @"
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[ArticlesStructure_Items]
                                                WHERE   [ArticleStructure_ID]=" + str_ArticleStructure_ID + @"  )
                                                 )+1 ) 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID=" + Basic.secureInt(hdn_ID.Text) + @"
                        ";
        }

        str_SQL += @"
                            UPDATE  [dbo].[ArticlesStructure_Items]
                            SET     [Link_URL] = " + str_Link_URL + @"
                                    ,[Link_Target] = " + str_Link_Target + @"
                                    ,[Link_Type] = " + str_Link_Type + @"
                                    ,[From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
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
                            WHERE   [rel_Type] in (41,42,43,44,45) and 
                                    [rel_ID]=@ID 
                    ";

        ContentPlaceHolder cph = (ContentPlaceHolder)this.Page.Master.Master.FindControl("PH_Content_Main");
        cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
        UserControl cntrl = (UserControl)cph.FindControl("WUC_Edit1");
        for (int i = 1; i < Convert.ToInt32(hdn_Level.Text); i++)
        {
            cntrl = (UserControl)cntrl.FindControl("WUC_Edit1");
        }
        for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
        {
            #region Title
            if (ui_Title.Visible)
            {
                if (((HtmlControl)cntrl.FindControl("ui_Title_" + i.ToString())).Visible &&
                    ((TextBox)cntrl.FindControl("txt_Title_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cntrl.FindControl("hdn_Title_LangID_" + i.ToString())).Text) + @"
                        ,41
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_Title_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region Title2
            if (ui_Title2.Visible)
            {
                if (((HtmlControl)cntrl.FindControl("ui_Title2_" + i.ToString())).Visible &&
                    ((TextBox)cntrl.FindControl("txt_Title2_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cntrl.FindControl("hdn_Title2_LangID_" + i.ToString())).Text) + @"
                        ,45
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_Title2_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region Description
            if (ui_Description.Visible)
            {
                if (((HtmlControl)cntrl.FindControl("ui_Description_" + i.ToString())).Visible &&
                    ((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cntrl.FindControl("hdn_Description_LangID_" + i.ToString())).Text) + @"
                        ,42
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
            #region Content
            if (ui_Content.Visible)
            {
                if (((HtmlControl)cntrl.FindControl("ui_Content_" + i.ToString())).Visible &&
                    ((HtmlTextArea)cntrl.FindControl("txt_Content_" + i.ToString())).Value.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cntrl.FindControl("hdn_Content_LangID_" + i.ToString())).Text) + @"
                        ,43
                        ,@ID
                        ,N'" + Basic.secureStr(((HtmlTextArea)cntrl.FindControl("txt_Content_" + i.ToString())).Value) + @"')

                            ";
                }
            }
            #endregion
            #region LinkTxt
            if (ui_Link.Visible)
            {
                if (((HtmlControl)cntrl.FindControl("ui_LinkTxt_" + i.ToString())).Visible &&
                    ((TextBox)cntrl.FindControl("txt_LinkTxt_" + i.ToString())).Text.Trim() != "")
                {
                    str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cntrl.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text) + @"
                        ,44
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_LinkTxt_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        str_SQL += @"
                            SELECT @ID 
                ";

        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";


        str_SQL += @"

                DECLARE @ID as bigint
                SET @ID=" + str_ID + @" 

                    ";

        #region Save Image

        if (ui_ImagePart.Visible && file_Image.PostedFile != null && file_Image.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image");
            }
            file_Image.PostedFile.SaveAs(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/image/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/image/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/image/");
            //System.IO.File.Delete(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image/" + "_." + ref_Basic.f_FileExtension(file_Image.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[ArticlesStructure_Items]
                SET     [Image_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_Image.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        #endregion

        #region Save Image2

        if (ui_Image2Part.Visible && file_Image2.PostedFile != null && file_Image2.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image2"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/image2");
            }
            file_Image2.PostedFile.SaveAs(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/Image2/" + "_." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName));
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/Image2/" + "_." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/Image2/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/Image2/" + "_." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/Image2/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/Image2/" + "_." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName), hdn_FilesFolder.Text + "/" + str_ID + "/Image2/");
            //System.IO.File.Delete(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/Image2/" + "_." + ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[ArticlesStructure_Items]
                SET     [Image2_ext] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_Image2.PostedFile.FileName)) + @"' 
                WHERE   [ID] = @ID

                        ";
        }

        #endregion

        #region Save File

        if (ui_FilePart.Visible && file_File.PostedFile != null && file_File.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID);
            }
            if (!System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/file"))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/file");
            }
            file_File.PostedFile.SaveAs(Request.MapPath(hdn_FilesFolder.Text) + "/" + str_ID + "/file/" + "_." + ref_Basic.f_FileExtension(file_File.PostedFile.FileName));
            #endregion
            str_SQL += @"

                UPDATE  [dbo].[ArticlesStructure_Items]
                SET     [FileExtension] = '" + Basic.secureStr(ref_Basic.f_FileExtension(file_File.PostedFile.FileName)) + @"' 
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

    }
    protected void GetData()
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
        str_SQL += @"       SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_ArticlesStructureItems_Title]([ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_ArticlesStructureItems_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ArticlesStructureItems_Title2]([ID]," + DR[0].ToString() + ") as [Title2_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ArticlesStructureItems_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ArticlesStructureItems_Content]([ID]," + DR[0].ToString() + ") as [Content_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ArticlesStructureItems_LinkTxt]([ID]," + DR[0].ToString() + ") as [LinkTxt_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[ArticleStructure_ID]
                                        ,[Image_ext]
                                        ,[Image2_ext]
                                        ,[FileExtension]
                                        ,[Order]
                                        ,[Link_URL]
                                        ,[Link_Target]
                                        ,[Link_Type]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[isActive]
                            FROM        [dbo].[ArticlesStructure_Items]
                            WHERE       [ID]=" + Basic.secureInt(hdn_ID.Text);
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            str_Title = row["Title"].ToString();

            if (row["Image_ext"] != Convert.DBNull)
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = hdn_FilesFolder.Text + "/" + row["ID"].ToString() + "/image/_."+row["Image_ext"].ToString();
            }

            if (row["Image2_ext"] != Convert.DBNull)
            {
                ui_Image2.Visible = true;
                img_Image2.ImageUrl = hdn_FilesFolder.Text + "/" + row["ID"].ToString() + "/image2/_." + row["Image2_ext"].ToString();
            }

            if (row["FileExtension"] != Convert.DBNull)
            {
                ui_File.Visible = true;
                lnk_FileExtension.Text = "."+row["FileExtension"].ToString();
                lnk_FileExtension.NavigateUrl = hdn_FilesFolder.Text + "/" + row["ID"].ToString() + "/file/_." + row["FileExtension"].ToString();
            }

            txt_Link_URL.Text = row["Link_URL"] != Convert.DBNull ? row["Link_URL"].ToString() : "";
            ddl_Link_Target.SelectedValue = row["Link_Target"] != Convert.DBNull ? Convert.ToInt32(row["Link_Target"]).ToString() : ddl_Link_Target.Items[0].Value;
            ddl_Link_Type.SelectedValue = row["Link_Type"] != Convert.DBNull ? Convert.ToInt32(row["Link_Type"]).ToString() : ddl_Link_Type.Items[0].Value;
            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);

            if (!Basic.isNULL(row["isActive"]))
            {
                bool_isNew = false;
            }

            
            #region Show Lang Vals
            if (!string.IsNullOrEmpty(hdn_Level.Text))
            {
                ContentPlaceHolder cph = (ContentPlaceHolder)this.Page.Master.Master.FindControl("PH_Content_Main");
                cph = (ContentPlaceHolder)cph.FindControl("PH_Content_Inner");
                UserControl cntrl = (UserControl)cph.FindControl("WUC_Edit1");
                for (int i = 1; i < Convert.ToInt32(hdn_Level.Text); i++)
                {
                    cntrl = (UserControl)cntrl.FindControl("WUC_Edit1");
                }
                for (int i = 1; i <= DS_Langs.Tables[0].Rows.Count; i++)
                {
                    if (((HtmlControl)cntrl.FindControl("ui_Title_" + i.ToString())).Visible)
                    {
                        ((TextBox)cntrl.FindControl("txt_Title_" + i.ToString())).Text = row["Title_" + ((Label)cntrl.FindControl("hdn_Title_LangID_" + i.ToString())).Text].ToString();
                    }
                    if (((HtmlControl)cntrl.FindControl("ui_Title2_" + i.ToString())).Visible)
                    {
                        ((TextBox)cntrl.FindControl("txt_Title2_" + i.ToString())).Text = row["Title2_" + ((Label)cntrl.FindControl("hdn_Title2_LangID_" + i.ToString())).Text].ToString();
                    }
                    if (((HtmlControl)cntrl.FindControl("ui_Description_" + i.ToString())).Visible)
                    {
                        ((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Text = row["Description_" + ((Label)cntrl.FindControl("hdn_Description_LangID_" + i.ToString())).Text].ToString();
                    }
                    if (((HtmlControl)cntrl.FindControl("ui_Content_" + i.ToString())).Visible)
                    {
                        ((HtmlTextArea)cntrl.FindControl("txt_Content_" + i.ToString())).Value = row["Content_" + ((Label)cntrl.FindControl("hdn_Content_LangID_" + i.ToString())).Text].ToString();
                    }
                    if (((HtmlControl)cntrl.FindControl("ui_LinkTxt_" + i.ToString())).Visible)
                    {
                        ((TextBox)cntrl.FindControl("txt_LinkTxt_" + i.ToString())).Text = row["LinkTxt_" + ((Label)cntrl.FindControl("hdn_LinkTxt_LangID_" + i.ToString())).Text].ToString();
                    }
                }
            }
            #endregion

            WUC_Content_Photos1.setVars(1, hdn_ID.Text);
        }
    }

    protected void btn_Image_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[ArticlesStructure_Items]
            SET     [Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(hdn_FilesFolder.Text) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }
    protected void btn_Image2_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[ArticlesStructure_Items]
            SET     [Image2_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(hdn_FilesFolder.Text) + "/" + hdn_ID.Text.Trim() + "/image2", true);
        //-----
        ui_Image.Visible = false;
    }
    public void Delete()
    {

        ui_err_DeleteFailed.Visible = false;
        //-------------------------------------------------
        try
        {
            ref_Basic.DBAcc.CommandExc(@"   

                DECLARE @ID as bigint
                SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

                DELETE  
                FROM    [dbo].[ArticlesStructure_Items] 
                WHERE   [ID]= @ID

                                    ");
            //-----
            if (System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "\\" + Basic.secureInt(hdn_ID.Text)))
            {
                System.IO.Directory.Delete(Request.MapPath(hdn_FilesFolder.Text) + "\\" + Basic.secureInt(hdn_ID.Text), true);
            }
            //-----
            /*
            if (System.IO.Directory.Exists(Request.MapPath("") + "\\..\\..\\..\\Photos\\1\\" + Basic.secureInt(hdn_ID.Text)))
            {
                System.IO.Directory.Delete(Request.MapPath("") + "\\..\\..\\..\\Photos\\1\\" + Basic.secureInt(hdn_ID.Text), true);
            }
            */
            //-----

            hdn_ID.Text = "";
            LoadAll(null, null, null, null);
        }
        catch
        {
            ui_err_DeleteFailed.Visible = true;
        }
    }
    public void f_setUI()
    {
        if (!string.IsNullOrEmpty(hdn_isDirectItems.Text)
            && Convert.ToInt32(hdn_isDirectItems.Text) >= 1)
            return;

        DataSet DS;

        ui_ImagePart.Visible = false;
        ui_Image2Part.Visible = false;
        ui_FilePart.Visible = false;
        ui_Title.Visible = false;
        ui_Title2.Visible = false;
        ui_Description.Visible = false;
        WUC_Content_Photos1.Visible = false;
        ui_Content.Visible = false;
        ui_Link.Visible = false;

        /////////////

        if (string.IsNullOrEmpty(hdn_Structure_TypeID.Text))
            return;

        //xxxxxxxxxxxx

        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [ID]
                        ,[Name]
                        ,[hasImage]
                        ,[hasImage2]
                        ,[hasFile]
                        ,[hasLink]
                        ,[hasMulti]
                        ,[hasTitle]
                        ,[hasTitle2]
                        ,[hasDescription]
                        ,[hasContent]
                FROM    [dbo].[ArticlesStructure_Types]
                WHERE   [ID]=" + Basic.secureInt(hdn_Structure_TypeID.Text) + @"

                                        ");

        DataRow DR = DS.Tables[0].Rows[0];

        ui_ImagePart.Visible = Basic.bool_isTrue(DR["hasImage"]);
        ui_Image2Part.Visible = Basic.bool_isTrue(DR["hasImage2"]);
        ui_FilePart.Visible = Basic.bool_isTrue(DR["hasFile"]);
        ui_Title.Visible = Basic.bool_isTrue(DR["hasTitle"]);
        ui_Title2.Visible = Basic.bool_isTrue(DR["hasTitle2"]);
        ui_Description.Visible = Basic.bool_isTrue(DR["hasDescription"]);
        WUC_Content_Photos1.Visible = Basic.bool_isTrue(DR["hasContent"]);
        ui_Content.Visible = Basic.bool_isTrue(DR["hasContent"]);
        ui_Link.Visible = Basic.bool_isTrue(DR["hasLink"]);
    }

    protected void f_dealWith_isDirectItems()
    {
        resetUI();

        ui_ImagePart.Visible = false;
        ui_Image2Part.Visible = false;
        ui_Title.Visible = false;
        ui_Title2.Visible = false;
        ui_Description.Visible = false;
        WUC_Content_Photos1.Visible = false;
        ui_Content.Visible = false;
        ui_From_OnAt.Visible = false;
        ui_To_OnAt.Visible = false;
        ui_isActive.Visible = false;

    }
    protected void resetUI()
    {
        ui_ImagePart.Visible = true;
        ui_Image2Part.Visible = true;
        ui_Title.Visible = true;
        ui_Title2.Visible = true;
        ui_Description.Visible = true;
        WUC_Content_Photos1.Visible = true;
        ui_Content.Visible = true;
        ui_From_OnAt.Visible = true;
        ui_To_OnAt.Visible = true;
        ui_Link.Visible = true;
        ui_isActive.Visible = true;
    }
}