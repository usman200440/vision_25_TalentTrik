
    function previewProfile(input) {
        const wrapper = document.getElementById('previewWrapper');
    const img = document.getElementById('previewImage');

    if (input.files && input.files[0]) {
            const reader = new FileReader();
    reader.onload = function (e) {
        img.src = e.target.result;
    wrapper.style.display = 'flex';
            };
    reader.readAsDataURL(input.files[0]);
        } else {
        wrapper.style.display = 'none';
    img.src = "";
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        const errorBox = document.getElementById("errorBox");

    function toggleErrorBox() {
            const hasErrors = document.querySelectorAll(".field-validation-error").length > 0;
    errorBox.style.display = hasErrors ? "block" : "none";
        }

    // On form submit (check after validation)
    document.querySelector("form").addEventListener("submit", function () {
        setTimeout(toggleErrorBox, 100); // wait for validation update
        });

        // Live check on input, blur, and change
        document.querySelectorAll("input, select").forEach(el => {
        el.addEventListener("input", toggleErrorBox);
    el.addEventListener("change", toggleErrorBox);
    el.addEventListener("blur", toggleErrorBox);
        });

    // Initial check in case page reloads with errors
    toggleErrorBox();
    });
    
    function togglePassword() {
        const passwordField = document.getElementById("passwordField");
    const toggleIcon = document.getElementById("togglePassword");

    if (passwordField.type === "password") {
        passwordField.type = "text";
    toggleIcon.classList.remove("fa-lock");
    toggleIcon.classList.add("fa-lock-open");
        } else {
        passwordField.type = "password";
    toggleIcon.classList.remove("fa-lock-open");
    toggleIcon.classList.add("fa-lock");
        }
    }