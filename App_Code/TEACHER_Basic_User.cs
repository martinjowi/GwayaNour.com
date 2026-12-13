using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for Basic
/// </summary>
public class TEACHER_Basic_User
{
    public bool bool_isLogged;
    public double config_ID;
    public double config_OrganizationID;
    public double config_TimeCorr;
    public string config_Name;
    public string config_UserName;
    public string config_Privileges;

    public TEACHER_Basic_User()
    {
        bool_isLogged = f_isLoggedIn();

        if (bool_isLogged)
        {
            config_ID = Convert.ToDouble(Basic.f_Cookie_Get("TEACHER_ID", null));
            config_OrganizationID = Convert.ToDouble(Basic.f_Cookie_Get("TEACHER_OrganizationID", null));
            config_TimeCorr = Basic.f_Cookie_Exists("TEACHER_TimeCorrection")  ? 
                                    Convert.ToDouble(Basic.f_Cookie_Get("TEACHER_TimeCorrection", null))
                                    : 
                                    0;
            if (Basic.f_Cookie_Exists("TEACHER_Name"))
                config_Name = Basic.f_Cookie_Get("TEACHER_Name", "").ToString();
            if (Basic.f_Cookie_Exists("TEACHER_UserName"))
                config_UserName = Basic.f_Cookie_Get("TEACHER_UserName", "").ToString();
            if (Basic.f_Cookie_Exists("TEACHER_Privileges"))
                config_Privileges = Basic.f_Cookie_Get("TEACHER_Privileges", "").ToString();
        }
	}

    public Boolean f_isLoggedIn()
    {
        if (!Basic.f_Cookie_Exists("TEACHER_ID"))
        {
            bool_isLogged = false;
        }
        else
        {
            bool_isLogged = true;
        }
        return bool_isLogged;
    }

    public Boolean Xf_Privileges_hasHR()
    {
        HttpRequest Request = HttpContext.Current.Request;

        if (Basic.f_Cookie_Exists("CP_Permission_1","1"))
        {
            return true;
        }

        return false;
    }

    public void f_LogOff()
    {
        HttpRequest Request = HttpContext.Current.Request;
        HttpResponse Response = HttpContext.Current.Response;

        HttpCookie Cookie;

        Basic.f_Cookie_Delete("TEACHER_ID");
        Basic.f_Cookie_Delete("TEACHER_OrganizationID");
        Basic.f_Cookie_Delete("TEACHER_TimeCorrection");
        Basic.f_Cookie_Delete("TEACHER_Name");
        Basic.f_Cookie_Delete("TEACHER_UserName");
        Basic.f_Cookie_Delete("TEACHER_Privileges");
    }
}
