
$(function () {
    var prodId = $(".product-container").attr("data-product-id") || "";
    var productName = $("#product-name").text().trim();
    var productImage = $(".product-image img").attr("src");

    // Giá sản phẩm theo size đang chọn
    function getSizePrice() {
        return Number($(".size button.active").attr("data-price")) || 0;
    }

    // Lấy danh sách topping được chọn
    function getSelectedToppings() {
        var toppings = [];

        $(".topping-checkbox:checked").each(function () {
            toppings.push({
                id: $(this).val(),
                name: $(this).attr("data-name"),
                price: Number($(this).attr("data-price")) || 0
            });
        });

        return toppings;
    }

    // Tính tổng giá topping
    function getToppingPrice(toppings) {
        var total = 0;

        toppings.forEach(function (item) {
            total += item.price;
        });

        return total;
    }

    // Cập nhật tổng tiền hiển thị
    function updateTotalPrice() {
        var sizePrice = getSizePrice();
        var toppings = getSelectedToppings();
        var toppingPrice = getToppingPrice(toppings);

        var quantity = parseInt($("#quantity").val()) || 1;

        if (quantity < 1) {
            quantity = 1;
            $("#quantity").val(1);
        }

        var totalPrice = (sizePrice + toppingPrice) * quantity;

        $("#totalPrice").text(
            totalPrice.toLocaleString("vi-VN") + "đ"
        );
    }

    // Tải topping từ database
    if (prodId !== "") {
        $.ajax({
            url: "/Index/GetToppings",
            type: "GET",
            data: { id: prodId },

            success: function (response) {
                $("#topping-list").html("");

                if (response != null && response.length > 0) {
                    $("#topping-box-area").show();

                    $(response).each(function (i, e) {
                        var priceFormatted = Number(e.Price).toLocaleString("vi-VN");

                        var label = $("<label/>");

                        var checkbox = $('<input type="checkbox" class="topping-checkbox" />')
                            .val(e.Id)
                            .attr("data-price", e.Price)
                            .attr("data-name", e.Name);

                        var span = $("<span/>").text(
                            e.Name + " (+" + priceFormatted + "đ)"
                        );

                        checkbox.appendTo(label);
                        span.appendTo(label);
                        label.appendTo("#topping-list");
                    });
                } else {
                    $("#topping-box-area").hide();
                }

                updateTotalPrice();
            },

            error: function () {
                console.log("Không tải được danh sách topping.");
            }
        });
    }

    // Chọn size
    $(".size button").click(function () {
        $(".size button").removeClass("active");
        $(this).addClass("active");

        updateTotalPrice();
    });

    // Chọn hoặc bỏ chọn topping
    $(document).on("change", ".topping-checkbox", function () {
        updateTotalPrice();
    });

    // Thay đổi số lượng
    $("#quantity").on("input change", function () {
        updateTotalPrice();
    });

    // Hàm thêm sản phẩm vào giỏ hàng
    function addToCart() {
        var sizePrice = getSizePrice();
        var toppings = getSelectedToppings();
        var toppingPrice = getToppingPrice(toppings);

        var quantity = parseInt($("#quantity").val()) || 1;

        if (quantity < 1 || quantity > 99) {
            alert("Số lượng phải từ 1 đến 99.");
            return false;
        }

        // Giá một sản phẩm đã bao gồm topping
        var unitPrice = sizePrice + toppingPrice;

        var item = {
            productId: prodId,
            productName: productName,
            productImage: productImage,
            size: $(".size button.active").attr("data-size"),
            iceLevel: $("input[name='ice']:checked").val(),
            sugarLevel: $("input[name='sugar']:checked").val(),
            quantity: quantity,
            unitPrice: unitPrice,
            toppings: toppings
        };

        // Lấy giỏ hàng hiện tại
        var cart = JSON.parse(localStorage.getItem("traluoi_cart") || "[]");

        // Thêm sản phẩm mới
        cart.push(item);

        // Lưu lại giỏ hàng
        localStorage.setItem("traluoi_cart", JSON.stringify(cart));

        // Cập nhật số lượng trên header nếu có hàm
        if (typeof updateHeaderCartCount === "function") {
            updateHeaderCartCount();
        }

        return true;
    }

    // Nút thêm vào giỏ hàng
    $(".btn-add").click(function () {
        if (addToCart()) {
            alert("Đã thêm sản phẩm vào giỏ hàng!");
        }
    });

    // Nút mua ngay
    $(".order-btn").click(function () {
        if (addToCart()) {
            window.location.href = "/Index/Giohang";
        }
    });

    // Hiển thị giá ban đầu
    updateTotalPrice();
});
