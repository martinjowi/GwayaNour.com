<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/UsersQuizzes-Answers/Default.aspx.cs" Inherits="CP_UsersQuizzesAnswers_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="../../JS/Specials/reOrder.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
<li style="vertical-align:middle;"><a href="../Home/"><i class="material-icons">home</i></a></li>
<li><a>Quizzes</a></li>
<li><a id="lnk_header_User" runat=server></a></li>
<li><a id="lnk_header_Quiz" runat=server></a></li>
<li><a>Answers</a></li>
</ul>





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
                <div class="sub"><asp:Label id="lbl_Questions_Title" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Questions_Title") %>' ></asp:Label></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="name">
                    <asp:Label id="lbl_Answer" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Answer") %>' Visible='<%# Convert.ToUInt32(DataBinder.Eval(Container.DataItem,"Question_TypeID"))<4 ? true : false %>'></asp:Label>
                    <asp:HyperLink id="lnk_Answer" runat="server" data-toggle="tooltip" Text='<%# "File."+DataBinder.Eval(Container.DataItem,"Answer").ToString() %>' 
                        NavigateUrl='<%# Basic_Common.UsersQuizzes_Answers_FileLink(DataBinder.Eval(Container.DataItem,"User_ID"),
                                                                                    DataBinder.Eval(Container.DataItem,"UserQuiz_ID"),
                                                                                    DataBinder.Eval(Container.DataItem,"Question_ID"),
                                                                                    DataBinder.Eval(Container.DataItem,"Answer")   )    %>' Target=_blank Visible='<%# Convert.ToUInt32(DataBinder.Eval(Container.DataItem,"Question_TypeID"))==4 ? true : false %>'><i class="material-icons">attach_file</i></asp:HyperLink>
                </div>
                </div>





                

                <div class="aside product-list-1211-cntrl listControls" 
                        <%# Basic.bool_isTrue(DataBinder.Eval(Container.DataItem,"isQuiz")) ? "" : "style='display:none;'" %> >

                <div class="cart-button">
                <table border=0 cellpadding=0 cellspacing=0>
                <tr>
                <td <%# !Basic.isNULL(DataBinder.Eval(Container.DataItem,"Admin_Name")) ? "" : "style='display:none;'" %>>
                <table border=0 cellpadding=0 cellspacing=0 style="margin:0 10px;">
                <tr>
                <td><i class="material-icons">person_search</i></td>
                <td><asp:Label id="Label1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Admin_Name") %>' ></asp:Label></td>
                </tr>
                </table>
                </td>
                <td><asp:TextBox ID="txt_Mark" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Mark") %>' style="width:50px;"></asp:TextBox></td>
                <td>/<%# Basic.num_Nto0(DataBinder.Eval(Container.DataItem, "Question_Mark")) %></td>
                
                <% 
                    if (config_Admin_canEdit)
                    {
                %>
                <td><asp:LinkButton id="btn_markSet" CssClass="product-btn" runat="server" data-toggle="tooltip" title="Add Mark" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"UserQuiz_ID").ToString()+","+DataBinder.Eval(Container.DataItem,"QuestionOption_ID").ToString()+","+DataBinder.Eval(Container.DataItem,"RowNo").ToString() %>' CommandName="Mark_Set" ><i class="material-icons">check</i></asp:LinkButton></td>
                <td><asp:LinkButton id="btn_markClear" CssClass="product-btn product-btn-delete" runat="server" data-toggle="tooltip" title="Clear Mark" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"UserQuiz_ID").ToString()+","+DataBinder.Eval(Container.DataItem,"QuestionOption_ID").ToString() %>' CommandName="Mark_Clear" ><i class="material-icons">published_with_changes</i></asp:LinkButton></td>
                <% 
                    }
                %>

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



    <div id="Script" runat=server></div>
</asp:Content>

