// ==========================================
// 1. CÁC HÀM TOÀN CỤC (UI & CHAT)
// ==========================================

function sendMessage() {
    let input = document.getElementById("messageInput");
    let message = input.value.trim();
    if (message === "") return;
    let chatBody = document.getElementById("chatBody");

    let userMsg = document.createElement("div");
    userMsg.className = "message user";
    userMsg.innerText = message;
    chatBody.appendChild(userMsg);

    let botMsg = document.createElement("div");
    botMsg.className = "message bot";
    botMsg.innerText = "Bot: Mình đã nhận tin nhắn!";
    chatBody.appendChild(botMsg);

    input.value = "";
    chatBody.scrollTop = chatBody.scrollHeight;
}

function flipAuth() {
    $('.auth-flip-card-inner').toggleClass('flipped');
}

function showForgotPage() {
    $('#authFlipCard').fadeOut(300, function () {
        // Reset về trạng thái ban đầu khi mở
        $('#forgotStep1').show();
        $('#otpSection').hide();
        $('#resetPasswordSection').hide();
        $('.reset-password-wrapper').addClass('active');
        $('#forgotPage').fadeIn(300);
    });
}

function hideForgotPage() {
    $('#forgotPage').fadeOut(300, function () {
        $('.reset-password-wrapper').removeClass('active');
        $('#authFlipCard').fadeIn(300);
    });
}

// ==========================================
// 2. KHỞI TẠO VÀ XỬ LÝ SỰ KIỆN (READY)
// ==========================================

$(document).ready(function () {

    // --- HIỆN/ẨN MẬT KHẨU ---
    $(document).on("click", ".toggle-password", function () {
        let input = $(this).closest('.input-group').find('input');
        let icon = $(this).find("i");
        if (input.attr("type") === "password") {
            input.attr("type", "text");
            icon.removeClass("bi-eye-slash").addClass("bi-eye");
        } else {
            input.attr("type", "password");
            icon.removeClass("bi-eye").addClass("bi-eye-slash");
        }
    });

    // --- BƯỚC 1: GỬI OTP & KIỂM TRA TÀI KHOẢN ---
    // Bước 1: Gửi OTP
    $('#btnSendOTP').on('click', function () {
        let emailVal = $('#forgotEmail').val().trim(); // Khai báo biến
        if (!emailVal) { alert("Vui lòng nhập Email!"); return; }

        $.post('/MK/SendOTP', { email: emailVal })
            .done(() => {
                alert("Mã OTP đã gửi!");
                $('#forgotStep1').hide();
                $('#otpSection').fadeIn();
            })
            .fail((xhr) => alert(xhr.status === 404 ? "Tài khoản không tồn tại!" : "Lỗi server"));
    });

    // Bước 2: Xác thực OTP
    $('#btnVerifyOTP').on('click', function () {
        let otpVal = $('#otpInput').val().trim(); // Khai báo biến
        if (!otpVal) { alert("Vui lòng nhập OTP!"); return; }

        // Sửa lỗi 404: Đổi từ /Account/ thành /MK/
        $.post('/MK/VerifyOTP', { otpInput: otpVal })
            .done(function (res) {
                if (res.success || res === true) {
                    $('#otpSection').hide();
                    $('#resetPasswordSection').fadeIn();
                } else {
                    alert("Mã OTP sai!");
                }
            });
    });

    // --- BƯỚC 3: CẬP NHẬT MẬT KHẨU MỚI (SAU KHI HASH) ---
    $('.btn-update-pass').on('click', function () {
        let nPass = $('#newPass').val();
        let cPass = $('#confirmPass').val();

        // Regex kiểm tra độ mạnh mật khẩu
        const passRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/;

        if (!passRegex.test(nPass)) {
            alert("Mật khẩu cần ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt!");
            return;
        }
        if (nPass !== cPass) {
            alert("Mật khẩu xác nhận không khớp!");
            return;
        }

        let $btn = $(this);
        $btn.prop('disabled', true).text('Đang cập nhật mật khẩu...');

        $.post('/MK/ResetPassword', { password: nPass })
            .done(function () {
                alert("Chúc mừng! Bạn đã đổi mật khẩu thành công. Vui lòng đăng nhập lại.");
                location.reload(); // Reload để quay về trang chủ hoặc hiện modal login
            })
            .fail((xhr) => {
                alert("Lỗi khi cập nhật mật khẩu: " + xhr.responseText);
                $btn.prop('disabled', false).text('Cập nhật mật khẩu');
            });
    });

    // --- MỞ MODAL QUÊN MK TỪ LOGIN ---
    $(document).on("click", "#openForgotPwd", function (e) {
        e.preventDefault();
        showForgotPage();
    });
        // ==========================================
    // VALIDATION ĐĂNG KÝ
    // ==========================================

    function applyValidation(element, isValid) {
        if (isValid) {
            element.removeClass("is-invalid-shake")
                   .addClass("is-valid-custom");
        } else {
            element.removeClass("is-valid-custom")
                   .addClass("is-invalid-shake");
        }
    }

    // Validate Gmail
    $("#regEmail").on("input blur", function () {
        let val = $(this).val().trim();

        // FIX: chỉ 1 @
        let gmailRegex = /^[a-zA-Z0-9._%+-]+@gmail\.com$/;

        applyValidation($(this), gmailRegex.test(val));
    });

    // Validate SĐT
    $("#regPhone").on("input blur", function () {
        let val = $(this).val().trim();

        // đúng 10 số
        let phoneRegex = /^[0-9]{10}$/;

        applyValidation($(this), phoneRegex.test(val));
    });

    // Validate Password mạnh
    $("#regPass").on("input blur", function () {
        let val = $(this).val();

        let passRegex =
            /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$/;

        applyValidation($(this), passRegex.test(val));
    });

    // Validate Username
    $("#regUser").on("input blur", function () {
        let val = $(this).val().trim();

        applyValidation($(this), val.length >= 4);
    });

// VALIDATE PASSWORD RESET
$("#newPass").on("input", function () {

    let val = $(this).val();

    let passRegex =
        /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@@$!%*?&]).{8,}$/;

    if (passRegex.test(val)) {

        $(this)
            .removeClass("is-invalid-shake")
            .addClass("is-valid-custom");

        $("#newPassError").text("");

    } else {

        $(this)
            .removeClass("is-valid-custom")
            .addClass("is-invalid-shake");

        $("#newPassError")
            .text("Mật khẩu phải có chữ hoa, chữ thường, số và ký tự đặc biệt");
    }
});

$("#confirmPass").on("input", function () {

    let pass = $("#newPass").val();
    let confirm = $(this).val();

    if (pass === confirm && confirm !== "") {

        $(this)
            .removeClass("is-invalid-shake")
            .addClass("is-valid-custom");

        $("#confirmPassError").text("");

    } else {

        $(this)
            .removeClass("is-valid-custom")
            .addClass("is-invalid-shake");

        $("#confirmPassError")
            .text("Mật khẩu xác nhận không khớp");
    }
});

});
