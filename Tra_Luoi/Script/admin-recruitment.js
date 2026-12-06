
document.addEventListener("DOMContentLoaded", function () {
    var searchTimer;

    // =====================================
    // KHỞI TẠO TRANG
    // =====================================

    loadRecruitments();
    loadRecruitmentStatuses();

    // =====================================
    // HÀM GỌI AJAX
    // =====================================

    function request(url, options) {
        return fetch(url, options || {})
            .then(function (response) {
                if (!response.ok) {
                    throw new Error("Request failed: " + response.status);
                }

                return response;
            });
    }

    function getAntiForgeryToken() {
        var token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        return token ? token.value : "";
    }

    // =====================================
    // TÌM KIẾM
    // =====================================

    var searchInput = document.getElementById("recruitmentSearch");

    if (searchInput) {
        searchInput.addEventListener("input", function () {
            clearTimeout(searchTimer);

            searchTimer = setTimeout(function () {
                loadRecruitments(1);
            }, 400);
        });
    }

    // =====================================
    // LỌC TRẠNG THÁI
    // =====================================

    var statusSelect = document.getElementById("recruitmentStatus");

    if (statusSelect) {
        statusSelect.addEventListener("change", function () {
            loadRecruitments(1);
        });
    }

    // =====================================
    // MỞ FORM THÊM
    // =====================================

    var addButton = document.getElementById("btnAddRecruitment");

    if (addButton) {
        addButton.addEventListener("click", function () {
            openRecruitmentForm();
        });
    }

    // =====================================
    // ĐÓNG MODAL
    // =====================================

    var closeButton = document.getElementById("btnCloseRecruitmentModal");

    if (closeButton) {
        closeButton.addEventListener("click", closeRecruitmentModal);
    }

    var modal = document.getElementById("recruitmentModal");

    if (modal) {
        modal.addEventListener("click", function (e) {
            if (e.target === modal) {
                closeRecruitmentModal();
            }
        });
    }

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") {
            closeRecruitmentModal();
        }
    });

    // =====================================
    // TẢI DANH SÁCH TUYỂN DỤNG
    // =====================================

    function loadRecruitments(page) {
        page = page || 1;

        var list = document.getElementById("recruitmentList");

        if (!list) return;

        list.innerHTML =
            '<div class="loading-message">Đang tải dữ liệu...</div>';

        var search = searchInput ? searchInput.value : "";
        var status = statusSelect ? statusSelect.value : "";

        var params = new URLSearchParams({
            search: search,
            status: status,
            page: page
        });

        request("/AdminContent/LoadRecruitments?" + params.toString())
            .then(function (response) {
                return response.text();
            })
            .then(function (html) {
                list.innerHTML = html;
            })
            .catch(function () {
                list.innerHTML =
                    '<div class="loading-message">Không thể tải danh sách tuyển dụng.</div>';
            });
    }

    // =====================================
    // TẢI DANH SÁCH TRẠNG THÁI
    // =====================================

    function loadRecruitmentStatuses() {
        request("/AdminContent/GetRecruitmentStatuses")
            .then(function (response) {
                return response.json();
            })
            .then(function (response) {
                if (!response || !response.success) return;

                if (!statusSelect) return;

                while (statusSelect.options.length > 1) {
                    statusSelect.remove(1);
                }

                response.data.forEach(function (status) {
                    var option = document.createElement("option");
                    option.value = status;
                    option.textContent = status;

                    statusSelect.appendChild(option);
                });
            })
            .catch(function () {
                console.error("Không thể tải trạng thái tuyển dụng.");
            });
    }

    // =====================================
    // MỞ FORM THÊM / SỬA
    // =====================================

    function openRecruitmentForm(id) {
        var url = "/AdminContent/RecruitmentForm";

        if (id) {
            url += "?id=" + encodeURIComponent(id);
        }

        var content = document.getElementById("recruitmentFormContent");
        var title = document.getElementById("recruitmentModalTitle");
        var recruitmentModal = document.getElementById("recruitmentModal");

        if (!content || !recruitmentModal) return;

        content.innerHTML =
            '<div class="loading-message">Đang tải biểu mẫu...</div>';

        if (title) {
            title.textContent = id
                ? "Cập nhật tin tuyển dụng"
                : "Thêm tin tuyển dụng";
        }

        recruitmentModal.classList.add("active");

        request(url)
            .then(function (response) {
                return response.text();
            })
            .then(function (html) {
                content.innerHTML = html;
            })
            .catch(function () {
                content.innerHTML =
                    '<div class="loading-message">Không thể tải biểu mẫu tuyển dụng.</div>';
            });
    }

    // =====================================
    // ĐÓNG MODAL
    // =====================================

    function closeRecruitmentModal() {
        var recruitmentModal = document.getElementById("recruitmentModal");
        var content = document.getElementById("recruitmentFormContent");

        if (recruitmentModal) {
            recruitmentModal.classList.remove("active");
        }

        if (content) {
            content.innerHTML = "";
        }
    }

    // =====================================
    // SỰ KIỆN TỪ DANH SÁCH AJAX
    // =====================================

    document.addEventListener("click", function (e) {

        // Mở form sửa
        var editButton = e.target.closest(".btn-edit-recruitment");

        if (editButton) {
            var editId = editButton.dataset.id;

            if (editId) {
                openRecruitmentForm(editId);
            }

            return;
        }

        // Xóa tin tuyển dụng
        var deleteButton = e.target.closest(".btn-delete-recruitment");

        if (deleteButton) {
            var deleteId = deleteButton.dataset.id;

            if (!deleteId) {
                alert("Không xác định được tin tuyển dụng.");
                return;
            }

            if (!confirm("Bạn có chắc chắn muốn xóa tin tuyển dụng này?")) {
                return;
            }

            var token = getAntiForgeryToken();

            var formData = new URLSearchParams();
            formData.append("id", deleteId);
            formData.append("__RequestVerificationToken", token);

            request("/AdminContent/DeleteRecruitment", {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8"
                },
                body: formData.toString()
            })
                .then(function (response) {
                    return response.json();
                })
                .then(function (response) {
                    alert(response.message);

                    if (response.success) {
                        loadRecruitments();
                    }
                })
                .catch(function () {
                    alert("Không thể xóa tin tuyển dụng. Vui lòng thử lại.");
                });

            return;
        }

        // Phân trang
        var pageButton = e.target.closest(".recruitment-page");

        if (pageButton) {
            e.preventDefault();

            var page = pageButton.dataset.page;

            if (page) {
                loadRecruitments(parseInt(page, 10));
            }
        }
    });

    // =====================================
    // HIỆN / ẨN THÔNG TIN CỬA HÀNG
    // =====================================

    document.addEventListener("change", function (e) {
        if (!e.target.classList.contains("recruitment-store-checkbox")) {
            return;
        }

        var storeItem = e.target.closest(".recruitment-store-item");

        if (!storeItem) return;

        var fields = storeItem.querySelector(".recruitment-store-fields");

        if (fields) {
            fields.style.display = e.target.checked ? "block" : "none";
        }
    });

    // =====================================
    // LƯU FORM THÊM / SỬA
    // =====================================

    document.addEventListener("submit", function (e) {
        if (e.target.id !== "recruitmentForm") return;

        e.preventDefault();

        var form = e.target;
        var submitButton = form.querySelector('[type="submit"]');

        // Thu thập cửa hàng được chọn
        var stores = [];
        var storeItems = form.querySelectorAll(".recruitment-store-item");

        storeItems.forEach(function (item) {
            var checkbox = item.querySelector(".recruitment-store-checkbox");

            if (!checkbox || !checkbox.checked) return;

            var headcountInput = item.querySelector(".store-headcount");
            var deadlineInput = item.querySelector(".store-deadline");

            var headcount = parseInt(headcountInput.value, 10);

            if (!headcount || headcount < 1) {
                headcount = 1;
            }

            stores.push({
                Store_ID: parseInt(item.dataset.storeId, 10),
                Headcount: headcount,
                Application_Deadline:
                    deadlineInput && deadlineInput.value
                        ? deadlineInput.value
                        : null
            });
        });

        if (stores.length === 0) {
            alert("Vui lòng chọn ít nhất một cửa hàng tuyển dụng.");
            return;
        }

        var storesJson = form.querySelector("#storesJson");

        if (storesJson) {
            storesJson.value = JSON.stringify(stores);
        }

        var formData = new FormData(form);

        if (submitButton) {
            submitButton.disabled = true;
        }

        request("/AdminContent/SaveRecruitment", {
            method: "POST",
            body: formData
        })
            .then(function (response) {
                return response.json();
            })
            .then(function (response) {
                alert(response.message);

                if (response.success) {
                    closeRecruitmentModal();
                    loadRecruitments();
                }
            })
            .catch(function () {
                alert("Không thể lưu tin tuyển dụng. Vui lòng thử lại.");
            })
            .finally(function () {
                if (submitButton) {
                    submitButton.disabled = false;
                }
            });
    });
});
