$(function () {
    var catId = $(".menu-layout").attr("data-selected-cat") || "";

    function loadData(page) {
        $.ajax({
            url: "/Index/LoadMenu",
            data: { catId: catId, pageNo: page },
            success: function (res) {
                $("#menu-result").html(res);
            }
        });
    }

    // Bấm chọn loại bên trái
    $(".cat-link").click(function () {
        $(".cat-link").removeClass("active");
        $(this).addClass("active");
        catId = $(this).data("id");
        loadData(0);
    });

    // Bấm chuyển trang 1, 2, 3 bên dưới
    $(document).on("click", ".page-btn", function () {
        loadData($(this).data("page"));
    });

    // Tải trang 1 lúc mới vào
    loadData(0);
});
