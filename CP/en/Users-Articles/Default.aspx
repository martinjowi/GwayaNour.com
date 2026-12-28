<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Users-Articles/Default.aspx.cs" Inherits="CP_UsersArticles_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>المستخدمون</a></li>
<li><a>المقالات التي تمت زيارتها</a></li>
</ul>
<div class="row">
<div class="col-sm-12 ui-Search">

<div class="clear"></div>
<br />

<fieldset class="List-Search">

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">المستخدم [الكود]:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_User_ID" runat="server" placeholder="كود المستخدم"  CssClass="form-control"></asp:TextBox>
</div>
</div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">المقال:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_srch_Article_ID" runat="server" placeholder="كود المقال"  CssClass="form-control"></asp:TextBox>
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
</div>




<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">لا يمكن حذف هذا العنصر لارتباطه ببيانات أخرى</div>
</div>



<div class="product-filter clearfix">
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

<asp:Repeater ID="rptr_List" runat="server">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0211-cntnt" <%# !string.IsNullOrEmpty(txt_srch_Article_ID.Text) ? "style='display:none'" : "" %> >
                <div class="name">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>                
                <td><asp:HyperLink id="lbl_Quiz_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Article_Title") %>' Target=_blank NavigateUrl='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/[L]/?ArticleID="+DataBinder.Eval(Container.DataItem,"Article_ID") %>' ></asp:HyperLink></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">lan</i></td>
                <td><asp:Label id="Label4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Categories_FullName") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt" <%# !string.IsNullOrEmpty(txt_srch_User_ID.Text) ? "style='display:none'" : "" %> >
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">person</i></td>
                <td><asp:Label id="Label1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"User_Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">event</i></td>
                <td><asp:Label id="lbl_On" runat="server" Text='<%# Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"On")) %>' ></asp:Label></td>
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


</asp:Content>

