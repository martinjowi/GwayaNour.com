<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/ADs/Edit.aspx.cs" Inherits="CP_ADs_Edit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Tools</a></li>
<li><a id="lnk_Back_nav" runat=server>Notifications</a></li>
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




<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show Mode:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_ShowMode" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_ShowMode" runat="server" CssClass="form-control" >
    <asp:ListItem Text="not set" Value></asp:ListItem>
    <asp:ListItem Text="Small" Value="0"></asp:ListItem>
    <asp:ListItem Text="Large" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show For:
<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="ddl_DeviceType" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_DeviceType" runat="server" CssClass="form-control" >
    <asp:ListItem Text="not set" Value Selected=True></asp:ListItem>
    <asp:ListItem Text="All" Value="N"></asp:ListItem>
    <asp:ListItem Text="Web" Value="0"></asp:ListItem>
    <asp:ListItem Text="Mobile" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Logo:</label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr id="ui_Logo" runat=server visible=false>
<td style="position:relative;">
<asp:Image ID="img_Logo" runat="server" CssClass="form-control" />
<asp:LinkButton ID="btn_Logo_Remove" runat="server" 
        CssClass="product-btn product-btn-delete" 
        style="position:absolute; bottom:10px; right:15px;" 
        onclick="btn_Logo_Remove_Click"><span class="material-icons">close</span></asp:LinkButton>
</td>
</tr>
<tr>
<td><asp:FileUpload ID="file_Logo" runat="server" CssClass="form-control"/></td>
</tr>
</table>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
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

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:Label ID="hdn_curr_ShowOn_From" runat="server" Visible=false></asp:Label>
<asp:TextBox ID="txt_ShowOn_From" runat="server" name="date_ordered" value="" placeholder="Show From" data-date-format="DD MMM YYYY" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>

<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Show To:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_ShowOn_To" runat="server" name="date_ordered" value="" placeholder="Show To" data-date-format="DD MMM YYYY" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div required">
<asp:CheckBox ID="cb_isImmediate" runat="server" Text="is Immediate" />
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">URL:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_URL" runat="server" placeholder="URL"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Open in:
<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="ddl_URL_Target" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_URL_Target" runat="server" CssClass="form-control" >
    <asp:ListItem Text="not set" Value Selected=True></asp:ListItem>
    <asp:ListItem Text="in same" Value="0"></asp:ListItem>
    <asp:ListItem Text="in new" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Shows Max:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_Shows_Max" runat="server" placeholder="Shows Max"  CssClass="form-control" MaxLength="99999" Width="100px"></asp:TextBox>
</div>
</div>

<div class="clear"></div>

<div class="form-group" runat=server visible=false>
<label class="col-sm-2 control-label field-label" for="input-firstname">Target-Membership:
<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="ddl_audiance_hasMembership" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_audiance_hasMembership" runat="server" CssClass="form-control" >
    <asp:ListItem Text="not set" Value Selected=True></asp:ListItem>
    <asp:ListItem Text="All" Value="N"></asp:ListItem>
    <asp:ListItem Text="NOT member" Value="0"></asp:ListItem>
    <asp:ListItem Text="IS member" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Target-Age:</label>
<div class="col-sm-10 field-input-div required">
<table border=0 cellpadding=0 cellspacing=0>
<tr>
<td><asp:TextBox ID="txt_audiance_Age_From" runat="server" placeholder="From"  CssClass="form-control" MaxLength="99999" Width="80px"></asp:TextBox></td>
<td>-</td>
<td><asp:TextBox ID="txt_audiance_Age_To" runat="server" placeholder="To"  CssClass="form-control" MaxLength="99999" Width="80px"></asp:TextBox></td>
</tr>
</table>

</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Target-Gender:
<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*" ControlToValidate="rbl_audiance_Gender" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:RadioButtonList ID="rbl_audiance_Gender" runat="server" RepeatDirection=Horizontal>
    <asp:ListItem Text="All" Value="N"></asp:ListItem>
    <asp:ListItem Text="Females" Value="0"></asp:ListItem>
    <asp:ListItem Text="Males" Value="1"></asp:ListItem>
</asp:RadioButtonList>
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

