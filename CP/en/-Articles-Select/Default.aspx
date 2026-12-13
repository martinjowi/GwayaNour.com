<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/-Articles-Select/Default.aspx.cs" Inherits="CP__ArticlesSelect_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Articles Select</a></li>
<li><a href='<%= Server.UrlDecode(Request.Params["retURL"]) %>'><</a></li>
<li id="ui_Parent" runat=server><a id="lbl_Parent" runat=server></a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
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
    <a id="btn_ShowSearch" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Search" style="display:none;" onclick="f_ListSearch_Show();"><i class="material-icons">search</i></a>
    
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
                <div id='<%# DataBinder.Eval(Container.DataItem,"ID").ToString() %>' class='product-layout product-layout-0111 product-list col-xs-12 <%# DataBinder.Eval(Container.DataItem,"relCOUNT")!=Convert.DBNull ? "-_Selected" : "" %>'>
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Image_ext")) ? "" : "style='display:none;'" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/image/M."+DataBinder.Eval(Container.DataItem,"Image_ext") %>' /></div>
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
                <td><i class="material-icons">directions</i></td>
                <td><asp:Label id="Label3" runat="server" Text='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/[L]/?ArticleID="+DataBinder.Eval(Container.DataItem,"ID") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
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

                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"relCOUNT"))<=0 ? "" : "style='display:none;'" %> >
                <asp:LinkButton id="btn_Select" CssClass="product-btn -Off" runat="server" data-toggle="tooltip" title="Select" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Select" ><i class="material-icons">check</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"relCOUNT"))<=0 ? "style='display:none;'" : "" %> >
                <asp:LinkButton id="btn_unSelect" CssClass="product-btn -On" runat="server" data-toggle="tooltip" title="deSelect" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="deSelect" ><i class="material-icons">check</i></asp:LinkButton>
                </div>
                
                <div class="cart-button" <%# bool_useSubs ? "" : "style='display:none;'" %>>
                <asp:HyperLink id="lnk_Children" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" data-original-title="Sub" title="Sub" NavigateUrl='<%# Basic.f_URL_addParam(Request.RawUrl,"Prnt",(!string.IsNullOrEmpty(Request.Params["Prnt"])?Request.Params["Prnt"]+";":"")+DataBinder.Eval(Container.DataItem,"ID")) %>'><span class="material-icons">device_hub</span></asp:HyperLink>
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

