// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const init = [];


/**
 * Registra funções para executar após DOM ready (async seguro)
 */
export function onReady(fn) {
    init.push(fn);
}

let s = false;
document.addEventListener('DOMContentLoaded', async () => {
    if (s) return;
    s = true;

    for (const fn of init) {
        try {
            await fn();
        } catch (err) {
            console.error('Erro no initializer', fn, err);
        }
    }

    console.log('initializers iniciados');

});


/**
 * Inicialização de libs globais
 * Exemplo: Bootstrap tooltips
 */
//onReady(() => {
//    document.querySelectorAll('[data-bs-toggle="tooltip"]')
//        .forEach(el => new bootstrap.Tooltip(el));

//    console.log('Bootstrap tooltips iniciados');
//});

