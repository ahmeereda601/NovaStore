// ========================================
// NOVASTORE - LANGUAGE & THEME SETTINGS
// ========================================

const translations = {
    en: {
        // General
        home: "Home",
        shop: "Shop",
        admin: "Admin",
        orders: "Orders",
        login: "Login",
        register: "Register",
        logout: "Log out",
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
        save: "Save",
        cancel: "Cancel",
        name: "Name",
        description: "Description",
        category: "Category",
        price: "Price",
        stock: "Stock",
        rating: "Rating",
        products: "Products",
        customer: "Customer",
        total: "Total",
        status: "Status",
        date: "Date",
        details: "details.",
        quantity: "Quantity",
        quantityShort: "Qty:",
        items: "item(s)",
        free: "FREE",

        // Home page
        heroEyebrow: "THE NEW STANDARD IN EVERYDAY",
        heroHeadingFirst: "Good design.",
        heroHeadingSecond: "Great living.",
        heroDescription: "Thoughtfully selected pieces that make every day feel a little more extraordinary. Find what speaks to you.",
        exploreCollectionHome: "Explore collection",
        discoverFavorites: "Discover favorites",
        happyShoppers: "Loved by 2,000+ happy shoppers",
        designedToInspire: "Designed to inspire",
        everydayArt: "The art of everyday living",
        newDrop: "NEW<br>DROP",
        curatedCollection: "01 / CURATED COLLECTION",
        scrollToExplore: "SCROLL TO EXPLORE ↓",
        thoughtfullyCurated: "Thoughtfully curated",
        onlyThingsWeLove: "Only the things we truly love",
        freeShippingBenefit: "Free shipping over $200",
        deliveredDoorstep: "Delivered to your doorstep",
        madeForLifestyle: "Made for your lifestyle",
        qualityYouCanCount: "Quality you can count on",
        handpickedForYou: "✳ HANDPICKED FOR YOU",
        crowdFavoritesFirst: "The crowd",
        crowdFavoritesSecond: "favorites.",
        crowdFavoritesDescription: "Meet the pieces everyone keeps coming back for.",
        shopAllProductsHome: "Shop all products",
        novaEdit: "THE NOVA EDIT / 2026",
        lessOrdinary: "Less ordinary.",
        moreYou: "More you.",
        editorialDescription: "Discover a collection of expressive essentials. Made to be worn, loved, and lived in — on your terms.",
        exploreFashion: "Explore fashion",
        theEdit: "N° 01 — THE EDIT",
        discoverSomethingNew: "DISCOVER SOMETHING NEW",
        freshFindsFirst: "Fresh",
        freshFindsSecond: "finds.",
        freshFindsDescription: "A little inspiration for your next favorite thing.",
        viewCollection: "View the collection",
        littleNote: "✳ A LITTLE NOTE FROM US",
        goodThingsComingFirst: "Good things are",
        coming: "coming.",
        newsletterDescription: "New drops, fresh inspiration, and a little something special.",
        sayHello: "Say hello",

        // Product cards and details
        addFavorite: "Add to favorites",
        removeFavorite: "Remove from favorites",
        addToBag: "Add to bag",
        inStock: "● In stock — ready to ship",
        outOfStock: "● Out of stock",
        noReviews: "No reviews yet",
        noReviewsYet: "No reviews yet",
        noReviewsFirst: "No reviews yet. Be the first to review this product.",
        writeReview: "Write a review",
        readReviews: "Read reviews",
        submitReview: "Submit review",
        customerVoices: "CUSTOMER VOICES",
        reviews: "Reviews",
        reviewCount: "Reviews",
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
        saveProduct: "Save product",
        editProduct: "Edit product",
        backToDashboard: "Back to dashboard",

        // Shop
        shopBreadcrumb: "Shop",
        shopHeading: "Find your next favorite.",
        shopDescription: "Explore thoughtful essentials made for everyday living.",
        categories: "Categories",
        filterNote: "Find exactly what you're looking for.",
        freeShippingNote: "Free shipping on orders over $200.",
        searchCollection: "Search the collection...",
        sortProducts: "Sort products",
        featured: "Featured",
        priceLowHigh: "Price: Low to High",
        priceHighLow: "Price: High to Low",
        nameAZ: "Name: A to Z",
        under200: "Under $200",
        over200: "$200 and above",
        searchButton: "Search",
        noProductsFound: "No products found",
        tryAnotherSearch: "Try another search or adjust your filters.",
        browseAll: "Browse all products",

        // Favorites
        favoritesBreadcrumb: "HOME / FAVORITES",
        favoritesHeadingFirst: "My",
        favoritesHeadingSecond: "Favorites.",
        favoritesDescription: "Your favorite products, all in one place.",
        noFavorites: "No favorites yet",
        noFavoritesDescription: "Products you add to your favorites will appear here.",
        exploreProducts: "Explore Products ↗",
        removeFromFavorites: "Remove from Favorites",

        // Cart
        yourSelection: "YOUR SELECTION",
        shoppingBagHeading: "Your shopping bag.",
        shoppingBagDescription: "Everything you've picked, all in one place.",
        emptyBag: "Your bag is empty.",
        emptyBagDescription: "Looks like you haven't added anything yet.",
        exploreCollection: "Explore the collection",
        yourItems: "Your items",
        remove: "Remove",
        continueShopping: "Continue shopping",
        orderSummary: "Order summary",
        subtotal: "Subtotal",
        shipping: "Shipping",
        proceedCheckout: "Proceed to checkout",
        checkoutPaymentNote: "Payment details will be collected at checkout.",
        updating: "Updating…",
        cartUpdated: "Cart updated.",
        savingQuantity: "Saving your latest quantity…",
        freeShippingUnlocked: "✓ You've unlocked free shipping!",
        addMoreForShipping: "Add {amount} more for free shipping.",
        invalidQuantity: "Enter a quantity from {min} to {max}.",
        updateError: "Could not update this quantity. Please try again.",

        // Checkout
        almostThere: "ALMOST THERE",
        checkoutHeading: "Complete your order.",
        checkoutDescription: "Add your delivery details and choose a payment method.",
        shippingInformation: "Shipping information",
        fullName: "Full name",
        yourFullName: "Your full name",
        emailAddress: "Email address",
        phoneNumber: "Phone number",
        phonePlaceholder: "Your phone number",
        city: "City",
        yourCity: "Your city",
        deliveryAddress: "Delivery address",
        addressPlaceholder: "Your full delivery address",
        orderNotes: "Order notes",
        orderNotesPlaceholder: "Any additional information? (Optional)",
        paymentMethod: "Payment method",
        choosePaymentMethod: "Choose a payment method",
        cashOnDelivery: "Cash on delivery",
        creditDebitCard: "Credit / Debit Card",
        mobileWallet: "Mobile Wallet",
        cardholderName: "Cardholder name",
        cardholderPlaceholder: "Name on card",
        cardNumber: "Card number",
        expiryMonth: "Expiry month",
        expiryYear: "Expiry year",
        walletProvider: "Wallet provider",
        chooseWallet: "Choose your wallet",
        walletPhone: "Wallet phone number",
        onlinePaymentsNotice: "Online payment information is collected for this coursework checkout experience.",
        paymentDisclaimer: "No real online payment is processed.",
        placeOrder: "Place order",
        yourOrder: "Your order",
        paymentDisclaimerShort: "No real payment is processed.",

        // Success
        thankYouNOVA: "THANK YOU FOR SHOPPING NOVA",
        orderSuccessHeading: "It's officially",
        yours: "yours.",
        orderSuccessDescription: "Your order has been placed successfully. No real shipment is arranged and no online payment is processed.",
        orderReference: "ORDER REFERENCE",
        orderTotal: "Order total",
        keepExploring: "Keep exploring",

        // Profile
        yourNovaAccount: "YOUR NOVA ACCOUNT",
        my: "My",
        profile: "profile.",
        profileIntro: "Keep your contact details up to date.",
        saveChanges: "Save changes",
        viewMyOrders: "View my orders",

        // Orders
        ordersIntro: "A little history of the things you picked.",
        noOrdersYet: "No orders yet",
        noOrdersDescription: "When you place an order, it will show up here.",
        exploreShop: "Explore the shop",
        backToProfile: "Back to profile",

        // Login
        goodToSeeYouAgain: "GOOD TO SEE YOU AGAIN",
        welcome: "Welcome",
        back: "back.",
        loginIntro: "Log in to view your profile and order history.",
        usernameOrEmail: "Username or email",
        yourUsernameOrEmail: "Your username or email",
        password: "Password",
        yourPassword: "Your password",
        accountType: "Account type",
        normalUser: "Normal user",
        keepSignedIn: "Keep me signed in for this session",
        newToNova: "New to NOVA?",
        createAccount: "Create an account",

        // Register
        welcomeToNova: "WELCOME TO NOVA",
        createYour: "Create your",
        account: "account.",
        registerIntro: "Save your details and keep track of your orders in one place.",
        username: "Username",
        chooseUsername: "Choose a username",
        yourPhoneNumber: "Your phone number",
        passwordPlaceholder: "At least 8 characters",
        passwordRequirements: "Use 8 or more characters, including a number, uppercase and lowercase letters, and a special character.",
        confirmPassword: "Confirm password",
        repeatPassword: "Repeat your password",
        alreadyHaveAccount: "Already have an account?",

        // Admin dashboard
        storeManagement: "STORE MANAGEMENT",
        dashboard: "dashboard.",
        addProduct: "+ Add product",
        manageCategories: "Manage categories",
        revenue: "REVENUE",
        product: "Product",
        actions: "Actions",
        view: "View",
        edit: "Edit",
        delete: "Delete",
        recentOrders: "Recent orders",
        order: "Order",
        productAction: "Add a",
        addProductAction: "Add a",
        editProductAction: "Edit",

        // Admin product form
        chooseCategory: "Choose a category",
        priceWithCurrency: "Price ($)",
        oldPrice: "Old price ($)",
        imageUrl: "Image URL",
        imageUrlPlaceholder: "https://...",
        badge: "Badge",
        featuredProduct: "Featured product",
        productDescription: "Description",

        // Admin categories
        manage: "Manage",
        addCategory: "Add category",
        update: "Update",
        renameUpdatesProducts: "Renaming this category also updates associated products.",

        // Status values
        newStatus: "New",
        processingStatus: "Processing",
        shippedStatus: "Shipped",
        deliveredStatus: "Delivered",
        cancelledStatus: "Cancelled",

        // Theme
        switchToLight: "Switch to light mode",
        switchToDark: "Switch to dark mode",

        // Password visibility
        showPassword: "Show password",
        hidePassword: "Hide password",
        showConfirmPassword: "Show confirm password",
        hideConfirmPassword: "Hide confirm password"
    },

    ar: {
        // General
        home: "الرئيسية",
        shop: "المتجر",
        admin: "الإدارة",
        orders: "الطلبات",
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
        save: "حفظ",
        cancel: "إلغاء",
        name: "الاسم",
        description: "الوصف",
        category: "القسم",
        price: "السعر",
        stock: "المخزون",
        rating: "التقييم",
        products: "المنتجات",
        customer: "العميل",
        total: "الإجمالي",
        status: "الحالة",
        date: "التاريخ",
        details: "التفاصيل.",
        quantity: "الكمية",
        quantityShort: "الكمية:",
        items: "منتج",
        free: "مجاني",

        // Home page
        heroEyebrow: "المعيار الجديد للحياة اليومية",
        heroHeadingFirst: "تصميم جميل.",
        heroHeadingSecond: "حياة أجمل.",
        heroDescription: "قطع مختارة بعناية تجعل كل يوم أكثر تميزًا. اكتشف ما يناسب ذوقك.",
        exploreCollectionHome: "اكتشف المجموعة",
        discoverFavorites: "اكتشف المنتجات المفضلة",
        happyShoppers: "محبوب من أكثر من 2,000 متسوق سعيد",
        designedToInspire: "تصميم يلهمك",
        everydayArt: "فن الاستمتاع بالحياة اليومية",
        newDrop: "جديد<br>وصل",
        curatedCollection: "01 / مجموعة مختارة بعناية",
        scrollToExplore: "مرر لاكتشاف المزيد ↓",
        thoughtfullyCurated: "اختيارات منتقاة بعناية",
        onlyThingsWeLove: "فقط المنتجات التي نحبها حقًا",
        freeShippingBenefit: "شحن مجاني للطلبات فوق 200 دولار",
        deliveredDoorstep: "يصل إلى باب منزلك",
        madeForLifestyle: "مصمم ليناسب أسلوب حياتك",
        qualityYouCanCount: "جودة يمكنك الاعتماد عليها",
        handpickedForYou: "✳ اختيرت بعناية من أجلك",
        crowdFavoritesFirst: "الأكثر",
        crowdFavoritesSecond: "إعجابًا.",
        crowdFavoritesDescription: "اكتشف المنتجات التي يعود الجميع لشرائها مرة بعد مرة.",
        shopAllProductsHome: "تسوق كل المنتجات",
        novaEdit: "اختيارات NOVA / 2026",
        lessOrdinary: "أقل اعتيادية.",
        moreYou: "أكثر تعبيرًا عنك.",
        editorialDescription: "اكتشف مجموعة من القطع المميزة التي صُممت لترتديها وتحبها وتعيش بها، بأسلوبك الخاص.",
        exploreFashion: "اكتشف الأزياء",
        theEdit: "رقم 01 — المجموعة المختارة",
        discoverSomethingNew: "اكتشف شيئًا جديدًا",
        freshFindsFirst: "اكتشافات",
        freshFindsSecond: "جديدة.",
        freshFindsDescription: "قليل من الإلهام لتجد منتجك المفضل القادم.",
        viewCollection: "شاهد المجموعة",
        littleNote: "✳ رسالة صغيرة منّا",
        goodThingsComingFirst: "أشياء جميلة",
        coming: "في الطريق.",
        newsletterDescription: "منتجات جديدة، وإلهام متجدد، ولمسات مميزة من أجلك.",
        sayHello: "تواصل معنا",

        // Product cards and details
        addFavorite: "أضف إلى المفضلة",
        removeFavorite: "إزالة من المفضلة",
        addToBag: "أضف إلى السلة",
        inStock: "● متوفر وجاهز للشحن",
        outOfStock: "● غير متوفر",
        noReviews: "لا توجد مراجعات حتى الآن",
        noReviewsYet: "لا توجد مراجعات حتى الآن",
        noReviewsFirst: "لا توجد مراجعات حتى الآن. كن أول من يراجع هذا المنتج.",
        writeReview: "اكتب مراجعة",
        readReviews: "اقرأ المراجعات",
        submitReview: "إرسال المراجعة",
        customerVoices: "آراء العملاء",
        reviews: "المراجعات",
        reviewCount: "مراجعات",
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
        saveProduct: "حفظ المنتج",
        editProduct: "تعديل المنتج",
        backToDashboard: "العودة إلى لوحة التحكم",

        // Shop
        shopBreadcrumb: "المتجر",
        shopHeading: "اعثر على منتجك المفضل القادم.",
        shopDescription: "اكتشف منتجات مختارة بعناية لتناسب حياتك اليومية.",
        categories: "الأقسام",
        filterNote: "اعثر على ما تبحث عنه بسهولة.",
        freeShippingNote: "شحن مجاني للطلبات التي تزيد عن 200 دولار.",
        searchCollection: "ابحث في المنتجات...",
        sortProducts: "ترتيب المنتجات",
        featured: "مميز",
        priceLowHigh: "السعر: من الأقل للأعلى",
        priceHighLow: "السعر: من الأعلى للأقل",
        nameAZ: "الاسم: من أ إلى ي",
        under200: "أقل من 200 دولار",
        over200: "200 دولار فأكثر",
        searchButton: "بحث",
        noProductsFound: "لم يتم العثور على منتجات",
        tryAnotherSearch: "جرّب بحثًا آخر أو غيّر خيارات التصفية.",
        browseAll: "عرض كل المنتجات",

        // Favorites
        favoritesBreadcrumb: "الرئيسية / المفضلة",
        favoritesHeadingFirst: "منتجاتي",
        favoritesHeadingSecond: "المفضلة.",
        favoritesDescription: "كل منتجاتك المفضلة في مكان واحد.",
        noFavorites: "لا توجد منتجات مفضلة حتى الآن",
        noFavoritesDescription: "المنتجات التي تضيفها إلى المفضلة ستظهر هنا.",
        exploreProducts: "استكشف المنتجات ↗",
        removeFromFavorites: "إزالة من المفضلة",

        // Cart
        yourSelection: "اختياراتك",
        shoppingBagHeading: "سلة التسوق الخاصة بك.",
        shoppingBagDescription: "كل المنتجات التي اخترتها في مكان واحد.",
        emptyBag: "سلتك فارغة.",
        emptyBagDescription: "يبدو أنك لم تضف أي منتجات بعد.",
        exploreCollection: "استكشف المنتجات",
        yourItems: "منتجاتك",
        remove: "إزالة",
        continueShopping: "متابعة التسوق",
        orderSummary: "ملخص الطلب",
        subtotal: "المجموع الفرعي",
        shipping: "الشحن",
        proceedCheckout: "إتمام الشراء",
        checkoutPaymentNote: "سيتم إدخال تفاصيل الدفع في صفحة إتمام الطلب.",
        updating: "جارٍ التحديث…",
        cartUpdated: "تم تحديث السلة.",
        savingQuantity: "جارٍ حفظ الكمية الجديدة…",
        freeShippingUnlocked: "✓ لقد حصلت على الشحن المجاني!",
        addMoreForShipping: "أضف منتجات بقيمة {amount} للحصول على الشحن المجاني.",
        invalidQuantity: "أدخل كمية من {min} إلى {max}.",
        updateError: "تعذر تحديث الكمية. حاول مرة أخرى.",

        // Checkout
        almostThere: "أوشكت على الانتهاء",
        checkoutHeading: "أكمل طلبك.",
        checkoutDescription: "أدخل بيانات التوصيل واختر طريقة الدفع.",
        shippingInformation: "بيانات التوصيل",
        fullName: "الاسم بالكامل",
        yourFullName: "اكتب اسمك بالكامل",
        emailAddress: "البريد الإلكتروني",
        phoneNumber: "رقم الهاتف",
        phonePlaceholder: "اكتب رقم هاتفك",
        city: "المدينة",
        yourCity: "اكتب مدينتك",
        deliveryAddress: "عنوان التوصيل",
        addressPlaceholder: "اكتب عنوان التوصيل بالكامل",
        orderNotes: "ملاحظات الطلب",
        orderNotesPlaceholder: "هل لديك أي معلومات إضافية؟ (اختياري)",
        paymentMethod: "طريقة الدفع",
        choosePaymentMethod: "اختر طريقة الدفع",
        cashOnDelivery: "الدفع عند الاستلام",
        creditDebitCard: "بطاقة ائتمان أو خصم",
        mobileWallet: "محفظة إلكترونية",
        cardholderName: "اسم صاحب البطاقة",
        cardholderPlaceholder: "الاسم المكتوب على البطاقة",
        cardNumber: "رقم البطاقة",
        expiryMonth: "شهر الانتهاء",
        expiryYear: "سنة الانتهاء",
        walletProvider: "مقدم خدمة المحفظة",
        chooseWallet: "اختر محفظتك",
        walletPhone: "رقم هاتف المحفظة",
        onlinePaymentsNotice: "يتم جمع بيانات الدفع ضمن تجربة إتمام الشراء الخاصة بالمشروع الدراسي.",
        paymentDisclaimer: "لا تتم معالجة أي مدفوعات إلكترونية حقيقية.",
        placeOrder: "تأكيد الطلب",
        yourOrder: "طلبك",
        paymentDisclaimerShort: "لا تتم معالجة أي مدفوعات حقيقية.",

        // Success
        thankYouNOVA: "شكرًا لتسوقك من NOVA",
        orderSuccessHeading: "أصبح الآن",
        yours: "ملكك.",
        orderSuccessDescription: "تم تسجيل طلبك بنجاح. لا يتم ترتيب شحنة حقيقية ولا تتم معالجة أي مدفوعات إلكترونية.",
        orderReference: "رقم الطلب",
        orderTotal: "إجمالي الطلب",
        keepExploring: "واصل الاستكشاف",

        // Profile
        yourNovaAccount: "حسابك في NOVA",
        my: "ملفي",
        profile: "الشخصي.",
        profileIntro: "حافظ على تحديث بيانات التواصل الخاصة بك.",
        saveChanges: "حفظ التغييرات",
        viewMyOrders: "عرض طلباتي",

        // Orders
        ordersIntro: "سجل بسيط بالمنتجات التي اخترتها.",
        noOrdersYet: "لا توجد طلبات حتى الآن",
        noOrdersDescription: "عندما تقوم بإنشاء طلب، سيظهر هنا.",
        exploreShop: "استكشف المتجر",
        backToProfile: "العودة إلى الملف الشخصي",

        // Login
        goodToSeeYouAgain: "سعداء برؤيتك مجددًا",
        welcome: "مرحبًا",
        back: "بعودتك.",
        loginIntro: "سجّل الدخول لعرض ملفك الشخصي وسجل طلباتك.",
        usernameOrEmail: "اسم المستخدم أو البريد الإلكتروني",
        yourUsernameOrEmail: "اكتب اسم المستخدم أو البريد الإلكتروني",
        password: "كلمة المرور",
        yourPassword: "اكتب كلمة المرور",
        accountType: "نوع الحساب",
        normalUser: "مستخدم عادي",
        keepSignedIn: "الاحتفاظ بتسجيل الدخول لهذه الجلسة",
        newToNova: "جديد في NOVA؟",
        createAccount: "أنشئ حسابًا",

        // Register
        welcomeToNova: "مرحبًا بك في NOVA",
        createYour: "أنشئ",
        account: "حسابك.",
        registerIntro: "احفظ بياناتك وتابع طلباتك من مكان واحد.",
        username: "اسم المستخدم",
        chooseUsername: "اختر اسم مستخدم",
        yourPhoneNumber: "اكتب رقم هاتفك",
        passwordPlaceholder: "8 أحرف على الأقل",
        passwordRequirements: "استخدم 8 أحرف أو أكثر، مع رقم وحروف كبيرة وصغيرة ورمز خاص.",
        confirmPassword: "تأكيد كلمة المرور",
        repeatPassword: "أعد كتابة كلمة المرور",
        alreadyHaveAccount: "لديك حساب بالفعل؟",

        // Admin dashboard
        storeManagement: "إدارة المتجر",
        dashboard: "لوحة التحكم.",
        addProduct: "+ إضافة منتج",
        manageCategories: "إدارة الأقسام",
        revenue: "الإيرادات",
        product: "المنتج",
        actions: "الإجراءات",
        view: "عرض",
        edit: "تعديل",
        delete: "حذف",
        recentOrders: "أحدث الطلبات",
        order: "الطلب",
        productAction: "إضافة",
        addProductAction: "إضافة",
        editProductAction: "تعديل",

        // Admin product form
        chooseCategory: "اختر قسمًا",
        priceWithCurrency: "السعر ($)",
        oldPrice: "السعر القديم ($)",
        imageUrl: "رابط الصورة",
        imageUrlPlaceholder: "https://...",
        badge: "شارة المنتج",
        featuredProduct: "منتج مميز",
        productDescription: "الوصف",

        // Admin categories
        manage: "إدارة",
        addCategory: "إضافة قسم",
        update: "تحديث",
        renameUpdatesProducts: "تغيير اسم القسم يحدّث الأقسام المرتبطة بالمنتجات أيضًا.",

        // Status values
        newStatus: "جديد",
        processingStatus: "قيد التجهيز",
        shippedStatus: "تم الشحن",
        deliveredStatus: "تم التوصيل",
        cancelledStatus: "ملغي",

        // Theme
        switchToLight: "التبديل إلى الوضع الفاتح",
        switchToDark: "التبديل إلى الوضع الداكن",

        // Password visibility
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
// ORDER STATUS TRANSLATION
// ========================================

const getStatusTranslationKey = (status) => {
    const keys = {
        New: 'newStatus',
        Processing: 'processingStatus',
        Shipped: 'shippedStatus',
        Delivered: 'deliveredStatus',
        Cancelled: 'cancelledStatus'
    };

    return keys[status] ?? null;
};

const translateOrderStatuses = (dictionary) => {
    document.querySelectorAll('[data-order-status]').forEach((element) => {
        const status = element.dataset.orderStatus;
        const key = getStatusTranslationKey(status);

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });

    document.querySelectorAll('[data-order-status-option]').forEach((element) => {
        const status = element.dataset.orderStatusOption;
        const key = getStatusTranslationKey(status);

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });
};


// ========================================
// PAYMENT METHOD TRANSLATION
// ========================================

const translatePaymentMethods = (dictionary) => {
    document.querySelectorAll('[data-payment-method]').forEach((element) => {
        const method = element.dataset.paymentMethod;

        const methods = {
            Cash: 'cashOnDelivery',
            Card: 'creditDebitCard',
            Wallet: 'mobileWallet'
        };

        const key = methods[method];

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });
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
            // Keep the NEW / DROP text on two lines.
            if (key === 'newDrop') {
                element.innerHTML = dictionary[key];
            } else {
                updateTranslatedText(element, dictionary[key]);
            }
        }
    });

    // Dynamic add/edit product heading
    document.querySelectorAll('[data-i18n="productAction"]').forEach((element) => {
        const isNew = element.dataset.isNew === 'True' ||
            element.dataset.isNew === 'true';

        element.textContent = isNew
            ? dictionary.addProductAction
            : dictionary.editProductAction;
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

    translateOrderStatuses(dictionary);
    translatePaymentMethods(dictionary);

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

// ========================================
// NOVASTORE - LANGUAGE & THEME SETTINGS
// ========================================

const translations = {
    en: {
        // General
        home: "Home",
        shop: "Shop",
        admin: "Admin",
        orders: "Orders",
        login: "Login",
        register: "Register",
        logout: "Log out",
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
        save: "Save",
        cancel: "Cancel",
        name: "Name",
        description: "Description",
        category: "Category",
        price: "Price",
        stock: "Stock",
        rating: "Rating",
        products: "Products",
        customer: "Customer",
        total: "Total",
        status: "Status",
        date: "Date",
        details: "details.",
        quantity: "Quantity",
        quantityShort: "Qty:",
        items: "item(s)",
        free: "FREE",

        // Home page
        heroEyebrow: "THE NEW STANDARD IN EVERYDAY",
        heroHeadingFirst: "Good design.",
        heroHeadingSecond: "Great living.",
        heroDescription: "Thoughtfully selected pieces that make every day feel a little more extraordinary. Find what speaks to you.",
        exploreCollectionHome: "Explore collection",
        discoverFavorites: "Discover favorites",
        happyShoppers: "Loved by 2,000+ happy shoppers",
        designedToInspire: "Designed to inspire",
        everydayArt: "The art of everyday living",
        newDrop: "NEW<br>DROP",
        curatedCollection: "01 / CURATED COLLECTION",
        scrollToExplore: "SCROLL TO EXPLORE ↓",
        thoughtfullyCurated: "Thoughtfully curated",
        onlyThingsWeLove: "Only the things we truly love",
        freeShippingBenefit: "Free shipping over $200",
        deliveredDoorstep: "Delivered to your doorstep",
        madeForLifestyle: "Made for your lifestyle",
        qualityYouCanCount: "Quality you can count on",
        handpickedForYou: "✳ HANDPICKED FOR YOU",
        crowdFavoritesFirst: "The crowd",
        crowdFavoritesSecond: "favorites.",
        crowdFavoritesDescription: "Meet the pieces everyone keeps coming back for.",
        shopAllProductsHome: "Shop all products",
        novaEdit: "THE NOVA EDIT / 2026",
        lessOrdinary: "Less ordinary.",
        moreYou: "More you.",
        editorialDescription: "Discover a collection of expressive essentials. Made to be worn, loved, and lived in — on your terms.",
        exploreFashion: "Explore fashion",
        theEdit: "N° 01 — THE EDIT",
        discoverSomethingNew: "DISCOVER SOMETHING NEW",
        freshFindsFirst: "Fresh",
        freshFindsSecond: "finds.",
        freshFindsDescription: "A little inspiration for your next favorite thing.",
        viewCollection: "View the collection",
        littleNote: "✳ A LITTLE NOTE FROM US",
        goodThingsComingFirst: "Good things are",
        coming: "coming.",
        newsletterDescription: "New drops, fresh inspiration, and a little something special.",
        sayHello: "Say hello",

        // Product cards and details
        addFavorite: "Add to favorites",
        removeFavorite: "Remove from favorites",
        addToBag: "Add to bag",
        inStock: "● In stock — ready to ship",
        outOfStock: "● Out of stock",
        noReviews: "No reviews yet",
        noReviewsYet: "No reviews yet",
        noReviewsFirst: "No reviews yet. Be the first to review this product.",
        writeReview: "Write a review",
        readReviews: "Read reviews",
        submitReview: "Submit review",
        customerVoices: "CUSTOMER VOICES",
        reviews: "Reviews",
        reviewCount: "Reviews",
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
        saveProduct: "Save product",
        editProduct: "Edit product",
        backToDashboard: "Back to dashboard",

        // Shop
        shopBreadcrumb: "Shop",
        shopHeading: "Find your next favorite.",
        shopDescription: "Explore thoughtful essentials made for everyday living.",
        categories: "Categories",
        filterNote: "Find exactly what you're looking for.",
        freeShippingNote: "Free shipping on orders over $200.",
        searchCollection: "Search the collection...",
        sortProducts: "Sort products",
        featured: "Featured",
        priceLowHigh: "Price: Low to High",
        priceHighLow: "Price: High to Low",
        nameAZ: "Name: A to Z",
        under200: "Under $200",
        over200: "$200 and above",
        searchButton: "Search",
        noProductsFound: "No products found",
        tryAnotherSearch: "Try another search or adjust your filters.",
        browseAll: "Browse all products",

        // Cart
        yourSelection: "YOUR SELECTION",
        shoppingBagHeading: "Your shopping bag.",
        shoppingBagDescription: "Everything you've picked, all in one place.",
        emptyBag: "Your bag is empty.",
        emptyBagDescription: "Looks like you haven't added anything yet.",
        exploreCollection: "Explore the collection",
        yourItems: "Your items",
        remove: "Remove",
        continueShopping: "Continue shopping",
        orderSummary: "Order summary",
        subtotal: "Subtotal",
        shipping: "Shipping",
        proceedCheckout: "Proceed to checkout",
        checkoutPaymentNote: "Payment details will be collected at checkout.",
        updating: "Updating…",
        cartUpdated: "Cart updated.",
        savingQuantity: "Saving your latest quantity…",
        freeShippingUnlocked: "✓ You've unlocked free shipping!",
        addMoreForShipping: "Add {amount} more for free shipping.",
        invalidQuantity: "Enter a quantity from {min} to {max}.",
        updateError: "Could not update this quantity. Please try again.",

        // Checkout
        almostThere: "ALMOST THERE",
        checkoutHeading: "Complete your order.",
        checkoutDescription: "Add your delivery details and choose a payment method.",
        shippingInformation: "Shipping information",
        fullName: "Full name",
        yourFullName: "Your full name",
        emailAddress: "Email address",
        phoneNumber: "Phone number",
        phonePlaceholder: "Your phone number",
        city: "City",
        yourCity: "Your city",
        deliveryAddress: "Delivery address",
        addressPlaceholder: "Your full delivery address",
        orderNotes: "Order notes",
        orderNotesPlaceholder: "Any additional information? (Optional)",
        paymentMethod: "Payment method",
        choosePaymentMethod: "Choose a payment method",
        cashOnDelivery: "Cash on delivery",
        creditDebitCard: "Credit / Debit Card",
        mobileWallet: "Mobile Wallet",
        cardholderName: "Cardholder name",
        cardholderPlaceholder: "Name on card",
        cardNumber: "Card number",
        expiryMonth: "Expiry month",
        expiryYear: "Expiry year",
        walletProvider: "Wallet provider",
        chooseWallet: "Choose your wallet",
        walletPhone: "Wallet phone number",
        onlinePaymentsNotice: "Online payment information is collected for this coursework checkout experience.",
        paymentDisclaimer: "No real online payment is processed.",
        placeOrder: "Place order",
        yourOrder: "Your order",
        paymentDisclaimerShort: "No real payment is processed.",

        // Success
        thankYouNOVA: "THANK YOU FOR SHOPPING NOVA",
        orderSuccessHeading: "It's officially",
        yours: "yours.",
        orderSuccessDescription: "Your order has been placed successfully. No real shipment is arranged and no online payment is processed.",
        orderReference: "ORDER REFERENCE",
        orderTotal: "Order total",
        keepExploring: "Keep exploring",

        // Profile
        yourNovaAccount: "YOUR NOVA ACCOUNT",
        my: "My",
        profile: "profile.",
        profileIntro: "Keep your contact details up to date.",
        saveChanges: "Save changes",
        viewMyOrders: "View my orders",

        // Orders
        ordersIntro: "A little history of the things you picked.",
        noOrdersYet: "No orders yet",
        noOrdersDescription: "When you place an order, it will show up here.",
        exploreShop: "Explore the shop",
        backToProfile: "Back to profile",

        // Login
        goodToSeeYouAgain: "GOOD TO SEE YOU AGAIN",
        welcome: "Welcome",
        back: "back.",
        loginIntro: "Log in to view your profile and order history.",
        usernameOrEmail: "Username or email",
        yourUsernameOrEmail: "Your username or email",
        password: "Password",
        yourPassword: "Your password",
        accountType: "Account type",
        normalUser: "Normal user",
        keepSignedIn: "Keep me signed in for this session",
        newToNova: "New to NOVA?",
        createAccount: "Create an account",

        // Register
        welcomeToNova: "WELCOME TO NOVA",
        createYour: "Create your",
        account: "account.",
        registerIntro: "Save your details and keep track of your orders in one place.",
        username: "Username",
        chooseUsername: "Choose a username",
        yourPhoneNumber: "Your phone number",
        passwordPlaceholder: "At least 8 characters",
        passwordRequirements: "Use 8 or more characters, including a number, uppercase and lowercase letters, and a special character.",
        confirmPassword: "Confirm password",
        repeatPassword: "Repeat your password",
        alreadyHaveAccount: "Already have an account?",

        // Admin dashboard
        storeManagement: "STORE MANAGEMENT",
        dashboard: "dashboard.",
        addProduct: "+ Add product",
        manageCategories: "Manage categories",
        revenue: "REVENUE",
        product: "Product",
        actions: "Actions",
        view: "View",
        edit: "Edit",
        delete: "Delete",
        recentOrders: "Recent orders",
        order: "Order",
        productAction: "Add a",
        addProductAction: "Add a",
        editProductAction: "Edit",

        // Admin product form
        chooseCategory: "Choose a category",
        priceWithCurrency: "Price ($)",
        oldPrice: "Old price ($)",
        imageUrl: "Image URL",
        imageUrlPlaceholder: "https://...",
        badge: "Badge",
        featuredProduct: "Featured product",
        productDescription: "Description",

        // Admin categories
        manage: "Manage",
        addCategory: "Add category",
        update: "Update",
        renameUpdatesProducts: "Renaming this category also updates associated products.",

        // Status values
        newStatus: "New",
        processingStatus: "Processing",
        shippedStatus: "Shipped",
        deliveredStatus: "Delivered",
        cancelledStatus: "Cancelled",

        // Theme
        switchToLight: "Switch to light mode",
        switchToDark: "Switch to dark mode",

        // Password visibility
        showPassword: "Show password",
        hidePassword: "Hide password",
        showConfirmPassword: "Show confirm password",
        hideConfirmPassword: "Hide confirm password"
    },

    ar: {
        // General
        home: "الرئيسية",
        shop: "المتجر",
        admin: "الإدارة",
        orders: "الطلبات",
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
        save: "حفظ",
        cancel: "إلغاء",
        name: "الاسم",
        description: "الوصف",
        category: "القسم",
        price: "السعر",
        stock: "المخزون",
        rating: "التقييم",
        products: "المنتجات",
        customer: "العميل",
        total: "الإجمالي",
        status: "الحالة",
        date: "التاريخ",
        details: "التفاصيل.",
        quantity: "الكمية",
        quantityShort: "الكمية:",
        items: "منتج",
        free: "مجاني",

        // Home page
        heroEyebrow: "المعيار الجديد للحياة اليومية",
        heroHeadingFirst: "تصميم جميل.",
        heroHeadingSecond: "حياة أجمل.",
        heroDescription: "قطع مختارة بعناية تجعل كل يوم أكثر تميزًا. اكتشف ما يناسب ذوقك.",
        exploreCollectionHome: "اكتشف المجموعة",
        discoverFavorites: "اكتشف المنتجات المفضلة",
        happyShoppers: "محبوب من أكثر من 2,000 متسوق سعيد",
        designedToInspire: "تصميم يلهمك",
        everydayArt: "فن الاستمتاع بالحياة اليومية",
        newDrop: "جديد<br>وصل",
        curatedCollection: "01 / مجموعة مختارة بعناية",
        scrollToExplore: "مرر لاكتشاف المزيد ↓",
        thoughtfullyCurated: "اختيارات منتقاة بعناية",
        onlyThingsWeLove: "فقط المنتجات التي نحبها حقًا",
        freeShippingBenefit: "شحن مجاني للطلبات فوق 200 دولار",
        deliveredDoorstep: "يصل إلى باب منزلك",
        madeForLifestyle: "مصمم ليناسب أسلوب حياتك",
        qualityYouCanCount: "جودة يمكنك الاعتماد عليها",
        handpickedForYou: "✳ اختيرت بعناية من أجلك",
        crowdFavoritesFirst: "الأكثر",
        crowdFavoritesSecond: "إعجابًا.",
        crowdFavoritesDescription: "اكتشف المنتجات التي يعود الجميع لشرائها مرة بعد مرة.",
        shopAllProductsHome: "تسوق كل المنتجات",
        novaEdit: "اختيارات NOVA / 2026",
        lessOrdinary: "أقل اعتيادية.",
        moreYou: "أكثر تعبيرًا عنك.",
        editorialDescription: "اكتشف مجموعة من القطع المميزة التي صُممت لترتديها وتحبها وتعيش بها، بأسلوبك الخاص.",
        exploreFashion: "اكتشف الأزياء",
        theEdit: "رقم 01 — المجموعة المختارة",
        discoverSomethingNew: "اكتشف شيئًا جديدًا",
        freshFindsFirst: "اكتشافات",
        freshFindsSecond: "جديدة.",
        freshFindsDescription: "قليل من الإلهام لتجد منتجك المفضل القادم.",
        viewCollection: "شاهد المجموعة",
        littleNote: "✳ رسالة صغيرة منّا",
        goodThingsComingFirst: "أشياء جميلة",
        coming: "في الطريق.",
        newsletterDescription: "منتجات جديدة، وإلهام متجدد، ولمسات مميزة من أجلك.",
        sayHello: "تواصل معنا",

        // Product cards and details
        addFavorite: "أضف إلى المفضلة",
        removeFavorite: "إزالة من المفضلة",
        addToBag: "أضف إلى السلة",
        inStock: "● متوفر وجاهز للشحن",
        outOfStock: "● غير متوفر",
        noReviews: "لا توجد مراجعات حتى الآن",
        noReviewsYet: "لا توجد مراجعات حتى الآن",
        noReviewsFirst: "لا توجد مراجعات حتى الآن. كن أول من يراجع هذا المنتج.",
        writeReview: "اكتب مراجعة",
        readReviews: "اقرأ المراجعات",
        submitReview: "إرسال المراجعة",
        customerVoices: "آراء العملاء",
        reviews: "المراجعات",
        reviewCount: "مراجعات",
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
        saveProduct: "حفظ المنتج",
        editProduct: "تعديل المنتج",
        backToDashboard: "العودة إلى لوحة التحكم",

        // Shop
        shopBreadcrumb: "المتجر",
        shopHeading: "اعثر على منتجك المفضل القادم.",
        shopDescription: "اكتشف منتجات مختارة بعناية لتناسب حياتك اليومية.",
        categories: "الأقسام",
        filterNote: "اعثر على ما تبحث عنه بسهولة.",
        freeShippingNote: "شحن مجاني للطلبات التي تزيد عن 200 دولار.",
        searchCollection: "ابحث في المنتجات...",
        sortProducts: "ترتيب المنتجات",
        featured: "مميز",
        priceLowHigh: "السعر: من الأقل للأعلى",
        priceHighLow: "السعر: من الأعلى للأقل",
        nameAZ: "الاسم: من أ إلى ي",
        under200: "أقل من 200 دولار",
        over200: "200 دولار فأكثر",
        searchButton: "بحث",
        noProductsFound: "لم يتم العثور على منتجات",
        tryAnotherSearch: "جرّب بحثًا آخر أو غيّر خيارات التصفية.",
        browseAll: "عرض كل المنتجات",

        // Cart
        yourSelection: "اختياراتك",
        shoppingBagHeading: "سلة التسوق الخاصة بك.",
        shoppingBagDescription: "كل المنتجات التي اخترتها في مكان واحد.",
        emptyBag: "سلتك فارغة.",
        emptyBagDescription: "يبدو أنك لم تضف أي منتجات بعد.",
        exploreCollection: "استكشف المنتجات",
        yourItems: "منتجاتك",
        remove: "إزالة",
        continueShopping: "متابعة التسوق",
        orderSummary: "ملخص الطلب",
        subtotal: "المجموع الفرعي",
        shipping: "الشحن",
        proceedCheckout: "إتمام الشراء",
        checkoutPaymentNote: "سيتم إدخال تفاصيل الدفع في صفحة إتمام الطلب.",
        updating: "جارٍ التحديث…",
        cartUpdated: "تم تحديث السلة.",
        savingQuantity: "جارٍ حفظ الكمية الجديدة…",
        freeShippingUnlocked: "✓ لقد حصلت على الشحن المجاني!",
        addMoreForShipping: "أضف منتجات بقيمة {amount} للحصول على الشحن المجاني.",
        invalidQuantity: "أدخل كمية من {min} إلى {max}.",
        updateError: "تعذر تحديث الكمية. حاول مرة أخرى.",

        // Checkout
        almostThere: "أوشكت على الانتهاء",
        checkoutHeading: "أكمل طلبك.",
        checkoutDescription: "أدخل بيانات التوصيل واختر طريقة الدفع.",
        shippingInformation: "بيانات التوصيل",
        fullName: "الاسم بالكامل",
        yourFullName: "اكتب اسمك بالكامل",
        emailAddress: "البريد الإلكتروني",
        phoneNumber: "رقم الهاتف",
        phonePlaceholder: "اكتب رقم هاتفك",
        city: "المدينة",
        yourCity: "اكتب مدينتك",
        deliveryAddress: "عنوان التوصيل",
        addressPlaceholder: "اكتب عنوان التوصيل بالكامل",
        orderNotes: "ملاحظات الطلب",
        orderNotesPlaceholder: "هل لديك أي معلومات إضافية؟ (اختياري)",
        paymentMethod: "طريقة الدفع",
        choosePaymentMethod: "اختر طريقة الدفع",
        cashOnDelivery: "الدفع عند الاستلام",
        creditDebitCard: "بطاقة ائتمان أو خصم",
        mobileWallet: "محفظة إلكترونية",
        cardholderName: "اسم صاحب البطاقة",
        cardholderPlaceholder: "الاسم المكتوب على البطاقة",
        cardNumber: "رقم البطاقة",
        expiryMonth: "شهر الانتهاء",
        expiryYear: "سنة الانتهاء",
        walletProvider: "مقدم خدمة المحفظة",
        chooseWallet: "اختر محفظتك",
        walletPhone: "رقم هاتف المحفظة",
        onlinePaymentsNotice: "يتم جمع بيانات الدفع ضمن تجربة إتمام الشراء الخاصة بالمشروع الدراسي.",
        paymentDisclaimer: "لا تتم معالجة أي مدفوعات إلكترونية حقيقية.",
        placeOrder: "تأكيد الطلب",
        yourOrder: "طلبك",
        paymentDisclaimerShort: "لا تتم معالجة أي مدفوعات حقيقية.",

        // Success
        thankYouNOVA: "شكرًا لتسوقك من NOVA",
        orderSuccessHeading: "أصبح الآن",
        yours: "ملكك.",
        orderSuccessDescription: "تم تسجيل طلبك بنجاح. لا يتم ترتيب شحنة حقيقية ولا تتم معالجة أي مدفوعات إلكترونية.",
        orderReference: "رقم الطلب",
        orderTotal: "إجمالي الطلب",
        keepExploring: "واصل الاستكشاف",

        // Profile
        yourNovaAccount: "حسابك في NOVA",
        my: "ملفي",
        profile: "الشخصي.",
        profileIntro: "حافظ على تحديث بيانات التواصل الخاصة بك.",
        saveChanges: "حفظ التغييرات",
        viewMyOrders: "عرض طلباتي",

        // Orders
        ordersIntro: "سجل بسيط بالمنتجات التي اخترتها.",
        noOrdersYet: "لا توجد طلبات حتى الآن",
        noOrdersDescription: "عندما تقوم بإنشاء طلب، سيظهر هنا.",
        exploreShop: "استكشف المتجر",
        backToProfile: "العودة إلى الملف الشخصي",

        // Login
        goodToSeeYouAgain: "سعداء برؤيتك مجددًا",
        welcome: "مرحبًا",
        back: "بعودتك.",
        loginIntro: "سجّل الدخول لعرض ملفك الشخصي وسجل طلباتك.",
        usernameOrEmail: "اسم المستخدم أو البريد الإلكتروني",
        yourUsernameOrEmail: "اكتب اسم المستخدم أو البريد الإلكتروني",
        password: "كلمة المرور",
        yourPassword: "اكتب كلمة المرور",
        accountType: "نوع الحساب",
        normalUser: "مستخدم عادي",
        keepSignedIn: "الاحتفاظ بتسجيل الدخول لهذه الجلسة",
        newToNova: "جديد في NOVA؟",
        createAccount: "أنشئ حسابًا",

        // Register
        welcomeToNova: "مرحبًا بك في NOVA",
        createYour: "أنشئ",
        account: "حسابك.",
        registerIntro: "احفظ بياناتك وتابع طلباتك من مكان واحد.",
        username: "اسم المستخدم",
        chooseUsername: "اختر اسم مستخدم",
        yourPhoneNumber: "اكتب رقم هاتفك",
        passwordPlaceholder: "8 أحرف على الأقل",
        passwordRequirements: "استخدم 8 أحرف أو أكثر، مع رقم وحروف كبيرة وصغيرة ورمز خاص.",
        confirmPassword: "تأكيد كلمة المرور",
        repeatPassword: "أعد كتابة كلمة المرور",
        alreadyHaveAccount: "لديك حساب بالفعل؟",

        // Admin dashboard
        storeManagement: "إدارة المتجر",
        dashboard: "لوحة التحكم.",
        addProduct: "+ إضافة منتج",
        manageCategories: "إدارة الأقسام",
        revenue: "الإيرادات",
        product: "المنتج",
        actions: "الإجراءات",
        view: "عرض",
        edit: "تعديل",
        delete: "حذف",
        recentOrders: "أحدث الطلبات",
        order: "الطلب",
        productAction: "إضافة",
        addProductAction: "إضافة",
        editProductAction: "تعديل",

        // Admin product form
        chooseCategory: "اختر قسمًا",
        priceWithCurrency: "السعر ($)",
        oldPrice: "السعر القديم ($)",
        imageUrl: "رابط الصورة",
        imageUrlPlaceholder: "https://...",
        badge: "شارة المنتج",
        featuredProduct: "منتج مميز",
        productDescription: "الوصف",

        // Admin categories
        manage: "إدارة",
        addCategory: "إضافة قسم",
        update: "تحديث",
        renameUpdatesProducts: "تغيير اسم القسم يحدّث الأقسام المرتبطة بالمنتجات أيضًا.",

        // Status values
        newStatus: "جديد",
        processingStatus: "قيد التجهيز",
        shippedStatus: "تم الشحن",
        deliveredStatus: "تم التوصيل",
        cancelledStatus: "ملغي",

        // Theme
        switchToLight: "التبديل إلى الوضع الفاتح",
        switchToDark: "التبديل إلى الوضع الداكن",

        // Password visibility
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
// ORDER STATUS TRANSLATION
// ========================================

const getStatusTranslationKey = (status) => {
    const keys = {
        New: 'newStatus',
        Processing: 'processingStatus',
        Shipped: 'shippedStatus',
        Delivered: 'deliveredStatus',
        Cancelled: 'cancelledStatus'
    };

    return keys[status] ?? null;
};

const translateOrderStatuses = (dictionary) => {
    document.querySelectorAll('[data-order-status]').forEach((element) => {
        const status = element.dataset.orderStatus;
        const key = getStatusTranslationKey(status);

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });

    document.querySelectorAll('[data-order-status-option]').forEach((element) => {
        const status = element.dataset.orderStatusOption;
        const key = getStatusTranslationKey(status);

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });
};


// ========================================
// PAYMENT METHOD TRANSLATION
// ========================================

const translatePaymentMethods = (dictionary) => {
    document.querySelectorAll('[data-payment-method]').forEach((element) => {
        const method = element.dataset.paymentMethod;

        const methods = {
            Cash: 'cashOnDelivery',
            Card: 'creditDebitCard',
            Wallet: 'mobileWallet'
        };

        const key = methods[method];

        if (key && dictionary[key]) {
            element.textContent = dictionary[key];
        }
    });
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
            // Keep the NEW / DROP text on two lines.
            if (key === 'newDrop') {
                element.innerHTML = dictionary[key];
            } else {
                updateTranslatedText(element, dictionary[key]);
            }
        }
    });

    // Dynamic add/edit product heading
    document.querySelectorAll('[data-i18n="productAction"]').forEach((element) => {
        const isNew = element.dataset.isNew === 'True' ||
            element.dataset.isNew === 'true';

        element.textContent = isNew
            ? dictionary.addProductAction
            : dictionary.editProductAction;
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

    translateOrderStatuses(dictionary);
    translatePaymentMethods(dictionary);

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
