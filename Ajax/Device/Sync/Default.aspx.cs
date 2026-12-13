using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_Device_Sync_Default : BASE_Ajax
{
    /*
        User_ID         ¶
        User_LangSymbol ¶
        User_UaserName  ¶
        User_Password   ¶
        Device_ADs reFetch period (minutes)
    */
    protected void Page_Load(object sender, EventArgs e)
    {
        DataSet DS;

        string str_Device_ID=Request.Params["DeviceID"];
        if (string.IsNullOrEmpty(str_Device_ID))
        {
            str_Device_ID = Request.Form["DeviceID"];
        }
        if (string.IsNullOrEmpty(str_Device_ID))
        {
            Exit_Failure();
        }



        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [Device_ID]
                        ,[User_ID]
                        ,[isDevice]
                        ,[DeviceType]
                        ,[isLogged]
                        ,[Token]
                FROM    [dbo].[Users_Devices]
                WHERE   [isLogged]=1 and 
                        [Device_ID]=" + Basic.secureInt(str_Device_ID) + @"

                                    ");
        

        if(Basic.f_DS_isEmpty(DS))
        {
            Exit_Failure();
        }
        object obj_User_ID = DS.Tables[0].Rows[0][0];


        //--------------
        Response.Write(obj_User_ID.ToString());
        Response.Write("¶");
        //--------------


        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [Mobile]
                        ,[Lang_ID]
                FROM    [dbo].[Users]
                WHERE   [ID]=" + Basic.secureInt(obj_User_ID) + @"

                                        ");


        //--------------
        Response.Write(!Basic.isNULL(DS.Tables[0].Rows[0]["Lang_ID"])? ref_Basic.f_getLangSymbol_FromID(DS.Tables[0].Rows[0]["Lang_ID"]):"");
        Response.Write("¶");
        Response.Write(Basic.f_Mobile__fromDB(DS.Tables[0].Rows[0]["Mobile"]));
        Response.Write("¶");
        //--------------


        object obj_Mobile = DS.Tables[0].Rows[0]["Mobile"];

        DS=ref_Basic.DBAcc.DataSetSel(@"

                SELECT  [Password]
                FROM    [dbo].[Users]
                WHERE   [ID]=" + Basic.secureInt(obj_User_ID) + @"

                                    ");


        //--------------
        Response.Write(DS.Tables[0].Rows[0]["Password"].ToString());
        //--------------

        Response.Write("¶");
        Response.Write("60");

        Exit_Success();
    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
        Response.Write("_");
        Response.End();
    }
}