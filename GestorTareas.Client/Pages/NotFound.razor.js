// Regresa a la página anterior; si no hay historial, va al inicio.
export function volver() {
    if (history.length > 1) {
        history.back();
    } else {
        location.assign(document.baseURI);
    }
}

const CURVA = 'cubic-bezier(0.32, 0.72, 0, 1)';

// Permite arrastrar la tarjeta hasta "Hechas". La casilla hace lo mismo sin arrastrar.
export function activar(tablero, dotnet) {
    const tarjeta = tablero.querySelector('.arrastrable');
    const casilla = tarjeta.querySelector('.casilla');
    const destino = tablero.querySelector('.destino');
    const sinMovimiento = matchMedia('(prefers-reduced-motion: reduce)');

    let arrastre = null;
    let terminada = false;

    // Posición actual, incluso a mitad de una transición
    const posicion = () => {
        const m = new DOMMatrix(getComputedStyle(tarjeta).transform);
        return { x: m.m41, y: m.m42 };
    };

    const mover = (x, y, duracion, giro = 0, escala = 1) => {
        tarjeta.style.transition = duracion && !sinMovimiento.matches
            ? `transform ${duracion}ms ${CURVA}, box-shadow 160ms ease`
            : 'none';
        tarjeta.style.transform = `translate(${x}px, ${y}px) rotate(${giro}deg) scale(${escala})`;
    };

    // Cuánto falta, de centro a centro, para que la tarjeta quede en el destino
    const distancia = () => {
        const t = tarjeta.getBoundingClientRect();
        const d = destino.getBoundingClientRect();
        return {
            x: d.left + d.width / 2 - (t.left + t.width / 2),
            y: d.top + d.height / 2 - (t.top + t.height / 2)
        };
    };

    // Un empujoncito hacia "Hechas", una sola vez, para mostrar que se puede arrastrar
    let pista = null;
    if (!sinMovimiento.matches) {
        const falta = distancia();
        const largo = Math.hypot(falta.x, falta.y);
        const x = falta.x / largo * 28;
        const y = falta.y / largo * 28;
        pista = tarjeta.animate(
            [
                { transform: 'translate(0, 0) rotate(0deg)' },
                { transform: `translate(${x}px, ${y}px) rotate(2deg)`, offset: 0.4 },
                { transform: 'translate(0, 0) rotate(0deg)' }
            ],
            { delay: 1300, duration: 800, easing: 'cubic-bezier(0.77, 0, 0.175, 1)' });
    }

    const completar = (duracion) => {
        if (terminada) return;
        terminada = true;

        pista?.cancel();
        const actual = posicion();
        const falta = distancia();
        mover(actual.x + falta.x, actual.y + falta.y, duracion);
        tarjeta.classList.add('aterrizada');
        dotnet.invokeMethodAsync('Completar');
    };

    // detail === 0 significa teclado: sin animación
    casilla.addEventListener('click', e => completar(e.detail === 0 ? 0 : 450));

    tarjeta.addEventListener('pointerdown', e => {
        if (terminada || arrastre || e.button !== 0 || e.target.closest('.casilla')) return;

        const actual = posicion();
        pista?.cancel();
        mover(actual.x, actual.y, 0);
        tarjeta.setPointerCapture(e.pointerId);
        tarjeta.classList.add('levantada');
        arrastre = {
            id: e.pointerId,
            origenX: e.clientX - actual.x,
            origenY: e.clientY - actual.y,
            x: e.clientX, y: e.clientY, t: e.timeStamp,
            vx: 0, vy: 0
        };
    });

    tarjeta.addEventListener('pointermove', e => {
        if (arrastre?.id !== e.pointerId) return;

        const dt = Math.max(e.timeStamp - arrastre.t, 1);
        arrastre.vx = (e.clientX - arrastre.x) / dt;
        arrastre.vy = (e.clientY - arrastre.y) / dt;
        arrastre.x = e.clientX;
        arrastre.y = e.clientY;
        arrastre.t = e.timeStamp;
        // La tarjeta se inclina según la velocidad, como si tuviera peso
        const quieta = sinMovimiento.matches;
        const giro = quieta ? 0 : Math.max(-6, Math.min(6, arrastre.vx * 4));
        mover(e.clientX - arrastre.origenX, e.clientY - arrastre.origenY, 0, giro, quieta ? 1 : 1.04);

        // El destino se va encendiendo a medida que la tarjeta se acerca
        const falta = distancia();
        destino.style.setProperty('--cerca', Math.max(0, 1 - Math.hypot(falta.x, falta.y) / 320));
        destino.classList.toggle('encima', dentro(0, 0));
    });

    // ¿El centro de la tarjeta (más su impulso) cae en el destino?
    function dentro(impulsoX, impulsoY) {
        const t = tarjeta.getBoundingClientRect();
        const d = destino.getBoundingClientRect();
        const x = t.left + t.width / 2 + impulsoX;
        const y = t.top + t.height / 2 + impulsoY;
        const margen = 32;
        return x > d.left - margen && x < d.right + margen && y > d.top - margen && y < d.bottom + margen;
    }

    const soltar = e => {
        if (arrastre?.id !== e.pointerId) return;

        // Vale si se suelta encima, o si un lanzamiento rápido la llevaba hacia allí
        const quieto = e.timeStamp - arrastre.t > 80;
        const impulsoX = quieto ? 0 : arrastre.vx * 120;
        const impulsoY = quieto ? 0 : arrastre.vy * 120;
        const acierta = e.type === 'pointerup' && (dentro(0, 0) || dentro(impulsoX, impulsoY));

        arrastre = null;
        tarjeta.classList.remove('levantada');
        destino.classList.remove('encima');
        destino.style.removeProperty('--cerca');

        if (acierta) completar(300);
        else mover(0, 0, 400);
    };

    tarjeta.addEventListener('pointerup', soltar);
    tarjeta.addEventListener('pointercancel', soltar);
}
