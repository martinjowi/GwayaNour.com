<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Users-CoinsUpdates/Default.aspx.cs" Inherits="CP_UsersCoinsUpdates_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>المستخدمون</a></li>
<li><a>المكافآت</a></li>
</ul>
<div class="row">


<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">كود المستخدم [#]:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_UserID" runat="server" placeholder="كود المستخدم"  CssClass="form-control"></asp:TextBox>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">من:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_srch_From_On" runat="server" name="date_ordered" value="" placeholder="من تاريخ" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">إلى:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_srch_To_On" runat="server" name="date_ordered" value="" placeholder="إلى تاريخ" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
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
        onclick="f_ListSearch_Hide()" data-toggle='tooltip' data-original-title='إغلاق البحث' title='إغلاق البحث'><i class="material-icons">close</i></a>
</div>

</div>



<div class="col-sm-12 ui-Add">

<div class="clear"></div>
<br />

<fieldset class="List-Add">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">كود المستخدم [#]:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_save_UserID" runat="server" placeholder="كود المستخدم"  CssClass="form-control"></asp:TextBox>
<asp:Label ID="msg_userNotFound" runat="server" Visible=false>هذا المستخدم غير موجود</asp:Label>
<asp:Label ID="msg_notAllowed" runat="server" Visible=false>لا تملك صلاحية الوصول إلى هذا المستخدم</asp:Label>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">العملات المستخدمة:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_save_Coins" runat="server" placeholder="العملات"  CssClass="form-control"></asp:TextBox>
<asp:Label ID="msg_noEnoughCoins" runat="server" Visible=false>رصيد العملات لدى هذا المستخدم لا يكفي لهذه المكافأة</asp:Label>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">المكافأة:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_save_For" runat="server" placeholder="المكافأة"  CssClass="form-control"></asp:TextBox>
</div>
</div>

</fieldset>

<div class="buttons clearfix List-Add" style="text-align:center">
<asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-add btn-save"
        onclick="btn_Save_Click"><i class="material-icons">save</i></asp:LinkButton>
<a class="btn btn-primary filter-btn-Cancel" 
        onclick="f_ListAdd_Hide()" data-toggle='tooltip' data-original-title='إغلاق الإضافة' title='إغلاق الإضافة'><i class="material-icons">close</i></a>
</div>

</div>



</div>




<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">لا يمكن حذف هذا العنصر لارتباطه ببيانات أخرى</div>
</div>



<div class="product-filter clearfix">
    <a id="btn_ShowAdd" class="product-btn-add product-btn-new btn-add" data-toggle="tooltip" 
        title="إضافة" style="display:none;" onclick="f_ListAdd_Show();"><i class="material-icons">add</i></a>
    <a id="btn_ShowSearch" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="بحث" style="display:none;" onclick="f_ListSearch_Show();"><i class="material-icons">search</i></a>
    <a id="btn_Print" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="طباعة" onclick="f_PrintWindow();"><i class="material-icons">local_printshop</i></a>
<div class="product-filter_elem">
<div class="button-view">
<button type="button" id="list-view" data-toggle="tooltip" title="عرض قائمة" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
<button type="button" id="grid-view" data-toggle="tooltip" title="عرض شبكة" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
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
                <div class="name">
                <asp:Label id="lbl_Coins" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Coins") %>' ></asp:Label>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt"
                    <%# string.IsNullOrEmpty(txt_srch_UserID.Text) 
                        && DataBinder.Eval(Container.DataItem,"User_Name")!=Convert.DBNull 
                                ? "" : "style='display:none;'" %>>
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">person</i></td>
                <td><asp:Label id="Label3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"User_Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">edit</i></td>
                <td><asp:Label id="Label1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Admin_Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt" 
                    <%# DataBinder.Eval(Container.DataItem,"On")!=Convert.DBNull 
                                ? "" : "style='display:none;'" %> >
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">event</i></td>
                <td><asp:Label id="lbl_OnAt" runat="server" Text='<%# Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"On")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt"
                    <%# DataBinder.Eval(Container.DataItem,"For")!=Convert.DBNull 
                                ? "" : "style='display:none;'" %>>
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><asp:Label id="Label2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"For") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="حذف" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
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


<% 
        if (string.IsNullOrEmpty(Request.Params["showSearch"]) || Request.Params["showSearch"].Trim() == "0")
        {
%>
<script>
    $(function () {
        f_ListSearch_Hide();
    });
</script>
<% 
        }
%>


<% 
        if (string.IsNullOrEmpty(Request.Params["showAdd"]) || Request.Params["showAdd"].Trim() == "0")
        {
%>
<script>
    $(function () {
        f_ListAdd_Hide();
    });
</script>
<% 
        }
%>



<div id="ui_Script" runat=server></div>

</asp:Content>

