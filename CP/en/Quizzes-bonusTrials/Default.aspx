<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Quizzes-bonusTrials/Default.aspx.cs" Inherits="CP_QuizzesBonusTrials_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Quizzes</a></li>
<li><a>Bonus Trials</a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">User ID:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_User_ID" runat="server" placeholder="User ID"  CssClass="form-control"></asp:TextBox>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">User Name:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_User_Name" runat="server" placeholder="User Name"  CssClass="form-control"></asp:TextBox>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">User Mobile:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_User_Mobile" runat="server" placeholder="User Mobile"  CssClass="form-control"></asp:TextBox>
</div>
</div>

<div id="ui_Quiz_ID" runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Quiz:</label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_Quiz_ID" runat="server" CssClass="form-control">
<asp:ListItem Text="Show all" Value></asp:ListItem>
</asp:DropDownList>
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

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Status:</label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_Status" runat="server" CssClass="form-control">
<asp:ListItem Text="Show all" Value></asp:ListItem>
<asp:ListItem Text="Requests" Value="N"></asp:ListItem>
<asp:ListItem Text="Approved" Value="1"></asp:ListItem>
<asp:ListItem Text="Refused" Value="0"></asp:ListItem>
<asp:ListItem Text="Used" Value="11"></asp:ListItem>
<asp:ListItem Text="Expired" Value="10"></asp:ListItem>
</asp:DropDownList>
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

                <div class="caption product-list-0211-cntnt">
                <div class="name">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td>
                    <i class="material-icons" style='color:Green;
                        <%#     Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) 
                                && !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isUsed")) 
                                && !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Expired")) 
                                    ? "" : "display:none;" %>'>done</i>
                    <i class="material-icons" style='color:Red;
                        <%#     DataBinder.Eval(Container.DataItem,"Status")!=Convert.DBNull && !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) 
                                    ? "" : "display:none;" %>'>clear</i>
                    <i class="material-icons" style='color:#aaa;
                        <%#     DataBinder.Eval(Container.DataItem,"Status")==Convert.DBNull 
                                    ? "" : "display:none;" %>'>hourglass_empty</i>
                    <i class="material-icons" style='color:Green;
                        <%#     Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isUsed")) 
                                    ? "" : "display:none;" %>'>done_all</i>
                    <i class="material-icons" style='color:Green;
                        <%#     Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) 
                                && !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isUsed")) 
                                && Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"[Expired]")) 
                                    ? "" : "display:none;" %>'>alarm_off</i>
                </td>
                <td><asp:Label id="lbl_Quiz_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Quiz_Title") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">person</i></td>
                <td><asp:Label id="lnk_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"User__Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td rowspan=2><i class="material-icons -_lang_flipHor">event</i></td>
                <td><asp:Label id="Label2" runat="server" Text='<%# Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"OnAt")) %>' ></asp:Label></td>
                </tr>
                <tr>
                <td>
                <table border=0 cellpadding=0 cellspacing=0 <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Expires_OnAt")) ? "" : "style='display:none;'" %>>
                <tr>
                <td><i class="material-icons -_lang_flipHor">double_arrow</i></td>
                <td><asp:Label id="Label4" runat="server" Visible='<%# DataBinder.Eval(Container.DataItem,"Expires_OnAt")!=Convert.DBNull ? true : false %>' Text='<%# Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"[Expires_OnAt]")) %>' ></asp:Label></td>
                </tr>
                </table>
                </td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"canEdit")) ? "" : "style='display:none;'" %>>

                <div class="cart-button" <%# DataBinder.Eval(Container.DataItem,"Status")==Convert.DBNull || !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "style='display:none;'" %>>
                <asp:LinkButton id="btn_Approve" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Approve" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Approve" ><i class="material-icons">done</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "style='display:none;'" %>>
                <asp:LinkButton id="btn_Decline" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Decline" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Decline" ><i class="material-icons">clear</i></asp:LinkButton>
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

