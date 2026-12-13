<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Home/Default.aspx.cs" Inherits="Home_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>








<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">



<asp:Label ID="config_LinkTxt" runat="server" Visible=false Text="دوس علشان تشوف"></asp:Label>







<div class="content -_Main full-height" data-pagetitle="الحاجات الجديدة">


    <div class="fl-wrap full-height hero-conatiner">
        <div class="hero-wrapper fl-wrap full-height hidden-item">
		    <span class="hc_dec"></span>
			<!-- fs-slider-wrap  -->
            <!-- hero-slider-wrap -->
            <div class="hero-slider-wrap home-half-slider fl-wrap full-height">
                <div class="hero-slider fs-gallery-wrap fl-wrap full-height">
                    <div class="swiper-container">
                        <div class="swiper-wrapper" >					

                            <%= ival_Banner_TXTs %>	
															
                        </div>
                    </div>
                </div>
            </div>
            <!-- hero-slider-wrap  end-->
                            <!-- hero-slider-img-->
                            <div class="hero-slider-img hero-slider-wrap_halftwo hidden-item">
                                <div class="swiper-container">
                                    <div class="swiper-wrapper" >

										<%= ival_Banner_IMGs %>
                                        										                                    
                                    </div>
                                </div>
                                <div class="hero-corner-dec"></div>
                                <div class="hero-corner-dec2"></div>
                            </div>
                            <!-- hero-slider-img  end-->
                            <!-- slider-controls -->
                            <div class="slider-progress-bar">
                                <span>
                                    <svg class="circ" width="50" height="50">
                                        <circle class="circ2" cx="25" cy="25" r="23" stroke="rgba(255,255,255,0.4)" stroke-width="1" fill="none"/>
                                        <circle class="circ1" cx="25" cy="25" r="23" stroke="#fff" stroke-width="2" fill="none"/>
                                    </svg>
                                </span>
                            </div>
                            <div class="clone-counter">
                                <div class="current">01</div>
                            </div>
                            <div class="swiper-counter hs_counter">
                                <div class="current">01</div>
                                <div class="total"></div>
                            </div>
                            <div class="hero-slider_control-wrap">
                                <div class="hsc hsc-prev"><span><i class="fal fa-angle-left"></i></span> </div>
                                <div class="hsc hsc-next"><span><i class="fal fa-angle-right"></i></span></div>
                            </div>
                            <!-- slider-controls end-->
							                            <a href="../Categories/" class="ajax start-btn" ><span> اختار عايز ايه <i class="fal fa-long-arrow-right"></i></span></a>
							<div class="play-pause_slider hsc_pp auto_actslider"><i class="far fa-play"></i></div>
							                        </div>
                        <!-- hero-container end-->
                        <!--
						<div class="hero-decor-numb">
						    <span>0.7143528  </span>
							<span>-74.0059731  </span>
							<a href="https://www.google.com.ua/maps/" target="_blank" class="hero-decor-numb-tooltip">Based In NewYork</a>
						</div>
                        -->
						<div class="hero-slider-wrap_pagination"></div>
                        <div class="hero-scroll-down-notifer">
                            <div class="scroll-down-wrap ">
                                <div class="mousey">
                                    <div class="scroller"></div>
                                </div>
                            </div>
                            <i class="far fa-angle-down"></i>
                        </div>
                    </div>
                </div>




              <div id="ui_Script" runat=server></div>
</asp:Content>

