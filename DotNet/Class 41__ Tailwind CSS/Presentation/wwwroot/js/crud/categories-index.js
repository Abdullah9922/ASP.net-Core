// Categories-only config for the shared CRUD table engine (crud/crud-table.js).
// Everything that is the same on every CRUD list page lives in the engine;
// this file holds only what is different for Categories: columns, URLs
// (read from data attributes on the table element in the view), labels,
// stat cards and the delete message. Copy this file for a future entity
// (e.g. products-index.js) and change only these parts.
document.addEventListener('DOMContentLoaded', function () {
    var target = document.getElementById('categories');
    if (!target) return;

    var helpers = window.CrudTableHelpers;
    var editUrlBase = target.dataset.editUrlBase;

    function nameFormatter(cell) {
        var d = cell.getData();
        return '<div class="leading-5"><a href="' + editUrlBase + encodeURIComponent(d.id) + '" class="name text-sm font-medium text-gray-800 hover:text-blue-600">' + window.escapeHtml(d.name) + '</a>' +
            '<span class="mt-0.5 block text-xs text-gray-500">' + window.escapeHtml(d.slug) + '</span></div>';
    }
    function productsFormatter(cell) {
        return '<span class="text-sm text-gray-700">' + Number(cell.getValue()).toLocaleString('en-US') + '</span>';
    }

    window.initCrudTable({
        target: target,
        ajaxURL: target.dataset.ajaxUrl,
        editUrlBase: editUrlBase,
        deleteURL: target.dataset.deleteUrl,
        visibilityURL: target.dataset.visibilityUrl,
        entityLabel: 'category',
        entityLabelPlural: 'categories',

        // fitColumns: columns with a width are fixed; the Name column has none, so it takes the remaining space
        columns: [
            { formatter: helpers.checkboxFormatter, titleFormatter: helpers.selectAllFormatter, headerSort: false, width: 52, minWidth: 52 },
            { title: 'Name', field: 'name', sorter: 'string', formatter: nameFormatter, headerSortTristate: true, minWidth: 220, variableHeight: true },   // two-line cell: let it size itself (a fixed height clips 1px)
            { title: 'Products', field: 'products', sorter: 'number', formatter: productsFormatter, headerSortTristate: true, width: 132, minWidth: 124 },
            { title: 'Status', field: 'status', sorter: 'string', formatter: helpers.statusFormatter, headerSortTristate: true, width: 110, minWidth: 104 },
            { title: 'Updated', field: 'updatedAgo', sorter: 'number', formatter: helpers.updatedFormatter, headerSortTristate: true, width: 130, minWidth: 120 },
            { title: '', field: 'actions', headerSort: false, formatter: helpers.actionsFormatter, hozAlign: 'right', width: 76, minWidth: 76 }
        ],

        sortFields: { name: 'name', products: 'products', status: 'status', updated: 'updatedAgo' },  // URL value -> data field
        urlSortFields: { updatedAgo: 'updated' },                                                       // data field -> URL value

        deleteMessage: function (rows) {
            return rows.length === 1
                ? 'Delete \u201C' + rows[0].getData().name + '\u201D? Its products won\u2019t be deleted. They\u2019ll be left without a category.'
                : 'Products in these categories won\u2019t be deleted. They\u2019ll be left without a category.';
        },

        // Stat cards come from the server response (stored procedure output totals),
        // not from the current page of rows.
        onStats: function (stats) {
            if (!stats) return;
            document.getElementById('stat-total').textContent = stats.total;
            document.getElementById('stat-products').textContent = Number(stats.products).toLocaleString('en-US');
            document.getElementById('stat-visible').textContent = stats.visible;
            document.getElementById('stat-hidden').textContent = stats.hidden;
        }
    });
});
