using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class Speakers_Default : __Content
{
    public string str_Data = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
        Load();
    }

    public void formContent()
    {
        string str_SQL = "";
        DataSet DS = null;

        #region DATA
        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()

                    ";

        #region Data
        str_SQL += @"

            SELECT      *
            FROM        (
                            SELECT  [ID]
                                    ,dbo.[f_Classifications_Name]([ID],@Lang_ID) as [Title]
                                    ,dbo.[f_Classifications_Description]([ID],@Lang_ID) as [Description]
                                    ,[hasImage]
                                    ,[Parent_ID]
                                    ,[Category_ID]
                                    ,[isActive]
                                    ,dbo.[f_Classifications__ArticlesCount](     [ID]
                                                                                ,@User_ID
                                                                                ,@User_MembershipType_ID
                                                                                ,@User_OnAt                 ) as [ArticlesCount]
                            FROM    [dbo].[Classifications]
                            WHERE   dbo.[f_Classifications__isShow](    [ID]
                                                                        ,[Parent_ID]
                                                                        ,[Category_ID]
                                                                        ,[isActive]
                                                                        ,1
                                                                        ,@User_ID
                                                                        ,@User_MembershipType_ID
                                                                        ,@User_OnAt
                                                                        ,NULL
                                                                        ,NULL                       )>=0
                        ) AS [_]
            ORDER BY    [Title] asc

                    ";
        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion




        #region Form Certificates
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            str_Data = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_Data += @"

                        
                        <div class='agent-block col-lg-4 col-md-6 col-sm-12'>
                            <div class='inner-box'>"
                                    + (Basic.bool_isTrue(DR["hasImage"]) ? @"
                                <div class='image-box'>
                                    <figure class='image'><a href='[--Link--]'><img src='../../Photos/Classifications/" + DR["ID"].ToString() + @"/image/M.png' alt=''></a></figure>
                                </div>" : "") + @"
                                <div class='info-box'>"
                                        + (!Basic.isNULL(DR["Title"]) ? @"
                                    <h4 class='name'><a href='[--Link--]'>" + DR["Title"].ToString() + @"</a></h4>" : "")
                                        + (!Basic.isNULL(DR["Description"]) ? @"
                                    <span class='designation'>" + DR["Description"].ToString() + @"</span>" :
                                    "<span class='designation'><br/></span>") + @"
                                    <ul class='social-links'>
                                        <li>
                                        <table border=0 cellpadding=0 cellspacing=0>
                                        <tr>
                                        <td>
                                            <a href='[--Link--]'><i class='-icon'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"photo-video\" class=\"svg-inline--fa fa-photo-video fa-w-20\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 640 512\"><path fill=\"currentColor\" d=\"M608 0H160a32 32 0 0 0-32 32v96h160V64h192v320h128a32 32 0 0 0 32-32V32a32 32 0 0 0-32-32zM232 103a9 9 0 0 1-9 9h-30a9 9 0 0 1-9-9V73a9 9 0 0 1 9-9h30a9 9 0 0 1 9 9zm352 208a9 9 0 0 1-9 9h-30a9 9 0 0 1-9-9v-30a9 9 0 0 1 9-9h30a9 9 0 0 1 9 9zm0-104a9 9 0 0 1-9 9h-30a9 9 0 0 1-9-9v-30a9 9 0 0 1 9-9h30a9 9 0 0 1 9 9zm0-104a9 9 0 0 1-9 9h-30a9 9 0 0 1-9-9V73a9 9 0 0 1 9-9h30a9 9 0 0 1 9 9zm-168 57H32a32 32 0 0 0-32 32v288a32 32 0 0 0 32 32h384a32 32 0 0 0 32-32V192a32 32 0 0 0-32-32zM96 224a32 32 0 1 1-32 32 32 32 0 0 1 32-32zm288 224H64v-32l64-64 32 32 128-128 96 96z\"></path></svg>" + @"</i>
                                                <span>" + DR["ArticlesCount"].ToString() + @"</span></a>
                                        </td>
                                        <td>&nbsp;" + DR["ArticlesCount"].ToString() + @"</td>
                                        </tr>
                                        </table>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>

                            ";
                str_Data = str_Data.Replace("[--Link--]", "../Speakers-Details/?ID=" + DR["ID"].ToString() + "&ClassificationID=" + DR["ID"].ToString() + "'");
            }
        }
        #endregion


    }

}