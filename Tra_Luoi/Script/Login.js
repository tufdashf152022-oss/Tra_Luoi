function doiTab(target) {
    var btnLogin = document.getElementById("btn-tab-login");
    var btnRegister = document.getElementById("btn-tab-register");
    var formLogin = document.getElementById("form-login");
    var formRegister = document.getElementById("form-register");

    if (target === "login") {
        btnLogin.classList.add("active");
        btnRegister.classList.remove("active");
        formLogin.style.display = "block";
        formRegister.style.display = "none";
    } else {
        btnRegister.classList.add("active");
        btnLogin.classList.remove("active");
        formLogin.style.display = "none";
        formRegister.style.display = "block";
    }

    $(".alert-error").hide();
}

$(function () {
    // Gửi AJAX Đăng nhập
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

    // Gửi AJAX Đăng ký (Lưu dữ liệu xuống 3 bảng SQL)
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
