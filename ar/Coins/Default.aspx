<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Coins/Default.aspx.cs" Inherits="Coins_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" runat="Server">

<div class="gn-wrap" data-pagetitle="المكافآت">

    <div class="gn-sec-head" style="margin-top:6px">
        <h2 class="gn-sec-title">المكافآت</h2>
    </div>

    <div class="gn-wallet" style="margin-top:14px">
        <span class="gn-wallet-badge" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="9" cy="9" r="6"></circle><path d="M14.5 14.5 21 21"></path><path d="M6.5 9h5M9 6.5v5"></path></svg>
        </span>
        <div>
            <div class="k">الكوينز بتاعتك في جوايا نور</div>
            <div class="v"><%= ui_Coins_Gwayanour %></div>
        </div>
    </div>

    <div class="gn-card" style="margin-top:16px">
        <div class="gn-sec-title" style="font-size:19px;margin-bottom:4px">مكافآت المؤسسات</div>
        <%
            if (!string.IsNullOrEmpty(ui_Coins_Organizations)
                && ui_Coins_Organizations.Trim().Length > 0)
            {
        %>
        <%= ui_Coins_Organizations %>
        <%
            }
            else
            {
        %>
        <div class="gn-empty">لسه مفيش مكافآت من المؤسسات</div>
        <%
            }
        %>
    </div>

</div>

</asp:Content>
