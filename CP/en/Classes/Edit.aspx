<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Classes/Edit.aspx.cs" Inherits="CP_Classes_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Study</a></li>
<li><a id="lnk_Back_nav" runat=server>Classes</a></li>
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
<label class="col-sm-2 control-label field-label" for="input-firstname">Supervisor:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_Supervisor_Admin_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Supervisor_Admin_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>  

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:
<asp:Label ID="err_From_On" runat="server" Visible=false Text="X" CssClass="-msg -error"></asp:Label></label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_From_On" runat="server" name="date_ordered" value="" placeholder="From On" data-date-format="DD MMM YYYY" class="form-control txt_From_On" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">To:
<asp:Label ID="err_To_On" runat="server" Visible=false Text="X" CssClass="-msg -error"></asp:Label></label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_To_On" runat="server" name="date_ordered" value="" placeholder="To On" data-date-format="DD MMM YYYY" class="form-control txt_From_On" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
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
























<div class="clear" style="padding-bottom:50px;"></div>
<div id="ui_Auto" runat=server class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#Auto" aria-expanded="false" class="collapsed" aria-controls="Auto">
              Auto Settings
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="Auto" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">
          
          


            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname"></label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td>
            <input id="cb_auto_isActive" runat=server type="checkbox" checked=checked class="switch -Toggle" />
            <label for="ctl00_ctl00_PH_Content_Main_PH_Content_Inner_cb_auto_isActive" class="switch">Toggle</label>
            </td>
            <td class="cntrl-lbl-space"></td>
            <td>&nbsp;Active</td>
            </tr>
            </table>
            </div>
            </div>

            <div class="clear"></div>         

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
            <div class="col-sm-10 field-input-div required">
            <div class="input-group date">
            <asp:TextBox ID="txt_auto_From_On" runat="server" name="date_ordered" value="" placeholder="From On" data-date-format="DD MMM YYYY" class="form-control txt_From_On" style="width:99%; direction:ltr;"></asp:TextBox>
            <span class="input-group-btn">
            <button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
            </span>
            </div>
            </div>
            </div>

            <div class="clear"></div>  

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
            <div class="col-sm-10 field-input-div required">
            <div class="input-group date">
            <asp:TextBox ID="txt_auto_To_On" runat="server" name="date_ordered" value="" placeholder="To On" data-date-format="DD MMM YYYY" class="form-control txt_From_On" style="width:99%; direction:ltr;"></asp:TextBox>
            <span class="input-group-btn">
            <button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
            </span>
            </div>
            </div>
            </div>

            <div class="clear"></div>          

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">Max participants:</label>
            <div class="col-sm-10 field-input-div required">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td><asp:TextBox ID="txt_auto_Max" runat="server" name="date_ordered" value="" placeholder="Max." class="form-control" style="max-width:100px;"></asp:TextBox></td>
            <td>&nbsp;participants</td>
            </tr>
            </table>
            
            </div>
            </div>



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

