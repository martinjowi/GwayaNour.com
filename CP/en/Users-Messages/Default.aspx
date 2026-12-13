<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Users-Messages/Default.aspx.cs" Inherits="CP_UsersMessages_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb" style="">
<li style="vertical-align:middle;">
<a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Users</a></li>
<li><a>Messages</a></li>
</ul>
<div class="row" runat=server visible=true>
<div class="col-sm-12 ui-Search">


<fieldset class="List-Search">
<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Type:</label>
<div class="col-sm-10 field-input-div">
<asp:DropDownList ID="ddl_Type_ID" runat="server" CssClass="form-control">
    <asp:ListItem Text="All" Value></asp:ListItem>
</asp:DropDownList>
</div>
</div>
</fieldset>

<div class="buttons clearfix List-Search" style="text-align:center">
<asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-primary" 
        onclick="btn_Search_Click"><i class="material-icons">search</i></asp:LinkButton>
<a class="btn btn-primary filter-btn-Cancel" 
        onclick="f_ListSearch_Hide()" data-toggle='tooltip' data-original-title='Close search' title='Close search'><i class="material-icons">close</i></a>
</div>

</div>
</div>
    <input id="Checkbox1" type="checkbox" value='1' checked=checked  />



<div id="ui_err_DeleteFailed" runat=server visible=false class="row">
<div class="col-sm-12 msg-error">Item Can't be Deleted, It is related to other data</div>
</div>



<div class="product-filter clearfix">
    <a id="btn_ShowSearch" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Search" style="display:none;" onclick="f_ListSearch_Show();"><i class="material-icons">search</i></a>
    <a id="btn_Print" class="product-btn-add product-btn-new btn-search" data-toggle="tooltip" 
        title="Print" onclick="f_PrintWindow();"><i class="material-icons">local_printshop</i></a>
<div class="product-filter_elem">
<div class="button-view">
<button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
<button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
</div>
</div> 

</div>


<div id="ui_List" class="row">

<asp:Repeater ID="rptr_List" runat="server" onitemcommand="rptr_List_ItemCommand">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div id='<%# DataBinder.Eval(Container.DataItem,"ID").ToString() %>' class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="name">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">mail_outline</i></td>
                <td><asp:Label id="lbl_Message" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Message") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">person</i></td>
                <td><asp:Label id="lbl_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">alternate_email</i></td>
                <td><asp:Label id="lbl_Email" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Email") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">phone_iphone</i></td>
                <td><asp:Label id="Label3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Phone") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">event</i></td>
                <td><asp:Label id="Label4" runat="server" Text='<%# Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"OnAt")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">mail_outline</i></td>
                <td><asp:Label id="Label5" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>
                
                <div class="clear"></div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete"><i class="material-icons">delete</i></asp:LinkButton>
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



<div id="Buffer" style="position:absolute; top:-999999px; display:none;"></div>









<script language=javascript>

    $('.uiLoading').hide();

    function f_reOrder(_ID, _OrderInc, _PrntIDs) {
        $('.uiLoading').show();
        var objAjax = $.ajax("../../Ajax/DataFields-reOrder/?ID=" + _ID + "&OrderInc=" + _OrderInc + (_PrntIDs != 0 ? ("&PrntIDs=" + _PrntIDs) : ""))
      .done(function () {
          $('.uiLoading').hide();
          var elm = $("#" + _ID);
          if (_OrderInc < 0) {
              // move up
              elm.insertBefore(elm.prev());
          }
          else {
              // move down
              elm.insertAfter(elm.next());
          }
      })
      .fail(function () {
      })
      .always(function () {
      });

    }

</script>




    <script type="text/javascript">
        $(window).on("load", function () {
            $('.boot-multiselect-demo').multiselect({
                buttonWidth: '100%'

            });
            /*
            $('.sbHolder').CSS('display', 'none');
            $('.btn-group').addClass('form-control');
            */
        }) 
    </script>


    <div id="Script" runat=server></div>
</asp:Content>

