using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class TEACHER_Basic_Common
{
    public Basic ref_Basic = new Basic();

	public TEACHER_Basic_Common()
    {
        
	}

    public string formHTML_EvaluationsOptions(double _EventType_ID)
    {
        string str_SQL = @"

            SELECT      *
            FROM        (   SELECT  [ID] as [EventsEvalFields.ID]
                                    ,[Name] as [EventsEvalFields.Name]
                                    ,[Order] as [EventsEvalFields.Order]
                            FROM    [dbo].[Events_EvalFields]
                            WHERE   [isActive]=1 and 
                                    [EventType_ID]="+Basic.secureInt(_EventType_ID)+@"  ) AS [Events_EvalFields]
                        INNER JOIN (    SELECT  [ID]
                                                ,[Name]
                                                ,[Order]
                                                ,[EvalField_ID]
                                                ,[Coins]
                                        FROM    [dbo].[Events_Evaluations_Options]
                                        WHERE   [isActive]=1                        ) AS [Events_Evaluations_Options]
                            ON [Events_EvalFields].[EventsEvalFields.ID]=[Events_Evaluations_Options].[EvalField_ID]
            ORDER BY    [EventsEvalFields.Order] ASC,
                        [Order] ASC

                                                    ";

        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        return formHTML_EvaluationsOptions(DS.Tables[0]);
    }
    static public string formHTML_EvaluationsOptions(DataTable _DT)
    {
        string var_retVal = "";
        object var_Fields_CurrID = null;
        object var_Options_CurrID = null;

        foreach (DataRow __DR in _DT.Rows)
        {
            #region Field
            if (var_Fields_CurrID == null
                || Convert.ToDouble(var_Fields_CurrID) != Convert.ToDouble(__DR["EventsEvalFields.ID"]))
            {
                var_Fields_CurrID = Convert.ToDouble(__DR["EventsEvalFields.ID"]);
                #region field END
                if (!string.IsNullOrEmpty(var_retVal))
                {
                    var_retVal += @"

                    </div>

                                    ";
                }
                #endregion
                #region field START
                var_retVal += @"

                    <div id='field_" + __DR["EventsEvalFields.ID"].ToString() + @"' class='-Field'>
                        <label>" + __DR["EventsEvalFields.Name"].ToString() + @"</label>

                              ";
                #endregion
            }
            #endregion
            #region Options
            var_retVal += @"

                <div id='option_" + __DR["ID"].ToString() + @"' class='-Option'>
                    <table border='0' cellpadding='0' cellspacing='0'>
                        <tr>
                            <td>
                                <input type='radio' class='-setUserOption' 
                                    name='option_--userID--_" + __DR["EventsEvalFields.ID"].ToString() + @"' 
                                    title='" + __DR["Name"].ToString() + @"' 
                                    value='" + __DR["ID"].ToString() + @"' 
                                    eventID='--eventID--' 
                                    studentID='--userID--' 
                                    --isChecked_" + __DR["ID"].ToString() + @"_isChecked-- ></td>
                            <td><div>" + __DR["Name"].ToString() + " (" + __DR["Coins"].ToString() + ")" + @"</div></td>
                        </tr>
                    </table>
                </div>

                            ";
            #endregion
        }
        #region field END
        if (!string.IsNullOrEmpty(var_retVal))
        {
            var_retVal += @"

                    </div>

                           ";
        }
        #endregion
        return var_retVal;
    }
}
