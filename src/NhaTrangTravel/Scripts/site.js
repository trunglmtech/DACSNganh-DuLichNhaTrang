(function () {
    var toggle = document.getElementById("navToggle");
    var nav = document.getElementById("mainNav");
    var header = document.getElementById("siteHeader");

    if (toggle && nav) {
        toggle.addEventListener("click", function () {
            var isOpen = nav.classList.toggle("is-open");
            toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
            if (header) {
                header.classList.toggle("is-menu-open", isOpen);
            }
        });
    }

    if (header && header.classList.contains("site-header--transparent")) {
        var onScroll = function () {
            if (window.scrollY > 40) {
                header.classList.add("is-scrolled");
            } else {
                header.classList.remove("is-scrolled");
            }
        };

        onScroll();
        window.addEventListener("scroll", onScroll, { passive: true });
    }
})();