<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Code/WUC_Content_Photos.ascx.cs" Inherits="CP_WUC_Content_Photos" %>



<div class="form-group">
<label class="col-sm-2 control-label field-label" for="input-firstname">Photos:</label>
<div class="col-sm-10 field-input-div">

<div class="clear"></div>

<fieldset class="List-Search" style="padding-top:0; padding-right:10px; padding-left:10px;">

<div class="product-filter clearfix" style="background-color: transparent; margin:0;">
<div class="product-filter_elem">
<div class="button-view">
<button type="button" id="list-view" data-toggle="tooltip" title="Horizontal lines" style="vertical-align:middle;"><i class="material-icons">view_list</i></button>
<button type="button" id="grid-view" data-toggle="tooltip" title="Table Cells" style="vertical-align:middle;"><i class="material-icons">view_module</i></button>
</div>
</div> 

</div>
<div id="ui_Photos_List" class="row">

<asp:Repeater ID="rptr_Photos_List" runat="server" 
        onitemcommand="rptr_Photos_List_ItemCommand">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
                <div class="product-layout product-layout-0111 product-list col-xs-12">
                <div class="product-thumb transition options">
                                
                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Image ID="img_Main" runat="server" ImageUrl='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/Photos/Content/"+ ( DataBinder.Eval(Container.DataItem,"rel_Type")!=Convert.DBNull ? ( Convert.ToInt32(DataBinder.Eval(Container.DataItem,"rel_Type")).ToString() + "/" + DataBinder.Eval(Container.DataItem,"rel_ID")) : "" ) +"/"+ DataBinder.Eval(Container.DataItem,"ID").ToString() + "/L.png" %>' /></div>
                </div>

                <div class="caption product-list-0311-cntnt">
                <div class="name"><asp:Label id="Label6" runat="server" Text='<%# Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath + "/Photos/Content/"+ ( DataBinder.Eval(Container.DataItem,"rel_Type")!=Convert.DBNull ? ( Convert.ToInt32(DataBinder.Eval(Container.DataItem,"rel_Type")).ToString() + "/" + DataBinder.Eval(Container.DataItem,"rel_ID")) : "" ) +"/"+ DataBinder.Eval(Container.DataItem,"ID").ToString() + "/L.png" %>' ></asp:Label></div>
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


<div class="form-group" style="border-top:solid 1px rgba(0,0,0,.3); padding-top:10px;">
<label class="col-sm-2 control-label field-label" for="input-firstname">File:
<asp:Label ID="err_File_rprd" runat="server" Text="*" CssClass="errMsg-inLine" Visible=false></asp:Label></label>
<div class="col-sm-10 field-input-div">
<asp:FileUpload ID="file_Photos_File" runat="server" CssClass="form-control" style="float:left;"/>
<asp:LinkButton ID="btn_Photos_Add" runat="server" CssClass="btn btn-primary" style="float:left; padding:10px;" 
        onclick="btn_Photos_Add_Click"><i class="material-icons">save</i></asp:LinkButton>
</div>
</div>

</fieldset>



</div>
</div>

















<asp:Label ID="hdn_rel_Type" runat="server" Visible=false></asp:Label>
<asp:Label ID="hdn_rel_ID" runat="server" Visible=false></asp:Label>