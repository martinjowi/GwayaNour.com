<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Articles/Edit.aspx.cs" Inherits="CP_Articles_Edit" %>

<%@ Register src="../ArticlesStructure/WUC_Edit.ascx" tagname="WUC_Edit" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


<script src="../../../plgn-ColorPicker/jquery.minicolors.min.js" type="text/javascript"></script>
<link href="../../../plgn-ColorPicker/jquery.minicolors.css" rel="stylesheet"/>

<script src="../../../Plgn-ckeditor/ckeditor.js"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Content</a></li>
<li><a id="lnk_Back_nav" runat=server>Articles</a></li>
<%= ival_Nav_Parents %>
<li id="ui_Title_Nav" runat=server visible=false><a ID="lnk_Title_Nav" runat="server" ></a></li>
<li ID="lbl_Title_isNew" runat="server"><a><i class="material-icons">library_add</i></a></li>
<li ID="lbl_Title_isEdit" runat="server" visible=false><a><i class="material-icons">edit</i></a></li>
</ul>
    <asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<div class="row">
<div class="col-sm-12">

<div class="clear"></div>
<br />

<fieldset>




<div id="ui_Category" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Category:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_Category_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Category_ID" runat="server" CssClass="form-control" 
        AutoPostBack="True" 
        onselectedindexchanged="ddl_Category_ID_SelectedIndexChanged">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div id="ui_Classification_ID" runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Speaker:</label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Classification_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div id="ui_ImagePart" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Image:</label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr id="ui_Image" runat=server visible=false>
<td style="position:relative;">
<asp:Image ID="img_Image" runat="server" CssClass="form-control" />
<asp:LinkButton ID="btn_Image_Remove" runat="server" 
        CssClass="product-btn product-btn-delete" 
        style="position:absolute; bottom:10px; right:15px;" 
        onclick="btn_Image_Remove_Click"><span class="material-icons">close</span></asp:LinkButton>
</td>
</tr>
<tr>
<td><asp:FileUpload ID="file_Image" runat="server" CssClass="form-control"/></td>
</tr>
</table>
</div>
</div>

<div class="clear"></div>

<div id="ui_ListImagePart" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">List Image:</label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr id="ui_ListImage" runat=server visible=false>
<td style="position:relative;">
<asp:Image ID="img_ListImage" runat="server" CssClass="form-control" />
<asp:LinkButton ID="btn_ListImage_Remove" runat="server" 
        CssClass="product-btn product-btn-delete" 
        style="position:absolute; bottom:10px; right:15px;" 
        onclick="btn_ListImage_Remove_Click"><span class="material-icons">close</span></asp:LinkButton>
</td>
</tr>
<tr>
<td><asp:FileUpload ID="file_ListImage" runat="server" CssClass="form-control"/></td>
</tr>
</table>
</div>
</div>


<div class="clear"></div>


<div id="ui_isShowInMaster" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show in:
<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="ddl_isShowInMaster" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_isShowInMaster" runat="server" CssClass="form-control">
    <asp:ListItem Text="Full Content" Value="NULL"></asp:ListItem>
    <asp:ListItem Text="Gallery Page" Value="0"></asp:ListItem>
    <asp:ListItem Text="Video Page" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>


<div class="clear"></div>


<div id="ui_Title" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Title:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Title_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Title_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Title_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Title_1" runat="server" placeholder="Title"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_Title_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Title_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Title_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Title_2" runat="server" placeholder="Title"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div id="ui_Description" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Description:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Description_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Description_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Description_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Description_1" runat="server" placeholder="Description"  CssClass="form-control -input-Pre -autosize" TextMode=MultiLine MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_Description_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Description_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Description_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Description_2" runat="server" placeholder="Description"  CssClass="form-control -input-Pre -autosize" TextMode=MultiLine MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div id="Div1" runat=server visible=false>
<div id="ui_Weight" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Weight:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_Weight" runat="server" placeholder="Weight"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group datetime">
<asp:TextBox ID="txt_From_OnAt" runat="server" name="date_ordered" value="" placeholder="From On/At" data-date-format="DD MMM YYYY hh:mm a" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">To:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group datetime">
<asp:TextBox ID="txt_To_OnAt" runat="server" name="date_ordered" value="" placeholder="To On/To" data-date-format="DD MMM YYYY hh:mm a" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">KeyWords:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_KeyWords" runat="server" placeholder="KeyWords"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
</div>

<div class="clear"></div>
    
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr>
<td>
<input id="cb_isActive" runat=server type="checkbox" checked=checked class="switch -Toggle" />
<label for="ctl00_ctl00_PH_Content_Main_PH_Content_Inner_cb_isActive" class="switch">Toggle</label>
</td>
<td class="cntrl-lbl-space"></td>
<td>&nbsp;Active</td>
</tr>
</table>
</div>
</div>

<div class="clear"></div>




</fieldset>


<div class="clear"></div>
<br />


<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
<br />
</div>
























    <uc1:WUC_Edit ID="WUC_Edit1" runat="server" Visible=false />






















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

