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
        var onScrollHeader = function () {
            if (window.scrollY > 40) {
                header.classList.add("is-scrolled");
            } else {
                header.classList.remove("is-scrolled");
            }
        };

        onScrollHeader();
        window.addEventListener("scroll", onScrollHeader, { passive: true });
    }

    // Thanh tiến trình đọc bài viết
    var progressBar = document.getElementById("readingProgress");
    if (progressBar) {
        var updateProgress = function () {
            var docHeight = document.documentElement.scrollHeight - window.innerHeight;
            var pct = docHeight > 0 ? Math.min(100, Math.max(0, (window.scrollY / docHeight) * 100)) : 0;
            progressBar.style.width = pct.toFixed(1) + "%";
        };
        updateProgress();
        window.addEventListener("scroll", updateProgress, { passive: true });
    }

    // Hiệu ứng hiện dần khi cuộn tới (Scroll Reveal)
    var revealNodes = document.querySelectorAll("[data-reveal]");
    if (revealNodes.length > 0 && "IntersectionObserver" in window) {
        document.documentElement.classList.add("reveal-ready");
        var revealObserver = new IntersectionObserver(function (entries, observer) {
            for (var i = 0; i < entries.length; i++) {
                if (entries[i].isIntersecting) {
                    entries[i].target.classList.add("is-visible");
                    observer.unobserve(entries[i].target);
                }
            }
        }, { threshold: 0.08, rootMargin: "0px 0px -30px 0px" });

        for (var r = 0; r < revealNodes.length; r++) {
            revealObserver.observe(revealNodes[r]);
        }
    } else {
        for (var rFallback = 0; rFallback < revealNodes.length; rFallback++) {
            revealNodes[rFallback].classList.add("is-visible");
        }
    }

    // Đánh dấu mục lục bài viết đang đọc
    var jumpLinks = document.querySelectorAll("[data-jump-link]");
    if (jumpLinks.length > 0 && "IntersectionObserver" in window) {
        var setActiveJump = function (id) {
            for (var j = 0; j < jumpLinks.length; j++) {
                var target = jumpLinks[j].getAttribute("data-jump-link");
                jumpLinks[j].classList.toggle("is-active", target === id);
            }
        };

        var sectionObserver = new IntersectionObserver(function (entries) {
            for (var k = 0; k < entries.length; k++) {
                if (entries[k].isIntersecting) {
                    setActiveJump(entries[k].target.id);
                }
            }
        }, { rootMargin: "-30% 0px -55% 0px" });

        for (var m = 0; m < jumpLinks.length; m++) {
            var secId = jumpLinks[m].getAttribute("data-jump-link");
            var secEl = document.getElementById(secId);
            if (secEl) {
                sectionObserver.observe(secEl);
            }
        }
    }

    // Lightbox thư viện ảnh tư liệu có nút Trước / Sau
    var lightbox = document.getElementById("photoLightbox");
    var lightboxImg = document.getElementById("lightboxImage");
    var lightboxCaption = document.getElementById("lightboxCaption");
    var lightboxCounter = document.getElementById("lightboxCounter");
    var prevBtn = document.getElementById("lightboxPrev");
    var nextBtn = document.getElementById("lightboxNext");

    if (lightbox && lightboxImg) {
        var triggers = Array.prototype.slice.call(document.querySelectorAll("[data-lightbox-src]"));
        var galleryItems = [];
        var seenSrc = {};

        for (var t = 0; t < triggers.length; t++) {
            var srcVal = triggers[t].getAttribute("data-lightbox-src");
            var capVal = triggers[t].getAttribute("data-lightbox-caption") || "";
            if (srcVal && !seenSrc[srcVal]) {
                seenSrc[srcVal] = true;
                galleryItems.push({ src: srcVal, caption: capVal });
            }
        }

        var currentIndex = 0;

        var showSlide = function (index) {
            if (galleryItems.length === 0) {
                return;
            }
            currentIndex = (index + galleryItems.length) % galleryItems.length;
            var item = galleryItems[currentIndex];
            lightboxImg.src = item.src;
            lightboxImg.alt = item.caption;
            if (lightboxCaption) {
                lightboxCaption.textContent = item.caption;
            }
            if (lightboxCounter) {
                lightboxCounter.textContent = (currentIndex + 1) + " / " + galleryItems.length;
            }
        };

        var openLightboxBySrc = function (src, caption) {
            var idx = 0;
            for (var x = 0; x < galleryItems.length; x++) {
                if (galleryItems[x].src === src) {
                    idx = x;
                    break;
                }
            }
            showSlide(idx);
            if (caption && lightboxCaption) {
                lightboxCaption.textContent = caption;
            }
            lightbox.classList.add("is-open");
            lightbox.setAttribute("aria-hidden", "false");
        };

        var closeLightbox = function () {
            lightbox.classList.remove("is-open");
            lightbox.setAttribute("aria-hidden", "true");
            lightboxImg.src = "";
        };

        for (var i = 0; i < triggers.length; i++) {
            triggers[i].addEventListener("click", function () {
                openLightboxBySrc(
                    this.getAttribute("data-lightbox-src"),
                    this.getAttribute("data-lightbox-caption")
                );
            });
        }

        if (prevBtn) {
            prevBtn.addEventListener("click", function () {
                showSlide(currentIndex - 1);
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener("click", function () {
                showSlide(currentIndex + 1);
            });
        }

        var closers = lightbox.querySelectorAll("[data-lightbox-close]");
        for (var c = 0; c < closers.length; c++) {
            closers[c].addEventListener("click", closeLightbox);
        }

        document.addEventListener("keydown", function (e) {
            if (!lightbox.classList.contains("is-open")) {
                return;
            }
            if (e.key === "Escape") {
                closeLightbox();
            } else if (e.key === "ArrowLeft") {
                showSlide(currentIndex - 1);
            } else if (e.key === "ArrowRight") {
                showSlide(currentIndex + 1);
            }
        });
    }
})();
