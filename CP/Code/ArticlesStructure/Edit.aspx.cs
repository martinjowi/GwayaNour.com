using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ArticlesStructure_Edit : BASE_AdminPage
{
    public string ival_Nav_Articles = null;
    public string str_FilesFolder = "../../../Photos/Articles";
    public void Page_Load(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";    
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();


            WUC_Edit1.LoadAll(Request.Params["ArticleID"], null, 1);

            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                lbl_Title_isEdit.Visible = true;
                WUC_Edit1.LoadAll(null, Request.Params["ID"], null);
                if (!WUC_Edit1.bool_isNew)
                {
                    ui_Title_Nav.Visible = true;
                    lnk_Title_Nav.InnerText = !string.IsNullOrEmpty(WUC_Edit1.str_Title)?WUC_Edit1.str_Title:"<";
                    lbl_Title_isEdit.Visible = true;
                    lbl_Title_isNew.Visible = false;
                }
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
        DataSet DS;

        if (f_URL_Back_nav() != null)
            lnk_Back_nav.HRef = f_URL_Back_nav();

        if (f_URL_Back_btn() != null)
            lnk_Back_btn.HRef = f_URL_Back_btn();

        #region Set Articles Nav
        string str_Article_ID = null;
        if (string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
        }
        else
        {
            if (Request.Params["ArticleID"].IndexOf(";") > 0)
            {
                str_Article_ID = Request.Params["ArticleID"].Remove(0, Request.Params["ArticleID"].LastIndexOf(";") + 1);
            }
            else
            {
                str_Article_ID = Request.Params["ArticleID"];
            }
            /////////////////////////////
            DS = ref_Basic.DBAcc.DataSetSel("SELECT dbo.[f_Articles_FullTitle](" + str_Article_ID + @"," + config_Lang_ID.ToString() + @")");
            if (!Basic.f_DS_isEmpty(DS))
            {
                ival_Nav_Articles = "";
                int i = 0;
                foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
                {
                    i++;
                    ival_Nav_Articles += "<li " + (i == DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length ? " Xonclick=\"document.location='../Articles/?Prnt=" + str_Article_ID + "'\"" : "") + "><a>" + str + "</a></li>";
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

    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }
}
