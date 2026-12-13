<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Content-Full/Default.aspx.cs" Inherits="ContentFull_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">













<form id="form1" runat="server">













<!-- content-->    
<div class="content -_Main" data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>

















                

    <div class="page-scroll-nav psn_single">
        <!--content-nav_holder-->            
        <div class="content-nav_holder">
            <div class="content-nav">
                <uc1:WUC_navBottom_Article ID="WUC_navBottom_Article1" runat="server" />
            </div>
        </div>
        <!--content-nav_holder end -->   
    </div>















                    <!--
                    <div class="fixed-bottom-panel fs-fix-bom-panel">
				    <div class="gallery-filters-wrap">
                    <div class="gallery-filters init_hidden_filter">
				    </div>
                    <div class="psn_button act-filter"><i class="fal fa-sort"></i> الاقسام </div>
                    </div>
				    </div>
                    -->

                    <div class="body-color-bg"></div>
                    <div class="gallery-items min-pad    fl-wrap    " id="port-scroll">
										
















                        <div class="content" data-pagetitle="Fitness Studio Website">







                            <%= ival_Banner  %>
                    



                    <div class="column-wrap">
                        <!--column-wrap-container -->   
                        <div class="column-wrap-container fl-wrap">
                            <div class="col-wc_dec"></div>
                            <div class="clear"></div>
                            <section  class="scroll_sec vc_template -freeCntnt" >



                            

                            <%= ival_Content %>




                            </section>
                        </div>
                        <!--column-wrap-container end -->          
                    </div>
                    <!--column-wrap end-->    
                    <div class="to-top-btn to-top"><i class="fal fa-long-arrow-up"></i></div>
                </div>

















                        				
                        						                                                                                    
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
                
                






    </form>
                
                






</asp:Content>

