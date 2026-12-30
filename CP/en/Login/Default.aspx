<%@ Page Language="C#" AutoEventWireup="true" CodeFile="../../Code/Login/Default.aspx.cs" Inherits="CP_Login_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" dir="rtl" lang="ar">
<head id="Head1" runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title>تسجيل الدخول | إدارة جويا نور</title>
    <link href="<%= ResolveUrl("~/CONFIG/_/icon/_.png") %>" rel="icon" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Baloo+Bhaijaan+2:wght@400;600;700;800&family=Tajawal:wght@400;500;700;800&display=swap" type="text/css" media="all" />
    <link href="<%= ResolveUrl("~/CSS/GN-App.css") %>?ver=1.5" rel="stylesheet" type="text/css" media="all" />
    <link href="<%= ResolveUrl("~/CSS/CP-App.css") %>?ver=1.5" rel="stylesheet" type="text/css" media="all" />
</head>
<body class="gn-app-mode cp-app-mode cp-arabic cp-auth-body">
    <form id="form2" runat="server">
        <div class="gn-app cp-app cp-arabic cp-auth-shell">

            <header class="gn-appbar cp-appbar cp-auth-appbar">
                <a class="gn-brand" href="<%= ResolveUrl("~/CP/en/Login/") %>" aria-label="إدارة جويا نور">
                    <img src="<%= ResolveUrl("~/CONFIG/" + config_Lang_Symb + "/Logo-Admin/_.png") %>" alt="جوايا نور" />
                </a>
                <span class="cp-auth-appbar-pill">إدارة جويا نور</span>
            </header>

            <main class="gn-screen cp-screen cp-auth-screen">
                <div class="cp-auth-wrap">

                    <div class="cp-home-hero cp-auth-hero">
                        <span class="cp-home-hero-badge">لوحة تحكم المدير</span>
                        <h1 class="cp-home-hero-title">تسجيل الدخول</h1>
                        <p class="cp-home-hero-text">أدخل بيانات حسابك للمتابعة إلى لوحة التحكم</p>
                    </div>

                    <div class="cp-auth-card">

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Admin_UserName.ClientID %>">اسم المستخدم</label>
                            <asp:TextBox ID="txt_Admin_UserName" runat="server" placeholder="أدخل اسم المستخدم" CssClass="form-control cp-auth-input" autocomplete="username"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_Admin_UserName"
                                ErrorMessage="برجاء إدخال اسم المستخدم" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div id="tr_Password" runat="server" class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Admin_Password.ClientID %>">كلمة المرور</label>
                            <asp:TextBox ID="txt_Admin_Password" runat="server" placeholder="أدخل كلمة المرور" CssClass="form-control cp-auth-input" TextMode="Password" autocomplete="current-password"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_Admin_Password"
                                ErrorMessage="برجاء إدخال كلمة المرور" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <asp:Label ID="lbl_msg_LoginFailed" runat="server" CssClass="cp-auth-error" Text="بيانات تسجيل الدخول غير صحيحة، برجاء التأكد من اسم المستخدم وكلمة المرور" Visible="False"></asp:Label>

                        <asp:Button ID="btn_Login" runat="server" Text="تسجيل الدخول" CssClass="cp-auth-submit" onclick="Button1_Click" />

                        <div class="gn-auth-alt cp-auth-alt">
                            <span>ليس لديك حساب؟</span>
                            <asp:HyperLink ID="lnk_Register" runat="server" NavigateUrl="~/CP/en/Register/" CssClass="cp-auth-link">إنشاء حساب جديد</asp:HyperLink>
                        </div>

                    </div>
                </div>
            </main>

            <input ID="txt_OnAt" name="txt_OnAt" type="text" runat="server" Class="_OnAt_" style="direction:ltr; display:none;" />
            <script type="text/javascript">
                (function () {
                    var date = new Date();
                    var formattedDate = date.toLocaleDateString('en-GB', { day: '2-digit', month: 'long', year: 'numeric', hour: 'numeric', minute: 'numeric' });
                    var el = document.querySelector('._OnAt_');
                    if (el) { el.value = formattedDate; }
                })();
            </script>
        </div>
    </form>
</body>
</html>
