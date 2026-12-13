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