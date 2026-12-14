<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Content-Gallery/Default.aspx.cs" Inherits="ContentGallery_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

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
            <h2 class="gn-sec-title"><%= !Basic.isNULL(DR_Article) ? DR_Article["Title"].ToString() : "الصور" %></h2>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap" data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>

    <% if (!Basic.isNULL(DR_Article) && !Basic.isNULL(DR_Article["Description"])) { %>
    <p class="gn-muted" style="font-weight:700;margin:0 0 12px"><%= DR_Article["Description"] %></p>
    <% } %>

    <% if (!string.IsNullOrEmpty(ival_Gallery)) { %>
    <div class="gn-gallery-grid">
        <%= ival_Gallery %>
    </div>
    <% } else if (!string.IsNullOrEmpty(ival_Content)) { %>
    <div class="gn-card gn-article">
        <%= ival_Content %>
    </div>
    <% } %>

    <div class="gn-card gn-article-nav" style="margin-top:16px">
        <uc1:WUC_navBottom_Article ID="WUC_navBottom_Article1" runat="server" />
    </div>

</div>

</asp:Content>
