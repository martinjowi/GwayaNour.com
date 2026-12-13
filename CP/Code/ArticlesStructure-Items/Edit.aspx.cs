using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ArticlesStructureItems_Edit : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            Response.Redirect("../Home/");
        }
        #endregion

        f_Check_isLoggedIn();

        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();
            
            WUC_Edit1.LoadAll(Request.Params["ArticleID"], Request.Params["StructureID"], null,1);
            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                lbl_Title_isEdit.Visible = true;
                WUC_Edit1.LoadAll(null, null, Request.Params["ID"], null);
                if (!WUC_Edit1.bool_isNew)
                {
                    ui_Title_Nav.Visible = true;
                    lnk_Title_Nav.InnerText = !string.IsNullOrEmpty(WUC_Edit1.str_Title) ? WUC_Edit1.str_Title : "<";
                    lbl_Title_isEdit.Visible = true;
                    lbl_Title_isNew.Visible = false;
                }
                f_GetIDret();
            }
            else
            {
                lbl_Title_isNew.Visible = true;
                WUC_Edit1.InsertNew();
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
        /*
        lnk_header_Articles.HRef = "../Articles/"
            + (DS.Tables[0].Rows[0][1] != Convert.DBNull ? "?Prnt=" + DS.Tables[0].Rows[0][1].ToString().Replace(",", ";") : "");
         * */
        lnk_header_Articles.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][0].ToString()) ? DS.Tables[0].Rows[0][0].ToString() : "<";
        /*
        lnk_header_ArticlesStructure.HRef = "../ArticlesStructure/?ArticleID=" + Request.Params["ArticleID"];
         * */
        lnk_header_ArticlesStructure.InnerText = DS.Tables[0].Rows[0][2].ToString();
        lnk_header_ArticlesStructure.InnerHtml = !string.IsNullOrEmpty(DS.Tables[0].Rows[0][2].ToString()) ? DS.Tables[0].Rows[0][2].ToString() : "<";
        #endregion
    }

    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }


    protected void btn_Save_Click(object sender, EventArgs e)
    {
        WUC_Edit1.Save();

        //-------------------------------------------------

        f_GoTo_Back(null);
    }


    protected void btn_Delete_Click(object sender, EventArgs e)
    {

        try
        {
            WUC_Edit1.Delete();
            //-----
            f_GoTo_Back(null);
        }
        catch
        {
        }
    }
}
