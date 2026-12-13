using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_ajax_DDL_Sub_Default : BASE_Ajax
{
    /*
        Params:
            FieldID
            ParentID
            Level
    */
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_HTML = "";
        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@"

                    SELECT      [ID]
                                ,[Value]
                                ,[Field_ID]
                    FROM        [dbo].[DataFields_Options]
                    WHERE       [Parent_ID]=" + Basic.secureInt(Request.Params["ParentID"]) + @" and 
                                [isActive]=1
                    ORDER BY    [Order] asc 

                                        ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            str_HTML += @"
                                    <table border=0 cellpadding=0 cellspacing=0 style='width:100%;'>
                                        <tr>
                                            <td class='uiParent'>
                                                <select class='form-control' id='" + Request.Params["FieldID"] + @"_input" + Request.Params["Level"] + @"' name='" + Request.Params["FieldID"] + @"_input" + Request.Params["Level"] + "' onchange='f_LoadSubOptions(" + Request.Params["FieldID"] + @"," + Convert.ToString(Convert.ToInt32(Request.Params["Level"]) + 1) + @");'>
                                                    <option value='_'>not set</option>
                                                    <!--Options-->
                                                </select>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td id='_" + Request.Params["FieldID"] + @"_input" + Convert.ToString(Convert.ToInt32(Request.Params["Level"]) + 1) + @"' class='uiSub' style='display:none;'>
                                            </td>
                                        </tr>
                                    </table>
                    ";

            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_HTML = str_HTML.Replace("<!--Options-->", @"
                                                <option value='" + DR["ID"].ToString() + @"'>" + DR["Value"].ToString() + @"</option>
                                                <!--Options-->
                                                                    ");
            }
            str_HTML += @"
                                    <script>
                                        $('#_" + Request.Params["FieldID"] + @"_input" + Request.Params["Level"] + @"').show();
                                    </script>
                        ";
            Response.Write(str_HTML);
        }
        else
        {
            Response.Write("-_-");
        }

    }
    
}