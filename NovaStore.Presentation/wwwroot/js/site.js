const menuButton = document.getElementById('menuBtn');
const mobileNav = document.getElementById('mobileNav');

menuButton?.addEventListener('click', () => {
    const isOpen = mobileNav?.classList.toggle('open') ?? false;
    menuButton.setAttribute('aria-expanded', String(isOpen));
});

const toast = document.querySelector('.toast');
if (toast) setTimeout(() => toast.remove(), 3500);

document.querySelectorAll('img').forEach((img) => {
    img.addEventListener('error', () => {
        if (!img.dataset.fallback) {
            img.dataset.fallback = '1';
            img.src = '/images/placeholder.svg';
        }
    });
});

const cart = document.getElementById('cart');
if (cart) {
    const currency = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });
    let updateTimer;
    let updateInFlight = false;
    const quantityInputs = [...cart.querySelectorAll('[data-quantity-form] input[name="quantity"]')];

    const scheduleQuantityUpdate = (input) => {
        clearTimeout(updateTimer);
        updateTimer = setTimeout(() => updateQuantity(input), 350);
    };

    const updateQuantity = async (input) => {
        const form = input.closest('form');
        const item = input.closest('[data-cart-item]');
        const status = item?.querySelector('[data-quantity-status]');
        const quantity = Number.parseInt(input.value, 10);
        const minimum = Number.parseInt(input.min, 10) || 1;
        const maximum = Number.parseInt(input.max, 10);
        const previous = Number.parseInt(input.dataset.savedQuantity ?? input.defaultValue, 10);

        if (!form || !item || !status) return;
        if (!Number.isInteger(quantity) || quantity < minimum || quantity > maximum) {
            input.setAttribute('aria-invalid', 'true');
            status.textContent = `Enter a quantity from ${minimum} to ${maximum}.`;
            return;
        }
        input.removeAttribute('aria-invalid');
        if (quantity === previous) {
            status.textContent = '';
            return;
        }
        if (updateInFlight) return;

        updateInFlight = true;
        const sentQuantity = quantity;
        const removeButtons = cart.querySelectorAll('.remove-btn');
        removeButtons.forEach((button) => { button.disabled = true; });
        status.textContent = 'Updating…';
        try {
            const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;
            const response = await fetch(form.action, {
                method: 'POST',
                headers: {
                    'Accept': 'application/json',
                    'Content-Type': 'application/x-www-form-urlencoded;charset=UTF-8',
                    'RequestVerificationToken': token ?? ''
                },
                body: new URLSearchParams(new FormData(form))
            });
            const result = await response.json();
            if (!response.ok) {
                if (Number.isInteger(result.quantity)) {
                    input.value = String(result.quantity);
                    input.dataset.savedQuantity = String(result.quantity);
                }
                throw new Error(result.message ?? 'Could not update this quantity. Please try again.');
            }

            const hasNewerInput = input.value !== String(sentQuantity);
            if (!hasNewerInput) input.value = String(result.quantity);
            input.dataset.savedQuantity = String(result.quantity);
            item.querySelector('[data-line-total]').textContent = currency.format(result.lineTotal);
            cart.querySelector('[data-subtotal]').textContent = currency.format(result.subtotal);
            cart.querySelector('[data-shipping]').textContent = result.shipping === 0 ? 'FREE' : currency.format(result.shipping);
            cart.querySelector('[data-total]').textContent = currency.format(result.total);
            cart.querySelector('[data-cart-items-count]').textContent = result.cartQuantity;
            document.querySelector('.cartcount')?.replaceChildren(String(result.cartQuantity));

            const threshold = Number(cart.dataset.shippingThreshold);
            cart.querySelector('[data-shipping-message]').textContent = result.subtotal >= threshold
                ? '✓ You\'ve unlocked free shipping!'
                : `Add ${currency.format(threshold - result.subtotal)} more for free shipping.`;
            status.textContent = hasNewerInput ? 'Saving your latest quantity…' : 'Cart updated.';
        } catch (error) {
            status.textContent = error instanceof Error ? error.message : 'Could not update this quantity. Please try again.';
        } finally {
            updateInFlight = false;
            removeButtons.forEach((button) => { button.disabled = false; });
            const changedInput = quantityInputs.find((quantityInput) => {
                const current = Number.parseInt(quantityInput.value, 10);
                const minimum = Number.parseInt(quantityInput.min, 10) || 1;
                const maximum = Number.parseInt(quantityInput.max, 10);
                const saved = Number.parseInt(quantityInput.dataset.savedQuantity ?? quantityInput.defaultValue, 10);
                return Number.isInteger(current) && current >= minimum && current <= maximum && current !== saved;
            });
            if (changedInput) scheduleQuantityUpdate(changedInput);
        }
    };

    quantityInputs.forEach((input) => {
        input.dataset.savedQuantity = input.value;
        input.addEventListener('input', () => {
            input.removeAttribute('aria-invalid');
            input.closest('[data-cart-item]')?.querySelector('[data-quantity-status]')?.replaceChildren();
            scheduleQuantityUpdate(input);
        });
        input.addEventListener('change', () => scheduleQuantityUpdate(input));
    });
}

document.querySelector('[data-clear-login-credentials]')?.addEventListener('change', (event) => {
    const form = event.currentTarget.closest('form');
    form?.querySelectorAll('[data-login-credential]').forEach((input) => {
        input.value = '';
        input.dispatchEvent(new Event('input', { bubbles: true }));
    });
});

document.querySelectorAll('[data-password-toggle]').forEach((toggle) => {
    const input = document.getElementById(toggle.dataset.passwordToggle);
    if (!input) return;

    const updateToggleVisibility = () => {
        const hasPassword = input.value.length > 0;
        toggle.hidden = !hasPassword;

        if (!hasPassword) {
            input.type = 'password';
            toggle.setAttribute('aria-pressed', 'false');
            toggle.setAttribute('aria-label', `Show ${input.name === 'ConfirmPassword' ? 'confirm password' : 'password'}`);
            toggle.querySelector('[data-eye]')?.removeAttribute('hidden');
            toggle.querySelector('[data-eye-off]')?.setAttribute('hidden', '');
        }
    };

    updateToggleVisibility();
    input.addEventListener('input', updateToggleVisibility);
    input.addEventListener('change', updateToggleVisibility);

    toggle.addEventListener('click', () => {
        const showPassword = input.type === 'password';
        input.type = showPassword ? 'text' : 'password';
        toggle.setAttribute('aria-pressed', String(showPassword));
        toggle.setAttribute('aria-label', `${showPassword ? 'Hide' : 'Show'} ${input.name === 'ConfirmPassword' ? 'confirm password' : 'password'}`);
        toggle.querySelector('[data-eye]')?.toggleAttribute('hidden', showPassword);
        toggle.querySelector('[data-eye-off]')?.toggleAttribute('hidden', !showPassword);
    });
});
