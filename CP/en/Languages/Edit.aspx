<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Languages/Edit.aspx.cs" Inherits="CP_Languages_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Settings</a></li>
<li><a id="lnk_Back_nav" runat=server>Languages</a></li>
<li><a ID="lnk_Title_Nav" runat="server" >Data</a></li>
<li ID="lbl_Title_isNew" runat="server"><a><i class="material-icons">library_add</i></a></li>
<li ID="lbl_Title_isEdit" runat="server"><a><i class="material-icons">edit</i></a></li>
</ul>
    <asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<div class="row">
<div class="col-sm-12">

<div class="clear"></div>
<br />

<fieldset>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Name:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Name_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Name_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Name_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Name_1" runat="server" placeholder="Name"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_Name_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Name_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Name_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Name_2" runat="server" placeholder="Name"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Shortcut:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Shortcut_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Shortcut_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Shortcut_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Shortcut_1" runat="server" placeholder="Shortcut"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_Shortcut_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Shortcut_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Shortcut_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Shortcut_2" runat="server" placeholder="Shortcut"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">NavName:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_NavName_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_NavName_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_NavName_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_NavName_1" runat="server" placeholder="NavName"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_NavName_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_NavName_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_NavName_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_NavName_2" runat="server" placeholder="NavName"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div required">
    <asp:CheckBox ID="cb_isShow" runat="server" Text="Show in site" placeholder="Show in site"  />
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div required">
    <asp:CheckBox ID="cb_isDefault" runat="server" Text="Default" placeholder="Default"  />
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
</div>
<div class="pull-left">
<a id="lnk_Back_btn" runat=server data-toggle="tooltip"  title="Back to list" class="btn btn-primary back"><i class="material-icons">reply</i></a>
</div>
</div>

</div>
</div>



</asp:Content>

