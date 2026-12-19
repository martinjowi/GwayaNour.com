<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/List-Details/Default.aspx.cs" Inherits="ListDetails_Default" %>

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
            <h2 class="gn-sec-title"><%= DR_Category["Title"] %></h2>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap" data-pagetitle='<%= DR_Category["Title"].ToString() %>'>

    <div class="gn-cat-chips"><%= ival_Categories %></div>

    <% if (ival_ShowProgress && ival_ProgressTotal > 0) { %>
    <div class="gn-card gn-progress-card" style="margin-top:14px">
        <div class="gn-progress-head">
            <div class="gn-progress-title">تقدّمك</div>
            <div class="gn-progress-count"><%= ival_ProgressDone %> / <%= ival_ProgressTotal %></div>
        </div>
        <div class="gn-progress" aria-label="نسبة التقدّم"><i data-value="<%= ival_ProgressPct %>"></i></div>
        <div class="gn-muted" style="margin-top:8px;font-size:13px">كمّل الأيام علشان تجمع نقط أكتر.</div>
    </div>
    <% } %>

    <div class="gn-list">
        <%= ival_List %>
    </div>

</div>

</asp:Content>
