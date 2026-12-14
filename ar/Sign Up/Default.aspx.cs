using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SignUp_Default : BASE_Page
{
    public DataRow DR_MembershipType = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                    SELECT  [ID]
                    FROM    [dbo].[Memberships_Types]
                    WHERE   [isActive]=1

                    ");

        if (!Basic.f_DS_isEmpty(DS, 0))
        {
            DR_MembershipType = DS.Tables[0].Rows[0];
        }
    }
}
