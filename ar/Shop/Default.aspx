<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Shop/Default.aspx.cs" Inherits="Shop_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" runat="Server">
    <link href="../../CSS/Specials/Shop.css" rel="stylesheet">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" runat="Server">















    <!-- content-->
    <div class="content -_Main __Prizes__" data-pagetitle="الهدايا">

        <!-- hero-section-dec-->
        <div class="hero-section-dec color-bg">
            <div class="progress-indicator">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="-1 -1 34 34">
                    <circle cx="16" cy="16" r="15.9155" class="progress-bar__background"></circle>
                    <circle cx="16" cy="16" r="15.9155" class="progress-bar__progress 
                                    js-progress-bar"
                        style="stroke-dashoffset: 48.9217px;">
                    </circle>
                </svg>
            </div>
        </div>
        <!-- hero-section-dec end-->
        <!--column-wrap-->
        <div class="column-wrap">
            <!--column-wrap-container -->
            <div class="column-wrap-container fl-wrap">
                <div class="col-wc_dec"></div>
                <section class="scroll_sec" id="sec1">
                    <div class="container">
                        <div class="blog-filters fl-wrap">
                            <div class="blog-search-wrap" style="display:none;">
                                <form action="https://webredox.net/demo/wp/zonar/">
                                    <input name="s" id="se" type="text" class="search" placeholder="بحث.." value="">
                                    <button><i class="fal fa-search"></i></button>
                                    <input type="hidden" name="post_type" value="product">
                                </form>
                            </div>
                            <!-- filter tag   -->
                            <!-- filter category    -->
                            <div class="category-filter blog-btn-filter">
                                <div class="blog-btn">عند مين <i class="fa fa-list-ul" aria-hidden="true"></i></div>
                                <ul>
                                    <li><a class="ajax" href="../Shop/?OrganizationID=N">جوايا نور</a></li>
                                    <%= ui_Organizations %>
                                </ul>
                            </div>
                            <!-- filter category end  -->
                            <div class="woocommerce-notices-wrapper"></div>
                            <div class="shop-btn-filter">
                            </div>
                            <!-- filter tag end  -->

                        </div>
                        <div class="gallery-items big-pad fl-wrap products columns-2" style="position: relative;">

                            <%= 
                                !string.IsNullOrEmpty(ui_List)?
                                    ui_List:
                                    "للأسف مفيش هدايا"
                            %>

                        </div>


                    </div>

                </section>
                <!--section end-->
            </div>
            <!--column-wrap-container end -->
        </div>
        <!--column-wrap end-->
        <!--
        <div class="page-scroll-nav psn_single">
            <div class="pagination">
                <div class="pr-bg pr-bg-white"></div>
                <div class="container">
                    <a class="prevposts-link" href="https://webredox.net/demo/wp/zonar/shop/"><i class="fal fa-long-arrow-left"></i></a><a class="current-page">01.</a><a class="blog-page" href="https://webredox.net/demo/wp/zonar/shop/page/2/">02.</a><a class="blog-page" href="https://webredox.net/demo/wp/zonar/shop/page/3/">03.</a><a class="nextposts-link" href="https://webredox.net/demo/wp/zonar/shop/page/3/"><i class="fal fa-long-arrow-right"></i></a>
                </div>
            </div>
        </div>
        -->
        <div class="to-top-btn to-top"><i class="fal fa-long-arrow-up"></i></div>
    </div>
    <!-- content end-->








</asp:Content>

