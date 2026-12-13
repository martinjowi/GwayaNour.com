<%@ Control Language="C#" AutoEventWireup="true" CodeFile="../../Code/Articles-Permissions/WUC.ascx.cs" Inherits="CP_ArticlesPermissions_WUC" %>

<asp:Label ID="hdn_Article_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_User_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_User_Name" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_User_Mobile" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Class_ID" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_Status" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_On_From" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_On_To" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_for_Class_ID" runat="server" Visible=false></asp:Label>


<asp:Repeater ID="rptr_List" runat="server" onitemcommand="rptr_List_ItemCommand">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">

                <div class="caption product-list-0311-cntnt">
                <div class="name">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td>
                    <i class="material-icons" style='color:Green; <%# DataBinder.Eval(Container.DataItem,"Status")!=Convert.DBNull && Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "display:none;" %>'>play_arrow</i>
                    <i class="material-icons" style='color:Red; <%# DataBinder.Eval(Container.DataItem,"Status")!=Convert.DBNull && !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "display:none;" %>'>clear</i>
                    <i class="material-icons" style='color:#aaa; <%# DataBinder.Eval(Container.DataItem,"Status")==Convert.DBNull ? "" : "display:none;" %>'>hourglass_empty</i>
                </td>
                <td>
                    <asp:Label id="lbl_Article_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Article_Title") %>' ></asp:Label>
                </td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">lan</i></td>
                <td><asp:Label id="Label4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Category_FullName") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <i class="material-icons" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"User__isActive")) ? "style='display:none;'" : "" %>>stop</i>
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">person</i></td>
                <td><asp:Label id="lnk_Name" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"User__Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">phone_iphone</i></td>
                <td><asp:Label id="lbl_Mobile" runat="server" Text='<%# Basic.f_Mobile__fromDB(DataBinder.Eval(Container.DataItem,"User__Mobile")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="sub">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td><i class="material-icons">event</i></td>
                <td><asp:Label id="lbl_On" runat="server" Text='<%# Basic.f_DateTime_format_forList(DataBinder.Eval(Container.DataItem,"On")) %>' ></asp:Label></td>
                </tr>
                </table>
                </div>
                </div>

                <div class="aside product-list-1211-cntrl listControls">

                <div class="cart-button">
                <asp:LinkButton id="btn_X" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Delete" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Delete" ><i class="material-icons">delete</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# DataBinder.Eval(Container.DataItem,"Status")==Convert.DBNull || !Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "style='display:none;'" %>>
                <asp:LinkButton id="btn_Status_setOn" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Accept" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Accept" ><i class="material-icons">done</i></asp:LinkButton>
                </div>

                <div class="cart-button" <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"Status")) ? "" : "style='display:none;'" %>>
                <asp:LinkButton id="btn_Status_setOff" CssClass="product-btn product-btn-edit" runat="server" data-toggle="tooltip" title="Refuse" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Refuse" ><i class="material-icons">cancel</i></asp:LinkButton>
                </div>

                </div>

                </div>
                <div class="clear"></div>
                </div>   
    </ItemTemplate>
    <FooterTemplate>
    </FooterTemplate>
</asp:Repeater>