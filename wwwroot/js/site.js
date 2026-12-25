const cvForm = document.getElementById("cv-form");
if (cvForm) {
    cvForm.addEventListener("submit", function () {
        const progress = document.getElementById("cv-progress");
        if (progress) {
            progress.hidden = false;
        }
    });
}
