using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class ContactUs_Default : __Content
{
    public string str_ContactInfo_Main = null;
    public string str_UsersMessagesTypes = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
    }

    public void formContent()
    {
        DataSet DS = null;

        DS = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            SELECT      [ID]
                        ,dbo.[f_CustomSlotsArticles_Title]([ID]," + config_Lang_ID.ToString() + @") as [Title]
                        ,dbo.[f_CustomSlotsArticles_Description]([ID]," + config_Lang_ID.ToString() + @") as [Description]
                        ,[CustomSlot_ID]
                        ,[hasImage]
                        ,[SVG]
                        ,[Link_URL]
                        ,[Link_Target]
                        ,NULL as [*Type]
            FROM        [dbo].[CustomSlots_Articles]
            WHERE       [CustomSlot_ID]=1 and 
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


                                        ");

        

        #region Form Info
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            str_ContactInfo_Main = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_ContactInfo_Main += Basic_Common.HTMLvals(@"  

                                
                    <div class='contact-info-box'>
                        <div class='inner-box'>

                                <!--SVG* 
                            <span class='icon'><i class='-icon'>[--SVG--]</i></span>
                                *SVG-->

                                <!--Image*
                            <img class='-_icon' src='[--Image_CA_S--]' />
                                *Image--> 

                            <ul>

                                    <!--Title*
                                <li><a>
                                    [--Title--]
                                :</a></li>
                                    *Title-->

                                    <!--Description*
                                <li><a [--Link_URL--] [--Link_Target--] >
                                    [--Description--]
                                </a></li>
                                    *Description-->

                            </ul>
                        </div>
                    </div>

                                                                ", DR, config_Lang_Symb, config_LTR);
                
            }
            //Response.Write(str_ContactInfo); Response.End();
        }
        str_UsersMessagesTypes = (new Basic_Common()).f_UsersMessagesTypes_SelectOptions_HTML(config_Lang_ID, null);
        #endregion
    }

}