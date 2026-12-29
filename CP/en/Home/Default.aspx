<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Home.aspx.cs" Inherits="Home_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<div class="cp-home">

    <%
        bool isArabic = CP_AppMenu.IsArabicPath(Request.Path);
        List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
        if (groups.Count == 0)
        {
    %>
    <div class="cp-home-empty gn-card">
        <h2 class="gn-sec-title"><%= isArabic ? "لا توجد أقسام متاحة" : "No sections available" %></h2>
        <p><%= isArabic ? "لا تملك حساب المدير أي صلاحيات نشطة بعد." : "Your administrator account does not have any active privileges yet." %></p>
    </div>
    <%
        }
        else
        {
            foreach (CP_AppMenuNode group in groups)
            {
    %>
    <section class="cp-home-section">
        <h2 class="gn-sec-title cp-home-section-title">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><%= CP_AppMenu.Icon(group.Icon) %></svg>
            <span><%= CP_AppMenu.LocalTitle(group, isArabic) %></span>
        </h2>
        <div class="cp-home-grid">
            <%
                foreach (CP_AppMenuNode item in group.Children)
                {
            %>
            <a class="cp-tile" href="<%= ResolveUrl(item.Url) %>">
                <span class="cp-tile-icon">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><%= CP_AppMenu.Icon(item.Icon) %></svg>
                </span>
                <span class="cp-tile-body">
                    <strong class="cp-tile-title"><%= CP_AppMenu.LocalTitle(item, isArabic) %></strong>
                    <span class="cp-tile-desc"><%= CP_AppMenu.LocalDescription(item, isArabic) %></span>
                </span>
                <svg class="cp-tile-arrow" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="<%= isArabic ? "M19 12H5M11 6l-6 6 6 6" : "M5 12h14M13 6l6 6-6 6" %>"></path></svg>
            </a>
            <%
                }
            %>
        </div>
    </section>
    <%
            }
        }
    %>
</div>

</asp:Content>
