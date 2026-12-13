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
            <li><a class='ajax' href='../Shop/?OrganizationID="+ __DR["ID"].ToString() + "'>" + __DR["Name"].ToString() +"</a></li>" +
            "                   ";
        }
        #endregion

        #region Data
        string var_PrizeImg;
        foreach (DataRow __DR in DS.Tables[1].Rows)
        {
            var_PrizeImg = Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"], 2);
            ui_List += @"
            <div class='gallery-item product type-product post-319 status-publish last instock product_cat-desserts product_cat-starter product_tag-main-dishes product_tag-starter has-post-thumbnail shipping-taxable purchasable product-type-simple' style='position: absolute; left: 468px; top: 0px;'>
                <div class='grid-item-holder hov_zoom'>
                    <div class='grid-post-media fl-wrap'>
                        <a href='"+ Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"],3) + @"' class='box-media-zoom   image-popup'><i class='fal fa-search'></i></a>
                        <a>
                            <img width='800' height='560' src='"+ Basic_Common.Prize_Img(__DR["ID"], __DR["PrizesTypes__OrganizationID"],2) + @"' class='attachment-woocommerce_thumbnail size-woocommerce_thumbnail' alt='' decoding='async' 
                                srcset='"+var_PrizeImg+@" 800w' 
                                sizes='(max-width: 800px) 100vw, 800px'>
                        </a>
                    </div>
                    <div class='post-det fl-wrap'>
                        <h3><a>" + __DR["Name"].ToString() +@"</a></h3>
                        <div class='grid-item_price'>
                        <span class='price'>
                        <span class='woocommerce-Price-amount amount'>
                            <bdi>
                                <span class='woocommerce-Price-currencySymbol'><svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><!--!Font Awesome Free 6.7.2 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free Copyright 2025 Fonticons, Inc.--><path d='M512 80c0 18-14.3 34.6-38.4 48c-29.1 16.1-72.5 27.5-122.3 30.9c-3.7-1.8-7.4-3.5-11.3-5C300.6 137.4 248.2 128 192 128c-8.3 0-16.4 .2-24.5 .6l-1.1-.6C142.3 114.6 128 98 128 80c0-44.2 86-80 192-80S512 35.8 512 80zM160.7 161.1c10.2-.7 20.7-1.1 31.3-1.1c62.2 0 117.4 12.3 152.5 31.4C369.3 204.9 384 221.7 384 240c0 4-.7 7.9-2.1 11.7c-4.6 13.2-17 25.3-35 35.5c0 0 0 0 0 0c-.1 .1-.3 .1-.4 .2c0 0 0 0 0 0s0 0 0 0c-.3 .2-.6 .3-.9 .5c-35 19.4-90.8 32-153.6 32c-59.6 0-112.9-11.3-148.2-29.1c-1.9-.9-3.7-1.9-5.5-2.9C14.3 274.6 0 258 0 240c0-34.8 53.4-64.5 128-75.4c10.5-1.5 21.4-2.7 32.7-3.5zM416 240c0-21.9-10.6-39.9-24.1-53.4c28.3-4.4 54.2-11.4 76.2-20.5c16.3-6.8 31.5-15.2 43.9-25.5l0 35.4c0 19.3-16.5 37.1-43.8 50.9c-14.6 7.4-32.4 13.7-52.4 18.5c.1-1.8 .2-3.5 .2-5.3zm-32 96c0 18-14.3 34.6-38.4 48c-1.8 1-3.6 1.9-5.5 2.9C304.9 404.7 251.6 416 192 416c-62.8 0-118.6-12.6-153.6-32C14.3 370.6 0 354 0 336l0-35.4c12.5 10.3 27.6 18.7 43.9 25.5C83.4 342.6 135.8 352 192 352s108.6-9.4 148.1-25.9c7.8-3.2 15.3-6.9 22.4-10.9c6.1-3.4 11.8-7.2 17.2-11.2c1.5-1.1 2.9-2.3 4.3-3.4l0 3.4 0 5.7 0 26.3zm32 0l0-32 0-25.9c19-4.2 36.5-9.5 52.1-16c16.3-6.8 31.5-15.2 43.9-25.5l0 35.4c0 10.5-5 21-14.9 30.9c-16.3 16.3-45 29.7-81.3 38.4c.1-1.7 .2-3.5 .2-5.3zM192 448c56.2 0 108.6-9.4 148.1-25.9c16.3-6.8 31.5-15.2 43.9-25.5l0 35.4c0 44.2-86 80-192 80S0 476.2 0 432l0-35.4c12.5 10.3 27.6 18.7 43.9 25.5C83.4 438.6 135.8 448 192 448z'/></svg></span>
                                " + __DR["Coins"].ToString() +@"
                            </bdi>
                        </span>
                        </span>
                        </div>
                    </div>
                </div>
            </div>
                        ";
        }
        #endregion
    }
}