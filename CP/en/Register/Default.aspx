<%@ Page Language="C#" AutoEventWireup="true" CodeFile="../../Code/Register/Default.aspx.cs" Inherits="CP_Register_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" dir="rtl" lang="ar">
<head id="Head1" runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title>إنشاء حساب جديد | إدارة جويا نور</title>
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
                        <span class="cp-home-hero-badge">حساب مدير جديد</span>
                        <h1 class="cp-home-hero-title">إنشاء حساب جديد</h1>
                        <p class="cp-home-hero-text">أدخل بياناتك لإنشاء حساب مدير جديد في جويا نور</p>
                    </div>

                    <div class="cp-auth-card">

                        <div id="ui_msg_usernameExists" runat="server" visible="false" class="cp-auth-error">
                            <asp:Label ID="lbl_msg_usernameExists" runat="server" Text="اسم المستخدم مستخدم بالفعل، برجاء اختيار اسم مستخدم آخر"></asp:Label>
                        </div>

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Name.ClientID %>">الاسم</label>
                            <asp:TextBox ID="txt_Name" runat="server" placeholder="أدخل الاسم بالكامل" CssClass="form-control cp-auth-input" autocomplete="name"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Name"
                                ErrorMessage="برجاء إدخال الاسم" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Organization_Name.ClientID %>">اسم المؤسسة</label>
                            <asp:TextBox ID="txt_Organization_Name" runat="server" placeholder="أدخل اسم المؤسسة" CssClass="form-control cp-auth-input" autocomplete="organization"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_Organization_Name"
                                ErrorMessage="برجاء إدخال اسم المؤسسة" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Mobile.ClientID %>">رقم الموبايل</label>
                            <asp:TextBox ID="txt_Mobile" runat="server" placeholder="أدخل رقم الموبايل" CssClass="form-control cp-auth-input" inputmode="tel" autocomplete="tel"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_Mobile"
                                ErrorMessage="برجاء إدخال رقم الموبايل" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Email.ClientID %>">البريد الإلكتروني</label>
                            <asp:TextBox ID="txt_Email" runat="server" placeholder="أدخل البريد الإلكتروني" CssClass="form-control cp-auth-input" inputmode="email" autocomplete="email"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_Email"
                                ErrorMessage="برجاء إدخال البريد الإلكتروني" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Admin_UserName.ClientID %>">اسم المستخدم</label>
                            <asp:TextBox ID="txt_Admin_UserName" runat="server" placeholder="اختر اسم مستخدم" CssClass="form-control cp-auth-input" autocomplete="username"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_Admin_UserName"
                                ErrorMessage="برجاء إدخال اسم المستخدم" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <div id="tr_Password" runat="server" class="cp-auth-field">
                            <label class="cp-auth-label" for="<%= txt_Admin_Password.ClientID %>">كلمة المرور</label>
                            <asp:TextBox ID="txt_Admin_Password" runat="server" placeholder="أدخل كلمة المرور" CssClass="form-control cp-auth-input" TextMode="Password" autocomplete="new-password"></asp:TextBox>
                            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_Admin_Password"
                                ErrorMessage="برجاء إدخال كلمة المرور" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
                        </div>

                        <asp:Button ID="btn_Register" runat="server" Text="إنشاء الحساب" CssClass="cp-auth-submit" onclick="Button1_Click" />

                        <div class="gn-auth-alt cp-auth-alt">
                            <span>لديك حساب بالفعل؟</span>
                            <asp:HyperLink ID="lnk_Login" runat="server" NavigateUrl="~/CP/en/Login/" CssClass="cp-auth-link">تسجيل الدخول</asp:HyperLink>
                        </div>

                    </div>
                </div>
            </main>
        </div>
    </form>
</body>
</html>
