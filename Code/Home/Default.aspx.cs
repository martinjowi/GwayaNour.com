using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Home_Default : BASE_Page
{
    Publisher ref_Publisher = new Publisher();
    public string ival_Banner_TXTs=null;
    public string ival_Banner_IMGs = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        /*
        if(
            !Page.IsPostBack
            &&
            (
                Basic.f_isMobileBrowser_android()
                ||
                Basic.f_isMobileBrowser_ios()
            )
            &&
            string.IsNullOrEmpty(Request.Params["reLoaded"])
          )
        {
            ui_Script.InnerHtml = @"

                <script>
                setTimeout(function(){  

                                        window.location='" + Basic.f_URL_addParam("reLoaded", "1") + @"';

                                    }, 3000);
                </script>

                                    ";
        }
        */
        formContent();
    }
    public void formContent()
    {
        string str_SQL="";
        string str_Temp = "";
        DataSet DS = null;

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                                21
                                ,0
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                SELECT  dbo.[f_Published_HTML](
                                22
                                ,0
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_Banner_IMGs = DS.Tables[0].Rows[0][0].ToString();
            ival_Banner_TXTs = DS.Tables[1].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            string[] var_Banner_Vals;
            var_Banner_Vals = ref_Publisher.formHTML_HomepageSlider(config_Lang_ID, config_Lang_Symb, config_LTR, config_MembershipType_ID, config_LinkTxt.Text);
            ival_Banner_IMGs = var_Banner_Vals[0];
            ival_Banner_TXTs = var_Banner_Vals[1];
        }
        #endregion
    }
}