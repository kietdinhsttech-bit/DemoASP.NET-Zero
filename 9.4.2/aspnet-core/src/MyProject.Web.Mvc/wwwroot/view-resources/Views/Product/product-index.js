$(document).ready(function () {
    console.log("✅ Product JS loaded");

    // ================== THÊM SẢN PHẨM ==================
    $(document).on("submit", "#createForm", function (e) {
        e.preventDefault();

        $.post("/Product/Create", $(this).serialize(), function (res) {
            if (res.success) {
                abp.notify.success(res.message || "Thêm sản phẩm thành công!");
                console.log("✅", res.message);
                setTimeout(() => location.reload(), 800);
            } else {
                abp.notify.warn(res.message || "Lỗi không xác định!");
                console.warn("⚠️", res);
            }
        }).fail(function (xhr) {
            abp.notify.error("❌ Lỗi khi thêm sản phẩm!");
            console.error(xhr);
        });
    });

    // ================== XÓA SẢN PHẨM ==================
    $(document).on("submit", ".deleteForm", function (e) {
        e.preventDefault(); // Ngăn form submit mặc định

        const form = $(this);
        const id = form.find('input[name="id"]').val();

        console.log(`🗑️ Đang xóa sản phẩm ID=${id} ...`);

        if (!confirm("Bạn có chắc muốn xóa sản phẩm này không?")) return;

        $.post("/Product/Delete", form.serialize())
            .done(function (res) {
                // Xử lý theo cấu trúc JSON
                if (res.success || (res.result && res.result.success)) {
                    const msg = res.message || res.result?.message || "Đã xóa sản phẩm thành công!";
                    abp.notify.info(msg);
                    console.log("✅", msg);

                    // Ẩn dòng sản phẩm bị xóa (không cần reload)
                    form.closest("tr").fadeOut(400, function () {
                        $(this).remove();
                    });
                } else {
                    const msg = res.message || res.result?.message || "❌ Xóa thất bại!";
                    abp.notify.warn(msg);
                    console.warn("⚠️", res);
                }
            })
            .fail(function (xhr) {
                abp.notify.error("❌ Lỗi khi xóa sản phẩm!");
                console.error("❌ AJAX Error:", xhr);
            });
    });

});
