// Cierra el menú móvil tras seleccionar un enlace interno.
const menu = document.getElementById('menu');
menu.querySelectorAll('a[href^="#"]').forEach(enlace => {
  enlace.addEventListener('click', () => {
    if (window.innerWidth < 992 && menu.classList.contains('show')) {
      bootstrap.Collapse.getOrCreateInstance(menu, { toggle: false }).hide();
    }
  });
});
