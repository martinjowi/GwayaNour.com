using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class WUC_UserAlerts : BASE_UserControl
{
    public DataTable DT_UserAlerts_Types = null;
    public DataTable DT_UserAlerts_Values = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        ref_Basic = new Basic();
        formUserAlerts();
    }

    protected void formUserAlerts()
    {
        Basic_Common ref_BasicCommon = new Basic_Common();

        //-------------

        if (!ref_BasicCommon.f_isLoggedIn(false))
        {
            return;
        }

        //xxxxxxxxxxxxxxx

        DataSet DS;
        DS = ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Lang_ID as bigint
                    SET @Lang_ID = " + Basic.secureInt(Basic.f_getLangID_FromSymbol(Basic.f_URL_getLangSymbol(Request.RawUrl))) + @"

                    DECLARE @User_ID bigint
                    SET @User_ID=" + (!Basic.isNULL(ref_BasicCommon.f_loggedUser_ID()) ? Basic.secureInt(ref_BasicCommon.f_loggedUser_ID()) : "NULL") + @"

                    DECLARE @User_MembershipType_ID bigint
                    SET @User_MembershipType_ID=" + (!Basic.isNULL(ref_BasicCommon.f_loggedUser_MembershipTypeID()) ? Basic.secureInt(ref_BasicCommon.f_loggedUser_MembershipTypeID()) : "NULL") + @"

                    DECLARE @User_OnAt smalldatetime
                    SET @User_OnAt=dbo.[OnAt-Now]()



                    SELECT      [ID]
                                ,dbo.[f_AlertsTypes_Title]([ID],@Lang_ID) as [Title]
                                ,[SVG]
                    FROM        [dbo].[AlertsTypes]
                    ORDER BY    [ID] asc






                    SELECT      dbo.[f_Alerts__COUNT](  1
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [Memberships],
                                dbo.[f_Alerts__COUNT](  2
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [ContentPermissions],
                                dbo.[f_Alerts__COUNT](  3
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [Certificates],
                                dbo.[f_Alerts__COUNT](  4
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [EnquiriesResult],
                                dbo.[f_Alerts__COUNT](  5
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [QuizResult],
                                dbo.[f_UsersQuizzes__User_currID](  NULL
                                                                    ,@User_ID
                                                                    ,@User_MembershipType_ID    ) as [Current quiz],
                                dbo.[f_UsersArticles__currID]   (   @User_ID    ) as [Current article],
                                dbo.[f_User__AlertsCount__ArticlesPermissions_criticalToOn](    @User_ID    ) as [ArticlesPermissions_criticalToOn],
                                dbo.[f_Alerts__COUNT](  9
                                                        ,@User_ID
                                                        ,NULL
                                                        ,12
                                                        ,NULL   ) as [QuizRedoRequests]



                                        ");

        DT_UserAlerts_Types = DS.Tables[0];
        DT_UserAlerts_Values = DS.Tables[1];
    }
}