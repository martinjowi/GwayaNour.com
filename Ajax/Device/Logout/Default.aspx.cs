using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_Device_Logout_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        object obj_Device_ID = Request.Params["ID"];

        ref_Basic.DBAcc.CommandExc(@"

            UPDATE  [dbo].[Users_Devices]
            SET     [User_ID] = NULL
                    ,[isLogged] = NULL
            WHERE   [Device_ID] = " + Basic.secureInt(obj_Device_ID) + @"

                                    ");

        Exit_Success();
    }

    protected void Exit_Success()
    {
        Response.Write("1");
    }
    protected void Exit_Failure()
    {
    }
}