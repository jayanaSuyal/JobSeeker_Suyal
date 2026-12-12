// Elevate — small progressive enhancements. All core behaviour works without JS.
(function () {
    'use strict';

    // Mobile navigation
    var toggle = document.querySelector('[data-nav-toggle]');
    var mobileNav = document.getElementById('mobileNav');
    if (toggle && mobileNav) {
        toggle.addEventListener('click', function () {
            var open = mobileNav.classList.toggle('is-open');
            toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
    }

    // Job filters on small screens
    var filterToggle = document.querySelector('[data-filter-toggle]');
    var filterCard = document.getElementById('jobFilters');
    if (filterToggle && filterCard) {
        filterToggle.addEventListener('click', function () {
            filterCard.classList.toggle('is-open');
        });
    }

    // Dismiss flash messages
    document.querySelectorAll('[data-dismiss]').forEach(function (button) {
        button.addEventListener('click', function () {
            var flash = button.closest('.flash');
            if (flash) {
                flash.style.transition = 'opacity .2s ease, transform .2s ease';
                flash.style.opacity = '0';
                flash.style.transform = 'translateY(-4px)';
                setTimeout(function () { flash.remove(); }, 200);
            }
        });
    });

    // Show the chosen file name next to a file input
    document.querySelectorAll('input[type="file"]').forEach(function (input) {
        input.addEventListener('change', function () {
            var label = input.closest('.file-drop');
            if (!label) return;
            var target = label.querySelector('[data-file-name]');
            if (target && input.files && input.files.length) {
                target.textContent = input.files[0].name;
            }
        });
    });

    // Confirm destructive actions
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            if (!window.confirm(form.getAttribute('data-confirm'))) {
                event.preventDefault();
            }
        });
    });

    // Submit the jobs filter when a select changes
    document.querySelectorAll('[data-auto-submit]').forEach(function (control) {
        control.addEventListener('change', function () {
            if (control.form) control.form.submit();
        });
    });

    // Password visibility
    document.querySelectorAll('[data-toggle-password]').forEach(function (button) {
        button.addEventListener('click', function () {
            var input = document.getElementById(button.getAttribute('data-toggle-password'));
            if (!input) return;
            var isPassword = input.getAttribute('type') === 'password';
            input.setAttribute('type', isPassword ? 'text' : 'password');
            button.setAttribute('aria-label', isPassword ? 'Hide password' : 'Show password');
        });
    });
})();
