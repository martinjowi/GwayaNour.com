using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class ChangeLogin_Default : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {

        ////////////////////////////////////////////////////////////////////////
        if (!Page.IsPostBack)
        {
            hdn_ID.Text = config_AdminID.ToString();
        }
    }


    protected void btn_Save_Click1(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        DataSet DS;
        f_Check_isLoggedIn();

        //-------------------------------------------------

        #region Check on Current Login
        ui_err_Login_notCorrect.Visible = false;
        DS = ref_Basic.DBAcc.DataSetSel(@"
                                            SELECT  [ID] 
                                            FROM    [dbo].[Admins]
                                            WHERE   [UserName]=N'" + Basic.secureStr(txt_UserName.Text)+@"' and 
                                                    [Password]=N'" + Basic.secureStr(txt_Password.Text) + @"' and  
                                                    [ID]="+config_AdminID
                                    );
        if (Basic.f_DS_isEmpty(DS))
        {
            ui_err_Login_notCorrect.Visible = true;
            return;
        }
        #endregion
        #region //Check Username
        /*
        ui_err_UserName_exists.Visible = false;
        DS = ref_Basic.DBAcc.DataSetSel(@"
                                        SELECT  [ID]
                                        FROM    [dbo].[Admins] 
                                        WHERE   [UserName]=N'" + Basic.secureStr(txt_UserName_New.Text) + @"' and 
                                                [ID] <> " + Basic.secureInt(hdn_ID.Text)
                                    );
        if (DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0 && DS.Tables[0].Rows[0][0] != Convert.DBNull)
        {
            ui_err_UserName_exists.Visible = true;
            return;
        }
        */
        #endregion

        //string str_UserName = txt_UserName_New.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_UserName_New.Text) + "'") : "NULL";
        string str_Password = txt_Password_New.Text.Trim() != "" ? ("N'" + Basic.secureStr(txt_Password_New.Text) + "'") : "NULL";

        ref_Basic.DBAcc.CommandExc( @"   
                        UPDATE  [dbo].[Admins]
                        SET     [Password] = " + str_Password + @" 
                        WHERE   [ID] = " + config_AdminID
                               );
        
        //-------------------------------------------------

        Response.Redirect("../Home");
    }
}
