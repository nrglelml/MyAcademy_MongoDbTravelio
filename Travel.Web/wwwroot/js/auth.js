(function () {
    const eyeOn = '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7-11-7-11-7z"/><circle cx="12" cy="12" r="3"/></svg>';
    const eyeOff = '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg>';

    document.querySelectorAll(".toggle-eye").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var input = document.getElementById(btn.dataset.target);
            var showing = input.type === "text";
            input.type = showing ? "password" : "text";
            btn.innerHTML = showing ? eyeOn : eyeOff;
        });
    });

    // Şifre güç göstergesi (sadece kayıt sayfasında var)
    var pw = document.getElementById("Password");
    var wrap = document.getElementById("strengthWrap");
    if (!pw || !wrap) return;

    var bars = wrap.querySelectorAll("i");
    var label = document.getElementById("strengthLabel");
    var colors = ["#d98b7d", "#e0a83d", "#0fa3a3"];
    var labels = ["Zayıf", "Orta", "Güçlü"];

    function score(v) {
        var s = 0;
        if (v.length >= 8) s++;
        if (/[A-Z]/.test(v) && /[a-z]/.test(v)) s++;
        if (/\d/.test(v) && /[^A-Za-z0-9]/.test(v)) s++;
        else if (/\d/.test(v)) s = Math.max(s, 1);
        return Math.min(s, 3);
    }

    pw.addEventListener("input", function () {
        var v = pw.value;
        if (!v) { wrap.style.display = "none"; return; }
        wrap.style.display = "flex";
        var s = score(v);
        bars.forEach(function (b, i) { b.style.background = i < s ? colors[s - 1] : "var(--line)"; });
        label.textContent = s > 0 ? labels[s - 1] : "";
        label.style.color = s > 0 ? colors[s - 1] : "var(--muted)";
    });
})();