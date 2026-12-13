<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Content-Video/Default.aspx.cs" Inherits="ContentVideo_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">


















<div class="content -_Main full-height _Content-Video_" data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>







    <div class="fl-wrap full-height   video-single-wrapper">

    
            <% 
                if (!string.IsNullOrEmpty(ival_Content))
                { 
            %>
        <div class="show-details shibtn unvisthum2 sd_btn sd_btn2">شوف الباقي <i class="fal fa-long-arrow-right"></i></div>
            <%
                }
            %>

        
        <div class="video-holder-wrap fhhw">

            <%= ival_Banner %>
                        						        
            <%= ival_Video %>
							            
            <%= ival_Gallery %>

		</div>
        
    </div>



























    <div class="det-overlay act-closedet"></div>
    <div class="fix-pr-det hid-det hid-det-anim">
        <div class="fix-pr-det-dec"></div>
        <div class="fix-pr-det-dec2 color-bg"></div>
        <div class="act-closedet closedet_style"><i class="fal fa-times"></i></div>

        <div class="pr-det-container    fl-wrap full-height hidden-section">
        <div class="initscroll pr-details-wrap zo-no-overflow">






        




        <div class="clear"></div>
                                
        
        
                                
        <section  class="scroll_sec vc_template -freeCntnt" style="padding-top:0px; padding-bottom:0px;">
                 
            <%= ival_Content %>                  
                                
        </section>
        </div>
        </div>









        

        <div class="content-nav_holder">
            <div class="content-nav">
                <uc1:WUC_navBottom_Article ID="WUC_navBottom_Article1" runat="server" />
            </div>
        </div>

    </div>
                    <!-- project details  end-->
                    <!--thumbnail-container-->
    <div class="thumbnail-container tc2">
        <div class="thumbnail-wrap">
        </div>
    </div>
    <!--thumbnail-container end-->
    <div class="body-color-bg"></div>
</div>























</asp:Content>

