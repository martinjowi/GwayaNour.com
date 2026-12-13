using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserCertificates_Default : __UserCP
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



                SELECT      dbo.[Certificates].*, 
                            [Users-Certificates].*,
                            dbo.[f_Certificates_Title]([ID],@Lang_ID) as [Title],
                            dbo.[f_Certificates_Description]([ID],@Lang_ID) as [Description]
                FROM        dbo.Certificates 
                            INNER JOIN (    SELECT   [ID] as [UsersCertificates_ID]
                                                    ,[Certificate_ID]
                                                    ,[On] as [UsersCertificates_On]
                                                    ,[Status]
                                            FROM    [dbo].[Users-Certificates]
                                            WHERE   [User_ID]=@ID                           ) AS [Users-Certificates]
                                ON dbo.[Certificates].[ID] = [Users-Certificates].[Certificate_ID]
                ORDER BY    [UsersCertificates_On] desc






                EXECUTE dbo.[sp_Alerts__setSeen]    3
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