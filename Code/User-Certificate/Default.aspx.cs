using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserCertificate_Default : __Content
{
    public DataTable DT_UserCertificate = null;
    public DataTable DT_User = null;
    public DataTable DT_Certificate = null;
    public DataTable DT_Stats = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(null, null);

        //------------------------------------------
        
        DataSet DS;
        DS = ref_Basic.DBAcc.DataSetSel(@"


                DECLARE @Lang_ID bigint
                SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

                DECLARE @ID bigint
                SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

                DECLARE @User_ID bigint
                SET @User_ID = dbo.[f_UsersCertificates_UserID](@ID)

                DECLARE @User_MembershipType_ID bigint
                SET @User_MembershipType_ID = dbo.[f_User__Memberships_TypeID](  @User_ID
                                                                                ,GETDATE()
                                                                                ,1          )

                DECLARE @User_OnAt smalldatetime
                SET @User_OnAt=dbo.[OnAt-Now]()

                DECLARE @Certificate_ID bigint
                SET @Certificate_ID = dbo.[f_UsersCertificates_CertificateID](@ID)










                IF(dbo.[f_UsersCertificates_Status](@ID)=1)
                BEGIN
                
                    SET @ID=@ID

                END
                ELSE
                BEGIN

                    SELECT NULL

                    SELECT NULL

                    SELECT NULL

                    SELECT NULL

                    SELECT NULL

                    SELECT NULL

                    SELECT NULL
                
                END












                SELECT  [ID]
                        ,[User_ID]
                        ,[Certificate_ID]
                        ,[On]
                        ,[Status]
                FROM    [dbo].[Users-Certificates]
                WHERE   [Status]=1 and 
                        [ID]=@ID












                SELECT  [ID]
                        ,[Name]
                        ,[Gender]
                        ,[Mobile]
                        ,[Email]
                        ,[Register_On]
                        ,[hasPhoto]
                        ,[Username]
                        ,[Password]
                        ,[isActive]
                FROM    [dbo].[Users]
                WHERE   [ID]=@User_ID









                
                SELECT  [ID]
                        ,dbo.[f_Certificates_Title]([ID],@Lang_ID) as [Title]
                        ,dbo.[f_Certificates_Description]([ID],@Lang_ID) as [Description]
                        ,[hasImage]
                        ,[From_On]
                        ,[To_On]
                        ,[isShowInHP]
                        ,[isActive]
                FROM    [dbo].[Certificates]
                WHERE   [ID]=@Certificate_ID






            





                SELECT   MIN([Users-Articles].[On]) as [Articles_On_MIN]
                        ,MAX([Users-Articles].[On]) as [Articles_On_MAX]
                        ,COUNT(DISTINCT([Users-Articles].Article_ID)) as [Articles_COUNT]
                        ,COUNT([Users-Quizzes].[ID]) as [Quizzes_COUNT]
                        ,SUM(
                            dbo.[int_Nto0](
                                            ( dbo.[f_UsersQuizzes__Mark]([Users-Quizzes].[ID]) * 100 )
                                            / dbo.[f_UsersQuizzes__FullMark]([Users-Quizzes].[ID])
                                          )
                            )
                            / dbo.[int_Nto1](COUNT([Users-Quizzes].[ID])) 
                            as [Mark]
                FROM    (   SELECT  *   
                            FROM    dbo.[Users-Articles] 
                            WHERE   [User_ID]=@User_ID and 
                                    dbo.[f_Articles__BelongsToCertificate](  [Article_ID]
                                                                            ,@Certificate_ID
                                                                            ,@User_ID
                                                                            ,@User_MembershipType_ID
                                                                            ,@User_OnAt                 )=1     ) AS [Users-Articles] 
                        INNER JOIN (    SELECT  *   
                                        FROM    dbo.[Users-Quizzes]
                                        WHERE   [isPassed]=1 and 
                                                [User_ID]=@User_ID and 
                                                dbo.[f_Quizzes_isQuiz]([Quiz_ID])=1     ) AS [Users-Quizzes] 
                            ON dbo.f_Quizzes__BelongsToArticle([Users-Quizzes].Quiz_ID, [Users-Articles].Article_ID) = 1


                                        ");

        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DT_UserCertificate = DS.Tables[0];
        }

        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            DT_User = DS.Tables[1];
        }

        if (!Basic.f_DS_isEmpty(DS, 2))
        {
            DT_Certificate = DS.Tables[2];
        }

        if (!Basic.f_DS_isEmpty(DS, 3))
        {
            DT_Stats = DS.Tables[3];
        }

    }
}