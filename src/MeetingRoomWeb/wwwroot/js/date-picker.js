(function () {
  const pad = value => String(value).padStart(2, "0");
  const toValue = date => `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
  const toLabel = date => `${date.getFullYear()}/${pad(date.getMonth() + 1)}/${pad(date.getDate())}`;
  const monthTitle = date => `${date.getFullYear()}年 ${date.getMonth() + 1}月`;

  function parseDate(value) {
    const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(value || "");
    if (!match) return new Date();
    return new Date(Number(match[1]), Number(match[2]) - 1, Number(match[3]));
  }

  function closeAll(except) {
    document.querySelectorAll("[data-date-picker].is-open").forEach(item => {
      if (item !== except) item.classList.remove("is-open");
    });
  }

  window.MeetingRoomUi = window.MeetingRoomUi || {};
  window.MeetingRoomUi.closeDatePickers = closeAll;

  document.querySelectorAll("[data-date-picker]").forEach(root => {
    const input = root.querySelector("[data-date-value]");
    const label = root.querySelector("[data-date-label]");
    const trigger = root.querySelector("[data-date-trigger]");
    const calendar = root.querySelector("[data-calendar]");
    let selected = parseDate(input.value);
    let visible = new Date(selected.getFullYear(), selected.getMonth(), 1);

    function close() {
      root.classList.remove("is-open");
    }

    function render() {
      const first = new Date(visible.getFullYear(), visible.getMonth(), 1);
      const startOffset = (first.getDay() + 6) % 7;
      const daysInMonth = new Date(visible.getFullYear(), visible.getMonth() + 1, 0).getDate();
      const cells = [];

      for (let i = 0; i < startOffset; i++) {
        cells.push("<span class=\"calendar-empty\"></span>");
      }

      for (let day = 1; day <= daysInMonth; day++) {
        const date = new Date(visible.getFullYear(), visible.getMonth(), day);
        const active = toValue(date) === toValue(selected) ? " active" : "";
        cells.push(`<button type="button" class="calendar-day${active}" data-day="${day}">${day}</button>`);
      }

      calendar.innerHTML = `
        <div class="calendar-head">
          <button type="button" class="calendar-nav" data-prev>‹</button>
          <strong>${monthTitle(visible)}</strong>
          <button type="button" class="calendar-nav" data-next>›</button>
        </div>
        <div class="calendar-weekdays">
          <span>一</span><span>二</span><span>三</span><span>四</span><span>五</span><span>六</span><span>日</span>
        </div>
        <div class="calendar-grid">${cells.join("")}</div>
      `;
    }

    trigger.addEventListener("click", event => {
      event.stopPropagation();
      const shouldOpen = !root.classList.contains("is-open");
      closeAll(root);
      window.MeetingRoomUi.closeCustomSelects?.();
      root.classList.toggle("is-open", shouldOpen);
      render();
    });

    calendar.addEventListener("click", event => {
      event.stopPropagation();
      const target = event.target;
      if (!(target instanceof HTMLElement)) return;

      if (target.matches("[data-prev]")) {
        visible = new Date(visible.getFullYear(), visible.getMonth() - 1, 1);
        render();
        return;
      }

      if (target.matches("[data-next]")) {
        visible = new Date(visible.getFullYear(), visible.getMonth() + 1, 1);
        render();
        return;
      }

      if (target.matches("[data-day]")) {
        selected = new Date(visible.getFullYear(), visible.getMonth(), Number(target.dataset.day));
        input.value = toValue(selected);
        label.textContent = toLabel(selected);
        close();
      }
    });

    document.addEventListener("pointerdown", event => {
      if (!(event.target instanceof HTMLElement)) return;
      if (!event.target.closest("[data-date-picker]")) close();
    }, true);
    document.addEventListener("keydown", event => {
      if (event.key === "Escape") close();
    });
    render();
  });
})();
