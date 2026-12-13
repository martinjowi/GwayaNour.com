using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserContentPermissions_Default : __UserCP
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
                            ,[Article_ID]
                            ,dbo.[f_Articles_FullTitle]([Article_ID],@Lang_ID) as [Articles_FullTitle]
                            ,dbo.[f_Categories_FullName]([Articles__CategoryID],@Lang_ID) as [Article__Category_FullName]
                            ,[User_ID]
                            ,[On]
                            ,[Class_ID]
                            ,[Status]
                            ,dbo.[f_ArticlesPermissions__FromOn](   [ID]
                                                                    ,[Article_ID]
                                                                    ,[User_ID]
                                                                    ,[On]
                                                                    ,[Class_ID]
                                                                    ,[Status]
                                                                    ,[From_On]
                                                                    ,[To_On]
                                                                    ,1              ) as [From_On]
                            ,dbo.[f_ArticlesPermissions__ToOn](     [ID]
                                                                    ,[Article_ID]
                                                                    ,[User_ID]
                                                                    ,[On]
                                                                    ,[Class_ID]
                                                                    ,[Status]
                                                                    ,[From_On]
                                                                    ,[To_On]
                                                                    ,1              ) as [To_On]
                FROM        (
                                SELECT  *
                                        ,dbo.[f_Articles__CategoryID](  [Article_ID]
                                                                        ,NULL
                                                                        ,NULL
                                                                        ,0
                                                                        ,999        ) as [Articles__CategoryID]
                                FROM    [dbo].[Articles_Permissions]
                            ) AS [_]
                WHERE       [User_ID]=@ID
                ORDER BY    [On] desc








                EXECUTE dbo.[sp_Alerts__setSeen]    2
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