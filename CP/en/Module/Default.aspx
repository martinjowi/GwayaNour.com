<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Module/Default.aspx.cs" Inherits="CP_Module_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="../../../plgn-ColorPicker/jquery.minicolors.min.js" type="text/javascript"></script>
<link href="../../../plgn-ColorPicker/jquery.minicolors.css" rel="stylesheet"/>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Settings</a></li>
<li><a>Module</a></li>
</ul>
    <asp:Label ID="hdn_ID" runat="server" Visible=false></asp:Label>
<div class="row">
<div class="col-sm-12">

<div class="clear"></div>
<br />

<fieldset>

<div class="clear"></div>



















<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_MetaData" aria-expanded="false" class="collapsed" aria-controls="collapse_MetaData">
              Meta Data
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_MetaData" class="panel-collapse collapse" aria-expanded="false" role="tabpanel" aria-labelledby="headingOne" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            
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
            <asp:TextBox ID="txt_Description_1" runat="server" placeholder="Description"  CssClass="form-control -input-Pre -autosize -_FixedH" TextMode=MultiLine MaxLength="999"></asp:TextBox>
            </div>
            <div id="ui_Description_2" runat=server visible=false class="-Lang-UI">
            <asp:Label ID="hdn_Description_LangID_2" runat="server" Visible=false Text=""></asp:Label>
            <asp:Label ID="lbl_Description_LangName_2" runat="server" Text="AR" class="control-label field-label -input-Pre"></asp:Label>
            <asp:TextBox ID="txt_Description_2" runat="server" placeholder="Description"  CssClass="form-control -input-Pre -autosize -_FixedH" TextMode=MultiLine MaxLength="999"></asp:TextBox>
            </div>
            </div>
            </div>






          </div>
        </div>
      </section>      
</div>
























<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_BrowserIcon" aria-expanded="false" aria-controls="collapse_BrowserIcon" class="collapsed">
              Browser Icon
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_BrowserIcon" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">All:</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_BrowserIcon" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_BrowserIcon" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>






          </div>
        </div>
      </section>      
</div>



























<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_HeaderLogo" aria-expanded="false" aria-controls="collapse_HeaderLogo" class="collapsed">
              Header Logo
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_HeaderLogo" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(EN):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_HeaderLogo_EN" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_HeaderLogo_EN" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>

            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(AR):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_HeaderLogo_AR" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_HeaderLogo_AR" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>







          </div>
        </div>
      </section>      
</div>



























<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_FooterLogo" aria-expanded="false" aria-controls="collapse_FooterLogo" class="collapsed">
              Footer Logo
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_FooterLogo" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(en):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_FooterLogo_EN" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_FooterLogo_EN" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>

            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(ar):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_FooterLogo_AR" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_FooterLogo_AR" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>






          </div>
        </div>
      </section>      
</div>
























<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_LoadingLogo" aria-expanded="false" aria-controls="collapse_LoadingLogo" class="collapsed">
              Loading Logo
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_LoadingLogo" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(EN):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_LoadingLogo_EN" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_LoadingLogo_EN" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>

            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(AR):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_LoadingLogo_AR" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_LoadingLogo_AR" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>






          </div>
        </div>
      </section>      
</div>



















<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_AdminLogo" aria-expanded="false" aria-controls="collapse_AdminLogo" class="collapsed">
              Admin Logo
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_AdminLogo" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(EN):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_LogoAdmin_EN" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_LogoAdmin_EN" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>

            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">(AR):</label>
            <div class="col-sm-10 field-input-div">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td style="position:relative;">
            <asp:Image ID="img_LogoAdmin_AR" runat="server" />
            </td>
            </tr>
            <tr>
            <td><asp:FileUpload ID="file_LogoAdmin_AR" runat="server" CssClass="form-control"/></td>
            </tr>
            </table>
            </div>
            </div>







          </div>
        </div>
      </section>      
</div>























<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_TimingSettings" aria-expanded="false" aria-controls="collapse_TimingSettings" class="collapsed">
              Timing Settings
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_TimingSettings" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-4 control-label field-label" for="input-firstname">Time Correction:</label>
            <div class="col-sm-8 field-input-div required">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td><asp:TextBox ID="txt_TimeCorrection" runat="server" placeholder=""  CssClass="form-control" MaxLength="99999" style="width:50px;"></asp:TextBox></td>
            <td>minutes</td>
            </tr>
            </table>
            </div>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ErrorMessage="*" ControlToValidate="txt_TimeCorrection" Display="Dynamic" CssClass="rfv_Required"></asp:RequiredFieldValidator>
            </div>


            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-4 control-label field-label" for="input-firstname">Quiz bonusTrials expiration period:</label>
            <div class="col-sm-8 field-input-div required">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td><asp:TextBox ID="txt_Quiz_bonusTrials_exp" runat="server" placeholder=""  CssClass="form-control" MaxLength="99999" style="width:50px;"></asp:TextBox></td>
            <td>days</td>
            </tr>
            </table>
            </div>
            </div>


            <div class="clear"></div>

            <div class="form-group">
            <label class="col-sm-4 control-label field-label" for="input-firstname">Articles Permissions Period:</label>
            <div class="col-sm-8 field-input-div required">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td><asp:TextBox ID="txt_ArticlesPermissions_Period" runat="server" placeholder=""  CssClass="form-control" MaxLength="99999" style="width:50px;"></asp:TextBox></td>
            <td>days</td>
            </tr>
            </table>
            </div>
            </div>






          </div>
        </div>
      </section>      
</div>




















<div class="clear"></div>
<div class="form-group panel-group bs-accordion" role="tablist" aria-multiselectable="true">
      <section class="panel panel-default">
        <div class="panel-heading" role="tab">
          <h4 class="panel-title">
            <a role="button" data-toggle="collapse" data-parent="#accordion" href="#collapse_ColorsSettings" aria-expanded="false" aria-controls="collapse_ColorsSettings" class="collapsed">
              Colors Settings
              <span class="material-icons toggle-icon pull-right">keyboard_arrow_down</span>
            </a>
          </h4>
        </div>
        <div id="collapse_ColorsSettings" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingOne" aria-expanded="false" style="height: 0px;">
          <div class="panel-body">


          
          
        
        
            <div class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">ForeColor-Light:</label>
            <div class="col-sm-10 field-input-div">
            <asp:TextBox ID="txt_ForeColorLight" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
            </div>
            </div>

            <div class="clear"></div>

            <div id="Div1" runat=server class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">ForeColor-Dark:</label>
            <div class="col-sm-10 field-input-div">
            <asp:TextBox ID="txt_ForeColorDark" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
            </div>
            </div>

            <div class="clear"></div>

            <div id="Div2" runat=server class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">BackColor-Light:</label>
            <div class="col-sm-10 field-input-div">
            <asp:TextBox ID="txt_BackColorLight" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
            </div>
            </div>

            <div class="clear"></div>

            <div id="Div3" runat=server class="form-group">
            <label class="col-sm-2 control-label field-label" for="input-firstname">BackColor-Dark:</label>
            <div class="col-sm-10 field-input-div">
            <asp:TextBox ID="txt_BackColorDark" runat="server" placeholder="Color" CssClass="minicolors form-control" style="direction:ltr;" data-control="wheel" MaxLength="99999"  autocomplete="off" ></asp:TextBox>
            </div>
            </div>







          </div>
        </div>
      </section>      
</div>


















<div class="clear"></div>


<div class="clear"></div>


<div class="clear"></div>

<div class="clear"></div>


<div class="clear"></div>


<div class="clear"></div>

</fieldset>


<div class="clear"></div>
<br />
<br />
<br />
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
</div>

</div>
</div>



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


</asp:Content>

