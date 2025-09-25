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

(function () {
    // ========== CONFIG ==========
    const itemsPerPage = 6; // change this to control how many cards per page
    // ============================

    const grid = document.getElementById('grid');
    const cards = Array.from(grid.querySelectorAll('.card'));
    const total = cards.length;
    const showingCount = document.getElementById('showingCount');

    // create pagination controls
    const paginationEl = document.getElementById('pagination');
    const totalPages = Math.max(1, Math.ceil(total / itemsPerPage));
    let currentPage = 1;

    function renderPagination() {
        paginationEl.innerHTML = '';

        const prev = document.createElement('button');
        prev.className = 'page-btn';
        prev.innerText = 'Prev';
        prev.disabled = currentPage === 1;
        prev.addEventListener('click', () => setPage(currentPage - 1));
        paginationEl.appendChild(prev);

        // show a window of page numbers (for many pages, keep compact)
        const maxButtons = 7;
        let start = Math.max(1, currentPage - Math.floor(maxButtons / 2));
        let end = Math.min(totalPages, start + maxButtons - 1);
        if (end - start < maxButtons - 1) start = Math.max(1, end - maxButtons + 1);

        for (let p = start; p <= end; p++) {
            const btn = document.createElement('button');
            btn.className = 'page-btn' + (p === currentPage ? ' active' : '');
            btn.innerText = p;
            btn.addEventListener('click', () => setPage(p));
            paginationEl.appendChild(btn);
        }

        const next = document.createElement('button');
        next.className = 'page-btn';
        next.innerText = 'Next';
        next.disabled = currentPage === totalPages;
        next.addEventListener('click', () => setPage(currentPage + 1));
        paginationEl.appendChild(next);
    }

    function setPage(page) {
        if (page < 1) page = 1;
        if (page > totalPages) page = totalPages;
        currentPage = page;

        // hide all
        cards.forEach(c => c.classList.add('hidden'));
        // show slice
        const start = (currentPage - 1) * itemsPerPage;
        const slice = cards.slice(start, start + itemsPerPage);
        slice.forEach(c => c.classList.remove('hidden'));

        showingCount.innerText = slice.length + ' / ' + total;
        renderPagination();
        // smooth scroll to top of grid on page change (optional)
        grid.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    // initial page
    setPage(1);

    // ========== per-card image slider (works on static HTML cards) ==========
    cards.forEach(card => {
        const track = card.querySelector('.images-track');
        if (!track) return;
        const imgs = Array.from(track.querySelectorAll('img'));
        let idx = 0;
        // store index on DOM for later use (optional)
        card.dataset.imgIndex = 0;

        const btnLeft = card.querySelector('.img-arrow.left');
        const btnRight = card.querySelector('.img-arrow.right');

        function update() {
            track.style.transform = `translateX(-${idx * 100}%)`;
            card.dataset.imgIndex = idx;
            // optional: hide arrows if only 1 image
            if (imgs.length <= 1) {
                if (btnLeft) btnLeft.style.display = 'none';
                if (btnRight) btnRight.style.display = 'none';
            } else {
                if (btnLeft) btnLeft.style.display = '';
                if (btnRight) btnRight.style.display = '';
            }
        }

        // attach handlers
        if (btnLeft) {
            btnLeft.addEventListener('click', (e) => {
                e.stopPropagation();
                idx = (idx - 1 + imgs.length) % imgs.length;
                update();
            });
        }
        if (btnRight) {
            btnRight.addEventListener('click', (e) => {
                e.stopPropagation();
                idx = (idx + 1) % imgs.length;
                update();
            });
        }

        // support swipe on touch devices
        let startX = null;
        track.addEventListener('touchstart', (ev) => {
            startX = ev.touches[0].clientX;
        }, { passive: true });
        track.addEventListener('touchend', (ev) => {
            if (startX === null) return;
            const endX = ev.changedTouches[0].clientX;
            const diff = startX - endX;
            if (Math.abs(diff) > 30) {
                if (diff > 0) idx = (idx + 1) % imgs.length;
                else idx = (idx - 1 + imgs.length) % imgs.length;
                update();
            }
            startX = null;
        });

        update();
    });

    // ========== featured horizontal slider (scrolls track by card width) ==========
    const featTrack = document.getElementById('featuredTrack');
    const featPrev = document.getElementById('featPrev');
    const featNext = document.getElementById('featNext');

    if (featTrack) {
        let pos = 0; // index of left-most visible card
        const cardsFeat = Array.from(featTrack.children);
        function updateFeatured() {
            const cardWidth = cardsFeat[0]?.getBoundingClientRect().width || 260;
            const gap = 16;
            const step = cardWidth + gap;
            featTrack.style.transform = `translateX(-${pos * step}px)`;
            featPrev.disabled = pos <= 0;
            featNext.disabled = pos >= Math.max(0, cardsFeat.length - Math.floor((document.querySelector('.featured').clientWidth) / step));
        }
        featPrev.addEventListener('click', () => { pos = Math.max(0, pos - 1); updateFeatured(); });
        featNext.addEventListener('click', () => { pos = Math.min(cardsFeat.length - 1, pos + 1); updateFeatured(); });
        window.addEventListener('resize', () => { setTimeout(updateFeatured, 120) });
        updateFeatured();
    }

    // If you add or remove cards dynamically, you can call a function to reinitialize:
    // NOTE: user requested not to create cards via JS; but if you ever replace grid's innerHTML, call reinitPagination();
    window.reinitPagination = function () {
        // simple reinit (not optimized)
        location.reload();
    };
})();
