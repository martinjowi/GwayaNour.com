<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Articles/Default.aspx.cs" Inherits="CP_Articles_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Content</a></li>
<li onclick="document.location='./'"><a>Articles</a></li>
<%= ival_Nav_Parents %>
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
        onclick="btn_Search_Click" ViewStateMode="Disabled"><i class="material-icons">search</i></asp:LinkButton>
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

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td>#</td>
                <td><asp:Label id="Label3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ID_forUI") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt -Main" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Image_ext")) ? "" : "style='display:none;'" %>>
                <div class="name"><img class="-img" src='<%# str_FilesFolder+"/"+DataBinder.Eval(Container.DataItem,"ID")+"/image/S."+DataBinder.Eval(Container.DataItem,"Image_ext") %>' /></div>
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
                <td><i class="material-icons">lan</i></td>
                <td><asp:Label id="Label4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Category_FullName") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">directions</i></td>
                <td><asp:HyperLink id="lnk_URL" runat="server" Text='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/[L]/?ArticleID="+DataBinder.Eval(Container.DataItem,"ID") %>' NavigateUrl='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/"+config_Lang_Symb+"/?ArticleID="+DataBinder.Eval(Container.DataItem,"ID") %>' Target=_blank ></asp:HyperLink></td>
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

                <xxxxxxxxxxxxxxxxxxxx 
                    <%#     Basic.bool_isTrue(config_AdminsPrivileges[2]) 
                            && Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"AdminsCategories__EXISTS")) 
                                ? "" : "style='display:none;'"  %>  >

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="btn_Edit" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Edit" 
                    NavigateUrl='<%# "Edit.aspx?ID="+DataBinder.Eval(Container.DataItem,"ID")
                                        +(!string.IsNullOrEmpty(Request.Params["Prnt"])?"&Prnt="+Request.Params["Prnt"]:"")
                                        +(!string.IsNullOrEmpty(Request.Params["TypeID"]) ? "&TypeID=" + Request.Params["TypeID"] : "")
                                        +("&isDirectItems=" + DataBinder.Eval(Container.DataItem,"isDirectItems_int"))
                                        +"&retURL="+Server.UrlEncode(Request.RawUrl) %>' CommandName="Delete" ><i class="material-icons">create</i></asp:HyperLink>
                </div>

                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"isDirectItems_int")) <= 2  ? "" : "style='display:none;'" %>>
                <asp:HyperLink id="btn_Structure" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Structure" 
                    NavigateUrl='<%# "../ArticlesStructure/?ArticleID="+DataBinder.Eval(Container.DataItem,"ID")
                                                            +(!Basic.isNULL(DataBinder.Eval(Container.DataItem,"Category_ID"))?"&CategoryID="+DataBinder.Eval(Container.DataItem,"Category_ID"):"")
                                                            +("&isDirectItems=" + DataBinder.Eval(Container.DataItem,"isDirectItems_int")) %>' ><i class="material-icons">dashboard</i></asp:HyperLink>
                </div>
                
                <div class="cart-button reOrder" <%# ddl_srch_Category_ID.SelectedValue.Trim() != DataBinder.Eval(Container.DataItem,"Category_ID").ToString().Trim()  ? "style='display:none;'" : "" %>>
                <table class="uiLoading" border=0 cellpadding=0 cellspacing=0>
                    <tr><td style="text-align:center; vertical-align:middle;" valign=middle><div class="lds-hourglass"></div></td></tr>
                </table>
                <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="-reOrder -up"><a class="product-btn" data-toggle="tooltip" title="reOrder up" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",-1,\"Articles\",\"Category_ID%3d" + DataBinder.Eval(Container.DataItem,"Category_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_up</i></a></td>
                        <td class="-reOrder -down"><a class="product-btn" data-toggle="tooltip" title="reOrder down" onclick='<%# "f_reOrder("+DataBinder.Eval(Container.DataItem,"ID").ToString()+",1,\"Articles\",\"Category_ID%3d" + DataBinder.Eval(Container.DataItem,"Category_ID").ToString()+"\");" %>'><i class="material-icons">keyboard_arrow_down</i></a></td>
                    </tr>
                </table>
                </div>

                <div class="cart-button">
                <asp:HyperLink id="lnk_UsersVisited" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" data-original-title="Users Visited" title="Users Visited" NavigateUrl='<%# "../Users-Articles/?T=1&ArticleID="+DataBinder.Eval(Container.DataItem,"ID_forUI") %>'><span class="material-icons">people_alt</span></asp:HyperLink>
                </div>

                </xxxxxxxxxxxxxxxxxxxx>

                <% 
                    if (Basic.bool_isTrue(config_isHPpublisher))
                    {
                %>
                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"CustomSlotsRefs__COUNT"))>0 ? "style='display:none;'" : "" %> >
                <asp:LinkButton id="btn_ShowInHP" CssClass="product-btn" runat="server" data-toggle="tooltip" title="ShowInHP" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="ShowInHP" ><i class="material-icons">star_border</i></asp:LinkButton>
                </div>
                <div class="cart-button" <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem,"CustomSlotsRefs__COUNT"))>0 ? "" : "style='display:none;'" %> >
                <asp:LinkButton id="btn_HideInHP" CssClass="product-btn" runat="server" data-toggle="tooltip" title="HideInHP" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="HideInHP" ><i class="material-icons">star</i></asp:LinkButton>
                </div>
                <% 
                    }
                %>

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

