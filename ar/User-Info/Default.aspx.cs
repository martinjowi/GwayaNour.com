using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserInfo_Default : __Content
{
    public DataRow DR_UserInfo = null;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(Request.Params["infoStatus"])
                && Request.Params["infoStatus"].Trim() == "1")
        {
            Response.Redirect("../");
        }


        //--------------------------------------------------

        DataSet DS;
        if ((new Basic_Common()).f_isLoggedIn(false))
        {
            //Response.Redirect("../");
            DS = ref_Basic.DBAcc.DataSetSel(@"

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
                    WHERE   [ID]="+Basic.secureInt(config_User_ID)+@"

                                            ");
            DR_UserInfo = DS.Tables[0].Rows[0];
        }
    }
}