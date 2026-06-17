// Shared UI helpers for webbandoan
function showToast(msg, type = 'success') {
    const icons = { success: '✅', error: '❌', info: 'ℹ️' };
    const container = document.getElementById('toast-container');
    if (!container) return;
    const el = document.createElement('div');
    el.className = `toast-msg ${type}`;
    el.innerHTML = `<span>${icons[type] || ''}</span> ${msg}`;
    container.appendChild(el);
    setTimeout(() => { el.style.opacity = '0'; el.style.transform = 'translateY(20px)'; el.style.transition = '0.3s'; setTimeout(() => el.remove(), 300); }, 3000);
}

function checkLoginStatus() {
    const username = localStorage.getItem('username');
    const userInfo = document.getElementById('user-info');
    if (!userInfo) return;
    if (username && username !== 'null') {
        let links = `<a href="history.html" class="nav-btn btn btn-outline-light btn-sm">Đơn hàng</a>`;
        if (username === 'Admin') {
            links = `<a href="admin.html" class="nav-btn btn btn-warning btn-sm me-1">Quản lý</a>` + links;
        }
        userInfo.innerHTML = `
            ${links}
            <a href="profile.html" class="nav-user ms-2 text-decoration-none">
                <i class="bi bi-person-circle"></i> ${username}
            </a>
            <button class="nav-btn btn btn-outline-danger btn-sm ms-1" onclick="logout()">Thoát</button>`;
    } else {
        userInfo.innerHTML = `<a href="login.html" class="nav-btn btn btn-outline-light btn-sm me-1">Đăng nhập</a>
            <a href="register.html" class="nav-btn" style="background:var(--brand);color:#fff;border-radius:10px;font-size:.87rem;font-weight:600;padding:8px 16px;text-decoration:none">Đăng ký</a>`;
    }
}

function updateCartCount() {
    let cart = JSON.parse(localStorage.getItem('cart')) || [];
    const total = cart.reduce((s, item) => s + item.quantity, 0);
    const el = document.getElementById('cart-count');
    if (el) el.innerText = total;
}

// small helper to make clickable non-anchor elements keyboard-accessible
function makeFocusableButtons() {
    document.querySelectorAll('[role="button"]').forEach(el => {
        el.tabIndex = 0;
        el.addEventListener('keydown', (e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); el.click(); } });
    });
}

window.addEventListener('load', () => { updateCartCount(); makeFocusableButtons(); });

function logout() {
    localStorage.clear();
    showToast('Đã đăng xuất!', 'info');
    setTimeout(() => window.location.reload(), 1000);
}

// also call checkLoginStatus on load if user-info exists
window.addEventListener('load', () => { try { checkLoginStatus(); } catch (e) { } });
