using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserArticlesRead_Default : __UserCP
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
                            ,[Category_ID]
                            ,[Parent_ID]
                            ,MAX([UsersArticles_On]) as [UsersArticles_On]
                            ,dbo.[f_Categories_FullName](
                                        dbo.[f_Articles__CategoryID](   [ID]
                                                                        ,[Category_ID]
                                                                        ,[Parent_ID]
                                                                        ,1
                                                                        ,999            )
                                        ,@Lang_ID
                                                        ) as [Category_FullName]
                            ,dbo.[f_Articles_Title](    [ID]
                                                        ,@Lang_ID   ) as [Title]
                            ,dbo.[f_Articles_Description](  [ID]
                                                            ,@Lang_ID   ) as [Description]
                FROM        dbo.Articles 
                            INNER JOIN (    SELECT  [Article_ID]
                                                    ,[On] as [UsersArticles_On]
                                            FROM    [dbo].[Users-Articles]
                                            WHERE   [User_ID]=@ID           ) AS [Users-Articles]
                                ON dbo.Articles.ID = [Users-Articles].[Article_ID]
                GROUP BY    [ID]
                            ,[Category_ID]
                            ,[Parent_ID]
                ORDER BY    [UsersArticles_On] desc


                                        ");

        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DT_Data = DS.Tables[0];
        }
    }
}