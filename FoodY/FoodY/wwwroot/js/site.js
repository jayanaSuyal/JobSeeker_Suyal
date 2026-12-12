// FoodY — menu cart (localStorage), ticker, navbar & newsletter helpers.
(function () {
    "use strict";

    var CART_KEY = "foody-cart";
    var DELIVERY_FEE = 60;
    var FREE_DELIVERY_ABOVE = 999;

    /* ---------- tiny helpers ---------- */
    function esc(s) {
        return String(s).replace(/[&<>"']/g, function (c) {
            return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c];
        });
    }
    function fmt(n) {
        n = Math.round((Number(n) + Number.EPSILON) * 100) / 100;
        return "Rs. " + n.toLocaleString("en-US", { maximumFractionDigits: 2 });
    }
    function $(sel, root) { return (root || document).querySelector(sel); }
    function $all(sel, root) { return Array.prototype.slice.call((root || document).querySelectorAll(sel)); }

    /* ---------- toast ---------- */
    var toastTimer = null;
    function toast(message) {
        var el = $("#fyToast");
        if (!el) return;
        el.textContent = message;
        el.classList.add("show");
        window.clearTimeout(toastTimer);
        toastTimer = window.setTimeout(function () { el.classList.remove("show"); }, 2600);
    }

    /* ---------- cart store ---------- */
    function readCart() {
        try {
            var raw = window.localStorage.getItem(CART_KEY);
            var items = raw ? JSON.parse(raw) : [];
            return Array.isArray(items) ? items : [];
        } catch (e) { return []; }
    }
    function writeCart(items) {
        try { window.localStorage.setItem(CART_KEY, JSON.stringify(items)); } catch (e) { /* private mode */ }
    }
    function cartCount(items) {
        return items.reduce(function (sum, i) { return sum + (Number(i.qty) || 0); }, 0);
    }
    function subtotal(items) {
        return items.reduce(function (sum, i) { return sum + (Number(i.price) || 0) * (Number(i.qty) || 0); }, 0);
    }
    function deliveryFor(sub) { return sub >= FREE_DELIVERY_ABOVE || sub === 0 ? 0 : DELIVERY_FEE; }

    function updateBadge() {
        var badge = $("#cartCount");
        if (!badge) return;
        var n = cartCount(readCart());
        badge.textContent = String(n);
        badge.classList.add("bump");
        window.setTimeout(function () { badge.classList.remove("bump"); }, 220);
    }

    function renderCart() {
        var items = readCart();
        var list = $("#cartItems");
        var empty = $("#cartEmpty");
        var foot = $("#cartFoot");
        var totalEl = $("#cartTotal");
        if (!list || !empty || !foot || !totalEl) return;

        var has = items.length > 0;
        empty.classList.toggle("d-none", has);
        foot.classList.toggle("d-none", !has);

        if (!has) { list.innerHTML = ""; totalEl.textContent = fmt(0); return; }

        list.innerHTML = items.map(function (i) {
            var lineTotal = (Number(i.price) || 0) * (Number(i.qty) || 0);
            return (
                '<div class="cart-line" data-id="' + esc(i.id) + '">' +
                    '<div class="cart-line-emoji ' + esc(i.art || "art-1") + '" aria-hidden="true">' + esc(i.emoji || "🍽️") + '</div>' +
                    '<div class="cart-line-info">' +
                        '<b title="' + esc(i.name) + '">' + esc(i.name) + '</b>' +
                        '<small>' + fmt(i.price) + ' each</small>' +
                        '<div class="qty" style="margin-top:.35rem">' +
                            '<button type="button" data-qty="-1" aria-label="Decrease quantity">−</button>' +
                            '<span>' + (Number(i.qty) || 1) + '</span>' +
                            '<button type="button" data-qty="1" aria-label="Increase quantity">+</button>' +
                        '</div>' +
                    '</div>' +
                    '<div class="d-flex flex-column align-items-end gap-1">' +
                        '<button type="button" class="cart-remove" data-remove aria-label="Remove ' + esc(i.name) + '">×</button>' +
                        '<span class="cart-line-total">' + fmt(lineTotal) + '</span>' +
                    '</div>' +
                '</div>'
            );
        }).join("");

        var sub = subtotal(items);
        var delivery = deliveryFor(sub);
        totalEl.textContent = fmt(sub + delivery);
        var note = foot.querySelector(".cart-note");
        if (note) {
            note.textContent = delivery === 0
                ? "Free delivery unlocked 🎉 · Cash on Delivery · Khalti online"
                : "Delivery " + fmt(DELIVERY_FEE) + " · free above " + fmt(FREE_DELIVERY_ABOVE) + " · COD · Khalti online";
        }
    }

    function addToCart(btn) {
        var id = btn.getAttribute("data-id");
        var name = btn.getAttribute("data-name") || "Dish";
        var price = Number(btn.getAttribute("data-price") || "0");
        var emoji = btn.getAttribute("data-emoji") || "🍽️";
        if (!id || !(price >= 0)) return;

        var items = readCart();
        var existing = items.filter(function (i) { return String(i.id) === String(id); })[0];
        if (existing) {
            existing.qty = (Number(existing.qty) || 1) + 1;
        } else {
            items.push({ id: id, name: name, price: price, emoji: emoji, qty: 1, art: btn.getAttribute("data-art") || "art-1" });
        }
        writeCart(items);
        updateBadge();
        renderCart();
        toast(name + " added to your cart");
    }

    /* ---------- event wiring ---------- */
    document.addEventListener("click", function (e) {
        var addBtn = e.target.closest("[data-add-to-cart]");
        if (addBtn) { e.preventDefault(); addToCart(addBtn); return; }

        var qtyBtn = e.target.closest("[data-qty]");
        if (qtyBtn) {
            var line = qtyBtn.closest(".cart-line");
            var id = line && line.getAttribute("data-id");
            var delta = Number(qtyBtn.getAttribute("data-qty"));
            var items = readCart();
            for (var i = 0; i < items.length; i++) {
                if (String(items[i].id) === String(id)) {
                    items[i].qty = Math.max(0, (Number(items[i].qty) || 1) + delta);
                }
            }
            items = items.filter(function (i) { return (Number(i.qty) || 0) > 0; });
            writeCart(items);
            updateBadge();
            renderCart();
            return;
        }

        var removeBtn = e.target.closest("[data-remove]");
        if (removeBtn) {
            var line2 = removeBtn.closest(".cart-line");
            var rid = line2 && line2.getAttribute("data-id");
            var remaining = readCart().filter(function (i) { return String(i.id) !== String(rid); });
            writeCart(remaining);
            updateBadge();
            renderCart();
            return;
        }

        if (e.target.closest("#cartClear")) {
            writeCart([]);
            updateBadge();
            renderCart();
            toast("Cart cleared");
            return;
        }

        var copyBtn = e.target.closest("[data-copy]");
        if (copyBtn) {
            var text = copyBtn.getAttribute("data-copy") || "";
            var done = function () { toast("Copied “" + text + "”"); };
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(text).then(done, done);
            } else { done(); }
            return;
        }
    });

    document.addEventListener("shown.bs.offcanvas", function (e) {
        if (e.target && e.target.id === "cartDrawer") renderCart();
    });

    /* ---------- ticker: duplicate content for a seamless loop ---------- */
    (function () {
        var track = $("#tickerTrack");
        if (track && !track.dataset.duped) {
            track.innerHTML += track.innerHTML;
            track.dataset.duped = "true";
        }
    })();

    /* ---------- sticky navbar shadow ---------- */
    (function () {
        var nav = $("#fyNavbar");
        if (!nav) return;
        var onScroll = function () { nav.classList.toggle("scrolled", window.scrollY > 8); };
        onScroll();
        window.addEventListener("scroll", onScroll, { passive: true });
    })();

    /* ---------- newsletter (client-side acknowledgement) ---------- */
    (function () {
        var form = $("#newsletterForm");
        var ok = $("#newsletterOk");
        if (!form || !ok) return;
        form.addEventListener("submit", function (e) {
            e.preventDefault();
            var email = $("#nlEmail");
            if (!email || !email.value || !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email.value)) {
                if (email) email.focus();
                toast("Please enter a valid email");
                return;
            }
            form.classList.add("d-none");
            ok.classList.remove("d-none");
            toast("Subscribed! Welcome to The Sunday Snack");
        });
    })();

    /* ---------- boot ---------- */
    updateBadge();
    renderCart();
})();
