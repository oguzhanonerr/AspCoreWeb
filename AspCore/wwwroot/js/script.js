const swiper = new Swiper(".head_slider", {
  loop: true,
  autoplay: {
    delay: 5000,
    disableOnInteraction: false,
  },
  speed: 1000,
  effect: 'fade',
});

document.querySelectorAll('[data-scroll-nav]').forEach(link => {
  link.addEventListener('click', function (e) {
    e.preventDefault();
    const index = this.getAttribute('data-scroll-nav');
    const target = document.querySelector(`[data-scroll-index="${index}"]`);
    if (target) {
      const offset = target.offsetTop;
      window.scrollTo({
        top: offset,
        behavior: 'smooth'
      });
    }
  });
});

window.addEventListener("scroll", function () {
  const navbar = document.querySelector("nav.navbar");
  if (window.scrollY > 50) {
    navbar.classList.add("scrolled");
  } else {
    navbar.classList.remove("scrolled");
  }

});
