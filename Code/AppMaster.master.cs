using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class AppMaster : BASE_MasterPage
{
    public Basic_Common ref_Basic_Common = new Basic_Common();

    public bool var_IsLoggedIn = false;
    public object var_UserName = null;
    public object var_UserCoins = 0;
    public string var_HomeURL = "~/ar/Home/";
    public string var_AccountURL = "~/ar/User-Info/";

    public bool var_IsHome = false;
    public bool var_IsAccount = false;
    public bool var_IsCoins = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
        Load();
    }

    public void Load()
    {
        var_IsLoggedIn = ref_Basic_Common.f_isLoggedIn(false);

        if (var_IsLoggedIn)
        {
            var_UserName = ref_Basic_Common.f_loggedUser_Name();

            if (!Basic.isNULL(config_User_ID))
            {
                DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                        SELECT  dbo.[int_Nto0]([Coins]) as [Coins]
                        FROM    [dbo].[Users]
                        WHERE   [ID]=" + Basic.secureInt(config_User_ID));

                if (!Basic.f_DS_isEmpty(DS))
                {
                    var_UserCoins = DS.Tables[0].Rows[0]["Coins"];
                }
            }
        }

        string strUrl = (Request.RawUrl ?? "").ToLower();
        var_IsHome = strUrl.IndexOf("/home/") >= 0;
        var_IsAccount = strUrl.IndexOf("/user-info/") >= 0;
        var_IsCoins = strUrl.IndexOf("/coins/") >= 0;
    }
}
