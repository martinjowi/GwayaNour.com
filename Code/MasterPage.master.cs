using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _MasterPage : BASE_MasterPage
{
    Publisher ref_Publisher = new Publisher();
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
        Load();
    }

    public void Load()
    {
        formContent();
    }

    protected void formContent()
    {
        string str_CatIDs = "";
        string str_SQL = "";

        //----------------------
        string str_URL = Request.RawUrl;

        string str_ArticleID = Basic.f_URL_getParam(str_URL, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(str_URL, "CategoryID");
        string str_Srch = HttpContext.Current.Server.UrlDecode(Basic.f_URL_getParam(str_URL, "Srch"));
        //---------------------


        DataSet DS = null;

        #region Get Categories
        if (!Basic.isNULL(str_ArticleID))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [Category_ID]
                    ,dbo.[f_Categories_ParentIDs]([Category_ID],0) as [Categories_ParentIDs] 
            FROM    (   SELECT  dbo.[f_Articles__CategoryID](   [ID]
                                                                ,[Category_ID]
                                                                ,[Parent_ID]
                                                                ,1
                                                                ,999            ) as [Category_ID]
                        FROM    [dbo].[Articles]
                        WHERE   [ID]=" + Basic.secureInt(str_ArticleID) + @"
                    ) AS [_]

                                        ");
        }
        else if (!Basic.isNULL(str_CategoryID))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  " + Basic.secureInt(str_CategoryID) + @"
                    ,dbo.[f_Categories_ParentIDs](" + Basic.secureInt(str_CategoryID) + @",0) as [Categories_ParentIDs] 

                                        ");
        }
        if (!Basic.f_DS_isEmpty(DS))
        {
            str_CatIDs = DS.Tables[0].Rows[0][0].ToString();
            if (!Basic.isNULL(DS.Tables[0].Rows[0][1]))
                str_CatIDs += "," + DS.Tables[0].Rows[0][1].ToString();
            str_CatIDs = "," + str_CatIDs + ",";
        }
        #endregion

        #region Categories - GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                               11
                                ,0
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            str_Menu_Upper = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            str_Menu_Upper = ref_Publisher.formHTML_MenuCategories(config_Lang_ID, config_MembershipType_ID);
        }
        #endregion

        #region Set Current Categories
        if (!string.IsNullOrEmpty(str_Menu_Upper))
        {
            foreach (string CatID in str_CatIDs.Split(new char[] { ',' }))
            {
                str_Menu_Upper = str_Menu_Upper.Replace("__" + CatID + @"-_current__", "-_current");
            }
        }
        #endregion

        str_Menu_Sticky = str_Menu_Upper;
    }
}
