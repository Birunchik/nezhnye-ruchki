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

for (const form of document.querySelectorAll('.booking')) {
    const times = JSON.parse(document.querySelector('#times').textContent);
    const {masterId, slot} = form.elements;
    function updateTimes() {
        const slots = times[masterId.value] || [];
        slot.disabled = form.querySelector('.confirm').disabled = !slots.length;
        const empty = masterId.value && !slots.length;
        slot.replaceChildren(new Option(empty ? 'Нет мест на неделю' : 'Выберите время', ''));
        for (const value of slots) {
            const label = value.slice(8,10) + '.' + value.slice(5,7) + ' в ' + value.slice(11,16);
            slot.add(new Option(label, value));
        }
    }
    masterId.addEventListener('change', updateTimes);
    updateTimes();
}
for (const portrait of document.querySelectorAll('.portrait')) {
    const profile = document.getElementById(portrait.getAttribute('aria-controls'));
    portrait.onclick = () => profile.showModal();
    profile.onclick = event => {
        if (event.target !== profile) return;
        const rect = profile.getBoundingClientRect();
        if (event.clientX < rect.left || event.clientX > rect.right ||
            event.clientY < rect.top || event.clientY > rect.bottom) profile.close();
    };
}
