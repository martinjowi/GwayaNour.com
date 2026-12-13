<%@ Control Language="C#" AutoEventWireup="true" CodeFile="../../Code/ArticlesStructure/WUC_Edit.ascx.cs" Inherits="CP_ArticlesStructure_WUC_Edit" %>


<%@ Register src="../ArticlesStructure-Items/WUC_Edit.ascx" tagname="WUC_Edit" tagprefix="uc1" %>


<asp:Label ID="hdn_Article_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Type_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Level" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_FilesFolder" runat="server" Visible=false></asp:Label>


<div class="clear"></div>
<br />

<fieldset>

<div id="ui_Type_ID" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Type:
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="ddl_Type_ID" Display=Dynamic></asp:RequiredFieldValidator></label>
<div class="col-sm-10 field-input-div required">
<asp:DropDownList ID="ddl_Type_ID" runat="server" CssClass="form-control" 
        AutoPostBack="True" onselectedindexchanged="ddl_Type_ID_SelectedIndexChanged">
    <asp:ListItem Text="not set" Value></asp:ListItem>
</asp:DropDownList>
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

<div runat=server visible=false>
<div id="ui_ImagePart" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Background Image:</label>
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
</div>

<div class="clear"></div>

<div runat=server visible=false>
<div id="ui_BackColor" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">BackColor:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_BackColor" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div runat=server visible=false>
<div id="ui_ForeColor" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">ForeColor:</label>
<div class="col-sm-10 field-input-div required">
<asp:TextBox ID="txt_ForeColor" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
</div>
</div>
</div>

<div class="clear"></div>

<div id="ui_From_OnAt" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">From:</label>
<div class="col-sm-10 field-input-div required">
<div class="input-group datetime">
<asp:TextBox ID="txt_From_OnAt" runat="server" name="date_ordered" value="" placeholder="From On/At" data-date-format="DD MMM YYYY hh:mm a" class="form-control" style="width:99%; direction:ltr;"></asp:TextBox>
<span class="input-group-btn">
<button type="button" class="btn btn-default product-btn"><i class="material-icons">today</i></button>
</span>
</div>
</div>
</div>

<div class="clear"></div>

<div id="ui_To_OnAt" runat=server class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">To:</label>
<div class="col-sm-10 field-input-div required">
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

<div class="clear" style="padding-bottom:50px;"></div>
















<div id="ui_QuizzesMembershipsTypes" runat=server visible=false class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
<div class="clear"></div>
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_QuizzesMembershipsTypes" aria-expanded="false" class="collapsed" aria-controls="collapse_QuizzesMembershipsTypes">
              Settings
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_QuizzesMembershipsTypes" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">
          
          
        <div class="product-filter clearfix" style="margin-top:0;">
        <div class="product-filter_elem">
        <div class="button-view">
        <button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
        <button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
        </div>
        </div> 
        </div>

          <asp:Repeater ID="rptr_QuizzesMembershipsTypes" runat="server">
            <HeaderTemplate>
            </HeaderTemplate>
            <ItemTemplate>
                        <div class="product-layout product-layout-0111 product-list col-xs-12">
                        <div class="product-thumb transition options">

                        <div runat=server visible=false class="caption product-list-0311-cntnt">
                        <div class="name">
                        <asp:Label id="lbl_MembershipType_ID" runat="server" Visible=false Text='<%# DataBinder.Eval(Container.DataItem,"ID") %>' ></asp:Label>
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td>
                        <input type="checkbox" id="cb_Exists" runat=server checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Exists")) ? true : true %>' disabled=disabled class="switch -Toggle" />
                        <label for='<%# "ctl00_ctl00_PH_Content_Main_PH_Content_Inner"+str_checkToggle_append+"_rptr_QuizzesMembershipsTypes_ctl0"+DataBinder.Eval(Container.DataItem,"RowNo")+"_cb_Exists" %>' class="switch">Toggle</label>
                        </td>
                        <td>&nbsp;</td>
                        <td><asp:Label id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div runat=server visible=false class="caption product-list-0311-cntnt">
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><asp:CheckBox ID="cb_isMustToContinue" runat="server" Text="is required" Checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isMustToContinue")) ? true : false %>'></asp:CheckBox></td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div class="caption product-list-0311-cntnt" <%# ddl_Type_ID.SelectedIndex>0 && Convert.ToInt32(ddl_Type_ID.SelectedValue)==254 ? "style='display:none;'" : "style='display:none;'" %>>
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><i class="material-icons">alarm</i></td>
                        <td><asp:TextBox ID="txt_AnsweringPeriod" runat="server" style="width:50px;" Text='<%# DataBinder.Eval(Container.DataItem,"AnsweringPeriod") %>'></asp:TextBox></td>
                        <td>&nbsp;min.</td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div class="caption product-list-0311-cntnt">
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><i class="material-icons">autorenew</i></td>
                        <td><asp:TextBox ID="txt_TrialsAvailable" runat="server" style="width:50px;" Text='<%# DataBinder.Eval(Container.DataItem,"TrialsAvailable") %>'></asp:TextBox></td>
                        <td>&nbsp;trials</td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div class="caption product-list-0311-cntnt" <%# ddl_Type_ID.SelectedIndex>0 && Convert.ToInt32(ddl_Type_ID.SelectedValue)==254 ? "style='display:none;'" : "" %>>
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><i class="material-icons">done</i></td>
                        <td><asp:TextBox ID="txt_PassMarksPerc" runat="server" style="width:50px;" Text='<%# DataBinder.Eval(Container.DataItem,"PassMarks%") %>'></asp:TextBox></td>
                        <td>&nbsp;pass %</td>
                        </tr>
                        </table>
                        </div>
                        </div>

                        <div class="caption product-list-0311-cntnt" <%# ddl_Type_ID.SelectedIndex>0 && Convert.ToInt32(ddl_Type_ID.SelectedValue)==254 ? "style='display:none;'" : "" %>>
                        <div class="sub">
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td><i class="material-icons">local_offer</i></td>
                        <td><asp:TextBox ID="txt_bonusCoins" runat="server" style="width:50px;" Text='<%# DataBinder.Eval(Container.DataItem,"bonusCoins") %>'></asp:TextBox></td>
                        <td>&nbsp;coins</td>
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


































<div id="ui_QuizzesQuestionsQntyInTry" runat=server visible=false class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
<div class="clear"></div>
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_QuizzesQuestionsQntyInTry" aria-expanded="false" class="collapsed" aria-controls="collapse_QuizzesQuestionsQntyInTry">
              Questions Count In one Trial
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_QuizzesQuestionsQntyInTry" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne">
          <div class="panel-body">
          
          
        <div class="product-filter clearfix" style="margin-top:0;">
        <div class="product-filter_elem">
        <div class="button-view">
        <button type="button" id="Button1" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
        <button type="button" id="Button2" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
        </div>
        </div> 
        </div>

          <asp:Repeater ID="rptr_QuizzesQuestionsQntyInTry" runat="server">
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

                        <div class="caption product-list-0311-cntnt">
                        <div class="name">
                        <asp:Label id="lbl_Type_ID" runat="server" Visible=false Text='<%# DataBinder.Eval(Container.DataItem,"ID") %>' ></asp:Label>
                        <table border=0 cellpadding=0 cellspacing=0>
                        <tr>
                        <td>
                        <input type="checkbox" id="cb_Exists" runat=server checked='<%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Exists")) ? true : true %>' disabled=disabled class="switch -Toggle" />
                        <label for='<%# "ctl00_ctl00_PH_Content_Main_PH_Content_Inner"+str_checkToggle_append+"_rptr_QuizzesQuestionsQntyInTry_ctl0"+DataBinder.Eval(Container.DataItem,"RowNo")+"_cb_Exists" %>' class="switch">Toggle</label>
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
                        <td><i class="material-icons">library_add</i></td>
                        <td><asp:TextBox ID="txt_Quantity" runat="server" style="width:50px;" Text='<%# DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:TextBox></td>
                        <td>Questions</td>
                        </tr>
                        <tr>
                        <td></td>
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



























<uc1:WUC_Edit ID="WUC_Edit1" runat="server" Visible=false />





























<script>
    $(document).ready(function () {

        $('.minicolors').each(function () {
            $(this).minicolors({
                control: $(this).attr('data-control') || 'hue',
                defaultValue: $(this).attr('data-defaultValue') || '',
                format: $(this).attr('data-format') || 'hex',
                keywords: $(this).attr('data-keywords') || '',
                inline: $(this).attr('data-inline') === 'true',
                letterCase: $(this).attr('data-letterCase') || 'lowercase',
                opacity: $(this).attr('data-opacity'),
                position: $(this).attr('data-position') || 'bottom',
                swatches: $(this).attr('data-swatches') ? $(this).attr('data-swatches').split('|') : [],
                change: function (hex, opacity) {
                    var log;
                    try {
                        log = hex ? hex : 'transparent';
                        if (opacity) log += ', ' + opacity;
                        console.log(log);
                    } catch (e) { }
                },
                theme: 'default'
            });

        });

    });
    </script>