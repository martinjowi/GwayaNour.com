<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Categories/Default.aspx.cs" Inherits="Categories_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap gn-cats-page" data-pagetitle="الأقسام">

    <div class="gn-sec-head gn-cats-head">
        <div>
            <h2 class="gn-sec-title">الأقسام</h2>
            <p class="gn-cats-sub">اختار قسمك المفضّل وابدأ المغامرة!</p>
        </div>
        <span class="gn-cats-count" id="gnCatsCount" aria-live="polite"></span>
    </div>

    <div class="gn-cats-shell">
        <div class="gn-cats-scroll" id="gnCatsScroll" tabindex="0" aria-label="قائمة الأقسام">
            <div class="gn-grid gn-cats-grid" id="gnCatsGrid">
                <%= ival_Banner %>
            </div>
        </div>

        <div class="gn-cats-controls" aria-label="التمرير بين الأقسام">
            <button type="button" class="gn-cat-scroll-btn up" data-cat-scroll="up" aria-label="أعلى الأقسام" disabled>
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="18 15 12 9 6 15"/></svg>
            </button>
            <span class="gn-cats-progress" aria-hidden="true"><i id="gnCatsProgress"></i></span>
            <button type="button" class="gn-cat-scroll-btn down" data-cat-scroll="down" aria-label="أسفل الأقسام">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="6 9 12 15 18 9"/></svg>
            </button>
        </div>
    </div>

    <script>
    (function () {
        var scroll = document.getElementById('gnCatsScroll');
        var grid = document.getElementById('gnCatsGrid');
        if (!scroll || !grid) return;

        var countEl = document.getElementById('gnCatsCount');
        var progressBar = document.getElementById('gnCatsProgress');
        var upBtn = document.querySelector('[data-cat-scroll="up"]');
        var downBtn = document.querySelector('[data-cat-scroll="down"]');
        var cards = function () { return grid.querySelectorAll('.gn-hub-card'); };
        var ticking = false;

        function update() {
            ticking = false;
            var max = Math.max(0, scroll.scrollHeight - scroll.clientHeight);
            var ratio = max > 0 ? Math.min(1, Math.max(0, scroll.scrollTop / max)) : 0;
            if (progressBar) progressBar.style.height = (ratio * 100) + '%';
            if (upBtn) upBtn.disabled = scroll.scrollTop <= 2;
            if (downBtn) downBtn.disabled = max <= 2 || scroll.scrollTop >= max - 2;
        }

        function requestUpdate() {
            if (ticking) return;
            ticking = true;
            window.requestAnimationFrame(update);
        }

        function step(dir) {
            var amount = Math.max(180, Math.round(scroll.clientHeight * 0.75));
            try { scroll.scrollBy({ top: dir * amount, behavior: 'smooth' }); }
            catch (e) { scroll.scrollTop += dir * amount; }
            setTimeout(update, 400);
        }

        function init() {
            var list = cards();
            if (countEl) {
                countEl.textContent = list.length > 0 ? list.length + ' قسم' : '';
            }
            update();
        }

        function initWhenReady(tries) {
            if (cards().length > 0 || tries <= 0) {
                init();
                return;
            }
            setTimeout(function () { initWhenReady(tries - 1); }, 150);
        }

        if (upBtn) upBtn.addEventListener('click', function () { step(-1); });
        if (downBtn) downBtn.addEventListener('click', function () { step(1); });
        scroll.addEventListener('scroll', requestUpdate, { passive: true });
        window.addEventListener('resize', requestUpdate);
        window.addEventListener('load', init);

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', function () { initWhenReady(20); });
        } else {
            initWhenReady(20);
        }
    })();
    </script>

</div>

</asp:Content>
