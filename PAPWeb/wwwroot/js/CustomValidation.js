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


//custom validation scripts for custom validation attributes
$.validator.setDefaults({ ignore: [] }); // enables client side validation on hidden fields
$.validator.addMethod('requiredif', function (value, element, parameters) {
    let dependendValue = $('[id=' + parameters.dependendelement + ']').val();
    let actualDependendValue = dependendValue;
    if (isNumeric(dependendValue))
    {
        actualDependendValue = dependendValue < 1 ? "" : "valid";
    }

    if (value.trim() !== '' && actualDependendValue.trim() !== '') {
        return eval(parameters.both) === true;
    }
    return value || actualDependendValue;
});
$.validator.unobtrusive.adapters.add('requiredif', ['dependendelement', 'both'], function (options) {

    options.rules['requiredif'] = options.params;
    options.messages['requiredif'] = options.message;
});


$.validator.addMethod('requiredifvalue', function (value, element, parameters) {
    let dependendValue = $('#' + parameters.dependendelement).val();
    let expectedValue = parameters.expectedvalue;

    //console.log(value);
    //console.log(isNumeric(value));
    //console.log(dependendValue);
    //console.log(expectedValue);
    //console.log(isNumeric(dependendValue));

    // for bool values
    if ($('#' + parameters.dependendelement).is(':checkbox')) {
        let dependendBoolValue = $('#' + parameters.dependendelement).is(":checked");
        return isValid(value, dependendBoolValue, eval(expectedValue));
    }

    // for bool that are no checkboxes
    if (dependendValue === "True" || dependendValue === "False") {
        let dependendBoolValue = dependendValue.toLowerCase() === "true";
        let expectedBoolValue = expectedValue.toLowerCase() === "true";
        return isValid(value, dependendBoolValue, expectedBoolValue);
    }

    // for int or text values in an array of int or text values
    if (Array.isArray(dependendValue)) { // check for (multi)select 
        if (expectedValue.includes(',')) {
            let arr = expectedValue.split(',');
            return isValidForArray(value, dependendValue, arr);
        }
        return !(!value.trim() && jQuery.inArray(expectedValue, dependendValue) > -1);
    }


    // check for (single, value) select and multivalues
    if (expectedValue.includes(',')) {
        let arr = expectedValue.split(',');
        return isValidForMultiValues(value, dependendValue, arr);
    }


    // for numeric and non numeric, text values
    if (isNumeric(value) || isNumeric(dependendValue)) {
        return !(value < 1 && dependendValue == expectedValue);
    } else {
        return !(!value.trim() && dependendValue.trim() === expectedValue);
    }

    function isValid(value, dependendBoolValue, expectedValue) {
        if (isNumeric(value)) {
            return !(value < 1 && dependendBoolValue === expectedValue);
        } else {
            return !(!value.trim() && dependendBoolValue === expectedValue);
        }
    }

    function isValidForArray(value, dependendValue, expectedValues) {
        let retVal = true;
        $.each(expectedValues, function (i, v) {
            if (!value.trim() && jQuery.inArray(v, dependendValue) > -1) {
                retVal = false;
                return false; // break out of loop
            }
        });
        return retVal;
    }

    function isValidForMultiValues(value, dependendValue, expectedValues) {
        let retVal = true;
        $.each(expectedValues, function (i, v) {
            if (!value.trim() && dependendValue == v) {
                retVal = false;
                return false; // break out of loop
            }
        });
        return retVal;
    }
});


$.validator.unobtrusive.adapters.add('requiredifvalue', ['dependendelement', 'expectedvalue'], function (options) {

    options.rules['requiredifvalue'] = options.params;
    options.messages['requiredifvalue'] = options.message;
});


$.validator.addMethod('noemailif', function (value, element, parameters) {

    let dependendValue = $('#' + parameters.dependendelement).val();
    if ($('#' + parameters.dependendelement).is(':checkbox')) {
        dependendValue = $('#' + parameters.dependendelement).is(":checked");
    }

    if (/^([a-zA-Z0-9_.\\-])+@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/.test(value)) {
        return dependendValue !== true;
    } else {
        return dependendValue === true;
    }
});
$.validator.unobtrusive.adapters.add('noemailif', ['dependendelement'], function (options) {

    options.rules['noemailif'] = options.params;
    options.messages['noemailif'] = options.message;
});


$.validator.addMethod("compareifmulti", function (value, element, params) {
    let other = $("[name='" + params.other + "']").val();
    let deps = params.deps.split(',');
    let vals = params.vals.split(',');

    for (let i = 0; i < deps.length; i++) {
        let depVal = $("[name='" + deps[i] + "']").val();

        // Nur prüfen, wenn Bedingungen erfüllt sind
        if (depVal != vals[i]) {
            return true; // Skip comparison
        }
    }

    return value === other;
});

$.validator.unobtrusive.adapters.add("compareifmulti", ["other", "deps", "vals"], function (options) {
    options.rules["compareifmulti"] = {
        other: options.params.other,
        deps: options.params.deps,
        vals: options.params.vals
    };
    options.messages["compareifmulti"] = options.message;
});

function isNumeric(value) {
    return !Number.isNaN(Number.parseFloat(value)) && Number.isFinite(value);
}



$.validator.addMethod('anyrequiredif', function (value, element, params) {
    const $form = $(element).closest('form');

    // 1) Check dependent (optional)
    if (params.dependendelement) {
        const $dep = $form.find(`[name='${params.dependendelement}']`);
        let dep;

        if ($dep.is(':checkbox')) {
            dep = $dep.prop('checked') ? 'true' : 'false';
        } else if ($dep.is(':radio')) {
            dep = ($dep.filter(':checked').val() ?? '').toString();
        } else {
            dep = ($dep.val() ?? '').toString();
        }
        
        const exp = (params.expectedvalue || '').toString().toLowerCase();

        if (exp === '__empty__') {
            const isEmpty = dep.trim().length === 0;
            if (!isEmpty) return true; // Dependent NOT empty, not required
        } else {
            if (dep.toLowerCase() !== exp) return true; // Condition not met, not required
        }
    }

    // Target file input itself is considered the source
    if (element.type === 'file' && element.files && element.files.length > 0) {
        return true;
    }

    // any-list: at least one filled
    const anyList = (params.any || '').split(',').map(s => s.trim()).filter(Boolean);

    for (const name of anyList) {
        // Hidden/Text/Number
        const $fld = $form.find(`[name='${name}']`);
        if ($fld.length) {
            const rawStr = ($fld.val() ?? '').toString().trim();

            // Number? Only > 0 counts as ‘filled’
            const num = Number(rawStr);
            if (Number.isFinite(num)) {
                if (num > 0) return true;
            } else {
                // no numerical value, only genuine non-empty strings (non zero)
                if (rawStr.length > 0 && rawStr !== '0') return true;
            }
        }

        // File input as source
        const $file = $form.find(`input[type='file'][name='${name}']`);
        if ($file.length && $file[0].files && $file[0].files.length > 0) return true;
    }


    // optional: UploadUX bucket
    if (globalThis.UploadUX?.bucketLen) {
        for (const name of anyList) {
            if (globalThis.UploadUX.bucketLen(name) > 0) return true;
        }
    }

    return false; // nothing fulfilled, error
});




$.validator.unobtrusive.adapters.add('anyrequiredif',
    ['dependendelement', 'expectedvalue', 'any'],
    function (opts) {
        opts.rules['anyrequiredif'] = {
            dependendelement: opts.params.dependendelement,
            expectedvalue: opts.params.expectedvalue,
            any: opts.params.any
        };
        opts.messages['anyrequiredif'] = opts.message;
    });



// ---- anyrequiredif: Dependent changes -> Re-validate targets ----
(function () {
    // small debounce
    const debounce = (fn, ms) => {
        let t; return function () { clearTimeout(t); t = setTimeout(() => fn.apply(this, arguments), ms); };
    };

    $(document).off('input.anyreq change.anyreq').on('input.anyreq change.anyreq', '[name]', debounce(function () {
        const fieldName = this.name;                    // e.g. "Description"
        const $form = $(this).closest('form');

        // Find target fields that use this field as a dependency
        const $targets = $form.find('[data-val-anyrequiredif-dependendelement]')
            .filter(function () {
                return this.dataset.valAnyrequiredifDependendelement === fieldName;
            });

        if (!$targets.length) return;

        // (Optional) Reparse unobtrusively if DOM was dynamic
        if ($.validator?.unobtrusive) {
            $.validator.unobtrusive.parse($form);
        }

        const v = $form.data('validator') || $form.validate();
        $targets.each(function () {
            v.element(this); // Update errors at destination immediately
        });
    }, 120));
})();


