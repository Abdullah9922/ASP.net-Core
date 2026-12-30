// Shared remote Tabulator engine for Admin CRUD list pages (Categories, Products, ...).
// Load order on a list page: crud/toast.js, then this file, then a small entity
// config file (e.g. crud/categories-index.js) which calls initCrudTable(config).
//
// Expected markup ids (copy from the Categories Index view):
//   #search, #status-filter, #toolbar-default, #toolbar-bulk, #selected-count,
//   #clear-selection, #row-menu (with [data-action] items), #confirm-delete dialog,
//   #toasts, plus the table mounting <div class="crud-table">.
//
// The server endpoint must be remote-paging ready: it receives
// page/size/sort/q/visibility and returns { data, last_page, last_row, stats }.
(function () {
    'use strict';

    var $ = function (sel, ctx) { return (ctx || document).querySelector(sel); };
    var $$ = function (sel, ctx) { return Array.prototype.slice.call((ctx || document).querySelectorAll(sel)); };
    var reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    var PAGE_SIZES = [10, 20, 50, 100];
    var DEFAULT_PAGE_SIZE = 20;

    // ---- icons (Heroicons outline, the same set the sidebar uses) -----------
    function icon(d, cls) {
        return '<svg class="' + cls + '" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" aria-hidden="true"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="' + d + '"></path></svg>';
    }
    var CHECK = 'form-checkbox h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500';
    var ICON_BTN = 'inline-flex h-8 w-8 items-center justify-center rounded-md text-gray-400 hover:bg-gray-100 hover:text-gray-700 focus:outline-none focus:ring-2 focus:ring-blue-500';
    var BTN_SECONDARY = 'inline-flex items-center rounded-md border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-700 shadow-sm hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2';

    // Formatters an entity config file can reuse in its column definitions.
    // `table` is set by initCrudTable below before any formatter runs.
    var table = null;
    var config = null;

    function pageRows() {                       // the rows rendered on the current page
        return $$('.tabulator-tableholder .tabulator-row', config.target).map(function (el) { return table.getRow(el); }).filter(Boolean);
    }

    window.CrudTableHelpers = {
        icon: icon,
        escapeHtml: function (s) { return window.escapeHtml(s); },

        checkboxFormatter: function (cell) {
            var row = cell.getRow(), input = document.createElement('input');
            input.type = 'checkbox';
            input.className = 'row-check ' + CHECK;
            input.setAttribute('aria-label', 'Select ' + row.getData().name);
            input.checked = row.isSelected();
            input.addEventListener('click', function (e) { e.stopPropagation(); }); // the checkbox alone selects, not the row's click handler
            input.addEventListener('change', function () { row.toggleSelect(); });
            return input;
        },

        selectAllFormatter: function () {
            var input = document.createElement('input');
            input.type = 'checkbox';
            input.id = 'select-all';
            input.className = CHECK;
            input.setAttribute('aria-label', 'Select all ' + config.entityLabelPlural + ' on this page');
            input.addEventListener('change', function () {
                var rows = pageRows();
                if (!rows.length) return;
                if (rows.every(function (r) { return r.isSelected(); })) table.deselectRow(rows); else table.selectRow(rows);
            });
            return input;
        },

        statusFormatter: function (cell) {
            var visible = cell.getValue() === 'visible';
            return '<span class="status-badge inline-flex px-2 py-1 text-xs font-medium rounded-full ' + (visible ? 'bg-green-100 text-green-800' : 'bg-gray-100 text-gray-600') + '">' + (visible ? 'Visible' : 'Hidden') + '</span>';
        },

        updatedFormatter: function (cell) {
            return '<span class="text-sm text-gray-500">' + window.escapeHtml(cell.getData().updated) + '</span>';
        },

        actionsFormatter: function (cell) {
            return '<button type="button" class="row-menu ' + ICON_BTN + '" aria-haspopup="menu" aria-label="Actions for ' + window.escapeHtml(cell.getData().name) + '">' + icon('M12 5v.01M12 12v.01M12 19v.01', 'h-5 w-5') + '</button>';
        }
    };

    window.initCrudTable = function (cfg) {
        config = cfg;
        var target = cfg.target;
        var search = $('#search');
        var statusFilter = $('#status-filter');
        var toolbarDefault = $('#toolbar-default');
        var toolbarBulk = $('#toolbar-bulk');
        var selectedCount = $('#selected-count');
        var menu = $('#row-menu');
        var dialog = $('#confirm-delete');
        var main = document.querySelector('main');
        var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        var antiForgeryToken = tokenInput ? tokenInput.value : '';

        if (!window.Tabulator) {
            target.innerHTML = '<p class="p-4 text-sm text-gray-500">The table could not be loaded. Check your connection and reload the page.</p>';
            return;
        }

        // One-time messages set by the server after Create/Edit/Delete (TempData,
        // rendered by the view into data attributes on the table element).
        if (target.dataset.successMessage) window.showToast(target.dataset.successMessage);
        if (target.dataset.errorMessage) window.showToast(target.dataset.errorMessage, true);

        // ---- state that lives in the URL ----------------------------------------
        // ?q=gam&visibility=hidden&sort=products&order=desc&page=2&per_page=10
        var params = new URLSearchParams(window.location.search);
        var state = {
            q: params.get('q') || '',
            visibility: ['visible', 'hidden'].indexOf(params.get('visibility')) !== -1 ? params.get('visibility') : 'all',
            page: Math.max(1, parseInt(params.get('page'), 10) || 1),
            perPage: PAGE_SIZES.indexOf(Number(params.get('per_page'))) !== -1 ? Number(params.get('per_page')) : DEFAULT_PAGE_SIZE
        };
        var sortFields = cfg.sortFields || {};
        var initialSort = sortFields[params.get('sort')] ? [{ column: sortFields[params.get('sort')], dir: params.get('order') === 'desc' ? 'desc' : 'asc' }] : [];
        if (search) search.value = state.q;
        if (statusFilter) statusFilter.value = state.visibility;

        var userPaging = false;     // a page change the user asked for (scroll back to the top after it)
        var userSort = false;       // a sort the user asked for (returns to page 1)
        var ready = false;          // Tabulator is built: its API and the URL are safe to touch

        // ---- server calls ---------------------------------------------------------
        // POST ids + the antiforgery token to a JSON action; throws Error(message) on failure.
        function postIds(url, ids, extra) {
            var body = new FormData();
            ids.forEach(function (id) { body.append('ids', id); });
            Object.keys(extra || {}).forEach(function (key) { body.append(key, extra[key]); });
            if (antiForgeryToken) body.append('__RequestVerificationToken', antiForgeryToken);

            return fetch(url, { method: 'POST', body: body }).then(function (response) {
                return response.json().then(function (data) {
                    if (!response.ok || data.success === false)
                        throw new Error(data.message || 'Something went wrong. Please try again.');
                    return data;
                });
            });
        }

        // Ask Tabulator to load data again from the server (first page).
        function reloadTable() {
            table.deselectRow();
            if (table.getPage() > 1) table.setPage(1);
            else table.replaceData();
        }

        function deleteRows(rows) {
            var ids = rows.map(function (r) { return r.getData().id; });
            postIds(cfg.deleteURL, ids)
                .then(function (data) { window.showToast(data.message); reloadTable(); })
                .catch(function (err) { window.showToast(err.message, true); });
        }

        // ---- delete confirmation -------------------------------------------------
        var pendingDelete = [];
        dialog.addEventListener('close', function () {
            // `close` is dispatched asynchronously: if the dialog has been reopened since, this event is
            // stale (e.g. Cancel, then straight into another delete) and must not touch the new request.
            if (dialog.open) return;
            if (dialog.returnValue === 'confirm' && pendingDelete.length) deleteRows(pendingDelete);
            pendingDelete = [];
            dialog.returnValue = '';
        });
        function askDelete(rows) {
            if (!rows.length) return;
            pendingDelete = rows;
            $('#delete-title').textContent = rows.length === 1
                ? 'Delete ' + cfg.entityLabel + '?'
                : 'Delete ' + rows.length + ' ' + cfg.entityLabelPlural + '?';
            $('#delete-message').textContent = cfg.deleteMessage
                ? cfg.deleteMessage(rows)
                : rows.length === 1
                    ? 'Delete \u201C' + rows[0].getData().name + '\u201D? This cannot be undone.'
                    : rows.length + ' ' + cfg.entityLabelPlural + ' will be deleted. This cannot be undone.';
            dialog.showModal();
        }

        // ---- row actions menu (fixed, so the table can never clip it) -----------
        var menuRow = null, menuButton = null;
        function placeMenu(btn) {
            var r = btn.getBoundingClientRect(), mw = menu.offsetWidth, mh = menu.offsetHeight;
            var left = Math.max(8, Math.min(r.right - mw, window.innerWidth - mw - 8));
            var top = r.bottom + 4;
            if (top + mh > window.innerHeight - 8) top = Math.max(8, r.top - mh - 4);
            menu.style.left = left + 'px';
            menu.style.top = top + 'px';
        }
        function openMenu(btn, row) {
            menuRow = row; menuButton = btn;
            var data = row.getData(), isHidden = data.status === 'hidden';
            $('[data-action="edit"]', menu).href = cfg.editUrlBase + encodeURIComponent(data.id);
            var toggle = $('[data-action="toggle-status"]', menu);
            $('span', toggle).textContent = isHidden ? 'Show' : 'Hide';
            $('.icon-hide', toggle).classList.toggle('hidden', isHidden);
            $('.icon-show', toggle).classList.toggle('hidden', !isHidden);
            menu.classList.remove('hidden');
            placeMenu(btn);
            btn.classList.add('bg-gray-100', 'text-gray-700');
            btn.setAttribute('aria-expanded', 'true');
            $('[data-action="edit"]', menu).focus();
        }
        function closeMenu(refocus) {
            if (menu.classList.contains('hidden')) return;
            menu.classList.add('hidden');
            if (menuButton) {
                menuButton.classList.remove('bg-gray-100', 'text-gray-700');
                menuButton.setAttribute('aria-expanded', 'false');
                if (refocus) menuButton.focus();
            }
            menuButton = null; menuRow = null;
        }
        menu.addEventListener('click', function (e) {
            var item = e.target.closest('[data-action]');
            if (!item || !menuRow) return;
            var row = menuRow, action = item.dataset.action;
            if (action === 'toggle-status') {
                var rowData = row.getData();
                closeMenu(true);
                postIds(cfg.visibilityURL, [rowData.id], { isVisible: rowData.status !== 'visible' })
                    .then(function (result) { window.showToast(result.message); reloadTable(); })
                    .catch(function (err) { window.showToast(err.message, true); });
            } else if (action === 'delete') {
                var rows = table.getSelectedRows();
                closeMenu(true); askDelete(rows.indexOf(row) !== -1 ? rows : [row]);
            } else {
                closeMenu(false); // the Edit link: let the browser navigate
            }
        });
        document.addEventListener('click', function (e) {
            if (!menu.classList.contains('hidden') && !menu.contains(e.target) && !e.target.closest('.row-menu')) closeMenu(false);
        });
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape') closeMenu(true); });
        // While the page or table scrolls, the menu follows its row; it closes once the row has scrolled away.
        function followMenu() {
            if (menu.classList.contains('hidden') || !menuButton) return;
            var r = menuButton.getBoundingClientRect();
            if (r.bottom < 0 || r.top > window.innerHeight) closeMenu(false); else placeMenu(menuButton);
        }
        if (main) main.addEventListener('scroll', followMenu, { passive: true });
        window.addEventListener('resize', function () { closeMenu(false); });

        // ---- filtering ---------------------------------------------------------
        // Filtering happens on the server (stored procedure). ajaxParams (below) sends
        // q + visibility with every request, so we only reload the table.
        function applyFilter() {
            state.q = search ? search.value : '';
            state.visibility = statusFilter ? statusFilter.value : 'all';
            reloadTable();
        }

        function sortElement(column, dir) {        // tristate: asc -> desc -> back to catalog order
            if (dir === 'asc') return icon('M5 15l7-7 7 7', 'sort-icon h-3.5 w-3.5');
            if (dir === 'desc') return icon('M19 9l-7 7-7-7', 'sort-icon h-3.5 w-3.5');
            return icon('M8 9l4-4 4 4M8 15l4 4 4-4', 'sort-icon h-3.5 w-3.5');
        }
        function paginationCounter(rowsOnPage, firstRow, page, totalRows) {
            // Tabulator passes the rows actually shown and the 1-based number of the first of them,
            // which stays right on a short last page (and under a filter) — unlike page × page size.
            if (!totalRows || !rowsOnPage) return 'No ' + cfg.entityLabelPlural + ' to show';
            return 'Showing ' + firstRow + '\u2013' + (firstRow + rowsOnPage - 1) + ' of ' + totalRows + ' ' + cfg.entityLabelPlural;
        }

        var EMPTY_STATE =
            '<div class="inline-flex h-12 w-12 items-center justify-center rounded-full bg-gray-100">' + icon('M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z', 'h-6 w-6 text-gray-400') + '</div>' +
            '<p class="mt-3 text-sm font-medium text-gray-800">No ' + cfg.entityLabelPlural + ' found</p>' +
            '<p class="mt-1 text-sm text-gray-500">Try a different search or clear the filters.</p>' +
            '<button type="button" id="clear-filters" class="mt-4 ' + BTN_SECONDARY + '">Clear filters</button>';

        table = new Tabulator(target, {
            // Remote data: Tabulator asks the server for one page at a time.
            // The server endpoint returns { data, last_page, last_row, stats }.
            ajaxURL: cfg.ajaxURL,
            ajaxParams: function () { return { q: state.q, visibility: state.visibility }; },
            ajaxResponse: function (url, params, response) {
                if (cfg.onStats) cfg.onStats(response.stats);
                if (response.error) window.showToast(response.error, true);
                return response;
            },
            sortMode: 'remote',
            index: 'id',
            layout: 'fitColumns',
            columnDefaults: { resizable: false },
            columns: cfg.columns,

            selectableRows: true,                     // click a row or its checkbox to select it; selection survives paging and sorting
            columnHeaderSortMulti: false,
            headerSortElement: sortElement,
            locale: 'en',                            // use these pager labels exactly, whatever the browser language

            pagination: true,
            paginationMode: 'remote',       // Tabulator 6: 'remote' belongs here, not in `pagination`
            paginationSize: state.perPage,
            paginationSizeSelector: PAGE_SIZES,
            paginationButtonCount: 5,
            paginationInitialPage: state.page,
            paginationCounter: paginationCounter,
            initialSort: initialSort,

            langs: {
                'en': {
                    pagination: {
                        page_size: 'Per page',
                        page_title: 'Page',
                        first: icon('M11 19l-7-7 7-7m8 14l-7-7 7-7', 'h-4 w-4'),
                        prev: icon('M15 19l-7-7 7-7', 'h-4 w-4'),
                        next: icon('M9 5l7 7-7 7', 'h-4 w-4'),
                        last: icon('M13 5l7 7-7 7M5 5l7 7-7 7', 'h-4 w-4'),
                        first_title: 'First page',
                        prev_title: 'Previous page',
                        next_title: 'Next page',
                        last_title: 'Last page'
                    }
                }
            },
            placeholder: EMPTY_STATE
        });

        // ---- view sync ---------------------------------------------------------
        window.crudTable = table;           // public hook: the Tabulator instance, for anyone who needs its API
        function syncSelection() {
            var rows = pageRows(), onPage = rows.filter(function (r) { return r.isSelected(); }).length;
            rows.forEach(function (r) { var c = $('.row-check', r.getElement()); if (c) c.checked = r.isSelected(); });
            var all = $('#select-all');
            if (all) { all.checked = rows.length > 0 && onPage === rows.length; all.indeterminate = onPage > 0 && onPage < rows.length; }
            var selected = table.getSelectedRows().length, bulk = selected > 0;
            if (toolbarDefault) toolbarDefault.classList.toggle('hidden', bulk);
            if (toolbarBulk) toolbarBulk.classList.toggle('hidden', !bulk);
            if (selectedCount) selectedCount.textContent = selected;
        }
        function syncUrl() {
            if (!ready) return;        // events fire during the build too; the URL is written once, at the end
            var p = new URLSearchParams();
            if (state.q) p.set('q', state.q);
            if (state.visibility !== 'all') p.set('visibility', state.visibility);
            var sorter = (table.getSorters() || [])[0];
            if (sorter) {
                var field = sorter.field || (sorter.column && sorter.column.getField());
                var urlSortFields = cfg.urlSortFields || {};
                p.set('sort', urlSortFields[field] || field);
                p.set('order', sorter.dir);
            }
            if (table.getPage() > 1) p.set('page', table.getPage());
            if (table.getPageSize() !== DEFAULT_PAGE_SIZE) p.set('per_page', table.getPageSize());
            var query = p.toString();
            try { history.replaceState(null, '', window.location.pathname + (query ? '?' + query : '')); } catch (err) { /* ignore */ }
        }
        function scrollToTable() {
            if (!main) return;
            var top = target.getBoundingClientRect().top - main.getBoundingClientRect().top + main.scrollTop - 24;
            if (top < main.scrollTop - 1) main.scrollTo({ top: top, behavior: reduceMotion ? 'auto' : 'smooth' });
        }

        // ---- table events ------------------------------------------------------
        table.on('rowSelectionChanged', syncSelection);
        table.on('dataSorted', function () {
            if (userSort) { userSort = false; table.setPage(1); }   // a new order is read from the top
            syncSelection(); syncUrl();
        });
        table.on('pageSizeChanged', function () { userPaging = true; syncUrl(); });
        table.on('pageLoaded', function () {
            if (userPaging) { userPaging = false; scrollToTable(); }
            syncSelection(); syncUrl();
        });
        // some re-renders change the state without their own event (e.g. stepping back a page after a
        // delete emptied the last one), so the URL is also re-synced after every render
        table.on('renderComplete', syncUrl);
        table.on('tableBuilt', function () {
            ready = true;
            syncSelection();
            syncUrl();
        });

        // ---- page events -------------------------------------------------------
        // Tabulator toggles a row on any click. Links and the actions button keep their own jobs.
        target.addEventListener('click', function (e) {
            if (e.target.closest('a.name')) { e.stopPropagation(); return; }
            if (e.target.closest('#clear-filters')) {
                if (search) search.value = '';
                if (statusFilter) statusFilter.value = 'all';
                applyFilter(); if (search) search.focus();
                return;
            }
            var btn = e.target.closest('.row-menu');
            if (!btn) return;
            e.stopPropagation();
            var row = table.getRow(btn.closest('.tabulator-row'));
            if (!menu.classList.contains('hidden') && menuButton === btn) closeMenu(true); else openMenu(btn, row);
        }, true);
        target.addEventListener('click', function (e) {
            if (e.target.closest('.tabulator-paginator')) userPaging = true;
            if (e.target.closest('.tabulator-col.tabulator-sortable')) userSort = true;
        }, true);
        target.addEventListener('change', function (e) {
            if (e.target.classList.contains('tabulator-page-size')) userPaging = true;
        }, true);
        target.addEventListener('scroll', followMenu, { passive: true }); // horizontal table scroll moves the menu's row

        if (search) {
            var searchTimer = null;
            search.addEventListener('input', function () {
                clearTimeout(searchTimer);
                searchTimer = setTimeout(applyFilter, 300);
            });
        }
        if (statusFilter) statusFilter.addEventListener('change', applyFilter);
        var clearSelection = $('#clear-selection');
        if (clearSelection) clearSelection.addEventListener('click', function () { table.deselectRow(); });
        $$('[data-bulk]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var rows = table.getSelectedRows(), action = btn.dataset.bulk;
                if (!rows.length) return;
                if (action === 'delete') { askDelete(rows); return; }
                var ids = rows.map(function (r) { return r.getData().id; });
                postIds(cfg.visibilityURL, ids, { isVisible: action === 'visible' })
                    .then(function (data) { window.showToast(data.message); reloadTable(); })
                    .catch(function (err) { window.showToast(err.message, true); });
            });
        });
    };
})();
