mergeInto(LibraryManager.library, {
  // Paylaşılabilir sonuç (2026-12-07): metni tarayıcının panosuna yazar. navigator.clipboard yoksa ya da reddederse
  // gizli bir metin kutusuyla execCommand('copy') denenir. Başarıyı döndüremez (zaman uyumsuz); 1 = denendi.
  GlobleCopyText: function (pointer) {
    var text = UTF8ToString(pointer);
    function fallback() {
      try {
        var area = document.createElement('textarea');
        area.value = text;
        area.setAttribute('readonly', '');
        area.style.position = 'fixed';
        area.style.left = '-9999px';
        document.body.appendChild(area);
        area.select();
        document.execCommand('copy');
        document.body.removeChild(area);
      } catch (e) {}
    }
    try {
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(text).catch(fallback);
      } else {
        fallback();
      }
    } catch (e) {
      fallback();
    }
    return 1;
  }
});
