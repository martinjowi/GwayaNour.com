<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Certificates/Edit.aspx.cs" Inherits="CP_Certificates_Edit" validateRequest="false" %>

<%@ Register src="../../WUC_Content_Photos.ascx" tagname="WUC_Content_Photos" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../../Plgn-ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Settings</a></li>
<li><a id="lnk_Back_nav" runat=server>Certificates</a></li>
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

<div id="ui_Title" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Name:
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





















    <uc1:WUC_Content_Photos ID="WUC_Content_Photos1" runat="server" />





















<div class="clear"></div>


<div id="ui_Content" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Details:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Content_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Content_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Content_LangName_1" runat="server" Text="EN" class="control-label field-label x-input-Pre"></asp:Label>
<textarea id="txt_Content_1" runat=server class="ckeditor" cols="20"  name="editor1" rows="10"></textarea>
</div>
<div id="ui_Content_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Content_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Content_LangName_2" runat="server" Text="AR" class="control-label field-label x-input-Pre"></asp:Label>
<textarea id="txt_Content_2" runat=server class="ckeditor" cols="20"  name="editor1" rows="10"></textarea>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group date">
<asp:TextBox ID="txt_From_On" runat="server" name="date_ordered" value="" placeholder="From On" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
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
<div class="input-group date">
<asp:TextBox ID="txt_To_On" runat="server" name="date_ordered" value="" placeholder="To On" data-date-format="DD MMM YYYY" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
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
























<div class="clear" style="padding-bottom:0;"></div>
<div id="ui_MembershipsTypes" runat=server class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
<div class="clear" style="padding-bottom:50px;"></div>
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_MembershipsTypes" aria-expanded="false" class="collapsed" aria-controls="collapse_MembershipsTypes">
              Memberships Allowed/Permissions
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_MembershipsTypes" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">
          
          
        <div class="product-filter clearfix" style="margin-top:0;">
        <div class="product-filter_elem">
        <div class="button-view">
        <button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
        <button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
        </div>
        </div> 
        </div>


          <asp:Repeater ID="rptr_MembershipsTypes" runat="server">
            <HeaderTemplate>
            </HeaderTemplate>
            <ItemTemplate>
                        <div class="product-layout product-layout-0111 product-list col-xs-12">
                        <div class="product-thumb transition options">

                        <div class="caption product-list-0211-cntnt">
                        <div class="name">
                        <asp:Label id="lbl_MembershipType_ID" runat="server" Visible=false Text='<%# DataBinder.Eval(Container.DataItem,"ID") %>' ></asp:Label>
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td>
                        <input type="checkbox" id="cb_Exists" runat=server checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Exists")) ? true : false %>' class="switch -Toggle" />
                        <label for='<%# "ctl00_ctl00_PH_Content_Main_PH_Content_Inner_rptr_MembershipsTypes_ctl0"+DataBinder.Eval(Container.DataItem,"RowNo")+"_cb_Exists" %>' class="switch">Toggle</label>
                        </td>
                        <td>&nbsp;</td>
                        <td><asp:Label id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div class="caption product-list-0311-cntnt">
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><asp:CheckBox ID="cb_isNeedApproval" runat="server" Text="need permission" Checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isNeedPermission")) ? true : false %>'></asp:CheckBox></td>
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














<script>

    // This code is generally not necessary, but it is here to demonstrate
    // how to customize specific editor instances on the fly. This fits well
    // this demo because we have editable elements (like headers) that
    // require less features.

    // The "instanceCreated" event is fired for every editor instance created.
    CKEDITOR.on('instanceCreated', function (event) {
        var editor = event.editor,
				element = editor.element;

        // Customize editors for headers and tag list.
        // These editors don't need features like smileys, templates, iframes etc.
        if (element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_txt_Content_1' ||
                element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_txt_Content_2') {
            // Customize the editor configurations on "configLoaded" event,
            // which is fired after the configuration file loading and
            // execution. This makes it possible to change the
            // configurations before the editor initialization takes place.
            editor.on('configLoaded', function () {

                // Remove unnecessary plugins to make the editor simpler.
                //editor.config.removePlugins = 'colorbutton,find,flash,font,forms,iframe,image,newpage,removeformat,smiley,specialchar,stylescombo,templates';
                editor.config.removePlugins = 'find,forms,iframe,editing,templates,find,newpage,smiley,stylescombo';

                //             Rearrange the layout of the toolbar.
                //            					editor.config.toolbarGroups = [
                //            						{ name: 'editing',		groups: [ 'basicstyles', 'links' ] },
                //            						{ name: 'font' },
                //            						{ name: 'clipboard',	groups: [ 'selection', 'clipboard' ] },
                //            						{ name: 'about' }
                //            					];

            });
        }
    });

	</script>



</asp:Content>

