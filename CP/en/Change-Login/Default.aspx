<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Change-Login.aspx.cs" Inherits="ChangeLogin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a ID="lnk_Title_Nav" runat="server" >Login Info</a></li>
</ul>
    <asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<div class="row">
<div class="col-sm-12">

<div class="clear"></div>
<br />

<fieldset>
    
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">current Username:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_UserName" runat="server" placeholder="current Username"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_UserName" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
</div>

<div class="clear"></div>
    
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">current Password:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_Password" runat="server" placeholder="current Password"  
        CssClass="form-control" MaxLength="99999" TextMode="Password"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_Password" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
</div>

<div class="clear"></div>

<div id="ui_err_Login_notCorrect" runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div errMsg-inLine">
current login info is incorrect
</div>
</div>

<div class="clear"></div> 
    
<div class="form-group" runat=server visible=false>
<label class="col-sm-2 control-label field-label" for="input-firstname">new Username:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_UserName_New" runat="server" placeholder="new Username"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_UserName_New" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
<asp:Label id="ui_err_UserName_exists" runat=server Text="username is currently in use" Visible=false CssClass="errMsg-inLine"></asp:Label>
</div>

    
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">new Password:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_Password_New" runat="server" 
        placeholder="new Password"  CssClass="form-control" MaxLength="99999" 
        TextMode="Password"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_Password_New" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
</div>

<div class="clear"></div>
    
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">confirm new Password:</label>
<div class="col-sm-10 field-input-div">
<asp:TextBox ID="txt_Password_New_Confirm" runat="server" 
        placeholder="confirm new Password"  CssClass="form-control" 
        MaxLength="99999" TextMode="Password"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_Password_New_Confirm" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
<asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="X" 
        Display="Dynamic" CssClass="rfv_Required" ControlToCompare="txt_Password_New" 
        ControlToValidate="txt_Password_New_Confirm">X</asp:CompareValidator>
</div>
<div class="clear"></div>
</fieldset>


<div class="clear"></div>
<br />


<div class="buttons clearfix search-cntrls">
<div class="pull-right">
    <asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-primary" 
        data-toggle="tooltip"  title="Save" onclick="btn_Save_Click1"><i class="material-icons">save</i></asp:LinkButton>
</div>
<div class="pull-left">
<a id="lnk_Back_btn" runat=server visible=false data-toggle="tooltip"  title="Back" class="btn btn-primary back"><i class="material-icons">reply</i></a>
</div>
</div>

</div>
</div>


<asp:Label ID="hdn_Mod_Visa_Expiration_remember" runat="server" Visible=false></asp:Label>

</asp:Content>

