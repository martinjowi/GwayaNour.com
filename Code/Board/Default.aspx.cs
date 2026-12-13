using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class Board_Default : __Content
{
    public string str_List = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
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

        #region Board
        str_SQL +=@"

            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                        ,dbo.[f_CustomSlotsArticles_Content]([ID]," + config_Lang_ID.ToString() + @") as [Content]
                        ,[CustomSlot_ID]
                        ,[hasImage]
                        ,[SVG]
                        ,[Link_URL]
                        ,[Link_Target]
            FROM        [dbo].[CustomSlots_Articles]
            WHERE       [CustomSlot_ID]=3 and 
                        dbo.[f_CustomSlotsArticles__isShow](    [ID]
                                                                ,[CustomSlot_ID]
                                                                ,[From_OnAt]
                                                                ,[To_OnAt]
                                                                ,[isActive]
                                                                ,1
                                                                ,@User_ID
                                                                ,@User_MembershipType_ID
                                                                ,@User_OnAt
                                                                ,NULL                       )>=0
            ORDER BY    [Order] asc   

                    ";
        #endregion
        
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion





        #region Form Board
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            str_List = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_List += @"

                        
                        <div class='agent-block col-lg-4 col-md-6 col-sm-12'>

                            <!--isLocked*
                            <div class='-isLocked'><i>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"lock\" class=\"svg-inline--fa fa-lock fa-w-14\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 448 512\"><path fill=\"currentColor\" d=\"M400 224h-24v-72C376 68.2 307.8 0 224 0S72 68.2 72 152v72H48c-26.5 0-48 21.5-48 48v192c0 26.5 21.5 48 48 48h352c26.5 0 48-21.5 48-48V272c0-26.5-21.5-48-48-48zm-104 0H152v-72c0-39.7 32.3-72 72-72s72 32.3 72 72v72z\"></path></svg>" + @"</i></div>
                            *isLocked-->

                            <!--needPermission-Request*
                            <div class='-needPermission -_Request'><i><a href='[--needPermission-requestLink--]'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"user-lock\" class=\"svg-inline--fa fa-user-lock fa-w-20\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 640 512\"><path fill=\"currentColor\" d=\"M224 256A128 128 0 1 0 96 128a128 128 0 0 0 128 128zm96 64a63.08 63.08 0 0 1 8.1-30.5c-4.8-.5-9.5-1.5-14.5-1.5h-16.7a174.08 174.08 0 0 1-145.8 0h-16.7A134.43 134.43 0 0 0 0 422.4V464a48 48 0 0 0 48 48h280.9a63.54 63.54 0 0 1-8.9-32zm288-32h-32v-80a80 80 0 0 0-160 0v80h-32a32 32 0 0 0-32 32v160a32 32 0 0 0 32 32h224a32 32 0 0 0 32-32V320a32 32 0 0 0-32-32zM496 432a32 32 0 1 1 32-32 32 32 0 0 1-32 32zm32-144h-64v-80a32 32 0 0 1 64 0z\"></path></svg>" + @"</a></i></div>
                            *needPermission-Request-->

                            <!--needPermission-hasCurrent*
                            <div class='-needPermission -_hasCurrent'><i><a href='[--needPermission-hasCurrentLink--]'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"hourglass-half\" class=\"svg-inline--fa fa-hourglass-half fa-w-12\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 384 512\"><path fill=\"currentColor\" d=\"M360 0H24C10.745 0 0 10.745 0 24v16c0 13.255 10.745 24 24 24 0 90.965 51.016 167.734 120.842 192C75.016 280.266 24 357.035 24 448c-13.255 0-24 10.745-24 24v16c0 13.255 10.745 24 24 24h336c13.255 0 24-10.745 24-24v-16c0-13.255-10.745-24-24-24 0-90.965-51.016-167.734-120.842-192C308.984 231.734 360 154.965 360 64c13.255 0 24-10.745 24-24V24c0-13.255-10.745-24-24-24zm-75.078 384H99.08c17.059-46.797 52.096-80 92.92-80 40.821 0 75.862 33.196 92.922 80zm.019-256H99.078C91.988 108.548 88 86.748 88 64h208c0 22.805-3.987 44.587-11.059 64z\"></path></svg>" + @"</a></i></div>
                            *needPermission-hasCurrent-->

                            <div class='inner-box'>
                                <div class='image-box'>
                                        <!--Image*
                                    <figure class='image'><a [--Link_URL--] [--Link_Target--] ><img src='[--Image_M--]' alt=''></a></figure>
                                        *Image-->
                                </div>
                                <div class='info-box'>
                                        <!--Title*
                                    <h4 class='name'><a [--Link_URL--] [--Link_Target--] >[--Title--]</a></h4>
                                        *Title-->
                                    <span class='designation'><br/></span>
                                        <!--Description*
                                    <ul class='social-links'><li>[--Description--]</li></ul>
                                        *Description-->
                                </div>
                            </div>
                        </div>

                            ";

            #region Vals

            str_List = str_List .Replace("[--Link_URL--]", "href='../Board-Details/?ID="+DR["ID"].ToString()+"'");
            str_List = str_List .Replace("<!--Link*", "")
                                .Replace("*Link-->", "")
                                .Replace("[--Link_Target--]", "");

            
            if (Basic.bool_isTrue(DR["hasImage"]))
            {
                str_List = str_List .Replace("<!--Image*", "")
                                    .Replace("*Image-->", "");
                str_List = str_List .Replace("[--Image_S--]", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/S.png")
                                    .Replace("[--Image_M--]", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/M.png")
                                    .Replace("[--Image_L--]", "../../Photos/CustomSlots-Articles/" + DR["ID"].ToString() + "/image/L.png");
            }
            if (!Basic.isNULL(DR["Title"]))
            {
                str_List = str_List .Replace("<!--Title*", "")
                                    .Replace("*Title-->", "");
                str_List = str_List .Replace("[--Title--]", DR["Title"].ToString());
            }
            if (!Basic.isNULL(DR["Description"]))
            {
                str_List = str_List .Replace("<!--Description*", "")
                                    .Replace("*Description-->", "");
                str_List = str_List .Replace("[--Description--]", DR["Description"].ToString());
            }
            
            #endregion
            }
        }
        #endregion

    }
}