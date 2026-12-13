using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Ajax_Reports_UserQuizRemarks_Default : BASE_Ajax
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_SQL = "";

        str_SQL += @"


            DECLARE @ID as bigint
            SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

            DECLARE @Lang_ID as bigint
            SET @Lang_ID=" + Basic.secureInt(Request.Params["LangID"]) + @"





            SELECT      [ID]
                        ,[Remark]
                        ,[Admin_ID]
                        ,dbo.[f_Admins_NameInPublic](   [Admin_ID]
                                                        ,@Lang_ID   ) as [Admin_NameInPublic]
                        ,[On]
            FROM        [dbo].[Users-Quizzes_Remarks]
            WHERE       [UserQuiz_ID]=@ID


                    ";


        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        if (!Basic.f_DS_isEmpty(DS))
        {
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                Response.Write(@"

                    <div class='text'>
                        <ul class='info'>
                            <li>
                                <i class='-icon'>"+"<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"calendar\" class=\"svg-inline--fa fa-calendar fa-w-14\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 448 512\"><path fill=\"currentColor\" d=\"M12 192h424c6.6 0 12 5.4 12 12v260c0 26.5-21.5 48-48 48H48c-26.5 0-48-21.5-48-48V204c0-6.6 5.4-12 12-12zm436-44v-36c0-26.5-21.5-48-48-48h-48V12c0-6.6-5.4-12-12-12h-40c-6.6 0-12 5.4-12 12v52H160V12c0-6.6-5.4-12-12-12h-40c-6.6 0-12 5.4-12 12v52H48C21.5 64 0 85.5 0 112v36c0 6.6 5.4 12 12 12h424c6.6 0 12-5.4 12-12z\"></path></svg>"+@"</i> "
                                + Basic.f_Date_format_forList(DR["On"]) + @"
                                &nbsp;&nbsp;
                                <i class='-icon'>" +"<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"pen-square\" class=\"svg-inline--fa fa-pen-square fa-w-14\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 448 512\"><path fill=\"currentColor\" d=\"M400 480H48c-26.5 0-48-21.5-48-48V80c0-26.5 21.5-48 48-48h352c26.5 0 48 21.5 48 48v352c0 26.5-21.5 48-48 48zM238.1 177.9L102.4 313.6l-6.3 57.1c-.8 7.6 5.6 14.1 13.3 13.3l57.1-6.3L302.2 242c2.3-2.3 2.3-6.1 0-8.5L246.7 178c-2.5-2.4-6.3-2.4-8.6-.1zM345 165.1L314.9 135c-9.4-9.4-24.6-9.4-33.9 0l-23.1 23.1c-2.3 2.3-2.3 6.1 0 8.5l55.5 55.5c2.3 2.3 6.1 2.3 8.5 0L345 199c9.3-9.3 9.3-24.5 0-33.9z\"></path></svg>"+@"</i> "
                                + DR["Admin_NameInPublic"].ToString() + @"
                            </li>
                        </ul>"
                        + DR["Remark"].ToString() + @"
                    </div>

                                ");
            }
        }

    }
}