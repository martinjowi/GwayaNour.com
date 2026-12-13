using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_Quiz_Cancel_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";
        string str_UserQuiz_ID=Request.Params["ID"];

        str_SQL+=@"

                        DECLARE @ID as bigint
                        SET @ID = " + Basic.secureInt(str_UserQuiz_ID) + @"




                        UPDATE  [dbo].[Users-Quizzes]
                        SET     [Status] = 0
                        WHERE   [ID] = @ID

                ";

        ref_Basic.DBAcc.CommandExc(str_SQL);

        Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}