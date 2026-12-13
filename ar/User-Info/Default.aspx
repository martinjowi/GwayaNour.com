<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/User-Info/Default.aspx.cs" Inherits="UserInfo_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">
<script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
<link href="../../CSS/mobiscroll.custom-2.6.2.min.css" type="text/css" rel="stylesheet" media="all"/>
<script src="../../JS/mobiscroll.custom-2.6.2.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">










<div class="content -_Main full-height" data-pagetitle="بياناتك">
    <div class="fs-hero-wrap">
        <!--
        <div class="bg" data-bg="../../CONFIG/_/Login/BG.png"></div>
        <div class="overlay"></div>
        -->
        <div class="error-wrap fl-wrap">
        <div class="container">
                                
            <div id="respond" class="comment-respond">
		    <h3 id="reply-title" class="comment-reply-title">
            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"><span>بياناتك</span></div></div>
            <div class="section-separator fl-wrap sp2"><span></span></div>
            </h3>
                            
            <form action="../../Control/User/Info/Default.aspx" method="post" id="commentform" class="add-comment custom-form">
                                                        
	        <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl,"retURL") %>'/>
	        <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : Request.RawUrl %>'/>
	        <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>'/>
	        <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>'/>
	        <input type="hidden" name="MembershipTypeID" value='<%= DR_MembershipType!=null ? DR_MembershipType["ID"].ToString() : "" %>'/>
                            
            <div class="row">
            <div class="col-md-6"><input placeholder="اسمك" name="userForm_Name" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Name"]) ? "value='"+DR_UserInfo["Name"].ToString()+"'" : "" %>></div>
            <div class="col-md-6 input-group date"><input placeholder="تاريخ ميلادك" name="userForm_Birthdate" type="text" data-date-format="DD/MM/YYYY" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Birthdate"]) ? "value='"+Basic.f_Date_format_forEntry(DR_UserInfo["Birthdate"])+"'" : "" %>></div>
            <div class="col-md-6">
                <select name="userForm_Gender">
                <option value="1" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && !Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>ولد</option>
                <option value="0" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && !Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>بنت</option>
                </select>
            </div>
            <div class="col-md-6"><input placeholder="العنوان" name="userForm_Address" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Address"]) ? "value='"+DR_UserInfo["Address"].ToString()+"'" : "" %>></div>
            <div class="col-md-12"><input placeholder="موبيلك" name="userForm_Mobile" type="tel" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Username"]) ? "value='"+DR_UserInfo["Username"].ToString()+"'" : "" %>></div>
            <div class="col-md-6" style="display:none;"><input placeholder="كلمة السر" name="userForm_Password" type="password" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Password"]) ? "value='"+DR_UserInfo["Password"].ToString()+"'" : "" %>></div>
            </div>
                            





                            
            <% 
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-2")
                {
            %>
            <p class="comment-notes">
            <i class="fa fa-exclamation-triangle"></i>
            <span id="email-notes">الموبيل ده متسجل قبل كدة.</span> اكتب رقم موبيل و جرب تاني
            </p>
            <% 
                }
            %>
                            
            <% 
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-1")
                {
            %>
            <p class="comment-notes">
            <i class="fa fa-exclamation-triangle"></i>
            <span id="Span2">في بيانات مش صحيحة.</span> راجع البيانات و جرب تاني
            </p>
            <% 
                }
            %>

                            
            <% 
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "1")
                {
            %>
            <p class="comment-notes">
            <i class="fa fa-check"></i>
            <span id="Span1">تم حفظ البيانات.</span> بنجاح
            </p>
            <% 
                }
            %>






            
            <div class="row">
            <div class="col-md-12">
            <div class="-_centerCntnt">
            <button class="btn flat-btn color-bg" type=submit><span>احفظ بياناتي</span></button>
            <% 
                if (Basic.isNULL(DR_UserInfo))
                {
            %>
            &nbsp;
            <a href='../Login/<%= Request.Url.Query %>' class="btn flat-btn xcolor-bg"><span>سجل الدخول</span></a>
            <% 
                }
            %>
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



































<script language=javascript>

    function f_adjustDatePopUp() {
        $(".dwcc table").css("direction", "rtl");
        //$(".dwcc .dwsc:first-child table").css("direction", "ltr");
    }


    $(function () {

        $('.input-group.date input').mobiscroll().date();
        $('.input-group.time input').mobiscroll().time();
        $('.input-group.datetime input').mobiscroll().datetime();
        
        //-------------

        $(".input-group.time input").on("blur", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("click", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("focus", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("keyup", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("mousedown", function () {
            f_adjustDatePopUp();
        });
        $(".input-group.time input").on("select", function () {
            f_adjustDatePopUp();
        });

        //-------------
        /*
        $(".input-group.date input").on("blur", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.date input").on("click", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.date input").on("focus", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.date input").on("keyup", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.date input").on("mousedown", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.date input").on("select", function () {
        f_adjustDatePopUp();
        });

        //-------------

        $(".input-group.datetime input").on("blur", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.datetime input").on("click", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.datetime input").on("focus", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.datetime input").on("keyup", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.datetime input").on("mousedown", function () {
        f_adjustDatePopUp();
        });
        $(".input-group.datetime input").on("select", function () {
        f_adjustDatePopUp();
        });

        */
    }) 
    
</script>






</asp:Content>

