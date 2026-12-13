using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_Module_Default : BASE_AdminPage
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
            LoadLanguages();
            GetData();
        }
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

        string str_Parent_Category_ID = "NULL";
        
        //lbl_msg.Text = "";

        string str_SQL = "";


        string str_TimeCorrection = !string.IsNullOrEmpty(txt_TimeCorrection.Text) ? Basic.secureInt(txt_TimeCorrection.Text) : "NULL";
        string str_Quiz_bonusTrials_exp = !string.IsNullOrEmpty(txt_Quiz_bonusTrials_exp.Text) ? Basic.secureInt(txt_Quiz_bonusTrials_exp.Text) : "NULL";
        string str_ArticlesPermissions_Period = !string.IsNullOrEmpty(txt_ArticlesPermissions_Period.Text) ? Basic.secureInt(txt_ArticlesPermissions_Period.Text) : "NULL";
        string str_ForeColorLight = !string.IsNullOrEmpty(txt_ForeColorLight.Text) ? "'" + Basic.secureStr(txt_ForeColorLight.Text) + "'" : "NULL";
        string str_ForeColorDark = !string.IsNullOrEmpty(txt_ForeColorDark.Text) ? "'" + Basic.secureStr(txt_ForeColorDark.Text) + "'" : "NULL";
        string str_BackColorLight = !string.IsNullOrEmpty(txt_BackColorLight.Text) ? "'" + Basic.secureStr(txt_BackColorLight.Text) + "'" : "NULL";
        string str_BackColorDark = !string.IsNullOrEmpty(txt_BackColorDark.Text) ? "'" + Basic.secureStr(txt_BackColorDark.Text) + "'" : "NULL";
        
        str_SQL += @"
                            UPDATE  [dbo].[Modules]
                            SET     [TimeCorrection] = "+str_TimeCorrection+@"
                                    ,[Quiz_bonusTrials_exp] = "+str_Quiz_bonusTrials_exp+@"
                                    ,[ArticlesPermissions_Period] = "+str_ArticlesPermissions_Period+@"
                                    ,[ForeColor-Light] = "+str_ForeColorLight+@"
                                    ,[ForeColor-Dark] = "+str_ForeColorDark+@"
                                    ,[BackColor-Light] = "+str_BackColorLight+@"
                                    ,[BackColor-Dark] = "+str_BackColorDark+@"

                    ";

        #region Photos
        #region BrowserIcon
        if (file_BrowserIcon.PostedFile != null && file_BrowserIcon.PostedFile.ContentLength > 0)
        {
            file_BrowserIcon.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/_/icon/") + "_.png");
        }
        #endregion
        #region HeaderLogo_EN
        if (file_HeaderLogo_EN.PostedFile != null && file_HeaderLogo_EN.PostedFile.ContentLength > 0)
        {
            file_HeaderLogo_EN.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/en/Logo-Header/") + "_.png");
        }
        #endregion
        #region HeaderLogo_AR
        if (file_HeaderLogo_AR.PostedFile != null && file_HeaderLogo_AR.PostedFile.ContentLength > 0)
        {
            file_HeaderLogo_AR.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/ar/Logo-Header/") + "_.png");
        }
        #endregion
        #region FooterLogo_EN
        if (file_FooterLogo_EN.PostedFile != null && file_FooterLogo_EN.PostedFile.ContentLength > 0)
        {
            file_FooterLogo_EN.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/en/Logo-Footer/") + "_.png");
        }
        #endregion
        #region FooterLogo_AR
        if (file_FooterLogo_AR.PostedFile != null && file_FooterLogo_AR.PostedFile.ContentLength > 0)
        {
            file_FooterLogo_AR.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/ar/Logo-Footer/") + "_.png");
        }
        #endregion
        #region LoadingLogo_EN
        if (file_LoadingLogo_EN.PostedFile != null && file_LoadingLogo_EN.PostedFile.ContentLength > 0)
        {
            file_LoadingLogo_EN.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/en/Logo-Loading/") + "_.png");
        }
        #endregion
        #region LoadingLogo_AR
        if (file_LoadingLogo_AR.PostedFile != null && file_LoadingLogo_AR.PostedFile.ContentLength > 0)
        {
            file_LoadingLogo_AR.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/ar/Logo-Loading/") + "_.png");
        }
        #endregion
        #region LogoAdmin_EN
        if (file_LogoAdmin_EN.PostedFile != null && file_LogoAdmin_EN.PostedFile.ContentLength > 0)
        {
            file_LogoAdmin_EN.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/en/Logo-Admin/") + "_.png");
        }
        #endregion
        #region LooAdmin_AR
        if (file_LogoAdmin_AR.PostedFile != null && file_LogoAdmin_AR.PostedFile.ContentLength > 0)
        {
            file_LogoAdmin_AR.PostedFile.SaveAs(Request.MapPath("../../../CONFIG/ar/Logo-Admin/") + "_.png");
        }
        #endregion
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
                            WHERE   [rel_Type] in (201,202) and 
                                    [rel_ID]=1 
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
                        ,201
                        ,1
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
                        ,202
                        ,1
                        ,N'" + Basic.secureStr(((TextBox)cph.FindControl("txt_Description_" + i.ToString())).Text) + @"')

                            ";
                }
            }
            #endregion
        }
        #endregion

        ref_Basic.DBAcc.CommandExc(str_SQL);
        str_SQL = "";

        //-------------------------------------------------

        Response.Redirect(Request.RawUrl);
    }

    public void GetData()
    {
        DataSet DSSelectA = new DataSet();
        DataSet DS;
        //lbl_msg.Text = "";

        #region Photos
        img_BrowserIcon.ImageUrl = "../../../CONFIG/_/icon/_.png";
        img_HeaderLogo_EN.ImageUrl = "../../../CONFIG/en/Logo-Header/_.png";
        img_HeaderLogo_AR.ImageUrl = "../../../CONFIG/ar/Logo-Header/_.png";
        img_FooterLogo_EN.ImageUrl = "../../../CONFIG/en/Logo-Footer/_.png";
        img_FooterLogo_AR.ImageUrl = "../../../CONFIG/ar/Logo-Footer/_.png";
        img_LoadingLogo_EN.ImageUrl = "../../../CONFIG/en/Logo-Loading/_.png";
        img_LoadingLogo_AR.ImageUrl = "../../../CONFIG/ar/Logo-Loading/_.png";
        img_LogoAdmin_EN.ImageUrl = "../../../CONFIG/en/Logo-Admin/_.png";
        img_LogoAdmin_AR.ImageUrl = "../../../CONFIG/ar/Logo-Admin/_.png";
        #endregion

        #region Get Langs
        DataSet DS_Langs = ref_Basic.DBAcc.DataSetSel(@" 

            SELECT  [ID]
            FROM    [dbo].[Languages]
            WHERE   [isActive]=1

                                                        ");
        #endregion

        string str_SQL = "";
        str_SQL += @"       

                            SELECT  [TimeCorrection]
                                    ,[Quiz_bonusTrials_exp]
                                    ,[ArticlesPermissions_Period]
                                    ,[ForeColor-Light]
                                    ,[ForeColor-Dark]
                                    ,[BackColor-Light]
                                    ,[BackColor-Dark]

                    ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_Modules_Title](1," + DR[0].ToString() + ") as [Title_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_Modules_Description](1," + DR[0].ToString() + ") as [Description_" + DR[0].ToString() + "]       ";
        }
            str_SQL+=@"
                            FROM    [dbo].[Modules]

                    ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            txt_TimeCorrection.Text = row["TimeCorrection"] != Convert.DBNull ? row["TimeCorrection"].ToString() : "";
            txt_Quiz_bonusTrials_exp.Text = row["Quiz_bonusTrials_exp"] != Convert.DBNull ? row["Quiz_bonusTrials_exp"].ToString() : "";
            txt_ArticlesPermissions_Period.Text = row["ArticlesPermissions_Period"] != Convert.DBNull ? row["ArticlesPermissions_Period"].ToString() : "";
            txt_ForeColorLight.Text = row["ForeColor-Light"] != Convert.DBNull ? row["ForeColor-Light"].ToString() : "";
            txt_ForeColorDark.Text = row["ForeColor-Dark"] != Convert.DBNull ? row["ForeColor-Dark"].ToString() : "";
            txt_BackColorLight.Text = row["BackColor-Light"] != Convert.DBNull ? row["BackColor-Light"].ToString() : "";
            txt_BackColorDark.Text = row["BackColor-Dark"] != Convert.DBNull ? row["BackColor-Dark"].ToString() : "";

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



}
