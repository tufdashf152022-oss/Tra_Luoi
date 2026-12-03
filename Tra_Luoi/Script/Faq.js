
$(document).ready(function () {

    // TÌM KIẾM FAQ BẰNG AJAX
    function searchFAQ() {

        var searchName = $("#searchFAQ").val();

        $.ajax({
            url: $("#btnSearchFAQ").data("url"),
            type: 'GET',
            data: {
                searchName: searchName
            },

            success: function (result) {

                // Xóa kết quả cũ
                $("#faqResult").empty();

                if (result.Data.length > 0) {

                    var categories = {};

                    $.each(result.Data, function (index, item) {

                        if (!categories[item.CategoryID]) {
                            categories[item.CategoryID] = {
                                name: item.CategoryName,
                                items: []
                            };
                        }

                        categories[item.CategoryID].items.push(item);
                    });

                    $.each(categories, function (id, category) {

                        var categoryElement = $('<div class="faq-category"></div>');

                        categoryElement.append(
                            $('<h2></h2>').text(category.name)
                        );

                        $.each(category.items, function (index, item) {

                            var faqItem = $('<div class="faq-item"></div>');

                            var question = $('<button type="button" class="faq-question"></button>');

                            question.append(
                                $('<span></span>').text(item.Title)
                            );

                            question.append('<i class="bi bi-plus-lg"></i>');

                            var answer = $('<div class="faq-answer"></div>');

                            answer.append(
                                $('<p></p>').text(item.Description)
                            );

                            faqItem.append(question);
                            faqItem.append(answer);

                            categoryElement.append(faqItem);
                        });

                        $("#faqResult").append(categoryElement);
                    });

                } else {
                    $("#faqResult").html(
                        '<p class="faq-no-result">Không tìm thấy câu hỏi phù hợp.</p>'
                    );
                }
            },

            error: function () {
                alert("Không thể tìm kiếm FAQ. Vui lòng thử lại!");
            }
        });
    }

    // NHẤN NÚT TÌM KIẾM
    $("#btnSearchFAQ").click(function () {
        searchFAQ();
    });

    // NHẤN ENTER ĐỂ TÌM KIẾM
    $("#searchFAQ").keypress(function (e) {
        if (e.which == 13) {
            searchFAQ();
        }
    });

    // ĐÓNG / MỞ CÂU TRẢ LỜI
    $(document).on("click", ".faq-question", function () {

        var answer = $(this).next(".faq-answer");
        var icon = $(this).find("i");

        answer.toggleClass("active");

        if (answer.hasClass("active")) {
            icon.removeClass("bi-plus-lg");
            icon.addClass("bi-dash-lg");
        }
        else {
            icon.removeClass("bi-dash-lg");
            icon.addClass("bi-plus-lg");
        }
    });

});
