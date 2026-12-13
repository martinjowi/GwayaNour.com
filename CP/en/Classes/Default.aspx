<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Classes/Default.aspx.cs" Inherits="CP_Classes_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Study</a></li>
<li><a>Classes</a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Supervisor:</label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_srch_Supervisor_Admin_ID" runat="server" class="form-control">
    <asp:ListItem Text="show All" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_srch_From_On" runat="server" name="date_ordered" value="" placeholder="From On" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">To:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_srch_To_On" runat="server" name="date_ordered" value="" placeholder="To On" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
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
    <a id="lnk_Parent_Up" runat=server visible=false class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" title="Up" ><i class="material-icons">eject</i></a>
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
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Label id="lnk_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Supervisor_Admin_Name") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td colspan=2><asp:Label id="Label1" runat="server" Text='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"From_On")) ? Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"From_On")) : "_" %>' ></asp:Label></td>
                </tr>
                <tr>
                <td><i class="material-icons -_lang_flipHor">subdirectory_arrow_right</i></td>
                <td><asp:Label id="Label2" runat="server" Text='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"To_On")) ? Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"To_On")) : "_" %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" NavigateUrl='<%# "Edit.aspx?ID="+DataBinder.Eval(Container.DataItem,"ID")+(!string.IsNullOrEmpty(Request.Params["Prnt"])?"&Prnt="+Request.Params["Prnt"]:"")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="lnk_Articles" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Articles needed" NavigateUrl='<%# "../-Articles-Select/?Type=2&TableName="+Server.UrlEncode("Classes-Articles")+"&ArticleCol="+Server.UrlEncode("Article_ID")+"&Where="+Server.UrlEncode("Class_ID="+DataBinder.Eval(Container.DataItem,"ID"))+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'><i class="material-icons">mediation</i></asp:HyperLink>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="lnk_Permissions_Current" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Permissions related" NavigateUrl='<%# "../Articles-Permissions/?T=1&ClassID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'><i class="material-icons">playlist_add_check</i></asp:HyperLink>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="lnk_Permissions_Add" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Add Permissions" NavigateUrl='<%# "../Articles-Permissions/?forClassID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'><i class="material-icons">playlist_add</i></asp:HyperLink>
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

