
const toggleSidebar = document.getElementById("toggleSidebar");
const sidebar = document.getElementById("sidebar");

if (toggleSidebar && sidebar) {
    toggleSidebar.addEventListener("click", function () {
        sidebar.classList.toggle("collapsed");
    });
}

document.querySelectorAll(".status-select").forEach(function (select) {
    select.addEventListener("change", function () {
        select.form.submit();
    });
});
