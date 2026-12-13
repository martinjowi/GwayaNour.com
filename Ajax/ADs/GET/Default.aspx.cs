using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_ADs_GET_Default : BASE_Ajax
{
    /*  
        ID ¶ ShowMode ¶ URL_Target ¶ URL ¶ Title ¶ Description ¶ Content ¶ Logo ¶ Image ¶ Source     
        §    .....          
     */
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_User_ID = Request.Form["UserID"];
        if (string.IsNullOrEmpty(str_User_ID))
        {
            str_User_ID = Request.Params["UserID"];
        }
        if (string.IsNullOrEmpty(str_User_ID) 
            || str_User_ID.Trim()=="_")
        {
            str_User_ID = "0";
        }
        string str_LangSymb = Request.Form["LangSymb"];
        if (string.IsNullOrEmpty(str_LangSymb))
        {
            str_LangSymb = Request.Params["LangSymb"];
        }
        string str_FilesFolder = Basic.f_configDomain()+ "/Photos/ADs";

        if (string.IsNullOrEmpty(str_User_ID))
        {
            Response.Write("_");
            Response.End();
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        double dbl_Qnty = Convert.ToDouble(System.Configuration.ConfigurationSettings.AppSettings["WS_ADs_QtyPerFeth"]);

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                        DECLARE @User_ID bigint
                        SET @User_ID = " + Basic.secureInt(str_User_ID) + @"

                        DECLARE @Lang_ID bigint
                        SET @Lang_ID = " + Basic.f_getLangID_FromSymbol(str_LangSymb) + @"

                        DECLARE @Last_Tracking_ID bigint
                        SET @Last_Tracking_ID = (   SELECT  [ADs_Last_Tracking_ID]
                                                    FROM    dbo.[Users]
                                                    WHERE   [ID]=@User_ID                                              )



        
                        SELECT      top " + dbl_Qnty.ToString()+ @" 
                                    [ID]
                                    ,dbo.[f_ADs_Title] (    [ID]
                                                            ,@Lang_ID   ) as [Title]
                                    ,dbo.[f_ADs_Description] (  [ID]
                                                                ,@Lang_ID   ) as [Description]
                                    ,[Tracking_ID]
                                    ,[ShowMode]
                                    ,[Admin_ID]
                                    ,[DeviceType]
                                    ,[On]
                                    ,[ShowOn_From]
                                    ,[ShowOn_To]
                                    ,[isImmediate]
                                    ,[URL]
                                    ,[URL_Target]
                                    ,[Logo_ext]
                                    ,[Image_ext]
                                    ,[Shows_count]
                                    ,[Shows_Max]
                                    ,[Visits_count]
                                    ,[isActive]
                                    ,[audiance_hasMembership]
                                    ,[audiance_Age_From]
                                    ,[audiance_Age_To]
                                    ,[audiance_Gender]
                        FROM        [dbo].[ADs] INNER JOIN (    SELECT  [Gender]
                                                                        ,[Birthdate]
                                                                        ,[Mobile]
                                                                        ,[Register_On]
                                                                        ,[Coins]
                                                                        ,[Points]
                                                                FROM    [dbo].[Users]
                                                                WHERE   [ID]=@User_ID               ) AS [UsersInfo]
                                        ON  (   [audiance_Age_From] is NULL or 
                                                [audiance_Age_From]<DATEDIFF(YY,[Birthdate],getdate())  ) and 
                                            (   [audiance_Age_To] is NULL or 
                                                [audiance_Age_To]>DATEDIFF(YY,[Birthdate],getdate())  ) and 
                                            (   [audiance_Gender] is NULL or 
                                                [audiance_Gender]=[Gender]  )
                        WHERE       dbo.[ADs].[isActive]=1 and 
                                    [Tracking_ID]>dbo.[int_NtoMin]( 3
                                                                    ,@Last_Tracking_ID  )
                        ORDER BY    [Tracking_ID] asc

                                                ");

        if (Basic.f_DS_isEmpty(DS))
        {
            Response.Write("_");
            Response.End();
        }

        #region From Respone
        int i = -1;
        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            i++;

            if (i >= 1)
                Response.Write("§");

            Response.Write(
                DR["ID"].ToString()
                + "¶"
                +Convert.ToInt32(DR["ShowMode"]).ToString()
                + "¶"
                + Convert.ToInt32(DR["URL_Target"]).ToString()
                + "¶"
                + DR["URL"].ToString()
                + "¶"
                +DR["Title"].ToString()
                + "¶"
                + DR["Description"].ToString()
                + "¶"
                + ""
                + "¶"
                + (!Basic.isNULL(DR["Logo_ext"]) ? str_FilesFolder + "/" + DR["ID"].ToString() + "/Logo/_." + DR["Logo_ext"].ToString() : "")
                + "¶"
                + (!Basic.isNULL(DR["Image_ext"]) ? str_FilesFolder + "/" + DR["ID"].ToString() + "/Image/_." + DR["Image_ext"].ToString() : "")
                + "¶"
                + "0"
                            );
        }
        #endregion

        #region update ADs_Last_Tracking_ID for user
        ref_Basic.DBAcc.CommandExc(@"

                    UPDATE  dbo.[Users]
                    SET     [ADs_Last_Tracking_ID]=" + DS.Tables[0].Rows[DS.Tables[0].Rows.Count - 1]["Tracking_ID"].ToString() + @"
                    WHERE   [ID] = " + Basic.secureInt(str_User_ID) + @"

                                 ");
        #endregion
    }
}