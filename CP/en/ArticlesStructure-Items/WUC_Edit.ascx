<%@ Control Language="C#" AutoEventWireup="true" CodeFile="../../Code/ArticlesStructure-Items/WUC_Edit.ascx.cs" Inherits="CP_ArticlesStructureItems_WUC_Edit" %>




<%@ Register src="../../WUC_Content_Photos.ascx" tagname="WUC_Content_Photos" tagprefix="uc1" %>



<asp:Label ID="hdn_Article_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Structure_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Structure_TypeID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Level" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_FilesFolder" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_isDirectItems" runat="server" Visible=false></asp:Label>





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

<div id="ui_Image2Part" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Image2:</label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr id="ui_Image2" runat=server visible=false>
<td style="position:relative;">
<asp:Image ID="img_Image2" runat="server" CssClass="form-control" />
<asp:LinkButton ID="btn_Image2_Remove" runat="server" 
        CssClass="product-btn product-btn-delete" 
        style="position:absolute; bottom:10px; right:15px;" 
        onclick="btn_Image2_Remove_Click"><span class="material-icons">close</span></asp:LinkButton>
</td>
</tr>
<tr>
<td><asp:FileUpload ID="file_Image2" runat="server" CssClass="form-control"/></td>
</tr>
</table>
</div>
</div>

<div class="clear"></div>

<div id="ui_FilePart" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">File:</label>
<div class="col-sm-10 field-input-div">
<table border=0 cellpadding=0 cellspacing=0>
<tr id="ui_File" runat=server visible=false>
<td style="position:relative;">
<asp:HyperLink ID="lnk_FileExtension" runat="server" Target=_blank>go to file</asp:HyperLink>
<asp:LinkButton ID="btn_File_Remove" runat="server" 
        CssClass="product-btn product-btn-delete" 
        onclick="btn_Image_Remove_Click"><span class="material-icons">close</span></asp:LinkButton>
</td>
</tr>
<tr>
<td><asp:FileUpload ID="file_File" runat="server" CssClass="form-control"/></td>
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

<div id="ui_Title2" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Title2:
</label>
<div class="col-sm-10 field-input-div">
<div id="ui_Title2_1" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Title2_LangID_1" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Title2_LangName_1" runat="server" Text="EN" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Title2_1" runat="server" placeholder="Title2"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
</div>
<div id="ui_Title2_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Title2_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Title2_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
<asp:TextBox ID="txt_Title2_2" runat="server" placeholder="Title2"  CssClass="form-control -input-Pre" MaxLength="99999"></asp:TextBox>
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
<asp:Label ID="lbl_Content_LangName_1" runat="server" Text="EN" class="control-label field-label X-input-Pre"></asp:Label>
<textarea id="txt_Content_1" runat=server class="ckeditor" cols="20"  name="editor1" rows="10"></textarea>
</div>
<div id="ui_Content_2" runat=server visible=false class="-Lang-UI">
<asp:Label ID="hdn_Content_LangID_2" runat="server" Visible=false Text=""></asp:Label>
<asp:Label ID="lbl_Content_LangName_2" runat="server" Text="AR" class="control-label field-label X-input-Pre"></asp:Label>
<textarea id="txt_Content_2" runat=server class="ckeditor" cols="20"  name="editor1" rows="10"></textarea>
</div>
</div>
</div>

<div class="clear"></div>

<div id="ui_Link" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Link:</label>
<div class="col-sm-10 field-input-div ">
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
    <asp:ListItem Text="Pop up" Value="0"></asp:ListItem>
    <asp:ListItem Text="New page" Value="1"></asp:ListItem>
</asp:DropDownList>
<asp:DropDownList ID="ddl_Link_Type" runat="server" Visible=false CssClass="form-control">
    <asp:ListItem Text="Link" Value></asp:ListItem>
    <asp:ListItem Text="Photo" Value="0"></asp:ListItem>
    <asp:ListItem Text="Youtube" Value="1"></asp:ListItem>
</asp:DropDownList>
</div>
</div>

<div class="clear"></div>

<div id="ui_From_OnAt" runat=server class="form-group">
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

<div id="ui_To_OnAt" runat=server class="form-group">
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

<div class="clear"></div>

</fieldset>


<div class="clear"></div>
<br />


<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
<br />
</div>

















<script>
    CKEDITOR.on('instanceCreated', function (event) {
        var editor = event.editor,
				element = editor.element;

        if (element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_txt_Content_1' ||
                element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_txt_Content_2') {

            editor.on('configLoaded', function () {

                editor.config.removePlugins = 'find,forms,iframe,editing,templates,find,newpage,smiley,stylescombo';

            });
        }

        if (element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_WUC_Edit1_txt_Content_1' ||
                element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_WUC_Edit1_txt_Content_2') {

            editor.on('configLoaded', function () {

                editor.config.removePlugins = 'find,forms,iframe,editing,templates,find,newpage,smiley,stylescombo';

            });
        }

        if (element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_WUC_Edit1_WUC_Edit1_txt_Content_1' ||
                element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_WUC_Edit1_WUC_Edit1_txt_Content_2') {

            editor.on('configLoaded', function () {

                editor.config.removePlugins = 'find,forms,iframe,editing,templates,find,newpage,smiley,stylescombo';

            });
        }

    });

	</script>
