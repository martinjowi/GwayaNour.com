using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic = new Basic();
        DataSet DS;

        if (!string.IsNullOrEmpty(Request.Params["CategoryID"]))
        {
            Response.Redirect("Page/?CategoryID=" + Request.Params["CategoryID"]);
        }

        //-----------------------

        if (!string.IsNullOrEmpty(Request.Params["Srch"]))
        {
            Response.Redirect("Page/?Srch=" + Server.UrlEncode(Request.Params["Srch"]));
        }

        //-----------------------

        if (!string.IsNullOrEmpty(Request.Params["ClassificationID"]))
        {
            Response.Redirect("Page/?ClassificationID=" + Server.UrlEncode(Request.Params["ClassificationID"]));
        }

        //-----------------------
        
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            DS = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @Article_ID bigint
                SET @Article_ID = " + Basic.secureInt(Request.Params["ArticleID"])+ @"


                SELECT  [ID]
                        ,[hasImage]
                        ,[Shows]
                        ,[Clicks]
                        ,[Weight]
                        ,[From_OnAt]
                        ,[To_OnAt]
                        ,[Status]
                        ,[Category_ID]
                        ,[Parent_ID]
                        ,[isActive]
                        ,[KeyWords]
                        ,[Order]
                        ,[isShowInMaster]
                FROM    [dbo].[Articles]
                WHERE   [ID]=@Article_ID

                                        ");

            if (!Basic.f_DS_isEmpty(DS))
            {
                if (Basic.bool_isTrue(DS.Tables[0].Rows[0]["isShowInMaster"]))
                    Response.Redirect("Main/?ArticleID=" + DS.Tables[0].Rows[0]["ID"].ToString());
                else
                    Response.Redirect("Page/?ArticleID=" + DS.Tables[0].Rows[0]["ID"].ToString());
            }
        }

        //----------------------------------------

        Basic_Common ref_Basic_Common = new Basic_Common();

        DS = ref_Basic.DBAcc.DataSetSel(@"

                DECLARE @User_ID bigint
                SET @User_ID=" + (!Basic.isNULL(ref_Basic_Common.f_loggedUser_ID()) ? Basic.secureInt(ref_Basic_Common.f_loggedUser_ID()) : "NULL") + @"

                DECLARE @User_MembershipType_ID bigint
                SET @User_MembershipType_ID=" + (!Basic.isNULL(ref_Basic_Common.f_loggedUser_MembershipTypeID()) ? Basic.secureInt(ref_Basic_Common.f_loggedUser_MembershipTypeID()) : "NULL") + @"

                DECLARE @User_OnAt smalldatetime
                SET @User_OnAt=dbo.[OnAt-Now]()


                SELECT      top 1 [ID]
                FROM        [dbo].[Articles]
                WHERE       [Category_ID]=-1 and 
                            dbo.[f_Articles__isShow](   [ID]
                                                        ,[From_OnAt]
                                                        ,[To_OnAt]
                                                        ,[Status]
                                                        ,[Category_ID]
                                                        ,[Parent_ID]
                                                        ,[isActive]
                                                        ,[Order]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt
                                                        ,1
                                                        ,NULL
                                                        ,NULL
                                                        ,1                      )>0
                ORDER BY    newid()

                                        ");
        Response.Redirect("Home/"+(!Basic.f_DS_isEmpty(DS)?"?ArticleID="+DS.Tables[0].Rows[0][0].ToString():""));

    }
}