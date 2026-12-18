// Cambia el tema (claro/oscuro) y lo recuerda en el navegador.
// El valor inicial lo fija el script de index.html antes de que la app pinte.
const CLAVE = 'gestortareas-tema';

export function obtener() {
    return document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
}

export function alternar() {
    const nuevo = obtener() === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', nuevo);
    try {
        localStorage.setItem(CLAVE, nuevo);
    } catch {
        // Sin almacenamiento disponible: el tema solo dura mientras la pagina este abierta
    }
    return nuevo;
}
