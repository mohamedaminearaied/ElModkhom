/* El Modkhom UI helpers (no inline scripts, so the strict CSP stays valid) */
(function () {
  'use strict';

  // QR codes: <div class="qr" data-qr="https://...">
  document.querySelectorAll('[data-qr]').forEach(function (el) {
    try {
      var qr = qrcode(0, 'M');
      qr.addData(el.getAttribute('data-qr'));
      qr.make();
      el.innerHTML = qr.createSvgTag(5, 2);
    } catch (e) { el.textContent = ''; }
  });

  // Print buttons
  document.querySelectorAll('[data-print]').forEach(function (b) {
    b.addEventListener('click', function () { window.print(); });
  });

  // Filters start collapsed on small screens
  var wrap = document.querySelector('details.filters-wrap');
  if (wrap && window.matchMedia('(max-width: 980px)').matches) { wrap.removeAttribute('open'); }

  // Password strength meter
  document.querySelectorAll('[data-password]').forEach(function (input) {
    var meter = document.querySelector('[data-strength-for="' + input.id + '"] i');
    if (!meter) return;
    input.addEventListener('input', function () {
      var v = input.value, score = 0;
      if (v.length >= 8) score++;
      if (/[a-z]/.test(v) && /[A-Z]/.test(v)) score++;
      if (/\d/.test(v)) score++;
      if (/[^A-Za-z0-9]/.test(v) || v.length >= 12) score++;
      meter.style.width = (score * 25) + '%';
      meter.className = 's' + score;
    });
  });

  // Set builder: live count, sum, discount
  var form = document.querySelector('[data-set-form]');
  if (form) {
    var boxes = form.querySelectorAll('input[name="ids"]');
    var q = function (s) { return form.querySelector(s); };
    var update = function () {
      var count = 0, sum = 0;
      boxes.forEach(function (b) { if (b.checked) { count++; sum += parseFloat(b.getAttribute('data-price')) || 0; } });
      var rate = count >= 6 ? 0.15 : count >= 4 ? 0.12 : count >= 3 ? 0.10 : 0;
      var discount = Math.round(sum * rate * 100) / 100;
      q('[data-set-count]').textContent = count;
      q('[data-set-sum]').textContent = sum.toFixed(2) + ' TND';
      q('[data-set-discount]').textContent = '- ' + discount.toFixed(2) + ' TND' + (rate ? ' (' + Math.round(rate * 100) + '%)' : '');
      q('[data-set-total]').textContent = (sum - discount).toFixed(2) + ' TND';
      var ok = count >= 3 && count <= 8;
      q('[data-set-submit]').disabled = !ok;
      boxes.forEach(function (b) { if (!b.checked) b.disabled = count >= 8; });
    };
    boxes.forEach(function (b) { b.addEventListener('change', update); });
    update();
  }
})();
