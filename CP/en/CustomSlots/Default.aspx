<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/CustomSlots/Default.aspx.cs" Inherits="CP_CustomSlots_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Settings</a></li>
<li><a>Home page Slots</a></li>
</ul>





<div class="product-filter clearfix">
<div class="product-filter_elem">
<div class="button-view">
<button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
<button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
</div>
</div> 

</div>

<div class="row">

<asp:Repeater ID="rptr_List" runat="server" onitemcommand="rptr_List_ItemCommand">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div id='<%# DataBinder.Eval(Container.DataItem,"ID").ToString() %>' class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Label id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" NavigateUrl='<%# "Edit.aspx?"+"ID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
                </div>

                <cntrl <%# Basic.bool_isTrue(config_AdminsPrivileges[2]) && Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"AdminsCategories__EXISTS_01")) ? "" : "style='display:none;'" %>>
                <div class="cart-button">
                <asp:HyperLink id="lnk_Items" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Items" NavigateUrl='<%# "../CustomSlots-Articles/?T=1"+"&CustomSlotID="+DataBinder.Eval(Container.DataItem,"ID") %>'><i class="material-icons">view_list</i></asp:HyperLink>
                </div>
                </cntrl>
                
                <div runat=server visible=false class="cart-button reOrder">
                <table class="uiLoading" border=0 cellpadding=0 cellspacing=0>
                    <tr><td style="text-align:center; vertical-align:middle;" valign=middle><div class="lds-hourglass"></div></td></tr>
                </table>
                <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="-reOrder -up"><a class="product-btn" data-toggle="tooltip" title="reOrder up" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",-1,\"CustomSlots\",\"HP_isSlot%3d1\");" %>'><i class="material-icons">keyboard_arrow_up</i></a></td>
                        <td class="-reOrder -down"><a class="product-btn" data-toggle="tooltip" title="reOrder down" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",1,\"CustomSlots\",\"HP_isSlot%3d1\");" %>'><i class="material-icons">keyboard_arrow_down</i></a></td>
                    </tr>
                </table>
                </div>

                </div>

                </div>
                <div class="clear"></div>
                </div>   
    </ItemTemplate>
    <FooterTemplate>
    </FooterTemplate>
</asp:Repeater>

    
</div>



    <div id="Script" runat=server></div>
</asp:Content>

