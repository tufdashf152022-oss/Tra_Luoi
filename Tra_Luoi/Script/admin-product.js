
$(document).ready(function () {

    // ==========================================
    // 1. KHAI BÁO CÁC PHẦN TỬ
    // ==========================================

    const filterForm = $("#productFilterForm");
    const searchInput = $("#productSearch");
    const categoryFilter = $("#categoryFilter");
    const productContainer = $("#productListContainer");
    const messageBox = $("#productMessage");

    // URL được Razor khai báo trong Index.cshtml
    const productIndexUrl = $("#productFilterForm").attr("action");

    let currentRequest = null;
    let searchTimer = null;

    // ==========================================
    // 2. HIỂN THỊ THÔNG BÁO
    // ==========================================

    function showMessage(message, type) {

        messageBox
            .stop(true, true)
            .removeClass("success error")
            .addClass(type)
            .text(message)
            .show();

        setTimeout(function () {
            messageBox.fadeOut();
        }, 3000);
    }

    // ==========================================
    // 3. TẢI DANH SÁCH SẢN PHẨM BẰNG AJAX
    // ==========================================

    function loadProducts(page) {

        const search = searchInput.val();
        const categoryId = categoryFilter.val();

        // Hủy request trước đó nếu còn đang chạy
        if (currentRequest) {
            currentRequest.abort();
        }

        productContainer.addClass("loading");

        currentRequest = $.ajax({

            url: productIndexUrl,

            type: "GET",

            data: {
                search: search,
                categoryId: categoryId,
                page: page || 1
            },

            success: function (response) {

                productContainer.html(response);

            },

            error: function (xhr, status) {

                if (status !== "abort") {

                    showMessage(
                        "Không thể tải danh sách sản phẩm. Vui lòng thử lại!",
                        "error"
                    );

                }

            },

            complete: function (xhr, status) {

                // Chỉ xử lý request mới nhất
                if (currentRequest === xhr) {
                    currentRequest = null;
                    productContainer.removeClass("loading");
                }

            }

        });

    }

    // ==========================================
    // 4. TÌM KIẾM SẢN PHẨM
    // ==========================================

    filterForm.on("submit", function (event) {

        event.preventDefault();

        clearTimeout(searchTimer);

        loadProducts(1);

    });

    // Tìm kiếm tự động sau 500ms
    searchInput.on("input", function () {

        clearTimeout(searchTimer);

        searchTimer = setTimeout(function () {

            loadProducts(1);

        }, 500);

    });

    // ==========================================
    // 5. LỌC THEO DANH MỤC
    // ==========================================

    categoryFilter.on("change", function () {

        loadProducts(1);

    });

    // ==========================================
    // 6. LÀM MỚI BỘ LỌC
    // ==========================================

    $("#btnResetFilter").on("click", function () {

        searchInput.val("");
        categoryFilter.val("");

        clearTimeout(searchTimer);

        loadProducts(1);

    });

    // ==========================================
    // 7. PHÂN TRANG BẰNG AJAX
    // ==========================================

    productContainer.on(
        "click",
        ".product-pagination a",
        function (event) {

            event.preventDefault();

            const page = $(this).data("page");

            loadProducts(page);

        }
    );

    // ==========================================
    // 8. XÁC NHẬN XÓA SẢN PHẨM
    // ==========================================

    productContainer.on(
        "click",
        ".btn-delete",
        function (event) {

            event.preventDefault();

            const productId = $(this).data("id");

            if (!productId) {

                showMessage(
                    "Không tìm thấy mã sản phẩm!",
                    "error"
                );

                return;
            }

            const confirmed = confirm(
                "Bạn có chắc chắn muốn xóa sản phẩm này không?"
            );

            if (confirmed) {

                showMessage(
                    "Chức năng xóa sẽ được kết nối ở bước tiếp theo.",
                    "success"
                );

            }

        }
    );

});
