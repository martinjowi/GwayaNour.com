using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class __List : BASE_Page
{
    Publisher ref_Publisher = new Publisher();

    public int config_Style;
    public string ival_Title = null;
    public string ival_Banner = null;
    public string ival_List = null;
    public string ival_Categories = null;

    public DataRow DR_Category = null;

    public object config_CategoryID = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        config_CategoryID = Request.Params["CategoryID"];
        formContent();
    }
    public void formContent()
    {
        DataSet DS = null;

        string str_SQL = "";
        string str_Temp = "";


        #region Categories - GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                               3
                                ," + (!Basic.isNULL(config_CategoryID) ? Basic.secureInt(config_CategoryID) : "0") + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Categories = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            ival_Categories = ref_Publisher.formHTML_CategoriesLinks_inList(config_Style, config_Lang_ID, config_MembershipType_ID, config_CategoryID);
        }
        #endregion
        //Response.Write(config_MembershipType_ID); Response.End();
        #region List - GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                               2
                                ," + (!Basic.isNULL(config_CategoryID) ? Basic.secureInt(config_CategoryID) : "0") + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_List = DS.Tables[0].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            ival_List = ref_Publisher.formHTML_ListArticles(config_Style, config_Lang_ID, config_Lang_Symb, config_LTR, config_MembershipType_ID, config_CategoryID);
        }
        #endregion



        str_SQL += @"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

            DECLARE @User_ID bigint
            SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()








            SELECT      [ID]
                        ,dbo.[f_Categories_Name](   [ID]
                                                    ,@Lang_ID   ) as [Title]
                        ,dbo.[f_Categories_Description](    [ID]
                                                            ,@Lang_ID   ) as [Description]
                        ,dbo.[f_Categories_LinkTxt](    [ID]
                                                        ,@Lang_ID   ) as [LinkTxt]
                        ,[List_StructureType_ID]
                        ,[Type_ID]
                        ,[bannerH_ext]
                        ,[bannerV_ext]
                        ,[isShowInHP]
                        ,[Order]
                        ,dbo.[f_Categories__isShow](    [ID]
                                                        ,[Parent_ID]
                                                        ,[From_OnAt]
                                                        ,[To_OnAt]
                                                        ,[isActive]
                                                        ,[isActive_sys]
                                                        ,[isShowInMenu]
                                                        ,1
                                                        ,@User_ID
                                                        ,@User_MembershipType_ID
                                                        ,@User_OnAt
                                                        ,NULL                       ) as [__isShow]
            FROM        [dbo].[Categories]
            WHERE       [ID]=" + Basic.secureInt(config_CategoryID) + @"

                                        ";
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        DR_Category = DS.Tables[0].Rows[0];
    }
}