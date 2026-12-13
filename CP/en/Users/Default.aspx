<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Users/Default.aspx.cs" Inherits="CP_Users_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Users</a></li>
<li><a>List</a></li>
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
<label class="col-sm-2 control-label field-label" for="input-firstname">User ID:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_UserID" runat="server" placeholder="User ID"  CssClass="form-control"></asp:TextBox>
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



<div class="col-sm-12 ui-Add">

<div class="clear"></div>
<br />

<fieldset class="List-Add">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">User ID:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_save_UserID" runat="server" placeholder="User ID"  CssClass="form-control"></asp:TextBox>
</div>
</div>

</fieldset>

<div class="buttons clearfix List-Add" style="text-align:center">
<asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-add btn-save"
        onclick="btn_Save_Click"><i class="material-icons">save</i></asp:LinkButton>
<a class="btn btn-primary filter-btn-Cancel" 
        onclick="f_ListAdd_Hide()" data-toggle='tooltip' data-original-title='Close Add' title='Close Add'><i class="material-icons">close</i></a>
</div>

</div>



</div>




<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
</div>

<div id="ui_err_save_UserID_notExist" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Saving ... User ID doest not exist</div>
</div>


<div class="product-filter clearfix">
    <a id="btn_ShowAdd" class="product-btn-add product-btn-new btn-add" data-toggle="tooltip" 
        title="Add" style="display:none;" onclick="f_ListAdd_Show();"><i class="material-icons">add</i></a>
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
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td>#</td>
                <td><asp:Label id="Label1" runat="server" Text='<%# Basic.f_ID__ForUI(DataBinder.Eval(Container.DataItem,"ID")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="name">
                <i class="material-icons" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isActive")) ? "style='display:none;'" : "" %>>stop</i>
                <asp:HyperLink id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:HyperLink>                
                <asp:Label id="lbl_Gender_0" runat="server" Text='Female' Visible='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Gender")) ? false : true %>'><span class="material-icons">female</span></asp:Label>
                <asp:Label id="lbl_Gender_1" runat="server" Text='Male' Visible='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Gender")) ? true : false %>'><span class="material-icons">male</span></asp:Label>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">phone_iphone</i></td>
                <td><asp:Label id="lbl_Mobile" runat="server" Text='<%# Basic.f_Mobile__fromDB(DataBinder.Eval(Container.DataItem,"Mobile")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">email</i></td>
                <td><asp:Label id="lbl_Email" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Email") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt" style='<%# DataBinder.Eval(Container.DataItem,"Register_On")!=Convert.DBNull?"":"display:none;" %>'>
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">event</i></td>
                <td><asp:Label id="lbl_Register_On" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Register_On")!=Convert.DBNull? Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"Register_On")):"" %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">style</i></td>
                <td><asp:Label id="lbl_Coins" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Coins") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">workspace_premium</i></td>
                <td><asp:Label id="lbl_Points" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Points") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">file_copy</i></td>
                <td><asp:HyperLink id="lnk_ArticlesVisited" CssClass="list-inLine-Link" runat="server" data-toggle="tooltip" data-original-title="Articles Visited" title="Articles Visited" NavigateUrl='<%# "../Users-Articles/?T=1&UserID="+Basic.f_ID__ForUI(DataBinder.Eval(Container.DataItem,"ID")) %>' Text='<%# DataBinder.Eval(Container.DataItem,"UsersArticles__COUNT") %>'></asp:HyperLink></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">library_add_check</i></td>
                <td><asp:HyperLink id="lnk_UserQuizes" CssClass="list-inLine-Link" runat="server" data-toggle="tooltip" data-original-title="Quizes Answered" title="Quizes Answered" NavigateUrl='<%# "../Users-Quizzes/?T=1&UserID="+Basic.f_ID__ForUI(DataBinder.Eval(Container.DataItem,"ID")) %>' Text='<%# DataBinder.Eval(Container.DataItem,"UsersQuizzes__COUNT") %>'></asp:HyperLink></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">card_giftcard</i></td>
                <td><asp:HyperLink id="lnk_CoinsUpdates" CssClass="list-inLine-Link" runat="server" data-toggle="tooltip" data-original-title="Rewards" title="Rewards" NavigateUrl='<%# "../Users-CoinsUpdates/?T=1&UserID="+Basic.f_ID__ForUI(DataBinder.Eval(Container.DataItem,"ID")) %>' Text='<%# DataBinder.Eval(Container.DataItem,"UsersCoinsUpdates__COUNT") %>'></asp:HyperLink></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Admins_SumNames")) ? "" : "style='display:none;'" %>>
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">link</i></td>
                <td><asp:Label id="lbl_Supervisor" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Admins_SumNames") %>' ></asp:Label></td>
                <td><asp:LinkButton id="btn_Supervisor_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="clear relations" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Clear_Relations" ><i class="material-icons">clear</i></asp:LinkButton></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls" <%# Basic.bool_isTrue(config_AdminsPrivileges[6]) ? "" : "style='display:none;'"  %>>

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isActive")) ? "style='display:none;'" : "" %>>
                <asp:LinkButton id="btn_isActive_setOn" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Activate" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Continue" ><i class="material-icons">play_arrow</i></asp:LinkButton>
                </div>
                
                <div class="cart-button" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isActive")) ? "" : "style='display:none;'" %>>
                <asp:LinkButton id="btn_isActive_setOff" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Suspend" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Stop" ><i class="material-icons">stop</i></asp:LinkButton>
                </div>
                
                <div class="cart-button">
                <asp:LinkButton id="btn_resetPass" CssClass="product-btn" runat="server" data-toggle="tooltip" title="Reset Password" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="resetPassword" ><i class="material-icons">sync</i></asp:LinkButton>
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

<div class="row -Paging">
    <asp:LinkButton id="btn_Prev" CssClass="product-btn -PagingButton" runat="server" data-toggle="tooltip" title="Previous" CausesValidation="False" onclick="btn_Prev_Click">
        <svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px"><path d="M560-280 360-480l200-200v400Z"/></svg>
    </asp:LinkButton>
    <asp:DropDownList ID="ddl_pageIndex" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_pageIndex_changed">
        <asp:ListItem Text="1" Value="1"></asp:ListItem>
    </asp:DropDownList>
    <asp:LinkButton id="btn_Next" CssClass="product-btn -PagingButton" runat="server" data-toggle="tooltip" title="Next" CausesValidation="False" onclick="btn_Next_Click">
        <svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px"><path d="M400-280v-400l200 200-200 200Z"/></svg>
    </asp:LinkButton>
</div>



<script>
    $(function () {
        f_ListSearch_Hide();
        f_ListAdd_Hide();
    });
</script>

</asp:Content>

