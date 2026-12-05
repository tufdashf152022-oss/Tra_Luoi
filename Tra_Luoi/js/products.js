document.addEventListener("DOMContentLoaded", function () {

    // Tìm các khu vực sản phẩm trên trang
    const products = document.querySelectorAll(".product-container");

    products.forEach(function (product) {

        // =========================
        // LẤY CÁC PHẦN TỬ TĨNH
        // =========================

        const sizeButtons = product.querySelectorAll(".size button");
        const iceOptions = product.querySelectorAll('input[name="ice"]');
        const quantityInput = product.querySelector("#quantity");
        const totalPrice = product.querySelector("#totalPrice");
        const basePrice = product.querySelector("#basePrice");
        const toppingSummary = product.querySelector("#toppingSummary");

        // Nếu trang không có chức năng tính giá thì bỏ qua
        if (!sizeButtons.length || !totalPrice || !quantityInput) {
            return;
        }

        // =========================
        // ĐỊNH DẠNG TIỀN
        // =========================

        function formatPrice(price) {
            return price.toLocaleString("vi-VN") + "đ";
        }

        // =========================
        // LẤY GIÁ SIZE
        // =========================

        function getSizePrice(button) {
            if (button.dataset.price !== undefined) {
                return Number(button.dataset.price) || 0;
            }

            const size = button.dataset.size;
            const defaultPrices = {
                S: 25000,
                M: 30000,
                L: 35000
            };

            return defaultPrices[size] || 0;
        }

        // =========================
        // TÌM SIZE ĐANG CHỌN
        // =========================

        function getSelectedSizeButton() {
            return product.querySelector(".size button.active") || sizeButtons[0];
        }

        // =========================
        // TÍNH TỔNG TIỀN
        // =========================

        function updateTotal() {
            const selectedSize = getSelectedSizeButton();
            const sizePrice = getSizePrice(selectedSize);

            // Quét lại danh sách checkbox hiện có trên giao diện (bao gồm cả checkbox do AJAX sinh ra)
            const currentToppings = product.querySelectorAll(".topping-checkbox");
            let toppingPrice = 0;

            currentToppings.forEach(function (checkbox) {
                if (checkbox.checked) {
                    toppingPrice += Number(checkbox.dataset.price) || 0;
                }
            });

            // Lấy số lượng
            let quantity = parseInt(quantityInput.value, 10);
            if (isNaN(quantity) || quantity < 1) {
                quantity = 1;
            }

            const maxQuantity = Number(quantityInput.max) || 99;
            if (quantity > maxQuantity) {
                quantity = maxQuantity;
            }

            quantityInput.value = quantity;

            // Tổng tiền
            const total = (sizePrice + toppingPrice) * quantity;

            // Hiển thị giá
            if (basePrice) {
                basePrice.textContent = formatPrice(sizePrice);
            }

            totalPrice.textContent = formatPrice(total);

            updateSummary();
        }

        // =========================
        // CẬP NHẬT TÓM TẮT
        // =========================

        function updateSummary() {
            if (!toppingSummary) {
                return;
            }

            const selectedOptions = [];

            // Lượng đá
            iceOptions.forEach(function (ice) {
                if (ice.checked) {
                    selectedOptions.push(ice.value);
                }
            });

            // Quét lại danh sách Topping hiện có
            const currentToppings = product.querySelectorAll(".topping-checkbox");
            currentToppings.forEach(function (checkbox) {
                if (checkbox.checked) {
                    const label = checkbox.closest("label");
                    if (label) {
                        const nameElement = label.querySelector("span");
                        if (nameElement) {
                            selectedOptions.push(
                                nameElement.textContent.split(" (+")[0].trim()
                            );
                        }
                    }
                }
            });

            toppingSummary.textContent =
                selectedOptions.length > 0
                    ? selectedOptions.join(", ")
                    : "Chưa chọn tùy chỉnh";
        }

        // =========================
        // SỰ KIỆN CHỌN SIZE
        // =========================

        sizeButtons.forEach(function (button) {
            button.addEventListener("click", function () {
                sizeButtons.forEach(function (btn) {
                    btn.classList.remove("active");
                });
                button.classList.add("active");
                updateTotal();
            });
        });

        // =========================
        // SỰ KIỆN CHỌN TOPPING (BẮT SỰ KIỆN CHO PHẦN TỬ SINH RA TỪ AJAX)
        // =========================

        product.addEventListener("change", function (e) {
            if (e.target && e.target.classList.contains("topping-checkbox")) {
                updateTotal();
            }
        });

        // =========================
        // SỰ KIỆN CHỌN ĐÁ
        // =========================

        iceOptions.forEach(function (ice) {
            ice.addEventListener("change", updateSummary);
        });

        // =========================
        // SỰ KIỆN SỐ LƯỢNG
        // =========================

        quantityInput.addEventListener("input", updateTotal);
        quantityInput.addEventListener("change", updateTotal);

        // =========================
        // KHỞI TẠO
        // =========================

        updateTotal();
        // =========================
        // THÊM VÀO GIỎ HÀNG & MUA NGAY
        // =========================

        function addCurrentProductToCart(redirectToCart) {
            const prodId = product.dataset.productId || "";
            const prodName = product.querySelector("#product-name")?.textContent.trim() || "Sản phẩm";
            const prodImg = product.querySelector(".product-image img")?.getAttribute("src") || "";
            const selectedSize = getSelectedSizeButton();
            const sizeName = selectedSize ? selectedSize.dataset.size : "M";
            const sizePrice = getSizePrice(selectedSize);

            let selectedIce = "Đá bình thường";
            iceOptions.forEach(function (ice) {
                if (ice.checked) selectedIce = ice.value;
            });

            let toppingPrice = 0;
            const selectedToppings = [];
            const currentToppings = product.querySelectorAll(".topping-checkbox");
            currentToppings.forEach(function (cb) {
                if (cb.checked) {
                    const price = Number(cb.dataset.price) || 0;
                    toppingPrice += price;
                    const labelSpan = cb.closest("label")?.querySelector("span");
                    const tpName = labelSpan ? labelSpan.textContent.split(" (+")[0].trim() : "Topping";
                    selectedToppings.push({ id: cb.value, name: tpName, price: price });
                }
            });

            const qty = parseInt(quantityInput.value, 10) || 1;
            const unitPrice = sizePrice + toppingPrice;

            const tpKey = selectedToppings.map(t => t.id).sort().join(",");
            const uniqueKey = `${prodId}_${sizeName}_${selectedIce}_${tpKey}`;

            let cart = JSON.parse(localStorage.getItem("traluoi_cart") || "[]");
            const existingIndex = cart.findIndex(item => item.key === uniqueKey);

            if (existingIndex > -1) {
                cart[existingIndex].quantity += qty;
            } else {
                cart.push({
                    key: uniqueKey,
                    productId: prodId,
                    productName: prodName,
                    productImage: prodImg,
                    size: sizeName,
                    iceLevel: selectedIce,
                    toppings: selectedToppings,
                    unitPrice: unitPrice,
                    quantity: qty
                });
            }

            localStorage.setItem("traluoi_cart", JSON.stringify(cart));
            if (typeof updateHeaderCartCount === "function") {
                updateHeaderCartCount();
            }

            if (redirectToCart) {
                window.location.href = "/Index/Cart";
            } else {
                alert("Đã thêm \"" + prodName + "\" vào giỏ hàng!");
            }
        }

        const btnAdd = product.querySelector(".btn-add");
        const btnOrder = product.querySelector(".order-btn");

        if (btnAdd) {
            btnAdd.addEventListener("click", function () {
                addCurrentProductToCart(false);
            });
        }

        if (btnOrder) {
            btnOrder.addEventListener("click", function () {
                addCurrentProductToCart(true);
            });
        }

    });

});
