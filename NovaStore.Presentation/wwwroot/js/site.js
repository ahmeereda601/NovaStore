
// ========================================
// NOVASTORE - LANGUAGE & THEME SETTINGS
// ========================================

const translations = {
    en: {
        home: "Home",
        shop: "Shop",
        admin: "Admin",
        orders: "Orders",
        login: "Login",
        register: "Register",
        logout: "Logout",
        favorites: "Favorites",
        announcement: "Free shipping on orders over $200",
        footerDescription: "Thoughtful essentials for everyday living.",
        explore: "Explore",
        allProducts: "All Products",
        support: "Support",
        contact: "Contact",
        yourBag: "Your Bag",
        search: "Search products...",
        menu: "Open menu",
        changeLanguage: "Change language",
        toggleTheme: "Toggle dark mode",

        addFavorite: "Add to favorites",
        removeFavorite: "Remove from favorites",
        addToBag: "Add to bag",
        quantity: "Quantity",
        inStock: "● In stock — ready to ship",
        outOfStock: "● Out of stock",
        stock: "Stock",
        save: "Save",

        noReviews: "No reviews yet",
        noReviewsYet: "No reviews yet",
        noReviewsFirst: "No reviews yet. Be the first to review this product.",
        writeReview: "Write a review",
        readReviews: "Read reviews",
        submitReview: "Submit review",
        customerVoices: "CUSTOMER VOICES",
        reviews: "Reviews",
        reviewCount: "Reviews",
        rating: "Rating",
        chooseStars: "Choose your rating",
        yourReview: "Your review",
        reviewPlaceholder: "Share your experience with this product...",
        foundHelpful: "Was this review helpful?",
        youFoundHelpful: "You found this review helpful.",
        helpful: "Helpful",
        reviewedProduct: "You have reviewed this product.",
        signIn: "Sign in",
        toWriteReview: "to write a review or vote.",

        moreToExplore: "More to explore",
        moreTo: "More to",
        youMayAlsoLove: "YOU MAY ALSO LOVE",
        perks: "Product benefits",

        updating: "Updating…",
        cartUpdated: "Cart updated.",
        savingQuantity: "Saving your latest quantity…",
        free: "FREE",
        freeShippingUnlocked: "✓ You've unlocked free shipping!",
        addMoreForShipping: "Add {amount} more for free shipping.",
        invalidQuantity: "Enter a quantity from {min} to {max}.",
        updateError: "Could not update this quantity. Please try again.",

        switchToLight: "Switch to light mode",
        switchToDark: "Switch to dark mode",

        showPassword: "Show password",
        hidePassword: "Hide password",
        showConfirmPassword: "Show confirm password",
        hideConfirmPassword: "Hide confirm password"
    },

    ar: {
        home: "الرئيسية",
        shop: "المتجر",
        admin: "الإدارة",
        orders: "طلباتي",
        login: "تسجيل الدخول",
        register: "إنشاء حساب",
        logout: "تسجيل الخروج",
        favorites: "المفضلة",
        announcement: "شحن مجاني للطلبات التي تزيد عن 200 دولار",
        footerDescription: "منتجات مختارة بعناية لتناسب حياتك اليومية.",
        explore: "استكشف",
        allProducts: "كل المنتجات",
        support: "الدعم",
        contact: "تواصل معنا",
        yourBag: "سلة التسوق",
        search: "ابحث عن المنتجات...",
        menu: "فتح القائمة",
        changeLanguage: "تغيير اللغة",
        toggleTheme: "تغيير الوضع الليلي",

        addFavorite: "أضف إلى المفضلة",
        removeFavorite: "إزالة من المفضلة",
        addToBag: "أضف إلى السلة",
        quantity: "الكمية",
        inStock: "● متوفر وجاهز للشحن",
        outOfStock: "● غير متوفر",
        stock: "المخزون",
        save: "حفظ",

        noReviews: "لا توجد مراجعات حتى الآن",
        noReviewsYet: "لا توجد مراجعات حتى الآن",
        noReviewsFirst: "لا توجد مراجعات حتى الآن. كن أول من يراجع هذا المنتج.",
        writeReview: "اكتب مراجعة",
        readReviews: "اقرأ المراجعات",
        submitReview: "إرسال المراجعة",
        customerVoices: "آراء العملاء",
        reviews: "المراجعات",
        reviewCount: "مراجعات",
        rating: "التقييم",
        chooseStars: "اختر تقييمك",
        yourReview: "مراجعتك",
        reviewPlaceholder: "شاركنا تجربتك مع هذا المنتج...",
        foundHelpful: "هل كانت هذه المراجعة مفيدة؟",
        youFoundHelpful: "لقد وجدت هذه المراجعة مفيدة.",
        helpful: "مفيد",
        reviewedProduct: "لقد أضفت مراجعة لهذا المنتج بالفعل.",
        signIn: "تسجيل الدخول",
        toWriteReview: "لكتابة مراجعة أو التصويت.",

        moreToExplore: "اكتشف المزيد",
        moreTo: "المزيد من",
        youMayAlsoLove: "قد يعجبك أيضًا",
        perks: "مميزات المنتج",

        updating: "جارٍ التحديث…",
        cartUpdated: "تم تحديث السلة.",
        savingQuantity: "جارٍ حفظ الكمية الجديدة…",
        free: "مجاني",
        freeShippingUnlocked: "✓ لقد حصلت على الشحن المجاني!",
        addMoreForShipping: "أضف منتجات بقيمة {amount} للحصول على الشحن المجاني.",
        invalidQuantity: "أدخل كمية من {min} إلى {max}.",
        updateError: "تعذر تحديث الكمية. حاول مرة أخرى.",

        switchToLight: "التبديل إلى الوضع الفاتح",
        switchToDark: "التبديل إلى الوضع الداكن",

        showPassword: "إظهار كلمة المرور",
        hidePassword: "إخفاء كلمة المرور",
        showConfirmPassword: "إظهار تأكيد كلمة المرور",
        hideConfirmPassword: "إخفاء تأكيد كلمة المرور"
    }
};


// ========================================
// SAVED SETTINGS
// ========================================

const getSavedSetting = (key, fallback) => {
    try {
        return localStorage.getItem(key) || fallback;
    } catch {
        return fallback;
    }
};

const saveSetting = (key, value) => {
    try {
        localStorage.setItem(key, value);
    } catch {
        // Continue without saving if browser storage is unavailable.
    }
};

const currentLanguage = () =>
    document.documentElement.lang === 'ar' ? 'ar' : 'en';

const translate = (key, values = {}) => {
    const dictionary = translations[currentLanguage()];
    let result = dictionary[key] ?? translations.en[key] ?? key;

    Object.entries(values).forEach(([name, value]) => {
        result = result.replaceAll(`{${name}}`, String(value));
    });

    return result;
};


// ========================================
// UPDATE TRANSLATED TEXT
// Preserve nested icons and elements
// ========================================

const updateTranslatedText = (element, text) => {
    const textNode = [...element.childNodes].find((node) =>
        node.nodeType === 3 && node.textContent.trim().length > 0
    );

    if (textNode) {
        textNode.textContent = text;
    } else {
        element.prepend(document.createTextNode(text));
    }
};


// ========================================
// APPLY LANGUAGE
// ========================================

const applyLanguage = (language) => {
    const selectedLanguage = language === 'ar' ? 'ar' : 'en';
    const dictionary = translations[selectedLanguage];

    document.documentElement.lang = selectedLanguage;
    document.documentElement.dir =
        selectedLanguage === 'ar' ? 'rtl' : 'ltr';

    document.querySelectorAll('[data-i18n]').forEach((element) => {
        const key = element.dataset.i18n;

        if (dictionary[key] !== undefined) {
            updateTranslatedText(element, dictionary[key]);
        }
    });

    document.querySelectorAll('[data-i18n-placeholder]').forEach((element) => {
        const key = element.dataset.i18nPlaceholder;

        if (dictionary[key] !== undefined) {
            element.placeholder = dictionary[key];
        }
    });

    document.querySelectorAll('[data-i18n-title]').forEach((element) => {
        const key = element.dataset.i18nTitle;

        if (dictionary[key] !== undefined) {
            element.title = dictionary[key];
        }
    });

    document.querySelectorAll('[data-i18n-aria-label]').forEach((element) => {
        const key = element.dataset.i18nAriaLabel;

        if (dictionary[key] !== undefined) {
            element.setAttribute('aria-label', dictionary[key]);
        }
    });

    const languageButton = document.getElementById('languageBtn');

    if (languageButton) {
        languageButton.textContent =
            selectedLanguage === 'ar' ? 'EN' : 'AR';

        languageButton.setAttribute(
            'aria-label',
            dictionary.changeLanguage
        );

        languageButton.title = dictionary.changeLanguage;
    }

    const themeButton = document.getElementById('themeBtn');

    if (themeButton) {
        themeButton.setAttribute(
            'aria-label',
            dictionary.toggleTheme
        );
    }

    saveSetting('nova-language', selectedLanguage);
};


// ========================================
// APPLY THEME
// ========================================

const applyTheme = (theme) => {
    const selectedTheme = theme === 'dark' ? 'dark' : 'light';

    document.documentElement.dataset.theme = selectedTheme;

    const themeButton = document.getElementById('themeBtn');

    if (themeButton) {
        themeButton.textContent =
            selectedTheme === 'dark' ? '☀' : '☾';

        themeButton.title = translate(
            selectedTheme === 'dark'
                ? 'switchToLight'
                : 'switchToDark'
        );
    }

    saveSetting('nova-theme', selectedTheme);
};


// ========================================
// INITIALIZE SETTINGS
// ========================================

applyLanguage(getSavedSetting('nova-language', 'en'));
applyTheme(getSavedSetting('nova-theme', 'light'));


// ========================================
// LANGUAGE BUTTON
// ========================================

document.getElementById('languageBtn')?.addEventListener('click', () => {
    applyLanguage(currentLanguage() === 'en' ? 'ar' : 'en');

    applyTheme(
        document.documentElement.dataset.theme || 'light'
    );
});


// ========================================
// THEME BUTTON
// ========================================

document.getElementById('themeBtn')?.addEventListener('click', () => {
    const currentTheme =
        document.documentElement.dataset.theme || 'light';

    applyTheme(currentTheme === 'light' ? 'dark' : 'light');
});


// ========================================
// MOBILE MENU
// ========================================

const menuButton = document.getElementById('menuBtn');
const mobileNav = document.getElementById('mobileNav');

menuButton?.addEventListener('click', () => {
    const isOpen = mobileNav?.classList.toggle('open') ?? false;

    menuButton.setAttribute('aria-expanded', String(isOpen));
});


// ========================================
// TOAST MESSAGE
// ========================================

const toast = document.querySelector('.toast');

if (toast) {
    setTimeout(() => toast.remove(), 3500);
}


// ========================================
// IMAGE FALLBACK
// ========================================

document.querySelectorAll('img').forEach((img) => {
    img.addEventListener('error', () => {
        if (!img.dataset.fallback) {
            img.dataset.fallback = '1';
            img.src = '/images/placeholder.svg';
        }
    });
});


// ========================================
// CART QUANTITY UPDATE
// ========================================

const cart = document.getElementById('cart');

if (cart) {
    const currency = new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD'
    });

    let updateTimer;
    let updateInFlight = false;

    const quantityInputs = [
        ...cart.querySelectorAll(
            '[data-quantity-form] input[name="quantity"]'
        )
    ];

    const scheduleQuantityUpdate = (input) => {
        clearTimeout(updateTimer);

        updateTimer = setTimeout(() => {
            updateQuantity(input);
        }, 350);
    };

    const updateQuantity = async (input) => {
        const form = input.closest('form');
        const item = input.closest('[data-cart-item]');
        const status = item?.querySelector('[data-quantity-status]');

        const quantity = Number.parseInt(input.value, 10);
        const minimum = Number.parseInt(input.min, 10) || 1;
        const maximum = Number.parseInt(input.max, 10);

        const previous = Number.parseInt(
            input.dataset.savedQuantity ?? input.defaultValue,
            10
        );

        if (!form || !item || !status) return;

        if (
            !Number.isInteger(quantity) ||
            quantity < minimum ||
            quantity > maximum
        ) {
            input.setAttribute('aria-invalid', 'true');

            status.textContent = translate('invalidQuantity', {
                min: minimum,
                max: maximum
            });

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

        removeButtons.forEach((button) => {
            button.disabled = true;
        });

        status.textContent = translate('updating');

        try {
            const token = form.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            const response = await fetch(form.action, {
                method: 'POST',

                headers: {
                    'Accept': 'application/json',
                    'Content-Type':
                        'application/x-www-form-urlencoded;charset=UTF-8',
                    'RequestVerificationToken': token ?? ''
                },

                body: new URLSearchParams(new FormData(form))
            });

            const result = await response.json();

            if (!response.ok) {
                if (Number.isInteger(result.quantity)) {
                    input.value = String(result.quantity);

                    input.dataset.savedQuantity =
                        String(result.quantity);
                }

                throw new Error(
                    result.message ?? translate('updateError')
                );
            }

            const hasNewerInput =
                input.value !== String(sentQuantity);

            if (!hasNewerInput) {
                input.value = String(result.quantity);
            }

            input.dataset.savedQuantity =
                String(result.quantity);

            item.querySelector('[data-line-total]').textContent =
                currency.format(result.lineTotal);

            cart.querySelector('[data-subtotal]').textContent =
                currency.format(result.subtotal);

            cart.querySelector('[data-shipping]').textContent =
                result.shipping === 0
                    ? translate('free')
                    : currency.format(result.shipping);

            cart.querySelector('[data-total]').textContent =
                currency.format(result.total);

            cart.querySelector('[data-cart-items-count]').textContent =
                result.cartQuantity;

            document.querySelector('.cartcount')?.replaceChildren(
                String(result.cartQuantity)
            );

            const threshold = Number(cart.dataset.shippingThreshold);

            cart.querySelector('[data-shipping-message]').textContent =
                result.subtotal >= threshold
                    ? translate('freeShippingUnlocked')
                    : translate('addMoreForShipping', {
                        amount: currency.format(
                            threshold - result.subtotal
                        )
                    });

            status.textContent = hasNewerInput
                ? translate('savingQuantity')
                : translate('cartUpdated');

        } catch (error) {
            status.textContent =
                error instanceof Error
                    ? error.message
                    : translate('updateError');

        } finally {
            updateInFlight = false;

            removeButtons.forEach((button) => {
                button.disabled = false;
            });

            const changedInput = quantityInputs.find((quantityInput) => {
                const current = Number.parseInt(
                    quantityInput.value,
                    10
                );

                const minimum =
                    Number.parseInt(quantityInput.min, 10) || 1;

                const maximum =
                    Number.parseInt(quantityInput.max, 10);

                const saved = Number.parseInt(
                    quantityInput.dataset.savedQuantity ??
                    quantityInput.defaultValue,
                    10
                );

                return (
                    Number.isInteger(current) &&
                    current >= minimum &&
                    current <= maximum &&
                    current !== saved
                );
            });

            if (changedInput) {
                scheduleQuantityUpdate(changedInput);
            }
        }
    };

    quantityInputs.forEach((input) => {
        input.dataset.savedQuantity = input.value;

        input.addEventListener('input', () => {
            input.removeAttribute('aria-invalid');

            input.closest('[data-cart-item]')
                ?.querySelector('[data-quantity-status]')
                ?.replaceChildren();

            scheduleQuantityUpdate(input);
        });

        input.addEventListener('change', () => {
            scheduleQuantityUpdate(input);
        });
    });
}


// ========================================
// CLEAR LOGIN CREDENTIALS
// ========================================

document.querySelector('[data-clear-login-credentials]')
    ?.addEventListener('change', (event) => {
        const form = event.currentTarget.closest('form');

        form?.querySelectorAll('[data-login-credential]')
            .forEach((input) => {
                input.value = '';

                input.dispatchEvent(
                    new Event('input', { bubbles: true })
                );
            });
    });


// ========================================
// PASSWORD VISIBILITY TOGGLE
// ========================================

document.querySelectorAll('[data-password-toggle]')
    .forEach((toggle) => {
        const input = document.getElementById(
            toggle.dataset.passwordToggle
        );

        if (!input) return;

        const getPasswordLabel = (show) => {
            const isConfirmPassword =
                input.name === 'ConfirmPassword';

            if (isConfirmPassword) {
                return translate(
                    show
                        ? 'showConfirmPassword'
                        : 'hideConfirmPassword'
                );
            }

            return translate(
                show ? 'showPassword' : 'hidePassword'
            );
        };

        const updateToggleVisibility = () => {
            const hasPassword = input.value.length > 0;

            toggle.hidden = !hasPassword;

            if (!hasPassword) {
                input.type = 'password';

                toggle.setAttribute('aria-pressed', 'false');
                toggle.setAttribute('aria-label', getPasswordLabel(true));

                toggle.querySelector('[data-eye]')
                    ?.removeAttribute('hidden');

                toggle.querySelector('[data-eye-off]')
                    ?.setAttribute('hidden', '');
            }
        };

        updateToggleVisibility();

        input.addEventListener('input', updateToggleVisibility);
        input.addEventListener('change', updateToggleVisibility);

        toggle.addEventListener('click', () => {
            const showPassword = input.type === 'password';

            input.type = showPassword ? 'text' : 'password';

            toggle.setAttribute(
                'aria-pressed',
                String(showPassword)
            );

            toggle.setAttribute(
                'aria-label',
                getPasswordLabel(!showPassword)
            );

            toggle.querySelector('[data-eye]')
                ?.toggleAttribute('hidden', showPassword);

            toggle.querySelector('[data-eye-off]')
                ?.toggleAttribute('hidden', !showPassword);
        });
    });
