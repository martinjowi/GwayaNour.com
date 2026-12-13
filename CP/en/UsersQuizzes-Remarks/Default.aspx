<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/UsersQuizzes-Remarks/Default.aspx.cs" Inherits="CP_UsersQuizzesRemarks_Default" validateRequest="false" %>

<%@ Register src="../../WUC_Content_Photos.ascx" tagname="WUC_Content_Photos" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../../Plgn-ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Quizzes</a></li>
<li><a id="lnk_header_User" runat=server></a></li>
<li><a id="lnk_header_Quiz" runat=server></a></li>
<li><a>Remarks</a></li>
</ul>







<div id="ui_AddNew" runat=server class="row">
<div class="col-sm-12">

<div class="clear"></div>
<br />

<fieldset>



<div class="clear"></div>





















    <uc1:WUC_Content_Photos ID="WUC_Content_Photos1" runat="server" />





















<div class="clear"></div>



<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Remark:</label>
<div class="col-sm-10 field-input-div ">
<textarea id="txt_Remark" runat=server class="ckeditor" cols="20"  name="editor1" rows="10"></textarea>
</div>
</div>




<div class="clear"></div>



</fieldset>


<div class="clear"></div>
<br />


<div class="buttons clearfix search-cntrls">
<div class="pull-right">
    <asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-primary" 
        data-toggle="tooltip"  title="Save" onclick="btn_Save_Click"><i class="material-icons">save</i></asp:LinkButton>
</div>
</div>


</div>
</div>














<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
</div>



<div class="product-filter clearfix">
    <a id="btn_Print" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Print" onclick="f_PrintWindow();"><i class="material-icons">local_printshop</i></a>
    <a id="lnk_Back" runat=server class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" title="Up" ><i class="material-icons">eject</i></a>
    <div class="product-filter_elem">
<div class="button-view">
<button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
<button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
</div>
</div>
</div>

<div class="row">

<asp:Repeater ID="rptr_List" runat="server" onitemcommand="rptr_List_ItemCommand">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="sub"><asp:Label id="lbl_On" runat="server" Text='<%# Basic.f_Date_format_forList(DataBinder.Eval(Container.DataItem,"On")) %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0211-cntnt">
                <div class="name"><asp:Label id="lbl_Remark" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Remark") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                    <table border=0 cellpadding=0 cellspacing=0>
                    <tr>
                    <td><i class="material-icons">person_search</i></td>
                    <td><asp:Label id="Label1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Admin_Name") %>' ></asp:Label></td>
                    </tr>
                    </table>
                </div>
                </div>


                <% 
                    if (config_Admin_canEdit)
                    {
                %>

                <div class="aside product-list-1211-cntrl listControls">
                
                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                </div>

                <% 
                    }
                %>



                </div>
                <div class="clear"></div>
                </div>   
    </ItemTemplate>
    <FooterTemplate>
    </FooterTemplate>
</asp:Repeater>

    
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
        if (element.getAttribute('id') == 'ctl00_ctl00_PH_Content_Main_PH_Content_Inner_txt_Remark') {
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




    <div id="Script" runat=server></div>
</asp:Content>

