(function () {
  function closeAll(except) {
    document.querySelectorAll(".custom-select.is-open").forEach(item => {
      if (item !== except) item.classList.remove("is-open");
    });
  }

  window.MeetingRoomUi = window.MeetingRoomUi || {};
  window.MeetingRoomUi.closeCustomSelects = closeAll;

  function enhance(select) {
    if (select.dataset.enhancedReady === "true") return;
    select.dataset.enhancedReady = "true";
    select.classList.add("native-select-hidden");

    const wrap = document.createElement("div");
    wrap.className = "custom-select";

    const button = document.createElement("button");
    button.type = "button";
    button.className = "custom-select-trigger";

    const text = document.createElement("span");
    text.className = "custom-select-text";

    const arrow = document.createElement("span");
    arrow.className = "custom-select-arrow";

    const menu = document.createElement("div");
    menu.className = "custom-select-menu";

    button.append(text, arrow);
    wrap.append(button, menu);
    select.insertAdjacentElement("afterend", wrap);

    function syncText() {
      text.textContent = select.options[select.selectedIndex]?.text || "请选择";
    }

    function render() {
      menu.innerHTML = "";
      Array.from(select.options).forEach((option, index) => {
        const item = document.createElement("button");
        item.type = "button";
        item.className = "custom-select-option";
        item.textContent = option.text;
        item.dataset.value = option.value;
        if (index === select.selectedIndex) item.classList.add("active");
        item.addEventListener("click", event => {
          event.stopPropagation();
          select.selectedIndex = index;
          select.dispatchEvent(new Event("change", { bubbles: true }));
          syncText();
          render();
          wrap.classList.remove("is-open");
        });
        menu.appendChild(item);
      });
    }

    button.addEventListener("click", event => {
      event.stopPropagation();
      const shouldOpen = !wrap.classList.contains("is-open");
      closeAll(wrap);
      window.MeetingRoomUi.closeDatePickers?.();
      wrap.classList.toggle("is-open", shouldOpen);
    });

    select.addEventListener("change", () => {
      syncText();
      render();
    });

    syncText();
    render();
  }

  document.querySelectorAll("select[data-enhanced-select]").forEach(enhance);
  document.addEventListener("pointerdown", event => {
    if (!(event.target instanceof HTMLElement)) return;
    if (!event.target.closest(".custom-select")) closeAll();
  }, true);
  document.addEventListener("keydown", event => {
    if (event.key === "Escape") closeAll();
  });
})();
