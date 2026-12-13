using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_Quiz_bonusTrialsAdd_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";

        Basic_Common ref_Basic_Common=new Basic_Common();

        if (ref_Basic_Common.f_isLoggedIn(false))
        {
            str_SQL += @"

                        DECLARE @Quiz_ID as bigint
                        SET @Quiz_ID = " + Basic.secureInt(Request.Params["QuizID"]) + @"

                        DECLARE @ID as bigint
                        SET @ID = dbo.[int_NtoMin]( 3
                                                    ,(  SELECT  MAX([ID])
                                                        FROM    [dbo].[Quizzes_bonusTrials-Users]   )   )+1





                        INSERT INTO [dbo].[Quizzes_bonusTrials-Users]
                            ([ID]
                            ,[Quiz_ID]
                            ,[User_ID]
                            ,[OnAt])
                        VALUES
                            (@ID
                            ,@Quiz_ID
                            ," + Basic.secureInt((new Basic_Common()).f_loggedUser_ID()) + @"
                            ,GETDATE())

                ";

            ref_Basic.DBAcc.CommandExc(str_SQL);
        }

        Response.Redirect(Server.UrlDecode(Request.Params["retURL"]));
    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}