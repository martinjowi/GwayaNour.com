<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/CustomSlots-Articles/Default.aspx.cs" Inherits="CP_CustomSlotsArticles_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Articles</a></li>
<li><a>Main</a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Section:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_srch_CustomSlot_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_srch_CustomSlot_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="select" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Date:</label>
<div class="col-sm-10 field-input-div">
<div class="input-group date">
<asp:TextBox ID="txt_On_From" runat="server" name="date_ordered" value="" placeholder="From" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="fa fa-calendar"></i></button>
</span>
</div>
<div class="input-group date">
<asp:TextBox ID="txt_On_To" runat="server" name="date_ordered" value="" placeholder="To" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="fa fa-calendar"></i></button>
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

                <div class="caption product-list-0311-cntnt -Main" <%# Basic.isNULL(DataBinder.Eval(Container.DataItem,"SVG")) ? "style='display:none;'" : "" %>>
                <div class="name">
                <i><%# DataBinder.Eval(Container.DataItem,"SVG") %></i>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt -Main" <%# Basic.isNULL(DataBinder.Eval(Container.DataItem,"Image_ext")) ? "style='display:none;'" : "" %>>
                <div class="name">
                    <img class="-img" 
                        src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/image/S."+DataBinder.Eval(Container.DataItem,"Image_ext") %>'  />
                </div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Title"))  ? "style='display:none;'" : "" %>>
                <div class="name"><asp:Label id="lbl_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Title") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Description"))  ? "style='display:none;'" : "" %>>
                <div class="sub"><asp:Label id="lbl_Description" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Description") %>' ></asp:Label></div>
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

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Link_URL"))  ? "style='display:none;'" : "" %>>
                <div class="sub"><asp:HyperLink id="lnk_Link" runat="server" data-toggle="tooltip" Text='<%# DataBinder.Eval(Container.DataItem,"Link_URL") %>' NavigateUrl='<%# DataBinder.Eval(Container.DataItem,"Link_URL") %>' Target=_blank CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink></div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">
                
                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" NavigateUrl='<%# "Edit.aspx?ID="+DataBinder.Eval(Container.DataItem,"ID")+"&retURL="+Server.UrlEncode(Request.RawUrl) %>'><i class="material-icons">create</i></asp:HyperLink>
                </div>
                
                <div class="cart-button reOrder">
                <table class="uiLoading" border=0 cellpadding=0 cellspacing=0>
                    <tr><td style="text-align:center; vertical-align:middle;" valign=middle><div class="lds-hourglass"></div></td></tr>
                </table>
                <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="-reOrder -up"><a class="product-btn" data-toggle="tooltip" title="reOrder up" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",-1,\"CustomSlots_Articles\",\"CustomSlot_ID%3d" + DataBinder.Eval(Container.DataItem,"CustomSlot_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_up</i></a></td>
                        <td class="-reOrder -down"><a class="product-btn" data-toggle="tooltip" title="reOrder down" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",1,\"CustomSlots_Articles\",\"CustomSlot_ID%3d" + DataBinder.Eval(Container.DataItem,"CustomSlot_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_down</i></a></td>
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

