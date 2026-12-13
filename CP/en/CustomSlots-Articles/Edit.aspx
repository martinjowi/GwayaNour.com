<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/CustomSlots-Articles/Edit.aspx.cs" Inherits="CP_CustomSlotsArticles_Edit" validateRequest="false" %>

<%@ Register src="../../WUC_Content_Photos.ascx" tagname="WUC_Content_Photos" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<script src="../../../Plgn-ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Articles</a></li>
<li><a id="lnk_Back_nav" runat=server>Main</a></li>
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
<label class="col-sm-2 control-label field-label" for="input-firstname">Section:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_CustomSlot_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div ">
<asp:DropDownList ID="ddl_CustomSlot_ID" runat="server" CssClass="form-control" AutoPostBack="True" onselectedindexchanged="ddl_CustomSlot_ID_SelectedIndexChanged">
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

<div id="ui_SVG" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Icon (svg):</label>
<div class="col-sm-10 field-input-div ">
<table border=0 cellpadding=0 cellspacing=0 style="width:100%;">
<tr>
<td id="show_svg" runat=server></td>
<td><asp:TextBox ID="txt_svg" runat="server" CssClass="form-control"></asp:TextBox></td>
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





















    <uc1:WUC_Content_Photos ID="WUC_Content_Photos1" runat="server" />





















<div class="clear"></div>


<div id="ui_Content" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Content:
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

<div runat=server visible=false>
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Weight:</label>
<div class="col-sm-10 field-input-div ">
<asp:TextBox ID="txt_Weight" runat="server" placeholder="Weight"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
<div class="col-sm-10 field-input-div ">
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
<div class="col-sm-10 field-input-div ">
<div class="input-group datetime">
<asp:TextBox ID="txt_To_OnAt" runat="server" name="date_ordered" value="" placeholder="To On/To" data-date-format="DD MMM YYYY hh:mm a" class="form-control txt_From_OnAt_ON" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div id="ui_Link" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Link:</label>
<div class="col-sm-10 field-input-div">
<div id="ui_LinkTxt_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_LinkTxt_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_LinkTxt_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_LinkTxt_1" runat="server" placeholder="LinkTxt"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_LinkTxt_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_LinkTxt_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_LinkTxt_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_LinkTxt_2" runat="server" placeholder="LinkTxt"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<asp:TextBox ID="txt_Link_URL" runat="server" placeholder="Link"  CssClass="form-control" MaxLength="99999"></asp:TextBox>
<asp:DropDownList ID="ddl_Link_Target" runat="server" CssClass="form-control">
    <asp:ListItem Text="Same page" Value></asp:ListItem>
    <asp:ListItem Text="New page" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>
    

<div class="clear"></div>
    
<div id="ui_HPshow" runat=server  class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname"></label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr>
<td>
<input id="cb_isHPshow" runat=server type="checkbox" checked=checked class="switch -Toggle" />
<label for="ctl00_ctl00_PH_Content_Main_PH_Content_Inner_cb_isHPshow" class="switch">Toggle</label>
</td>
<td class="cntrl-lbl-space"></td>
<td>&nbsp;Show in Homepage</td>
</tr>
</table>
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

