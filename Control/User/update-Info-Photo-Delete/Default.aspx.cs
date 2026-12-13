using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_updateInfoPhotoDelete_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic_Common ref_Basic_Common = new Basic_Common();

        //xxxxxxxxxxxxxxxx
        if (!ref_Basic_Common.f_isLoggedIn(false))
        {
            ref_Basic_Common.f_goto_Login();
            return;
        }
        //xxxxxxxxxxxxxxxx


        string str_SQL = "";

        object obj_ID = ref_Basic_Common.f_loggedUser_ID();

        str_SQL += @"


            DECLARE @ID as bigint
            SET @ID="+Basic.secureInt(obj_ID)+ @"
   
                UPDATE  [dbo].[Users]
                SET     [hasPhoto]=NULL
                WHERE   [ID]=@ID

                                    ";

        ref_Basic.DBAcc.CommandExc(str_SQL);

        System.IO.Directory.Delete(Server.MapPath("~/Files/Users")+"\\" + obj_ID.ToString()+"\\Image",true);

        Response.Redirect(Request.Params["retURL"]);

    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}