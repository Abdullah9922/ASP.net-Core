// Shared Create/Edit form behaviour for Admin CRUD pages.
// Add data-crud-form to the <form> and load this file; each feature below
// wires itself up only when its elements exist, so pages with fewer fields
// (e.g. a Product form without slug/image) simply omit those elements.
//
// Optional form data attributes:
//   data-slug-locked="true"        existing slug does not auto-follow the name (Edit pages)
//   data-preview-base="..."        prefix shown by the live storefront preview
//   data-preview-fallback="..."    preview text when the slug/title is empty
//   data-status-field="IsVisible"  radio group name for Visible/Hidden (default IsVisible)
//   data-name-required="..." / data-slug-required="..."  empty-field messages
//
// Expected element ids when present: #name, #slug, #description, #preview-url,
// #preview-nav, #dirty-note, #image (+ #image-empty/#image-preview/#image-img/
// #image-file/#image-replace/#image-remove/#remove-image), and on Edit pages
// #delete-category + #confirm-delete dialog + #delete-form.
(function () {
    'use strict';

    var $ = function (sel, ctx) { return (ctx || document).querySelector(sel); };
    var $$ = function (sel, ctx) { return Array.prototype.slice.call((ctx || document).querySelectorAll(sel)); };

    document.addEventListener('DOMContentLoaded', function () {
        var form = document.querySelector('form[data-crud-form]');
        if (!form) return;

        var name = $('#name');
        var slug = $('#slug');
        var description = $('#description');
        var previewUrl = $('#preview-url');
        var previewNav = $('#preview-nav');
        var dirtyNote = $('#dirty-note');
        var statusField = form.dataset.statusField || 'IsVisible';
        var slugLocked = form.dataset.slugLocked === 'true';
        var slugTouched = slugLocked;

        function slugify(s) {
            return s.toLowerCase().trim().replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '');
        }
        function status() {
            var r = form.querySelector('input[name="' + statusField + '"]:checked');
            return r && (r.value === 'true' || r.value === 'visible') ? 'visible' : 'hidden';
        }

        // ---- live storefront preview -------------------------------------------
        function updatePreview() {
            if (!previewUrl || !previewNav) return;
            var fallback = form.dataset.previewFallback || 'new';
            previewUrl.textContent = (form.dataset.previewBase || '') + ((slug ? slug.value.trim() : '') || fallback);
            previewNav.textContent = status() === 'hidden'
                ? 'Left out of your storefront menu and search. The page stays reachable by its URL.'
                : 'Listed in your storefront menu and search.';
        }

        // ---- validation -----------------------------------------------------------
        function showError(input, message) {
            var el = $('#' + input.id + '-error');
            if (el) { el.textContent = message; el.classList.remove('hidden'); }
            input.classList.add('border-red-300', 'focus:border-red-500', 'focus:ring-red-500');
            input.setAttribute('aria-invalid', 'true');
        }
        function clearError(input) {
            if (!input) return;
            var el = $('#' + input.id + '-error');
            if (!el) return;
            el.classList.add('hidden');
            input.classList.remove('border-red-300', 'focus:border-red-500', 'focus:ring-red-500');
            input.removeAttribute('aria-invalid');
        }

        // ---- unsaved changes indicator --------------------------------------------
        var file = $('#image');
        var imagePreview = $('#image-preview');
        // Snapshot every field in the form (name, price, dropdowns, ...),
        // so fields added later are tracked without changing this file.
        function snapshot() {
            var values = [];
            form.querySelectorAll('input, select, textarea').forEach(function (el) {
                if (el.type === 'submit' || el.type === 'button') return;
                var value = (el.type === 'checkbox' || el.type === 'radio')
                    ? (el.checked ? el.value : '')
                    : el.value;
                values.push(el.name + '=' + value);
            });
            // Removing an existing image does not change any field value,
            // so the preview visibility is tracked separately.
            values.push('imagePreviewHidden=' + (imagePreview ? imagePreview.classList.contains('hidden') : ''));
            return values.join('|');
        }
        var baseline = snapshot();
        function markDirty() {
            if (dirtyNote) dirtyNote.classList.toggle('hidden', snapshot() === baseline);
        }
        // Any field changing updates the dirty note (events bubble up to the form).
        form.addEventListener('input', markDirty);
        form.addEventListener('change', markDirty);

        // ---- events ----------------------------------------------------------------
        if (name) name.addEventListener('input', function () {
            if (slug && !slugTouched) slug.value = slugify(name.value);
            clearError(name); clearError(slug);
            updatePreview(); markDirty();
        });
        if (slug) slug.addEventListener('input', function () {
            slugTouched = true;
            var pos = slug.selectionStart;
            var cleaned = slug.value.toLowerCase().replace(/\s+/g, '-');
            if (cleaned !== slug.value) { slug.value = cleaned; slug.setSelectionRange(pos, pos); }
            clearError(slug);
            updatePreview(); markDirty();
        });
        if (description) description.addEventListener('input', markDirty);
        $$('input[name="' + statusField + '"]', form).forEach(function (radio) {
            radio.addEventListener('change', function () { updatePreview(); markDirty(); });
        });

        // ---- image (only on forms that have the image field) -----------------------
        var imageEmpty = $('#image-empty');
        var imageImg = $('#image-img');
        var imageFile = $('#image-file');
        var objectUrl = null;

        function showImage(src, label) {
            imageImg.src = src;
            imageFile.textContent = label;
            imageEmpty.classList.add('hidden');
            imagePreview.classList.remove('hidden');
        }
        function clearImage() {
            if (objectUrl) URL.revokeObjectURL(objectUrl);
            objectUrl = null;
            file.value = '';
            var removeImage = $('#remove-image');
            if (removeImage) removeImage.value = 'true';
            imageImg.removeAttribute('src');
            imagePreview.classList.add('hidden');
            imageEmpty.classList.remove('hidden');
        }
        if (file && imageEmpty && imagePreview && imageImg && imageFile) {
            file.addEventListener('change', function () {
                var f = file.files && file.files[0];
                if (!f) return;
                if (objectUrl) URL.revokeObjectURL(objectUrl);
                objectUrl = URL.createObjectURL(f);
                showImage(objectUrl, f.name);
                var removeImage = $('#remove-image');
                if (removeImage) removeImage.value = 'false';
                markDirty();
            });
            var replaceBtn = $('#image-replace');
            var removeBtn = $('#image-remove');
            if (replaceBtn) replaceBtn.addEventListener('click', function () { file.click(); });
            if (removeBtn) removeBtn.addEventListener('click', function () { clearImage(); markDirty(); });
        }

        // ---- submit ----------------------------------------------------------------
        // Only validate here. When valid, the form posts to the server,
        // which saves via EF Core and redirects. (Any clicked button's
        // name="action" value, e.g. save / save-new, is handled on the server.)
        form.addEventListener('submit', function (e) {
            var firstInvalid = null;
            if (name && !name.value.trim()) {
                showError(name, form.dataset.nameRequired || 'Please enter a name.');
                firstInvalid = name;
            }
            if (slug && !slug.value.trim()) {
                showError(slug, form.dataset.slugRequired || 'Please enter a slug.');
                if (!firstInvalid) firstInvalid = slug;
            }
            if (firstInvalid) { e.preventDefault(); firstInvalid.focus(); }
        });

        // ---- delete (Edit pages with a delete section + confirm dialog) ----------
        var deleteButton = $('#delete-category');
        var dialog = $('#confirm-delete');
        var deleteForm = document.getElementById('delete-form');
        if (deleteButton && dialog && deleteForm) {
            deleteButton.addEventListener('click', function () { dialog.showModal(); });
            dialog.addEventListener('close', function () {
                if (dialog.returnValue === 'confirm') deleteForm.submit();
                dialog.returnValue = '';
            });
        }

        updatePreview();
    });
})();
