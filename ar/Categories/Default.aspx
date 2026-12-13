<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Categories/Default.aspx.cs" Inherits="Categories_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">




<asp:Label ID="config_LinkTxt" runat="server" Visible=false Text="دوس علشان تشوف"></asp:Label>










<div class="content -_Main full-height _Categories_" data-pagetitle="اختار عايز ايه">
                    <!-- fw-carousel-wrap -->
                    <div class="hero-carousel-wrap  full-height   fl-wrap">
                        <!-- fw-carousel  -->
                        <div class="hero-carousel   fl-wrap full-height lightgallery">
                            <div class="swiper-container">
                                <div class="swiper-wrapper">
																																																															                                    <!-- swiper-slide-->
                                    





                                    <%= ival_Banner %>




                                    									                                
                                </div>
                            </div>
                        </div>
                        <!-- fw-carousel end -->
                        <div class="fs-slider-controls-wrap fscw2">
                            <div class="fs-slider-wrap_pagination-wrap">
                                <div class="fs-slider-wrap_pagination"></div>
                            </div>
                        </div>
                        <div class="ss-slider-cont ss-slider-cont-prev"><i class="fal fa-angle-left"></i></div>
                        <div class="ss-slider-cont ss-slider-cont-next"><i class="fal fa-angle-right"></i></div>
                    </div>
                    <!-- fw-carousel-wrap end -->
                    <div class="hsc_counter-wrap">
                        <div class="hsc_counter"><span></span></div>
                        <div class="hsc_total"></div>
                    </div>
                    <div class="fs-pg-idicator_wrap color-bg">
                        <div class="slider-progress-bar">
                            <span>
                                <svg class="circ" width="50" height="50"  >
                                    <circle class="circ2" cx="20" cy="20" r="18" stroke="rgba(255,255,255,0.4)" stroke-width="1" fill="none"/>
                                    <circle class="circ1" cx="20" cy="20" r="18" stroke="#fff" stroke-width="2" fill="none"/>
                                </svg>
                            </span>
                        </div>
                    </div>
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

