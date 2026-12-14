<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Shop/Default.aspx.cs" Inherits="Shop_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" runat="Server">
    <div class="gn-wrap-tight">
        <div class="gn-sec-head" style="margin-top:14px">
            <a class="gn-back-btn" href="javascript:history.back()" aria-label="رجوع">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"><path d="M9 18l6-6-6-6"></path></svg>
            </a>
            <h2 class="gn-sec-title">الهدايا</h2>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" runat="Server">

<div class="gn-wrap" data-pagetitle="الهدايا">

    <div class="gn-cat-chips">
        <a class="gn-cat-chip" href="../Shop/?OrganizationID=N">جوايا نور</a>
        <%= ui_Organizations %>
    </div>

    <div class="gn-list" style="margin-top:16px">
        <%= !string.IsNullOrEmpty(ui_List) ? ui_List : "<div class='gn-empty'>للأسف مفيش هدايا</div>" %>
    </div>

</div>

</asp:Content>
