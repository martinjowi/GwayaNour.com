<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Login/Default.aspx.cs" Inherits="Login_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
    <style>.gn-appbar { display: none !important; }</style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

    <div class="gn-auth">

        <img class="gn-auth-logo" src='<%= ResolveUrl("~/CONFIG/ar/Logo-Header/_.png") %>' alt="جوايا نور" />
        <h1 class="gn-auth-title">سجّل دخولك</h1>

        <form action="../../Control/User/Login/Default.aspx" method="post" class="gn-auth-form">

            <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl,"retURL") %>' />
            <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : "../Home/" %>' />
            <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>' />
            <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>' />

            <label class="gn-label" for="gnLoginMobile">رقم الموبيل *</label>
            <input id="gnLoginMobile" class="gn-input" placeholder="01xxxxxxxxx" name="userForm_UserName" type="tel" inputmode="tel" autocomplete="tel" />

            <div style="display:none;">
                <input id="email" placeholder="كلمة السر*" name="userForm_Password" type="password" />
            </div>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["loginStatus"])
                        && Request.Params["loginStatus"].Trim() == "-1")
                {
            %>
            <div class="gn-alert gn-alert-error">
                <span>⚠️</span>
                <span><b>المعلومات اللي دخلتها مش صح.</b> دخل البيانات الصح و جرب تاني</span>
            </div>
            <%
                }
            %>

            <button class="gn-btn gn-btn-primary" type="submit">تسجيل دخول</button>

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

        <div class="gn-auth-alt">
            <span>ليس لديك حساب؟</span>
            <a href='../User-Info/<%= Request.Url.Query %>' class="gn-btn gn-btn-outline gn-btn-sm">انضم لينا</a>
        </div>

    </div>

</asp:Content>
