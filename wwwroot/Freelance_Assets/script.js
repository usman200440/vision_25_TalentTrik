// =================== GLOBAL VARIABLES ===================
let currentSlide = 0;              // For gigs slider
let currentGallerySlide = 0;       // For gallery slider
const slidesToShow = 3;            // Number of gig cards to show at once
let startX = 0, endX = 0;          // For swipe detection

// =================== INITIALIZATION ===================
document.addEventListener('DOMContentLoaded', function () {
    initializeSliders();
    initializePackageTabs();
    initializeGallery();
    initializeSmoothScrolling();
    fadeInElements();
    initSearch();
    initTouchEvents();
    // startAutoPlay(); // Optional autoplay for gigs
});

// =================== GIGS SLIDER (Infinite Loop) ===================
function initializeSliders() {
    const slider = document.getElementById('gigsSlider');
    if (!slider) return;

    const cards = slider.querySelectorAll(".gig-card");
    if (!cards.length) return;

    const cardWidth = cards[0].offsetWidth + 32; // gap included
    const firstClones = Array.from(cards).slice(0, slidesToShow).map(c => c.cloneNode(true));
    const lastClones = Array.from(cards).slice(-slidesToShow).map(c => c.cloneNode(true));

    firstClones.forEach(clone => slider.appendChild(clone));
    lastClones.forEach(clone => slider.insertBefore(clone, slider.firstChild));

    currentSlide = slidesToShow;
    slider.style.transform = `translateX(-${currentSlide * cardWidth}px)`;
}

function moveSlider(direction) {
    const slider = document.getElementById("gigsSlider");
    if (!slider) return;

    const cards = slider.querySelectorAll(".gig-card");
    const cardWidth = cards[0].offsetWidth + 32;
    const totalCards = cards.length;

    currentSlide += direction;
    slider.style.transition = "transform 0.4s ease";
    slider.style.transform = `translateX(-${currentSlide * cardWidth}px)`;

    slider.addEventListener("transitionend", function handler() {
        if (currentSlide >= totalCards - slidesToShow) {
            slider.style.transition = "none";
            currentSlide = slidesToShow;
            slider.style.transform = `translateX(-${currentSlide * cardWidth}px)`;
        }
        if (currentSlide < slidesToShow) {
            slider.style.transition = "none";
            currentSlide = totalCards - (slidesToShow * 2);
            slider.style.transform = `translateX(-${currentSlide * cardWidth}px)`;
        }
        slider.removeEventListener("transitionend", handler);
    });
}

// Optional autoplay
function startAutoPlay() {
    setInterval(() => moveSlider(1), 5000);
}

// =================== GALLERY SLIDER (Thumbnails + Arrows) ===================
function initializeGallery() {
    const gallerySlider = document.getElementById('gallerySlider');
    if (!gallerySlider) return;

    const slides = gallerySlider.querySelectorAll('.gallery-slide');
    const totalSlides = slides.length;

    gallerySlider.style.display = 'flex';
    gallerySlider.style.transition = 'transform 0.5s ease';
    gallerySlider.style.width = `${totalSlides * 100}%`;

    slides.forEach(slide => {
        slide.style.width = `${100 / totalSlides}%`;
        slide.style.flexShrink = '0';
        slide.style.position = 'relative';
        slide.style.opacity = '1';
    });

    currentGallerySlide = 0;
    updateGalleryPosition();
}

function moveGallery(direction) {
    const slides = document.querySelectorAll('.gallery-slide');
    const totalSlides = slides.length;

    currentGallerySlide += direction;
    if (currentGallerySlide >= totalSlides) currentGallerySlide = 0;
    if (currentGallerySlide < 0) currentGallerySlide = totalSlides - 1;

    updateGalleryPosition();
}

function goToGallerySlide(index) {
    currentGallerySlide = index;
    updateGalleryPosition();
}

function updateGalleryPosition() {
    const gallerySlider = document.getElementById('gallerySlider');
    const slides = gallerySlider.querySelectorAll('.gallery-slide');
    const totalSlides = slides.length;
    const thumbs = document.querySelectorAll('.thumb');

    gallerySlider.style.transform = `translateX(-${currentGallerySlide * (100 / totalSlides)}%)`;

    thumbs.forEach((t, i) => t.classList.toggle('active', i === currentGallerySlide));
}

// =================== PACKAGE TABS ===================
function initializePackageTabs() {
    showPackage('Basic'); // pehle default tab
}

function showPackage(packageType) {
    // Tab button highlight
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.classList.toggle(
            'active',
            btn.textContent.trim().toLowerCase() === packageType.toLowerCase()
        );
    });

    // Package content show/hide
    document.querySelectorAll('.package').forEach(pkg => {
        // Class name ko lowercase me compare karen
        const pkgClass = Array.from(pkg.classList).find(c =>
            c.toLowerCase() === packageType.toLowerCase()
        );
        pkg.classList.toggle('active', !!pkgClass);
    });
}

// =================== SEARCH ===================
function initSearch() {
    const searchBtn = document.querySelector('.search-btn');
    const searchInput = document.querySelector('.search-input');

    if (searchBtn) searchBtn.addEventListener('click', performSearch);
    if (searchInput) {
        searchInput.addEventListener('keypress', e => {
            if (e.key === 'Enter') performSearch();
        });
    }
}

function performSearch() {
    const searchInput = document.querySelector('.search-input');
    if (searchInput?.value) {
        alert(`Searching for: ${searchInput.value}`);
    }
}

// =================== SMOOTH SCROLL ===================
function initializeSmoothScrolling() {
    document.querySelectorAll('a[href^="#"]').forEach(link => {
        link.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        });
    });
}

// =================== FADE-IN ANIMATION ===================
function fadeInElements() {
    const elements = document.querySelectorAll('.gig-card, .category-card');
    elements.forEach((el, index) => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(20px)';
        el.style.transition = 'all 0.6s ease';
        setTimeout(() => {
            el.style.opacity = '1';
            el.style.transform = 'translateY(0)';
        }, index * 100);
    });
}

// =================== TOUCH/SWIPE SUPPORT ===================
function initTouchEvents() {
    const gigsSlider = document.getElementById('gigsSlider');
    const gallerySlider = document.getElementById('gallerySlider');

    if (gigsSlider) attachSwipe(gigsSlider, moveSlider);
    if (gallerySlider) attachSwipe(gallerySlider, moveGallery);
}

function attachSwipe(element, moveFn) {
    element.addEventListener('touchstart', e => startX = e.touches[0].clientX, { passive: true });
    element.addEventListener('touchmove', e => endX = e.touches[0].clientX, { passive: true });
    element.addEventListener('touchend', () => {
        const diff = startX - endX;
        if (Math.abs(diff) > 50) moveFn(diff > 0 ? 1 : -1);
    }, { passive: true });
}

// =================== KEYBOARD NAVIGATION ===================
document.addEventListener('keydown', e => {
    if (e.key === 'ArrowLeft') {
        moveSlider(-1);
        moveGallery(-1);
    } else if (e.key === 'ArrowRight') {
        moveSlider(1);
        moveGallery(1);
    }
});

// =================== LOADING SPINNER ===================
function showLoading() {
    const loading = document.createElement('div');
    loading.classList.add('loading-spinner');
    loading.innerHTML = `
        <div style="
            display:flex;justify-content:center;align-items:center;
            position:fixed;top:0;left:0;width:100%;height:100%;
            background:rgba(255,255,255,0.9);z-index:9999;">
            <div style="
                width:50px;height:50px;border:4px solid #f3f3f3;
                border-top:4px solid #2563eb;border-radius:50%;
                animation:spin 1s linear infinite;"></div>
        </div>`;
    document.body.appendChild(loading);

    if (!document.querySelector('#spinner-styles')) {
        const style = document.createElement('style');
        style.id = 'spinner-styles';
        style.textContent = `
            @keyframes spin {
                0% { transform: rotate(0deg); }
                100% { transform: rotate(360deg); }
            }`;
        document.head.appendChild(style);
    }
}

function hideLoading() {
    document.querySelector('.loading-spinner')?.remove();
}


function toggleFAQ(button) {
    const answer = button.nextElementSibling;
    const isOpen = answer.classList.contains("open");

    // close all
    document.querySelectorAll(".faq-answer").forEach(a => a.classList.remove("open"));
    document.querySelectorAll(".faq-question").forEach(q => q.classList.remove("active"));

    if (!isOpen) {
        answer.classList.add("open");
        button.classList.add("active");
    }
}
