<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Content-Gallery/Default.aspx.cs" Inherits="ContentGallery_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">
























<div class="content -_Main full-height no-mob-hidden " data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>

    <div class="fixed-bottom-panel fs-fix-bom-panel fbp_single-car">
        <div class="hs_init-container">
            <div class="hs_init-wrap fl-wrap">
                <div class="hs_init"></div>
                <div class="fwcb fw-carousel-button-prev"><span><i class="fal fa-angle-left"></i></span> </div>
                <div class="fwcb fw-carousel-button-next"><span><i class="fal fa-angle-right"></i></span></div>
            </div>
        </div>
        <div class="fw-carousel-counter"></div>
        <div class="tumbnail-button show_thumbnails unvisthum">
            <div class="list">
                <div   class="list-btn">							
                    <span>
                    <i class="b1 c1"></i><i class="b1 c2"></i><i class="b1 c3"></i>
                    <i class="b2 c1"></i><i class="b2 c2"></i><i class="b2 c3"></i>
                    <i class="b3 c1"></i><i class="b3 c2"></i><i class="b3 c3"></i>
                    </span>
                </div>
            </div>
            <span class="thumbnail-tooltip">اختار صورة</span>                       
        </div>
    </div>



        <% 
            if (!string.IsNullOrEmpty(ival_Content))
            { 
        %>
    <div class="show-details shibtn unvisthum2 sd_btn">شوف الباقي <i class="fal fa-long-arrow-right"></i></div>
        <%
            }
        %>




                    
    <div class="fw-carousel-wrap fsc-holder single_project_carousel">
    <div class="fw-carousel  fs-gallery-wrap fl-wrap full-height lightgallery thumb-contr" data-mousecontrol="true">
    <div class="swiper-container">
    <div class="swiper-wrapper">

        <%= ival_Gallery %>
								
        <div class="swiper-slide hov_zoom swiper-slide-active -_endSpace"></div>																				                                    

    </div>
    </div>
    </div>
    </div>






    <div class="det-overlay act-closedet"></div>
    <div class="fix-pr-det hid-det hid-det-anim">
        <div class="fix-pr-det-dec"></div>
        <div class="fix-pr-det-dec2 color-bg"></div>
        <div class="act-closedet closedet_style"><i class="fal fa-times"></i></div>
        <div class="pr-det-container    fl-wrap full-height hidden-section">

            <div class="initscroll pr-details-wrap zo-no-overflow">


                <%= ival_Banner %>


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


    <div class="thumbnail-container"><div class="thumbnail-wrap"></div></div>
    <div class="hero-scroll-down-notifer">
        <div class="scroll-down-wrap ">
            <div class="mousey">
                <div class="scroller"></div>
            </div>
        </div>
        <i class="far fa-angle-down"></i>
    </div>
    <div class="body-color-bg"></div>

</div>


















</asp:Content>
