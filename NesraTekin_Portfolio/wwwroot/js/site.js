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
          bootstrap.Collapse.getOrCreateInstance(collapseEl).hide();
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

  // ---------- Portfolyo: görsel galerisi ----------
  function escapeHtml(value) {
    var div = document.createElement("div");
    div.textContent = value == null ? "" : String(value);
    return div.innerHTML;
  }

  document.querySelectorAll(".portfolio-open[data-gallery]").forEach(function (button) {
    button.addEventListener("click", function (event) {
      event.preventDefault();
      if (!window.BigPicture) return;
      var items;
      try {
        items = JSON.parse(button.dataset.gallery);
      } catch (e) {
        return;
      }
      // Açıklamalar HTML olarak yorumlanmasın (XSS koruması)
      var gallery = items.map(function (item) {
        return { src: item.src, caption: escapeHtml(item.caption) };
      });
      BigPicture({ el: button.querySelector("img") || button, gallery: gallery, position: 0 });
    });
  });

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
