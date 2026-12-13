using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : BASE_MasterPage
{
    public Basic_Common ref_Basic_Common = new Basic_Common();
    Publisher ref_Publisher = new Publisher();

    public DataRow dr_User;
    public object var_Avatar;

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

        #region SQL
        str_SQL = "";
        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(config_Lang_ID) ? Basic.secureInt(config_Lang_ID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        #region Categories
        str_SQL += @"

            SELECT      NULL    

                ";
        #endregion

        #region Social media
        str_SQL += @"

            SELECT      NULL    

                ";
        #endregion

        #region User info
        if (ref_Basic_Common.f_isLoggedIn(false))
        {
            str_SQL += @"

            DECLARE @UserID bigint
            SET @UserID=" + Basic.secureInt(config_User_ID)+ @"

            SELECT  [ID]
                    ,[Coins]
                    ,[Points]
                    ,[isActive]
            FROM    [dbo].[Users]
            WHERE   [ID]=@UserID

            DECLARE @Points bigint
            SET @Points = dbo.[int_Nto0](
                                (
                                    SELECT  [Points]
                                    FROM    [dbo].[Users]
                                    WHERE   [ID]=@UserID
                                )
                                        )


            SELECT      top 1 
                        [iconSVG]
            FROM        [dbo].[Points_Levels]
            WHERE       [Points_From]<=@Points
            ORDER BY    [Points_From] DESC

                    ";
        }
        else
        {
            str_SQL += @"

            SELECT      NULL  

            SELECT      NULL  

                    ";
        }
        #endregion

        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
                
        #region Form User
        if (!Basic.f_DS_isEmpty(DS, 2))
        {
            dr_User = DS.Tables[2].Rows[0];

            if (!Basic.bool_isTrue(dr_User["isActive"]))
                ref_Basic_Common.f_LogOut();

            var_Avatar = DS.Tables[3].Rows[0][0].ToString();
        }
        #endregion





        #region Social media - GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                               12
                                ,0
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            str_SocialInfo = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            str_SocialInfo = ref_Publisher.formHTML_SocialMedia(config_Lang_ID, config_Lang_Symb, config_LTR, config_MembershipType_ID);
        }
        #endregion
    }
}
