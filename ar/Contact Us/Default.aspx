<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Contact Us/Default.aspx.cs" Inherits="ContactUs_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
    <div class="gn-wrap-tight">
        <div class="gn-sec-head" style="margin-top:14px">
            <a class="gn-back-btn" href="javascript:history.back()" aria-label="رجوع">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"><path d="M9 18l6-6-6-6"></path></svg>
            </a>
            <h2 class="gn-sec-title">اتواصل معانا</h2>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap" data-pagetitle="اتواصل معانا">

    <% if (!string.IsNullOrEmpty(ival_ContactInfo)) { %>
    <div class="gn-card">
        <div class="gn-sec-title" style="font-size:19px;margin-bottom:8px">معلومات التواصل</div>
        <ul class="gn-contact-list">
            <%= ival_ContactInfo %>
        </ul>
    </div>
    <% } %>

    <div class="gn-card" style="margin-top:16px">
        <div class="gn-sec-title" style="font-size:19px;margin-bottom:10px">ابعتلنا رسالة</div>

        <%
            if (!string.IsNullOrEmpty(Request.Params["msgStatus"])
                && Request.Params["msgStatus"].Trim() == "1")
            {
        %>
        <div class="gn-alert gn-alert-ok">
            <span>✅</span>
            <span><b>تم إرسال رسالتك.</b> شكراً لتواصلك معانا</span>
        </div>
        <%
            }
        %>

        <%
            if (!string.IsNullOrEmpty(Request.Params["msgStatus"])
                && Request.Params["msgStatus"].Trim() == "-1")
            {
        %>
        <div class="gn-alert gn-alert-error">
            <span>⚠️</span>
            <span><b>حصلت مشكلة.</b> جرب تاني بعد شوية</span>
        </div>
        <%
            }
        %>

        <form method="post" action="../../Control/User/Messages-Add/Default.aspx">
            <input name="retURL" type="hidden" value='<%= Request.RawUrl %>' />

            <div class="gn-field">
                <label class="gn-label">الأسم *</label>
                <input type="text" name="inputForm_Name" value="" class="gn-input" aria-required="true" placeholder="اسمك" />
            </div>

            <div class="gn-field">
                <label class="gn-label">الموبيل *</label>
                <input type="tel" name="inputForm_Phone" value="" class="gn-input" aria-required="true" placeholder="رقم الموبيل" />
            </div>

            <div class="gn-field">
                <label class="gn-label">الرسالة</label>
                <textarea name="inputForm_Message" rows="5" class="gn-textarea" aria-required="true" placeholder="اكتب رسالتك"></textarea>
            </div>

            <button type="submit" class="gn-btn gn-btn-block">ابعت الرسالة</button>
        </form>
    </div>

    <% if (!string.IsNullOrEmpty(ival_SocialMedia)) { %>
    <div class="gn-card" style="margin-top:16px">
        <div class="gn-sec-title" style="font-size:19px;margin-bottom:10px">تابعنا</div>
        <ul class="gn-social-row">
            <%= ival_SocialMedia %>
        </ul>
    </div>
    <% } %>

</div>

</asp:Content>
