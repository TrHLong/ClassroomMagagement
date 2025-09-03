document.addEventListener("DOMContentLoaded", () => {
  const counters = document.querySelectorAll("[data-counter]");
  counters.forEach((el) => {
    const target = parseInt(el.getAttribute("data-counter") || "0", 10);
    let current = 0;
    const step = Math.ceil(target / 60);
    const tick = () => {
      current = Math.min(target, current + step);
      el.textContent = current.toString();
      if (current < target) requestAnimationFrame(tick);
    };
    requestAnimationFrame(tick);
  });
});
