// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function sendMessage(){
    let input = document.getElementById("messageInput");
    let message = input.value.trim();
    if(message === "") return;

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
document.addEventListener("DOMContentLoaded", function(){

    const toggle = document.getElementById("chatToggle");
    const chatBox = document.getElementById("chatBox");
    const closeBtn = document.getElementById("closeChat");

    toggle.addEventListener("click", () => {
        chatBox.style.display = "flex";
    });

    closeBtn.addEventListener("click", () => {
        chatBox.style.display = "none";
    });

    // KÉO DI CHUYỂN
    let isDragging = false;
    let offsetX, offsetY;

    toggle.addEventListener("mousedown", function(e){
        isDragging = true;
        offsetX = e.clientX - toggle.offsetLeft;
        offsetY = e.clientY - toggle.offsetTop;
    });

    document.addEventListener("mousemove", function(e){
        if(isDragging){
            toggle.style.left = (e.clientX - offsetX) + "px";
            toggle.style.top = (e.clientY - offsetY) + "px";
            toggle.style.right = "auto";
            toggle.style.bottom = "auto";
        }
    });

    document.addEventListener("mouseup", function(){
        isDragging = false;
    });

});
$(document).ready(function () {
    // Lắng nghe sự kiện click vào các ô mệnh giá
    $('.menh-gia-item').click(function () {
        // Xóa class active của tất cả các ô cùng cấp
        $('.menh-gia-item').removeClass('active');
        
        // Thêm class active vào ô vừa nhấn
        $(this).addClass('active');
        
        // In thử ra console để kiểm tra xem đã chạy chưa
        console.log("Đã chọn: " + $(this).find('.fw-bold').text());
    });
});
$('.item-robux').click(function() {
    // Lấy tên gói và giá tiền từ cái card vừa click
    var tenGoi = $(this).find('.text-secondary.small').text();
    var giaTien = $(this).find('.text-primary').text();

    // Gán vào Modal
    $('#selectedGoi').text(tenGoi);
    $('#selectedGia').text(giaTien + " VNĐ");
    
    // Hiện Modal (nếu bạn không dùng thuộc tính data-bs-toggle ở Bước 2)
    $('#modalNapRobux').modal('show');
});
document.addEventListener('DOMContentLoaded', function () {
    // 1. Tìm Modal nạp Robux
    var modalElement = document.getElementById('modalNapRobux');

    // Kiểm tra nếu trang hiện tại có Modal này thì mới chạy code
    if (modalElement) {
        modalElement.addEventListener('show.bs.modal', function (event) {
            // 'event.relatedTarget' là cái card bạn vừa click vào
            var card = event.relatedTarget;

            // 2. Lấy dữ liệu từ thuộc tính data-
            var tenGoi = card.getAttribute('data-goi');
            var giaTien = card.getAttribute('data-gia');

            // 3. Tìm các phần tử bên trong Modal để đổ dữ liệu vào
            var spanGoi = modalElement.querySelector('#selectedGoi');
            var spanGia = modalElement.querySelector('#selectedGia');

            // 4. Cập nhật giao diện
            if (spanGoi) spanGoi.textContent = tenGoi;
            if (spanGia) spanGia.textContent = giaTien;
            
            // (Tùy chọn) Log ra console để bạn dễ kiểm tra khi code
            console.log("Đang mở gói: " + tenGoi + " với giá " + giaTia);
        });
    }
});

    function flipAuth() {
        document.getElementById('authFlipCard').querySelector('.auth-flip-card-inner').classList.toggle('flipped');
    }

function submitRegister() {
    var formData = {
        username: $('#regUser').val(),
        phone: $('#regPhone').val(),
        email: $('#regEmail').val(),
        password: $('#regPass').val()
    };

    $.ajax({
        url: '/Account/Register',
        type: 'POST',
        data: formData,
        success: function (response) {
            // Nếu thành công
            $('#registerMsg').removeClass('alert-danger').addClass('alert-success').text(response).show();
            setTimeout(function () {
                location.reload(); // Đăng ký xong thì load lại trang để đăng nhập
            }, 1500);
        },
        error: function (xhr) {
            // Nếu có lỗi (BadRequest) - Lấy dòng chữ lỗi từ C# hiện lên
            $('#registerMsg').removeClass('alert-success').addClass('alert-danger').text(xhr.responseText).show();
        }
    });
    $(document).ready(function () {
        // Khởi tạo lại tất cả dropdown của Bootstrap khi trang load xong
        var dropdownElementList = [].slice.call(document.querySelectorAll('[data-bs-toggle="dropdown"]'))
        var dropdownList = dropdownElementList.map(function (dropdownToggleEl) {
            return new bootstrap.Dropdown(dropdownToggleEl)
        });
    });
}