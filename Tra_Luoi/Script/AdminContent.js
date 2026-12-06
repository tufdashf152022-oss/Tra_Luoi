
$(function () {

    /* =========================================
       QUẢN LÝ TIN TỨC & KHUYẾN MÃI
    ========================================= */

    var promotionPage = $("#promotion-page");

    if (promotionPage.length > 0) {

        var listUrl = promotionPage.attr("data-list-url");
        var typesUrl = promotionPage.attr("data-types-url");
        var formUrl = promotionPage.attr("data-form-url");
        var saveUrl = promotionPage.attr("data-save-url");
        var deleteUrl = promotionPage.attr("data-delete-url");

        var currentPage = 1;

        function loadPromotions() {
            $("#promotion-result").html("<p>Đang tải dữ liệu...</p>");

            $.ajax({
                url: listUrl,
                type: "GET",
                data: {
                    search: $("#promotion-search").val(),
                    type: $("#promotion-type").val(),
                    page: currentPage
                },
                success: function (html) {
                    $("#promotion-result").html(html);
                },
                error: function () {
                    $("#promotion-result").html(
                        "<p style='color:#d94135;'>Không thể tải danh sách nội dung.</p>"
                    );
                }
            });
        }

        function loadPromotionTypes() {
            $.ajax({
                url: typesUrl,
                type: "GET",
                dataType: "json",
                success: function (types) {
                    var select = $("#promotion-type");
                    select.find("option:not(:first)").remove();

                    $.each(types, function (index, type) {
                        $("<option/>", {
                            value: type,
                            text: type
                        }).appendTo(select);
                    });
                }
            });
        }

        function openPromotionForm(id) {
            $.ajax({
                url: formUrl,
                type: "GET",
                data: { id: id || "" },
                success: function (html) {
                    $("#promotion-form-container").html(html);

                    $("html, body").animate({
                        scrollTop: $("#promotion-form-container").offset().top - 30
                    }, 300);
                },
                error: function () {
                    alert("Không thể mở biểu mẫu.");
                }
            });
        }

        $("#btn-search-promotion").on("click", function () {
            currentPage = 1;
            loadPromotions();
        });

        $("#promotion-search").on("keypress", function (e) {
            if (e.which === 13) {
                e.preventDefault();
                currentPage = 1;
                loadPromotions();
            }
        });

        $("#promotion-type").on("change", function () {
            currentPage = 1;
            loadPromotions();
        });

        $("#btn-add-promotion").on("click", function () {
            openPromotionForm("");
        });

        $("#promotion-result").on("click", ".btn-promotion-page", function () {
            currentPage = Number($(this).attr("data-page")) || 1;
            loadPromotions();
        });

        $("#promotion-result").on("click", ".btn-edit-promotion", function () {
            var id = $(this).attr("data-id");
            openPromotionForm(id);
        });

        $("#promotion-result").on("click", ".btn-delete-promotion", function () {
            var id = $(this).attr("data-id");

            if (!confirm("Bạn có chắc chắn muốn xóa nội dung này không?")) {
                return;
            }

            $.ajax({
                url: deleteUrl,
                type: "POST",
                data: {
                    id: id,
                    __RequestVerificationToken:
                        promotionPage.find("input[name='__RequestVerificationToken']").val()
                },
                success: function (response) {
                    alert(response.message);

                    if (response.success) {
                        loadPromotionTypes();
                        loadPromotions();
                    }
                },
                error: function () {
                    alert("Không thể thực hiện thao tác xóa.");
                }
            });
        });

        $("#promotion-form-container").on("click", ".btn-cancel-promotion", function () {
            $("#promotion-form-container").empty();
        });

        $("#promotion-form-container").on("submit", "#promotion-form", function (e) {
            e.preventDefault();

            var form = $(this);

            $.ajax({
                url: saveUrl,
                type: "POST",
                data: form.serialize(),
                success: function (response) {
                    alert(response.message);

                    if (response.success) {
                        $("#promotion-form-container").empty();
                        loadPromotionTypes();
                        currentPage = 1;
                        loadPromotions();
                    }
                },
                error: function () {
                    alert("Không thể lưu dữ liệu. Vui lòng thử lại.");
                }
            });
        });

        loadPromotionTypes();
        loadPromotions();
    }


    /* =========================================
       QUẢN LÝ CỬA HÀNG
    ========================================= */

    var storePage = $("#store-page");

    if (storePage.length > 0) {

        var storeListUrl = storePage.attr("data-list-url");
        var storeFiltersUrl = storePage.attr("data-filters-url");
        var storeFormUrl = storePage.attr("data-form-url");
        var storeSaveUrl = storePage.attr("data-save-url");
        var storeDeleteUrl = storePage.attr("data-delete-url");

        var storeCurrentPage = 1;
        var storeSearchTimer;

        function loadStores() {
            $("#storeList").html(
                "<p class='loading-message'>Đang tải dữ liệu...</p>"
            );

            $.ajax({
                url: storeListUrl,
                type: "GET",
                data: {
                    search: $("#storeSearch").val(),
                    city: $("#storeCity").val(),
                    locationType: $("#storeLocationType").val(),
                    page: storeCurrentPage
                },
                success: function (html) {
                    $("#storeList").html(html);
                },
                error: function () {
                    $("#storeList").html(
                        "<p style='color:#d94135;'>Không thể tải danh sách cửa hàng.</p>"
                    );
                }
            });
        }

        function loadStoreFilters() {
            $.ajax({
                url: storeFiltersUrl,
                type: "GET",
                dataType: "json",
                success: function (response) {
                    var citySelect = $("#storeCity");
                    var typeSelect = $("#storeLocationType");

                    var selectedCity = citySelect.val();
                    var selectedType = typeSelect.val();

                    citySelect.find("option:not(:first)").remove();
                    typeSelect.find("option:not(:first)").remove();

                    $.each(response.cities || [], function (index, city) {
                        $("<option/>", {
                            value: city,
                            text: city
                        }).appendTo(citySelect);
                    });

                    $.each(response.locationTypes || [], function (index, type) {
                        $("<option/>", {
                            value: type,
                            text: type
                        }).appendTo(typeSelect);
                    });

                    citySelect.val(selectedCity);
                    typeSelect.val(selectedType);
                },
                error: function () {
                    console.error("Không thể tải bộ lọc cửa hàng.");
                }
            });
        }

        function openStoreForm(id) {
            $.ajax({
                url: storeFormUrl,
                type: "GET",
                data: { id: id || "" },
                success: function (html) {
                    $("#storeFormContent").html(html);

                    $("#storeModalTitle").text(
                        id ? "Cập nhật cửa hàng" : "Thêm cửa hàng"
                    );

                    $("#storeModal").addClass("show");
                },
                error: function () {
                    alert("Không thể mở biểu mẫu cửa hàng.");
                }
            });
        }

        function closeStoreForm() {
            $("#storeModal").removeClass("show");
            $("#storeFormContent").empty();
        }

        // Thêm cửa hàng
        $("#btnAddStore").on("click", function () {
            openStoreForm("");
        });

        // Đóng modal
        $("#btnCloseStoreModal").on("click", function () {
            closeStoreForm();
        });

        $("#storeModal").on("click", function (e) {
            if ($(e.target).is("#storeModal")) {
                closeStoreForm();
            }
        });

        // Hủy form
        $("#storeFormContent").on("click", "[data-dismiss-store]", function () {
            closeStoreForm();
        });

        // Tìm kiếm
        $("#storeSearch").on("input", function () {
            clearTimeout(storeSearchTimer);

            storeSearchTimer = setTimeout(function () {
                storeCurrentPage = 1;
                loadStores();
            }, 400);
        });

        // Lọc theo khu vực và loại cửa hàng
        $("#storeCity, #storeLocationType").on("change", function () {
            storeCurrentPage = 1;
            loadStores();
        });

        // Phân trang
        $("#storeList").on("click", ".stores-page", function (e) {
            e.preventDefault();

            storeCurrentPage = Number($(this).attr("data-page")) || 1;
            loadStores();
        });

        // Sửa cửa hàng
        $("#storeList").on("click", ".btn-edit-store", function () {
            var id = $(this).attr("data-id");
            openStoreForm(id);
        });

        // Xóa cửa hàng
        $("#storeList").on("click", ".btn-delete-store", function () {
            var id = $(this).attr("data-id");
            var name = $(this).attr("data-name");

            if (!confirm("Bạn có chắc chắn muốn xóa cửa hàng '" + name + "' không?")) {
                return;
            }

            var token = storePage
                .find("input[name='__RequestVerificationToken']")
                .val();

            $.ajax({
                url: storeDeleteUrl,
                type: "POST",
                data: {
                    id: id,
                    __RequestVerificationToken: token
                },
                success: function (response) {
                    alert(response.message);

                    if (response.success) {
                        loadStoreFilters();
                        loadStores();
                    }
                },
                error: function () {
                    alert("Không thể xóa cửa hàng.");
                }
            });
        });

        // Thêm / cập nhật cửa hàng
        $("#storeFormContent").on("submit", "#storeForm", function (e) {
            e.preventDefault();

            var form = $(this);

            $.ajax({
                url: storeSaveUrl,
                type: "POST",
                data: form.serialize(),
                success: function (response) {
                    alert(response.message);

                    if (response.success) {
                        closeStoreForm();
                        loadStoreFilters();
                        storeCurrentPage = 1;
                        loadStores();
                    }
                },
                error: function () {
                    alert("Không thể lưu cửa hàng. Vui lòng thử lại.");
                }
            });
        });

        loadStoreFilters();
        loadStores();
    }

});
