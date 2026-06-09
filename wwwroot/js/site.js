$(document).ready(function () {
    const $searchBox = $("#searchBox");
    const $suggestions = $("#suggestions");

    $searchBox.on("input", function () {
        const term = $(this).val();

        if (!term || term.length < 2) {
            $suggestions.empty();
            return;
        }

        $.get("/Catalog/SearchSuggestions", { term: term }, function (data) {
            $suggestions.empty();

            data.forEach(item => {
                $suggestions.append(`
                    <a href="/Catalog?search=${encodeURIComponent(item)}" class="list-group-item list-group-item-action">
                        ${item}
                    </a>
                `);
            });
        });
    });

    $(document).on("click", function (e) {
        if (!$(e.target).closest("#searchBox, #suggestions").length) {
            $suggestions.empty();
        }
    });
});


