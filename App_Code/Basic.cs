using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class Basic
{
    //public DBAccess.DBAccess DBAcc;
    public DBAccess.DBAccess DBAcc;

    public static string config_ModuleID = "0";

    public string str_Format_Date = "dd MMM yyyy";
    public string str_Format_Time = "hh:mm:ss tt";
    public string str_Format_DateTime = "dd MMM yyyy hh:mm:ss tt";

	public Basic()
    {
        #region Set DBacc
        DBAcc = new DBAccess.DBAccess(System.Configuration.ConfigurationSettings.AppSettings["WS_connstr"]);
        #endregion
	}

    public string f_Get_UserCountry()
    {
        return "eg";
    }

    public static string f_URL_shortcutsReplace(string _URL)
    {
        return _URL.Replace("-XEX-", "=");
    }
    public static string secureInt(object _Val)
    {
        return Convert.ToDouble(_Val).ToString();
    }
    public static string secureStr(object _Val)
    {
        return _Val.ToString().Replace("'", "''");
    }
    public static string secureDate(object _Val)
    {
        return secureDateTime(_Val.ToString(), "dd MMM yyyy");
    }
    public static string secureDateTime(object _Val)
    {
        return secureDateTime(_Val, "dd MMM yyyy hh:mm:ss tt");
    }
    public static string secureTime(object _Val)
    {
        return secureDateTime(_Val, "hh:mm:ss tt");
    }
    public static string secureDateTime(object _Val, string _Format)
    {
        return Convert.ToDateTime(_Val).ToString(_Format);
    }
    public static string formateOffer(object _Val)
    {
        return String.Format("{0:#,#.}", _Val);
    }
    public static string formateMoney(object _Val)
    {
        return String.Format("{0:#,#.}", _Val);
    }
    public static string f_Time_format_forList(object _Date)
    {
        try
        {
            return Convert.ToDateTime("1 jan 2000 " + _Date.ToString()).ToString("hh:mmtt");
        }
        catch
        {
            return Convert.ToDateTime(_Date.ToString()).ToString("hh:mmtt");
        }
    }
    public static string f_Time_format_forList_24H(object _Date)
    {
        try
        {
            return Convert.ToDateTime("1 jan 2000 " + _Date.ToString()).ToString("hh:mm");
        }
        catch
        {
            return Convert.ToDateTime(_Date.ToString()).ToString("HH:mm");
        }
    }
    public string f_FileExtension(string _File)
    {
        return (_File.Substring(_File.LastIndexOf(".")+1));
    }

    //-----------------------------------------------------------------


    public static string f_configDomain()
    {
        return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + HttpContext.Current.Request.ApplicationPath;
    }
    public static double f_Dates_diffYears(DateTime start, DateTime end)
    {
        return (end.Year - start.Year - 1) +
            ((
                (end.Month > start.Month) ||
                (
                    (end.Month == start.Month) && (end.Day >= start.Day)
                )
            ) ? 1 : 0);
    }
    public static double f_Int_errTo0(object _Val)
    {
        try
        {
            return Convert.ToDouble(_Val);
        }
        catch
        {
            return 0;
        }
    }
    public static string f_str_fill(object _Val, string _fillVal, double _Length, int _Dir)
    {
        if (_Val.ToString().Length >= _Length)
        {
            return _Val.ToString();
        }

        return f_str_fill(
                            _Dir == 1 ?
                                (_Val.ToString() + _fillVal)
                                :
                                (_fillVal + _Val.ToString())
                            , _fillVal
                            , _Length
                            , _Dir
                        );
    }

    public static int f_isApp()
    {
        /*
            retVal:     0   ->  not App
                        1   ->  is app - Android
                        2   ->  is app - ios
        */

        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;

        if (context.Request.Params["app"] != null)
        {
            return Convert.ToInt32(context.Request.Params["app"].Trim());
        }

        return 0;
    }
    public static bool f_isMobileBrowser()
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;

        //FIRST TRY BUILT IN ASP.NT CHECK
        if (context.Request.Browser.IsMobileDevice)
        {
            return true;
        }
        //THEN TRY CHECKING FOR THE HTTP_X_WAP_PROFILE HEADER
        if (context.Request.ServerVariables["HTTP_X_WAP_PROFILE"] != null)
        {
            return true;
        }
        //THEN TRY CHECKING THAT HTTP_ACCEPT EXISTS AND CONTAINS WAP
        if (context.Request.ServerVariables["HTTP_ACCEPT"] != null &&
            context.Request.ServerVariables["HTTP_ACCEPT"].ToLower().Contains("wap"))
        {
            return true;
        }
        //AND FINALLY CHECK THE HTTP_USER_AGENT 
        //HEADER VARIABLE FOR ANY ONE OF THE FOLLOWING
        if (context.Request.ServerVariables["HTTP_USER_AGENT"] != null)
        {
            //Create a list of all mobile types
            string[] mobiles =
                new[]
                {
                    "midp", "j2me", "avant", "docomo",
                    "novarra", "palmos", "palmsource",
                    "240x320", "opwv", "chtml",
                    "pda", "windows ce", "mmp/",
                    "blackberry", "mib/", "symbian",
                    "wireless", "nokia", "hand", "mobi",
                    "phone", "cdm", "up.b", "audio",
                    "SIE-", "SEC-", "samsung", "HTC",
                    "mot-", "mitsu", "sagem", "sony"
                    , "alcatel", "lg", "eric", "vx",
                    "NEC", "philips", "mmm", "xx",
                    "panasonic", "sharp", "wap", "sch",
                    "rover", "pocket", "benq", "java",
                    "pt", "pg", "vox", "amoi",
                    "bird", "compal", "kg", "voda",
                    "sany", "kdd", "dbt", "sendo",
                    "sgh", "gradi", "jb", "dddi",
                    "moto", "iphone"
                };

            //Loop through each item in the list created above 
            //and check if the header contains that text
            foreach (string s in mobiles)
            {
                if (context.Request.ServerVariables["HTTP_USER_AGENT"].
                                                    ToLower().Contains(s.ToLower()))
                {
                    return true;
                }
            }
        }

        return false;
    }
    public static bool f_isMobileBrowser_android()
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;

        var agent = context.Request.UserAgent.ToLower();

        // Check if IOS
        if (agent == null)
        {
        }
        else if (agent.Contains("android"))
        {
            return true;
        }

        return false;
    }
    public static bool f_isMobileBrowser_ios()
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;

        var agent = context.Request.UserAgent.ToLower();

        // Check if IOS
        if (agent == null)
        {
        }
        else if (agent.Contains("ios") || agent.Contains("iphone") || agent.Contains("ipad") || agent.Contains("ipad"))
        {
            return true;
        }

        return false;
    }
    public static object f_Nany(object _Val)
    {
        if (_Val == Convert.DBNull)
        {
            return null;
        }
        return _Val;
    }
    public static HttpCookie f_Cookie(string _Key)
    {
        HttpContext context = HttpContext.Current;
        string var_Prefix = System.Configuration.ConfigurationSettings.AppSettings["WS_Name"] + "__";
        return context.Request.Cookies[var_Prefix + _Key];
    }
    public static bool f_Cookie_Exists(string _Key)
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;
        if (f_Cookie(_Key) != null
            && f_Cookie(_Key).Value != null
            && f_Cookie(_Key).Value.Trim() != "")
        {
            return true;
        }
        return false;
    }
    public static bool f_Cookie_Exists(string _Key, string _Value)
    {
        HttpContext context = HttpContext.Current;
        if (f_Cookie_Exists(_Key)
            && f_Cookie(_Key).Value.Trim() == _Value)
        {
            return true;
        }
        return false;
    }
    public static void f_Cookie_Add(string _Key, object _Val, object _expPeriod)
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;
        string var_Prefix = System.Configuration.ConfigurationSettings.AppSettings["WS_Name"] + "__";

        if (f_Cookie_Exists(_Key))
        {
            context.Response.Cookies[var_Prefix + _Key].Value = f_Nany(_Val) != null ? _Val.ToString() : null;
            return;
        }

        HttpCookie cookie = new HttpCookie(var_Prefix + _Key);
        cookie.Value = f_Nany(_Val) != null ? _Val.ToString() : null;
        cookie.Expires = DateTime.Now.AddMinutes(_expPeriod != null ? Convert.ToInt32(_expPeriod) : 525600);
        context.Response.Cookies.Add(cookie);
    }
    public static void f_Cookie_Delete(string _Key)
    {
        //GETS THE CURRENT USER CONTEXT
        HttpContext context = HttpContext.Current;
        string var_Prefix = System.Configuration.ConfigurationSettings.AppSettings["WS_Name"] + "__";

        if (f_Cookie_Exists(_Key))
        {
            HttpCookie Cookie = f_Cookie(_Key);
            Cookie.Value = null;
            Cookie.Expires = DateTime.Now.AddYears(-10);
            context.Response.Cookies.Add(Cookie);
        }
    }
    public static object f_Cookie_Get(string _Key, object _retNotFound)
    {
        HttpContext context = HttpContext.Current;
        if (f_Cookie_Exists(_Key))
            return f_Cookie(_Key).Value;
        return _retNotFound;
    }
    public static bool f_File_isPhoto(object _Filename)
    {
        if (_Filename == null ||
            _Filename.ToString().Trim() == "")
            return false;
        //-------------------------------------------------
        if (_Filename.ToString().ToLower().EndsWith(".jpg")
            || _Filename.ToString().ToLower().EndsWith(".jpeg")
            || _Filename.ToString().ToLower().EndsWith(".bmp")
            || _Filename.ToString().ToLower().EndsWith(".gif")
            || _Filename.ToString().ToLower().EndsWith(".tiff")
            || _Filename.ToString().ToLower().EndsWith(".png"))
        {
            return true;
        }
        return false;
    }
    public static bool isNULL(object _Val)
    {
        if (_Val == null
            || _Val == Convert.DBNull)
            return true;

        return false;
    }
    public static double num_Nto0(object _Val)
    {
        if (Basic.isNULL(_Val))
            return 0;

        return Convert.ToDouble(_Val);
    }
    public static bool num_inVals(object _Num, object []_Vals)
    {
        foreach (object _obj in _Vals)
            if (Convert.ToDouble(_Num) == Convert.ToDouble(_obj))
                return true;

        return false;
    }
    public static bool bool_isTrue(object _Val)
    {
        if (_Val.ToString().Trim() == "1")
            return true;

        if (_Val.ToString().Trim() == "0")
            return false;

        if (_Val == null
            || _Val == Convert.DBNull
            || !Convert.ToBoolean(_Val) )
            return false;

        return true;
    }
    public static bool string_isEqual(object _Val_1, object _Val_2)
    {
        if (isNULL(_Val_1) && isNULL(_Val_2))
            return true;

        if (isNULL(_Val_1) || isNULL(_Val_2))
            return false;

        //----------

        if (string.Equals(_Val_1, _Val_2))
            return true;

        //---------

        return false;
    }
    public static string string_numARtoEN(object _Val)
    {
        return _Val.ToString()
            .Replace("٠", "0")
            .Replace("١", "1")
            .Replace("٢", "2")
            .Replace("٣", "3")
            .Replace("٤", "4")
            .Replace("٥", "5")
            .Replace("٦", "6")
            .Replace("٧", "7")
            .Replace("٨", "8")
            .Replace("٩", "9");
    }
    public static string f_Minute_to_Hour(object _Val)
    {
        return Math.Round(Convert.ToDouble(_Val) / Convert.ToDouble(60), 2).ToString();
    }
    public static string f_Minutes_format_Time(object _Val)
    {
        return TimeSpan.FromMinutes(Convert.ToInt32(_Val)).ToString(@"hh\:mm");
    }

    public static object f_Mobile__ForDBuse(object _Val)
    {
        if (Basic.f_Int_errTo0(_Val) <= 0)
        {
            return 0;
        }
        else
        {
            return Convert.ToDouble("1" + _Val.ToString());
        }
    }
    public static object f_Mobile__fromDB(object _Val)
    {
        if (_Val != null && _Val != Convert.DBNull)
        {
            return _Val.ToString().Substring(1);
        }

        return _Val;
    }

    public static object f_ID__ForUI(object _Val)
    {
        if (_Val == null
            || _Val==Convert.DBNull)
            return _Val;
        //XXXXXXX
        return Convert.ToDouble(_Val) < 0 ?
                ("0" + Convert.ToString(Convert.ToDouble(_Val) * -1)) 
                :
                ("1" + Convert.ToString(_Val));
    }
    public static object f_ID__FromUI(object _Val)
    {
        return (
                _Val.ToString().StartsWith("0") ?
                "-"
                :
                ""
               ) + _Val.ToString().Substring(1);
    }

    public static void f_Session_Set(string _Name, object _Val)
    {
        System.Web.SessionState.HttpSessionState Session = HttpContext.Current.Session;

        //-----------

        Session[_Name]=_Val;
    }
    public static object f_Session_Val(string _Name)
    {
        System.Web.SessionState.HttpSessionState Session = HttpContext.Current.Session;

        //-----------

        if (Session[_Name] == null || string.IsNullOrEmpty(Session[_Name].ToString()))
        {
            return null;
        }
        else
        {
            return Session[_Name].ToString();
        }
    }
    public static void f_Session_Clear(string _Name)
    {
        System.Web.SessionState.HttpSessionState Session = HttpContext.Current.Session;

        //-----------

        Session[_Name] = null;
    }

    public static string color_GenerateRGB(string Color)
    {
        System.Drawing.Color color = System.Drawing.ColorTranslator.FromHtml(Color);
        int r = Convert.ToInt16(color.R);
        int g = Convert.ToInt16(color.G);
        int b = Convert.ToInt16(color.B);
        return string.Format("{0}, {1}, {2}", r, g, b);
    }

    public static bool f_Param_isPassed(string _Param_Name)
    {

        //GETS THE CURRENT USER CONTEXT
        HttpRequest Request = HttpContext.Current.Request;

        if (Request.Params[_Param_Name] != null && Request.Params[_Param_Name].Trim() != "")
        {
            return true;
        }

        return false;
    }
    public static bool f_isEmbed()
    {
        if (!f_Param_isPassed("isEmbed"))
        {
            return false;
        }

        if (HttpContext.Current.Request.Params["isEmbed"].Trim() == "1")
        {
            return true;
        }

        return false;
    }
    public static bool f_isNoFilterBar()
    {
        if (!f_Param_isPassed("isNoFilterBar"))
        {
            return false;
        }

        if (HttpContext.Current.Request.Params["isNoFilterBar"].Trim() == "1")
        {
            return true;
        }

        return false;
    }
    public static bool f_DS_isEmpty(DataSet _DS) { return f_DS_isEmpty(_DS, 0); }
    public static bool f_DS_isEmpty(DataSet _DS, int _Table)
    {
        if (_DS != null
            && _DS.Tables.Count >= _Table + 1
            && _DS.Tables[_Table].Rows.Count >= 1
            && _DS.Tables[_Table].Rows[0][0] != Convert.DBNull)
        {
            return false;
        }
        return true;
    }

    //-----------------------------------------------------------------

    public int[] f_DS_indeces_forVal(DataSet _DS, int _TableIndex, string _colName, string _Val, bool _ExactVal, bool _FirstFound)
    {
        /*
            return rows indeces by searching all rows for the given value in the given column
            _ExactVal   :   1 : column=Val
                            0 : Val found in column          
         ************************************************************************************/
        

        int[] retVal;
        //---------------------------------

        int int_colIndex=_DS.Tables[_TableIndex].Columns.IndexOf(_colName);
        if(int_colIndex==null || int_colIndex<0)return null;

        int int_rowIndex=0;
        string str_rowsIndecesArr="";

        #region Search
        foreach (DataRow DR in _DS.Tables[_TableIndex].Rows)
        {
            if (DR[int_colIndex] != Convert.DBNull &&
                (
                    (_ExactVal && DR[int_colIndex].ToString() == _Val)
                    ||
                    (!_ExactVal && DR[int_colIndex].ToString().IndexOf(_Val) >= 0)
                )
              )
            {
                if (_FirstFound)
                {
                    retVal = new int[1];
                    retVal[0] = int_rowIndex;
                    return retVal;
                }
                else
                {
                    str_rowsIndecesArr += str_rowsIndecesArr.Trim() != "" ? "," : "";
                    str_rowsIndecesArr += int_rowIndex.ToString();
                }
            }
            int_rowIndex++;
        }
        #endregion

        if (str_rowsIndecesArr.Trim()=="")return null;

        #region Set retVal
        retVal =new int[str_rowsIndecesArr.Split(new char[]{','}).Length];
        int i=0;
        foreach (string str in str_rowsIndecesArr.Split(new char[] { ',' }))
        {
            retVal[i] = Convert.ToInt32(str);
            i++;
        }
        #endregion

        //---------------------------------

        return retVal;
    }
    public void f_Error(int _errCode, HttpResponse _Response)
    {
        /*
            1   ->  no Location
            2   ->  no Langs
        */
        _Response.End();
    }
    public string f_Link(string _Link, string _Params, bool _TrackParams, HttpRequest _Request)
    {
        string str_URL = _Link;
        //--------------------------------------------
        if (_TrackParams)
        {
            //Module_ID
            if (f_URL_hasParam(_Request.RawUrl, "M"))
            {
                str_URL = f_URL_addParam(str_URL, "M", f_URL_getParam(_Request.RawUrl, "M"));
            }

            //Currency_ID
            if (f_URL_hasParam(_Request.RawUrl, "CurID"))
            {
                str_URL = f_URL_addParam(str_URL, "CurID", f_URL_getParam(_Request.RawUrl, "CurID"));
            }

            //Currency_Symbol
            if (f_URL_hasParam(_Request.RawUrl, "CurSmbl"))
            {
                str_URL = f_URL_addParam(str_URL, "CurSmbl", f_URL_getParam(_Request.RawUrl, "CurSmbl"));
            }
        }
        //--------------------------------------------
        if (_Params != null && _Params.Trim()!="")
        {
            str_URL = f_URL_addParams(str_URL, _Params);
        }
        //--------------------------------------------
        return str_URL;
    }
    public string f_GetIPAddress(System.Web.HttpContext _context)
    {
        string ipAddress = _context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipAddress))
        {
            string[] addresses = ipAddress.Split(',');
            if (addresses.Length != 0)
            {
                return addresses[0];
            }
        }

        return _context.Request.ServerVariables["REMOTE_ADDR"];
    }

    public static string f_Date_format_forEntry(object _Date)
    {
        return Convert.ToDateTime(_Date).ToString("dd MMM yyyy");
    }
    public static string f_Date_format_forList(object _Date)
    {
        return Convert.ToDateTime(_Date).ToString("dd/MM/yyyy");
    }
    public static string f_DateTime_format_forList(object _Date)
    {
        if (_Date == null || _Date==Convert.DBNull)
            return "";

        return Convert.ToDateTime(_Date).ToString("dd/MM/yyyy hh:mm tt");
    }
    public static string f_DateTime_format_forEntry(object _Date)
    {
        return Convert.ToDateTime(_Date).ToString("dd MMM yyyy hh:mm:ss tt");
    }
    public static DateTime f_TodayNow()
    {
        return DateTime.Now;
    }

    public static string f_URL_Tracked(string _URL, string _Params)
    {
        return f_URL_addParams(_URL, _Params);
    }
    public static bool f_URL_hasParam(string _Param_Key)
    {
        return f_URL_hasParam(HttpContext.Current.Request.RawUrl, _Param_Key);
    }
    public static bool f_URL_hasParam(string _URL, string _Param_Key)
    {
        if (_URL.ToLower().IndexOf("?" + _Param_Key.ToLower() + "=") >= 0
            || _URL.ToLower().IndexOf("&" + _Param_Key.ToLower() + "=") >= 0)
        {
            return true;
        }
        return false;
    }
    public static string f_URL_addParam(string _Param_Key, string _Param_Value)
    {
        return f_URL_addParam(HttpContext.Current.Request.RawUrl, _Param_Key, _Param_Value);
    }
    public static string f_URL_addParam(string _URL, string _Param_Key, string _Param_Value)
    {
        string str_retURL = _URL;
        str_retURL = f_URL_removeParam(str_retURL, _Param_Key);
        str_retURL = str_retURL.EndsWith("?") ? str_retURL.Replace("?", "") : str_retURL;
        str_retURL += str_retURL.IndexOf("?") > 0 ? "&" : "?";
        str_retURL += _Param_Key + "=" + _Param_Value;
        return str_retURL;
    }
    public static string f_URL_addParams(string _Params)
    {
        return f_URL_addParams(HttpContext.Current.Request.RawUrl, _Params);
    }
    public static string f_URL_addParams(string _URL, string _Params)
    {
        if (_Params == null || _Params.Trim() == "")
        {
            return _URL;
        }

        //--------------------

        string str_URL = _URL;

        foreach (string _Param in _Params.Split(new char[] { '&' }))
        {
            str_URL = f_URL_addParam(str_URL, _Param.Split(new char[] { '=' })[0], _Param.Split(new char[] { '=' })[1]);
        }
        return str_URL;
    }
    public static string f_URL_removeParams(string _Params)
    {
        return f_URL_removeParams(HttpContext.Current.Request.RawUrl, _Params);
    }
    public static string f_URL_removeParams(string _URL, string _Params)
    {
        if (_Params == null || _Params.Trim() == "")
        { return _URL; }
        //-----------
        string str_RET = _URL;
        foreach (string _Param0 in _Params.Split(new char[] { '&' }))
        {
            foreach (string _Param1 in _Param0.Split(new char[] { ',' }))
            {
                str_RET = f_URL_removeParam(str_RET, _Param1);
            }
        }
        return str_RET;
    }
    public static string f_URL_removeParam(string _Param)
    {
        return f_URL_removeParam(HttpContext.Current.Request.RawUrl, _Param);
    }
    public static string f_URL_removeParam(string _URL, string _Param)
    {
        string str_URL = "";
        int int_indexStart = 0;
        int int_indexEnd = 0;

        str_URL = _URL;

        #region get start index
        int_indexStart = str_URL.ToLower().IndexOf("?" + _Param.ToLower() + "=");
        if (int_indexStart < 0)
            int_indexStart = str_URL.ToLower().IndexOf("&" + _Param.ToLower() + "=");
        #endregion

        if (int_indexStart <= 0)
            return str_URL;
        //int_indexStart += 1;

        #region get end index
        int_indexEnd = str_URL.ToLower().IndexOf("&", int_indexStart + 1);
        if (int_indexEnd < 0)
            int_indexEnd = str_URL.Length;
        int_indexEnd -= 1;
        #endregion

        str_URL = str_URL.Remove(int_indexStart, int_indexEnd - int_indexStart + 1);
        str_URL += "^rmv^";
        str_URL = str_URL.Replace("?&", "?").Replace("&&", "&").Replace("?^rmv^", "").Replace("&^rmv^", "").Replace("^rmv^", "")
            .Replace("/&", "/?").Replace(".aspx&", ".aspx?").Replace(".php&", ".php?").Replace(".html&", ".html?").Replace(".htm&", ".htm?");


        return str_URL;
    }
    public static string f_URL_getParam(string _Param)
    {
        return f_URL_getParam(HttpContext.Current.Request.RawUrl, _Param);
    }
    public static string f_URL_getParam(string _URL, string _Param)
    {
        string str_URL = "";
        int int_indexStart = 0;
        int int_indexEnd = 0;

        str_URL = _URL;

        #region get start index
        int_indexStart = str_URL.ToLower().IndexOf("?" + _Param.ToLower() + "=");
        if (int_indexStart < 0)
            int_indexStart = str_URL.ToLower().IndexOf("&" + _Param.ToLower() + "=");
        #endregion

        if (int_indexStart <= 0)
            return null;
        int_indexStart += _Param.Length + 2;

        #region get end index
        int_indexEnd = str_URL.ToLower().IndexOf("&", int_indexStart);
        if (int_indexEnd < 0)
            int_indexEnd = str_URL.Length;
        int_indexEnd -= 1;
        #endregion

        return str_URL.Substring(int_indexStart, int_indexEnd - int_indexStart + 1);
    }
    public static string f_URL_removeQueryPart(string _Val)
    {
        return f_URL_removeQueryPart(HttpContext.Current.Request.RawUrl, _Val);
    }
    public static string f_URL_removeQueryPart(string _URL, string _Val)
    {
        return Convert.ToString(_URL + "^!^")
                .Replace("?" + _Val + "&", "")
                .Replace("&" + _Val + "&", "")
                .Replace("?" + _Val + "^!^", "")
                .Replace("&" + _Val + "^!^", "")
                .Replace("^!^", "");
    }
    public static string f_URL_addQueryPart(string _Val)
    {
        return f_URL_addQueryPart(HttpContext.Current.Request.RawUrl,_Val);
    }
    public static string f_URL_addQueryPart(string _URL, string _Val)
    {
        return f_URL_removeQueryPart(_URL, _Val)
                + (_URL.IndexOf("?") < 0 ? "?" : "&")
                + _Val;
    }
    public static string f_URL_getLangSymbol()
    {
        return f_URL_getLangSymbol(HttpContext.Current.Request.RawUrl);
    }
    public static string f_URL_getLangSymbol(string _URL)
    {
        if (_URL.ToLower().Contains("/en/") || _URL.ToLower().Contains("\\en\\"))
        { return "en"; }
        else
        { return "ar"; }
    }
    public static object f_getLangID_FromSymbol(string _LangSymbol)
    {
        switch (_LangSymbol.ToLower().Trim())
        {
            case "en":
                return 1;
                break;
            case "ar":
                return 2;
                break;
        }
        return 1;
    }
    public object f_getLangSymbol_FromID(object _LangID)
    {
        switch (Convert.ToInt32(_LangID))
        {
            case 1:
                return "en";
                break;
            case 2:
                return "ar";
                break;
        }
        return 1;
    }
    public bool f_getLangLTR_FromID(object _LangID)
    {
        switch (Convert.ToInt32(_LangID))
        {
            case 1:
                return true;
                break;
            case 2:
                return false;
                break;
        }
        return true;
    }
    public object f_getDefaultCurrencyID(object _Module_ID, object _Location_ID)
    {
        return 1;
    }
    public object f_getCurrencySymbol_FromID(object _CurrencyID, object _LangID)
    {
        return "LE";
    }
    //----------------------------------------------------------------


    public bool f_admin_hasPrivilege(object _Admin_ID, object _Admin_Level, object _Client_ID, bool _isViewEdit)
    {
        if (_Client_ID == null
            || _Client_ID == Convert.DBNull
            || string.IsNullOrEmpty(_Client_ID.ToString()))
        {
            return true;
        }

        //-----------------------------------------------------

        switch (Convert.ToInt32(_Admin_Level))
        {
            case 0:
            case 1:
                return true;
                break;
            case 2:
                if (_isViewEdit)
                    return true;
                else
                {
                    if (f_Clients_isByAdmin(_Admin_ID, _Client_ID))
                        return true;
                }
                break;
            case 3:
                if (f_Clients_isByAdmin(_Admin_ID, _Client_ID))
                    return true;
                break;
        }

        return false;
    }
    public bool f_Clients_isByAdmin(object _Admin_ID, object _Client_ID)
    {
        return Convert.ToBoolean(DBAcc.DataSetSel(" SELECT dbo.[f_Client_isByAdmin](" + secureInt(_Client_ID) + "," + secureInt(_Admin_ID) + ")").Tables[0].Rows[0][0]);
    }
    
}


public class SQLList
{
    //public DBAccess.DBAccess DBAcc;
    public string[] Vals;
    public string SQL;
    public int Count;
    public DBAccess_wLog.DBAccess_wLog DBAcc;

    public SQLList()
    {
        Vals = new string[0];
        SQL = "";
        Count = 0;
        DBAcc = new DBAccess_wLog.DBAccess_wLog();
    }
    public SQLList(DBAccess_wLog.DBAccess_wLog _DBAcc, string _SQL)
    {
        Vals = new string[0];

        SQL = _SQL;
        DBAcc = _DBAcc;
        Count = 0;

        f_FillVals();
    }

    public void f_FillVals()
    {
        if (SQL == "")
        {
            return;
        }
        //------------------------------------------
        //if(str_SQL.IndexOf("ORDER BY")<0)
        //{
        //    str_SQL+=" ORDER BY [ID] asc ";
        //}
        //------------------------------------------
        DataSet DS = DBAcc.DataSetSel(SQL);
        Vals = new string[0];
        if (DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
        {
            Count = DS.Tables[0].Rows.Count;
            Vals = new string[Convert.ToInt32(DS.Tables[0].Rows[DS.Tables[0].Rows.Count - 1][0]) + 1];
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                Vals[Convert.ToInt32(DR[0])] = DR[1].ToString();
            }
        }
    }
}
