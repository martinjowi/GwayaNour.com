<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Content-Video/Default.aspx.cs" Inherits="ContentVideo_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
    <div class="gn-wrap-tight">
        <div class="gn-sec-head" style="margin-top:14px">
            <a class="gn-back-btn" href="javascript:history.back()" aria-label="رجوع">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"><path d="M9 18l6-6-6-6"></path></svg>
            </a>
            <h2 class="gn-sec-title"><%= !Basic.isNULL(DR_Article) ? DR_Article["Title"].ToString() : "الفيديو" %></h2>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap gn-dpv" data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>

    <%-- ===== Player: rounded, shadow, yellow play button (the play button lives here only) ===== --%>
    <% if (!string.IsNullOrEmpty(ival_Video)) { %>
    <div class="gn-video-wrap gn-dpv-player">
        <%= ival_Video %>
    </div>
    <% } else if (!Basic.isNULL(DR_Article) && !Basic.isNULL(DR_Article["Image_ext"])) { %>
    <div class="gn-dpv-still">
        <img src='../../Photos/Articles/<%= DR_Article["ID"] %>/image/_.<%= DR_Article["Image_ext"] %>' alt='' />
    </div>
    <% } %>

    <% if (!Basic.isNULL(DR_Article) && !Basic.isNULL(DR_Article["Description"])) { %>
    <p class="gn-dpv-desc"><%= DR_Article["Description"] %></p>
    <% } %>

    <% if (!string.IsNullOrEmpty(ival_Gallery)) { %>
    <div class="gn-dpv-gallery">
        <%= ival_Gallery %>
    </div>
    <% } %>

    <%-- ===== Content: grouped into cards by the script below; the exam becomes an icon card ===== --%>
    <% if (!string.IsNullOrEmpty(ival_Content)) { %>
    <div class="gn-article gn-dp-content" id="gnDpContent">
        <%= ival_Content %>
    </div>
    <% } %>

    <%-- ===== Next / previous episode ===== --%>
    <div class="gn-article-nav gn-dp-nav" id="gnDpNav">
        <uc1:WUC_navBottom_Article ID="WUC_navBottom_Article1" runat="server" />
    </div>

</div>

<script>
(function () {
    function text(el) { return (el.textContent || '').replace(/\s+/g, ' ').trim(); }

    // Exam block rendered by __Content.Structure_outerHTML:
    //   .-Quiz > .-_Info > table.-item (icon | label: | value)   +   .-_Info > a.btn ...
    function buildQuizzes(quizClass) {
        var host = document.getElementById('gnDpContent');
        if (!host) return;
        Array.prototype.forEach.call(host.querySelectorAll('.-Quiz'), function (q) {
            if (q.getAttribute('data-gn-done')) return;
            q.setAttribute('data-gn-done', '1');
            var sec = q.closest('.gn-dp-sec');
            if (window.getComputedStyle(q).display === 'none') { if (sec) sec.style.display = 'none'; return; }
            if (sec) sec.classList.add('is-quiz', quizClass);

            Array.prototype.forEach.call(q.querySelectorAll('table.-item'), function (tb) {
                var tds = tb.querySelectorAll('td');
                if (tds.length < 3) return;
                var svg = tds[0].querySelector('svg');
                var row = document.createElement('div');
                row.className = 'gn-dp-row';
                row.innerHTML = '<span class="ico"></span><span class="lbl"></span><span class="val"></span>';
                if (svg) row.querySelector('.ico').appendChild(svg.cloneNode(true));
                row.querySelector('.lbl').textContent = text(tds[1]).replace(/[:：]\s*$/, '');
                row.querySelector('.val').textContent = text(tds[2]);
                tb.parentNode.replaceChild(row, tb);
            });
            Array.prototype.forEach.call(q.querySelectorAll('a.btn'), function (a) {
                a.classList.remove('btn', 'flat-btn', 'color-bg');
                a.classList.add('gn-btn');
                if (a.parentNode) a.parentNode.classList.add('gn-dp-actions');
            });
            Array.prototype.forEach.call(q.querySelectorAll('.-_Info'), function (i) {
                if (i.querySelector('.gn-dp-row')) i.classList.add('gn-dp-info');
            });
        });
    }

    function groupContent() {
        var host = document.getElementById('gnDpContent');
        if (!host || host.getAttribute('data-gn-done')) return;
        host.setAttribute('data-gn-done', '1');

        var root = host;
        while (root.children.length === 1 && /^(DIV|SECTION|ARTICLE)$/.test(root.children[0].tagName) && root.children[0].children.length > 1 && !root.children[0].querySelector(':scope > h1, :scope > h2, :scope > h3, :scope > h4')) {
            root = root.children[0];
        }
        var nodes = Array.prototype.slice.call(root.childNodes).filter(function (n) {
            return n.nodeType === 1 || (n.nodeType === 3 && n.textContent.trim() !== '');
        });
        if (!nodes.some(function (n) { return n.nodeType === 1 && /^H[1-4]$/.test(n.tagName); })) return;   // no headings: stays one card

        var sections = [], cur = null;
        nodes.forEach(function (n) {
            if ((n.nodeType === 1 && /^H[1-4]$/.test(n.tagName)) || !cur) {
                cur = document.createElement('section');
                cur.className = 'gn-dp-sec';
                sections.push(cur);
            }
            cur.appendChild(n);
        });
        while (root.firstChild) root.removeChild(root.firstChild);

        sections.forEach(function (s) {
            var h = s.querySelector('h1,h2,h3,h4'), t = h ? text(h) : '';
            
            root.appendChild(s);
        });
        host.classList.add('is-grouped');
    }

    // the video thumbnail arrives as data-bg only; the legacy theme script may not run in app mode
    function fixBg() {
        Array.prototype.forEach.call(document.querySelectorAll('.gn-dpv [data-bg]'), function (b) {
            var cur = b.style.backgroundImage;
            if (!cur || cur === 'none') {
                var u = b.getAttribute('data-bg');
                if (u) b.style.backgroundImage = 'url("' + u.replace(/"/g, '%22') + '")';
            }
        });
    }

    function styleNav() {
        var nav = document.getElementById('gnDpNav');
        if (!nav) return;
        Array.prototype.forEach.call(nav.querySelectorAll('a'), function (a) {
            var t = text(a);
            if (/التالي|التالى|next/i.test(t)) a.classList.add('gn-dp-next');
            else if (/السابق|previous|prev/i.test(t)) a.classList.add('gn-btn', 'gn-btn-outline');
        });
    }

    function run() { try { fixBg(); groupContent(); buildQuizzes('is-exam'); styleNav(); } catch (e) { /* keep the page readable if the markup differs */ } }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', run); else run();
    window.addEventListener('load', styleNav);
})();
</script>

</asp:Content>
