
(function() {
  "use strict";

  function toggleScrolled() {
    const selectBody = document.querySelector('body');
    const selectHeader = document.querySelector('#header');
    if (!selectHeader.classList.contains('scroll-up-sticky') && !selectHeader.classList.contains('sticky-top') && !selectHeader.classList.contains('fixed-top')) return;
    window.scrollY > 100 ? selectBody.classList.add('scrolled') : selectBody.classList.remove('scrolled');
  }

  document.addEventListener('scroll', toggleScrolled);
  window.addEventListener('load', toggleScrolled);

  /**
   * Mobile nav toggle
   */
  const mobileNavToggleBtn = document.querySelector('.mobile-nav-toggle');

  function mobileNavToogle() {
    document.querySelector('body').classList.toggle('mobile-nav-active');
    mobileNavToggleBtn.classList.toggle('bi-list');
    mobileNavToggleBtn.classList.toggle('bi-x');
  }
  if (mobileNavToggleBtn) {
    mobileNavToggleBtn.addEventListener('click', mobileNavToogle);
  }

  /**
   * Hide mobile nav on same-page/hash links
   */
  document.querySelectorAll('#navmenu a').forEach(navmenu => {
    navmenu.addEventListener('click', () => {
      if (document.querySelector('.mobile-nav-active')) {
        mobileNavToogle();
      }
    });

  });

  /**
   * Toggle mobile nav dropdowns
   */
  document.querySelectorAll('.navmenu .toggle-dropdown').forEach(navmenu => {
    navmenu.addEventListener('click', function(e) {
      e.preventDefault();
      this.parentNode.classList.toggle('active');
      this.parentNode.nextElementSibling.classList.toggle('dropdown-active');
      e.stopImmediatePropagation();
    });
  });

  /**
   * Scroll top button
   */
  let scrollTop = document.querySelector('.scroll-top');

  function toggleScrollTop() {
    if (scrollTop) {
      window.scrollY > 100 ? scrollTop.classList.add('active') : scrollTop.classList.remove('active');
    }
  }
  scrollTop.addEventListener('click', (e) => {
    e.preventDefault();
    window.scrollTo({
      top: 0,
      behavior: 'smooth'
    });
  });

  window.addEventListener('load', toggleScrollTop);
  document.addEventListener('scroll', toggleScrollTop);

  /**
   * Animation on scroll function and init
   */
  function aosInit() {
    AOS.init({
      duration: 600,
      easing: 'ease-in-out',
      once: true,
      mirror: false
    });
  }
  window.addEventListener('load', aosInit);

  /**
   * Initiate glightbox
   */
  const glightbox = GLightbox({
    selector: '.glightbox'
  });

  /**
   * Init swiper sliders
   */
  function initSwiper() {
    document.querySelectorAll(".init-swiper").forEach(function(swiperElement) {
      let config = JSON.parse(
        swiperElement.querySelector(".swiper-config").innerHTML.trim()
      );

      if (swiperElement.classList.contains("swiper-tab")) {
        initSwiperWithCustomPagination(swiperElement, config);
      } else {
        new Swiper(swiperElement, config);
      }
    });
  }

  window.addEventListener("load", initSwiper);

  /**
   * Initiate Pure Counter
   */
  new PureCounter();

  /**
   * Frequently Asked Questions Toggle
   */
  document.querySelectorAll('.faq-item h3, .faq-item .faq-toggle').forEach((faqItem) => {
    faqItem.addEventListener('click', () => {
      faqItem.parentNode.classList.toggle('faq-active');
    });
  });

  /**
   * Correct scrolling position upon page load for URLs containing hash links.
   */
  window.addEventListener('load', function(e) {
    if (window.location.hash) {
      if (document.querySelector(window.location.hash)) {
        setTimeout(() => {
          let section = document.querySelector(window.location.hash);
          let scrollMarginTop = getComputedStyle(section).scrollMarginTop;
          window.scrollTo({
            top: section.offsetTop - parseInt(scrollMarginTop),
            behavior: 'smooth'
          });
        }, 100);
      }
    }
  });

  /**
   * Navmenu Scrollspy
   */
  let navmenulinks = document.querySelectorAll('.navmenu a');

  function navmenuScrollspy() {
    navmenulinks.forEach(navmenulink => {
      if (!navmenulink.hash) return;
      let section = document.querySelector(navmenulink.hash);
      if (!section) return;
      let position = window.scrollY + 200;
      if (position >= section.offsetTop && position <= (section.offsetTop + section.offsetHeight)) {
        document.querySelectorAll('.navmenu a.active').forEach(link => link.classList.remove('active'));
        navmenulink.classList.add('active');
      } else {
        navmenulink.classList.remove('active');
      }
    })
  }
  window.addEventListener('load', navmenuScrollspy);
  document.addEventListener('scroll', navmenuScrollspy);

})();
function openModal() {
  document.getElementById("authModal").style.display = "block";
}

function closeModal() {
  document.getElementById("authModal").style.display = "none";
}

function showForm(type) {
  const loginForm = document.getElementById("loginForm");
  const registerForm = document.getElementById("registerForm");
  const tabs = document.querySelectorAll(".tab-btn");

  if (type === "login") {
    loginForm.style.display = "flex";
    registerForm.style.display = "none";
  } else {
    loginForm.style.display = "none";
    registerForm.style.display = "flex";
  }

  tabs.forEach(tab => tab.classList.remove("active"));
  document.querySelector(`.tab-btn[onclick="showForm('${type}')"]`).classList.add("active");
}

function openReportModal(id) {
    const modalElement = document.getElementById('reportModal');
    const modal = new bootstrap.Modal(modalElement);

    // Reset radio buttons
    modalElement.querySelectorAll('input[name="reason"]').forEach(r => r.checked = false);

    // Reset textarea
    const textarea = document.getElementById('otherText');
    textarea.style.display = 'none';
    textarea.value = '';

    // ? Inject or update hidden input field with job ID
    const form = modalElement.querySelector('form');
    let hiddenInput = form.querySelector('input[name="id"]');

    if (!hiddenInput) {
        hiddenInput = document.createElement('input');
        hiddenInput.type = 'hidden';
        hiddenInput.name = 'id';
        form.appendChild(hiddenInput);
    }
    hiddenInput.value = id;

    // Show modal
    modal.show();
}

// ? Show/hide textarea based on "Other" selection
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('reportModal');
    const form = modal.querySelector('form');
    const otherRadio = document.getElementById('other');
    const otherText = document.getElementById('otherText');

    // Radio change listener
    modal.querySelectorAll('input[name="reason"]').forEach(input => {
        input.addEventListener('change', () => {
            otherText.style.display = (otherRadio.checked) ? 'block' : 'none';
        });
    });

    // Submit listener
    form.addEventListener('submit', function (e) {
        if (otherRadio.checked) {
            const text = otherText.value.trim();
            if (text === "") {
                e.preventDefault();
                alert("Please describe the issue.");
                otherText.focus();
                return;
            }
            otherRadio.value = text; // Replace 'Other' with text
        }
    });
});

const perPage = 7;

// Function to paginate specific set of cards
function paginateCards(cardsClass, pageElements) {
    const cards = document.querySelectorAll(cardsClass);
    const totalPages = Math.ceil(cards.length / perPage);
    let currentPage = 1;

    function showPage(page) {
        if (page < 1) page = 1;
        if (page > totalPages) page = totalPages;
        currentPage = page;

        cards.forEach((card, i) => {
            card.style.display = (i >= (page - 1) * perPage && i < page * perPage) ? "block" : "none";
        });

        pageElements.currentBtn.textContent = page;
        pageElements.pageBefore.textContent = page > 1 ? page - 1 : "";
        pageElements.pageAfter.textContent = page < totalPages ? page + 1 : "";
        pageElements.pageBefore.style.display = page > 1 ? "inline" : "none";
        pageElements.pageAfter.style.display = page < totalPages ? "inline" : "none";
    }

    // Event Listeners
    pageElements.firstBtn.onclick = () => showPage(1);
    pageElements.prevBtn.onclick = () => showPage(currentPage - 1);
    pageElements.nextBtn.onclick = () => showPage(currentPage + 1);
    pageElements.lastBtn.onclick = () => showPage(totalPages);
    pageElements.pageBefore.onclick = () => showPage(currentPage - 1);
    pageElements.pageAfter.onclick = () => showPage(currentPage + 1);
    pageElements.currentBtn.onclick = () => showPage(currentPage);

    showPage(1); // Initial
}

// Paginate All Jobs
paginateCards(".job-card:not(.saved)", {
    firstBtn: document.getElementById("firstPageAll"),
    prevBtn: document.getElementById("prevPageAll"),
    nextBtn: document.getElementById("nextPageAll"),
    lastBtn: document.getElementById("lastPageAll"),
    pageBefore: document.getElementById("pageBeforeAll"),
    pageAfter: document.getElementById("pageAfterAll"),
    currentBtn: document.getElementById("currentPageAll")
});

// Paginate Saved Jobs
paginateCards(".job-card.saved", {
    firstBtn: document.getElementById("firstPageSaved"),
    prevBtn: document.getElementById("prevPageSaved"),
    nextBtn: document.getElementById("nextPageSaved"),
    lastBtn: document.getElementById("lastPageSaved"),
    pageBefore: document.getElementById("pageBeforeSaved"),
    pageAfter: document.getElementById("pageAfterSaved"),
    currentBtn: document.getElementById("currentPageSaved")
});

// Tab Switching
const tabAll = document.getElementById("tabAll");
const tabSaved = document.getElementById("tabSaved");
const container = document.getElementById("jobContainer");

tabAll.addEventListener("click", () => {
    tabAll.classList.add("btn-primary", "active");
    tabAll.classList.remove("btn-outline-primary");
    tabSaved.classList.remove("btn-primary", "active");
    tabSaved.classList.add("btn-outline-primary");

    document.getElementById("paginationAll").style.display = "flex";
    document.getElementById("paginationSaved").style.display = "none";

    document.querySelectorAll(".job-card").forEach(c => {
        c.style.display = c.classList.contains("saved") ? "none" : "block";
    });
});

tabSaved.addEventListener("click", () => {
    tabSaved.classList.add("btn-primary", "active");
    tabSaved.classList.remove("btn-outline-primary");
    tabAll.classList.remove("btn-primary", "active");
    tabAll.classList.add("btn-outline-primary");

    document.getElementById("paginationAll").style.display = "none";
    document.getElementById("paginationSaved").style.display = "flex";

    document.querySelectorAll(".job-card").forEach(c => {
        c.style.display = c.classList.contains("saved") ? "block" : "none";
    });
});

// Truncate long descriptions
document.querySelectorAll(".job-description").forEach(p => {
    const fullText = p.textContent.trim();
    const words = fullText.split(/\s+/);
    if (words.length > 30) {
        p.textContent = words.slice(0, 30).join(" ") + " ....";
    }
});

// Trigger All tab on load
tabAll.click();

document.getElementById('cvFile').addEventListener('change', function () {
    const file = this.files[0];
    if (file && file.type !== 'application/pdf') {
        alert('Only PDF files are allowed!');
        this.value = ''; // reset
    }
});

function previewImageprofile(event) {
    const reader = new FileReader();
    reader.onload = function () {
        const output = document.getElementById('profilePic');
        output.src = reader.result;
    };
    if (event.target.files[0]) {
        reader.readAsDataURL(event.target.files[0]);
    }
}

function showPDFPreview(event) {
    const file = event.target.files[0];
    if (!file || file.type !== "application/pdf") {
        alert("Please select a valid PDF file.");
        return;
    }

    // Show selected file name
    document.getElementById('pdfFileName').innerText = file.name;

    // Create and show preview
    const fileURL = URL.createObjectURL(file);
    const previewDiv = document.getElementById('newResumePreview');
    previewDiv.innerHTML = `
          <iframe src="${fileURL}" width="100%" height="700px" style="border: 1px solid #ccc; border-radius: 8px;"></iframe>
        `;
}


