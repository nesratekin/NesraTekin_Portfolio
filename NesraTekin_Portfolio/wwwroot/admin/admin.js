/*
 * Admin paneli yardımcıları (CSP gereği satır içi script yerine bu dosya kullanılır).
 *  - data-confirm niteliği olan formlarda silme onayı
 *  - Görsel seçilince önizleme
 *  - Gönderilen formda butonların tekrar tıklanmasını engelleme
 */
(function () {
  "use strict";

  document.querySelectorAll("form[data-confirm]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
      if (!window.confirm(form.getAttribute("data-confirm"))) {
        event.preventDefault();
        event.stopImmediatePropagation();
      }
    });
  });

  document.querySelectorAll("input[type=file][data-image-preview]").forEach(function (input) {
    input.addEventListener("change", function () {
      var preview = document.querySelector('img[data-preview-for="' + input.getAttribute("data-image-preview") + '"]');
      var file = input.files && input.files[0];
      if (!preview || !file || file.type.indexOf("image/") !== 0) return;

      var reader = new FileReader();
      reader.onload = function (e) {
        preview.src = e.target.result;
        preview.classList.remove("d-none");
        var empty = preview.parentElement.querySelector(".no-image");
        if (empty) empty.remove();
      };
      reader.readAsDataURL(file);
    });
  });

  document.querySelectorAll("form").forEach(function (form) {
    form.addEventListener("submit", function (event) {
      if (event.defaultPrevented) return;
      form.querySelectorAll("button[type=submit]").forEach(function (button) {
        // Aynı formun çift gönderilmesini önle
        window.setTimeout(function () { button.disabled = true; }, 0);
      });
    });
  });
})();
