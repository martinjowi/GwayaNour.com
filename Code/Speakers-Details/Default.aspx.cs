using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;

public partial class SpeakersDetails_Default : __Content
{
    public DataRow ival_DR = null;
    public string ival_List = null;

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
        str_SQL += @"

            DECLARE @ID bigint
            SET @ID=" + Basic.secureInt(Request.Params["ID"]) + @"

                    ";

        #region Speakers
        str_SQL += @"

            SELECT      *,
                        dbo.[f_Classifications_Name]([ID],@Lang_ID) as [Title],
                        dbo.[f_Classifications_Description]([ID],@Lang_ID) as [Description],
                        dbo.[f_Classifications_Content]([ID],@Lang_ID) as [Content]
            FROM        dbo.[Classifications] 
            WHERE       [ID]=@ID and 
                        dbo.[f_Classifications__isShow](    [ID]
                                                            ,[Parent_ID]
                                                            ,[Category_ID]
                                                            ,[isActive]
                                                            ,1
                                                            ,@User_ID
                                                            ,@User_MembershipType_ID
                                                            ,@User_OnAt
                                                            ,NULL
                                                            ,NULL                       )>=0

                    ";
        #endregion

        
        
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        #endregion

        if (!Basic.f_DS_isEmpty(DS))
            ival_DR = DS.Tables[0].Rows[0];
        else
            return;

        
    }
}