 let currentStep = 0;
    const steps = document.querySelectorAll(".form-step");
    const stepIndicators = document.querySelectorAll(".step");
    const nextBtn = document.getElementById("nextBtn");
    const prevBtn = document.getElementById("prevBtn");
    const form = document.getElementById("multiStepForm");

    // === SHOW STEP FUNCTION ===
    function showStep(step) {
        steps.forEach((s, i) => {
            s.classList.toggle("active", i === step);
            stepIndicators[i].classList.toggle("active", i === step);
            stepIndicators[i].classList.toggle("completed", i < step);
        });

        prevBtn.style.display = step === 0 ? "none" : "inline-block";
        nextBtn.textContent = step === steps.length - 1 ? "Finish" : "Next";
    }

    // === VALIDATE PRICES ===
    function validatePrices() {
        let basicInput = document.getElementById("price-0");
        let standardInput = document.getElementById("price-1");
        let premiumInput = document.getElementById("price-2");

        let basic = parseFloat(basicInput.value) || 0;
        let standard = parseFloat(standardInput.value) || 0;
        let premium = parseFloat(premiumInput.value) || 0;

        // clear old errors
        document.getElementById("price-error-0").innerText = "";
        document.getElementById("price-error-1").innerText = "";
        document.getElementById("price-error-2").innerText = "";

        let isValid = true;

        if (standard > 0 && basic > 0 && standard <= basic) {
            document.getElementById("price-error-1").innerText =
                "Standard package price must be higher than Basic package price.";
            isValid = false;
        }
        if (premium > 0 && standard > 0 && premium <= standard) {
            document.getElementById("price-error-2").innerText =
                "Premium package price must be higher than Standard package price.";
            isValid = false;
        }
        if (premium > 0 && basic > 0 && premium <= basic) {
            document.getElementById("price-error-2").innerText =
                "Premium package price must be higher than Basic package price.";
            isValid = false;
        }

        return isValid;
    }

    // === VALIDATE IMAGES (STEP 3) ===
    function validateImages() {
        let isValid = false;
        for (let i = 0; i < 3; i++) {
            let fileInput = document.getElementById("file-" + i);
            let error = document.getElementById("error-" + i);

            if (fileInput.value) {
                isValid = true; // kam az kam aik image hai
                if (error.innerText.trim() !== "") {
                    return false; // agar error msg hai to invalid
                }
            }
        }
        return isValid;
    }

    // === VALIDATE CURRENT STEP ===
    function validateCurrentStep() {
        let valid = true;

        $(steps[currentStep]).find("input, select, textarea").each(function () {
            if (!$(this).valid()) {
                valid = false;
            }
        });

        // step 2 (packages) extra price validation
        if (currentStep === 1 && !validatePrices()) {
            valid = false;
        }

        // step 3 (images) validation
        if (currentStep === 2 && !validateImages()) {
            alert("Please upload at least one valid image (no errors).");
            valid = false;
        }

        return valid;
    }

    // === NEXT BUTTON ===
    nextBtn.addEventListener("click", () => {
        if (!validateCurrentStep()) return;

        if (currentStep === steps.length - 1) {
            form.submit();
        } else {
            currentStep++;
            showStep(currentStep);
        }
    });

    // === PREV BUTTON ===
    prevBtn.addEventListener("click", () => {
        if (currentStep > 0) {
            currentStep--;
            showStep(currentStep);
        }
    });

    // === INIT STEP ===
    showStep(currentStep);

    // === CATEGORY LOAD ===
    document.addEventListener("DOMContentLoaded", function () {
        const url = "https://raw.githubusercontent.com/usman200440/category/refs/heads/main/category.json";
        const categorySelect = document.getElementById("categorySelect");
        categorySelect.innerHTML = '<option value="">-- Select Category --</option>';

        fetch(url)
            .then(res => res.json())
            .then(data => {
                data.categories.forEach(catName => {
                    const option = document.createElement("option");
                    option.value = catName;
                    option.textContent = catName;
                    categorySelect.appendChild(option);
                });
                $("#categorySelect").select2({
                    placeholder: "-- Select Category --",
                    allowClear: true
                });
            })
            .catch(() => {
                categorySelect.innerHTML += '<option value="">Error loading categories</option>';
            });
    });

    // === REALTIME PRICE VALIDATION ===
    document.addEventListener("DOMContentLoaded", function () {
        let basicInput = document.getElementById("price-0");
        let standardInput = document.getElementById("price-1");
        let premiumInput = document.getElementById("price-2");

        [basicInput, standardInput, premiumInput].forEach(input => {
            input.addEventListener("input", validatePrices);
        });

        form.addEventListener("submit", function (e) {
            if (!validatePrices() || !validateImages()) {
                e.preventDefault();
                alert("Please fix errors before submitting.");
            }
        });
    });

    // === IMAGE PREVIEW & SIZE VALIDATION ===
    function previewImage(input, previewId, boxId, errorId) {
        if (input.files && input.files[0]) {
            const file = input.files[0];
            const box = document.getElementById(boxId);
            const error = document.getElementById(errorId);
            const preview = document.getElementById(previewId);

            const boxWidth = box.clientWidth;
            const boxHeight = box.clientHeight;

            const img = new Image();
            img.onload = function () {
                if (img.width === boxWidth && img.height === boxHeight) {
                    // ✅ Size match
                    preview.src = URL.createObjectURL(file);
                    preview.classList.remove("d-none");
                    preview.previousElementSibling.style.display = "none";
                    error.innerText = "";
                } else {
                    // ❌ Size mismatch
                    preview.classList.add("d-none");
                    preview.previousElementSibling.style.display = "block";
                    error.innerText = `Image size must be exactly ${boxWidth}x${boxHeight}px. Uploaded: ${img.width}x${img.height}px`;
                    input.value = ""; // reset file
                }
            };
            img.src = URL.createObjectURL(file);
        }
    }

    let faqIndex = 1; // Already 1 FAQ field exists

    document.getElementById("addFaqBtn").addEventListener("click", function () {
        const container = document.getElementById("faq-container");

        const faqItem = document.createElement("div");
        faqItem.classList.add("faq-item", "mb-3", "border", "p-3", "rounded");

        faqItem.innerHTML = `
                <div class="mb-2">
                    <label class="form-label">Question</label>
                    <input type="text" name="Faq[${faqIndex}].Questing" class="form-control" placeholder="Enter FAQ question" required />
                </div>
                <div>
                    <label class="form-label">Answer</label>
                    <textarea name="Faq[${faqIndex}].Answer" class="form-control" placeholder="Enter FAQ answer" required></textarea>
                </div>
            `;
        container.appendChild(faqItem);
        faqIndex++;
    });
