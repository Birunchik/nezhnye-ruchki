const fx = document.querySelector('#fx');
if (fx) {
    function pause(value) {
        document.body.classList.toggle('paused', value);
        fx.textContent = value ? '▶' : 'Ⅱ';
        fx.setAttribute('aria-label', value ? 'Включить эффекты' : 'Остановить эффекты');
    }
    pause(matchMedia('(prefers-reduced-motion: reduce)').matches);
    fx.onclick = () => pause(!document.body.classList.contains('paused'));
}
