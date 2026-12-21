(() => { let mode = 'client'; 
    const $ = s => document.querySelector(s), f = $('#form'); 
    function setMode(m) { mode = m; $('#clientTab').classList.toggle('active', m === 'client'); $('#workerTab').classList.toggle('active', m === 'worker'); $('#clientField').hidden = m !== 'client'; $('#workerField').hidden = m !== 'worker';
         $('#registrationField').hidden = m !== 'worker';
         $('#clientField select').required = m === 'client';
         $('#workerField select').required = m === 'worker';
         $('#send').textContent = m === 'client' ? 'Enviar solicitação' : 'Cadastrar interesse profissional';
         $('#status').textContent = '' } 
         $('#clientTab').addEventListener('click', () => setMode('client'));
         $('#workerTab').addEventListener('click', () => setMode('worker'));
         document.querySelectorAll('[data-kind]').forEach(a => a.addEventListener('click', () => setMode(a.dataset.kind === 'profissional' ? 'worker' : 'client'))); 
         $('#menu').addEventListener('click', () => { 
        const n = $('#nav'); n.classList.toggle('open'); 
         $('#menu').setAttribute('aria-expanded', n.classList.contains('open')) });
         f.addEventListener('submit', e => { e.preventDefault(); if (!f.checkValidity()) { f.reportValidity(); 
            $('#status').textContent = 'Confira os campos obrigatórios'; 
            return } 
            $('#status').textContent = 'Formulário validado! Esta demonstração não envia dados; conecte um backend seguro para publicar.' });
            $('#chat').addEventListener('click', () => { 
            $('#chatpanel').classList.toggle('open');
            $('#chat').setAttribute('aria-expanded', 
            $('#chatpanel').classList.contains('open')) }); setMode('client') })();