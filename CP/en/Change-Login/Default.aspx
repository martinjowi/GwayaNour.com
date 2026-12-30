<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Change-Login.aspx.cs" Inherits="ChangeLogin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PH_Content_Inner" Runat="Server">

<ul class="breadcrumb">
    <li style="vertical-align:middle;"><a href="<%= ResolveUrl("~/CP/en/Home/") %>"><i class="material-icons">home</i></a></li>
    <li><a ID="lnk_Title_Nav" runat="server">تغيير كلمة المرور</a></li>
</ul>

<asp:Label ID="hdn_ID" runat="server" Visible="false"></asp:Label>

<div class="cp-form-card cp-password-card">
    <p class="cp-form-hint">أدخل اسم المستخدم وكلمة المرور الحالية، ثم اكتب كلمة المرور الجديدة وأكّدها.</p>

    <div id="ui_err_Login_notCorrect" runat="server" visible="false" class="msg-error">بيانات الدخول الحالية غير صحيحة، برجاء التأكد من اسم المستخدم وكلمة المرور والمحاولة مرة أخرى</div>

    <div class="form-group">
        <label class="control-label field-label" for="<%= txt_UserName.ClientID %>">اسم المستخدم الحالي</label>
        <div class="field-input-div">
            <asp:TextBox ID="txt_UserName" runat="server" placeholder="اسم المستخدم الحالي" CssClass="form-control" MaxLength="99999" autocomplete="username"></asp:TextBox>
            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                ErrorMessage="برجاء إدخال اسم المستخدم الحالي" ControlToValidate="txt_UserName" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
        </div>
    </div>

    <div class="form-group">
        <label class="control-label field-label" for="<%= txt_Password.ClientID %>">كلمة المرور الحالية</label>
        <div class="field-input-div">
            <asp:TextBox ID="txt_Password" runat="server" placeholder="كلمة المرور الحالية"
                CssClass="form-control" MaxLength="99999" TextMode="Password" autocomplete="current-password"></asp:TextBox>
            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                ErrorMessage="برجاء إدخال كلمة المرور الحالية" ControlToValidate="txt_Password" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
        </div>
    </div>

    <div class="form-group" runat="server" visible="false">
        <label class="control-label field-label" for="<%= txt_UserName_New.ClientID %>">اسم المستخدم الجديد</label>
        <div class="field-input-div">
            <asp:TextBox ID="txt_UserName_New" runat="server" placeholder="اسم المستخدم الجديد" CssClass="form-control" MaxLength="99999"></asp:TextBox>
            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                ErrorMessage="برجاء إدخال اسم المستخدم الجديد" ControlToValidate="txt_UserName_New" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
            <div class="cp-rfv-wrap"><asp:Label ID="ui_err_UserName_exists" runat="server" Text="اسم المستخدم مستخدم بالفعل" Visible="false" CssClass="cp-rfv"></asp:Label></div>
        </div>
    </div>

    <div class="form-group">
        <label class="control-label field-label" for="<%= txt_Password_New.ClientID %>">كلمة المرور الجديدة</label>
        <div class="field-input-div">
            <asp:TextBox ID="txt_Password_New" runat="server"
                placeholder="كلمة المرور الجديدة" CssClass="form-control" MaxLength="99999"
                TextMode="Password" autocomplete="new-password"></asp:TextBox>
            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                ErrorMessage="برجاء إدخال كلمة المرور الجديدة" ControlToValidate="txt_Password_New" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
        </div>
    </div>

    <div class="form-group">
        <label class="control-label field-label" for="<%= txt_Password_New_Confirm.ClientID %>">تأكيد كلمة المرور الجديدة</label>
        <div class="field-input-div">
            <asp:TextBox ID="txt_Password_New_Confirm" runat="server"
                placeholder="تأكيد كلمة المرور الجديدة" CssClass="form-control"
                MaxLength="99999" TextMode="Password" autocomplete="new-password"></asp:TextBox>
            <div class="cp-rfv-wrap"><asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                ErrorMessage="برجاء تأكيد كلمة المرور الجديدة" ControlToValidate="txt_Password_New_Confirm" Display="Dynamic" CssClass="cp-rfv"></asp:RequiredFieldValidator></div>
            <div class="cp-rfv-wrap"><asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="كلمة المرور الجديدة وتأكيدها غير متطابقتين"
                Display="Dynamic" CssClass="cp-rfv" ControlToCompare="txt_Password_New"
                ControlToValidate="txt_Password_New_Confirm"></asp:CompareValidator></div>
        </div>
    </div>

    <div class="cp-form-actions">
        <asp:LinkButton ID="btn_Save" runat="server" CssClass="btn btn-primary cp-btn-save"
            data-toggle="tooltip" title="حفظ" onclick="btn_Save_Click1"><i class="material-icons">save</i><span>حفظ كلمة المرور</span></asp:LinkButton>
        <a href="<%= ResolveUrl("~/CP/en/Home/") %>" class="btn btn-primary filter-btn-Cancel cp-btn-cancel" title="إلغاء">إلغاء</a>
        <a id="lnk_Back_btn" runat="server" visible="false" title="رجوع" class="btn btn-primary back"><i class="material-icons">reply</i></a>
    </div>
</div>

<asp:Label ID="hdn_Mod_Visa_Expiration_remember" runat="server" Visible="false"></asp:Label>

</asp:Content>
