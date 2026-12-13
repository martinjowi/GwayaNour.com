using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CertificatesDetails_Default : __Content
{
    public DataRow ival_DR = null;
    public object[][] arr_Sections_UIvars;
    public string str_Articles = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
    }

    public void formContent()
    {
        string str_CatIDs = "";


        //----------------------
        string str_URL = Request.RawUrl;

        string str_ArticleID = Basic.f_URL_getParam(str_URL, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(str_URL, "CategoryID");
        string str_Srch = HttpContext.Current.Server.UrlDecode(Basic.f_URL_getParam(str_URL, "Srch"));
        //---------------------


        string str_SQL = "";
        DataSet DS = null;

        #region DATA
        str_SQL += @"

            DECLARE @ID bigint
            SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        
        #region CustomSlots
        str_SQL += @"


            SELECT      [ID]
                        ,dbo.[f_CustomSlots_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                        ,dbo.[f_CustomSlots_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                        ,[HP_hasBGImage]
                        ,[HP_BackColor]
                        ,[HP_ForeColor]
                        ,[isActive]
            FROM        [dbo].[CustomSlots]
            WHERE       [ID]=12
            ORDER BY    [Order] asc   

                    ";
        #endregion
        
        #region Certificates
        str_SQL += @"

            SELECT      [ID],
                        [hasImage],
                        dbo.[f_Certificates_Title]([ID],@Lang_ID) as [Title],
                        dbo.[f_Certificates_Description]([ID],@Lang_ID) as [Description],
                        dbo.[f_Certificates_Content]([ID],@Lang_ID) as [Content],
                        dbo.[F_CertificatesMemberships__SUM_Names]([ID],@Lang_ID,999) as [Memberships],
                        dbo.[f_CertificatesArticles__COUNT]([ID]) as [Articles],
                        dbo.[f_CertificatesQuizzes__COUNT]([ID]) as [Quizzes]
            FROM        [dbo].[Certificates]
            WHERE       [ID]=@ID and 
                        dbo.[f_Certificates__isShow](   [ID]
                                                        ,[From_On]
                                                        ,[To_On]
                                                        ,[isActive]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt                )>=0

                    ";
        #endregion


        #region Articles
        str_SQL += @"

            SELECT      *,
                        dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title],
                        dbo.[f_Articles_Description]([ID],@Lang_ID) as [Description],
                        dbo.[f_Classifications_FullName]([Classification_ID],@Lang_ID) as [Title2],
                        dbo.[f_Classifications_hasImage]([Classification_ID]) as [Classification_hasImage],
                        dbo.[f_CategoriesTypes_ListIconSVG] (
                                dbo.[f_Categories_TypeID]([_Category_ID])
                                                            ) as [ListIcon_SVG],
                        dbo.[f_Categories_FullName]([_Category_ID],@Lang_ID) as [subTitle],
                        dbo.[f_Articles__LinkURL]([ID]) as [Link_URL],
                        dbo.[f_Articles__LinkTarget]([ID]) as [Link_Target],
                        0 as [*Type]
            FROM        (
                            SELECT      *,
                                        dbo.[f_Articles__CategoryID]([ID],[Category_ID],[Parent_ID],1,999) as [_Category_ID],
                                        dbo.[f_Articles__ClassificationID]([ID]) as [Classification_ID],
                                        dbo.[f_Articles__isShow](   [ID]
                                                                    ,[From_OnAt]
                                                                    ,[To_OnAt]
                                                                    ,[Status]
                                                                    ,[Category_ID]
                                                                    ,[Parent_ID]
                                                                    ,[isActive]
                                                                    ,[Order]
                                                                    ,1
                                                                    ,@User_ID
                                                                    ,@User_MembershipType_ID
                                                                    ,@User_OnAt
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,NULL                       ) as [isShow]
                            FROM        (
                                            SELECT  *
                                            FROM    [dbo].[Articles]
                                                    INNER JOIN (    SELECT  [Article_ID]
                                                                            ,[Order] as [__Order]
                                                                    FROM    [dbo].[Certificates-Articles]
                                                                    WHERE   [Certificate_ID]=@ID            ) AS [Certificates-Articles]
                                                        ON [dbo].[Articles].[ID] = [Certificates-Articles].[Article_ID]
                                        ) AS [_]
                        ) AS [_]
            WHERE       [isShow]>-10
            ORDER BY    [__Order] asc 

                    ";
        #endregion
        

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion





        #region Form CustomSlots
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            arr_Sections_UIvars = new object[50][];
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])] = new object[5];
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][0] = !Basic.isNULL(DR["Title"]) ? DR["Title"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][1] = !Basic.isNULL(DR["Description"]) ? DR["Description"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][2] = !Basic.isNULL(DR["HP_ForeColor"]) ? DR["HP_ForeColor"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][3] = !Basic.isNULL(DR["HP_BackColor"]) ? DR["HP_BackColor"].ToString() : null;
                arr_Sections_UIvars[Convert.ToInt32(DR["ID"])][4] = Basic.bool_isTrue(DR["HP_hasBGImage"]) ? 1 : 0;
            }
        }
        #endregion

        #region Form Certificates
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            ival_DR = DS.Tables[1].Rows[0];
        }
        #endregion

        #region Form Videos
        if (!Basic.f_DS_isEmpty(DS, 2))
        {
            str_Articles = "";
            foreach (DataRow DR in DS.Tables[2].Rows)
            {
                str_Articles += Basic_Common.HTMLvals(
                                            Structure_itemHTML(27),
                                            DR,
                                            config_Lang_Symb,
                                            config_LTR
                                                    );
            }
        }
        #endregion
        
    }
}