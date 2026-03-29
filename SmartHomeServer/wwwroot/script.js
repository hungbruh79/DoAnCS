// --- Chức năng Chuyển đổi chế độ Sáng/Tối ---
const themeToggleBtn = document.getElementById('theme-toggle');
const body = document.body;

// Kiểm tra và áp dụng trạng thái đã lưu
const currentTheme = localStorage.getItem('theme');
if (currentTheme) {
    body.classList.add(currentTheme);
    // Cập nhật icon
    if (currentTheme === 'dark-mode') {
        themeToggleBtn.classList.replace('fa-moon', 'fa-sun');
    }
}

themeToggleBtn.addEventListener('click', () => {
    if (body.classList.contains('light-mode')) {
        // Chuyển sang Dark Mode
        body.classList.replace('light-mode', 'dark-mode');
        themeToggleBtn.classList.replace('fa-moon', 'fa-sun');
        localStorage.setItem('theme', 'dark-mode');
    } else {
        // Chuyển sang Light Mode
        body.classList.replace('dark-mode', 'light-mode');
        themeToggleBtn.classList.replace('fa-sun', 'fa-moon');
        localStorage.setItem('theme', 'light-mode');
    }
});

// --- Test dữ liệu Cảm biến/Actuator (để thay thế sau) ---
// Thêm logic test dữ liệu nếu cần, ví dụ:
// document.getElementById('sensor-temp').innerText = (28.5 + Math.random()).toFixed(1);
// document.getElementById('sensor-humi').innerText = 65 + Math.floor(Math.random() * 5);