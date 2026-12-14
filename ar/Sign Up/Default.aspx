<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="SignUp_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
<link href="../../CSS/mobiscroll.custom-2.6.2.min.css" type="text/css" rel="stylesheet" media="all"/>
<script src="../../JS/mobiscroll.custom-2.6.2.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-auth" style="min-height:0;align-items:stretch;">

    <div style="text-align:center;">
        <img class="gn-auth-logo" src='<%= ResolveUrl("~/CONFIG/ar/Logo-Header/_.png") %>' alt="جوايا نور" style="height:96px;" />
        <h1 class="gn-auth-title" style="margin:22px 0 12px;">انضم لينا</h1>
    </div>

    <form action="../../Control/User/Info/Default.aspx" method="post" class="gn-auth-form">

        <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl, "retURL") %>'/>
        <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : "../../ar/Home/" %>'/>
        <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>'/>
        <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>'/>
        <input type="hidden" name="MembershipTypeID" value='<%= DR_MembershipType != null ? DR_MembershipType["ID"].ToString() : "" %>'/>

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

        <div class="gn-field">
            <label class="gn-label" for="gnName">اسمك</label>
            <input id="gnName" class="gn-input" placeholder="اسمك" name="userForm_Name" type="text" />
        </div>

        <div class="gn-field input-group date">
            <label class="gn-label" for="gnBirth">تاريخ ميلادك</label>
            <input id="gnBirth" class="gn-input" placeholder="تاريخ ميلادك" name="userForm_Birthdate" type="text" data-date-format="DD/MM/YYYY" />
        </div>

        <div class="gn-field">
            <label class="gn-label" for="gnGender">النوع</label>
            <select id="gnGender" class="gn-select" name="userForm_Gender">
                <option value="1">ولد</option>
                <option value="0">بنت</option>
            </select>
        </div>

        <div class="gn-field">
            <label class="gn-label" for="gnAddress">العنوان</label>
            <input id="gnAddress" class="gn-input" placeholder="العنوان" name="userForm_Address" type="text" />
        </div>

        <div class="gn-field">
            <label class="gn-label" for="gnMobile">موبيلك</label>
            <input id="gnMobile" class="gn-input" placeholder="موبيلك" name="userForm_Mobile" type="tel" inputmode="tel" />
        </div>

        <div class="gn-field">
            <label class="gn-label" for="gnPassword">كلمة السر</label>
            <input id="gnPassword" class="gn-input" placeholder="كلمة السر" name="userForm_Password" type="password" />
        </div>

        <button class="gn-btn" type="submit">اعمل حسابي</button>

        <div class="gn-auth-alt">
            <span>عندك حساب بالفعل؟</span>
            <a href='../Login/<%= Request.Url.Query %>' style="color:#1F5A8C;font-weight:800;">سجل الدخول</a>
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

</div>

<script type="text/javascript">

    function f_adjustDatePopUp() {
        $(".dwcc table").css("direction", "rtl");
    }

    $(function () {
        if ($.fn.mobiscroll) {
            $('.input-group.date input').mobiscroll().date();
        }
        $(".dwcc").on("click focus mousedown", function () {
            f_adjustDatePopUp();
        });
    });

</script>

</asp:Content>
