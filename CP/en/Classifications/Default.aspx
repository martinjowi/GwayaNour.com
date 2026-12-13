<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Classifications/Default.aspx.cs" Inherits="CP_Classifications_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li onclick="document.location='../Categories/';"><a>Categories</a></li>
<%= ival_Nav_Cats %>
<li><a>Speakers</a></li>
<%= ival_Nav_Parents %>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div id="ui_srch_Category_ID" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Category:</label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_srch_Category_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="show all"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Name:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_Name" runat="server" placeholder="Name"  CssClass="form-control"></asp:TextBox>
</div>
</div>

</fieldset>

<div class="buttons clearfix List-Search" style="text-align:center">
<asp:LinkButton ID="btn_Search" runat="server" CssClass="btn btn-primary" 
        onclick="btn_Search_Click"><i class="material-icons">search</i></asp:LinkButton>
<a class="btn btn-primary filter-btn-Cancel" 
        onclick="f_ListSearch_Hide()" data-toggle='tooltip' data-original-title='Close search' title='Close search'><i class="material-icons">close</i></a>
</div>

</div>
</div>




<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
</div>



<div class="product-filter clearfix">
    <asp:HyperLink ID="lnk_New" runat="server" 
        class="product-btn-add product-btn-new" data-toggle="tooltip" 
        title="Add New" NavigateUrl="edit.aspx"><i class="material-icons" style="">add</i></asp:HyperLink>
    <a id="btn_ShowSearch" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Search" style="display:none;" onclick="f_ListSearch_Show();"><i class="material-icons">search</i></a>
    <a id="btn_Print" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Print" onclick="f_PrintWindow();"><i class="material-icons">local_printshop</i></a>
    <a id="lnk_Parent_Up" runat=server class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" title="Up" ><i class="material-icons">eject</i></a>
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

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"hasImage")) ? "style='display:none;'" : "" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/image/S.png" %>' /></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Label id="lnk_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" NavigateUrl='<%# "Edit.aspx?CategoryID="+DataBinder.Eval(Container.DataItem,"Category_ID")+"&ID="+DataBinder.Eval(Container.DataItem,"ID")+(!string.IsNullOrEmpty(Request.Params["Prnt"])?"&Prnt="+Request.Params["Prnt"]:"")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
                </div>

                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"CustomSlotsRefs__COUNT"))>0 ? "style='display:none;'" : "" %> >
                <asp:LinkButton id="btn_ShowInHP" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="ShowInHP" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="ShowInHP" ><i class="material-icons">star_border</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"CustomSlotsRefs__COUNT"))>0 ? "" : "style='display:none;'" %> >
                <asp:LinkButton id="btn_HideInHP" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="HideInHP" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="HideInHP" ><i class="material-icons">star</i></asp:LinkButton>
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

