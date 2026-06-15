(function () {
  const content = document.querySelector(".content");
  if (!content) return;

  requestAnimationFrame(() => {
    content.classList.add("is-ready");
  });

  document.querySelectorAll(".nav-link").forEach(link => {
    link.addEventListener("click", event => {
      const href = link.getAttribute("href");
      if (!href || link.classList.contains("active") || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
        return;
      }

      event.preventDefault();
      content.classList.add("is-leaving");
      window.setTimeout(() => {
        window.location.href = href;
      }, 150);
    });
  });
})();
