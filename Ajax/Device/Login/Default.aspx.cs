using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_Device_Login_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";

        string str_ID;
        string str_DeviceType = Request.Form["DeviceType"];
        if (string.IsNullOrEmpty(str_DeviceType))
        {
            str_DeviceType = Request.Params["DeviceType"];
        }
        string str_isDevice = Request.Form["isDevice"];
        if (string.IsNullOrEmpty(str_isDevice))
        {
            str_isDevice = Request.Params["isDevice"];
        }
        str_SQL = "";

        str_SQL += @"

            DECLARE @ID as bigint
            SET @ID=dbo.[int_NtoMin](   3
                                        ,(  SELECT  MAX([Device_ID])
                                            FROM    [dbo].[Users_Devices]   )   )+1 



            INSERT INTO [dbo].[Users_Devices]
                ([Device_ID]
                ,[isDevice]
                ,[DeviceType])
            VALUES
                (@ID
                ,"+str_isDevice+@"
                ,"+str_DeviceType+@")




            SELECT  @ID

                    ";

        str_ID=ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();


        Response.Write(str_ID);
    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}