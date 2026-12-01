const menuButton = document.querySelector(".menu-toggle");
const nav = document.querySelector(".main-nav");

menuButton.addEventListener("click", () => {
  const isOpen = nav.classList.toggle("open");
  menuButton.setAttribute("aria-expanded", String(isOpen));
  menuButton.textContent = isOpen ? "✕" : "☰";
});

nav.querySelectorAll("a").forEach(link => {
  link.addEventListener("click", () => {
    nav.classList.remove("open");
    menuButton.setAttribute("aria-expanded", "false");
    menuButton.textContent = "☰";
  });
});

// Carrusel de capturas: avanza una imagen por interacción.
const track = document.querySelector(".gallery-track");
const slides = [...document.querySelectorAll(".gallery-slide")];
const prevButton = document.querySelector(".gallery-arrow.prev");
const nextButton = document.querySelector(".gallery-arrow.next");
const dotsContainer = document.querySelector(".gallery-dots");
const count = document.querySelector(".gallery-count");
let currentIndex = 0;

slides.forEach((_, index) => {
  const dot = document.createElement("button");
  dot.className = "gallery-dot";
  dot.type = "button";
  dot.setAttribute("aria-label", `Mostrar imagen ${index + 1}`);
  dot.addEventListener("click", () => goToSlide(index));
  dotsContainer.appendChild(dot);
});

function visibleSlides() {
  return window.matchMedia("(max-width: 640px)").matches ? 1 : 2;
}
function goToSlide(index) {
  const maxIndex = Math.max(0, slides.length - visibleSlides());
  currentIndex = Math.min(Math.max(index, 0), maxIndex);
  const slideWidth = slides[0].getBoundingClientRect().width;
  const gap = parseFloat(getComputedStyle(track).gap) || 0;
  track.style.transform = `translateX(-${currentIndex * (slideWidth + gap)}px)`;
  [...dotsContainer.children].forEach((dot, i) => dot.classList.toggle("active", i === currentIndex));
  count.textContent = `${String(currentIndex + 1).padStart(2, "0")} / ${String(slides.length).padStart(2, "0")}`;
}
prevButton.addEventListener("click", () => goToSlide(currentIndex - 1));
nextButton.addEventListener("click", () => {
  const maxIndex = Math.max(0, slides.length - visibleSlides());
  goToSlide(currentIndex >= maxIndex ? 0 : currentIndex + 1);
});
window.addEventListener("resize", () => goToSlide(currentIndex));
goToSlide(0);

document.getElementById("year").textContent = new Date().getFullYear();
