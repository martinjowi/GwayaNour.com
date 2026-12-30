using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserInfo_Default : __Content
{
    public DataRow DR_MembershipType = null;
    public DataRow DR_UserInfo = null;

    /* Level avatar SVG fetched by ~/MasterPage.master via ~/ar/AppMaster.master */
    public object var_Avatar
    {
        get { return Master is AppMaster ? ((AppMaster)Master).var_Avatar : null; }
    }

    public int ui_RankPosition = 0;
    public string ui_RankTotal = "";
    public int ui_RankProgress = 0;
    public string ui_RankNextText = "";

    protected void Page_Load(object sender, EventArgs e)
    {

        /*
        if (!string.IsNullOrEmpty(Request.Params["infoStatus"])
                && Request.Params["infoStatus"].Trim() == "1")
        {
            Response.Redirect("../");
        }
        */


        //--------------------------------------------------

        string str_SQL = "";
        DataSet DS;

        #region Data

        #region Get MemberchipType
        str_SQL += @"

                    SELECT  [ID]
                    FROM    [dbo].[Memberships_Types]
                    WHERE   [isActive]=1

                    ";
        #endregion

        #region User
        if ((new Basic_Common()).f_isLoggedIn(false))
        {
            str_SQL += @"

                    SELECT  [ID]
                            ,[Name]
                            ,[Gender]
                            ,[Birthdate]
                            ,[Mobile]
                            ,[Email]
                            ,[Address]
                            ,[Register_On]
                            ,[hasPhoto]
                            ,[Username]
                            ,[Password]
                            ,[Coins]
                            ,[Points]
                            ,[isActive]
                    FROM    [dbo].[Users]
                    WHERE   [ID]=" + Basic.secureInt(config_User_ID);

        }
        else
        {
            str_SQL += @"

                    SELECT  NULL

                        ";
        }
        #endregion

        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        #region set UI

        #region MembershipType
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DR_MembershipType = DS.Tables[0].Rows[0];
        }
        #endregion

        #region User Info
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
            DR_UserInfo = DS.Tables[1].Rows[0];
        }
        #endregion

        #endregion

        if (DR_UserInfo != null)
            LoadUserRank(DR_UserInfo["Points"], DR_UserInfo["ID"]);
    }

    // Leaderboard rank: 1 + number of active users with more points (ties broken by older ID).
    // Uses aggregate seeks instead of sorting/ranking the whole Users table.
    private void LoadUserRank(object pointsValue, object userID)
    {
        long points = 0;
        if (pointsValue != null && pointsValue != Convert.DBNull)
        {
            long.TryParse(pointsValue.ToString(), out points);
            if (points < 0) points = 0;
        }

        bool isArabic = (int)config_Lang_ID == 2;
        int rank = 0;
        int totalUsers = 0;
        long topPoints = 0;

        try
        {
            DataSet dsRank = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @Points bigint
                SET @Points = " + Basic.secureInt(points) + @"

                DECLARE @User_ID bigint
                SET @User_ID = " + Basic.secureInt(userID) + @"

                SELECT  (   SELECT  COUNT(*)
                            FROM    [dbo].[Users]
                            WHERE   [isActive] = 1
                                    AND (   [Points] > @Points
                                            OR ( [Points] = @Points AND [ID] < @User_ID ) )
                        ) + 1                                                       AS [Rank]
                        , ( SELECT COUNT(*) FROM [dbo].[Users] WHERE [isActive] = 1 ) AS [TotalUsers]
                        , ISNULL( ( SELECT MAX([Points])
                                    FROM   [dbo].[Users]
                                    WHERE  [isActive] = 1 ), 0 )                    AS [TopPoints]

                                                ");

            if (!Basic.f_DS_isEmpty(dsRank, 0))
            {
                DataRow dr = dsRank.Tables[0].Rows[0];
                if (!Basic.isNULL(dr["Rank"])) int.TryParse(dr["Rank"].ToString(), out rank);
                if (!Basic.isNULL(dr["TotalUsers"])) int.TryParse(dr["TotalUsers"].ToString(), out totalUsers);
                if (!Basic.isNULL(dr["TopPoints"])) long.TryParse(dr["TopPoints"].ToString(), out topPoints);
            }
        }
        catch
        {
            // Keep default values if the rank query fails.
        }

        if (rank < 1) rank = 1;
        ui_RankPosition = rank;
        ui_RankTotal = isArabic ? ("من " + totalUsers + " مستخدم") : ("of " + totalUsers + " users");

        double pct = topPoints > 0 ? 100.0 * points / topPoints : 100.0;
        ui_RankProgress = (int)Math.Round(Math.Max(0, Math.Min(100, pct)));

        long gap = topPoints - points;
        if (rank == 1)
            ui_RankNextText = isArabic ? "أنت الأول! استمر 🎉" : "You're #1! Keep it up 🎉";
        else if (gap > 0)
            ui_RankNextText = isArabic
                ? "باقي " + gap + " نقطة للوصول للمركز الأول"
                : gap + " points to reach #1";
        else
            ui_RankNextText = isArabic
                ? "نفس نقاط المركز الأول — استمر للتقدم"
                : "Same points as #1 — keep climbing";
    }

    protected void Exit_Success()
    {
        Response.Redirect(Basic.f_URL_addParams(!string.IsNullOrEmpty(Request.Form["retLogin"])?Request.Form["retLogin"]:"../", "loginStatus=1&isSync=1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
    protected void Exit_Failure()
    {
        Response.Redirect(Basic.f_URL_addParams(!string.IsNullOrEmpty(Request.Form["retLogin"]) ? Request.Form["retLogin"] : "../", "loginStatus=-1&isSync=-1&retURL=" + Server.UrlEncode(Request.Form["retURL"])));
    }
}