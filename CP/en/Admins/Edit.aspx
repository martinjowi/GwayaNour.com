<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Admins/Edit.aspx.cs" Inherits="CP_Admins_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Settings</a></li>
<li><a id="lnk_Back_nav" runat=server>Admins</a></li>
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
<label class="col-sm-2 control-label field-label" for="input-firstname">Name*:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_Name" runat="server" placeholder="Name"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_Name" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
</div>


<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Organization:</label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Organization_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>


<div id="ui_NameInPublic" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Name in public:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_NameInPublic_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_NameInPublic_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_NameInPublic_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_NameInPublic_1" runat="server" placeholder="Name In Public"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_NameInPublic_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_NameInPublic_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_NameInPublic_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_NameInPublic_2" runat="server" placeholder="Name In Public"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">User Name:</label>
<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
        ErrorMessage="*" ControlToValidate="txt_UserName" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_UserName" runat="server" placeholder="User Name"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
<asp:Label ID="err_UserName" runat="server" Text="this user name is used before" CssClass="form-control msg-error" Visible=false></asp:Label>
</div>
</div>

<div id="ui_PasswordReset" runat=server visible=false class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Password</label>
<div class="col-sm-10 field-input-div required">
<asp:LinkButton ID="btn_PasswordReset" runat="server" class="btn btn-primary delete" 
        data-toggle="tooltip" title="Reset password" 
        CausesValidation="False" onclick="btn_PasswordReset_Click"><i class="material-icons">sync</i></asp:LinkButton>
</div>
</div>


<div class="clear"></div>

<div id="ui_isActive" runat=server class="form-group">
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
























<div class="clear" style="padding-bottom:50px;"></div>
<div id="ui_AdminsPrivileges" runat=server class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_AdminsPrivileges" class="collapsed" aria-expanded="false" aria-controls="collapse_AdminsPrivileges">
              Privileges
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_AdminsPrivileges" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">
          
          
        <div class="product-filter clearfix" style="margin-top:0;">
        <div class="product-filter_elem">
        <div class="button-view">
        <button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
        <button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
        </div>
        </div> 
        </div>


          <asp:Repeater ID="rptr_AdminsPrivileges" runat="server">
            <HeaderTemplate>
            </HeaderTemplate>
            <ItemTemplate>
                        <div class="product-layout product-layout-0111 product-list col-xs-12">
                        <div class="product-thumb transition options -_inEdit">

                        <div class="caption product-list-0311-cntnt">
                        <div class="sub">
                        <i><%# DataBinder.Eval(Container.DataItem,"SVG") %></i>
                        </div>
                        </div>

                        <div class="caption product-list-0211-cntnt">
                        <div class="name">
                        <asp:Label id="lbl_ID" runat="server" Visible=false Text='<%# DataBinder.Eval(Container.DataItem,"ID") %>' ></asp:Label>
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td>
                        <input type="checkbox" id="cb_Exists" runat=server checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Exists")) ? true : false %>' class="switch -Toggle" />
                        <label for='<%# "ctl00_ctl00_PH_Content_Main_PH_Content_Inner_rptr_AdminsPrivileges_ctl0"+DataBinder.Eval(Container.DataItem,"RowNo")+"_cb_Exists" %>' class="switch">Toggle</label>
                        </td>
                        <td>&nbsp;</td>
                        <td><asp:Label id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></td>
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
        </div>
      </section>      
</div>
























<div class="clear"></div>
<div id="ui_AdminsCategories" runat=server class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_AdminsCategories" aria-expanded="false" class="collapsed" aria-controls="collapse_AdminsCategories">
              Categories
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_AdminsCategories" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">


          
          
        <asp:CheckBoxList ID="cbl_AdminsCategories" runat="server" CssClass="form-control">
        </asp:CheckBoxList>




          </div>
        </div>
      </section>      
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
    <asp:LinkButton ID="btn_Delete" runat="server" class="btn btn-primary delete" 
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

