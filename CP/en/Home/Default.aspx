<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Home.aspx.cs" Inherits="Home_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<div class="cp-home">

    <%
        List<CP_AppMenuNode> groups = CP_AppMenu.GetGroups(config_AdminsPrivileges);
        if (groups.Count == 0)
        {
    %>
    <div class="cp-home-empty gn-card">
        <h2 class="gn-sec-title">No sections available</h2>
        <p>Your administrator account does not have any active privileges yet.</p>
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
            <span><%= group.Title %></span>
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
                    <strong class="cp-tile-title"><%= item.Title %></strong>
                    <span class="cp-tile-desc"><%= item.Description %></span>
                </span>
                <svg class="cp-tile-arrow" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M5 12h14M13 6l6 6-6 6"></path></svg>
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
