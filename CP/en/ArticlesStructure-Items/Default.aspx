<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/ArticlesStructure-Items/Default.aspx.cs" Inherits="CP_ArticlesStructureItems_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Articles</a></li>
<li><a id="lnk_header_Articles" runat=server></a></li>
<li><a id="lnk_header_ArticlesStructure" runat=server></a></li>
<li><a>Items</a></li>
</ul>





<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
</div>



<div class="product-filter clearfix">
    <asp:HyperLink ID="lnk_New" runat="server" 
        class="product-btn-add product-btn-new" data-toggle="tooltip" 
        title="Add New" NavigateUrl="edit.aspx"><i class="material-icons" style="">add</i></asp:HyperLink>
    <a id="btn_Print" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Print" onclick="f_PrintWindow();"><i class="material-icons">local_printshop</i></a>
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

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Image_ext")) ? "" : "style='display:none;'" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/image/S."+DataBinder.Eval(Container.DataItem,"Image_ext") %>' /></div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Title"))  ? "style='display:none;'" : "" %>>
                <div class="name"><asp:Label id="lbl_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Title") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Description"))  ? "style='display:none;'" : "" %>>
                <div class="sub"><asp:Label id="lbl_Description" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Description") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Link_URL"))  ? "style='display:none;'" : "" %>>
                <div class="sub"><asp:HyperLink id="lnk_Link" runat="server" data-toggle="tooltip" Text='<%# DataBinder.Eval(Container.DataItem,"Link_URL") %>' NavigateUrl='<%# DataBinder.Eval(Container.DataItem,"Link_URL") %>' Target=_blank CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td colspan=2><asp:Label id="Label1" runat="server" Text='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"From_OnAt")) ? Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"From_OnAt")) : "_" %>' ></asp:Label></td>
                </tr>
                <tr>
                <td><i class="material-icons -_lang_flipHor">subdirectory_arrow_right</i></td>
                <td><asp:Label id="Label2" runat="server" Text='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"To_OnAt")) ? Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"To_OnAt")) : "_" %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" NavigateUrl='<%# "Edit.aspx?"+"ArticleID="+Request.Params["ArticleID"]+"&StructureID="+Request.Params["StructureID"]+"&ID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
                </div>
                
                <div class="cart-button reOrder">
                <table class="uiLoading" border=0 cellpadding=0 cellspacing=0>
                    <tr><td style="text-align:center; vertical-align:middle;" valign=middle><div class="lds-hourglass"></div></td></tr>
                </table>
                <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="-reOrder -up"><a class="product-btn" data-toggle="tooltip" title="reOrder up" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",-1,\"ArticlesStructure_Items\",\"ArticleStructure_ID%3d" + DataBinder.Eval(Container.DataItem,"ArticleStructure_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_up</i></a></td>
                        <td class="-reOrder -down"><a class="product-btn" data-toggle="tooltip" title="reOrder down" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",1,\"ArticlesStructure_Items\",\"ArticleStructure_ID%3d" + DataBinder.Eval(Container.DataItem,"ArticleStructure_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_down</i></a></td>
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

