using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class AppMaster : BASE_MasterPage
{
    public Basic_Common ref_Basic_Common = new Basic_Common();

    public bool var_IsLoggedIn = false;
    public object var_UserName = null;
    public object var_UserCoins = 0;
    /* Level avatar SVG fetched by the parent ~/MasterPage.master */
    public object var_Avatar
    {
        get { return Master is global::MasterPage ? ((global::MasterPage)Master).var_Avatar : null; }
    }
    public string var_HomeURL = "~/ar/Home/";
    public string var_AccountURL = "~/ar/User-Info/";

    public bool var_IsHome = false;
    public bool var_IsAccount = false;
    public bool var_IsCoins = false;
    public bool var_IsCategories = false;
    public bool var_IsCategoriesPage = false;
    public bool var_IsAbout = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
        Load();
    }

    public void Load()
    {
        var_IsLoggedIn = ref_Basic_Common.f_isLoggedIn(false);

        if (var_IsLoggedIn)
        {
            var_UserName = ref_Basic_Common.f_loggedUser_Name();

            if (!Basic.isNULL(config_User_ID))
            {
                DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                        SELECT  dbo.[int_Nto0]([Coins]) as [Coins]
                        FROM    [dbo].[Users]
                        WHERE   [ID]=" + Basic.secureInt(config_User_ID));

                if (!Basic.f_DS_isEmpty(DS))
                {
                    var_UserCoins = DS.Tables[0].Rows[0]["Coins"];
                }
            }
        }

        string strUrl = (Request.RawUrl ?? "").ToLower();
        var_IsHome = strUrl.IndexOf("/home/") >= 0;
        var_IsAccount = strUrl.IndexOf("/user-info/") >= 0;
        var_IsCoins = strUrl.IndexOf("/coins/") >= 0;
        var_IsCategoriesPage = strUrl.IndexOf("/categories/") >= 0;
        var_IsCategories = var_IsCategoriesPage
                        || strUrl.IndexOf("/list-carousel/") >= 0
                        || strUrl.IndexOf("/list-grid/") >= 0
                        || strUrl.IndexOf("/list-details/") >= 0;
        var_IsAbout = strUrl.IndexOf("/about%20us/") >= 0 || strUrl.IndexOf("/about us/") >= 0;

        LoadCategoryMenu();
    }

    /* Preserve the legacy category hierarchy menu (published HTML / Publisher.formHTML_MenuCategories)
       so the drawer can navigate the full categories tree. */
    private void LoadCategoryMenu()
    {
        string str_CatIDs = "";
        string str_ArticleID = Basic.f_URL_getParam(Request.RawUrl, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(Request.RawUrl, "CategoryID");

        DataSet DS = null;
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

        // Get Published HTML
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
            // Create published HTML
            str_Menu_Upper = (new Publisher()).formHTML_MenuCategories(config_Lang_ID, config_MembershipType_ID);
        }

        if (!string.IsNullOrEmpty(str_Menu_Upper))
        {
            // Mark current category and its parent chain
            foreach (string CatID in str_CatIDs.Split(new char[] { ',' }))
            {
                string cleanID = CatID.Trim();
                if (!string.IsNullOrEmpty(cleanID))
                    str_Menu_Upper = str_Menu_Upper.Replace("__" + cleanID + "-_current__", "-_current is-current");
            }

            // Category links are stored relative to /ar/<Page>/; make them root-relative
            str_Menu_Upper = str_Menu_Upper.Replace("href='../", "href='" + ResolveUrl("~/ar/"));
        }
    }
}
