<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/ADs/Default.aspx.cs" Inherits="CP_ADs_Default" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Tools</a></li>
<li onclick="document.location='./'"><a>Notifications</a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_ShowOnAt_From" runat="server" name="date_ordered" value="" placeholder="Show From" data-date-format="DD MMM YYYY" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show To:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_ShowOnAt_To" runat="server" name="date_ordered" value="" placeholder="Show To" data-date-format="DD MMM YYYY" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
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
                <div id='<%# DataBinder.Eval(Container.DataItem,"ID").ToString() %>' class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Logo_ext")) ? "" : "style='display:none;'" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/Logo/S."+DataBinder.Eval(Container.DataItem,"Logo_ext") %>' /></div>
                </div>

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Image_ext")) ? "" : "style='display:none;'" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/Image/S."+DataBinder.Eval(Container.DataItem,"Image_ext") %>' /></div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# Convert.IsDBNull(DataBinder.Eval(Container.DataItem,"Title"))  ? "style='display:none;'" : "" %>>
                <div class="name"><asp:Label id="lbl_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Title") %>' ></asp:Label></div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">


                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" 
                    NavigateUrl='<%# "Edit.aspx?ID="+DataBinder.Eval(Container.DataItem,"ID")
                                        +"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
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

