<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Questions/Edit.aspx.cs" Inherits="CP_Questions_Edit" validateRequest="false" %>

<%@ Register src="../../WUC_Content_Photos.ascx" tagname="WUC_Content_Photos" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../../Plgn-ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Articles</a></li>
<li><a id="lnk_header_Articles" runat=server></a></li>
<li><a id="lnk_header_ArticlesStructure" runat=server></a></li>
<li><a id="lnk_Back_nav" runat=server>Questions</a></li>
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

<div class="clear"></div>


<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Type:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_Type_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Type_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
<asp:Label ID="hdn_Type_ID" runat="server" Visible=false></asp:Label>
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


<div id="ui_Mark" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Mark:
<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="txt_Mark" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_Mark" runat="server" placeholder="Mark"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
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

