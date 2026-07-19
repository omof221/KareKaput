// KareKaput — scroll deneyimi (Lenis + GSAP ScrollTrigger)
(function () {
  "use strict";

  document.documentElement.classList.add("js");

  const prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  // ---- Navbar: scroll'da koyulaş + mobil menü ----
  const navbar = document.getElementById("kkNavbar");
  const onScroll = () => navbar && navbar.classList.toggle("is-scrolled", window.scrollY > 40);
  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  // ---- Aktif sayfa vurgusu ----
  const path = window.location.pathname.replace(/\/$/, "") || "/";
  document.querySelectorAll(".kk-nav-links a").forEach(a => {
    const href = a.getAttribute("href").replace(/\/$/, "") || "/";
    if (href !== "/" && (path === href || path.startsWith(href + "/"))) a.classList.add("is-current");
  });

  const navToggle = document.querySelector("[data-nav-toggle]");
  const navMenu = document.querySelector("[data-nav-menu]");
  if (navToggle && navMenu) {
    navToggle.addEventListener("click", () => navMenu.classList.toggle("is-open"));
    navMenu.querySelectorAll("a").forEach(a => a.addEventListener("click", () => navMenu.classList.remove("is-open")));
  }

  // ---- Videolar: görünür olunca oynat, çıkınca durdur ----
  const videos = document.querySelectorAll("[data-autoplay-video]");
  if (videos.length && "IntersectionObserver" in window) {
    const vio = new IntersectionObserver(entries => {
      entries.forEach(e => {
        const v = e.target;
        if (e.isIntersecting) { v.play().catch(() => {}); }
        else { v.pause(); }
      });
    }, { threshold: 0.4 });
    videos.forEach(v => vio.observe(v));
  }

  // ---- Telefon ekranı: mouse ile sürükleyerek kaydırma ----
  document.querySelectorAll(".kk-phone-screen").forEach(screen => {
    let dragging = false, startY = 0, startScroll = 0;
    screen.addEventListener("pointerdown", e => {
      dragging = true;
      startY = e.clientY;
      startScroll = screen.scrollTop;
      screen.setPointerCapture(e.pointerId);
      screen.classList.add("is-dragging");
    });
    screen.addEventListener("pointermove", e => {
      if (!dragging) return;
      screen.scrollTop = startScroll - (e.clientY - startY);
    });
    const stop = e => {
      dragging = false;
      screen.classList.remove("is-dragging");
      if (e.pointerId !== undefined && screen.hasPointerCapture(e.pointerId))
        screen.releasePointerCapture(e.pointerId);
    };
    screen.addEventListener("pointerup", stop);
    screen.addEventListener("pointercancel", stop);
    // Sürüklerken görselin native drag'ini engelle
    screen.addEventListener("dragstart", e => e.preventDefault());
  });

  // ---- Sayaçlar (IntersectionObserver ile count-up) ----
  const counters = document.querySelectorAll(".kk-counter");
  if (counters.length && "IntersectionObserver" in window) {
    const cio = new IntersectionObserver(entries => {
      entries.forEach(e => {
        if (!e.isIntersecting) return;
        cio.unobserve(e.target);
        const target = parseInt(e.target.dataset.count || "0", 10);
        if (prefersReducedMotion) { e.target.textContent = target; return; }
        const duration = 1400;
        const start = performance.now();
        const tick = now => {
          const p = Math.min((now - start) / duration, 1);
          e.target.textContent = Math.round(target * (1 - Math.pow(1 - p, 3)));
          if (p < 1) requestAnimationFrame(tick);
        };
        requestAnimationFrame(tick);
      });
    }, { threshold: 0.6 });
    counters.forEach(c => cio.observe(c));
  }

  // ---- Showcase: aktif madde + ekran görüntüsü değişimi ----
  const showcaseItems = Array.from(document.querySelectorAll(".kk-showcase-item"));
  const showcaseImage = document.getElementById("showcaseImage");
  let currentShowcase = 0;          // ilk madde varsayılan aktif
  let showcaseFadeTimer = null;
  function activateShowcase(item) {
    const idx = showcaseItems.indexOf(item);
    if (idx === -1 || idx === currentShowcase) return;   // aynı maddeyse tekrar tetikleme
    currentShowcase = idx;
    showcaseItems.forEach((i, n) => i.classList.toggle("is-active", n === idx));
    if (showcaseImage && item.dataset.image) {
      clearTimeout(showcaseFadeTimer);                    // bekleyen geçişi iptal et
      showcaseImage.style.opacity = "0";
      showcaseFadeTimer = setTimeout(() => {
        showcaseImage.src = item.dataset.image;
        showcaseImage.style.opacity = "1";
      }, 160);
    }
  }
  showcaseItems.forEach(item => item.addEventListener("click", () => activateShowcase(item)));

  if (prefersReducedMotion || typeof gsap === "undefined") {
    // Animasyonsuz mod: her şey görünür kalsın.
    document.querySelectorAll("[data-reveal],[data-hero-fade]").forEach(el => {
      el.style.opacity = "1"; el.style.transform = "none";
    });
    return;
  }

  gsap.registerPlugin(ScrollTrigger);

  // ---- Lenis smooth scroll + GSAP senkronizasyonu ----
  if (typeof Lenis !== "undefined") {
    const lenis = new Lenis({ lerp: 0.1, smoothWheel: true });
    lenis.on("scroll", ScrollTrigger.update);
    gsap.ticker.add(t => lenis.raf(t * 1000));
    gsap.ticker.lagSmoothing(0);
  }

  // ---- Hero giriş animasyonu ----
  gsap.to("[data-hero-fade]", {
    opacity: 1, y: 0, duration: 0.9, stagger: 0.12, ease: "power3.out", delay: 0.15
  });

  // ---- Telefon mockup: scroll'a bağlı 3D dönüş ----
  const phone = document.getElementById("phoneMockup");
  if (phone) {
    gsap.to(phone, {
      rotateY: 8, rotateX: -4, scale: 1.04,
      ease: "none",
      scrollTrigger: { trigger: "#hero", start: "top top", end: "bottom top", scrub: 0.6 }
    });
  }

  // ---- Telefon mockup: üstüne gelince mouse'u takip eden 3D eğim ----
  const phoneTilt = document.getElementById("phoneTilt");
  const phoneScene = phoneTilt ? phoneTilt.closest(".kk-phone-scene") : null;
  if (phoneTilt && phoneScene && window.matchMedia("(pointer: fine)").matches) {
    const MAX = 14; // derece
    const rotX = gsap.quickTo(phoneTilt, "rotationX", { duration: 0.5, ease: "power2.out" });
    const rotY = gsap.quickTo(phoneTilt, "rotationY", { duration: 0.5, ease: "power2.out" });

    phoneScene.addEventListener("pointermove", e => {
      const r = phoneScene.getBoundingClientRect();
      const px = (e.clientX - r.left) / r.width - 0.5;   // -0.5..0.5
      const py = (e.clientY - r.top) / r.height - 0.5;
      rotY(px * MAX * 2);
      rotX(-py * MAX * 2);
    });
    phoneScene.addEventListener("pointerleave", () => {
      rotY(0);
      rotX(0);
    });
  }

  // ---- Parallax orb'lar ----
  document.querySelectorAll("[data-parallax]").forEach(el => {
    gsap.to(el, {
      yPercent: parseFloat(el.dataset.parallax) * 100,
      ease: "none",
      scrollTrigger: { trigger: el.closest("section") || el, start: "top bottom", end: "bottom top", scrub: true }
    });
  });

  // ---- Bölüm reveal'ları (batch — performanslı) ----
  ScrollTrigger.batch("[data-reveal]", {
    start: "top 88%",
    once: true,
    onEnter: batch => gsap.to(batch, { opacity: 1, y: 0, duration: 0.8, stagger: 0.1, ease: "power3.out" })
  });

  // ---- Showcase ekranı: hero'daki gibi scroll'a bağlı 3D dönüş ----
  const showcaseScreen = document.getElementById("showcaseScreen");
  if (showcaseScreen) {
    gsap.to(showcaseScreen, {
      rotateY: 6, rotateX: -3,
      ease: "none",
      scrollTrigger: { trigger: "#showcaseTrack", start: "top bottom", end: "bottom top", scrub: 0.6 }
    });
  }

  // ---- Showcase: scroll'a göre aktif modül ----
  showcaseItems.forEach(item => {
    ScrollTrigger.create({
      trigger: item,
      start: "top 55%",
      end: "bottom 55%",
      onEnter: () => activateShowcase(item),
      onEnterBack: () => activateShowcase(item)
    });
  });

  // ---- Yol haritası: timeline noktaları sırayla ----
  ScrollTrigger.batch(".kk-timeline-item", {
    start: "top 85%",
    once: true,
    onEnter: batch => gsap.from(batch, { opacity: 0, x: -24, duration: 0.7, stagger: 0.12, ease: "power2.out" })
  });
})();
