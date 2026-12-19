<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/User-Info/Default.aspx.cs" Inherits="UserInfo_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
<script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
<link href="../../CSS/mobiscroll.custom-2.6.2.min.css" type="text/css" rel="stylesheet" media="all"/>
<script src="../../JS/mobiscroll.custom-2.6.2.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-profile-hero">
    <span class="gn-profile-avatar" aria-hidden="true">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
    </span>
    <div class="gn-profile-name">
        <% if (!Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Name"])) { %><%: DR_UserInfo["Name"] %><% } else { %>أهلاً بيك<% } %>
    </div>
</div>

<div class="gn-wrap">

    <%
        if (!Basic.isNULL(DR_UserInfo))
        {
    %>
    <div class="gn-stat-row">
        <div class="gn-stat">
            <span class="gn-stat-icon" style="background:#FFF6CC;color:#8A6A00;">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="9" cy="9" r="6"></circle><path d="M14.5 14.5 21 21"></path><path d="M6.5 9h5M9 6.5v5"></path></svg>
            </span>
            <div class="gn-stat-label">العملات</div>
            <div class="gn-stat-value is-blue"><%: DR_UserInfo["Coins"] %></div>
        </div>
        <div class="gn-stat">
            <span class="gn-stat-icon" style="background:#FFF0EF;color:#B93A32;">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3l2.6 5.3 5.9.9-4.3 4.2 1 5.8L12 16.5 6.8 19.2l1-5.8L3.5 9.2l5.9-.9z"></path></svg>
            </span>
            <div class="gn-stat-label">النقاط</div>
            <div class="gn-stat-value is-red"><%: DR_UserInfo["Points"] %></div>
        </div>
    </div>

    <div class="gn-info-row" style="margin-top:12px;">
        <span class="gn-info-icon is-grey">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="14" rx="3"></rect><path d="M7 9h4"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">كود المستخدم</div>
            <div class="gn-info-value" id="gnUserCode"><%= Basic.f_ID__ForUI(config_User_ID) %></div>
        </div>
    </div>

    <div class="gn-info-row">
        <span class="gn-info-icon is-green">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.9v3a2 2 0 0 1-2.2 2 19.8 19.8 0 0 1-8.6-3.1 19.5 19.5 0 0 1-6-6A19.8 19.8 0 0 1 2.1 4.2 2 2 0 0 1 4.1 2h3a2 2 0 0 1 2 1.7c.1 1 .4 2 .7 2.9a2 2 0 0 1-.5 2.1L8 10a16 16 0 0 0 6 6l1.3-1.3a2 2 0 0 1 2.1-.5c.9.3 1.9.6 2.9.7a2 2 0 0 1 1.7 2z"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">الموبيل</div>
            <div class="gn-info-value"><%: DR_UserInfo["Username"] %></div>
        </div>
    </div>

    <div class="gn-info-row">
        <span class="gn-info-icon is-red">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="16" rx="3"></rect><path d="M8 3v4M16 3v4M3 11h18"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">عيد الميلاد</div>
            <div class="gn-info-value"><%= Basic.isNULL(DR_UserInfo["Birthdate"]) ? "-" : Basic.f_Date_format_forEntry(DR_UserInfo["Birthdate"]) %></div>
        </div>
    </div>
    <%
        }
    %>

    <form action="../../Control/User/Info/Default.aspx" method="post" id="commentform" class="add-comment custom-form" style="margin-top:14px;">

        <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl,"retURL") %>'/>
        <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : Request.RawUrl %>'/>
        <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>'/>
        <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>'/>
        <input type="hidden" name="MembershipTypeID" value='<%= DR_MembershipType!=null ? DR_MembershipType["ID"].ToString() : "" %>'/>

        <div class="gn-card">
            <h2 class="gn-sec-title" style="margin-bottom:16px;">
                <% if (Basic.isNULL(DR_UserInfo)) { %>انضم لينا<% } else { %>بياناتك<% } %>
            </h2>

            <div class="gn-field">
                <label class="gn-label" for="gnName">اسمك</label>
                <input id="gnName" class="gn-input" placeholder="اسمك" name="userForm_Name" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Name"]) ? "value='"+DR_UserInfo["Name"].ToString()+"'" : "" %> />
            </div>

            <div class="gn-field input-group date" style="display:none;">
                <label class="gn-label" for="gnBirth">تاريخ ميلادك</label>
                <input id="gnBirth" class="gn-input" placeholder="تاريخ ميلادك" name="userForm_Birthdate" type="text" data-date-format="DD/MM/YYYY" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Birthdate"]) ? "value='"+Basic.f_Date_format_forEntry(DR_UserInfo["Birthdate"])+"'" : "" %> />
            </div>

            <div class="gn-field">
                <label class="gn-label" for="gnGender">النوع</label>
                <select id="gnGender" class="gn-select" name="userForm_Gender">
                    <option value="1" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>ولد</option>
                    <option value="0" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && !Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>بنت</option>
                </select>
            </div>

            <div class="gn-field" style="display:none;">
                <label class="gn-label" for="gnAddress">العنوان</label>
                <input id="gnAddress" class="gn-input" placeholder="العنوان" name="userForm_Address" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Address"]) ? "value='"+DR_UserInfo["Address"].ToString()+"'" : "" %> />
            </div>

            <div class="gn-field">
                <label class="gn-label" for="gnMobile">موبيلك</label>
                <input id="gnMobile" class="gn-input" placeholder="موبيلك" name="userForm_Mobile" type="tel" inputmode="tel" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Username"]) ? "value='"+DR_UserInfo["Username"].ToString()+"'" : "" %> />
            </div>

            <div style="display:none;">
                <input placeholder="كلمة السر" name="userForm_Password" type="password" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Password"]) ? "value='"+DR_UserInfo["Password"].ToString()+"'" : "" %> />
            </div>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-2")
                {
            %>
            <div class="gn-alert gn-alert-error">
                <span>⚠️</span>
                <span><b>الموبيل ده متسجل قبل كدة.</b> اكتب رقم موبيل و جرب تاني</span>
            </div>
            <%
                }
            %>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-1")
                {
            %>
            <div class="gn-alert gn-alert-error">
                <span>⚠️</span>
                <span><b>في بيانات مش صحيحة.</b> راجع البيانات و جرب تاني</span>
            </div>
            <%
                }
            %>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "1")
                {
            %>
            <div class="gn-alert gn-alert-ok">
                <span>✅</span>
                <span><b>تم حفظ البيانات.</b> بنجاح</span>
            </div>
            <%
                }
            %>

            <button class="gn-btn" type="submit">احفظ بياناتي</button>

            <%
                if (Basic.isNULL(DR_UserInfo))
                {
            %>
            <a href='../Login/<%= Request.Url.Query %>' class="gn-btn gn-btn-outline" style="margin-top:10px;">سجل الدخول</a>
            <%
                }
            %>
        </div>

        <input id="txt_OnAt" name="txt_OnAt" type="text" class="_OnAt_" style="direction:ltr; display:none;" />
        <script>
            (function () {
                var d = new Date();
                var formattedDate = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: 'numeric', minute: 'numeric' }).replace(/ /g, ' ');
                var el = document.querySelector('._OnAt_');
                if (el) { el.value = formattedDate; }
            })();
        </script>

    </form>

    <%
        if (!Basic.isNULL(DR_UserInfo))
        {
    %>
    <div style="margin-top:16px;">
        <a class="gn-btn" href='../../Control/User/Logout/Default.aspx?isSync=-1&amp;retURL=<%= Server.UrlEncode(Request.RawUrl) %>'>
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path><path d="M16 17l5-5-5-5"></path><path d="M21 12H9"></path></svg>
            تسجيل خروج
        </a>
    </div>
    <%
        }
    %>

</div>

<script language=javascript>

    function f_adjustDatePopUp() {
        $(".dwcc table").css("direction", "rtl");
    }

    $(function () {

        $('.input-group.date input').mobiscroll().date();

        $(".input-group.time input").on("blur", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("click", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("focus", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("keyup", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("mousedown", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("select", function () {
            f_adjustDatePopUp();
        });

    })

</script>

</asp:Content>
