(function () {
    const namePattern = /^[A-Za-z\s]{3,80}$/;
    const emailPattern = /^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$/;
    const passwordPattern = /^(?=.*[A-Za-z])(?=.*\d).{6,50}$/;

    function setError(id, text) {
        const box = document.getElementById(id);
        if (box) {
            box.textContent = text;
        }
    }

    const registerForm = document.getElementById("register-form");
    if (registerForm) {
        registerForm.addEventListener("submit", function (event) {
            let ok = true;
            setError("error-name", "");
            setError("error-email", "");
            setError("error-password", "");
            setError("error-confirm", "");
            const name = document.getElementById("name").value.trim();
            const email = document.getElementById("email").value.trim();
            const password = document.getElementById("password").value;
            const confirmPassword = document.getElementById("confirmPassword").value;
            if (!namePattern.test(name)) {
                setError("error-name", "Name should be 3 to 80 letters only.");
                ok = false;
            }
            if (!emailPattern.test(email)) {
                setError("error-email", "Please enter a valid email address.");
                ok = false;
            }
            if (!passwordPattern.test(password)) {
                setError("error-password", "Password should be 6 to 50 characters and include a letter and a number.");
                ok = false;
            }
            if (password !== confirmPassword) {
                setError("error-confirm", "The two passwords do not match.");
                ok = false;
            }
            if (!ok) {
                event.preventDefault();
            }
        });
    }

    const loginForm = document.getElementById("login-form");
    if (loginForm) {
        loginForm.addEventListener("submit", function (event) {
            let ok = true;
            setError("error-email", "");
            setError("error-password", "");
            if (!emailPattern.test(document.getElementById("email").value.trim())) {
                setError("error-email", "Please enter a valid email address.");
                ok = false;
            }
            if (!document.getElementById("password").value) {
                setError("error-password", "Please enter your password.");
                ok = false;
            }
            if (!ok) {
                event.preventDefault();
            }
        });
    }
})();
