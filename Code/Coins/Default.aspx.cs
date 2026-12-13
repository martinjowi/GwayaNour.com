using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Coins_Default : BASE_Page
{
    public string ui_Coins_Gwayanour="";
    public string ui_Coins_Organizations="";
    protected void Page_Load(object sender, EventArgs e)
    {
        DataRow DR;
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

            DECLARE @User_ID bigint
            SET @User_ID="+Basic.secureInt(config_User_ID)+ @"



            SELECT      dbo.[int_Nto0]([Coins]) as [Coins]
            FROM        [dbo].[Users]
            WHERE       [ID]=@User_ID


            
            SELECT      [ID]
                        ,[Name*] as [Name]
                        ,[Coins]
            FROM        (   SELECT  [Coins]
                                    ,[Organization_ID]
                            FROM    [dbo].[Students]
                            WHERE   [User_ID]=@User_ID      ) AS [Students]
                        INNER JOIN  (   SELECT  [ID]
                                                ,[Name*]
                                        FROM    [dbo].[Organizations]
                                        WHERE   [isActive]=1
                                    ) AS [Organizations]
                            ON  [Organizations].[ID]=[Users-Students].[Organization_ID]
            ORDER BY    [Coins] DESC

                                                ");

        DR = DS.Tables[0].Rows[0];
        ui_Coins_Gwayanour = DR["Coins"].ToString();

        foreach (DataRow __DR in DS.Tables[1].Rows)
        {
            ui_Coins_Organizations += @"
                
            <section class='post-related fl-wrap'>
                <div class='pr-subtitle'><!--Name--></div>
                <div class='section-separator sp2 fl-wrap'><span></span></div>
                <div class='fl-wrap zo-margin-bottom-20'></div>
                <div class='row'>
                    <div class='gallery-items big-pad fl-wrap products columns-3'>
                        <div class='section-number -_Coins'><!--Coins--></div>
                    </div>
                </div>
                <div class='clearfix'></div>
            </section>

                                        ";
            ui_Coins_Organizations = ui_Coins_Organizations
                                        .Replace("<!--Name-->", __DR["Name"].ToString())
                                        .Replace("<!--Coins-->", __DR["Coins"].ToString());
        }
    }
}