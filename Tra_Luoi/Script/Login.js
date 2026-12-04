// Hàm chuyển tab Đăng nhập <-> Đăng ký <-> Quét mã QR mua ngay
function doiTab(target) {
    var btnLogin = document.getElementById("btn-tab-login");
    var btnRegister = document.getElementById("btn-tab-register");
    var btnQr = document.getElementById("btn-tab-qr");

    var formLogin = document.getElementById("form-login");
    var formRegister = document.getElementById("form-register");
    var boxQr = document.getElementById("box-qr");

    btnLogin.classList.remove("active");
    btnRegister.classList.remove("active");
    if (btnQr) btnQr.classList.remove("active");

    formLogin.style.display = "none";
    formRegister.style.display = "none";
    if (boxQr) boxQr.style.display = "none";

    if (target === "login") {
        btnLogin.classList.add("active");
        formLogin.style.display = "block";
    } else if (target === "register") {
        btnRegister.classList.add("active");
        formRegister.style.display = "block";
    } else if (target === "qr") {
        if (btnQr) btnQr.classList.add("active");
        if (boxQr) boxQr.style.display = "flex";

        // Vẽ mã QR ngay khi khung tab QR hiển thị
        var qrBox = document.getElementById("qrcode-container");
        if (qrBox && typeof QRCode !== "undefined") {
            var qrUrl = qrBox.getAttribute("data-url");
            qrBox.innerHTML = "";
            new QRCode(qrBox, {
                text: qrUrl,
                width: 190,
                height: 190,
                colorDark: "#5B3A29",
                colorLight: "#ffffff"
            });
        }
    }

    $(".alert-error").hide();
}


$(function () {
    // 1. Tự động vẽ mã QR sắc nét vào khung #qrcode-container
    var qrBox = document.getElementById("qrcode-container");
    if (qrBox && typeof QRCode !== "undefined") {
        var qrUrl = qrBox.getAttribute("data-url");
        qrBox.innerHTML = ""; // Xóa trống trước khi vẽ
        new QRCode(qrBox, {
            text: qrUrl,
            width: 180,
            height: 180,
            colorDark: "#5B3A29",
            colorLight: "#ffffff"
        });
    }

    // 2. Gửi AJAX Đăng nhập
    $("#form-login").submit(function (e) {
        e.preventDefault();

        $.ajax({
            url: "/Index/LoginAjax",
            type: "POST",
            data: $(this).serialize(),
            success: function (res) {
                if (res.success) {
                    window.location.href = res.redirectUrl;
                } else {
                    $("#login-error").text(res.message).show();
                }
            }
        });
    });

    // 3. Gửi AJAX Đăng ký (Lưu dữ liệu xuống 3 bảng SQL)
    $("#form-register").submit(function (e) {
        e.preventDefault();

        $.ajax({
            url: "/Index/RegisterAjax",
            type: "POST",
            data: $(this).serialize(),
            success: function (res) {
                if (res.success) {
                    window.location.href = res.redirectUrl;
                } else {
                    $("#register-error").text(res.message).show();
                }
            }
        });
    });
});
