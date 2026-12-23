<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Categories/Default.aspx.cs" Inherits="Categories_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<div class="gn-wrap gn-cats-page" data-pagetitle="الأقسام">

    <div class="gn-sec-head" style="margin-top:6px">
        <h2 class="gn-sec-title">الأقسام</h2>
    </div>

    <div class="gn-cats-shell" style="margin-top:16px">
        <button type="button" class="gn-cat-nav prev" aria-label="??????" data-cat-nav="prev">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="9 18 15 12 9 6"/></svg>
        </button>
        <div class="gn-grid gn-cats-grid" id="gnCatsGrid">
            <%= ival_Banner %>
        </div>
        <button type="button" class="gn-cat-nav next" aria-label="??????" data-cat-nav="next">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="15 18 9 12 15 6"/></svg>
        </button>
    </div>
    <div class="gn-cover-dots" id="gnCatsDots"></div>

    <script>
    (function(){
        var grid = document.getElementById('gnCatsGrid');
        var dotsWrap = document.getElementById('gnCatsDots');
        if(!grid) return;
        var cards = function(){ return Array.prototype.slice.call(grid.querySelectorAll('.gn-hub-card')); };

        function getActiveIndex(list){
            var gridRect = grid.getBoundingClientRect();
            var isRtl = (getComputedStyle(grid).direction === 'rtl');
            var best = 0, bestDist = Infinity;
            for(var i=0;i<list.length;i++){
                var r = list[i].getBoundingClientRect();
                var dist = isRtl ? Math.abs(r.right - gridRect.right) : Math.abs(r.left - gridRect.left);
                if(dist < bestDist){ bestDist = dist; best = i; }
            }
            return best;
        }

        function buildDots(){
            if(!dotsWrap) return;
            var list = cards();
            dotsWrap.innerHTML = '';
            for(var i=0;i<list.length;i++){
                (function(idx){
                    var dot = document.createElement('i');
                    dot.addEventListener('click', function(){ goTo(idx, true); });
                    dotsWrap.appendChild(dot);
                })(i);
            }
        }

        function updateDots(){
            if(!dotsWrap) return;
            var list = cards();
            if(dotsWrap.children.length !== list.length) buildDots();
            var active = getActiveIndex(list);
            for(var j=0;j<dotsWrap.children.length;j++){
                if(j === active) dotsWrap.children[j].classList.add('is-active');
                else dotsWrap.children[j].classList.remove('is-active');
            }
        }

        function goTo(index, smooth){
            var list = cards();
            if(index < 0 || index >= list.length) return;
            var gridRect = grid.getBoundingClientRect();
            var itemRect = list[index].getBoundingClientRect();
            var isRtl = (getComputedStyle(grid).direction === 'rtl');
            var delta = isRtl ? (itemRect.right - gridRect.right) : (itemRect.left - gridRect.left);
            var target = grid.scrollLeft + delta;
            try { grid.scrollTo({ left: target, behavior: smooth ? 'smooth' : 'auto' }); }
            catch(e){ grid.scrollLeft = target; }
            updateDots();
        }

        function step(dir){
            var list = cards();
            if(!list.length) return;
            var current = getActiveIndex(list);
            var target = Math.max(0, Math.min(list.length - 1, current + dir));
            goTo(target, true);
        }

        document.querySelectorAll('[data-cat-nav]').forEach(function(btn){
            btn.addEventListener('click', function(){
                var dir = btn.getAttribute('data-cat-nav') === 'next' ? 1 : -1;
                step(dir);
            });
        });

        function init(){
            buildDots();
            updateDots();
        }
        function initWhenReady(tries){
            var list = cards();
            if(list.length > 0 || tries <= 0){
                init();
                return;
            }
            setTimeout(function(){ initWhenReady(tries - 1); }, 150);
        }
        if(document.readyState === 'loading'){
            document.addEventListener('DOMContentLoaded', function(){ initWhenReady(20); });
        } else {
            initWhenReady(20);
        }
        window.addEventListener('load', init);
        grid.addEventListener('scroll', function(){ window.requestAnimationFrame(updateDots); }, { passive: true });
        window.addEventListener('resize', function(){ init(); });
    })();
    </script>

</div>

</asp:Content>

