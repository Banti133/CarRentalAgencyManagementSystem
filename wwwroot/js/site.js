document.addEventListener("DOMContentLoaded", () => {
  const navbar = document.querySelector(".app-navbar");
  const currentPath = window.location.pathname.toLowerCase();
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  document
    .querySelectorAll(".page-panel, .form-panel, .detail-panel, .info-panel, .danger-panel, .report-card")
    .forEach((panel) => {
      panel.classList.add("hover-lift", "motion-shimmer");
    });

  document
    .querySelectorAll(".btn-brand, .btn-ghost, .btn-nav, .btn-action, .btn-outline-soft, .btn-danger-soft")
    .forEach((button) => {
      button.classList.add("motion-shimmer");
    });

  document.querySelectorAll(".app-navbar .nav-link").forEach((link) => {
    const href = (link.getAttribute("href") || "").toLowerCase();
    if (href && href !== "/" && currentPath.startsWith(href)) {
      link.classList.add("active");
    } else if (href === "/" && currentPath === "/") {
      link.classList.add("active");
    }
  });

  const syncNavbar = () => {
    if (!navbar) {
      return;
    }

    navbar.classList.toggle("navbar-scrolled", window.scrollY > 24);
  };

  syncNavbar();
  window.addEventListener("scroll", syncNavbar, { passive: true });

  if (reduceMotion || !window.gsap) {
    return;
  }

  const heroCopy = document.querySelector('[data-animate="hero-copy"]');
  const heroPanel = document.querySelector('[data-animate="hero-panel"]');
  const heroMetrics = document.querySelectorAll(".hero-metrics .metric-card");
  const heroOrbs = document.querySelectorAll(".hero-orb");

  if (heroCopy || heroPanel) {
    const heroTimeline = gsap.timeline({ defaults: { ease: "power3.out" } });

    if (heroCopy) {
      heroTimeline.from(heroCopy.children, {
        opacity: 0,
        y: 30,
        duration: 0.8,
        stagger: 0.1
      });
    }

    if (heroPanel) {
      heroTimeline.from(
        heroPanel,
        {
          opacity: 0,
          y: 48,
          rotateX: -10,
          duration: 1
        },
        heroCopy ? "-=0.55" : 0
      );
    }

    if (heroMetrics.length) {
      heroTimeline.from(
        heroMetrics,
        {
          opacity: 0,
          y: 18,
          duration: 0.55,
          stagger: 0.08
        },
        "-=0.45"
      );
    }
  }

  if (heroOrbs.length) {
    gsap.to(heroOrbs[0], {
      y: -20,
      x: 12,
      duration: 5.5,
      repeat: -1,
      yoyo: true,
      ease: "sine.inOut"
    });

    if (heroOrbs[1]) {
      gsap.to(heroOrbs[1], {
        y: 18,
        x: -10,
        duration: 6.2,
        repeat: -1,
        yoyo: true,
        ease: "sine.inOut"
      });
    }
  }

  if (!window.ScrollTrigger) {
    return;
  }

  const revealItems = document.querySelectorAll("[data-animate]");
  revealItems.forEach((item) => {
    if (item.matches('[data-animate="hero-copy"], [data-animate="hero-panel"]')) {
      return;
    }

    gsap.from(item, {
      opacity: 0,
      y: 40,
      duration: 0.9,
      ease: "power3.out",
      scrollTrigger: {
        trigger: item,
        start: "top 82%"
      }
    });
  });

  document.querySelectorAll('[data-animate-group="stagger"]').forEach((group) => {
    const children = Array.from(group.children);
    if (!children.length) {
      return;
    }

    gsap.from(children, {
      opacity: 0,
      y: 36,
      duration: 0.75,
      stagger: 0.12,
      ease: "power3.out",
      scrollTrigger: {
        trigger: group,
        start: "top 85%"
      }
    });
  });

  const tiltTargets = document.querySelectorAll(".feature-card, .report-link, .metric-card, .report-card, .page-panel");
  tiltTargets.forEach((card) => {
    card.addEventListener("mouseenter", () => {
      gsap.to(card, {
        y: -6,
        duration: 0.25,
        ease: "power2.out"
      });
    });

    card.addEventListener("mouseleave", () => {
      gsap.to(card, {
        y: 0,
        duration: 0.25,
        ease: "power2.out"
      });
    });
  });

  document.querySelectorAll(".data-table tbody").forEach((tbody) => {
    const rows = tbody.querySelectorAll("tr");
    if (!rows.length) {
      return;
    }

    gsap.from(rows, {
      opacity: 0,
      x: -18,
      duration: 0.5,
      stagger: 0.05,
      ease: "power2.out",
      scrollTrigger: {
        trigger: tbody,
        start: "top 88%"
      }
    });
  });

  document.querySelectorAll(".detail-list").forEach((list) => {
    const items = list.querySelectorAll(".detail-row");
    if (!items.length) {
      return;
    }

    gsap.from(items, {
      opacity: 0,
      x: 24,
      duration: 0.45,
      stagger: 0.06,
      ease: "power2.out",
      scrollTrigger: {
        trigger: list,
        start: "top 86%"
      }
    });
  });

  document.querySelectorAll(".form-grid").forEach((grid) => {
    const fields = grid.querySelectorAll(".form-field");
    if (!fields.length) {
      return;
    }

    gsap.from(fields, {
      opacity: 0,
      y: 22,
      duration: 0.45,
      stagger: 0.07,
      ease: "power2.out",
      scrollTrigger: {
        trigger: grid,
        start: "top 88%"
      }
    });
  });

  document.querySelectorAll(".action-group").forEach((group) => {
    const actions = group.querySelectorAll(".btn-action");
    if (!actions.length) {
      return;
    }

    actions.forEach((action) => {
      action.addEventListener("mouseenter", () => {
        gsap.to(action.querySelector("i"), {
          x: 3,
          duration: 0.18,
          ease: "power2.out"
        });
      });

      action.addEventListener("mouseleave", () => {
        gsap.to(action.querySelector("i"), {
          x: 0,
          duration: 0.18,
          ease: "power2.out"
        });
      });
    });
  });
});
