// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

const papAnalyticsQueue = [];

globalThis.PAPAnalytics = {
    track: function (eventName, payload = {}) {
        if (globalThis.umami && typeof globalThis.umami.track === "function") {
            globalThis.umami.track(eventName, payload);
        } else {
            papAnalyticsQueue.push({ eventName, payload });
        }
    },
    flush: function () {
        if (!globalThis.umami || typeof globalThis.umami.track !== "function") return false;

        while (papAnalyticsQueue.length > 0) {
            const event = papAnalyticsQueue.shift();
            globalThis.umami.track(event.eventName, event.payload);
        }
        return true;
    }
};

let papAnalyticsAttempts = 0;
const papAnalyticsTimer = setInterval(function () {
    if (PAPAnalytics.flush() || ++papAnalyticsAttempts >= 100) {
        clearInterval(papAnalyticsTimer);
    }
}, 100);

function papAnalyticsPayload(element) {
    const payload = {};
    Object.keys(element.dataset)
        .filter(key => key.startsWith("papPayload"))
        .forEach(key => {
            const property = key.substring("papPayload".length)
                .replace(/[A-Z]/g, letter => `_${letter.toLowerCase()}`)
                .replace(/^_/, "");
            payload[property] = element.dataset[key];
        });
    return payload;
}

document.addEventListener("click", function (event) {
    const target = event.target instanceof Element ? event.target : event.target?.parentElement;
    const element = target?.closest("[data-pap-event]");
    if (!element) return;

    PAPAnalytics.track(element.dataset.papEvent, papAnalyticsPayload(element));
});

document.addEventListener("shown.bs.offcanvas", function (event) {
    if (event.target.id === "can") {
        PAPAnalytics.track("pap_navigation_menu_open");
    }
});

function renderExpandableText(element, expanded) {
    const fullText = element.dataset.fullText;
    const maxLength = Number.parseInt(element.dataset.maxlength, 10);
    const text = expanded ? fullText : `${fullText.substring(0, maxLength)}...`;
    const link = document.createElement("a");

    link.href = "#";
    link.className = "read-more";
    link.textContent = expanded
        ? (element.dataset.readLess || "Read less")
        : (element.dataset.readMore || "Read more");

    element.replaceChildren(document.createTextNode(`${text} `), link);
    element.dataset.expanded = expanded ? "true" : "false";
}

function initializeExpandableText(root = document) {
    root.querySelectorAll(".comment[data-maxlength]").forEach(element => {
        if (element.dataset.expandableInitialized === "true") return;

        const maxLength = Number.parseInt(element.dataset.maxlength, 10);
        const fullText = element.textContent.trim();
        if (!maxLength || fullText.length <= maxLength) return;

        element.dataset.fullText = fullText;
        element.dataset.expandableInitialized = "true";
        renderExpandableText(element, false);
    });
}

$(function () {
    initializeExpandableText();

    $(document).on("click", ".read-more", function (event) {
        event.preventDefault();

        const element = this.closest(".comment[data-maxlength]");
        if (!element) return;

        renderExpandableText(element, element.dataset.expanded !== "true");
    });
});

// Extends jQuery to display toast notifications.
$.fn.Inform = function (title, message, type, placement = TOAST_PLACEMENT.TOP_RIGHT, timeout = 5000) {
    Toast.setPlacement(placement); // set userdefined placement
    Toast.setTheme(TOAST_THEME.LIGHT); // standard-Light-Theme
    Toast.enableTimers(timeout > 0 ? TOAST_TIMERS.ENABLED : TOAST_TIMERS.DISABLED); // activate or deactivate timer

    function ShowMessage(title, message, type) {
        let status = TOAST_STATUS.INFO;
        switch (type) {
            case "success":
                status = TOAST_STATUS.SUCCESS;
                break;
            case "alert":
                status = TOAST_STATUS.DANGER;
                break;
            case "warning":
                status = TOAST_STATUS.WARNING;
                break;
            case "info":
                status = TOAST_STATUS.INFO;
                break;
            default:
                status = TOAST_STATUS.INFO;
        }

        const configs = {
            title: title,
            message: message,
            status: status,
            timeout: timeout // set user-defined duration
        };
        Toast.create(configs);
    }

    ShowMessage(title, message, type);
};

// Central handling of failed AJAX requests: denied access (403), expired session (401) and conflicts (409)
// get one clear message. Page specific error handlers leave these statuses to this handler
// (see $.fn.papIsHandledAjaxError); a request can opt out with the setting papSkipGlobalErrorHandler.
$.fn.papIsHandledAjaxError = function (xhr) {
    return !!xhr && (xhr.status === 401 || xhr.status === 403 || xhr.status === 409);
};

$(document).ajaxError(function (event, xhr, settings) {
    if (settings.papSkipGlobalErrorHandler || !$.fn.papIsHandledAjaxError(xhr)) {
        return;
    }

    const texts = (globalThis.i18n && globalThis.i18n.ajaxErrors) || {};
    const title = texts.title || "Hinweis";

    if (xhr.status === 401) {
        $.fn.Inform(title, texts.sessionExpired || "Ihre Sitzung ist abgelaufen.", "warning");
        // reloading leads to the login page and back to this page afterwards
        setTimeout(function () { globalThis.location.reload(); }, 3000);
        return;
    }

    const message = xhr.status === 409
        ? (texts.conflict || "Der Stand hat sich zwischenzeitlich geändert. Bitte laden Sie die Seite neu.")
        : (texts.forbidden || "Sie haben für diese Aktion keine Berechtigung (mehr). Bitte laden Sie die Seite neu.");
    $.fn.Inform(title, message, "warning");
});

// Executes when the document is ready.
$.when($.ready).then(function () {
    // get the current page path
    const path = globalThis.location.pathname;
    const calloutKey = "hideCallout_" + path; // dynamic key based on the page path

    let callout = $(".header-callout"); // target only the header callout

    // toggle icon: info icon while the callout is closed, cross while it is open
    const setCalloutOpen = function (open) {
        $(".close-callout").toggleClass("callout-open", open).attr("aria-expanded", open);
    };

    // check if the callout for this page has already been closed
    if (localStorage.getItem(calloutKey) !== "true") {
        setCalloutOpen(true);
        callout.show('fast');
    }

    // close the callout
    $(".close-callout").on("click", function (e) {
        e.preventDefault();
        const wasOpen = callout.is(':visible');

        // save the status in localStorage for this page
        localStorage.setItem(calloutKey, wasOpen);

        setCalloutOpen(!wasOpen);
        callout.toggle();
    });
});

// Add asterisks to required fields
$.when($.ready).then(function () {
    $("[data-val-required]").each(function () {
        // Check if the element is not a radio button or checkbox
        if (!($(this).is(":radio") || $(this).is(":checkbox"))) {
            let label = $('label[for="' + $(this).attr("id") + '"]');
            let asterisksHtml = '<span style="color:red">&nbsp;*</span>';
            // Check if the label has text and doesn't already contain the asterisk
            if (label.text().length > 0 && !label.html().includes(asterisksHtml)) {
                label.append(asterisksHtml);
            }
        }
    });
});

// Add max file upload size
$.when($.ready).then(function () {
    $("input:file").each(function(index) {
        $(this.labels).append(" [max. total 40 MB]");
    });
});

// Check if the profile text contains an email and animate the link
$.when($.ready).then(function () {
    const link = $("a[title='Profil']");
    const profilText = link.text().trim();

    const emailRegex = /[^\s@]+@[^\s@]+\.[^\s@]+/;

    if (emailRegex.test(profilText)) {
        startAnimation();

        function startAnimation() {
            link.animate({ opacity: 0.25 }, "slow", "linear");
            link.animate({ opacity: 1 }, "slow", "linear", startAnimation);
        }

        $("#infocallout").removeClass("d-none");
    }
});

// Sub-menu toggle functionality
$.when($.ready).then(function () {
    $(".sub-menu a").on('click', (function () {
        $(this).parent(".sub-menu").children("ul").slideToggle("100");
        $(this).find(".right").toggleClass("bi-caret-up bi-caret-down");
    }));
});

// Array sorting function
(function () {
    if (typeof Object.defineProperty === 'function') {
        try { Object.defineProperty(Array.prototype, 'sortBy', { value: sb }); } catch (e) { }
    }
    if (!Array.prototype.sortBy) Array.prototype.sortBy = sb;

    function sb(f) {
        for (let i = this.length; i;) {
            let o = this[--i];
            this[i] = [].concat(f.call(o, o, i), o);
        }
        this.sort(function (a, b) {
            for (let i = 0, len = a.length; i < len; ++i) {
                if (a[i] != b[i]) return a[i] < b[i] ? -1 : 1;
            }
            return 0;
        });
        for (let i = this.length; i;) {
            this[--i] = this[i][this[i].length - 1];
        }
        return this;
    }
})();

// reset unobtrusive validation in a form
$.fn.resetUnobtrusiveValidation = function () {
    return this.each(function () {
        let $form = $(this);

        // remove error classes from inputs
        $form.find('.input-validation-error')
            .removeClass('input-validation-error');

        // remove error texts from fields
        $form.find('.field-validation-error')
            .removeClass('field-validation-error')
            .addClass('field-validation-valid')
            .empty();

        // remove Validation Summary if necessary
        $form.find('[data-valmsg-summary=true]')
            .removeClass('validation-summary-errors')
            .addClass('validation-summary-valid')
            .empty();

        // if jQuery Validation is active: reset the internal status
        if ($form.data('validator')) {
            $form.validate().resetForm();
        }
    });
};



// === Upload-UX Module (Multi-/Single-Upload, Labels, Notifications, Limit) ===

// Usage: UploadUX.init(
//{
//    limitMB: 20,
//        ajax: {
//        url: '',
//        headerName: '',
//        token: ''
//    },
//    groups:
//    [{
//        key: 'group1',
//        inputSelector: '#fileInput1',
//        countFieldName: 'fileCount1',
//        single: false,
//        fileType: 'doc',
//        containerSelector: '.labelcontainer1'
//    }, ... ]
//});

globalThis.UploadUX = (function () {
    const BYTES_MB = 1024 * 1024;
    let LIMIT_MB = 20;
    let AJAX = { url: null, headerName: null, token: null };
    const groups = new Map();

    // ---- Helpers ----
    const mb = b => (b / BYTES_MB).toFixed(1);
    const createFileList = files => {
        const dt = new DataTransfer();
        files.forEach(f => dt.items.add(f));
        return dt.files;
    };
    const sig = f => `${f.name}|${f.size}|${f.lastModified}`;
    const dedupePush = (bucket, file) => {
        if (!bucket.__set) bucket.__set = new Set(bucket.map(sig));
        const s = sig(file);
        if (bucket.__set.has(s)) return false;
        bucket.push(file);
        bucket.__set.add(s);
        return true;
    };
    const removeByName = (bucket, name) => {
        const i = bucket.findIndex(f => f.name === name);
        if (i >= 0) {
            const [rm] = bucket.splice(i, 1);
            bucket.__set && bucket.__set.delete(sig(rm));
            return true;
        }
        return false;
    };

    function totalAcross() {
        let bytes = 0, count = 0;
        for (const g of groups.values()) {
            for (const f of g.bucket) { count++; bytes += f.size || 0; }
        }
        return { bytes, count };
    }

    function notifyAndBlock() {
        const { bytes, count } = totalAcross();
        if (count === 0) return; // only notify if at least 1 new file
        const over = bytes > LIMIT_MB * BYTES_MB;
        const title = (globalThis.i18n?.warnTitle) || 'Info';
        const tmpl = (globalThis.i18n?.uploadTotalMsg)
            || 'Currently selected: {0} file(s), total {1} MB (Limit {2} MB).';
        const msg = tmpl.replace('{0}', count).replace('{1}', mb(bytes)).replace('{2}', LIMIT_MB);
        $.fn.Inform(title, msg, over ? 'warning' : 'info', 8000);
        $('form button[type=submit], form input[type=submit]').prop('disabled', over);
    }

    function hardBlockOnSubmit(e) {
        const { bytes } = totalAcross();
        if (bytes > LIMIT_MB * BYTES_MB) {
            notifyAndBlock();
            e.preventDefault();
            e.stopImmediatePropagation();
        }
    }

    // --- Helper (for Modul) ----------------------------------------------
    function getCount($div, countFieldName) {
        if (!countFieldName) return 0;
        const $c = $div.find(`input[name='${countFieldName}']`);
        return Number.parseInt(($c.val() ?? '0'), 10) || 0;
    }
    function setCount($div, countFieldName, val) {
        if (!countFieldName) return;
        const $c = $div.find(`input[name='${countFieldName}']`);
        if ($c.length) $c.val(Math.max(0, val));
    }
    function adjustCount($div, countFieldName, delta) {
        if (!countFieldName) return;
        setCount($div, countFieldName, getCount($div, countFieldName) + delta);
    }
    function syncSingleButton($div, countFieldName, isSingle) {
        if (!isSingle) return;
        const $btn = $div.find('.upload-btn');
        if (!$btn.length) return;
        const n = getCount($div, countFieldName);
        $btn.toggleClass('d-none', n > 0);
    }

    // Helper: Validate target and count
    function revalidateTargetAndCount($div, input, countFieldName) {
        const $form = $div.closest('form');

        if ($.validator?.unobtrusive) {
            $form.removeData('validator');
            $form.removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse($form);
        }
        const v = $form.data('validator') || $form.validate();

        const okTarget = v.element(input);
        if (countFieldName) {
            const $count = $div.find(`input[name='${countFieldName}']`);
            if ($count.length) {
                const prevIgnore = v.settings.ignore;
                v.settings.ignore = "";       // Allow hidden
                const okCount = v.element($count[0]);
                v.settings.ignore = prevIgnore;
            }
        }
    }

    /** Entfernt in dieser .filediv das Hidden-Paar "[List][i]" + "List.index" zum Dateinamen */
    function removeHiddenPairByFilename($div, filename) {
        const $values = $div.find("input[type='hidden'][name$=']']"); // ...[i]
        let removed = false;
        $values.each(function () {
            const $val = $(this);
            if ($val.val() !== filename) return;
            const n = $val.attr('name');               // z.B. "EthicsCommitteeFileNames[3]"
            const m = n && n.match(/^([^\[]+)\[(\d+)\]$/);
            if (!m) return;
            const base = m[1];                          // "EthicsCommitteeFileNames"
            const idx = m[2];                          // "3"
            $val.remove();                              // Wert entfernen
            $div.find(`input[type='hidden'][name='${base}.index'][value='${idx}']`).remove(); // Index entfernen
            removed = true;
            return false; // break
        });
        return removed;
    }

    // ---- AJAX Load Label ----
    function insertServerLabel($div, entry, file, idx, isMulti) {
        const $container = $div.find(entry.containerSelector || '.labelcontainer').first();
        if (!AJAX.url) return $.Deferred().resolve().promise();
        return $.ajax({
            type: 'GET',
            url: AJAX.url,
            beforeSend: xhr => {
                if (AJAX.headerName && AJAX.token) xhr.setRequestHeader(AJAX.headerName, AJAX.token);
            },
            xhrFields: { withCredentials: true },
            data: { Name: file.name, FileType: entry.fileType || '', Id: idx, SizeBytes: file.size }
        }).done(html => {
            if (isMulti) $container.append(html);
            else $container.html(html);
        });
    }

    // ---- Events ----
    function bindGroup(gcfg) {
        const entry = { ...gcfg, bucket: [] };
        groups.set(entry.key, entry);

        $(gcfg.inputSelector).each(function () {
            const $div = $(this).closest('.filediv');
            $div.attr('data-ux-key', entry.key);
            $div.attr('data-ux-input', gcfg.inputSelector);
            $div.attr('data-ux-count', entry.countFieldName || '');
            $div.attr('data-ux-name', entry.nameFieldName || '');
            $div.attr('data-ux-single', entry.single ? '1' : '0');
        });

        // Optional: Getter, damit der Handler die Gruppe aus der Map holen kann
        if (!UploadUX._getGroup) {
            UploadUX._getGroup = key => groups.get(key);
        }

        // File select event
        $(document).on('change.uploadux', entry.inputSelector, function (e) {
            const input = e.target;
            const $div = $(input).closest('.filediv');
            const isMulti = $(input).is('[multiple]') && !entry.single;
            const files = Array.from(input.files || []);

            // Single: remove existing labels (we replace)
            let existingLabels = 0;
            if (!isMulti) {
                existingLabels = $div.find('.labelcontainer h6').length; // 0 or 1 (typically)
                entry.bucket.length = 0;
                $div.find('.labelcontainer').empty();
            }

            const inserts = [];
            let addedCount = 0;

            files.forEach((file, idx) => {
                if (dedupePush(entry.bucket, file)) {
                    addedCount++;
                    inserts.push(insertServerLabel($div, entry, file, idx, isMulti));
                }
            });

            // Reflect FileList in the input
            input.files = createFileList(entry.bucket);
            $(input).trigger('pap:filesupdated');

            // After Server-Label insertion: adjust Count + validate + notify
            $.when.apply($, inserts).always(() => {
                const delta = isMulti ? addedCount : (addedCount - existingLabels);
                if (delta !== 0) adjustCount($div, entry.countFieldName, delta);

                revalidateTargetAndCount($div, input, entry.countFieldName);

                // Wenn Single & nameFieldName gesetzt: Hidden-Name auf erste gewählte Datei setzen
                if (entry.single === true && entry.nameFieldName) {
                    const $name = $div.find(`input[name='${entry.nameFieldName}']`);
                    if ($name.length) {
                        const first = entry.bucket[0]; // Single → genau eine im Bucket
                        $name.val(first ? first.name : '');
                    }
                }

                // 👉 Synchronize button now (after Count-Update!)
                syncSingleButton($div, entry.countFieldName, entry.single === true);

                notifyAndBlock();

                // optional: Event for custom listeners
                $div.trigger('uploadux:count-changed', [getCount($div, entry.countFieldName)]);
            });
        });


        // File remove event
        $(document).off('click.uploadux').on('click.uploadux', '.filediv .bi-x', function () {
            const $div = $(this).closest('.filediv');
            const key = $div.attr('data-ux-key');
            if (!key) return;

            // Gruppe & Konfig holen
            const entry = UploadUX._getGroup(key);
            if (!entry) return;

            const inputSelector = $div.attr('data-ux-input') || entry.inputSelector;
            const countFieldName = $div.attr('data-ux-count') || '';
            const nameFieldName = $div.attr('data-ux-name') || '';
            const isSingle = ($div.attr('data-ux-single') === '1');
            const input = $div.find(inputSelector).get(0);
            if (!input) return;

            const $h6 = $(this).closest('h6');
            const name = $h6.find('.filename').text();

            // 1) Falls NEU gewählte Datei: auch aus Bucket herausnehmen und FileList spiegeln
            if (removeByName(entry.bucket, name)) {
                input.files = createFileList(entry.bucket);
                $(input).trigger('pap:filesupdated');
            }

            // 2) UI-Label entfernen
            $h6.remove();

            // 3) Edit-Fall: Bestands-Hidden entfernen (passt zum gezeigten Markup)
            //    → sucht das Hidden-Paar mit genau diesem Dateinamen und entfernt es
            removeHiddenPairByFilename($div, name);

            // 4) Count IMMER um 1 dekrementieren
            adjustCount($div, countFieldName, -1);

            // 5) Single: Name-Hidden leeren (falls konfiguriert)
            if (isSingle && nameFieldName) {
                const $nameH = $div.find(`input[name='${nameFieldName}']`);
                if ($nameH.length) $nameH.val('');
            }

            // 6) Re-Validierung + Button + Notify
            revalidateTargetAndCount($div, input, countFieldName);
            syncSingleButton($div, countFieldName, isSingle);
            notifyAndBlock();

            // (optional) Event auslösen
            $div.trigger('uploadux:count-changed', [getCount($div, countFieldName)]);
        });

        // --- initialer Button-Status je Gruppe (für Edit mit vorhandener Datei) -----
        const $divInit = $(gcfg.inputSelector).closest('.filediv');
        syncSingleButton($divInit, gcfg.countFieldName, gcfg.single === true);
    }

    return {
        init: function (opts) {
            LIMIT_MB = Number(opts?.limitMB ?? 20);
            AJAX = opts?.ajax || {};
            (opts?.groups || []).forEach(bindGroup);
            $(document).off('submit.uploadux').on('submit.uploadux', 'form', hardBlockOnSubmit);
        },
        bucketLen: key => (groups.get(key)?.bucket.length || 0)
    };
})();

// File picker with texts of PAP: the browser labels an <input type="file"> in its own language ("Durchsuchen...",
// "Keine Dateien ausgewählt."), whatever language PAP shows. Inputs with the class pap-file-input get a button and a
// status text from globalThis.i18n instead. The input stays in the form (visually hidden, not display:none), so
// UploadUX and the validation keep working; UploadUX triggers 'pap:filesupdated' when it changes the selection.
globalThis.PapFilePicker = (function () {
    const t = () => globalThis.i18n?.files || {};

    function status(input) {
        const n = input.files ? input.files.length : 0;
        if (n === 0) return t().none || 'No file selected';
        if (n === 1) return input.files[0].name;
        return (t().many || '{0} files selected').replace('{0}', n);
    }

    function enhance(input) {
        if (input.dataset.papFilePicker) return;
        input.dataset.papFilePicker = '1';
        const multiple = input.hasAttribute('multiple');
        const $group = $('<div class="input-group pap-file-picker"></div>');
        const $button = $('<button type="button" class="btn btn-outline-secondary"></button>')
            .text(multiple ? (t().chooseMany || 'Choose files') : (t().chooseOne || 'Choose file'));
        const $status = $('<span class="form-control text-truncate text-muted" aria-live="polite"></span>');
        if (input.id) {
            $status.attr('id', input.id + '_status');
            $button.attr('aria-describedby', input.id + '_status');
        }
        $group.append($button, $status);
        $(input).addClass('visually-hidden').attr('tabindex', '-1').after($group);

        const update = () => $status.text(status(input));
        $button.on('click', () => input.click());
        // after the change handlers, e.g. UploadUX, have set the final selection
        $(input).on('change', () => setTimeout(update, 0)).on('pap:filesupdated', update);
        update();
    }

    return {
        init(root = document) {
            $(root).find('input[type=file].pap-file-input').each(function () { enhance(this); });
        }
    };
})();

$(function () { PapFilePicker.init(); });
