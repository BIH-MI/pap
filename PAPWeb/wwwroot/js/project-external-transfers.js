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

(function ($) {
    "use strict";

    function loadExternalCards() {
        const $container = $("#project-external-cards");
        if (!$container.length || $container.data("loaded") || $container.data("loading")) return;

        $container.data("loading", true);
        $container.find(".external-cards-loading").removeClass("d-none");
        $container.find(".external-cards-error").addClass("d-none");
        $.ajax({ url: $container.attr("data-url"), type: "GET", dataType: "html" })
            .done(function (html) {
                const $content = $($.parseHTML(html)).filter(function () { return this.id === "project-external-cards-content"; });
                if ($content.length !== 1) {
                    $container.find(".external-cards-error").removeClass("d-none");
                    return;
                }
                $container.data("loaded", true).empty().append($content);
            }).fail(function () {
                $container.find(".external-cards-error").removeClass("d-none");
            }).always(function () {
                $container.data("loading", false);
                $container.find(".external-cards-loading").addClass("d-none");
            });
    }

    $(document).on("shown.bs.collapse", "#collapse6", loadExternalCards);
    $(document).on("click", "#project-external-cards .external-cards-retry", loadExternalCards);

    $(document).on("submit", ".external-transfer-form", function (event) {
        event.preventDefault();
        const $form = $(this);
        const $card = $form.closest("[id^='external-card-']");
        if ($card.data("busy")) return;

        const data = $form.serialize(); // Includes the application's configured anti-forgery field.
        const cardId = $card.attr("id");
        $card.data("busy", true).attr("aria-busy", "true");
        $card.find("button").prop("disabled", true);
        $form.find(".spinner-border").removeClass("d-none");
        $card.find(".external-transfer-error").addClass("d-none");

        function showError() {
            $card.find(".external-transfer-error")
                .text($card.attr("data-error-message")).removeClass("d-none");
        }

        $.ajax({
            url: $form.attr("action"),
            type: $form.attr("method"),
            data: data,
            dataType: "html"
        }).done(function (html) {
            const $replacement = $($.parseHTML(html)).filter(function () { return this.id === cardId; });
            if ($replacement.length !== 1) {
                showError(); // Also handles an expired login redirect instead of a card response.
                return;
            }
            $card.replaceWith($replacement);
            if (cardId === "external-card-RedCap") {
                const $gitlab = $("#external-card-GitLab");
                if ($gitlab.length && !$gitlab.data("busy")) {
                    $gitlab.data("busy", true);
                    $gitlab.find("button").prop("disabled", true);
                    $.ajax({ url: $gitlab.attr("data-status-url"), type: "GET", dataType: "html" })
                        .done(function (gitlabHtml) {
                            const $updated = $($.parseHTML(gitlabHtml)).filter(function () { return this.id === "external-card-GitLab"; });
                            if ($updated.length === 1) $gitlab.replaceWith($updated);
                        }).always(function () {
                            $gitlab.data("busy", false);
                            $gitlab.find("button").prop("disabled", false);
                        });
                }
            }
        }).fail(showError).always(function () {
            $card.data("busy", false).removeAttr("aria-busy");
            $card.find("button").prop("disabled", false);
            $card.find(".spinner-border").addClass("d-none");
        });
    });
})(jQuery);
