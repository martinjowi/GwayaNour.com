/* Gwaya Nour - App UI behaviours */
(function () {
    "use strict";

    function closest(el, selector) {
        while (el && el.nodeType === 1) {
            if (el.matches ? el.matches(selector) : false) { return el; }
            el = el.parentNode;
        }
        return null;
    }

    function initProgress() {
        var bars = document.querySelectorAll(".gn-progress > i[data-value]");
        Array.prototype.forEach.call(bars, function (b) {
            var v = Math.max(0, Math.min(100, parseInt(b.getAttribute("data-value"), 10) || 0));
            b.style.width = v + "%";
        });
    }

    /* Cover rails: center card emphasis, active dot, and title below (AI reference feel). */
    function initCoverDots() {
        var rails = document.querySelectorAll(".gn-app .gn-rail");
        Array.prototype.forEach.call(rails, function (rail) {
            var covers = rail.querySelectorAll(".gn-cover");
            if (!covers.length) { return; }

            var parent = rail.parentNode;
            var titleEl = null;
            var dots = null;
            // Find the title/dots that belong to this rail (they follow the rail).
            var sib = rail.nextElementSibling;
            while (sib) {
                if (sib.classList && sib.classList.contains("gn-rail-title")) { titleEl = sib; }
                if (sib.classList && sib.classList.contains("gn-cover-dots")) { dots = sib; break; }
                // Stop if we hit another rail/section head.
                if (sib.classList && (sib.classList.contains("gn-rail") || sib.classList.contains("gn-sec-head"))) { break; }
                sib = sib.nextElementSibling;
            }
            if (!dots && parent && parent.querySelector) { dots = parent.querySelector(".gn-cover-dots"); }
            if (!titleEl && parent && parent.querySelector) { titleEl = parent.querySelector(".gn-rail-title"); }

            if (dots && !dots.getAttribute("data-gn-dots-ready")) {
                if (dots.childElementCount !== covers.length) {
                    dots.innerHTML = "";
                    for (var i = 0; i < covers.length; i++) {
                        dots.appendChild(document.createElement("i"));
                    }
                }
                dots.setAttribute("data-gn-dots-ready", "1");
                Array.prototype.forEach.call(dots.children, function (dot, idx) {
                    dot.addEventListener("click", function () {
                        centerOnIndex(idx, true);
                    });
                });
            }

            function getActiveIndex() {
                var railRect = rail.getBoundingClientRect();
                var railCenter = railRect.left + (railRect.width / 2);
                var best = 0;
                var bestDist = Infinity;
                for (var i = 0; i < covers.length; i++) {
                    var r = covers[i].getBoundingClientRect();
                    var c = r.left + (r.width / 2);
                    var dist = Math.abs(c - railCenter);
                    if (dist < bestDist) { bestDist = dist; best = i; }
                }
                return best;
            }

            function update() {
                var active = getActiveIndex();
                for (var i = 0; i < covers.length; i++) {
                    if (i === active) { covers[i].classList.add("is-center"); }
                    else { covers[i].classList.remove("is-center"); }
                }
                if (dots) {
                    var items = dots.children;
                    for (var j = 0; j < items.length; j++) {
                        if (j === active) { items[j].classList.add("is-active"); }
                        else { items[j].classList.remove("is-active"); }
                    }
                }
                                                if (titleEl) {
                    var t = covers[active].getAttribute('data-title') || '';
                    var cat = covers[active].getAttribute('data-category') || '';
                    var nextKey = t + '\n' + cat;
                    if (titleEl.getAttribute('data-gn-title-key') !== nextKey) {
                        titleEl.setAttribute('data-gn-title-key', nextKey);
                        if (cat) {
                            titleEl.innerHTML = '<span class="gn-rail-title-main">' + t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;') + '</span><span class="gn-rail-title-sub">' + cat.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;') + '</span>';
                        } else {
                            titleEl.textContent = t;
                        }
                    }
                }
            }

            function centerOnIndex(idx, smooth) {
                if (idx < 0 || idx >= covers.length) { return; }
                var railRect = rail.getBoundingClientRect();
                var itemRect = covers[idx].getBoundingClientRect();
                // Item center in scroll-coordinate space (identical formula for LTR and RTL).
                var pos = (itemRect.left - railRect.left) + rail.scrollLeft + (itemRect.width / 2);
                var target = pos - (rail.clientWidth / 2);
                var maxScroll = Math.max(0, rail.scrollWidth - rail.clientWidth);
                var isRtl = (window.getComputedStyle(rail).direction === "rtl");
                var min = isRtl ? -maxScroll : 0;
                var max = isRtl ? 0 : maxScroll;
                target = Math.max(min, Math.min(max, target));
                try {
                    rail.scrollTo({ left: target, behavior: smooth ? "smooth" : "auto" });
                } catch (e) {
                    rail.scrollLeft = target;
                }
                update();
            }

            // Initial: center a card with neighbours on both sides, like the reference.
            if (!rail.getAttribute("data-gn-rail-ready")) {
                rail.setAttribute("data-gn-rail-ready", "1");
                Array.prototype.forEach.call(covers, function (cover, idx) {
                    cover.addEventListener("click", function (e) {
                        if (!cover.classList.contains("is-center")) {
                            e.preventDefault();
                            centerOnIndex(idx, true);
                        }
                    });
                });
                setTimeout(function () {
                    var start = covers.length > 2 ? Math.floor((covers.length - 1) / 2) : 0;
                    centerOnIndex(start, false);
                    update();
                }, 0);

                rail.addEventListener("scroll", function () {
                    window.requestAnimationFrame(update);
                }, { passive: true });

                window.addEventListener("resize", function () {
                    var active = getActiveIndex();
                    centerOnIndex(active, false);
                });
            } else {
                update();
            }
        });
    }

    function initToasts() {
    var elements = document.querySelectorAll(
        "[data-gn-autohide]:not([data-gn-timer])"
    );

    elements.forEach(function (element) {
        element.setAttribute("data-gn-timer", "1");

        var delay = Number(element.getAttribute("data-gn-autohide"));

        if (!Number.isFinite(delay) || delay < 0) {
            delay = 2000;
        }

        console.log("Auto-hide delay:", delay, "ms");

        window.setTimeout(function () {
            element.classList.add("is-hidden");
        }, delay);
    });
}

    var loaderFallbackScheduled = false;
    function hideLoaderModern() {
        if (window.gnLoaderRevealing || window.gnLoaderManaged) { return; }
        var loader = document.querySelector(".loader");
        if (!loader) { return; }
        var s = window.getComputedStyle(loader);
        if (s.display === "none" || s.visibility === "hidden" || parseFloat(s.opacity) <= 0.05) { return; }
        loader.style.transition = "opacity .35s ease, transform .35s ease";
        loader.style.opacity = "0";
        loader.style.transform = "scale(1.01)";
        loader.style.pointerEvents = "none";
        setTimeout(function () { loader.style.setProperty("display", "none", "important"); }, 360);
    }
    function scheduleLoaderFallback() {
        if (loaderFallbackScheduled) { return; }
        loaderFallbackScheduled = true;
        // Modern GN feel: brief branded loader, then smooth fade (don't wait for old slide animation).
        if (document.readyState === "complete") {
            setTimeout(hideLoaderModern, 1600);
        } else {
            window.addEventListener("load", function () { setTimeout(hideLoaderModern, 1600); });
        }
        // Safety nets.
        setTimeout(hideLoaderModern, 4000);
        document.addEventListener("DOMContentLoaded", function () { setTimeout(hideLoaderModern, 1700); });
    }

    /* Full category hierarchy inside the drawer, using the legacy published menu HTML. */
    function initDrawerCategories() {
        var root = document.getElementById("gnDrawerCats");
        if (!root || root.getAttribute("data-gn-cats-ready")) { return; }
        root.setAttribute("data-gn-cats-ready", "1");

        var items = root.querySelectorAll("li");
        for (var i = 0; i < items.length; i++) {
            var li = items[i];
            var link = null;
            var sub = null;
            for (var j = 0; j < li.children.length; j++) {
                var child = li.children[j];
                if (child.tagName === "A" && !link) { link = child; }
                else if (child.tagName === "UL" && child.classList.contains("sub-menu")) { sub = child; }
            }
            if (!link) { continue; }

            var row = document.createElement("div");
            row.className = "gn-cat-row";
            li.insertBefore(row, link);
            row.appendChild(link);

            if (sub) {
                var btn = document.createElement("button");
                btn.type = "button";
                btn.className = "gn-cat-toggle";
                btn.setAttribute("aria-label", "عرض أو إخفاء الأقسام الفرعية");
                btn.setAttribute("aria-expanded", "false");
                btn.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"><path d="M6 9l6 6 6-6"></path></svg>';
                row.appendChild(btn);

                // Keep the path to the currently viewed category / article expanded.
                if (li.classList.contains("is-current") || li.querySelector(".is-current")) {
                    li.classList.add("is-expanded");
                    btn.setAttribute("aria-expanded", "true");
                }
            }
        }
    }

    function toggleCategoryItem(li) {
        if (!li) { return; }
        var on = li.classList.toggle("is-expanded");
        var btn = li.querySelector(":scope > .gn-cat-row > .gn-cat-toggle");
        if (!btn) {
            btn = li.querySelector(".gn-cat-row > .gn-cat-toggle");
        }
        if (btn) { btn.setAttribute("aria-expanded", on ? "true" : "false"); }
    }

    /* Runs on first load and again after the legacy ajax page swap. */
    /* Open image/video links inside the app overlay instead of navigating to the raw file / YouTube. */
    function isYouTubeUrl(url) { return /(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([A-Za-z0-9_\-]+)/i.test(url || ""); }
    function isVimeoUrl(url) { return /vimeo\.com\/(\d+)/i.test(url || ""); }
    function isVideoUrl(url) { return isYouTubeUrl(url) || isVimeoUrl(url) || /(dai\.ly|dailymotion\.com)/i.test(url || ""); }
    function isImageUrl(url) { return /(\.(jpg|jpeg|png|gif|webp|svg)(\?|#|$))/i.test(url || ""); }
    function toEmbedUrl(url) {
        var m = (url || "").match(/(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([A-Za-z0-9_\-]+)/i);
        if (m) return "https://www.youtube.com/embed/" + m[1] + "?autoplay=1&rel=0&modestbranding=1&playsinline=1";
        var vm = (url || "").match(/vimeo\.com\/(\d+)/i);
        if (vm) return "https://player.vimeo.com/video/" + vm[1] + "?autoplay=1";
        return url;
    }
    function openSimpleMediaOverlay(src, title) {
        var existing = document.getElementById("gnMediaOverlay");
        if (existing && existing.parentNode) { existing.parentNode.removeChild(existing); }
        var overlay = document.createElement("div");
        overlay.id = "gnMediaOverlay";
        overlay.style.cssText = "position:fixed;inset:0;background:rgba(14,42,71,.92);z-index:10060;display:flex;align-items:center;justify-content:center;padding:16px;";
        var inner = document.createElement("div");
        inner.style.cssText = "position:relative;max-width:min(1000px,96vw);max-height:92vh;width:100%;text-align:center;";
        var close = document.createElement("button");
        close.type = "button";
        close.setAttribute("aria-label", "Close");
        close.textContent = "\u00D7";
        close.style.cssText = "position:absolute;top:-10px;left:-10px;width:40px;height:40px;border:0;border-radius:50%;background:#fff;color:#0E2A47;font-size:28px;line-height:1;cursor:pointer;z-index:2;";
        if (isVideoUrl(src)) {
            var wrap = document.createElement("div");
            wrap.style.cssText = "position:relative;width:100%;padding-top:56.25%;background:#000;border-radius:12px;overflow:hidden;box-shadow:0 16px 40px rgba(0,0,0,.35);";
            var iframe = document.createElement("iframe");
            iframe.src = toEmbedUrl(src);
            iframe.setAttribute("allowfullscreen", "");
            iframe.setAttribute("allow", "autoplay; fullscreen; picture-in-picture");
            iframe.style.cssText = "position:absolute;inset:0;width:100%;height:100%;border:0;";
            wrap.appendChild(iframe);
            inner.appendChild(wrap);
        } else {
            var img = document.createElement("img");
            img.src = src;
            img.alt = title || "";
            img.style.cssText = "max-width:100%;max-height:88vh;border-radius:10px;box-shadow:0 16px 40px rgba(0,0,0,.35);";
            inner.appendChild(img);
        }
        function closeIt() { if (overlay.parentNode) { overlay.parentNode.removeChild(overlay); } document.removeEventListener("keydown", onKey); }
        function onKey(ev) { if (ev.key === "Escape") { closeIt(); } }
        close.addEventListener("click", function (ev) { ev.preventDefault(); ev.stopPropagation(); closeIt(); });
        overlay.addEventListener("click", function (ev) { if (ev.target === overlay) { closeIt(); } });
        document.addEventListener("keydown", onKey);
        inner.appendChild(close);
        overlay.appendChild(inner);
        document.body.appendChild(overlay);
    }
    function openInAppMedia(src, title, thumb) {
        if (!src) { return; }
        // Use the built-in in-app overlay (reliable, no dependency/timing issues).
        openSimpleMediaOverlay(src, title);
    }
    function initMediaLightbox() {
        if (document.documentElement.getAttribute("data-gn-media-bound") === "1") { return; }
        document.documentElement.setAttribute("data-gn-media-bound", "1");
        document.addEventListener("click", function (e) {
            var a = closest(e.target, "a");
            if (!a) { return; }
            var href = a.getAttribute("data-src") || a.getAttribute("href") || "";
            if (!href || href.charAt(0) === "#") { return; }
            if (closest(a, ".lightgallery")) { return; } // gallery handler owns these
            var marked = a.classList && (a.classList.contains("image-popup") || a.classList.contains("popup-image"));
            var looksMedia = isImageUrl(href) || isVideoUrl(href);
            if (!marked && !looksMedia) { return; }
            // if lightGallery already bound, let it work
            if (window.jQuery) {
                var $a = jQuery(a);
                if ($a.data("lightGallery") || a.getAttribute("lg-uid")) { return; }
            }
            e.preventDefault();
            e.stopPropagation();
            if (e.stopImmediatePropagation) { e.stopImmediatePropagation(); }
            var thumb = a.getAttribute("data-thumb") || "";
            var img = a.querySelector("img");
            if (!thumb && img) { thumb = img.getAttribute("src") || ""; }
            openInAppMedia(href, a.getAttribute("title") || (img ? (img.getAttribute("alt") || "") : ""), thumb);
        }, true);
    }

    function init() {
        if (!document.querySelector(".gn-app")) { return; }
        document.body.classList.add("gn-app-mode");
        initProgress();
        initCoverDots();
        initDrawerCategories();
        initToasts();
        scheduleLoaderFallback();
        initMediaLightbox();
    }

    function openDrawer() {
        var drawer = document.getElementById("gnDrawer");
        if (!drawer) { return; }
        drawer.classList.add("is-open");
        drawer.setAttribute("aria-hidden", "false");
    }

    function closeDrawer() {
        var drawer = document.getElementById("gnDrawer");
        if (!drawer) { return; }
        drawer.classList.remove("is-open");
        drawer.setAttribute("aria-hidden", "true");
    }

    /* Delegated so the handlers survive the legendary ajax #wrapper swap. */
    document.addEventListener("click", function (e) {
        if (closest(e.target, "#gnMenuBtn")) {
            openDrawer();
            return;
        }
        if (closest(e.target, "#gnDrawerClose")) {
            closeDrawer();
            return;
        }

        var catGroupBtn = closest(e.target, "[data-gn-cat-group]");
        if (catGroupBtn) {
            var group = document.getElementById(catGroupBtn.getAttribute("data-gn-cat-group"));
            if (group) {
                var expanded = group.classList.toggle("is-expanded");
                catGroupBtn.setAttribute("aria-expanded", expanded ? "true" : "false");
            }
            return;
        }

        var catToggle = closest(e.target, ".gn-cat-toggle");
        if (catToggle) {
            toggleCategoryItem(closest(catToggle, ".gn-drawer-cats li"));
            return;
        }

        // Non-clickable parent categories expand their children instead of navigating.
        var catLink = closest(e.target, ".gn-drawer-cats .gn-cat-row > a");
        if (catLink && !catLink.getAttribute("href")) {
            e.preventDefault();
            toggleCategoryItem(closest(catLink, ".gn-drawer-cats li"));
            return;
        }

        if (closest(e.target, ".gn-drawer-nav a")) {
            closeDrawer();
        }

        var drawer = document.getElementById("gnDrawer");
        if (drawer && e.target === drawer) {
            closeDrawer();
            return;
        }

        var sw = closest(e.target, ".gn-switch, [data-gn-switch]");
        if (sw) {
            var on = sw.classList.toggle("is-on");
            sw.setAttribute("aria-checked", on ? "true" : "false");
            return;
        }

        var copyBtn = closest(e.target, "[data-gn-copy]");
        if (copyBtn) {
            var sel = copyBtn.getAttribute("data-gn-copy");
            var el = sel ? document.querySelector(sel) : null;
            if (!el) { return; }
            var text = el.textContent.trim();
            copyBtn.classList.add("is-copied");
            if (navigator.clipboard) {
                navigator.clipboard.writeText(text);
            }
        }
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") { closeDrawer(); }
    });

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }

    /* Legacy theme ajax loader callback (JS/11-plugins.js -> jQuery.coretemp). */
    if (window.jQuery) {
        window.jQuery(document).on("ksctbCallback", init);
    }
})();
