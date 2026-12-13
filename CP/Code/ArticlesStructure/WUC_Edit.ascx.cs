using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ArticlesStructure_WUC_Edit : BASE_AdminUserControl
{
    public string str_checkToggle_append = "_WUC_Edit1";
    public string str_Title = "";
    public bool bool_isNew = true;

    public void Page_Load(object sender, EventArgs e)
    {
    }

    public void LoadAll(object _Article_ID, object _ID, object _Level)
    {

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;



        //////////////////////////////////////////////////////////////////////////////


        resetUI();


        //////////

        if (_Article_ID != null && !string.IsNullOrEmpty(_Article_ID.ToString()))
        {
            hdn_Article_ID.Text = _Article_ID.ToString();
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
        hdn_FilesFolder.Text += "/" + hdn_Article_ID.Text.Trim() + "/Structure";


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

        if (!string.IsNullOrEmpty(hdn_ID.Text))
        {
            GetData();
        }




        //-------------------------------------
        //-------------------------------------
        //-------------------------------------




        if (string.IsNullOrEmpty(hdn_Article_ID.Text))
            return;
        //xxxxxx

        DataSet DS=ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Article_ID as bigint
                    SET @Article_ID = " + Basic.secureInt(hdn_Article_ID.Text) + @"

                    SELECT  [ID]
                            ,[Name*]
                            ,[isDirectItems]
                            ,[ListIcon_SVG]
                            ,[ArticlesStructureType_ID]
                            ,[ArticlesStructureItem_LinkType]
                    FROM    [dbo].[Categories_Types]
                    WHERE   [ID]=dbo.[f_Categories_TypeID]  (
                                        dbo.[f_Articles_CategoryID] (
                                                dbo.[f_Articles__ID_top](@Article_ID)
                                                                    )
                                                            )


                    SELECT  [ID]
                    FROM    [dbo].[ArticlesStructure]
                    WHERE   [isActive]=1 and 
                            [Article_ID]=@Article_ID

                                            ");

        if(Basic.f_DS_isEmpty(DS))
        {
            resetUI();
            return;
        }

        //xxxxxxxxxxxxxx


        DataRow DR=DS.Tables[0].Rows[0];

        if (Basic.isNULL(DR["isDirectItems"])
            || Convert.ToInt32(DS.Tables[0].Rows[0]["isDirectItems"]) < 0)
        {
            resetUI();
        }
        else
        {
            if (string.IsNullOrEmpty(hdn_ID.Text)
                && !Basic.f_DS_isEmpty(DS, 1))
            {
                hdn_ID.Text = DS.Tables[1].Rows[0][0].ToString();
                GetData();
            }

            //--------------------

            f_dealWith_isDirectItems(DR["isDirectItems"]);
        }

        if (!Basic.isNULL(DR["ArticlesStructureType_ID"]))
        {
            ddl_Type_ID.SelectedValue = DR["ArticlesStructureType_ID"].ToString();
            ddl_Type_ID_SelectedIndexChanged(null, null);
            ddl_Type_ID.Enabled = false;
            ui_Type_ID.Visible = false;
            if (!string.IsNullOrEmpty(hdn_ID.Text))
            {
                ref_Basic.DBAcc.CommandExc(@"

                    UPDATE  [dbo].[ArticlesStructure]
                    SET     [Type_ID] = " + Basic.secureInt(DR["ArticlesStructureType_ID"].ToString()) + @"
                    WHERE   [ID] = " +Basic.secureInt(hdn_ID.Text)+@"

                                        ");
                //WUC_Edit1.LoadAll(null, null, null, null);
            }
        }

    }

    protected void f_LoadDDLs()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;

        #region Load ArticlesStructure_Types
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_ArticlesStructureTypes_Name]([ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @") as [Name]
                                                ,[Order]
                                        FROM    [dbo].[ArticlesStructure_Types]
                                    ) AS [ArticlesStructure_Types]
                        ORDER BY    [Order] asc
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
        if (!string.IsNullOrEmpty(hdn_Type_ID.Text))
        {
            ddl_Type_ID.SelectedValue = hdn_Type_ID.Text.Trim();
            ddl_Type_ID_SelectedIndexChanged(null, null);
        }
        #endregion
        #endregion

        #region Load QuestionsTypes
        str_SQL = @"    

                        SELECT      ROW_NUMBER() OVER (ORDER BY [Order] ASC) as [RowNo],
                                    * 
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_QuestionsTypes_Name]([ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @") as [Name]
                                                ,[SVG]
                                                ,[Order]
                                                ,NULL as [Exists]
                                                ,NULL as [Quantity]
                                        FROM    [dbo].[QuestionsTypes]
                                        WHERE   [isActive]=1
                                    ) AS [_]

                ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        if (!Basic.f_DS_isEmpty(DS))
        {
            //ui_QuizzesQuestionsQntyInTry.Visible = true;
            /////////////////////////////////
            rptr_QuizzesQuestionsQntyInTry.DataSource = DS;
            rptr_QuizzesQuestionsQntyInTry.DataMember = DS.Tables[0].TableName;
            rptr_QuizzesQuestionsQntyInTry.DataBind();
            /////////////////////////////////
        }
        else
        {
            ui_QuizzesQuestionsQntyInTry.Visible = false;
        }
        #endregion
    }
    protected void f_LoadDDL_MembershipsTypes()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;
        
        #region Load Memberships_Types
        str_SQL = @"    

                        SELECT      ROW_NUMBER() OVER (ORDER BY [Name] ASC) as [RowNo],
                                    * 
                        FROM        (  
                                        SELECT   [ID]
                                                ,dbo.[f_MembershipsTypes_Name]([ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @") as [Name]
                                                ,NULL as [Exists]
                                                ,NULL as [AnsweringPeriod]
                                                ,NULL as [TrialsAvailable]
                                                ,NULL as [isMustToContinue]
                                                ,NULL as [PassMarks%]
                                                ,NULL as [bonusCoins]
                                        FROM    [dbo].[Memberships_Types]
                                    ) AS [_]

                ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        if (!Basic.f_DS_isEmpty(DS))
        {
            //ui_QuizzesMembershipsTypes.Visible = true;
            /////////////////////////////////
            rptr_QuizzesMembershipsTypes.DataSource = DS;
            rptr_QuizzesMembershipsTypes.DataMember = DS.Tables[0].TableName;
            rptr_QuizzesMembershipsTypes.DataBind();
            /////////////////////////////////
        }
        else
        {
            ui_QuizzesMembershipsTypes.Visible = false;
        }
        #endregion
    }

    protected void LoadLanguages()
    {
        if (string.IsNullOrEmpty(hdn_Level.Text))
            return;

        //xxxxxxxxxxx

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

                ((HtmlControl)cntrl.FindControl("ui_Description_" + i.ToString())).Visible = true;
                ((Label)cntrl.FindControl("lbl_Description_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cntrl.FindControl("hdn_Description_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                //((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
            }
        }
    }


    public void InsertNew()
    {
        DataSet DS;
        string str_SQL = "";

        str_SQL += @"

                DECLARE @ArticleID as bigint
                SET @ArticleID = " + Basic.secureInt(hdn_Article_ID.Text) + @"

                --Delete Prev not complete
                DELETE 
                FROM    [dbo].[ArticlesStructure]
                WHERE   [isActive] is NULL and 
                        [by_Admin_ID]=" + ((BASE_AdminPage)this.Page).config_AdminID.ToString() + @"



                DECLARE @ID as bigint
                SET @ID=dbo.int_NtoMin (3,
                        (   SELECT MAX([ID]) FROM [dbo].[ArticlesStructure]     )
                                        )+1 

                INSERT INTO [dbo].[ArticlesStructure]
                    ([ID]
                    ,[Article_ID]
                    ,[Type_ID]
                    ,[Order]
                    ,[by_Admin_ID])
                VALUES
                    (@ID
                    ,@ArticleID
                    ,"+(!string.IsNullOrEmpty(hdn_Type_ID.Text)?Basic.secureInt(hdn_Type_ID.Text):"NULL")+@"
                    ,dbo.[int_NtoMin](2,
                                (   SELECT  MAX([Order]) 
                                    FROM    [dbo].[ArticlesStructure]
                                    WHERE   [Article_ID]=@ArticleID      )
                                     )+1
                    ," + ((BASE_AdminPage)this.Page).config_AdminID.ToString() + @")

                                                        ";        

        str_SQL += @"
                            
                SELECT @ID

                        ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        hdn_ID.Text = DS.Tables[0].Rows[0][0].ToString();
        LoadAll(null, DS.Tables[0].Rows[0][0].ToString(), null);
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

        string str_Article_ID = Basic.secureInt(hdn_Article_ID.Text);
        string str_Type_ID = ddl_Type_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Type_ID.SelectedValue) : "NULL";
        string str_BackColor = !string.IsNullOrEmpty(txt_BackColor.Text) ? ("'" + Basic.secureStr(txt_BackColor.Text) + "'") : "NULL";
        string str_ForeColor = !string.IsNullOrEmpty(txt_ForeColor.Text) ? ("'" + Basic.secureStr(txt_ForeColor.Text) + "'") : "NULL";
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
                                            ( SELECT MAX([ID]) FROM [dbo].[ArticlesStructure] )
                                                    )+1 

                            INSERT INTO [dbo].[ArticlesStructure]
                                ([ID]
                                ,[Article_ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ," + str_Article_ID + @"
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[ArticlesStructure]
                                                WHERE   [Article_ID]=" + str_Article_ID + @"    )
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
                            UPDATE  [dbo].[ArticlesStructure]
                            SET     [Type_ID] = " + str_Type_ID + @"
                                    ,[BackColor] = " + str_BackColor + @"
                                    ,[ForeColor] = " + str_ForeColor + @"
                                    ,[From_OnAt] = " + str_From_OnAt + @"
                                    ,[To_OnAt] = " + str_To_OnAt + @"
                                    ,[isActive] = " + str_isActive + @"
                            WHERE   [ID] = @ID 
                    ";

        #region Deal with Quiz
        if (ddl_Type_ID.SelectedValue.Trim() != hdn_Type_ID.Text.Trim())
        {
            str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Quizzes]
                            WHERE   [ArticleStructure_ID]=@ID

                        ";
        }
        if (ddl_Type_ID.SelectedValue.Trim() == "255"
            || ddl_Type_ID.SelectedValue.Trim() == "254")
        {
            str_SQL += @"

                            DECLARE @Quiz_ID as bigint
                            SET @Quiz_ID=dbo.[f_ArticleStructure_QuizID](@ID)


                            IF(@Quiz_ID is NULL)
                            BEGIN

                                SET @Quiz_ID=dbo.[int_NtoMin](3,
                                                ( SELECT MAX([ID]) FROM [dbo].[Quizzes] )
                                                             )+1 

                                INSERT INTO [dbo].[Quizzes]
                                    ([ID]
                                    ,[ArticleStructure_ID]
                                    ,[isQuiz])
                                VALUES
                                    (@Quiz_ID
                                    ,@ID
                                    ," + (ddl_Type_ID.SelectedValue.Trim() == "255"?"1":"0") + @")

                            END

                    ";
            #region Quizzes-MembershipsTypes
            str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Quizzes-MembershipsTypes]
                            WHERE   [Quiz_ID]=@Quiz_ID

                        ";
            foreach (RepeaterItem i in rptr_QuizzesMembershipsTypes.Items)
            {
                if (((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked)
                {
                    str_SQL += @"
        
                        INSERT INTO [dbo].[Quizzes-MembershipsTypes]
                            ([ID]
                            ,[Quiz_ID]
                            ,[MembershipsType_ID]
                            ,[AnsweringPeriod]
                            ,[TrialsAvailable]
                            ,[isMustToContinue]
                            ,[PassMarks%]
                            ,[bonusCoins])
                        VALUES
                            (dbo.[int_NtoMin](3,
                                        ( SELECT MAX([ID]) FROM [dbo].[Quizzes-MembershipsTypes] )
                                                )+1 
                            ,@Quiz_ID
                            ," + (!string.IsNullOrEmpty(((Label)i.FindControl("lbl_MembershipType_ID")).Text) ? Basic.secureInt(((Label)i.FindControl("lbl_MembershipType_ID")).Text) : "NULL") + @"
                            ," + (((TextBox)i.FindControl("txt_AnsweringPeriod")).Text.Trim() != "" ? Basic.secureInt(((TextBox)i.FindControl("txt_AnsweringPeriod")).Text) : "NULL") + @"
                            ," + (((TextBox)i.FindControl("txt_TrialsAvailable")).Text.Trim() != "" ? Basic.secureInt(((TextBox)i.FindControl("txt_TrialsAvailable")).Text) : "NULL") + @"
                            ," + (((CheckBox)i.FindControl("cb_isMustToContinue")).Checked ? "1" : "0") + @"
                            ," + (((TextBox)i.FindControl("txt_PassMarksPerc")).Text.Trim() != "" ? Basic.secureInt(((TextBox)i.FindControl("txt_PassMarksPerc")).Text) : "NULL") + @"
                            ," + (((TextBox)i.FindControl("txt_bonusCoins")).Text.Trim() != "" ? Basic.secureInt(((TextBox)i.FindControl("txt_bonusCoins")).Text) : "NULL") + @")

                        ";
                }
            }
            #endregion
            #region Quizzes-QuestionsQntyInTry
            str_SQL += @"

                            DELETE
                            FROM    [dbo].[Quizzes-QuestionsQntyInTry] 
                            WHERE   [Quiz_ID]=@Quiz_ID  

                        ";
            foreach (RepeaterItem i in rptr_QuizzesQuestionsQntyInTry.Items)
            {
                if (((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked)
                {
                    str_SQL += @"
        
                            INSERT INTO [dbo].[Quizzes-QuestionsQntyInTry]
                                ([Quiz_ID]
                                ,[Type_ID]
                                ,[Quantity])
                            VALUES
                                (@Quiz_ID
                                ," + Basic.secureInt(((Label)i.FindControl("lbl_Type_ID")).Text) + @"
                                ," + (((TextBox)i.FindControl("txt_Quantity")).Text.Trim() != "" ? Basic.secureInt(((TextBox)i.FindControl("txt_Quantity")).Text) : "NULL") + @")

                            ";
                }
            }
            #endregion
        }
        #endregion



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
                            WHERE   [rel_Type] in (61,62) and 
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
                        ,61
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_Title_" + i.ToString())).Text) + @"')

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
                        ,62
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Text) + @"')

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

        #region Save File

        str_SQL += @"

                DECLARE @ID as bigint
                SET @ID=" + str_ID + @" 

                    ";

        if (file_Image.PostedFile != null && file_Image.PostedFile.ContentLength > 0)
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

                UPDATE  [dbo].[ArticlesStructure]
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



        if (WUC_Edit1.Visible)
        {
            WUC_Edit1.Save();
        }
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
        str_SQL += @"       


                            DECLARE @Lang_ID as bigint
                            SET @Lang_ID=" + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + @"

                            DECLARE @ID as bigint
                            SET @ID=" + Basic.secureInt(hdn_ID.Text) + @"


                            SELECT      [ID]                       
                    ";
        str_SQL += "                    ,dbo.[f_ArticlesStructure_Title]([ID]," + ((BASE_AdminPage)this.Page).config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_ArticlesStructure_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_ArticlesStructure_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,dbo.[f_ArticlesStructure_Title]([ID],@Lang_ID) as [Title]
                                        ,[Article_ID]
                                        ,[Type_ID]
                                        ,dbo.[f_ArticlesStructureTypes_Name]([Type_ID],@Lang_ID) as [Type_Name]
                                        ,[Order]
                                        ,[Image_ext]
                                        ,[BackColor]
                                        ,[ForeColor]
                                        ,[From_OnAt]
                                        ,[To_OnAt]
                                        ,[isActive]
                            FROM        [dbo].[ArticlesStructure]
                            WHERE       [ID]=@ID




                            DECLARE @Quiz_ID as bigint
                            SET @Quiz_ID = dbo.[f_ArticleStructure_QuizID](@ID)


                            SELECT      [Quiz_ID]
                                        ,[MembershipsType_ID]
                                        ,[AnsweringPeriod]
                                        ,[TrialsAvailable]
                                        ,[isMustToContinue]
                                        ,[PassMarks%]
                                        ,[bonusCoins]
                            FROM        [dbo].[Quizzes-MembershipsTypes]
                            WHERE       [Quiz_ID]=@Quiz_ID





                            SELECT      [Quiz_ID]
                                        ,[Type_ID]
                                        ,dbo.[f_QuestionsTypes_Name]([Type_ID],@Lang_ID) as [Name]
                                        ,[Quantity]
                            FROM        [dbo].[Quizzes-QuestionsQntyInTry]
                            WHERE       [Quiz_ID]=@Quiz_ID

                        ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";
            /*lbl_Name_Nav.InnerText = row["Type_Name"].ToString()
                                        + (!Basic.isNULL(row["Title"]) ? " | " + row["Title"].ToString() : "");*/
            str_Title = row["Title"].ToString();

            if (row["Image_ext"] != Convert.DBNull)
            {
                ui_Image.Visible = true;
                img_Image.ImageUrl = hdn_FilesFolder.Text + "/" + row["ID"].ToString() + "/image/M."+row["Image_ext"].ToString();
            }

            ddl_Type_ID.SelectedValue = row["Type_ID"] != Convert.DBNull ? row["Type_ID"].ToString() : ddl_Type_ID.Items[0].Value;
            ddl_Type_ID_SelectedIndexChanged(null, null);
            hdn_Type_ID.Text = ddl_Type_ID.SelectedValue;
            txt_BackColor.Text = row["BackColor"] != Convert.DBNull ? row["BackColor"].ToString() : "";
            txt_ForeColor.Text = row["ForeColor"] != Convert.DBNull ? row["ForeColor"].ToString() : "";
            txt_From_OnAt.Text = row["From_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_OnAt"]) : "";
            txt_To_OnAt.Text = row["To_OnAt"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_OnAt"]) : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);

            if (!Basic.isNULL(row["isActive"]))
            {
                bool_isNew = false;
            }

            #region Show Lang Vals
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
                if (((HtmlControl)cntrl.FindControl("ui_Description_" + i.ToString())).Visible)
                {
                    ((TextBox)cntrl.FindControl("txt_Description_" + i.ToString())).Text = row["Description_" + ((Label)cntrl.FindControl("hdn_Description_LangID_" + i.ToString())).Text].ToString();
                }
            }
            #endregion

            #region Quizzes-MembershipsTypes
            foreach (DataRow DR in DSSelectA.Tables[1].Rows)
            {
                foreach (RepeaterItem i in rptr_QuizzesMembershipsTypes.Items)
                {
                    if (
                            (   Basic.isNULL(DR["MembershipsType_ID"]) &&
                                string.IsNullOrEmpty(((Label)i.FindControl("lbl_MembershipType_ID")).Text)   ) 
                            ||  
                            (   !Basic.isNULL(DR["MembershipsType_ID"]) &&
                                ((Label)i.FindControl("lbl_MembershipType_ID")).Text.Trim() == DR["MembershipsType_ID"].ToString()  ) 
                        )
                    {
                        ((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked = true;
                        if (Basic.bool_isTrue(DR["isMustToContinue"]))
                            ((CheckBox)i.FindControl("cb_isMustToContinue")).Checked = true;
                        if (!Basic.isNULL(DR["AnsweringPeriod"]))
                            ((TextBox)i.FindControl("txt_AnsweringPeriod")).Text = Convert.ToDouble(DR["AnsweringPeriod"]).ToString();
                        if (!Basic.isNULL(DR["TrialsAvailable"]))
                            ((TextBox)i.FindControl("txt_TrialsAvailable")).Text = Convert.ToDouble(DR["TrialsAvailable"]).ToString();
                        if (!Basic.isNULL(DR["PassMarks%"]))
                            ((TextBox)i.FindControl("txt_PassMarksPerc")).Text = Convert.ToDouble(DR["PassMarks%"]).ToString();
                        if (!Basic.isNULL(DR["bonusCoins"]))
                            ((TextBox)i.FindControl("txt_bonusCoins")).Text = Convert.ToDouble(DR["bonusCoins"]).ToString();
                    }
                }
            }
            #endregion

            #region Quizzes-QuestionsQntyInTry
            if (!Basic.f_DS_isEmpty(DSSelectA, 2))
            {
                foreach (DataRow DR in DSSelectA.Tables[2].Rows)
                {
                    foreach (RepeaterItem i in rptr_QuizzesQuestionsQntyInTry.Items)
                    {
                        if (Convert.ToInt32(((Label)i.FindControl("lbl_Type_ID")).Text) == Convert.ToInt32(DR["Type_ID"]))
                        {
                            ((HtmlInputCheckBox)i.FindControl("cb_Exists")).Checked = true;
                            if (!Basic.isNULL(DR["Quantity"]))
                                ((TextBox)i.FindControl("txt_Quantity")).Text = Convert.ToDouble(DR["Quantity"]).ToString();
                        }
                    }
                }
            }
            else
            {
                //ui_QuizzesQuestionsQntyInTry.Visible = false;
            }
            #endregion

            WUC_Edit1.LoadAll(hdn_Article_ID.Text, hdn_ID.Text, null, null);
        }
    }

    public void Delete()
    {
        ui_err_DeleteFailed.Visible = false;
        //-------------------------------------------------
        try
        {
            ref_Basic.DBAcc.CommandExc(@"   
                                                DELETE  
                                                FROM    [dbo].[ArticlesStructure] 
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ");
            //-----
            if (System.IO.Directory.Exists(Request.MapPath(hdn_FilesFolder.Text) + "\\" + Basic.secureInt(hdn_ID.Text)))
            {
                System.IO.Directory.Delete(Request.MapPath(hdn_FilesFolder.Text) + "\\" + Basic.secureInt(hdn_ID.Text), true);
            }
        }
        catch
        {
            ui_err_DeleteFailed.Visible = true;
        }
    }


    protected void btn_Image_Remove_Click(object sender, EventArgs e)
    {
        ref_Basic.DBAcc.CommandExc(@"
            
            DECLARE @ID as bigint
            SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

            UPDATE  [dbo].[ArticlesStructure]
            SET     [Image_ext] = NULL
            WHERE   [ID] = @ID

                                    ");
        //-----
        System.IO.Directory.Delete(Request.MapPath(hdn_FilesFolder.Text) + "/" + hdn_ID.Text.Trim() + "/image", true);
        //-----
        ui_Image.Visible = false;
    }
    protected void ddl_Type_ID_SelectedIndexChanged(object sender, EventArgs e)
    {
        ui_QuizzesMembershipsTypes.Visible = false;
        ui_QuizzesQuestionsQntyInTry.Visible = false;

        if (ddl_Type_ID.SelectedValue.Trim() == "255"
            || ddl_Type_ID.SelectedValue.Trim() == "254")
        {
            ui_QuizzesMembershipsTypes.Visible = true;
            f_LoadDDL_MembershipsTypes();

            if (ddl_Type_ID.SelectedValue.Trim() == "255")
            {
                ui_QuizzesQuestionsQntyInTry.Visible = true;
            }
        }

        WUC_Edit1.Structure_TypeID_Set(ddl_Type_ID.SelectedIndex > 0? ddl_Type_ID.SelectedValue:"");
        WUC_Edit1.f_setUI();
    }


    protected void f_dealWith_isDirectItems(object _isDirectItems)
    {

        if (string.IsNullOrEmpty(hdn_ID.Text))
            InsertNew();

        //xxxxxxxxxxxxxxxxxxxxxxx

        ui_Title.Visible = false;
        ui_Description.Visible = false;
        ui_ImagePart.Visible = false;
        ui_BackColor.Visible = false;
        ui_ForeColor.Visible = false;
        ui_From_OnAt.Visible = false;
        ui_To_OnAt.Visible = false;
        //ui_QuizzesMembershipsTypes.Visible = false;
        //ui_QuizzesQuestionsQntyInTry.Visible = false;
        ui_isActive.Visible = false;

        //----------------------

        if (Convert.ToInt32(_isDirectItems) == 1)
        {
            WUC_Edit1.Visible = true;
            WUC_Edit1.LoadAll(hdn_Article_ID.Text, hdn_ID.Text, null, (string.IsNullOrEmpty(hdn_Level.Text) ? 1 : Convert.ToInt32(hdn_Level.Text) + 1));
        }

    }
    protected void resetUI()
    {
        ui_Title.Visible = true;
        ui_Description.Visible = true;
        ui_ImagePart.Visible = true;
        ui_BackColor.Visible = true;
        ui_ForeColor.Visible = true;
        ui_From_OnAt.Visible = true;
        ui_To_OnAt.Visible = true;
        //ui_QuizzesMembershipsTypes.Visible = false;
        //ui_QuizzesQuestionsQntyInTry.Visible = false;
        ui_isActive.Visible = true;

        WUC_Edit1.Visible = false;
    }
}