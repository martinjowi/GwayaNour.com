using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_MembershipsTypes_Edit : BASE_AdminPage
{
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
                ((Label)cph.FindControl("lbl_Name_LangName_" + i.ToString())).Text = DR["Name"].ToString() ;
                ((Label)cph.FindControl("hdn_Name_LangID_" + i.ToString())).Text = DR["ID"].ToString();
                ((TextBox)cph.FindControl("txt_Name_" + i.ToString())).Attributes["placeholder"] += "(" + DR["Name"].ToString() + ")";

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

        str_SQL+=@"
                    DECLARE @ID as bigint
                ";
        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](2,
                                            ( SELECT MAX([ID]) FROM [dbo].[Memberships_Types] )
                                                    )+1 

                            INSERT INTO [dbo].[Memberships_Types]
                                ([ID]
                                ,[Order])
                            VALUES
                                (@ID
                                ,dbo.[int_NtoMin](2,
                                            (   SELECT  MAX([Order]) 
                                                FROM    [dbo].[Memberships_Types]   )
                                                 )+1) 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        string str_isNeedApproval = cb_isNeedApproval.Checked ? "1" : "NULL";
        string str_Period = txt_Period.Text.Trim() != "" ? Basic.secureInt(txt_Period.Text) : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL += @"

                            UPDATE  [dbo].[Memberships_Types]
                            SET     [isNeedApproval] = " + str_isNeedApproval + @"
                                    ,[Period] = " + str_Period + @"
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
                            WHERE   [rel_Type] in (131,132) and 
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
                        ,131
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
                        ,132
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
        str_SQL += "                    ,dbo.[f_MembershipsTypes_Name]([ID]," + config_Lang_ID.ToString() + @") as [Name]       ";
        foreach (DataRow DR in DS_Langs.Tables[0].Rows)
        {
            str_SQL += "                ,dbo.[f_MembershipsTypes_Name]([ID]," + DR[0].ToString() + @") as [Name_" + DR[0].ToString() + "]       ";
            str_SQL += "                ,dbo.[f_MembershipsTypes_Description]([ID]," + DR[0].ToString() + @") as [Description_" + DR[0].ToString() + "]       ";
        }
        str_SQL += @"                   ,[isNeedApproval]
                                        ,[Period]
                                        ,[isActive]
                            FROM        [dbo].[Memberships_Types] 
                            WHERE       [ID]=" + Basic.secureInt(Request.Params["ID"]);
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";
            ui_Title_Nav.Visible = true;
            lnk_Title_Nav.InnerText = row["Name"].ToString();

            cb_isNeedApproval.Checked = row["isNeedApproval"] != Convert.DBNull && Convert.ToBoolean(row["isNeedApproval"]) ? true : false;
            txt_Period.Text = row["Period"] != Convert.DBNull ? row["Period"].ToString() : "";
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
                                                FROM    [dbo].[Memberships_Types] 
                                                WHERE   [ID]=" + Basic.secureInt(hdn_ID.Text) + @" 

                                    ") ;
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
