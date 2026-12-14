using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Shop_Default : __Content
{
    public string ui_Organizations="";
    public string ui_List ="";
    protected void Page_Load(object sender, EventArgs e)
    {
        Basic ref_Basic=new Basic();
        Basic_Common ref_Basic_Common = new Basic_Common();

        object var_User_ID=null;
        if (ref_Basic_Common.f_isLoggedIn(false))
            var_User_ID = ref_Basic_Common.f_loggedUser_ID();

        string var_Organization_ID = Request.Params["OrganizationID"];

        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT      *
            FROM        (    SELECT  [ID]
                                    ,[Name*] as [Name]
                                    ,[isActive]
                            FROM    [dbo].[Organizations]
                            WHERE   [isActive]=1
                        ) AS [Organizations]" + (var_User_ID != null ? @"
                        INNER JOIN (    SELECT  [Organization_ID] as [Students__OrganizationID]
                                               ,[Coins] as [Students__Coins]
                                        FROM    [dbo].[Students]
                                        WHERE   [User_ID]=" + Basic.secureInt(var_User_ID)+ @"  ) AS [Students] 
                            ON  [Students__OrganizationID]=[Organizations].[ID]
                        " : "") + @"



            SELECT      *
            FROM        (   SELECT  [ID]
                                   ,[Name]
                                   ,[Type_ID]
                                   ,[Quantity]
                                   ,[Coins]
                                   ,[hasImage]
                            FROM    [dbo].[Prizes]
                            WHERE   [isActive]=1 and 
                                    [Quantity]>0
                        ) AS [Organizations]
                        INNER JOIN  (   SELECT  [ID] as [PrizesTypes__ID]
                                               ,[Name] as [PrizesTypes__Name]
                                               ,[SVG] as [PrizesTypes__SVG]
                                               ,[Organization_ID] as [PrizesTypes__OrganizationID]
                                        FROM    [dbo].[Prizes_Types]
                                        WHERE   [isActive]=1"
                                                    +(!string.IsNullOrEmpty(var_Organization_ID)?
                                                    var_Organization_ID!="N"?@" and 
                                                [Organization_ID]=" + Basic.secureInt(var_Organization_ID): @" and 
                                                [Organization_ID] is NULL" : "")+@"            
                                    ) AS [Prizes_Types]
                            ON  [PrizesTypes__ID]=[Organizations].[Type_ID]" + (var_User_ID != null ? @"
                        INNER JOIN (    SELECT  [Organization_ID] as [Students__OrganizationID]
                                               ,[Coins] as [Students__Coins]
                                        FROM    [dbo].[Students]
                                        WHERE   [User_ID]=" + Basic.secureInt(var_User_ID) + @"
                                    ) AS [Students] 
                            ON  [Students__OrganizationID]=[PrizesTypes__OrganizationID]
                        " : "") + @"


                                       ");
        #region Organization
        foreach (DataRow __DR in DS.Tables[0].Rows)
        {
            ui_Organizations += @"
            <a class='gn-cat-chip' href='../Shop/?OrganizationID="+ __DR["ID"].ToString() + @"'>" + __DR["Name"].ToString() +@"</a>" +
            "                   ";
        }
        #endregion

        #region Data
        string var_PrizeImg;
        foreach (DataRow __DR in DS.Tables[1].Rows)
        {
            var_PrizeImg = Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"], 2);
            ui_List += @"
            <div class='gn-reward-card'>
                <a href='"+ Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"],3) + @"' class='gn-reward-img image-popup'>
                    <img src='"+ Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"],2) + @"' alt='' loading='lazy' />
                </a>
                <div class='gn-reward-body'>
                    <div class='gn-reward-name'>" + __DR["Name"].ToString() + @"</div>
                    <div class='gn-reward-coins'>
                        <span class='gn-coin-icon' aria-hidden='true'></span>
                        " + __DR["Coins"].ToString() + @"
                    </div>
                </div>
            </div>
                        ";
        }
        #endregion
    }
}
