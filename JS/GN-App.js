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

    /* One dot per rendered cover; the active dot follows the rail's scroll position. */
    function initCoverDots() {
        var rails = document.querySelectorAll(".gn-app .gn-rail");
        Array.prototype.forEach.call(rails, function (rail) {
            var next = rail.nextElementSibling;
            var dots = null;
            if (next && next.classList && next.classList.contains("gn-cover-dots")) {
                dots = next;
            } else if (rail.parentNode && rail.parentNode.querySelector) {
                dots = rail.parentNode.querySelector(".gn-cover-dots");
            }
            if (!dots) { return; }

            var count = rail.querySelectorAll(".gn-cover").length;
            if (dots.childElementCount !== count) {
                dots.innerHTML = "";
                for (var i = 0; i < count; i++) {
                    dots.appendChild(document.createElement("i"));
                }
            }

            function updateActiveDot() {
                var items = dots.children;
                if (!items.length) { return; }
                // RTL browsers use negative scrollLeft; abs() works for both directions.
                var max = Math.max(1, rail.scrollWidth - rail.clientWidth);
                var pos = Math.min(max, Math.max(0, Math.abs(rail.scrollLeft)));
                var active = Math.round((pos / max) * (items.length - 1));
                for (var j = 0; j < items.length; j++) {
                    if (j === active) {
                        items[j].classList.add("is-active");
                    } else {
                        items[j].classList.remove("is-active");
                    }
                }
            }

            updateActiveDot();
            if (!rail.getAttribute("data-gn-dots-scroll")) {
                rail.setAttribute("data-gn-dots-scroll", "1");
                rail.addEventListener("scroll", updateActiveDot, { passive: true });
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

    /* Runs on first load and again after the legacy ajax page swap. */
    function init() {
        if (!document.querySelector(".gn-app")) { return; }
        document.body.classList.add("gn-app-mode");
        initProgress();
        initCoverDots();
        initToasts();
        scheduleLoaderFallback();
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
