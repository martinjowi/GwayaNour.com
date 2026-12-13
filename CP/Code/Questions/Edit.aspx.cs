using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Questions_Edit : BASE_AdminPage
{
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

        #region Load HEADER
        str_SQL = @"    

                        SELECT  dbo.[f_Articles_Title]( " + Basic.secureInt(Request.Params["ArticleID"]) + @"
                                                        ," + config_Lang_ID.ToString() + @"                             )
                                ,dbo.[f_Articles_ParentIDs](" + Basic.secureInt(Request.Params["ArticleID"]) + @",0)
                                ,dbo.[f_ArticlesStructure_Title](" + Basic.secureInt(Request.Params["StructureID"]) + @"," + config_Lang_ID.ToString() + @")

                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        lnk_header_Articles.HRef = "../Articles/"
            + (DS.Tables[0].Rows[0][1] != Convert.DBNull ? "?Prnt=" + DS.Tables[0].Rows[0][1].ToString().Replace(",", ";") : "");
        lnk_header_Articles.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][0].ToString()) ? DS.Tables[0].Rows[0][0].ToString() : "<";

        lnk_header_ArticlesStructure.HRef = "../ArticlesStructure/?ArticleID=" + Request.Params["ArticleID"];
        lnk_header_ArticlesStructure.InnerText = DS.Tables[0].Rows[0][2].ToString();
        lnk_header_ArticlesStructure.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][2].ToString()) ? DS.Tables[0].Rows[0][2].ToString() : "<";
        #endregion

        #region Load ArticlesStructure_Types
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,dbo.[f_QuestionsTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]
                                                ,[Order]
                                        FROM    [dbo].[QuestionsTypes]
                                        WHERE   [isActive]=1
                                    ) AS [_]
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

        if (ddl_Type_ID.Items.Count == 2)
        {
            ddl_Type_ID.SelectedIndex = 1;
            ddl_Type_ID.Enabled = false;
        }

        #region Get from Param
        if (!string.IsNullOrEmpty(hdn_Type_ID.Text))
        {
            ddl_Type_ID.SelectedValue = hdn_Type_ID.Text.Trim();
        }
        #endregion
        #endregion

        #region Load ui_Mark
        str_SQL = @"    
                        SELECT dbo.[f_ArticlesStructure_TypeID](" + Basic.secureInt(Request.Params["StructureID"]) + @")
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        if (!Basic.f_DS_isEmpty(DS)
            && Convert.ToInt32(DS.Tables[0].Rows[0][0])==254)
        {
            ui_Mark.Visible = false;
        }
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
        
        string str_SQL = "";

        string str_Type_ID = ddl_Type_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Type_ID.SelectedValue) : "NULL";
        string str_ArticleStructure_ID = Basic.secureInt(Request.Params["StructureID"]);
        string str_Mark = txt_Mark.Text.Trim() != "" ? Basic.secureInt(txt_Mark.Text) : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";


        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[Questions] )
                                                    )+1 

                            INSERT INTO [dbo].[Questions]
                                ([ID]
                                ,[Quiz_ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ,dbo.[f_ArticleStructure_QuizID](" + str_ArticleStructure_ID + @")
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[Questions]
                                                WHERE   [Quiz_ID]=dbo.[f_ArticleStructure_QuizID](" + str_ArticleStructure_ID + @")     )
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
                            UPDATE  [dbo].[Questions]
                            SET     [Type_ID] = " + str_Type_ID + @"
                                    ,[Mark] = " + str_Mark + @"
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
                            WHERE   [rel_Type] in (141,142) and 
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
                        ,141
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
                        ,142
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        #region Questions_Options
        if (ddl_Type_ID.SelectedValue.Trim() != hdn_Type_ID.Text.Trim())
        {
            str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Questions_Options]
                            WHERE   [Question_ID]=@ID and 
                                    [isSystem]=1

                    ";
            if (ddl_Type_ID.SelectedValue.Trim() != "1")
            {
                str_SQL += @"

                            DELETE 
                            FROM    [dbo].[Questions_Options]
                            WHERE   [Question_ID]=@ID and 
                                    [isSystem] is NULL


                            INSERT INTO [dbo].[Questions_Options]
                                ([ID]
                                ,[Question_ID]
                                ,[Order]
                                ,[isCorrect]
                                ,[isSystem]
                                ,[isActive])
                            VALUES
                                (dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[Questions_Options] )
                                                 )+1 
                                ,@ID
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[Questions_Options]
                                                WHERE   [Question_ID]=@ID           )
                                                 )+1
                                ,NULL
                                ,1
                                ,1)

                        ";
            }
        }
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
        str_SQL += @"       SELECT      [ID]                       ";
        str_SQL += "                    ,dbo.[f_Questions_Title]([ID]," + config_Lang_ID.ToString() + ") as [Title]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Questions_Title]([ID]," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Questions_Description]([ID]," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[Type_ID]
                                        ,[Quiz_ID]
                                        ,[Mark]
                                        ,[Order]
                                        ,[isActive]
                            FROM        [dbo].[Questions]
                            WHERE       [ID]=" + Basic.secureInt(Request.Params["ID"]);
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            ddl_Type_ID.SelectedValue = row["Type_ID"] != Convert.DBNull ? row["Type_ID"].ToString() : ddl_Type_ID.Items[0].Value;
            hdn_Type_ID.Text = ddl_Type_ID.SelectedValue;
            txt_Mark.Text = row["Mark"] != Convert.DBNull ? row["Mark"].ToString() : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);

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

            if (!Basic.isNULL(row["isActive"]))
            {
                ui_Title_Nav.Visible = true;
                lbl_Title_isNew.Visible = false;
                lbl_Title_isEdit.Visible = true;
                lnk_Title_Nav.InnerText = row["Title"].ToString();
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

                DECLARE @ID as bigint
                SET @ID = " + Basic.secureInt(hdn_ID.Text) + @"

                DELETE  
                FROM    [dbo].[Questions] 
                WHERE   [ID]= @ID

                                    ");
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
