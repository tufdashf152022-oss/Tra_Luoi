$(function () {
    var prodId = $(".product-container").attr("data-product-id") || "";

    if (prodId !== "") {
        $.ajax({
            url: "/Index/GetToppings",
            data: { id: prodId },
            success: function (response) {
                if (response != null && response.length > 0) {
                    $("#topping-box-area").show();
                    $("#topping-list").html("");

                    $(response).each(function (i, e) {
                        var priceFormatted = Number(e.Price).toLocaleString('vi-VN');
                        var label = $("<label/>");
                        var checkbox = $('<input type="checkbox" class="topping-checkbox" />')
                            .val(e.Id)
                            .attr("data-price", e.Price);
                        var span = $("<span/>").html(e.Name + " (+" + priceFormatted + "đ)");

                        checkbox.appendTo(label);
                        span.appendTo(label);
                        label.appendTo("#topping-list");
                    });
                }
            }
        });
    }
});
