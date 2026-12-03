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

    });

});
