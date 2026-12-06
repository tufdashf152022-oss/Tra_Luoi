$(function () {
    function formatMoney(num) {
        return Number(num).toLocaleString("vi-VN") + "đ";
    }

    function getCart() {
        return JSON.parse(localStorage.getItem("traluoi_cart") || "[]");
    }

    function saveCart(cart) {
        localStorage.setItem("traluoi_cart", JSON.stringify(cart));
        if (typeof updateHeaderCartCount === "function") {
            updateHeaderCartCount();
        }
    }

    function renderCart() {
        var cart = getCart();
        if (cart.length === 0) {
            $("#cart-main-layout").hide();
            $("#empty-cart-box").show();
            return;
        }

        $("#empty-cart-box").hide();
        $("#cart-main-layout").show();

        var html = "";
        var totalQty = 0;
        var totalMoney = 0;

        cart.forEach(function (item, idx) {
            var itemTotal = item.unitPrice * item.quantity;
            totalQty += item.quantity;
            totalMoney += itemTotal;

            var toppingText = item.toppings && item.toppings.length > 0
                ? " + " + item.toppings.map(t => t.name).join(", ")
                : "";

            html += `
                <div class="cart-item">
                    <img src="${item.productImage}" alt="${item.productName}" />
                    <div class="item-details">
                        <h4>${item.productName}</h4>
                        <p class="item-opts">Size ${item.size} | ${item.iceLevel}${toppingText}</p>
                        <span class="item-unit">${formatMoney(item.unitPrice)} / ly</span>
                    </div>
                    <div class="item-qty">
                        <button type="button" class="qty-btn btn-minus" data-index="${idx}">-</button>
                        <span>${item.quantity}</span>
                        <button type="button" class="qty-btn btn-plus" data-index="${idx}">+</button>
                    </div>
                    <div class="item-subtotal">${formatMoney(itemTotal)}</div>
                    <button type="button" class="btn-remove" data-index="${idx}" title="Xóa món"><i class="bi bi-trash"></i></button>
                </div>
            `;
        });

        $("#cart-items-list").html(html);

        var finalTotal = Math.max(0, totalMoney - discountAmount);

        $("#summary-qty").text(totalQty + " ly");
        $("#summary-discount").text(formatMoney(discountAmount));
        $("#summary-total").text(formatMoney(finalTotal));
        $("#qr-pay-amount").text(formatMoney(finalTotal));

        var points = Math.floor(finalTotal / 10000);
        $("#preview-points").text(points);
        $("#payment-qr-section").hide();
        $("#btn-show-qr").show();
    }
    var appliedDiscountCode = "";
    var discountAmount = 0;

    function calculateTotal(cart) {
        var total = 0;

        cart.forEach(function (item) {
            total += item.unitPrice * item.quantity;
        });

        return total;
    }

    function resetDiscount() {
        appliedDiscountCode = "";
        discountAmount = 0;

        $("#discount-message").text("");
        $("#summary-discount").text("0đ");
        $("#discount-code").val("");
    }
    $(document).on("click", ".btn-plus", function () {
        var idx = $(this).data("index");
        var cart = getCart();
        cart[idx].quantity += 1;
        saveCart(cart);
        resetDiscount();
        renderCart();
    });

    $(document).on("click", ".btn-minus", function () {
        var idx = $(this).data("index");
        var cart = getCart();
        if (cart[idx].quantity > 1) {
            cart[idx].quantity -= 1;
        } else {
            cart.splice(idx, 1);
        }
        saveCart(cart);
        resetDiscount();
        renderCart();
    });

    $(document).on("click", ".btn-remove", function () {
        var idx = $(this).data("index");
        var cart = getCart();
        cart.splice(idx, 1);
        saveCart(cart);
        resetDiscount();
        renderCart();
    });

    $("#btn-show-qr").click(function () {
        var name = $("#cus-name").val().trim();
        var phone = $("#cus-phone").val().trim();

        if (!name || !phone) {
            alert("Vui lòng nhập Họ tên và Số điện thoại trước khi thanh toán!");
            return;
        }

        var cart = getCart();
        var totalMoney = calculateTotal(cart);
        var finalTotal = Math.max(0, totalMoney - discountAmount);

        $(this).hide();
        $("#payment-qr-section").slideDown();

        var qrBox = document.getElementById("payment-qrcode");
        qrBox.innerHTML = "";
        var qrContent = "THANH TOAN TRA LUOI | KH: " + name + " | SDT: " + phone + " | SO TIEN: " + finalTotal + " VND";

        if (typeof QRCode !== "undefined") {
            new QRCode(qrBox, {
                text: qrContent,
                width: 180,
                height: 180,
                colorDark: "#5B3A29",
                colorLight: "#ffffff"
            });
        }
    });

    $("#btn-confirm-paid").click(function () {
        var cart = getCart();
        if (cart.length === 0) return;

        var totalMoney = calculateTotal(cart);
        var finalTotal = Math.max(0, totalMoney - discountAmount);

        var payload = {
            CustomerName: $("#cus-name").val().trim(),
            CustomerPhone: $("#cus-phone").val().trim(),
            CustomerEmail: $("#cus-email").val().trim(),
            CustomerAddress: $("#cus-address").val().trim(),
            Note: $("#order-note").val().trim(),
            TotalAmount: finalTotal,
            DiscountCode: appliedDiscountCode,
            Items: cart.map(function (item) {
                return {
                    ProductId: item.productId,
                    ProductName: item.productName,
                    Size: item.size,
                    IceLevel: item.iceLevel,
                    Quantity: item.quantity,
                    UnitPrice: item.unitPrice,
                    Toppings: item.toppings
                };
            })
        };

        var btn = $(this);
        btn.prop("disabled", true).text("Đang xử lý đơn hàng...");

        $.ajax({
            url: "/Index/CheckoutAjax",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(payload),
            success: function (res) {
                if (res.success) {
                    localStorage.removeItem("traluoi_cart");
                    if (typeof updateHeaderCartCount === "function") {
                        updateHeaderCartCount();
                    }

                    $("#cart-main-layout").hide();
                    $("#success-order-code").text(res.orderCode);

                    if (res.isMember) {
                        $("#success-points-msg").text("Bạn đã được cộng thêm +" + res.earnedPoints + " điểm tích lũy vào thẻ thành viên!");
                    } else {
                        $("#success-points-msg").text("Đơn hàng khách vãng lai (không tích điểm).");
                    }

                    $("#order-success-box").fadeIn();
                } else {
                    alert(res.message);
                    btn.prop("disabled", false).html('<i class="bi bi-check-circle-fill"></i> Xác nhận đã thanh toán');
                }
            }
        });
    });

    renderCart();
});
