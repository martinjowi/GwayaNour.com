<%@ Page Language="C#" AutoEventWireup="true" CodeFile="../../Code/Register/Default.aspx.cs" Inherits="CP_Register_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <meta charset="UTF-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1">
<link href="../../../CONFIG/_/icon/_.png" rel="icon"/>
<title>Administration</title>
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<script type="text/javascript">    window.NREUM || (NREUM = {}), __nr_require = function (e, n, t) { function r(t) { if (!n[t]) { var o = n[t] = { exports: {} }; e[t][0].call(o.exports, function (n) { var o = e[t][1][n]; return r(o || n) }, o, o.exports) } return n[t].exports } if ("function" == typeof __nr_require) return __nr_require; for (var o = 0; o < t.length; o++) r(t[o]); return r } ({ QJf3ax: [function (e, n) { function t(e) { function n(n, t, a) { e && e(n, t, a), a || (a = {}); for (var u = c(n), f = u.length, s = i(a, o, r), p = 0; f > p; p++) u[p].apply(s, t); return s } function a(e, n) { f[e] = c(e).concat(n) } function c(e) { return f[e] || [] } function u() { return t(n) } var f = {}; return { on: a, emit: n, create: u, listeners: c, _events: f} } function r() { return {} } var o = "nr@context", i = e("gos"); n.exports = t() }, { gos: "7eSDFh"}], ee: [function (e, n) { n.exports = e("QJf3ax") }, {}], 3: [function (e, n) { function t(e) { return function () { r(e, [(new Date).getTime()].concat(i(arguments))) } } var r = e("handle"), o = e(1), i = e(2); "undefined" == typeof window.newrelic && (newrelic = window.NREUM); var a = ["setPageViewName", "addPageAction", "setCustomAttribute", "finished", "addToTrace", "inlineHit", "noticeError"]; o(a, function (e, n) { window.NREUM[n] = t("api-" + n) }), n.exports = window.NREUM }, { 1: 12, 2: 13, handle: "D5DuLP"}], gos: [function (e, n) { n.exports = e("7eSDFh") }, {}], "7eSDFh": [function (e, n) { function t(e, n, t) { if (r.call(e, n)) return e[n]; var o = t(); if (Object.defineProperty && Object.keys) try { return Object.defineProperty(e, n, { value: o, writable: !0, enumerable: !1 }), o } catch (i) { } return e[n] = o, o } var r = Object.prototype.hasOwnProperty; n.exports = t }, {}], D5DuLP: [function (e, n) { function t(e, n, t) { return r.listeners(e).length ? r.emit(e, n, t) : void (r.q && (r.q[e] || (r.q[e] = []), r.q[e].push(n))) } var r = e("ee").create(); n.exports = t, t.ee = r, r.q = {} }, { ee: "QJf3ax"}], handle: [function (e, n) { n.exports = e("D5DuLP") }, {}], XL7HBI: [function (e, n) { function t(e) { var n = typeof e; return !e || "object" !== n && "function" !== n ? -1 : e === window ? 0 : i(e, o, function () { return r++ }) } var r = 1, o = "nr@id", i = e("gos"); n.exports = t }, { gos: "7eSDFh"}], id: [function (e, n) { n.exports = e("XL7HBI") }, {}], G9z0Bl: [function (e, n) { function t() { var e = d.info = NREUM.info, n = f.getElementsByTagName("script")[0]; if (e && e.licenseKey && e.applicationID && n) { c(p, function (n, t) { n in e || (e[n] = t) }); var t = "https" === s.split(":")[0] || e.sslForHttp; d.proto = t ? "https://" : "http://", a("mark", ["onload", i()]); var r = f.createElement("script"); r.src = d.proto + e.agent, n.parentNode.insertBefore(r, n) } } function r() { "complete" === f.readyState && o() } function o() { a("mark", ["domContent", i()]) } function i() { return (new Date).getTime() } var a = e("handle"), c = e(1), u = window, f = u.document; e(2); var s = ("" + location).split("?")[0], p = { beacon: "bam.nr-data.net", errorBeacon: "bam.nr-data.net", agent: "js-agent.newrelic.com/nr-768.min.js" }, d = n.exports = { offset: i(), origin: s, features: {} }; f.addEventListener ? (f.addEventListener("DOMContentLoaded", o, !1), u.addEventListener("load", t, !1)) : (f.attachEvent("onreadystatechange", r), u.attachEvent("onload", t)), a("mark", ["firstbyte", i()]) }, { 1: 12, 2: 3, handle: "D5DuLP"}], loader: [function (e, n) { n.exports = e("G9z0Bl") }, {}], 12: [function (e, n) { function t(e, n) { var t = [], o = "", i = 0; for (o in e) r.call(e, o) && (t[i] = n(o, e[o]), i += 1); return t } var r = Object.prototype.hasOwnProperty; n.exports = t }, {}], 13: [function (e, n) { function t(e, n, t) { n || (n = 0), "undefined" == typeof t && (t = e ? e.length : 0); for (var r = -1, o = t - n || 0, i = Array(0 > o ? 0 : o); ++r < o; ) i[r] = e[n + r]; return i } n.exports = t }, {}] }, {}, ["G9z0Bl"]);</script>
<script src="../../JS/jquery-2.1.1.min.js" type="text/javascript"></script>
<link href="../../CSS/bootstrap.min.css" rel="stylesheet" media="screen"/>
<script src="../../JS/bootstrap.min.js" type="text/javascript"></script>
<script src="../../JS/moment.js" type="text/javascript"></script>
<script src="../../JS/bootstrap-datetimepicker.min.js" type="text/javascript"></script>
<link href='../../CSS/sideBar_style.css?ver=3.4.1' rel='stylesheet' type='text/css' media='all' />
<link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet">
<link href="../../CSS/bootstrap-datetimepicker.min.css" rel="stylesheet">
<link href="../../CSS/owl.carousel.css" rel="stylesheet">
<link href="../../CSS/magnificent.css" rel="stylesheet">
<link href="../../CSS/jquery.bxslider.css" rel="stylesheet">
<link href="../../CSS/photoswipe.css" rel="stylesheet">
<link href="../../CSS/jquery.fancybox.css" rel="stylesheet">
<link href="../../CSS/material-design.css" rel="stylesheet">
<link href="../../CSS/material-icons.css" rel="stylesheet">
<link href="../../CSS/tm_category_menu.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../CSS/tm_newsletter.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../CSS/camera.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../CSS/owl.carousel.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../CSS/owl.transitions.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../CSS/tm_newsletter-popup.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../CSS/extra.css" type="text/css" rel="stylesheet" media="screen"/>
<link href="../../font-awesome/css/font-awesome.css" rel="stylesheet">
<script src="../../JS/common.js" type="text/javascript"></script>
<script src="../../JS/owl.carousel.min.js" type="text/javascript"></script>
 
<script src="../../JS/camera.js" type="text/javascript"></script>
<script src="../../JS/bootstrap-tabcollapse.js" type="text/javascript"></script>
<script src="../../JS/device.min.js" type="text/javascript"></script>
<!--[if lt IE 9]>
    <div style='clear:both;height:59px;padding:0 15px 0 15px;position:relative;z-index:10000;text-align:center;'>
        <a href="http://www.microsoft.com/windows/internet-explorer/default.aspx?ocid=ie6_countdown_bannercode"><img
            src="http://storage.ie6countdown.com/assets/100/images/banners/warning_bar_0000_us.jpg" border="0"
            height="42" width="820"
            alt="You are using an outdated browser. For a faster, safer browsing experience, upgrade for free today."/>
        </a>
    </div><![endif]-->
<link href="../../CSS/stylesheet.css" rel="stylesheet">
</head>
<body class="common-home" leftmargin="0" topmargin="0" marginwidth="0" marginheight="0">
    <form id="form2" runat="server">
    



    <div id="page">
<header>
<div class="container">
<div class="row">

<div class="col-sm-3">
<div id="logo" class="logo">
<a><img src="../../../CONFIG/en/Logo-Admin/_.png" title="Car Tuning Store" alt="Car Tuning Store" class="img-responsive"/></a>
</div>
</div>

<div class="col-sm-9">


<div id="Div1" class="top-links" style="text-align:left;" runat=server visible=false>
<a href="" dir=rtl><i class="material-icons-vpn_key"></i>Login </a>
<a href="" title="My Account" dir=rtl><i class="material-icons-person"></i>My Account</a>
</div>
<div class="clearfix"></div>

</div>

</div>

</div>
</header>
<div class="header_modules"> <div id="tm-newsletter-popup" class="newsletter-popup-wrap">
<div class="newsletter-popup">
<div class="box-content">
<h2>Newsletter</h2>
<p>Subscribe to the Car tuning mailing list to receive updates on
new arrivals, special offers and other discount information.</p>
<form method="post" enctype="multipart/form-data" id="tm-newsletter-popup-form">
<div class="tm-login-form">
<label class="control-label" for="input-email"></label>
<input type="text" name="tm_newsletter_popup_email" value="" placeholder="Enter your e-mail" id="input-tm-newsletter-popup-email" class="form-control"/>
<button type="submit" id="tm-newsletter-popup-button" class="newsletter-popup-btn">Subscribe</button>
<span id="tm-newsletter-popup_error" class="newsletter-error"></span>
<span id="tm-newsletter-popup_success" class="newsletter-success"></span>
</div>
</form>
</div>
<a href="#" id="newsletter-popup-close-btn" class="newsletter-popup-close-btn material-icons-clear"></a>
<a href='#' id="newsletter-popup-dont-show" class="newsletter-popup-dont-show">
Don't show this message again </a>
</div>
</div>
</div>
<div id="container">
<div class="container">
<div class="row">


































































    
<div id="content" class="col-sm-12">
        

        <table id="tbl_LoginControl" runat=server visible=true align=center dir=rtl border=0 cellpadding=0 cellspacing=0 style="width:100%;">
    <tr>
        <td align=center style="padding-bottom: 50px; padding-top: 50px; text-align:center;">
            <table align=center dir=rtl border=0 cellpadding=10 cellspacing=0 style="width:100%; text-align:center;">
                <tr>
                    <td style="width:100%;">
                        <asp:TextBox ID="txt_Name" runat="server" placeholder="Name"  CssClass="form-control" style="max-width:500px; width:80%; text-align:center; display:inline-block;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Name"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100%;">
                        <asp:TextBox ID="txt_Organization_Name" runat="server" placeholder="Organization Name"  CssClass="form-control" style="max-width:500px; width:80%; text-align:center;  display:inline-block;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_Organization_Name"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100%;">
                        <asp:TextBox ID="txt_Mobile" runat="server" placeholder="Mobile"  CssClass="form-control" style="max-width:500px; width:80%; text-align:center;  display:inline-block;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_Mobile"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100%;">
                        <asp:TextBox ID="txt_Email" runat="server" placeholder="Email"  CssClass="form-control" style="max-width:500px; width:80%; text-align:center;  display:inline-block;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_Email"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100%;">
                        <asp:TextBox ID="txt_Admin_UserName" runat="server" placeholder="User Name"  CssClass="form-control" style="max-width:500px; width:80%; text-align:center;  display:inline-block;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_Admin_UserName"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr id="ui_msg_usernameExists" runat=server visible=false>
                    <td style="padding-bottom: 2px; padding-top: 2px; text-align:center">
                        <asp:Label ID="lbl_msg_usernameExists" runat="server" ForeColor="Red" Text="username is used before"></asp:Label></td>
                </tr>
                <tr id="tr_Password" runat=server>
                    <td>
                        <asp:TextBox ID="txt_Admin_Password" runat="server" placeholder="Password" CssClass="form-control" style="max-width:500px; text-align:center;  display:inline-block;" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_Admin_Password"
                            ErrorMessage="*" Display=Static></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="padding-bottom: 2px; padding-top: 2px; text-align:center"></td>
                </tr>
                <tr>
                    <td style="text-align:center">
                            <asp:Button ID="btn_Register" runat="server" Text="Register" CssClass="btn btn-primary" 
                                onclick="Button1_Click" />
                    </td>
                </tr>
                <tr>
                    <td style="text-align:center">
                        <asp:HyperLink ID="lnk_Login" runat="server" NavigateUrl="../Login/">Login</asp:HyperLink>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>


</div>

















  

















		</div>
</div>
</div>

<footer>
	<div class="copyright">
		<div class="container" style="text-align:center;">
			
		</div>
	</div>
</footer>
<script src="../../JS/livesearch.js" type="text/javascript"></script>
<script src="../../JS/script.js" type="text/javascript"></script>
<script src="../../JS/jquery.easing.1.3.js" type="text/javascript"></script>
<script src="../../JS/jquery.ui.totop.js" type="text/javascript"></script>
<script src="../../JS/jquery.rd-navbar.min.js" type="text/javascript"></script>
<script src="../../JS/jquery.unveil.js" type="text/javascript"></script>
<script src="../../JS/jquery.fancybox.js" type="text/javascript"></script>
<script src="../../JS/superfish.js" type="text/javascript"></script>
<script src="../../JS/jquery.selectbox-0.2.js" type="text/javascript"></script>


<div class="ajax-overlay"></div>

<script type="text/javascript">    window.NREUM || (NREUM = {}); NREUM.info = { "beacon": "bam.nr-data.net", "licenseKey": "72d7dcce33", "applicationID": "1388850", "transactionName": "ZV1TZ0FTVkFVWkwKXlwXZEFaHVdCUVdbAkNGZwQGBAAAHV1XXAZJHEhZQw==", "queueTime": 0, "applicationTime": 896, "atts": "SRpQEQlJRU8=", "errorBeacon": "bam.nr-data.net", "agent": "js-agent.newrelic.com\/nr-768.min.js" }</script><script type="text/javascript">
/* <![CDATA[ */
(function(){try{var s,a,i,j,r,c,l=document.getElementsByTagName("a"),t=document.createElement("textarea");for(i=0;l.length-i;i++){try{a=l[i].getAttribute("href");if(a&&a.indexOf("/cdn-cgi/l/email-protection") > -1  && (a.length > 28)){s='';j=27+ 1 + a.indexOf("/cdn-cgi/l/email-protection");if (a.length > j) {r=parseInt(a.substr(j,2),16);for(j+=2;a.length>j&&a.substr(j,1)!='X';j+=2){c=parseInt(a.substr(j,2),16)^r;s+=String.fromCharCode(c);}j+=1;s+=a.substr(j,a.length-j);}t.innerHTML=s.replace(/</g,"&lt;").replace(/>/g,"&gt;");l[i].setAttribute("href","mailto:"+t.value);}}catch(e){}}}catch(e){}})();
/* ]]> */
</script>

<script type="text/javascript">
    jQuery(document).ready(function () {
        var theiaStickySidebarOptions = { "sidebarSelector": "#column-left", "containerSelector": "", "additionalMarginTop": 0, "additionalMarginBottom": 0, "updateSidebarHeight": false };
        initTheiaStickySidebar(theiaStickySidebarOptions);
    });
    jQuery(document).ready(function () {
        var theiaStickySidebarOptions = { "sidebarSelector": "#sticky_Content", "containerSelector": "", "additionalMarginTop": 0, "additionalMarginBottom": 0, "updateSidebarHeight": false };
        initTheiaStickySidebar(theiaStickySidebarOptions);
    });
</script>
<script type='text/javascript' src='../../JS/sidebar.js?ver=1.0.0'></script>
</div>





    
         
    </form>
</body>
</html>
















