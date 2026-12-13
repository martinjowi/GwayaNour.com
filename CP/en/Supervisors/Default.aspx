<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Supervisors/Default.aspx.cs" Inherits="CP_Supervisors_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Study</a></li>
<li><a>Supervisors</a></li>
</ul>




<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Name:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_Name" runat="server" placeholder="Name"  CssClass="form-control"></asp:TextBox>
</div>
</div>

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
    <a id="btn_ShowSearch" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Search" style="display:none;" onclick="f_ListSearch_Show();"><i class="material-icons">search</i></a>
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
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Label id="lbl_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:HyperLink id="lnk_Classes" CssClass="product-btn product-btn-edit -_autoW" runat="server" data-toggle="tooltip" title="Articles" NavigateUrl='<%# "../Articles-Supervisors/?"+"AdminID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'>
                    <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                    <td><i class="material-icons">file_copy</i></td>
                    <td><%# DataBinder.Eval(Container.DataItem, "__COUNT_Articles")%></td>
                    <td>/</td>
                    <td><%# DataBinder.Eval(Container.DataItem, "__ArticlesPermissions_COUNT_Users")%></td>
                    </tr>
                    </table>
                </asp:HyperLink>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="HyperLink1" CssClass="product-btn product-btn-edit -_autoW" runat="server" data-toggle="tooltip" title="Classes" NavigateUrl='<%# "../Classes/?"+"AdminID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'>
                    <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                    <td><i class="material-icons">supervised_user_circle</i></td>
                    <td><%# DataBinder.Eval(Container.DataItem, "Classes_COUNT")%></td>
                    <td>/</td>
                    <td><%# DataBinder.Eval(Container.DataItem, "Classes__ArticlesPermissions_COUNT_Users")%></td>
                    </tr>
                    </table>
                </asp:HyperLink>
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

