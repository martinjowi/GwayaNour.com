using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class Certificates_Default : __Content
{
    public string str_Certificates = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        formContent();
        Load();
    }

    public void formContent()
    {
        string str_CatIDs = "";


        //----------------------
        string str_URL = Request.RawUrl;

        string str_ArticleID = Basic.f_URL_getParam(str_URL, "ArticleID");
        string str_CategoryID = Basic.f_URL_getParam(str_URL, "CategoryID");
        string str_Srch = HttpContext.Current.Server.UrlDecode(Basic.f_URL_getParam(str_URL, "Srch"));
        //---------------------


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

        #region Certificates
        str_SQL += @"

            SELECT      [ID],
                        [hasImage],
                        dbo.[f_Certificates_Title]([ID],@Lang_ID) as [Name],
                        dbo.[f_Certificates_Description]([ID],@Lang_ID) as [Description],
                        dbo.[F_CertificatesMemberships__SUM_Names]([ID],@Lang_ID,999) as [Memberships],
                        dbo.[f_CertificatesArticles__COUNT]([ID]) as [Articles],
                        dbo.[f_CertificatesQuizzes__COUNT]([ID]) as [Quizzes],
                        dbo.[f_Certificates__isShow](   [ID]
                                                        ,[From_On]
                                                        ,[To_On]
                                                        ,[isActive]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt                ) as [__isShow]
            FROM        [dbo].[Certificates]
            WHERE       [isShowInHP]=1 
            ORDER BY    [From_On] asc

                    ";
        #endregion

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion




        #region Form Certificates
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            str_Certificates = "";
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_Certificates += @"

                                <div class='new-property'>
                                    <div class='row'>
                                        <!-- Content Column -->
                                        <div class='content-column col-lg-6 col-md-12 col-sm-12'>
                                        <div class='inner-column'>
                                        <h3><a [--Link_URL--] >" + DR["Name"].ToString() + @"</a></h3>"

                                            + (!Basic.isNULL(DR["Description"]) ? @"
                                        <div class='text'>" + DR["Description"].ToString() + "</div>" : "") + @"
       
                                        <div class='text'>
                                        <ul class='property-info clearfix'>"

                                                    + (!Basic.isNULL(DR["Memberships"]) ? @"
                                            <li><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='id-badge' class='svg-inline--fa fa-id-badge fa-w-12' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 384 512'><path fill='currentColor' d='M336 0H48C21.5 0 0 21.5 0 48v416c0 26.5 21.5 48 48 48h288c26.5 0 48-21.5 48-48V48c0-26.5-21.5-48-48-48zM144 32h96c8.8 0 16 7.2 16 16s-7.2 16-16 16h-96c-8.8 0-16-7.2-16-16s7.2-16 16-16zm48 128c35.3 0 64 28.7 64 64s-28.7 64-64 64-64-28.7-64-64 28.7-64 64-64zm112 236.8c0 10.6-10 19.2-22.4 19.2H102.4C90 416 80 407.4 80 396.8v-19.2c0-31.8 30.1-57.6 67.2-57.6h5c12.3 5.1 25.7 8 39.8 8s27.6-2.9 39.8-8h5c37.1 0 67.2 25.8 67.2 57.6v19.2z'></path></svg></i> " + DR["Memberships"].ToString().Replace("¶", " , ") + " </li>" : "")

                                                    + (!Basic.isNULL(DR["Articles"]) ? @"
                                            <li><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='copy' class='svg-inline--fa fa-copy fa-w-14' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 448 512'><path fill='currentColor' d='M320 448v40c0 13.255-10.745 24-24 24H24c-13.255 0-24-10.745-24-24V120c0-13.255 10.745-24 24-24h72v296c0 30.879 25.121 56 56 56h168zm0-344V0H152c-13.255 0-24 10.745-24 24v368c0 13.255 10.745 24 24 24h272c13.255 0 24-10.745 24-24V128H344c-13.2 0-24-10.8-24-24zm120.971-31.029L375.029 7.029A24 24 0 0 0 358.059 0H352v96h96v-6.059a24 24 0 0 0-7.029-16.97z'></path></svg></i> " + DR["Articles"].ToString() + " </li>" : "")

                                                    + (!Basic.isNULL(DR["Quizzes"]) ? @"
                                            <li><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='clipboard-check' class='svg-inline--fa fa-clipboard-check fa-w-12' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 384 512'><path fill='currentColor' d='M336 64h-80c0-35.3-28.7-64-64-64s-64 28.7-64 64H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h288c26.5 0 48-21.5 48-48V112c0-26.5-21.5-48-48-48zM192 40c13.3 0 24 10.7 24 24s-10.7 24-24 24-24-10.7-24-24 10.7-24 24-24zm121.2 231.8l-143 141.8c-4.7 4.7-12.3 4.6-17-.1l-82.6-83.3c-4.7-4.7-4.6-12.3.1-17L99.1 285c4.7-4.7 12.3-4.6 17 .1l46 46.4 106-105.2c4.7-4.7 12.3-4.6 17 .1l28.2 28.4c4.7 4.8 4.6 12.3-.1 17z'></path></svg></i> " + DR["Quizzes"].ToString() + " </li>" : "") + @"

                                        </ul>
                                        </div>

                                        <div class='btn-box'><a [--Link_URL--] class='theme-btn btn-style-one'><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='play' class='svg-inline--fa fa-play fa-w-14' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 448 512'><path fill='currentColor' d='M424.4 214.7L72.4 6.6C43.8-10.3 0 6.1 0 47.9V464c0 37.5 40.7 60.1 72.4 41.3l352-208c31.4-18.5 31.5-64.1 0-82.6z'></path></svg></i></a></div>

                                    </div>
                                </div>
                                "

                                    + (Basic.bool_isTrue(DR["hasImage"]) ? @"
                                <div class='image-column col-lg-6 col-md-12 col-sm-12'>
                                    <div class='inner-column'>
                                    <figure class='image'><img src='../../Photos/Certificates/" + DR["ID"].ToString() + @"/Image/L.png' alt=''></figure>
                                </div>" : "") + @"

                                </div>
                                </div>
                                </div>

                            ";
                str_Certificates = str_Certificates.Replace("[--Link_URL--]", "href='../Certificates-Details/?ID=" + DR["ID"].ToString() + "'");
            }
        }
        #endregion


    }

}