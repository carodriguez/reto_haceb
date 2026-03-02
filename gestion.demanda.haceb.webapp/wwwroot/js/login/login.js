const loginForm = document.getElementById('loginForm');
const btnLogin = document.getElementById('btnLogin');
const passwordInput = document.getElementById('Password');
const togglePasswordBtn = document.getElementById('togglePassword');

const originalBtnHtml = btnLogin.innerHTML;

if (togglePasswordBtn) {
    togglePasswordBtn.addEventListener('click', function (e) {
        e.preventDefault();
        if (passwordInput.type === 'password') {
            passwordInput.type = 'text';
            this.querySelector('i').classList.remove('fa-eye-slash');
            this.querySelector('i').classList.add('fa-eye');
        } else {
            passwordInput.type = 'password';
            this.querySelector('i').classList.remove('fa-eye');
            this.querySelector('i').classList.add('fa-eye-slash');
        }
    });
}

loginForm.addEventListener('submit', function (e) {
    if (!loginForm.reportValidity()) {
        btnLogin.disabled = false;
        btnLogin.innerHTML = originalBtnHtml;
        return;
    }

    btnLogin.disabled = true;
    btnLogin.innerHTML = '<span class="spinner-border spinner-border-sm mr-2" role="status" aria-hidden="true"></span> Verificando credenciales...';
});

document.addEventListener('DOMContentLoaded', function () {
    const summary = document.querySelector('[asp-validation-summary], .alert-danger');
    if (summary && summary.textContent.trim().length > 0) {
        if (summary.classList.contains('alert') && summary.style.display === 'none') {
            summary.style.display = '';
        }
    }

    const hasServerErrors = Array.from(document.querySelectorAll('.text-danger'))
        .some(el => el.textContent && el.textContent.trim().length > 0);

    if (hasServerErrors) {
        btnLogin.disabled = false;
        btnLogin.innerHTML = originalBtnHtml;
    }
        window.addEventListener('pageshow', function (event) {
        if (event.persisted) {
            btnLogin.disabled = false;
            btnLogin.innerHTML = originalBtnHtml;
        }
    });
});