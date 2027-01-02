using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class Basic_Common
{
    public Basic ref_Basic = new Basic();

	public Basic_Common()
    {
        
	}

    static public string URLform(string _URL, object _Lang_Symb)
    {
        return _URL.Replace("[L]", _Lang_Symb.ToString());
    }
    static public string CategoryLink(object _ID, object _List_StructureType_ID)
    {
        return CategoryLink(_ID, _List_StructureType_ID, null);
    }
    static public string CategoryLink(object _ID, object _List_StructureType_ID, object _isParent)
    {
        if (!Basic.isNULL(_isParent) && Basic.bool_isTrue(_isParent))
        {
            return "../Categories/?CategoryID=" + _ID.ToString();
        }
        return 
            "../"
            +(
                Convert.ToInt32(_List_StructureType_ID)==11?
                    "List-Carousel"
                    :
                    (
                        Convert.ToInt32(_List_StructureType_ID)==21?
                        "List-Grid"
                        :
                        "List-Details"
                    )
            )
            +"/?CategoryID=" + _ID.ToString();
    }
    static public string ArticleLink(object _ID, object _isShowInMaster)
    {
        return
            "../"
            + (
                Basic.isNULL(_isShowInMaster) ?
                    "Content-Full"
                    :
                    (
                        Basic.bool_isTrue(_isShowInMaster) ?
                        "Content-Video"
                        :
                        "Content-Gallery"
                    )
            )
            + "/?ArticleID=" + _ID.ToString();
    }
    static public string XHTMLvals(string _HTML, DataRow _valsDR, object _LanSymbol)
    {
        string retVal = _HTML;
        #region Vals
        if (_valsDR.Table.Columns.Contains("SVG")
            && !Basic.isNULL(_valsDR["SVG"]))
        {
            retVal = retVal .Replace("<!--SVG*", "")
                            .Replace("*SVG-->", "");
            retVal = retVal .Replace("[--SVG--]", _valsDR["SVG"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Image_ext")
            && !Basic.isNULL(_valsDR["Image_ext"]))
        {
            retVal = retVal .Replace("<!--Image*", "")
                            .Replace("*Image-->", "");
            retVal = retVal .Replace("[--Image_CA_S--]", "<img class='-_icon' src='../../CustomSlots-Articles/" + _valsDR["ID"].ToString() + "/Image/S."+_valsDR["Image_ext"].ToString()+"' />");
        }

        if (_valsDR.Table.Columns.Contains("Title")
            && !Basic.isNULL(_valsDR["Title"]))
        {
            retVal = retVal .Replace("<!--Title*", "")
                            .Replace("*Title-->", "");
            retVal = retVal .Replace("[--Title--]", _valsDR["Title"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Description")
            && !Basic.isNULL(_valsDR["Description"]))
        {
            retVal = retVal .Replace("<!--Description*", "")
                            .Replace("*Description-->", "");
            retVal = retVal .Replace("[--Description--]", _valsDR["Description"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Link_URL")
            && !Basic.isNULL(_valsDR["Link_URL"]))
        {
            retVal = retVal .Replace("<!--Link*", "")
                            .Replace("*Link-->", "");
            retVal = retVal .Replace("[--Link_URL--]", "href='" + Basic_Common.URLform(_valsDR["Link_URL"].ToString(), _LanSymbol.ToString()) + "'")
                            .Replace("[--Link_Target--]", (Basic.bool_isTrue(_valsDR["Link_Target"]) ? "target=_blank" : ""));
        }
        #endregion
        return retVal;
    }
    static public string HTMLvals(string _HTML, DataRow _valsDR, object _LanSymbol, object _configLTR)
    {
        if (Basic.isNULL(_valsDR))
            return "";

        //-------------------------------------

        string retVal = _HTML;
        #region Vals

        string str_Link_URL = null;
        if (Basic.isNULL(_valsDR["*Type"])) //CustomSlot-Article
        {
            if (_valsDR.Table.Columns.Contains("Link_URL")
                && !Basic.isNULL(_valsDR["Link_URL"]))
            {
                str_Link_URL = "href='" + Basic_Common.URLform(_valsDR["Link_URL"].ToString(), _LanSymbol.ToString()) + "'";
            }
        }
        else if (!Basic.bool_isTrue(_valsDR["*Type"]))  //Articles
        {
            if (_valsDR.Table.Columns.Contains("Link_URL") 
                && !Basic.isNULL(_valsDR["Link_URL"])    )
            {
                str_Link_URL = "href='" + Basic_Common.URLform(_valsDR["Link_URL"].ToString(), _LanSymbol.ToString()) + "'";
            }
            else
            {
                str_Link_URL = "href='" + Basic_Common.ArticleLink(_valsDR["ID"], _valsDR["isShowInMaster"]) + "'";
            }
        }
        else if (Basic.bool_isTrue(_valsDR["*Type"]))   //Articles-Items
        {
            if (_valsDR.Table.Columns.Contains("Link_URL")
                && !Basic.isNULL(_valsDR["Link_URL"]))
            {
                str_Link_URL = "href='" + Basic_Common.URLform(_valsDR["Link_URL"].ToString(), _LanSymbol) + "'";
            }
            else if (_valsDR.Table.Columns.Contains("FileExtension")
                    && !Basic.isNULL(_valsDR["FileExtension"]))
            {
                str_Link_URL = "href='/Photos/Articles/" + _valsDR["Article_ID"].ToString() + "/Structure/" + _valsDR["ArticleStructure_ID"].ToString() + "/Items/" + _valsDR["ID"].ToString() + "/file/_." + _valsDR["FileExtension"].ToString() + "'";
            }
            else if (_valsDR.Table.Columns.Contains("Image2_ext")
                    && !Basic.isNULL(_valsDR["Image2_ext"]))
            {
                str_Link_URL = "href='[--Image2__--]'";
            }
            else if (_valsDR.Table.Columns.Contains("Image_ext")
                    && !Basic.isNULL(_valsDR["Image_ext"]))
            {
                str_Link_URL = "href='[--Image__--]'";
            }
        }
        if (!Basic.isNULL(str_Link_URL))
        {
            retVal = retVal .Replace("<!--Link*", "")
                            .Replace("*Link-->", "");
            retVal = retVal.Replace("[--Link_URL--]", !Basic.isNULL(str_Link_URL) ? str_Link_URL : "");
            retVal = retVal.Replace("[--Link_URL_raw--]", !Basic.isNULL(str_Link_URL) ? str_Link_URL.Replace("href='", "").Substring(0, str_Link_URL.Length - 7) : "");
            retVal = retVal.Replace("[--Link_Target--]", !Basic.isNULL(_valsDR["*Type"]) && Convert.ToInt32(_valsDR["*Type"])==0 
                                                            && 
                                                            (
                                                                (   !Basic.isNULL(_valsDR["Link_Target"]) 
                                                                    && Convert.ToInt32(_valsDR["Link_Target"])==0   )
                                                                || 
                                                                (   _valsDR.Table.Columns.Contains("isDirectItems")  
                                                                    && !Basic.isNULL(_valsDR["isDirectItems"])
                                                                    && Basic.bool_isTrue(_valsDR["isDirectItems"])
                                                                    && Basic.isNULL(_valsDR["Link_Target"])         )
                                                            ) ?
                                                                "target='_self' data-image-popup-group='group" + _valsDR["ID"].ToString() + "'" 
                                                                :
                                                                "[--Link_Target--]");
            retVal = retVal .Replace("[--Link_Target--]", !Basic.isNULL(_valsDR["Link_Target"]) ?
                                                                                (
                                                                                    Basic.bool_isTrue(_valsDR["Link_Target"]) ?
                                                                                        "target=_blank"
                                                                                        :
                                                                                        "target=_self " + (Basic.bool_isTrue(_valsDR["*Type"]) ? "data-image-popup-group='group" + _valsDR["ArticleStructure_ID"].ToString() + "'" : "")
                                                                                )
                                                                                :
                                                                                "target=_self");
        }
        if (_valsDR.Table.Columns.Contains("LinkTxt")
            && !Basic.isNULL(_valsDR["LinkTxt"]))
        {
            retVal = retVal .Replace("<!--LinkTxt*", "")
                            .Replace("*LinkTxt-->", "");
            retVal = retVal .Replace("[--Link_Txt--]", _valsDR["LinkTxt"].ToString());
        }
        retVal = retVal.Replace("[--Link_Txt--]", "<i class='-icon'><svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"hand-point-up\" class=\"svg-inline--fa fa-hand-point-up fa-w-12\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 384 512\"><path fill=\"currentColor\" d=\"M135.652 0c23.625 0 43.826 20.65 43.826 44.8v99.851c17.048-16.34 49.766-18.346 70.944 6.299 22.829-14.288 53.017-2.147 62.315 16.45C361.878 158.426 384 189.346 384 240c0 2.746-.203 13.276-.195 16 .168 61.971-31.065 76.894-38.315 123.731C343.683 391.404 333.599 400 321.786 400H150.261l-.001-.002c-18.366-.011-35.889-10.607-43.845-28.464C93.421 342.648 57.377 276.122 29.092 264 10.897 256.203.008 242.616 0 224c-.014-34.222 35.098-57.752 66.908-44.119 8.359 3.583 16.67 8.312 24.918 14.153V44.8c0-23.45 20.543-44.8 43.826-44.8zM136 416h192c13.255 0 24 10.745 24 24v48c0 13.255-10.745 24-24 24H136c-13.255 0-24-10.745-24-24v-48c0-13.255 10.745-24 24-24zm168 28c-11.046 0-20 8.954-20 20s8.954 20 20 20 20-8.954 20-20-8.954-20-20-20z\"></path></svg></i>");


        if (_valsDR.Table.Columns.Contains("SVG")
            && !Basic.isNULL(_valsDR["SVG"]))
        {
            retVal = retVal .Replace("<!--SVG*", "")
                            .Replace("*SVG-->", "");
            retVal = retVal .Replace("[--SVG--]", _valsDR["SVG"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Image_ext")
            && !Basic.isNULL(_valsDR["Image_ext"]))
        {
            retVal = retVal .Replace("<!--Image*", "")
                            .Replace("*Image-->", "");

            retVal = retVal .Replace("[--Image_S--]", "/Photos/[--Folder--]/image/S." + _valsDR["Image_ext"].ToString())
                            .Replace("[--Image_M--]", "/Photos/[--Folder--]/image/M." + _valsDR["Image_ext"].ToString())
                            .Replace("[--Image_L--]", "/Photos/[--Folder--]/image/L." + _valsDR["Image_ext"].ToString())
                            .Replace("[--Image__--]", "/Photos/[--Folder--]/image/_." + _valsDR["Image_ext"].ToString())
                            .Replace("[--ListImage__--]",
                                        _valsDR.Table.Columns.Contains("List_Image_ext") && !Basic.isNULL(_valsDR["List_Image_ext"])? 
                                            "/Photos/[--Folder--]/list-image/_." + _valsDR["List_Image_ext"].ToString()
                                            : 
                                            "/Photos/[--Folder--]/image/_." + _valsDR["Image_ext"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Image_ext_CA")
            && !Basic.isNULL(_valsDR["Image_ext_CA"]))
        {
            retVal = retVal.Replace("<!--Image_CA*", "")
                            .Replace("*Image_CA-->", "");

            retVal = retVal .Replace("[--Image_CA_S--]", "/Photos/CustomSlots-Articles/" + _valsDR["ID"].ToString() + "/image/S." + _valsDR["Image_ext_CA"].ToString())
                            .Replace("[--Image_CA_M--]", "/Photos/CustomSlots-Articles/" + _valsDR["ID"].ToString() + "/image/M." + _valsDR["Image_ext_CA"].ToString())
                            .Replace("[--Image_CA_L--]", "/Photos/CustomSlots-Articles/" + _valsDR["ID"].ToString() + "/image/L." + _valsDR["Image_ext_CA"].ToString())
                            .Replace("[--Image_CA__--]", "/Photos/CustomSlots-Articles/" + _valsDR["ID"].ToString() + "/image/_." + _valsDR["Image_ext_CA"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("Image2_ext")
            && !Basic.isNULL(_valsDR["Image2_ext"]))
        {
            retVal = retVal .Replace("<!--Image2*", "")
                            .Replace("*Image2-->", "");
            retVal = retVal .Replace("[--Image2_S--]", "/Photos/[--Folder--]/image2/S." + _valsDR["Image2_ext"].ToString())
                            .Replace("[--Image2_M--]", "/Photos/[--Folder--]/image2/M." + _valsDR["Image2_ext"].ToString())
                            .Replace("[--Image2_L--]", "/Photos/[--Folder--]/image2/L." + _valsDR["Image2_ext"].ToString())
                            .Replace("[--Image2__--]", "/Photos/[--Folder--]/image2/_." + _valsDR["Image2_ext"].ToString());
        }

        if (Basic.isNULL(_valsDR["*Type"])) //CustomSlot-Article
        {
            retVal = retVal.Replace("[--Folder--]", "CustomSlots-Articles/" + _valsDR["ID"].ToString());
        }

        else if (!Basic.bool_isTrue(_valsDR["*Type"]))  //Articles
        {
            retVal = retVal.Replace("[--Folder--]", "Articles/" + _valsDR["ID"].ToString());
        }
        else if (Basic.bool_isTrue(_valsDR["*Type"]))   //Articles-Items
        {
            retVal = retVal.Replace("[--Folder--]", "Articles/" + _valsDR["Article_ID"].ToString()
                                                        + "/Structure/" + _valsDR["ArticleStructure_ID"].ToString()
                                                        + "/Items/" + _valsDR["ID"].ToString());
        }

        if (_valsDR.Table.Columns.Contains("ListIcon_SVG")
            && !Basic.isNULL(_valsDR["ListIcon_SVG"]))
        {
            retVal = retVal .Replace("<!--ListIcon_SVG*", "")
                            .Replace("*ListIcon_SVG-->", "");
            retVal = retVal.Replace("[--ListIcon_SVG--]", _valsDR["ListIcon_SVG"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Title")
            && !Basic.isNULL(_valsDR["Title"]))
        {
            retVal = retVal .Replace("<!--Title*", "")
                            .Replace("*Title-->", "");
            retVal = retVal .Replace("[--Title--]", _valsDR["Title"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Title2")
            && !Basic.isNULL(_valsDR["Title2"]))
        {
            retVal = retVal .Replace("<!--Title2*", "")
                            .Replace("*Title2-->", "");
            retVal = retVal .Replace("[--Title2--]", _valsDR["Title2"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Description")
            && !Basic.isNULL(_valsDR["Description"]))
        {
            retVal = retVal .Replace("<!--Description*", "")
                            .Replace("*Description-->", "");
            retVal = retVal .Replace("[--Description--]", _valsDR["Description"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Content")
            && !Basic.isNULL(_valsDR["Content"]))
        {
            retVal = retVal .Replace("<!--Content*", "")
                            .Replace("*Content-->", "");
            retVal = retVal .Replace("[--Content--]", _valsDR["Content"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Classification_Name")
            && !Basic.isNULL(_valsDR["Classification_Name"]))
        {
            retVal = retVal .Replace("<!--Title2*", "")
                            .Replace("*Title2-->", "");
            retVal = retVal .Replace("[--Title2--]", _valsDR["Classification_Name"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("Classification_hasImage")
            && Basic.bool_isTrue(_valsDR["Classification_hasImage"]))
        {
            retVal = retVal .Replace("<!--Image2*", "")
                            .Replace("*Image2-->", "");
            retVal = retVal .Replace("[--Image2_S--]", "/Photos/Classifications/" + _valsDR["Classification_ID"].ToString() + "/image/S.png")
                            .Replace("[--Image2_M--]", "/Photos/Classifications/" + _valsDR["Classification_ID"].ToString() + "/image/M.png")
                            .Replace("[--Image2_L--]", "/Photos/Classifications/" + _valsDR["Classification_ID"].ToString() + "/image/L.png");
        }
        if (_valsDR.Table.Columns.Contains("From_OnAt")
            && !Basic.isNULL(_valsDR["From_OnAt"]))
        {
            retVal = retVal .Replace("<!--From_OnAt*", "")
                            .Replace("*From_OnAt-->", "");
            retVal = retVal .Replace("[--From_On--]", Basic.f_Date_format_forList(_valsDR["From_OnAt"]));
            retVal = retVal .Replace("[--From_OnAt--]", Basic.f_DateTime_format_forList(_valsDR["From_OnAt"]));
        }
        if (_valsDR.Table.Columns.Contains("Category_FullName")
            && !Basic.isNULL(_valsDR["Category_FullName"]))
        {
            retVal = retVal .Replace("<!--subTitle*", "")
                            .Replace("*subTitle-->", "");
            retVal = retVal .Replace("[--subTitle--]", _valsDR["Category_FullName"].ToString());
        }
        if (_valsDR.Table.Columns.Contains("subTitle")
            && !Basic.isNULL(_valsDR["subTitle"]))
        {
            retVal = retVal .Replace("<!--subTitle*", "")
                            .Replace("*subTitle-->", "");
            retVal = retVal .Replace("[--subTitle--]", _valsDR["subTitle"].ToString());
        }

        retVal = retVal.Replace("[--Dir--]", Convert.ToBoolean(_configLTR) ? "right" : "left");
        retVal = retVal.Replace("[--ID--]", _valsDR["ID"].ToString());

        if (!string.IsNullOrEmpty(str_Link_URL)
            && Basic.f_URL_hasParam(str_Link_URL, "ArticleID"))
        {
            retVal = retVal.Replace("[--ArticleID--]", Basic.f_URL_getParam(str_Link_URL, "ArticleID"));
        }

        if (_valsDR.Table.Columns.Contains("__isShow"))
        {
            switch (Convert.ToInt32(_valsDR["__isShow"]))
            {
                case -10:
                case -1:
                    retVal = retVal .Replace("<!--isLocked*", "")
                                    .Replace("*isLocked-->", "");
                    break;
                case 0:
                    retVal = retVal .Replace("<!--needPermission-Request*", "")
                                    .Replace("*needPermission-Request-->", "");
                    break;
                case 10:
                    retVal = retVal .Replace("<!--needPermission-hasCurrent*", "")
                                    .Replace("*needPermission-hasCurrent-->", "");
                    break;
            }
        }

        retVal = retVal.Replace("[--Article_ID--]", _valsDR["ID"].ToString());

        #endregion
        return retVal;
    }
    static public string f_TXT(int _Type, int _LangID)
    {
        switch (_Type)
        {
            case 1:
                //Enquiry Result- Send success
                switch (_LangID)
                {
                    case 1:
                        return "Message sent successfully";
                        break;
                    case 2:
                        return "تم الارسال بنجاح";
                        break;
                }
                break;
            case 2:
                //Quiz- Begin
                switch (_LangID)
                {
                    case 1:
                        return "Begin quiz";
                        break;
                    case 2:
                        return "ابدأ الاختبار";
                        break;
                }
                break;
            case 3:
                //Quiz- Questions numbers
                switch (_LangID)
                {
                    case 1:
                        return "Questions<spc1>count";
                        break;
                    case 2:
                        return "عدد<spc1>الاسئلة";
                        break;
                }
                break;
            case 4:
                //Quiz- Retries count
                switch (_LangID)
                {
                    case 1:
                        return "Retries<spc1>count";
                        break;
                    case 2:
                        return "عدد<spc2>مرات<spc1>المحاولة";
                        break;
                }
                break;
            case 5:
                //Quiz- Coins won
                switch (_LangID)
                {
                    case 1:
                        return "Reward<spc1>coins";
                        break;
                    case 2:
                        return "قيمة<spc1>المكافأة";
                        break;
                }
                break;
            case 6:
                //Confirm delete
                switch (_LangID)
                {
                    case 1:
                        return "Confirm Delete";
                        break;
                    case 2:
                        return "تأكيد الحذف";
                        break;
                }
                break;
            case 7:
                //Correct answers
                switch (_LangID)
                {
                    case 1:
                        return "Correct answers";
                        break;
                    case 2:
                        return "الإجابات الصح";
                        break;
                }
                break;
            case 8:
                //Correct answers
                switch (_LangID)
                {
                    case 1:
                        return "Log in to answer";
                        break;
                    case 2:
                        return "سجل دخول عشان تحل ";
                        break;
                }
                break;
        }
        return null;
    }
    static public string UsersQuizzes_Answers_FileLink(object _UserID, object _UserQuizID, object _QuestionID, object _Answer)
    {
        HttpRequest Request=HttpContext.Current.Request;
        return Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/Files/Users/"+_UserID.ToString()+"/Quizzes-Answers/"+_UserQuizID.ToString()+"-"+_QuestionID.ToString()+"."+_Answer.ToString();
    }
    static public string Xf_Category_ListPage(object _List_StructureType_ID)
    {
        switch (Convert.ToInt32(_List_StructureType_ID))
        {
            case 11:    //Multi-carousel
                return "List-Carousel";
                break;
            case 21:    //Multi-list-Photos
                return "List-Grid";
                break;
            case 31:    //Multi-list-Details
                return "List-Details";
                break;
        }
        return "List-Grid";
    }


    public object f_Check_LogIn(object _UserName, object _Password)
    {
        DataSet DS;

        string str_Username = _UserName != null && !string.IsNullOrEmpty(_UserName.ToString()) ? "N'" + Basic.secureStr(Basic.string_numARtoEN(_UserName)) + "'" : "NULL";
        string str_Password = _Password != null && !string.IsNullOrEmpty(_Password.ToString()) ? "N'" + Basic.secureStr(_Password) + "'" : "NULL";

        DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [ID]
                    ,[Password]
            FROM    [dbo].[Users]
            WHERE   [isActive]=1 and 
                    [Username]=" + str_Username + @"

                                    ");

        if (!Basic.f_DS_isEmpty(DS))
        {
            if (DS.Tables[0].Rows[0]["Password"] == Convert.DBNull)
            {
                ref_Basic.DBAcc.CommandExc(@"

                    UPDATE  [dbo].[Users]
                    SET     [Password] = " + str_Password + @"
                    WHERE   [ID] = " + Basic.secureInt(DS.Tables[0].Rows[0]["ID"].ToString()) + @"

                                            ");
                return DS.Tables[0].Rows[0][0];
            }
            else{
                return DS.Tables[0].Rows[0][0];

            }
            /*
            else if (DS.Tables[0].Rows[0]["Password"] != Convert.DBNull
                && DS.Tables[0].Rows[0]["Password"].ToString() == _Password.ToString())
            {
                return DS.Tables[0].Rows[0][0];
            }
            */
        }

        return null;
    }
    public void f_goto_Login()
    {
        HttpRequest Request = HttpContext.Current.Request;
        HttpResponse Response = HttpContext.Current.Response;
        HttpServerUtility Server = HttpContext.Current.Server;

        //----------------

        string str_URL_GO = "";
        string str_URL_retPage = Request.RawUrl;
        if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != "")
        {
            str_URL_retPage = str_URL_retPage.Replace(Request.Params["retURL"], "")
                                            .Replace("&retURL=", "")
                                            .Replace("?retURL=", "");
        }
        str_URL_GO = "../User-Login/?retPage=" + Server.UrlEncode(str_URL_retPage);
        if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != "")
        {
            str_URL_GO += "&retURL=" + Server.UrlEncode(Request.Params["retURL"]);
        }
        //-------
        Response.Redirect(str_URL_GO);
    }
    public void f_CheckDo_isLoggedIn(bool _isCheckActive)
    {
        if (!f_isLoggedIn(_isCheckActive))
        {
            f_goto_Login();
        }
    }
    public Boolean f_isLoggedIn(bool _isCheckActive)
    {
        bool bool_isLogged = false;
        DataSet DS;
        object obj_Admin_ID;

        //-------------
        obj_Admin_ID = Basic.f_Session_Val("UserID");
        if (obj_Admin_ID == null)
        {
            obj_Admin_ID = Basic.f_Cookie_Get("UserID",null);
            if (obj_Admin_ID == null)
            {
                bool_isLogged = false;
            }
            else
            {
                bool_isLogged = true;
            }
        }
        else
        {
            bool_isLogged = true;
        }
        //-------------

        if (bool_isLogged
            && _isCheckActive)
        {
            #region Check isActive
            DS = ref_Basic.DBAcc.DataSetSel(@"  

                    SELECT  top 1 [ID]
                    FROM    [dbo].[Users]
                    WHERE   [ID]=" + Basic.secureInt(obj_Admin_ID.ToString()) + @" and 
                            [isActive]=1

                                        ");
            if (Basic.f_DS_isEmpty(DS))
            {
                f_LogOut();
                bool_isLogged = false;
            }
            #endregion
        }

        //-------------

        return bool_isLogged;
    }
    public void f_LogOut()
    {
        Basic.f_Session_Clear("UserID");
        Basic.f_Cookie_Delete("UserID");
    }
    public void f_LogIn(double _UserID, bool _isKeppLoggedin)
    {
        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                        SELECT  [ID]
                                ,[Name]
                                ,[Gender]
                                ,[Mobile]
                                ,[Email]
                                ,[Register_On]
                                ,[hasPhoto]
                                ,[Username]
                                ,[Password]
                                ,[isActive]
                                ,dbo.[f_User__Memberships_TypeID](  [ID]
                                                                    ,NULL
                                                                    ,1      ) as [MembershipType_ID]
                        FROM    [dbo].[Users]
                        WHERE   [ID]=" + Basic.secureInt(_UserID)+@"

                                                ");

        if (!Basic.f_DS_isEmpty(DS))
        {
            f_LogIn(DS.Tables[0].Rows[0], _isKeppLoggedin);
        }
    }
    public void f_LogIn(DataRow _DR, bool _isKeppLoggedin)
    {
        Basic.f_Session_Set("UserID", _DR["ID"]);
        Basic.f_Session_Set("User_Name", _DR["Name"]);
        Basic.f_Session_Set("User_MembershipTypeID", _DR["MembershipType_ID"]);
        if (_isKeppLoggedin)
        {
            Basic.f_Cookie_Add("UserID", _DR["ID"], System.Configuration.ConfigurationSettings.AppSettings["WS_User_KeepMeLogged_Period"]);
            Basic.f_Cookie_Add("User_Name", _DR["Name"], System.Configuration.ConfigurationSettings.AppSettings["WS_User_KeepMeLogged_Period"]);
            Basic.f_Cookie_Add("User_MembershipTypeID", _DR["MembershipType_ID"], System.Configuration.ConfigurationSettings.AppSettings["WS_User_KeepMeLogged_Period"]);
        }
    }
    public object f_loggedUser_ID()
    {
        DataSet DS;
        object obj_Val;

        //-------------

        obj_Val = Basic.f_Session_Val("UserID");
        if (obj_Val == null)
        {
            obj_Val = Basic.f_Cookie_Get("UserID",null);
        }

        //-------------

        return obj_Val;
    }
    public object f_loggedUser_Name()
    {
        if (!f_isLoggedIn(false))
            return null;

        //---------------------------

        DataSet DS;
        object obj_Val;

        //-------------

        obj_Val = Basic.f_Session_Val("User_Name");
        if (obj_Val == null)
        {
            obj_Val = Basic.f_Cookie_Get("User_Name",null);
        }

        //-------------

        return obj_Val;
    }
    public object f_loggedUser_MembershipTypeID()
    {
        //return -32767;






        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        if (!f_isLoggedIn(false))
            return null;

        //---------------------------

        DataSet DS;
        object obj_Val;

        //-------------

        obj_Val = Basic.f_Session_Val("User_MembershipTypeID");
        if (obj_Val == null)
        {
            obj_Val = Basic.f_Cookie_Get("User_MembershipTypeID",null);
        }

        //-------------

        return obj_Val;
    }

    public string f_MembershipsTypes_SelectOptions_HTML(object _LangID,object _currVal)
    {
        string str_retVal = "";

        //-------------

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                    
                        SELECT      [ID]
                                    ,dbo.[f_MembershipsTypes_Name]( [ID]," + Basic.secureInt(_LangID) + @") as [Name]
                        FROM        [dbo].[Memberships_Types]
                        WHERE       [isActive]=1
                        ORDER BY    [Order] asc
    
                                                ");

        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            str_retVal += @"
                            <option value='" + DR["ID"].ToString() + @"' "+(!Basic.isNULL(_currVal) && Convert.ToInt32(DR["ID"])==Convert.ToInt32(_currVal)?"selected=selected":"")+@">" + DR["Name"].ToString() + @"</option>
                         ";
        }

        //-------------

        return str_retVal;
    }
    public string f_UsersMessagesTypes_SelectOptions_HTML(object _LangID, object _currVal)
    {
        string str_retVal = "";

        //-------------

        DataSet DS = ref_Basic.DBAcc.DataSetSel(@"

                    
                        SELECT      [ID]
                                    ,dbo.[f_UsersMessagesTypes_Name]([ID]," + Basic.secureInt(_LangID) + @") as [Name]
                        FROM        [dbo].[UsersMessages_Types]
                        WHERE       [isActive]=1
                        ORDER BY    [Order] asc
    
                                                ");

        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            str_retVal += @"
                            <option value='" + DR["ID"].ToString() + @"' " + (!Basic.isNULL(_currVal) && Convert.ToInt32(DR["ID"]) == Convert.ToInt32(_currVal) ? "selected=selected" : "") + @">" + DR["Name"].ToString() + @"</option>
                         ";
        }

        //-------------

        return str_retVal;
    }

    ///////////////////////////////////////////////////////////////
    ///
    public static string Prize_Img(object _ID, object _OrganizationID, int _Size)
    {
        if (_ID == null || _ID == Convert.DBNull)
            return null;

        //-------------------------

        return "/Photos/Organizations/" + _OrganizationID.ToString() + "/Prizes/" + _ID.ToString() + "/Image/"
            + (_Size == 1 ? "S" : (_Size == 2 ? "M" : (_Size == 3 ? "L" : "_"))) + ".png";
    }
    public static string Student_Img(object _ID, object _OrganizationID, int _Size)
    {
        if (_ID == null || _ID == Convert.DBNull)
            return null;

        //-------------------------

        return "/Photos/Organizations/" + _OrganizationID.ToString() + "/Students/" + _ID.ToString() + "/Photo/"
            + (_Size == 1 ? "S" : (_Size == 2 ? "M" : (_Size == 3 ? "L" : "_"))) + ".png";
    }
}
