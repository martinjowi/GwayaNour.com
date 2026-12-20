<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Content-Full/Default.aspx.cs" Inherits="ContentFull_Default" %>

<%@ Register src="../WUC_navBottom_Article.ascx" tagname="WUC_navBottom_Article" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
    <%-- The back button and the title now live inside the navy hero (Body2), like the new design. --%>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap gn-dp" data-pagetitle='<%= !Basic.isNULL(DR_Article)? DR_Article["Title"] : "" %>'>

    <%-- ===== Hero: navy, rounded top, back button, star, day title ===== --%>
    <div class="gn-dp-hero">
        <% if (!Basic.isNULL(DR_Article) && !Basic.isNULL(DR_Article["Image_ext"])) { %>
        <img src='../../Photos/Articles/<%= DR_Article["ID"] %>/image/_.<%= DR_Article["Image_ext"] %>' alt='' />
        <% } %>

        <a class="gn-back-btn gn-dp-back" href="javascript:history.back()" aria-label="رجوع">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"><path d="M9 18l6-6-6-6"></path></svg>
        </a>

        <svg class="gn-dp-star" viewBox="0 0 100 100" aria-hidden="true"><path d="M50 4l7 36 36 10-36 10-7 36-7-36-36-10 36-10z" fill="currentColor"></path></svg>

        <div class="gn-dp-cap">
            <% if (!Basic.isNULL(DR_Article) && !Basic.isNULL(DR_Article["Description"])) { %>
            <div class="k"><%= DR_Article["Description"] %></div>
            <% } %>
            <h1><%= !Basic.isNULL(DR_Article) ? DR_Article["Title"].ToString() : "المحتوى" %></h1>
        </div>
    </div>

    <%-- ===== Body sheet: content is grouped into cards by the small script below ===== --%>
    <div class="gn-dp-body">

        <div class="gn-article gn-dp-content" id="gnDpContent">
            <%= ival_Content %>
        </div>

        <div class="gn-article-nav gn-dp-nav" id="gnDpNav">
            <uc1:WUC_navBottom_Article ID="WUC_navBottom_Article1" runat="server" />
        </div>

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
            if (/الشاهد|الكتابي/.test(t)) {
                s.classList.add('is-witness');
                var ps = s.querySelectorAll('p,div,span');
                for (var i = 0; i < ps.length; i++) {          // short "متى 1 : 18 - 23" line becomes a chip
                    var x = text(ps[i]);
                    if (x.length < 40 && /\d+\s*:\s*\d+/.test(x) && !ps[i].querySelector('p,div')) { ps[i].classList.add('gn-witness-tag'); break; }
                }
            }
            root.appendChild(s);
        });
        host.classList.add('is-grouped');
    }

    function styleNav() {
        var nav = document.getElementById('gnDpNav');
        if (!nav) return;
        Array.prototype.forEach.call(nav.querySelectorAll('a'), function (a) {
            var t = text(a);
            if (/التالي|التالى|next/i.test(t)) a.classList.add('gn-btn');
            else if (/السابق|previous|prev/i.test(t)) a.classList.add('gn-btn', 'gn-btn-outline');
        });
    }

    function run() { try { groupContent(); buildQuizzes('gn-quiz-cta'); styleNav(); } catch (e) { /* keep the page readable if the markup differs */ } }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', run); else run();
    window.addEventListener('load', styleNav);
})();
</script>

</asp:Content>
