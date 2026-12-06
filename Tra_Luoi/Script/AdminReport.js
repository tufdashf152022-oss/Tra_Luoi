
$(function () {

    var reportPage = $("#report-page");

    if (reportPage.length === 0) {
        return;
    }

    var summaryUrl = reportPage.attr("data-summary-url");

    // Định dạng số
    function formatNumber(value) {
        return Number(value || 0).toLocaleString("vi-VN");
    }

    // Tải số liệu thống kê bằng AJAX
    function loadReportSummary() {

        $.ajax({
            url: summaryUrl,
            type: "GET",
            dataType: "json",

            success: function (response) {

                if (response == null) {
                    $("#report-error").show();
                    return;
                }

                $("#totalOrders").text(
                    formatNumber(response.TotalOrders)
                );

                $("#totalProducts").text(
                    formatNumber(response.TotalProducts)
                );

                $("#totalCustomers").text(
                    formatNumber(response.TotalCustomers)
                );

                $("#totalMembers").text(
                    formatNumber(response.TotalMembers)
                );

                $("#report-error").hide();
            },

            error: function () {

                $("#report-error").show();

                $("#totalOrders").text("—");
                $("#totalProducts").text("—");
                $("#totalCustomers").text("—");
                $("#totalMembers").text("—");
            }
        });
    }

    // Khởi tạo
    loadReportSummary();

});
