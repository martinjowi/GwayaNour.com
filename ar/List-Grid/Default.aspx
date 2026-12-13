<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/List-Grid/Default.aspx.cs" Inherits="ListGrid_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">

<script type='text/javascript' src="../../JS/Specials/List.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">















         <!-- content-->    
                <div class="content -_Main -hasFooter" data-pagetitle='<%= DR_Category["Title"].ToString() %>'>
                    <div class="fixed-bottom-panel fs-fix-bom-panel">
															                        <div class="gallery-filters-wrap">
                            <div class="gallery-filters init_hidden_filter">

                                <%= ival_Categories %>

							</div>
                            <div class="psn_button act-filter"><i class="fal fa-sort"></i> الاقسام </div>
                        </div>
															                    </div>
                    <div class="fs-folio-counter">
                        <div class="folio-counter">
                            <div class="num-album"><span></span></div>
                            <div class="all-album"></div>
                        </div>
                    </div>
                    <div class="body-color-bg"></div>
                    <!-- portfolio start -->
                    <div class="gallery-items min-pad    fl-wrap    " id="port-scroll">
																																										                        <!-- gallery-item-->
                        
                        <%= ival_List %>
                        				
                        						                                                                                    
                    </div>
                    <!-- portfolio end -->                            
                    <div class="hero-scroll-down-notifer">
                        <div class="scroll-down-wrap ">
                            <div class="mousey">
                                <div class="scroller"></div>
                            </div>
                        </div>
                        <i class="far fa-angle-down"></i>
                    </div>
                    <div class="fs-pg-idicator_wrap fixed_fs-pg-i color-bg">
                        <div class="progress-indicator">
                            <svg xmlns="http://www.w3.org/2000/svg"
                                viewBox="-1 -1 44 44">
                                <circle cx="16" cy="16" r="15.9155"
                                    class="progress-bar__background" />
                                <circle cx="16" cy="16" r="15.9155"
                                    class="progress-bar__progress 
                                    js-progress-bar" />
                            </svg>
                        </div>
                    </div>
                </div>
                <!-- content end--> 	
                
                






</asp:Content>

