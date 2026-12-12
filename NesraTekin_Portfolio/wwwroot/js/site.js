/*
 * Ziyaretçi sitesi davranışları.
 * Şablonun main.js dosyasındaki işlevler (AOS, sabit menü, masonry, galeri) buraya taşındı ve
 * düzeltildi; ayrıca iletişim formu gönderimi ve mobil menü kapanması eklendi.
 * CSP gereği satır içi (inline) script kullanılmaz.
 */
(function () {
  "use strict";

  // ---------- Kaydırma animasyonları ----------
  window.addEventListener("load", function () {
    if (window.AOS) {
      AOS.init({
        anchorPlacement: "top-left",
        duration: 600,
        easing: "ease-in-out",
        once: true,
        mirror: false,
        disable: "mobile"
      });
    }
  });

  // ---------- Kaydırınca sabitlenen menü ve "yukarı çık" butonu ----------
  var navbar = document.getElementById("header-nav");
  var scrollTop = document.getElementById("scrolltop");

  function onScroll() {
    var scrolled = window.scrollY > 0;
    if (navbar) {
      navbar.classList.toggle("fixed-top", scrolled);
      navbar.classList.toggle("shadow-sm", scrolled);
      document.body.style.paddingTop = scrolled ? navbar.offsetHeight + "px" : "0px";
    }
    if (scrollTop) {
      scrollTop.style.visibility = scrolled ? "visible" : "hidden";
      scrollTop.style.opacity = scrolled ? 1 : 0;
    }
  }
  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  // ---------- Mobilde menüden bir bağlantıya tıklanınca menüyü kapat ----------
  var collapseEl = document.getElementById("navbarSupportedContent");
  if (collapseEl) {
    collapseEl.querySelectorAll(".nav-link").forEach(function (link) {
      link.addEventListener("click", function () {
        if (collapseEl.classList.contains("show") && window.bootstrap) {
          (bootstrap.Collapse.getInstance(collapseEl) || new bootstrap.Collapse(collapseEl, { toggle: false })).hide();
        }
      });
    });
  }

  // ---------- Portfolyo: masonry ızgara ----------
  var grid = document.querySelector(".grid");
  if (grid && !grid.classList.contains("grid-centered") && window.imagesLoaded && window.Masonry) {
    imagesLoaded(grid, function () {
      new Masonry(grid, { itemSelector: ".grid-item", percentPosition: true, horizontalOrder: true });
    });
  }

  // ---------- Portfolyo: proje detay penceresi (aynı sayfada, modal) ----------
  // Tüm metinler textContent ile yazılır (HTML olarak yorumlanmaz). Yalnızca site içi yollar ve http(s) adresleri kabul edilir (javascript: vb. engellenir).
  function safeUrl(value, allowRelative) {
    if (!value) return null;
    var url = String(value).trim();
    if (allowRelative && url.charAt(0) === "/" && url.charAt(1) !== "/") return url;
    return /^https?:\/\//i.test(url) ? url : null;
  }

  var modalEl = document.getElementById("portfolio-modal");
  if (modalEl && window.bootstrap) {
    // Şablondaki Bootstrap 5.0.1'de getOrCreateInstance yok (5.1'de geldi).
    var modal = bootstrap.Modal.getInstance(modalEl) || new bootstrap.Modal(modalEl);
    var field = function (name) { return modalEl.querySelector('[data-field="' + name + '"]'); };
    var current = null;

    function showImage(index) {
      if (!current || !current.images.length) return;
      var image = current.images[index];
      var img = field("image");
      img.src = image.src;
      img.alt = image.caption || current.name || "";
      img.dataset.index = index;
      field("caption").textContent = current.images.length > 1 ? image.caption || "" : "";
      field("thumbs").querySelectorAll("button").forEach(function (thumb, i) {
        thumb.classList.toggle("active", i === index);
        thumb.setAttribute("aria-pressed", i === index ? "true" : "false");
      });
    }

    function setLink(name, url) {
      var link = field(name);
      var safe = safeUrl(url, false);
      link.classList.toggle("d-none", !safe);
      if (safe) link.href = safe; else link.removeAttribute("href");
    }

    function openProject(figure) {
      var data;
      try {
        data = JSON.parse(figure.dataset.project);
      } catch (e) {
        return;
      }
      data.images = (data.images || []).filter(function (i) { return safeUrl(i.src, true); });
      current = data;

      field("platform").textContent = data.platform || "";
      modalEl.querySelector("#portfolio-modal-title").textContent = data.name || "";
      field("description").textContent = data.description || "";
      setLink("projectUrl", data.projectUrl);
      setLink("sourceUrl", data.sourceUrl);

      var thumbs = field("thumbs");
      thumbs.textContent = "";
      if (data.images.length > 1) {
        data.images.forEach(function (image, index) {
          var thumb = document.createElement("button");
          thumb.type = "button";
          thumb.className = "portfolio-thumb";
          thumb.setAttribute("aria-label", "Show image " + (index + 1) + ": " + (image.caption || ""));
          var img = document.createElement("img");
          img.src = image.src;
          img.alt = "";
          img.loading = "lazy";
          thumb.appendChild(img);
          thumb.addEventListener("click", function () { showImage(index); });
          thumbs.appendChild(thumb);
        });
      }
      showImage(0);
      modal.show();
    }

    // Kartın herhangi bir yerine (görsel veya açıklama katmanı) tıklanınca pencere açılır.
    document.querySelectorAll(".portfolio-item[data-project]").forEach(function (figure) {
      figure.addEventListener("click", function (event) {
        if (event.target.closest("a")) return;
        event.preventDefault();
        openProject(figure);
      });
    });

    // Pencere kapanınca büyük görseli boşalt (bir sonraki projede eski görsel bir an görünmesin).
    modalEl.addEventListener("hidden.bs.modal", function () {
      field("image").removeAttribute("src");
      current = null;
    });
  }

  // ---------- İletişim formu (sayfa yenilenmeden gönderim) ----------
  var form = document.getElementById("contact-form");
  if (form && window.fetch && window.FormData) {
    var statusBox = document.getElementById("contact-status");
    var submitButton = form.querySelector("button[type=submit]");
    var spinner = submitButton ? submitButton.querySelector(".spinner-border") : null;

    function showStatus(success, message) {
      statusBox.textContent = message;
      statusBox.classList.remove("d-none", "alert-success", "alert-danger");
      statusBox.classList.add(success ? "alert-success" : "alert-danger");
    }

    function setBusy(busy) {
      if (!submitButton) return;
      submitButton.disabled = busy;
      if (spinner) spinner.classList.toggle("d-none", !busy);
    }

    form.addEventListener("submit", function (event) {
      event.preventDefault();

      if (!form.checkValidity()) {
        form.classList.add("was-validated");
        showStatus(false, "Please fill in the required fields correctly.");
        return;
      }

      setBusy(true);
      fetch(form.action, {
        method: "POST",
        body: new FormData(form),
        headers: { "X-Requested-With": "fetch" },
        credentials: "same-origin"
      })
        .then(function (response) {
          if (response.status === 429) {
            return { success: false, message: "You have sent too many messages. Please try again later." };
          }
          var type = response.headers.get("content-type") || "";
          if (type.indexOf("application/json") === -1) {
            return { success: false, message: "Your message could not be sent. Please refresh the page and try again." };
          }
          return response.json();
        })
        .then(function (result) {
          showStatus(result.success, result.message);
          if (result.success) {
            form.reset();
            form.classList.remove("was-validated");
          }
        })
        .catch(function () {
          showStatus(false, "Connection error. Please try again.");
        })
        .finally(function () {
          setBusy(false);
        });
    });
  }
})();
