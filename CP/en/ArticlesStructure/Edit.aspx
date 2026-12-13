<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/ArticlesStructure/Edit.aspx.cs" Inherits="CP_ArticlesStructure_Edit" %>

<%@ Register src="WUC_Edit.ascx" tagname="WUC_Edit" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

  <!--<script src="https://ajax.googleapis.com/ajax/libs/jquery/1.10.2/jquery.min.js"></script>-->

<script src="../../../plgn-ColorPicker/jquery.minicolors.min.js" type="text/javascript"></script>
<link href="../../../plgn-ColorPicker/jquery.minicolors.css" rel="stylesheet"/>

<script src="../../../Plgn-ckeditor/ckeditor.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li onclick="document.location='../Articles/';"><a>Articles</a></li>
<%= ival_Nav_Articles %>
<li><a id="lnk_Back_nav" runat=server>Structure</a></li>
<li id="ui_Title_Nav" runat="server" visible=false><a ID="lnk_Title_Nav" runat="server"></a></li>
<li ID="lbl_Title_isNew" runat="server"><a><i class="material-icons">library_add</i></a></li>
<li ID="lbl_Title_isEdit" runat="server" visible=false><a><i class="material-icons">edit</i></a></li>

</ul>
<div class="row">
<div class="col-sm-12">














<uc1:WUC_Edit ID="WUC_Edit1" runat="server" />

















<div class="buttons clearfix search-cntrls">
<div class="pull-right">
    <asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-primary" 
        data-toggle="tooltip"  title="Save" onclick="btn_Save_Click"><i class="material-icons">save</i></asp:LinkButton>
    <asp:LinkButton ID="btn_Delete" runat="server" Visible=false class="btn btn-primary delete" 
        data-toggle="tooltip" title="Delete" onclick="btn_Delete_Click" 
        CausesValidation="False"><i class="material-icons">delete</i></asp:LinkButton>
</div>
<div class="pull-left">
<a id="lnk_Back_btn" runat=server data-toggle="tooltip"  title="Back to list" class="btn btn-primary back"><i class="material-icons">reply</i></a>
</div>
</div>

</div>
</div>


    
    
</asp:Content>

