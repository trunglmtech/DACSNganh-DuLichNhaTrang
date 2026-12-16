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

    var lightbox = document.getElementById("photoLightbox");
    var lightboxImg = document.getElementById("lightboxImage");
    var lightboxCaption = document.getElementById("lightboxCaption");

    if (lightbox && lightboxImg) {
        var openLightbox = function (src, caption) {
            lightboxImg.src = src;
            lightboxImg.alt = caption || "";
            if (lightboxCaption) {
                lightboxCaption.textContent = caption || "";
            }
            lightbox.classList.add("is-open");
            lightbox.setAttribute("aria-hidden", "false");
        };

        var closeLightbox = function () {
            lightbox.classList.remove("is-open");
            lightbox.setAttribute("aria-hidden", "true");
            lightboxImg.src = "";
        };

        var triggers = document.querySelectorAll("[data-lightbox-src]");
        for (var i = 0; i < triggers.length; i++) {
            triggers[i].addEventListener("click", function () {
                openLightbox(
                    this.getAttribute("data-lightbox-src"),
                    this.getAttribute("data-lightbox-caption")
                );
            });
        }

        var closers = lightbox.querySelectorAll("[data-lightbox-close]");
        for (var j = 0; j < closers.length; j++) {
            closers[j].addEventListener("click", closeLightbox);
        }

        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape" && lightbox.classList.contains("is-open")) {
                closeLightbox();
            }
        });
    }
})();