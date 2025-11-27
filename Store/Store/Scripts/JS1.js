/**
 * PASSION BOOKSTORE - MAIN JAVASCRIPT
 */

document.addEventListener("DOMContentLoaded", function () {
    // Tự động tắt thông báo sau 3s
    const alerts = document.querySelectorAll('.alert');
    if (alerts.length > 0) {
        setTimeout(function () {
            alerts.forEach(function (el) {
                el.style.opacity = '0';
                setTimeout(() => el.style.display = 'none', 500);
            });
        }, 3000);
    }

    // Hiệu ứng cuộn header
    window.addEventListener("scroll", function () {
        const header = document.querySelector('.site-header');
        if (window.scrollY > 50) header.style.padding = "8px 0";
        else header.style.padding = "15px 0";
    });
});

    // --- 3. CONFIRM DELETE (XÁC NHẬN XÓA) ---
    // Tìm tất cả các thẻ a hoặc button có thuộc tính 'data-confirm'
    // Cách dùng trong HTML: <a href="..." data-confirm="Bạn có chắc muốn xóa?">Xóa</a>
    const deleteLinks = document.querySelectorAll('[data-confirm]');
    deleteLinks.forEach(function (link) {
        link.addEventListener('click', function (e) {
            const message = this.getAttribute('data-confirm') || "Bạn có chắc chắn muốn thực hiện hành động này?";
            if (!confirm(message)) {
                e.preventDefault(); // Ngăn chặn hành động nếu chọn Cancel
            }
        });
    });
});

// --- 4. HÀM FORMAT TIỀN TỆ (Hỗ trợ nếu cần dùng AJAX sau này) ---
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount);
}

// --- 5. XỬ LÝ NÚT TĂNG GIẢM SỐ LƯỢNG (Trang chi tiết) ---
function increaseQty() {
    var input = document.getElementById('qty-input');
    if (input) input.value = parseInt(input.value) + 1;
}

function decreaseQty() {
    var input = document.getElementById('qty-input');
    if (input && input.value > 1) input.value = parseInt(input.value) - 1;
}

/**
 * Xử lý AJAX: Thêm sản phẩm vào giỏ hàng mà không cần chuyển trang
 */
function addToCart(productId) {
    // Yêu cầu jQuery phải được tải trước (Thường ở _Layout)
    if (typeof jQuery === 'undefined') {
        alert("Lỗi: Không tìm thấy thư viện jQuery!");
        return;
    }

    $.ajax({
        url: '/Cart/AddToCartAjax', // Action mới trả về JSON
        type: 'POST',
        data: { id: productId },
        success: function (response) {
            if (response.success) {
                // 1. Hiện thông báo Popup
                alert("✅ " + response.message);

                // 2. Cập nhật số lượng trên icon giỏ hàng (Class .cart-badge phải có trong _Layout)
                $(".cart-badge").text(response.totalQty);
            } else {
                alert("⚠️ Lỗi: " + response.message);
            }
        },
        error: function () {
            alert("❌ Lỗi kết nối server! Không thể thêm vào giỏ.");
        }
    });
}