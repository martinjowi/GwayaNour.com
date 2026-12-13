using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserEnquiries_Default : __UserCP
{
    public DataTable DT_Data = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(null, null);

        //------------------------------------------
        
        DataSet DS;
        DS = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @ID bigint
                SET @ID=" + Basic.secureInt(ref_Basic_Common.f_loggedUser_ID()) + @"

                DECLARE @Lang_ID bigint
                SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"



                SELECT      [ID]
                            ,[Quiz_ID]
                            ,dbo.[f_Quizzes_Title](     [Quiz_ID]
                                                        ,@Lang_ID   ) as [Quiz_Title]
                            ,[OnAt]
                            ,[Duration]
                            ,[Status]
                            ,[isPassed]
                            ,dbo.[f_Categories_FullName](
                                    dbo.[f_Articles__CategoryID](   [Article_ID]
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,0
                                                                    ,999        )
                                    ,@Lang_ID
                                                        ) as [Category_FullName]
                            ,dbo.[f_Articles_FullTitle](    [Article_ID]
                                                            ,@Lang_ID       ) as [Article_FullTitle]
                FROM        (
                                SELECT  *
                                        ,dbo.[f_ArticlesStructure_ArticleID](
                                                dbo.[f_Quizzes_ArticleStructureID]([Quiz_ID])
                                                                            ) as [Article_ID]
                                FROM    [dbo].[Users-Quizzes]
                                WHERE   [Status]=1 and 
                                        dbo.[f_Quizzes_isQuiz]([Quiz_ID])=0 and 
                                        [User_ID]=@ID
                            ) AS [_]








                EXECUTE dbo.[sp_Alerts__setSeen]    4
                                                    ,@ID
                                                    ,-1
                                                    ,NULL


                                        ");

        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DT_Data = DS.Tables[0];
        }
    }
}