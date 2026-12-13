using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Control_User_MessagesAdd_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";


        string str_Type_ID = !string.IsNullOrEmpty(Request.Form["inputForm_TypeID"]) ? "N'" + Basic.secureStr(Request.Form["inputForm_TypeID"]) + "'" : "NULL";
        string str_Name = !string.IsNullOrEmpty(Request.Form["inputForm_Name"]) ? "N'" + Basic.secureStr(Request.Form["inputForm_Name"]) + "'" : "NULL";
        string str_Email = !string.IsNullOrEmpty(Request.Form["inputForm_Email"]) ? "'" + Basic.secureStr(Request.Form["inputForm_Email"]) + "'" : "NULL";
        string str_Phone = !string.IsNullOrEmpty(Request.Form["inputForm_Phone"]) ? "'" + Basic.secureStr(Basic.f_Mobile__ForDBuse(Request.Form["inputForm_Phone"])) + "'" : "NULL";
        string str_Message = !string.IsNullOrEmpty(Request.Form["inputForm_Message"]) ? "N'" + Basic.secureStr(Request.Form["inputForm_Message"]) + "'" : "NULL";


        try
        {
            ref_Basic.DBAcc.CommandExc(@"

                                INSERT INTO [dbo].[UsersMessages]
                                    ([ID]
                                    ,[Type_ID]
                                    ,[Name]
                                    ,[Email]
                                    ,[Phone]
                                    ,[Message]
                                    ,[Status]
                                    ,[OnAt])
                                VALUES
                                    (dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[UsersMessages] )
                                                    )+1 
                                    ," + str_Type_ID + @"
                                    ," + str_Name + @"
                                    ," + str_Email + @"
                                    ," + str_Phone + @"
                                    ," + str_Message + @"
                                    ,NULL
                                    ,GETDATE())

                                        ");
        }
        catch
        {
            Response.Redirect(Basic.f_URL_addParam(Request.Form["retURL"], "msgStatus", "-1"));
        }

        Response.Redirect(Basic.f_URL_addParam(Request.Form["retURL"], "msgStatus", "1"));


    }

    protected void Exit_Success()
    {
    }
    protected void Exit_Failure()
    {
    }
}