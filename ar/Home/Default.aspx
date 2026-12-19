<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Home/Default.aspx.cs" Inherits="Home_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<asp:Label ID="config_LinkTxt" runat="server" Visible="false" Text="دوس علشان تشوف"></asp:Label>

<div class="gn-wrap">
    <div class="gn-sec-head">
        <h2 class="gn-sec-title">الأقسام</h2>
        <!-- <a class="gn-more" href="../Categories/">كل الأقسام</a> -->
    </div>

    <div class="gn-rail">
        <%
            if (DT_Sections != null)
            {
                int int_Cover = 0;
                foreach (System.Data.DataRow DR in DT_Sections.Rows)
                {
                    int_Cover++;
                    string str_CoverClass = "gn-cover--blue";
                    if (int_Cover % 3 == 1) { str_CoverClass = "gn-cover--yellow"; }
                    else if (int_Cover % 3 == 2) { str_CoverClass = "gn-cover--blue"; }
                    else { str_CoverClass = "gn-cover--red"; }
        %>
        <a class="gn-cover <%= str_CoverClass %>" href='<%= Basic_Common.CategoryLink(DR["ID"], DR["List_StructureType_ID"]) %>'>
            <%
                if (!Basic.isNULL(DR["bannerV_ext"]))
                {
            %>
            <img class="gn-cover-img" src='<%= ResolveUrl("~/Photos/Categories/" + DR["ID"] + "/bannerV/_." + DR["bannerV_ext"]) %>' alt='<%: DR["Name"] %>' />
            <%
                }
            %>
            <span class="gn-cover-shade"></span>
            <span class="gn-cover-title"><%: DR["Name"] %></span>
        </a>
        <%
                }
            }
        %>
    </div>

    <div class="gn-cover-dots"><i></i><i></i><i></i></div>
</div>

<div class="gn-wrap">
    <div class="gn-sec-head">
        <h2 class="gn-sec-title">أُضيف حديثًا</h2>
    </div>

    <div class="gn-rail">
        <%
            if (DT_Recent != null)
            {
                foreach (System.Data.DataRow DR in DT_Recent.Rows)
                {
        %>
        <a class="gn-cover gn-cover--blue" href='<%= Basic_Common.ArticleLink(DR["ID"], DR["isShowInMaster"]) %>'>
            <%
                if (!Basic.isNULL(DR["Image_ext"]))
                {
            %>
            <img class="gn-cover-img" src='<%= ResolveUrl("~/Photos/Articles/" + DR["ID"] + "/image/M." + DR["Image_ext"]) %>' alt='<%: DR["Title"] %>' />
            <%
                }
            %>
            <span class="gn-cover-shade"></span>
            <span class="gn-cover-title"><%: DR["Title"] %></span>
        </a>
        <%
                }
            }
        %>
    </div>

    <div class="gn-cover-dots"><i></i><i></i><i></i></div>
</div>

</asp:Content>
