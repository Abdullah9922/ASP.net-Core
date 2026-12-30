// Shared toast notifications for Admin CRUD pages.
// Usage: load this file, make sure the page has <div id="toasts">, then call
// showToast(message) or showToast(message, true) for an error toast.
// Styles: css/crud-toast.css (animations) + Tailwind classes below.
(function () {
    'use strict';

    var reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    var SVG_CHECK = '<svg class="h-4 w-4 text-green-600" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path></svg>';
    var SVG_X = '<svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>';

    // Small helper shared by the CRUD scripts: escape text before putting it in innerHTML.
    window.escapeHtml = function (s) {
        return String(s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    };

    window.showToast = function (message, isError) {
        var container = document.getElementById('toasts');
        if (!container) return;

        var el = document.createElement('div');
        el.className = 'toast-in flex w-80 items-start rounded-lg border border-gray-100 bg-white py-3 pl-4 pr-2 shadow-lg';
        el.setAttribute('role', 'status');
        el.innerHTML = '<span class="inline-flex h-6 w-6 flex-shrink-0 items-center justify-center rounded-full ' + (isError ? 'bg-red-100' : 'bg-green-100') + '">' + (isError ? SVG_X : SVG_CHECK) + '</span>' +
            '<p class="ml-3 flex-1 text-sm text-gray-700">' + window.escapeHtml(message) + '</p>' +
            '<button type="button" class="-mr-1 ml-2 inline-flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-md text-gray-400 hover:bg-gray-100 hover:text-gray-600" aria-label="Dismiss">' + SVG_X + '</button>';
        container.appendChild(el);

        var timer = setTimeout(dismiss, 5000);
        function dismiss() {
            clearTimeout(timer);
            el.classList.remove('toast-in'); el.classList.add('toast-out');
            setTimeout(function () { el.remove(); }, reduceMotion ? 0 : 200);
        }
        el.querySelector('button').addEventListener('click', dismiss);
    };
})();
