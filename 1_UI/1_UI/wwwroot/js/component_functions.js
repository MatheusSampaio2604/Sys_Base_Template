/**
 * Opens a modal dialog with the given title, HTML content, and optional primary and secondary actions.
 * @param {any} title
 * @param {any} htmlContent
 * @param {any} primaryText
 * @param {any} primaryAction
 * @param {any} secondaryText
 * @param {any} secondaryAction
 */
function openModal(title, htmlContent, primaryText = null, primaryAction = null, secondaryText = null, secondaryAction = null) {
    let contentFetch = `title=${encodeURIComponent(title)}&content=${encodeURIComponent(htmlContent)}`;
    if (primaryText)
        contentFetch += `&primaryText=${encodeURIComponent(primaryText)}`;
    if (primaryAction)
        contentFetch += `&primaryAction=${encodeURIComponent(primaryAction)}`;
    if (secondaryText)
        contentFetch += `&secondaryText=${encodeURIComponent(secondaryText)}`;
    if (secondaryAction)
        contentFetch += `&secondaryAction=${encodeURIComponent(secondaryAction)}`;

    fetch(`/modal/load?${contentFetch}`)
        .then(res => res.text())
        .then(html => {
            document.getElementById("modal-container").innerHTML = html;

            const modal = new bootstrap.Modal(document.getElementById('globalModal'));
            modal.show();
        });
}

/**
 * Displays a confirmation dialog with the given title, message, and action to perform on confirmation.
 * @param {any} title
 * @param {any} message
 * @param {any} actionJs
 */
function confirmDialog(title, message, actionJs) {

    const url = `/confirm/load?title=${encodeURIComponent(title)}&message=${encodeURIComponent(message)}&actionJs=${encodeURIComponent(actionJs)}`;

    fetch(url)
        .then(res => res.text())
        .then(html => {
            document.getElementById('confirm-container').innerHTML = html;
            new bootstrap.Modal(document.getElementById('confirmDialog')).show();
        });
}

/**
 * Periodically refreshes the multi-server status component.
 * @param {any} intervalMs
 */
function refreshMultiServerStatus(intervalMs = 4000) {
    const container = document.getElementById("health-check-component");

    async function refresh() {
        const html = await fetch("/Health/status/multi").then(r => r.text());
        container.innerHTML = html;
    }

    refresh();
    setInterval(refresh, intervalMs);
}

//refreshMultiServerStatus(5000);