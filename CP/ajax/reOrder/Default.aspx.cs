using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_reOrder_Default : BASE_Ajax
{
    public string str_Status = "";
    public string str_Table = "";
    public string str_Where = "";
    public double int_ProductItem_Height = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        str_Table = Server.UrlDecode(Request.Params["Table"]);
        str_Where = Request.Params["Where"] != null && Request.Params["Where"].Trim() != "" ? Server.UrlDecode(Request.Params["Where"]) : null;
        if (!Page.IsPostBack)
        {
            f_reOrder(Convert.ToInt32(Request.Params["ID"]), Convert.ToInt32(Request.Params["OrderInc"]));
            Response.Write("1");
        }
    }
    //---------------------------------------------------------------------------------------------------


    protected void f_reOrder(double _ID, int _OrderInc)
    {
        string str_SQL = "";
        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@"    

            SELECT      * 
            FROM        (   SELECT  [ID]
                                    ,[Order]
                            FROM    [dbo].[" + str_Table + @"]"
                                +(str_Where!=null?@"
                            WHERE   "+str_Where.Replace("&"," and "):"")
                                             +@"
                        ) AS [Table] 
            ORDER BY    [Order] ASC,
                        [ID] ASC

                                        ");

        int int_Curr_Pos = -1;
        int int_Order = 1;
        for (int i = 0; i < DS.Tables[0].Rows.Count; i++)
        {
            if (Convert.ToDouble(DS.Tables[0].Rows[i]["ID"]) == _ID)
            {
                int_Curr_Pos = i;
                break;
            }
            DS.Tables[0].Rows[i]["Order"] = int_Order;
            int_Order++;
        }

        if (int_Curr_Pos < 0
            || int_Curr_Pos + _OrderInc > DS.Tables[0].Rows.Count - 1
            || int_Curr_Pos + _OrderInc < 0)
        {
            return;
        }

        int int_Order_Curr = 1;


        for (int i = 0; i < DS.Tables[0].Rows.Count; i++)
        {
            if (i == int_Curr_Pos + _OrderInc)
            {
                str_SQL += @"
                                UPDATE  [dbo].[" + str_Table + @"]
                                SET     [Order] = " + Convert.ToString(int_Order_Curr + ((1 + _OrderInc) / 2)) + @"
                                WHERE   [ID] = " + _ID.ToString() + @"  
                            ";
                int_Order_Curr -= ((-1 + _OrderInc) / 2);
            }
            if (Convert.ToDouble(DS.Tables[0].Rows[i]["ID"]) != _ID)
            {
                str_SQL += @"
                                UPDATE  [dbo].["+str_Table+@"]
                                SET     [Order] = " + int_Order_Curr.ToString() + @"
                                WHERE   [ID] = " + DS.Tables[0].Rows[i]["ID"].ToString() + @"   
                            ";
                int_Order_Curr++;
            }
        }

        if (str_SQL.Trim() != "")
        {
            ref_Basic.DBAcc.CommandExc(str_SQL);
            str_SQL = "";
        }
    }
}