// Manejo del foco de la ventana de confirmacion. (R-68)
let anterior = null;
let atrapar = null;

const FOCALIZABLES = 'button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

// Al abrir: recuerda quien tenia el foco, lo mueve al boton marcado (o al primer boton)
// y mantiene el Tab dentro de la ventana mientras este abierta.
export function abrir(dialogo) {
    anterior = document.activeElement;

    const destino = dialogo.querySelector('[data-foco-inicial]') ?? dialogo.querySelector('button');
    destino?.focus();

    atrapar = (evento) => {
        if (evento.key !== 'Tab') return;

        const elementos = [...dialogo.querySelectorAll(FOCALIZABLES)];
        if (elementos.length === 0) return;

        const primero = elementos[0];
        const ultimo = elementos[elementos.length - 1];

        // Del ultimo avanza al primero; del primero retrocede al ultimo; fuera de la ventana entra a ella
        if (evento.shiftKey && (document.activeElement === primero || !dialogo.contains(document.activeElement))) {
            evento.preventDefault();
            ultimo.focus();
        } else if (!evento.shiftKey && (document.activeElement === ultimo || !dialogo.contains(document.activeElement))) {
            evento.preventDefault();
            primero.focus();
        }
    };
    document.addEventListener('keydown', atrapar);
}

// Al cerrar: el foco vuelve a quien abrio. Si ese elemento ya no existe
// (por ejemplo, la fila que se elimino), pasa al contenido principal.
export function cerrar() {
    if (atrapar) {
        document.removeEventListener('keydown', atrapar);
        atrapar = null;
    }

    if (anterior && anterior !== document.body && document.contains(anterior)) {
        anterior.focus();
    } else {
        document.querySelector('main')?.focus();
    }
    anterior = null;
}
