using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserAccount_Default : __UserCP
{
    public DataTable DT_Info=null;
    public DataTable DT_Memberships=null;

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
                        ,dbo.[f_User_Memberships_TypeID]([ID]) as [Memberships_TypeID]
                        ,dbo.[f_UsersUpdates__COUNT]([ID]) as [UsersUpdates__COUNT]
                FROM    [dbo].[Users]
                WHERE   [ID]=@ID


                
                SELECT      [ID]
                            ,[Type_ID]
                            ,dbo.[f_MembershipsTypes_Name]([Type_ID],@Lang_ID) as [Title]
                            ,dbo.[f_MembershipsTypes_Description]([Type_ID],@Lang_ID) as [Description]
                            ,[From_On]
                            ,[To_On]
                            ,[isActive]
                FROM        [dbo].[Memberships]
                WHERE       [User_ID]=@ID
                ORDER BY    [From_On] desc,
                            [ID] desc




                EXECUTE dbo.[sp_Alerts__setSeen]    1
                                                    ,@ID
                                                    ,-1
                                                    ,NULL


                                        ");
        
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DT_Info = DS.Tables[0];
        }
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            DT_Memberships = DS.Tables[1];
        }
    }
}