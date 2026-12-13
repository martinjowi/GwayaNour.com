using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Languages_Edit : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            f_GoTo_Back(null);
        }
        #endregion


        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            LoadLanguages();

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
                ((Label)cph.FindControl("lbl_Name_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_Name_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cph.FindControl("ui_Shortcut_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_Shortcut_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_Shortcut_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Shortcut_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

                ((HtmlControl)cph.FindControl("ui_NavName_" + i.ToString())).Visible = true;
                ((Label)cph.FindControl("lbl_NavName_LangName_" + i.ToString())).Text = DR["Name"].ToString();
                ((Label)cph.FindControl("hdn_NavName_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_NavName_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";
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

        string str_Parent_Category_ID = "NULL";
        
        //lbl_msg.Text = "";

        string str_SQL = "";

        str_SQL+=@"
                            DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"

                            SET @ID=dbo.[int_NtoMin](1,
                                    (   SELECT MAX([ID]) FROM [dbo].[Languages]     )
                                                    )+1 

                            INSERT INTO [dbo].[Languages]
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

        string str_isShow = cb_isShow.Checked ? "1" : "NULL";
        string str_isDefault = cb_isDefault.Checked ? "1" : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"

                            DECLARE @isDefault as bit
                            SET @isDefault = " + str_isDefault + @"


                            UPDATE  [dbo].[Languages]
                            SET     [isShow] = " + str_isShow + @"
                                    ,[isActive] = " + str_isActive + @"
                                    ,[isDefault] = @isDefault
                            WHERE   [ID] = @ID 


                            IF(@isDefault=1)
                            BEGIN

                                UPDATE  [dbo].[Languages]
                                SET     [isDefault] = NULL
                                WHERE   [ID] <> @ID 

                            END
                        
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
                            WHERE   [rel_Type] in (1,2,3) and 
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
                        ,1
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Text) + @"')

                            ";
            }
            #endregion

            #region Shortcut
            if (((HtmlControl)cph.FindControl("ui_Shortcut_" + i.ToString())).Visible &&
                ((TextBox)cph.FindControl("txt_Shortcut_" + i.ToString())).Text.Trim() != "")
            {
                str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_Shortcut_LangID_" + i.ToString())).Text) + @"
                        ,2
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Shortcut_" + i.ToString())).Text) + @"')

                            ";
            }
            #endregion

            #region NavName
            if (((HtmlControl)cph.FindControl("ui_NavName_" + i.ToString())).Visible &&
                ((TextBox)cph.FindControl("txt_NavName_" + i.ToString())).Text.Trim() != "")
            {
                str_SQL += @"

                    INSERT INTO [dbo].[TXTs]
                        ([Lang_ID]
                        ,[rel_Type]
                        ,[rel_ID]
                        ,[Txt])
                    VALUES
                        (" + Basic.secureInt(((Label)cph.FindControl("hdn_NavName_LangID_" + i.ToString())).Text) + @"
                        ,3
                        ,@ID
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_NavName_" + i.ToString())).Text) + @"')

                            ";
            }
            #endregion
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
        str_SQL += @"       SELECT      [ID]                       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_TXT](1,[ID]," + DR[0].ToString() + ") as [Name_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_TXT](2,[ID]," + DR[0].ToString() + ") as [Shortcut_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_TXT](3,[ID]," + DR[0].ToString() + ") as [NavName_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[isShow]
                                        ,[isDefault]
                                        ,[isActive]
                            FROM        [dbo].[Languages] 
                            WHERE       [ID]=" + Basic.secureInt(Request.Params["ID"]);
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";

            cb_isShow.Checked = row["isShow"] != Convert.DBNull && Convert.ToBoolean(row["isShow"]) ? true : false;
            cb_isDefault.Checked = row["isDefault"] != Convert.DBNull && Convert.ToBoolean(row["isDefault"]) ? true : false;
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
                if (((HtmlControl)cph.FindControl("ui_Shortcut_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_Shortcut_" + i.ToString())).Text = row["Shortcut_" + ((Label)cph.FindControl("hdn_Shortcut_LangID_" + i.ToString())).Text].ToString();
                }
                if (((HtmlControl)cph.FindControl("ui_NavName_" + i.ToString())).Visible)
                {
                    ((TextBox)cph.FindControl("txt_NavName_" + i.ToString())).Text = row["NavName_" + ((Label)cph.FindControl("hdn_NavName_LangID_" + i.ToString())).Text].ToString();
                }
            }
            #endregion
        }
    }

    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }
}
