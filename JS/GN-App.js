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

    function initToasts() {
        var toasts = document.querySelectorAll(".gn-toast[data-gn-autohide]:not([data-gn-timer])");
        Array.prototype.forEach.call(toasts, function (t) {
            t.setAttribute("data-gn-timer", "1");
            var delay = parseInt(t.getAttribute("data-gn-autohide"), 10) || 4500;
            setTimeout(function () {
                t.classList.add("is-hidden");
            }, delay);
        });
    }

    /* Runs on first load and again after the legacy ajax page swap. */
    function init() {
        if (!document.querySelector(".gn-app")) { return; }
        document.body.classList.add("gn-app-mode");
        initProgress();
        initToasts();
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
