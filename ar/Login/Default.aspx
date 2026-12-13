<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Login/Default.aspx.cs" Inherits="Login_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">










<div class="content -_Main full-height" data-pagetitle="سجل دخولك">
                    <div class="fs-hero-wrap">
                        <!--
                        <div class="bg" data-bg="../../CONFIG/_/Login/BG.png"></div>
                        <div class="overlay"></div>
                        -->
                        <div class="error-wrap fl-wrap">
                        <div class="container">
                                
                            <div id="respond" class="comment-respond">
		                    <h3 id="reply-title" class="comment-reply-title">
                            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"><span>سجل دخولك</span></div></div>
                            <div class="section-separator fl-wrap sp2"><span></span></div>                             
                            </h3>
                            
                            <form action="../../Control/User/Login/Default.aspx" method="post" class="add-comment custom-form">
                            
	                        <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl,"retURL") %>'/>
	                        <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : Request.RawUrl %>'/>
	                        <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>'/>
	                        <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>'/>

                            <div class="row">
                            <div class="col-md-12"><input id="author" placeholder="موبيلك*" name="userForm_UserName" type="tel" size="40"></div>
                            <div class="col-md-6" style="display:none;"><input id="email" placeholder="كلمة السر*" name="userForm_Password" type="password" size="40"></div>
                            </div>
                            
                            <% 
                                if (    !string.IsNullOrEmpty(Request.Params["loginStatus"])
                                        && Request.Params["loginStatus"].Trim() == "-1")
                                {
                            %>
                            <p class="comment-notes">
                            <i class="fa fa-exclamation-triangle"></i>
                            <span id="email-notes">المعلومات اللي دخلتها مش صح.</span> دخل البيانات الصح و جرب تاني
                            </p>
                            <% 
                                }
                            %>
                            
                            <div class="row">
                            <div class="col-md-12">
                            <div class="-_centerCntnt">
                            <button class="btn flat-btn color-bg" type=submit><span>سجل الدخول</span></button>
                            &nbsp;
                            <a href='../User-Info/<%= Request.Url.Query %>' class="btn flat-btn xcolor-bg"><span>انضم لينا</span></a>
                            </div>
                            </div>
                            </div>

                                
                            <input ID="txt_OnAt" name="txt_OnAt" type="text" runat="server" Class="_OnAt_" style="direction:ltr; display:none;" />
                            <script>
                                const date = new Date();
                                const formattedDate = date.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: 'numeric', minute: 'numeric' }).replace(/ /g, ' ');
                                $('._OnAt_').val(formattedDate);
                            </script>


                            </form>	
                            </div>

                            <!--
                            <p>
                            If not a member, sign up NOW..
                            <br />
                            <a href="" class="btn ajax color-bg"><span>Back to Home Page </span></a>
                            </p>
                            -->

                            </div>
                        </div>
                        <div class="body-color-bg"></div>
                    </div>
                </div>







    

    





</asp:Content>

