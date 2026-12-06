
$(document).ready(function () {
    var $page = $("#faq-page");

    if (!$page.length) return;

    var listUrl = $page.data("list-url");
    var categoriesUrl = $page.data("categories-url");
    var formUrl = $page.data("form-url");
    var saveUrl = $page.data("save-url");
    var deleteUrl = $page.data("delete-url");

    var currentPage = 1;

    function loadFAQs(page) {
        currentPage = page || 1;

        $("#faq-result").html("<p>Đang tải dữ liệu...</p>");

        $.ajax({
            url: listUrl,
            type: "GET",
            data: {
                search: $("#faq-search").val(),
                categoryId: $("#faq-category").val(),
                page: currentPage
            },
            success: function (html) {
                $("#faq-result").html(html);
            },
            error: function () {
                $("#faq-result").html(
                    "<p>Không thể tải danh sách FAQ. Vui lòng thử lại.</p>"
                );
            }
        });
    }

    function loadCategories() {
        $.ajax({
            url: categoriesUrl,
            type: "GET",
            success: function (data) {
                var $select = $("#faq-category");
                $select.find("option:not(:first)").remove();

                $.each(data, function (index, item) {
                    $select.append(
                        $("<option>", {
                            value: item.Id,
                            text: item.Name
                        })
                    );
                });
            },
            error: function () {
                alert("Không thể tải danh mục FAQ.");
            }
        });
    }

    function openFAQForm(id) {
        $.ajax({
            url: formUrl,
            type: "GET",
            data: { id: id || "" },
            success: function (html) {
                $("#faq-form-container").html(html);

                $("html, body").animate({
                    scrollTop: $("#faq-form-container").offset().top - 30
                }, 300);
            },
            error: function () {
                alert("Không thể mở biểu mẫu FAQ.");
            }
        });
    }

    $("#btn-add-faq").on("click", function () {
        openFAQForm("");
    });

    $("#btn-search-faq").on("click", function () {
        loadFAQs(1);
    });

    $("#faq-search").on("keypress", function (e) {
        if (e.which === 13) {
            e.preventDefault();
            loadFAQs(1);
        }
    });

    $("#faq-category").on("change", function () {
        loadFAQs(1);
    });

    $("#faq-result").on("click", ".btn-faq-page", function () {
        loadFAQs(parseInt($(this).data("page"), 10));
    });

    $("#faq-result").on("click", ".btn-edit-faq", function () {
        openFAQForm($(this).data("id"));
    });

    $("#faq-result").on("click", ".btn-delete-faq", function () {
        var id = $(this).data("id");

        if (!confirm("Bạn có chắc chắn muốn xóa câu hỏi này?")) {
            return;
        }

        var token = $("#faq-page input[name='__RequestVerificationToken']").first().val();

        $.ajax({
            url: deleteUrl,
            type: "POST",
            data: {
                id: id,
                __RequestVerificationToken: token
            },
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    loadFAQs(currentPage);
                } else {
                    alert(response.message || "Không thể xóa câu hỏi.");
                }
            },
            error: function () {
                alert("Đã xảy ra lỗi khi xóa câu hỏi.");
            }
        });
    });

    $("#faq-form-container").on("submit", "#faq-form", function (e) {
        e.preventDefault();

        var $form = $(this);

        $.ajax({
            url: saveUrl,
            type: "POST",
            data: $form.serialize(),
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    $("#faq-form-container").empty();
                    loadFAQs(1);
                } else {
                    alert(response.message || "Không thể lưu câu hỏi.");
                }
            },
            error: function () {
                alert("Đã xảy ra lỗi khi lưu câu hỏi.");
            }
        });
    });

    $("#faq-form-container").on("click", ".btn-cancel-faq", function () {
        $("#faq-form-container").empty();
    });

    loadCategories();
    loadFAQs(1);
});
