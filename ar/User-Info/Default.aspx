<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/User-Info/Default.aspx.cs" Inherits="UserInfo_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
<script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
<link rel="stylesheet"
      href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css" />

<script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
<script src="https://cdn.jsdelivr.net/npm/flatpickr/dist/l10n/ar.js"></script></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-profile-hero">
    <span class="gn-profile-avatar <%= !string.IsNullOrEmpty(Convert.ToString(var_Avatar)) ? "has-level-avatar" : "" %>" aria-hidden="true">
        <% if (!string.IsNullOrEmpty(Convert.ToString(var_Avatar))) { %>
        <%= var_Avatar %>
        <% } else { %>
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
        <% } %>
    </span>
    <div class="gn-profile-name">
        <% if (!Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Name"])) { %><%: DR_UserInfo["Name"] %><% } else { %>أهلاً بيك<% } %>
    </div>
</div>

<div class="gn-wrap">

    <%
        if (!Basic.isNULL(DR_UserInfo))
        {
    %>
    <div class="gn-rank-card gn-coins-card">
        <span class="gn-rank-badge" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"></circle><circle cx="12" cy="12" r="6"></circle><path d="M9.5 10.5h.01M14.5 10.5h.01"></path><path d="M9.5 13.6c.7 1 1.6 1.5 2.5 1.5s1.8-.5 2.5-1.5"></path></svg>
        </span>
        <div class="gn-rank-body">
            <div class="gn-rank-label">العملات</div>
            <div class="gn-rank-name gn-coins-value"><%: DR_UserInfo["Coins"] %></div>
        </div>
    </div>

    <div class="gn-rank-card">
        <span class="gn-rank-badge" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M8 21h8M12 17v4"></path><path d="M7 4h10v5a5 5 0 0 1-10 0z"></path><path d="M7 6H4v2a3 3 0 0 0 3 3"></path><path d="M17 6h3v2a3 3 0 0 1-3 3"></path></svg>
        </span>
        <div class="gn-rank-body">
            <div class="gn-rank-label">ترتيبك</div>
            <div class="gn-rank-name"><span dir="ltr">#<%= ui_RankPosition %></span> <span class="gn-rank-total"><%: ui_RankTotal %></span></div>
            <div class="gn-rank-track"><div class="gn-rank-fill" style="width:<%= ui_RankProgress %>%;"></div></div>
            <div class="gn-rank-next"><%: ui_RankNextText %></div>
        </div>
    </div>

    <div class="gn-info-row" style="margin-top:12px;">
        <span class="gn-info-icon is-grey">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="14" rx="3"></rect><path d="M7 9h4"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">كود المستخدم</div>
            <div class="gn-info-code-row">
                <div class="gn-info-value" id="gnUserCode"><%= Basic.f_ID__ForUI(config_User_ID) %></div>
                <button type="button" class="gn-share-btn" id="gnShareUserCode" aria-label="مشاركة كود المستخدم" title="مشاركة كود المستخدم">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="18" cy="5" r="3"></circle><circle cx="6" cy="12" r="3"></circle><circle cx="18" cy="19" r="3"></circle><path d="M8.6 13.5l6.8 4M8.6 10.5l6.8-4"></path></svg>
                </button>
            </div>
        </div>
    </div>

    <div class="gn-info-row">
        <span class="gn-info-icon is-green">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.9v3a2 2 0 0 1-2.2 2 19.8 19.8 0 0 1-8.6-3.1 19.5 19.5 0 0 1-6-6A19.8 19.8 0 0 1 2.1 4.2 2 2 0 0 1 4.1 2h3a2 2 0 0 1 2 1.7c.1 1 .4 2 .7 2.9a2 2 0 0 1-.5 2.1L8 10a16 16 0 0 0 6 6l1.3-1.3a2 2 0 0 1 2.1-.5c.9.3 1.9.6 2.9.7a2 2 0 0 1 1.7 2z"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">الموبيل</div>
            <div class="gn-info-value"><%: DR_UserInfo["Username"] %></div>
        </div>
    </div>

    <div class="gn-info-row">
        <span class="gn-info-icon is-red">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="16" rx="3"></rect><path d="M8 3v4M16 3v4M3 11h18"></path></svg>
        </span>
        <div class="gn-info-body">
            <div class="gn-info-label">عيد الميلاد</div>
            <div class="gn-info-value"><%= Basic.isNULL(DR_UserInfo["Birthdate"]) ? "-" : Basic.f_Date_format_forEntry(DR_UserInfo["Birthdate"]) %></div>
        </div>
    </div>
    <%
        }
    %>

    <%
    if (Basic.isNULL(DR_UserInfo))
    {
    %>
    <div class="gn-role-picker">
        <div class="gn-role-picker-title">اختار نوع الحساب</div>
        <div class="gn-grid gn-role-grid">
            <button type="button" class="gn-role-card" data-gn-panel="gnTeacherPanel" aria-pressed="false">
                <span class="gn-role-icon" aria-hidden="true">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 10v6M2 10l10-5 10 5-10 5z"></path><path d="M6 12v5c3 3 9 3 12 0v-5"></path></svg>
                </span>
                <span class="gn-role-name">معلّم</span>
                <span class="gn-role-desc">متابعة الأطفال من لوحة الإدارة</span>
            </button>
            <button type="button" class="gn-role-card" data-gn-panel="gnKidPanel" aria-pressed="false">
                <span class="gn-role-icon" aria-hidden="true">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="7" r="4"></circle><path d="M6 21v-2a4 4 0 0 1 4-4h4a4 4 0 0 1 4 4v2"></path></svg>
                </span>
                <span class="gn-role-name">طفل</span>
                <span class="gn-role-desc">سجّل بياناتك وانضم لينا</span>
            </button>
        </div>
    </div>

    <div id="gnTeacherPanel" class="gn-role-panel" hidden>
    <div class="gn-card gn-teacher-note">
        <span class="gn-teacher-note-icon" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 10v6M2 10l10-5 10 5-10 5z"></path><path d="M6 12v5c3 3 9 3 12 0v-5"></path></svg>
        </span>
        <div class="gn-teacher-note-body">
            <div class="gn-teacher-note-title">أهلاً بيك مدرس مدارس الأحد 👋</div>
            <p class="gn-teacher-note-text"> تقدر تتابع تقدّم ونتائج الأطفال من لوحة الإدارة.</p>
            <a href='<%= ResolveUrl("~/CP/") %>' class="gn-btn">دخول لوحة الإدارة لمتابعة الأطفال</a>
        </div>
    </div>
    </div>

    <div id="gnKidPanel" class="gn-role-panel" hidden>
    <form action="../../Control/User/Info/Default.aspx" method="post" id="commentform" class="gn-profile-form" >

        <input type="hidden" name="retLogin" value='<%= Basic.f_URL_removeParam(Request.RawUrl,"retURL") %>'/>
        <input type="hidden" name="retURL" value='<%= !string.IsNullOrEmpty(Request.Params["retURL"]) ? Request.Params["retURL"] : Request.RawUrl %>'/>
        <input type="hidden" name="LangSymbol" value='<%= Basic.f_URL_getLangSymbol() %>'/>
        <input type="hidden" name="DeviceID" value='<%= Request.Params["DeviceID"] %>'/>
        <input type="hidden" name="MembershipTypeID" value='<%= DR_MembershipType!=null ? DR_MembershipType["ID"].ToString() : "" %>'/>

        <div class="gn-card  gn-profile-form-card">
            <h2 class="gn-sec-title" style="margin-bottom:16px;">
                <% if (Basic.isNULL(DR_UserInfo)) { %>انضم لينا<% } else { %>بياناتك<% } %>
            </h2>

            <div class="gn-field">
                <label class="gn-label" for="gnName">اسمك</label>
                <input id="gnName" class="gn-input" placeholder="اسمك" name="userForm_Name" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Name"]) ? "value='"+DR_UserInfo["Name"].ToString()+"'" : "" %> />
            </div>

            <div class="gn-field input-group date">
                <label class="gn-label" for="gnBirth">تاريخ ميلادك</label>
                <input id="gnBirth" class="gn-input" placeholder="تاريخ ميلادك" name="userForm_Birthdate" type="text" data-date-format="DD/MM/YYYY" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Birthdate"]) ? "value='"+Basic.f_Date_format_forEntry(DR_UserInfo["Birthdate"])+"'" : "" %> />
            </div>

            <div class="gn-field">
                <label class="gn-label" for="gnGender">النوع</label>
                <select id="gnGender" class="gn-select" name="userForm_Gender">
                    <option value="1" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>ولد</option>
                    <option value="0" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Gender"]) && !Basic.bool_isTrue(DR_UserInfo["Gender"]) ? "selected=selected" : "" %>>بنت</option>
                </select>
            </div>

            <div class="gn-field">
                <label class="gn-label" for="gnAddress">العنوان</label>
                <input id="gnAddress" class="gn-input" placeholder="العنوان" name="userForm_Address" type="text" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Address"]) ? "value='"+DR_UserInfo["Address"].ToString()+"'" : "" %> />
            </div>

            <div class="gn-field">
                <label class="gn-label" for="gnMobile">موبيلك</label>
                <input id="gnMobile" class="gn-input" placeholder="موبيلك" name="userForm_Mobile" type="tel" inputmode="tel" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Username"]) ? "value='"+DR_UserInfo["Username"].ToString()+"'" : "" %> />
            </div>

            <div style="display:none;">
                <input placeholder="كلمة السر" name="userForm_Password" type="password" <%= !Basic.isNULL(DR_UserInfo) && !Basic.isNULL(DR_UserInfo["Password"]) ? "value='"+DR_UserInfo["Password"].ToString()+"'" : "" %> />
            </div>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-2")
                {
            %>
            <div class="gn-alert gn-alert-error">
                <span>⚠️</span>
                <span><b>الموبيل ده متسجل قبل كدة.</b> اكتب رقم موبيل و جرب تاني</span>
            </div>
            <%
                }
            %>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "-1")
                {
            %>
            <div class="gn-alert gn-alert-error">
                <span>⚠️</span>
                <span><b>في بيانات مش صحيحة.</b> راجع البيانات و جرب تاني</span>
            </div>
            <%
                }
            %>

            <%
                if (    !string.IsNullOrEmpty(Request.Params["infoStatus"])
                        && Request.Params["infoStatus"].Trim() == "1")
                {
            %>
            <div class="gn-alert gn-alert-ok">
                <span>✅</span>
                <span><b>تم حفظ البيانات.</b> بنجاح</span>
            </div>
            <%
                }
            %>

            <button class="gn-btn" type="submit">انشاء حساب جديد</button>

            <%
                if (Basic.isNULL(DR_UserInfo))
                {
            %>
            <div class="gn-auth-alt">
                <span>لديك حساب؟</span>
                <a href='../Login/<%= Request.Url.Query %>' class="gn-btn gn-btn-outline gn-btn-sm">سجل الدخول</a>
            </div>
            <%
                }
            %>
        </div>

        <input id="txt_OnAt" name="txt_OnAt" type="text" class="_OnAt_" style="direction:ltr; display:none;" />
        <script>
            (function () {
                var d = new Date();
                var formattedDate = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: 'numeric', minute: 'numeric' }).replace(/ /g, ' ');
                var el = document.querySelector('._OnAt_');
                if (el) { el.value = formattedDate; }
            })();
        </script>

    </form>
    </div>

    <script>
        (function () {
            var cards = document.querySelectorAll('.gn-role-card');
            var panels = document.querySelectorAll('.gn-role-panel');

            function showPanel(panelId) {
                cards.forEach(function (card) {
                    var isActive = card.getAttribute('data-gn-panel') === panelId;
                    card.classList.toggle('is-active', isActive);
                    card.setAttribute('aria-pressed', isActive ? 'true' : 'false');
                });
                panels.forEach(function (panel) {
                    panel.hidden = panel.id !== panelId;
                });
            }

            cards.forEach(function (card) {
                card.addEventListener('click', function () {
                    var panelId = card.getAttribute('data-gn-panel');
                    showPanel(panelId);
                    var panel = document.getElementById(panelId);
                    if (panel) {
                        panel.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                    }
                });
            });

            // Keep the kid form visible if the sign-up came back with an error/status.
            if (<%= !string.IsNullOrEmpty(Request.Params["infoStatus"]) ? "true" : "false" %>) {
                showPanel('gnKidPanel');
            }
        })();
    </script>
    <%
        }
    %>
    <%
        if (!Basic.isNULL(DR_UserInfo))
        {
    %>
    <div style="margin-top:16px;">
        <a class="gn-btn" href='../../Control/User/Logout/Default.aspx?isSync=-1&amp;retURL=<%= Server.UrlEncode(Request.RawUrl) %>'>
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path><path d="M16 17l5-5-5-5"></path><path d="M21 12H9"></path></svg>
            تسجيل خروج
        </a>
    </div>
    <%
        }
    %>

</div>

<script language=javascript>

    function f_adjustDatePopUp() {
        $(".dwcc table").css("direction", "rtl");
    }

    document.addEventListener('DOMContentLoaded', function () {
        flatpickr("#gnBirth", {
            locale: "ar",
            dateFormat: "Y-m-d",
            allowInput: true,
            disableMobile: true,
            maxDate: "today"
        });

        var shareBtn = document.getElementById('gnShareUserCode');
        var codeEl = document.getElementById('gnUserCode');
        if (!shareBtn || !codeEl) return;

        function showShareToast(msg) {
            var toast = document.getElementById('gnShareToast');
            if (!toast) {
                toast = document.createElement('div');
                toast.id = 'gnShareToast';
                toast.className = 'gn-toast is-hidden';
                toast.innerHTML = '<span class="gn-toast-dot">✓</span><span></span>';
                document.body.appendChild(toast);
            }
            toast.querySelector('span:last-child').textContent = msg;
            toast.classList.remove('is-hidden');
            if (toast._timer) clearTimeout(toast._timer);
            toast._timer = setTimeout(function () { toast.classList.add('is-hidden'); }, 2500);
        }

        function copyUserCode(text) {
            if (navigator.clipboard && navigator.clipboard.writeText) {
                return navigator.clipboard.writeText(text);
            }
            return new Promise(function (resolve, reject) {
                var ta = document.createElement('textarea');
                ta.value = text;
                ta.style.position = 'fixed';
                ta.style.opacity = '0';
                document.body.appendChild(ta);
                ta.select();
                var ok = document.execCommand('copy');
                document.body.removeChild(ta);
                if (ok) resolve(); else reject();
            });
        }

        shareBtn.addEventListener('click', function () {
            var code = codeEl.textContent.trim();
            if (!code) return;

            if (navigator.share) {
                navigator.share({ title: 'Gwaya Nour', text: code })
                    .catch(function (err) {
                        if (err && err.name === 'AbortError') return;
                        copyUserCode(code)
                            .then(function () { showShareToast('تم نسخ كود المستخدم'); })
                            .catch(function () {});
                    });
            } else {
                copyUserCode(code)
                    .then(function () { showShareToast('تم نسخ كود المستخدم'); })
                    .catch(function () { showShareToast('تعذّر النسخ، انسخ الكود يدوياً'); });
            }
        });
    });

</script>

</asp:Content>
