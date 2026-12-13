<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/List-Carousel/Default.aspx.cs" Inherits="ListCarousel_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">

<script type='text/javascript' src="../../JS/Specials/List.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">













<div class="content -_Main full-height no-mob-hidden " data-pagetitle='<%= DR_Category["Title"].ToString() %>'>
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
                    
                    <!-- fw-carousel-wrap -->
                    <div class="fw-carousel-wrap fsc-holder single_project_carousel">
                        <!-- fw-carousel  -->
                        <div class="fw-carousel  fs-gallery-wrap fl-wrap full-height lightgallery thumb-contr" data-mousecontrol="true">
                            <div class="swiper-container">
                                <div class="swiper-wrapper">
																											                                    
																		
                                <%= ival_List %>     
								
                                
                                <div class="swiper-slide hov_zoom swiper-slide-active -_endSpace"></div>																			                                    
                                    
								</div>
                            </div>
                        </div>
                        <!-- fw-carousel end -->
                    </div>
                    <!-- project details -->
                    
                    
                    <!-- project details  end-->                   
                    <!--thumbnail-container-->	
                    <div class="thumbnail-container">
                        <div class="thumbnail-wrap">
                        </div>
                    </div>
                    <!--thumbnail-container end-->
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

