
document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // 1. KHAI BÁO ELEMENT
    // =====================================

    const adminWrapper = document.querySelector(".admin-wrapper");
    const sidebarToggle = document.getElementById("sidebarToggle");
    const adminToast = document.getElementById("adminToast");

    // =====================================
    // 2. ĐÓNG / MỞ SIDEBAR
    // =====================================

    if (sidebarToggle && adminWrapper) {

        sidebarToggle.addEventListener("click", function () {

            if (window.innerWidth <= 768) {

                adminWrapper.classList.toggle("mobile-sidebar-open");

            } else {

                adminWrapper.classList.toggle("sidebar-collapsed");

            }

        });

    }

    // Đóng sidebar khi click ra ngoài trên điện thoại

    document.addEventListener("click", function (event) {

        if (window.innerWidth <= 768 &&
            adminWrapper &&
            adminWrapper.classList.contains("mobile-sidebar-open")) {

            const sidebar = document.getElementById("adminSidebar");

            if (
                sidebar &&
                !sidebar.contains(event.target) &&
                !sidebarToggle.contains(event.target)
            ) {

                adminWrapper.classList.remove("mobile-sidebar-open");

            }

        }

    });


    // =====================================
    // 3. HIỂN THỊ NGÀY THÁNG
    // =====================================

    function displayCurrentDate() {

        const now = new Date();

        const options = {
            weekday: "long",
            day: "2-digit",
            month: "2-digit",
            year: "numeric"
        };

        const formattedDate = now.toLocaleDateString(
            "vi-VN",
            options
        );

        const currentDate = document.getElementById("currentDate");
        const dashboardDate = document.getElementById("dashboardDate");

        if (currentDate) {
            currentDate.textContent = formattedDate;
        }

        if (dashboardDate) {
            dashboardDate.textContent = formattedDate;
        }

    }

    displayCurrentDate();


    // =====================================
    // 4. HIỂN THỊ TOAST
    // =====================================

    let toastTimeout;

    function showToast(message) {

        if (!adminToast) return;

        adminToast.textContent = message;

        adminToast.classList.add("show");

        clearTimeout(toastTimeout);

        toastTimeout = setTimeout(function () {

            adminToast.classList.remove("show");

        }, 2500);

    }


    // =====================================
    // 5. MENU ĐANG PHÁT TRIỂN
    // =====================================

    const comingSoonLinks = document.querySelectorAll(".coming-soon");

    comingSoonLinks.forEach(function (link) {

        link.addEventListener("click", function (event) {

            event.preventDefault();

            showToast("Chức năng đang được phát triển!");

        });

    });


    // =====================================
    // 6. THÔNG BÁO
    // =====================================

    const notificationButton = document.querySelector(".notification-btn");

    if (notificationButton) {

        notificationButton.addEventListener("click", function () {

            showToast("Bạn hiện chưa có thông báo mới!");

        });

    }


    // =====================================
    // 7. TỰ ĐỘNG ĐIỀU CHỈNH SIDEBAR
    // =====================================

    window.addEventListener("resize", function () {

        if (!adminWrapper) return;

        if (window.innerWidth > 768) {

            adminWrapper.classList.remove("mobile-sidebar-open");

        } else {

            adminWrapper.classList.remove("sidebar-collapsed");

        }

    });


});
