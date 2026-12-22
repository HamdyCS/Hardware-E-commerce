/* HardwareEG storefront homepage prototype — synthetic demo data only */
(function () {
  'use strict';

  /* ---------- i18n ---------- */
  const I18N = {
    en: {
      skip: 'Skip to catalogue',
      announce: 'Free delivery over EGP 5,000 · Egypt only · Prices in EGP',
      'lang.switch': 'Switch language to Arabic',
      'nav.categories': 'Categories', 'nav.builds': 'Builds', 'nav.offers': 'Offers', 'nav.b2b': 'B2B', 'nav.support': 'Support',
      'nav.signin': 'Sign in', 'nav.cart': 'Cart', 'nav.account': 'Account', 'nav.signedin': 'Hello, Nour', 'nav.menu': 'Menu', 'nav.menuClose': 'Close menu',
      'search.label': 'Search products', 'search.placeholder': 'Search parts, models, sockets…', 'search.button': 'Search',
      'search.suggestEmpty': 'No parts match your search.', 'search.hint': 'Press Enter to see all results', 'search.viewAll': 'View all results', 'search.suggestLabel': 'Search suggestions',
      'hero.title': 'Computer parts, delivered across Egypt',
      'hero.body': 'Shop graphics cards, processors, RAM, storage and accessories with clear prices in EGP and stock you can trust.',
      'hero.shop': 'Shop all products', 'hero.build': 'Build a PC',
      'hero.note': 'Stock is tracked per warehouse: Available vs Reserved, with Cairo fulfilled first.',
      'hero.priceLabel': 'Synthetic demo offer', 'hero.shipsFrom': 'Ships from {w} first', 'hero.avail': '{n} available', 'hero.res': '{n} reserved',
      'hero.loading': 'Loading featured part…', 'hero.emptyTitle': 'Catalogue is empty',
      'hero.emptyBody': 'There are no products to feature right now. Check back soon or try another category.',
      'hero.errorTitle': 'Featured part unavailable', 'hero.errorBody': "We couldn't load stock and pricing for this part.",
      'cats.title': 'Shop by category', 'cats.note': 'Live availability across 4 warehouses · synthetic demo data',
      'cats.avail': '{n} in stock', 'cats.soldout': 'Sold out', 'cats.more': 'More categories', 'cats.showing': 'Showing {n} of 15 categories',
      'results.title': 'Search results', 'results.titleCategory': 'Category: {c}',
      'results.sub': '{n} matching parts for "{q}"', 'results.subCategory': '{n} parts in {c} · per-warehouse stock shown on each card',
      'results.clear': 'Clear search', 'results.noneTitle': 'No parts match "{q}"',
      'results.noneBody': 'Try a model number, socket, capacity, or browse the categories above.', 'results.browse': 'Browse categories',
      'best.title': 'Best sellers', 'best.sub': 'Ranked by synthetic demo order volume this week.', 'best.all': 'View all products', 'best.rank': 'Rank #{n} best seller',
      'feat.title': 'Featured products', 'feat.sub': 'Hand-picked parts with per-warehouse stock shown up front.',
      'new.title': 'New arrivals', 'new.sub': 'Recently added to the synthetic demo catalogue.', 'new.flag': 'New',
      'offers.title': 'Bundle offers', 'offers.sub': 'Build-ready bundles with the regular price struck through.',
      'offers.listLabel': 'Bundle contents', 'offers.was': 'Was {p}', 'offers.save': 'Save {p}', 'offers.add': 'Add bundle', 'offers.added': 'Bundle added to cart',
      'offers.unavailable': 'Unavailable', 'offers.stockNote': 'Bundle stock: {n} complete sets · ships from {w}', 'offers.stockOut': 'Out of stock in this bundle',
      'builds.title': 'Gaming builds', 'builds.sub': 'Predefined configurations shown as bills of materials with combined totals.',
      'builds.bom': 'Bill of materials', 'builds.tableLabel': 'Build parts and prices', 'builds.colPart': 'Part', 'builds.colStock': 'Warehouse stock', 'builds.colPrice': 'Price',
      'builds.total': 'Build total', 'builds.add': 'Add build to cart', 'builds.added': 'Build added to cart', 'builds.avail': '{w} · {n} available',
      'builds.out': 'Out of stock', 'builds.note': 'Predefined configuration. Stock counts show the limiting warehouse for each part.',
      'builds.complete': '{n} complete builds available · {w} first', 'builds.unavailable': 'Not enough stock for a complete build',
      'brands.title': 'Shop by brand', 'brands.sub': 'Part counts in the synthetic demo catalogue.', 'brands.parts': '{n} parts',
      'recent.title': 'Recently viewed', 'recent.sub': 'Parts you open in this demo appear here.', 'recent.clear': 'Clear',
      'recent.empty': 'Nothing viewed yet. Open any part to see it here.',
      'footer.about': 'Egypt-focused computer hardware and accessories storefront. Bilingual, EGP-priced, with per-warehouse stock.',
      'footer.egypt': 'Egypt only · EGP', 'footer.ship': 'Simulated Bosta shipping', 'footer.shop': 'Shop', 'footer.account': 'Account',
      'footer.installments': 'Installments for approved business accounts only', 'footer.help': 'Help',
      'footer.hours': 'Sun–Thu · 10:00–18:00 Cairo time', 'footer.returns': 'Defect returns within 15 days, reviewed by support',
      'footer.demo': 'Synthetic demo data for prototype review. Product names, prices, stock counts and offers are illustrative, not real offers.',
      'footer.langLabel': 'English / العربية', 'footer.prototype': '© 2026 HardwareEG · Prototype v1',
      'cart.title': 'Your cart', 'cart.emptyTitle': 'Your cart is empty', 'cart.emptyBody': 'Browse the catalogue and add parts or bundles to your cart.',
      'cart.emptyCta': 'Browse products', 'cart.each': '{p} each', 'cart.remove': 'Remove {name}', 'cart.qtyDec': 'Decrease quantity', 'cart.qtyInc': 'Increase quantity',
      'cart.subtotal': 'Subtotal ({n} items)', 'cart.subtotalOne': 'Subtotal (1 item)', 'cart.shipping': 'Shipping', 'cart.shippingNote': 'Calculated at checkout',
      'cart.total': 'Total', 'cart.guestNote': 'Guests can fill a cart. Sign in is required to complete checkout.',
      'cart.signedNote': "You're signed in. Checkout continues in the full store.",
      'cart.checkout': 'Proceed to checkout', 'cart.signinCheckout': 'Sign in to checkout', 'cart.continue': 'Continue shopping',
      'cart.added': 'Added to cart', 'cart.bundleAdded': 'Bundle added to cart', 'cart.buildAdded': 'Build added to cart', 'cart.removed': 'Removed from cart',
      'cart.maxQty': 'Maximum available quantity reached',
      'cart.checkoutGuestTitle': 'Sign in to check out',
      'cart.checkoutGuestBody': 'Your cart is saved. Sign in to continue to checkout — guests can keep browsing and adding parts.',
      'cart.scopeTitle': 'Checkout is out of scope here',
      'cart.scopeBody': 'This homepage prototype stops at the cart. In the full storefront, checkout collects delivery governorate and payment method (Paymob card, COD, or business installments).',
      'cart.scopeBack': 'Back to cart', 'modal.close': 'Close dialog',
      'auth.kicker': 'Account', 'auth.title': 'Sign in to HardwareEG', 'auth.titleCheckout': 'Sign in to check out', 'auth.titleB2b': 'Sign in for the B2B portal',
      'auth.lead': 'Sign in to check out, track orders and access your account. Guests can browse and use the cart.',
      'auth.reasonCheckout': 'Sign in to finish checkout. Your cart items are saved.', 'auth.reasonB2b': 'Sign in with your business account to continue to the B2B portal.',
      'auth.email': 'Email', 'auth.emailPh': 'name@example.com', 'auth.password': 'Password', 'auth.passwordPh': '••••••••',
      'auth.name': 'Full name (demo)', 'auth.namePh': 'Nour Hassan', 'auth.submit': 'Sign in', 'auth.submitting': 'Signing in…',
      'auth.demoNote': 'Prototype demo: any email and password signs you in as Nour Hassan (individual customer). No real account is created.',
      'auth.error': 'Enter an email address and a password to continue.', 'auth.welcome': 'Signed in as Nour Hassan (demo).', 'auth.cancel': 'Cancel', 'auth.or': 'or', 'cart.countAria': 'Cart, {n} items', 'cart.countAriaOne': 'Cart, 1 item', 'cart.close': 'Close cart', 'nav.primary': 'Primary', 'home.aria': 'HardwareEG home',
      'auth.create': 'Create account', 'auth.createNote': 'Account creation is out of scope for this homepage prototype.',
      'account.kicker': 'Account', 'account.title': 'Nour Hassan', 'account.individual': 'Individual customer',
      'account.business': 'Approved business customer · Hadeer Trading Co. (demo)', 'account.email': 'nour.hassan@example.com',
      'account.note': 'Account pages and order history are out of scope in this homepage prototype.',
      'account.b2b': 'Open B2B portal', 'account.signout': 'Sign out', 'account.signedout': 'Signed out.', 'account.orders': 'My orders', 'account.ordersNote': 'Order history is out of scope in this prototype.',
      'b2b.kicker': 'B2B portal', 'guestTitle': 'Business accounts need approval',
      'guestBody': 'The B2B portal is for approved business customers only. Sign in or apply with a business account to unlock RFQs, quotations and three-month installments.',
      'gateTitle': "Your account isn't approved for B2B",
      'gateBody': "B2B pricing, RFQs, quotations and three-month installments require an approved business account. Individual accounts can't use installments.",
      'gateStepsTitle': 'How approval works', 'gateStep1': 'Create a business account and verify the business email.',
      'gateStep2': 'Submit commercial registry and tax card for Admin review.', 'gateStep3': 'Once approved, B2B purchasing and 3 monthly installment payments unlock.',
      'gateDemo': 'Demo: switch to approved business account', 'gateStatus': 'Application status: not submitted (demo)',
      'approvedTitle': 'B2B portal unlocked',
      'approvedBody': 'Approved business account — Hadeer Trading Co. (demo). You can request quotations and use three equal monthly installments (one third of the total each month) on eligible business orders.',
      'approvedOutOfScope': 'The full B2B portal (RFQs, quotations, installment schedule) is out of scope for this homepage prototype.',
      'signinCta': 'Sign in', 'applyCta': 'Apply for a business account', 'close': 'Close', 'approvedBadge': 'Approved business · demo',
      'support.kicker': 'Customer support', 'support.title': 'How can we help?',
      'support.body': 'Customer support is out of scope in this homepage prototype. In the full platform, support handles order questions and reviews manufacturing-defect return requests.',
      'support.hours': 'Support hours: Sun–Thu, 10:00–18:00 Cairo time (demo).',
      'support.returns': 'Manufacturing-defect returns can be requested within 15 days of delivery with evidence images. Requests are reviewed by support and are never auto-approved.',
      'support.close': 'Close', 'support.orders': 'Order help', 'support.returnsBtn': 'Returns policy',
      'state.error.title': "We couldn't load the catalogue", 'state.error.body': 'Check your connection and try again. Your cart is safe.', 'state.retry': 'Try again',
      'state.loadingLabel': 'Loading catalogue…', 'state.emptyTitle': 'No parts to show yet',
      'state.emptyBody': 'The synthetic demo catalogue is empty in this state. Switch back to Loaded to browse parts.',
      'state.errorBlockTitle': "Couldn't load this section", 'state.errorBlockBody': 'Try again to reload prices and warehouse stock.',
      'state.emptyBlockTitle': 'No parts here right now', 'state.emptyBlockBody': 'This section is empty in the demo empty state.',
      'state.emptyCat': 'No stock', 'state.errorToast': 'Still offline in this demo. Press Try again to reload.',
      'proto.label': 'Prototype states', 'proto.page': 'Page', 'proto.account': 'Account', 'proto.lang': 'Lang', 'proto.theme': 'Theme',
      'theme.dark': 'Dark', 'theme.light': 'Light',
      'theme.toDark': 'Switch to dark mode', 'theme.toLight': 'Switch to light mode', 'menu.theme': 'Appearance',
      'proto.note': 'Synthetic demo data · use states to preview loading, empty, error, signed-in and B2B gate.',
      'wh.cairo': 'Cairo', 'wh.obour': 'Obour', 'wh.alex': 'Alexandria', 'wh.assiut': 'Assiut',
      'stock.available': '{n} available', 'stock.reserved': '{n} reserved', 'stock.soldOut': 'Sold out', 'stock.low': 'Only {n} left',
      'stock.shipsFrom': 'Ships from {w}', 'stock.cairoFirst': 'Cairo first', 'stock.warehouseTitle': 'Per-warehouse stock',
      'stock.whHead': 'Warehouse', 'stock.totalAvail': 'Total available', 'stock.totalRes': 'Reserved',
      'stock.fulfilling': 'Fulfilling', 'stock.noStock': 'No stock at this warehouse',
      'stock.reservedNote': 'Reserved units are held for existing orders and are not available to new orders.', 'stock.demo': 'Synthetic demo stock — not a real offer.',
      'chips.available': 'available', 'chips.reserved': 'reserved',
      'product.add': 'Add', 'product.soldout': 'Sold out', 'product.view': 'View part', 'product.addToCart': 'Add to cart',
      'product.addAria': 'Add {name} to cart', 'product.viewAria': 'View {name}', 'product.synthetic': 'Synthetic demo product',
      'product.sku': 'SKU', 'product.brand': 'Brand', 'product.cat': 'Category', 'product.ships': 'Fulfilment', 'product.shipsValue': 'Cairo first, then nearest warehouse with stock',
      'product.qtyResHint': 'Available = units free to buy. Reserved = units held for existing orders.',
      'product.demoNote': 'Synthetic demo data. Prices and warehouse counts are illustrative and not a real offer.',
      'offer.kicker': 'Bundle offer', 'build.kicker': 'Gaming build'
    },
    ar: {
      skip: 'تخطَّ إلى الكتالوج',
      announce: 'توصيل مجاني للطلبات فوق 5,000 جنيه · مصر فقط · الأسعار بالجنيه المصري',
      'lang.switch': 'التبديل إلى الإنجليزية',
      'nav.categories': 'الأقسام', 'nav.builds': 'التجميعات', 'nav.offers': 'العروض', 'nav.b2b': 'قطاع الأعمال', 'nav.support': 'الدعم',
      'nav.signin': 'تسجيل الدخول', 'nav.cart': 'السلة', 'nav.account': 'الحساب', 'nav.signedin': 'أهلًا، نور', 'nav.menu': 'القائمة', 'nav.menuClose': 'إغلاق القائمة',
      'search.label': 'ابحث عن المنتجات', 'search.placeholder': 'ابحث بالقطعة أو الموديل أو السوكِت…', 'search.button': 'بحث',
      'search.suggestEmpty': 'مفيش قطع مطابقة لبحثك.', 'search.hint': 'اضغط Enter لعرض كل النتائج', 'search.viewAll': 'عرض كل النتائج', 'search.suggestLabel': 'اقتراحات البحث',
      'hero.title': 'قطع الكمبيوتر، توصلك في كل مصر',
      'hero.body': 'تسوّق كروت الشاشة، المعالجات، الرامات، التخزين والإكسسوارات بأسعار واضحة بالجنيه المصري ومخزون تقدر تثق فيه.',
      'hero.shop': 'تسوّق كل المنتجات', 'hero.build': 'جمّع جهازك',
      'hero.note': 'المخزون متسجل لكل مخزن على حدة: متاح مقابل محجوز، والتوريد بيبدأ من القاهرة الأول.',
      'hero.priceLabel': 'عرض تجريبي اصطناعي', 'hero.shipsFrom': 'الشحن يبدأ من {w} أولًا', 'hero.avail': 'متاح {n}', 'hero.res': 'محجوز {n}',
      'hero.loading': 'جاري تحميل المنتج المميز…', 'hero.emptyTitle': 'الكتالوج فاضي',
      'hero.emptyBody': 'مفيش منتجات نعرضها دلوقتي. ارجع قريب أو جرّب قسم تاني.',
      'hero.errorTitle': 'المنتج المميز مش متاح', 'hero.errorBody': 'معرفناش نحمّل المخزون والسعر للمنتج ده.',
      'cats.title': 'تسوّق حسب القسم', 'cats.note': 'توفر مباشر من 4 مخازن · بيانات تجريبية اصطناعية',
      'cats.avail': 'متاح {n}', 'cats.soldout': 'نفد المخزون', 'cats.more': 'أقسام تانية', 'cats.showing': 'عرض {n} من 15 قسم',
      'results.title': 'نتائج البحث', 'results.titleCategory': 'القسم: {c}',
      'results.sub': '{n} قطعة مطابقة لـ "{q}"', 'results.subCategory': '{n} قطعة في {c} · مخزون كل مخزن ظاهر على الكارت',
      'results.clear': 'مسح البحث', 'results.noneTitle': 'مفيش قطع مطابقة لـ "{q}"',
      'results.noneBody': 'جرّب رقم موديل أو سوكِت أو سعة، أو اتفرج على الأقسام فوق.', 'results.browse': 'اتفرج على الأقسام',
      'best.title': 'الأكثر مبيعًا', 'best.sub': 'الترتيب حسب حجم طلبات تجريبي اصطناعي هذا الأسبوع.', 'best.all': 'كل المنتجات', 'best.rank': 'المركز {n} في الأكثر مبيعًا',
      'feat.title': 'منتجات مميزة', 'feat.sub': 'قطع مختارة ومخزون كل مخزن ظاهر قدامك.',
      'new.title': 'وصل حديثًا', 'new.sub': 'أحدث الإضافات في الكتالوج التجريبي.', 'new.flag': 'جديد',
      'offers.title': 'عروض الباقات', 'offers.sub': 'باقات جاهزة للتجميع والسعر القديم مشطوب.',
      'offers.listLabel': 'محتويات الباقة', 'offers.was': 'كان {p}', 'offers.save': 'وفّر {p}', 'offers.add': 'أضف الباقة', 'offers.added': 'تمت إضافة الباقة للسلة',
      'offers.unavailable': 'غير متاح', 'offers.stockNote': 'مخزون الباقة: {n} طقم كامل · الشحن من {w}', 'offers.stockOut': 'الباقة دي نفد مخزونها',
      'builds.title': 'تجميعات جيمنج', 'builds.sub': 'تكوينات جاهزة في جداول مكونات بمجموع لكل تجميعة.',
      'builds.bom': 'جدول المكونات', 'builds.tableLabel': 'قطع التجميعة وأسعارها', 'builds.colPart': 'القطعة', 'builds.colStock': 'مخزون المخزن', 'builds.colPrice': 'السعر',
      'builds.total': 'إجمالي التجميعة', 'builds.add': 'أضف التجميعة للسلة', 'builds.added': 'تمت إضافة التجميعة للسلة',
      'builds.avail': '{w} · متاح {n}', 'builds.out': 'نفد المخزون',
      'builds.note': 'تكوين جاهز. أرقام المخزون بتوضح المخزن اللي بيحدد الكمية المتاحة لكل قطعة.',
      'builds.complete': '{n} تجميعة كاملة متاحة · التوريد يبدأ من {w}', 'builds.unavailable': 'المخزون مش كافي لتجميعة كاملة',
      'brands.title': 'تسوّق حسب الماركة', 'brands.sub': 'عدد القطع في الكتالوج التجريبي.', 'brands.parts': '{n} قطعة',
      'recent.title': 'شوفتها قريبًا', 'recent.sub': 'القطع اللي تفتحها في الديمو هتظهر هنا.', 'recent.clear': 'مسح',
      'recent.empty': 'لسه مفتحتش أي قطعة. افتح أي قطعة وهتظهر هنا.',
      'footer.about': 'متجر قطع كمبيوتر وإكسسوارات لمصر. ثنائي اللغة، بأسعار الجنيه المصري، ومخزون متسجل لكل مخزن.',
      'footer.egypt': 'مصر فقط · الجنيه المصري', 'footer.ship': 'شحن Bosta محاكى', 'footer.shop': 'تسوّق', 'footer.account': 'الحساب',
      'footer.installments': 'التقسيط لحسابات الأعمال المعتمدة فقط', 'footer.help': 'مساعدة',
      'footer.hours': 'الأحد–الخميس · 10:00–18:00 بتوقيت القاهرة', 'footer.returns': 'استرجاع عيوب الصناعة خلال 15 يوم بمراجعة الدعم',
      'footer.demo': 'بيانات تجريبية اصطناعية لمراجعة البروتوتايب. أسماء المنتجات والأسعار والمخزون والعروض توضيحية ومش عروض حقيقية.',
      'footer.langLabel': 'English / العربية', 'footer.prototype': '© 2026 HardwareEG · نسخة تجريبية 1',
      'cart.title': 'سلة التسوق', 'cart.emptyTitle': 'سلتك فاضية', 'cart.emptyBody': 'اتفرج على الكتالوج وضيف قطع أو باقات للسلة.',
      'cart.emptyCta': 'تسوّق المنتجات', 'cart.each': '{p} للقطعة', 'cart.remove': 'إزالة {name}', 'cart.qtyDec': 'تقليل الكمية', 'cart.qtyInc': 'زيادة الكمية',
      'cart.subtotal': 'المجموع الفرعي ({n} قطعة)', 'cart.subtotalOne': 'المجموع الفرعي (قطعة واحدة)', 'cart.shipping': 'الشحن', 'cart.shippingNote': 'يتحدد عند إتمام الطلب',
      'cart.total': 'الإجمالي', 'cart.guestNote': 'الزائر يقدر يملا سلته. لازم تسجّل الدخول عشان تكمّل الطلب.',
      'cart.signedNote': 'إنت مسجّل الدخول. الطلب بيكمل في المتجر الكامل.',
      'cart.checkout': 'كمّل الطلب', 'cart.signinCheckout': 'سجّل الدخول لإتمام الطلب', 'cart.continue': 'كمّل تسوّق',
      'cart.added': 'تمت الإضافة للسلة', 'cart.bundleAdded': 'تمت إضافة الباقة للسلة', 'cart.buildAdded': 'تمت إضافة التجميعة للسلة', 'cart.removed': 'تمت الإزالة من السلة',
      'cart.maxQty': 'وصلت لأقصى كمية متاحة',
      'cart.checkoutGuestTitle': 'سجّل الدخول لإتمام الطلب',
      'cart.checkoutGuestBody': 'سلتك محفوظة. سجّل الدخول عشان تكمّل الطلب — والزائر يقدر يكمل تصفح ويضيف قطع.',
      'cart.scopeTitle': 'إتمام الطلب خارج نطاق البروتوتايب',
      'cart.scopeBody': 'بروتوتايب الصفحة الرئيسية بيقف عند السلة. في المتجر الكامل، إتمام الطلب بيجمع المحافظة وطريقة الدفع (Paymob بالكارت، الدفع عند الاستلام، أو تقسيط الأعمال).',
      'cart.scopeBack': 'رجوع للسلة', 'modal.close': 'إغلاق النافذة',
      'auth.kicker': 'الحساب', 'auth.title': 'سجّل الدخول إلى HardwareEG', 'auth.titleCheckout': 'سجّل الدخول لإتمام الطلب', 'auth.titleB2b': 'سجّل الدخول لبوابة الأعمال',
      'auth.lead': 'سجّل الدخول لإتمام الطلب ومتابعة الطلبات والوصول لحسابك. الزائر يقدر يتصفح ويستخدم السلة.',
      'auth.reasonCheckout': 'سجّل الدخول عشان تكمّل الطلب. قطع سلتك محفوظة.', 'auth.reasonB2b': 'سجّل الدخول بحساب الأعمال عشان تكمّل لبوابة B2B.',
      'auth.email': 'البريد الإلكتروني', 'auth.emailPh': 'name@example.com', 'auth.password': 'كلمة المرور', 'auth.passwordPh': '••••••••',
      'auth.name': 'الاسم الكامل (تجريبي)', 'auth.namePh': 'نور حسن', 'auth.submit': 'تسجيل الدخول', 'auth.submitting': 'جاري تسجيل الدخول…',
      'auth.demoNote': 'ديمو البروتوتايب: أي بريد وكلمة مرور هيسجلوك دخول باسم نور حسن (عميل فردي). مفيش حساب حقيقي بيتعمل.',
      'auth.error': 'اكتب البريد الإلكتروني وكلمة المرور عشان تكمّل.', 'auth.welcome': 'تم تسجيل الدخول باسم نور حسن (تجريبي).', 'auth.cancel': 'إلغاء', 'auth.or': 'أو', 'cart.countAria': 'السلة، {n} قطعة', 'cart.countAriaOne': 'السلة، قطعة واحدة', 'cart.close': 'إغلاق السلة', 'nav.primary': 'التنقل الرئيسي', 'home.aria': 'الصفحة الرئيسية HardwareEG',
      'auth.create': 'إنشاء حساب', 'auth.createNote': 'إنشاء الحسابات خارج نطاق بروتوتايب الصفحة الرئيسية.',
      'account.kicker': 'الحساب', 'account.title': 'نور حسن', 'account.individual': 'عميل فردي',
      'account.business': 'عميل أعمال معتمد · شركة هدير للتجارة (تجريبي)', 'account.email': 'nour.hassan@example.com',
      'account.note': 'صفحات الحساب وسجل الطلبات خارج نطاق بروتوتايب الصفحة الرئيسية.',
      'account.b2b': 'افتح بوابة الأعمال', 'account.signout': 'تسجيل الخروج', 'account.signedout': 'تم تسجيل الخروج.', 'account.orders': 'طلباتي', 'account.ordersNote': 'سجل الطلبات خارج نطاق البروتوتايب.',
      'b2b.kicker': 'بوابة الأعمال', 'guestTitle': 'حسابات الأعمال محتاجة موافقة',
      'guestBody': 'بوابة B2B مخصصة لعملاء الأعمال المعتمدين فقط. سجّل الدخول أو قدّم بحساب أعمال عشان تفتح طلبات عروض الأسعار والتقسيط على 3 شهور.',
      'gateTitle': 'حسابك مش معتمد لبوابة الأعمال',
      'gateBody': 'أسعار B2B وطلبات عروض الأسعار والتقسيط على 3 شهور محتاجة حساب أعمال معتمد. الحسابات الفردية ملهاش تقسيط.',
      'gateStepsTitle': 'إزاي الموافقة بتتم', 'gateStep1': 'أنشئ حساب أعمال وفعّل البريد الإلكتروني للشركة.',
      'gateStep2': 'قدّم السجل التجاري والبطاقة الضريبية لمراجعة الأدمن.', 'gateStep3': 'بعد الموافقة، الشراء B2B والتقسيط على 3 دفعات شهرية يتفتحوا.',
      'gateDemo': 'ديمو: التبديل لحساب أعمال معتمد', 'gateStatus': 'حالة الطلب: لم يتم التقديم (تجريبي)',
      'approvedTitle': 'بوابة الأعمال مفتوحة',
      'approvedBody': 'حساب أعمال معتمد — شركة هدير للتجارة (تجريبي). تقدر تطلب عروض أسعار وتستخدم تقسيط على 3 دفعات شهرية متساوية (ثلث الإجمالي كل شهر) على طلبات الأعمال المؤهلة.',
      'approvedOutOfScope': 'بوابة B2B الكاملة (طلبات عروض الأسعار، عروض الأسعار، جدول التقسيط) خارج نطاق بروتوتايب الصفحة الرئيسية.',
      'signinCta': 'تسجيل الدخول', 'applyCta': 'قدّم لحساب أعمال', 'close': 'إغلاق', 'approvedBadge': 'أعمال معتمد · تجريبي',
      'support.kicker': 'دعم العملاء', 'support.title': 'نقدر نساعدك إزاي؟',
      'support.body': 'دعم العملاء خارج نطاق بروتوتايب الصفحة الرئيسية. في المنصة الكاملة، الدعم بيتولى أسئلة الطلبات ومراجعة طلبات استرجاع عيوب الصناعة.',
      'support.hours': 'مواعيد الدعم: الأحد–الخميس، 10:00–18:00 بتوقيت القاهرة (تجريبي).',
      'support.returns': 'استرجاع عيوب الصناعة ممكن خلال 15 يوم من الاستلام بصور إثبات. الطلبات بتراجعها خدمة العملاء ومش بتتوافق تلقائيًا.',
      'support.close': 'إغلاق', 'support.orders': 'مساعدة الطلبات', 'support.returnsBtn': 'سياسة الاسترجاع',
      'state.error.title': 'معرفناش نحمّل الكتالوج', 'state.error.body': 'اتأكد من اتصالك وجرّب تاني. سلتك في أمان.', 'state.retry': 'جرّب تاني',
      'state.loadingLabel': 'جاري تحميل الكتالوج…', 'state.emptyTitle': 'مفيش قطع نعرضها دلوقتي',
      'state.emptyBody': 'الكتالوج التجريبي فاضي في الحالة دي. ارجع لحالة Loaded عشان تتصفح القطع.',
      'state.errorBlockTitle': 'معرفناش نحمّل القسم ده', 'state.errorBlockBody': 'جرّب تاني عشان نحمّل الأسعار ومخزون المخازن.',
      'state.emptyBlockTitle': 'مفيش قطع هنا دلوقتي', 'state.emptyBlockBody': 'القسم ده فاضي في حالة الديمو الفاضي.',
      'state.emptyCat': 'نفد المخزون', 'state.errorToast': 'لسه أوفلاين في الديمو. اضغط جرّب تاني عشان نحمّل.',
      'proto.label': 'حالات البروتوتايب', 'proto.page': 'الصفحة', 'proto.account': 'الحساب', 'proto.lang': 'اللغة', 'proto.theme': 'المظهر',
      'theme.dark': 'داكن', 'theme.light': 'فاتح',
      'theme.toDark': 'التبديل إلى الوضع الداكن', 'theme.toLight': 'التبديل إلى الوضع الفاتح', 'menu.theme': 'المظهر',
      'proto.note': 'بيانات تجريبية اصطناعية · استخدم الحالات لمعاينة التحميل، الفراغ، الخطأ، تسجيل الدخول وبوابة الأعمال.',
      'wh.cairo': 'القاهرة', 'wh.obour': 'العبور', 'wh.alex': 'الإسكندرية', 'wh.assiut': 'أسيوط',
      'stock.available': 'متاح {n}', 'stock.reserved': 'محجوز {n}', 'stock.soldOut': 'نفد المخزون', 'stock.low': 'باقي {n} بس',
      'stock.shipsFrom': 'الشحن من {w}', 'stock.cairoFirst': 'القاهرة أولًا', 'stock.warehouseTitle': 'المخزون لكل مخزن',
      'stock.whHead': 'المخزن', 'stock.totalAvail': 'إجمالي المتاح', 'stock.totalRes': 'المحجوز',
      'stock.fulfilling': 'مخزن التوريد', 'stock.noStock': 'مفيش مخزون في المخزن ده',
      'stock.reservedNote': 'الوحدات المحجوزة محتفظ بيها لطلبات قائمة ولسه مش متاحة لطلبات جديدة.', 'stock.demo': 'مخزون تجريبي اصطناعي — مش عرض حقيقي.',
      'chips.available': 'متاح', 'chips.reserved': 'محجوز',
      'product.add': 'أضف', 'product.soldout': 'نفد المخزون', 'product.view': 'اعرض القطعة', 'product.addToCart': 'أضف للسلة',
      'product.addAria': 'أضف {name} للسلة', 'product.viewAria': 'اعرض {name}', 'product.synthetic': 'منتج تجريبي اصطناعي',
      'product.sku': 'كود المنتج', 'product.brand': 'الماركة', 'product.cat': 'القسم', 'product.ships': 'التوريد',
      'product.shipsValue': 'القاهرة أولًا، وبعدها أقرب مخزن فيه مخزون',
      'product.qtyResHint': 'متاح = وحدات متاحة للشراء. محجوز = وحدات محتفظ بيها لطلبات قائمة.',
      'product.demoNote': 'بيانات تجريبية اصطناعية. الأسعار وأرقام المخزون توضيحية ومش عرض حقيقي.',
      'offer.kicker': 'عرض باقة', 'build.kicker': 'تجميعة جيمنج'
    }
  };

  /* ---------- Data (synthetic demo) ---------- */
  const WAREHOUSES = [
    { key: 'cairo', en: 'Cairo', ar: 'القاهرة' },
    { key: 'obour', en: 'Obour', ar: 'العبور' },
    { key: 'alex', en: 'Alexandria', ar: 'الإسكندرية' },
    { key: 'assiut', en: 'Assiut', ar: 'أسيوط' }
  ];

  const CATEGORIES = [
    { key: 'cpu', en: 'CPU', ar: 'المعالجات', art: 'cpu' },
    { key: 'motherboard', en: 'Motherboard', ar: 'اللوحات الأم', art: 'mb' },
    { key: 'ram', en: 'RAM', ar: 'الرامات', art: 'ram' },
    { key: 'storage', en: 'Storage', ar: 'التخزين', art: 'ssd' },
    { key: 'gpu', en: 'GPU', ar: 'كروت الشاشة', art: 'gpu' },
    { key: 'psu', en: 'PSU', ar: 'مزودات الطاقة', art: 'psu' },
    { key: 'monitor', en: 'Monitor', ar: 'الشاشات', art: 'monitor' },
    { key: 'accessories', en: 'Accessories', ar: 'إكسسوارات', art: 'accessory' },
    { key: 'case', en: 'Case', ar: 'الكيسات', art: 'pc' },
    { key: 'cooling', en: 'Cooling', ar: 'التبريد', art: 'cooler' },
    { key: 'keyboard', en: 'Keyboard', ar: 'الكيبوردات', art: 'keyboard' },
    { key: 'mouse', en: 'Mouse', ar: 'الماوسات', art: 'mouse' },
    { key: 'headset', en: 'Headset', ar: 'السماعات', art: 'headset' },
    { key: 'laptops', en: 'Laptops', ar: 'اللابتوبات', art: 'laptop' },
    { key: 'prebuilts', en: 'Prebuilts', ar: 'تجميعات جاهزة', art: 'pc' }
  ];

  function wh(c, o, a, s) {
    return [
      { key: 'cairo', avail: c[0], res: c[1] },
      { key: 'obour', avail: o[0], res: o[1] },
      { key: 'alex', avail: a[0], res: a[1] },
      { key: 'assiut', avail: s[0], res: s[1] }
    ];
  }

  const PRODUCTS = [
    { id: 'gpu-5070', brand: 'ASUS', cat: 'gpu', art: 'gpu', accent: 'slate', price: 39990,
      en: 'ASUS Dual GeForce RTX 5070 OC Edition 12GB GDDR7', ar: 'كارت شاشة ASUS Dual GeForce RTX 5070 OC Edition 12GB GDDR7',
      shortEn: 'ASUS Dual RTX 5070 12GB', shortAr: 'ASUS Dual RTX 5070 12 جيجا',
      specEn: '12 GB GDDR7 · PCIe 5.0 · 2.5-slot · 2 fans · 267 mm', specAr: '12 جيجا GDDR7 · PCIe 5.0 · شقين ونص · مروحتين · 267 مم',
      sku: 'HW-GPU-5070-DUAL', stock: wh([4, 1], [2, 0], [0, 1], [0, 0]) },
    { id: 'cpu-9700x', brand: 'AMD', cat: 'cpu', art: 'cpu', accent: 'slate', price: 18500,
      en: 'AMD Ryzen 7 9700X Processor 8-Core AM5', ar: 'معالج AMD Ryzen 7 9700X ثماني النواة AM5',
      specEn: '8 cores · 16 threads · AM5 · up to 5.5 GHz · 65W', specAr: '8 أنوية · 16 خيط · AM5 · حتى 5.5 جيجاهرتز · 65 واط',
      sku: 'HW-CPU-9700X', stock: wh([7, 2], [4, 1], [3, 0], [5, 0]) },
    { id: 'cooler-titan', brand: 'Corsair', cat: 'cooling', art: 'cooler', accent: 'blue', price: 9450,
      en: 'Corsair iCUE Link Titan 360 RX RGB Liquid Cooler', ar: 'مبرد مائي Corsair iCUE Link Titan 360 RX RGB',
      specEn: '360 mm radiator · 3 × 120 mm fans · RGB pump cap · iCUE Link', specAr: 'رادياتير 360 مم · 3 مراوح 120 مم · غطاء طلمبة RGB · iCUE Link',
      sku: 'HW-CLR-TITAN360', stock: wh([6, 1], [4, 0], [3, 1], [6, 0]) },
    { id: 'ssd-990pro', brand: 'Samsung', cat: 'storage', art: 'ssd', accent: 'slate', price: 8200,
      en: 'Samsung 990 PRO 2TB PCIe 4.0 NVMe M.2 SSD', ar: 'هارد SSD Samsung 990 PRO 2 تيرا PCIe 4.0 NVMe M.2',
      specEn: '2 TB · M.2 2280 · PCIe 4.0 x4 · NVMe 2.0', specAr: '2 تيرا · M.2 2280 · PCIe 4.0 x4 · NVMe 2.0',
      sku: 'HW-SSD-990PRO-2T', stock: wh([4, 2], [2, 1], [3, 0], [4, 0]) },
    { id: 'mb-b650', brand: 'MSI', cat: 'motherboard', art: 'mb', accent: 'slate', price: 12750,
      en: 'MSI MAG B650 Tomahawk WiFi AM5 ATX Motherboard', ar: 'لوحة أم MSI MAG B650 Tomahawk WiFi AM5 ATX',
      specEn: 'AM5 · ATX · DDR5 · Wi-Fi 6E · 2.5G LAN · PCIe 4.0', specAr: 'AM5 · ATX · DDR5 · Wi-Fi 6E · شبكة 2.5G · PCIe 4.0',
      sku: 'HW-MB-B650-TH', stock: wh([3, 1], [2, 0], [2, 0], [3, 0]) },
    { id: 'ram-32', brand: 'Corsair', cat: 'ram', art: 'ram', accent: 'slate', price: 6400,
      en: 'Corsair Vengeance 32GB (2×16GB) DDR5 6000MHz CL30', ar: 'رامات Corsair Vengeance 32 جيجا (2×16) DDR5 6000MHz CL30',
      specEn: '32 GB kit · 2 × 16 GB · DDR5-6000 · CL30 · AMD EXPO', specAr: 'طقم 32 جيجا · 2 × 16 جيجا · DDR5-6000 · CL30 · AMD EXPO',
      sku: 'HW-RAM-VENG32', stock: wh([8, 3], [5, 1], [4, 2], [4, 0]) },
    { id: 'psu-850', brand: 'Corsair', cat: 'psu', art: 'psu', accent: 'slate', price: 7100,
      en: 'Corsair RM850x 850W 80 Plus Gold Fully Modular PSU', ar: 'مزود طاقة Corsair RM850x 850 واط 80 Plus Gold مودولار بالكامل',
      specEn: '850 W · 80 Plus Gold · fully modular · ATX 3.1 · 140 mm fan', specAr: '850 واط · 80 Plus Gold · مودولار بالكامل · ATX 3.1 · مروحة 140 مم',
      sku: 'HW-PSU-RM850X', stock: wh([8, 1], [5, 0], [4, 0], [5, 0]) },
    { id: 'monitor-27', brand: 'LG', cat: 'monitor', art: 'monitor', accent: 'blue', price: 15900,
      en: 'LG UltraGear 27" QHD 180Hz IPS Gaming Monitor', ar: 'شاشة LG UltraGear 27 بوصة QHD 180Hz IPS للألعاب',
      specEn: '27" QHD 2560×1440 · IPS · 180 Hz · 1 ms · DisplayPort', specAr: '27 بوصة QHD 2560×1440 · IPS · 180 هرتز · 1 مللي · DisplayPort',
      sku: 'HW-MON-UG27Q', stock: wh([5, 1], [3, 0], [2, 1], [1, 0]) },
    { id: 'kb-apex', brand: 'SteelSeries', cat: 'keyboard', art: 'keyboard', accent: 'slate', price: 8900,
      en: 'SteelSeries Apex Pro TKL Wireless Mechanical Keyboard', ar: 'كيبورد ميكانيكال SteelSeries Apex Pro TKL لاسلكي',
      specEn: 'Tenkeyless · adjustable OmniPoint switches · wireless · RGB', specAr: 'بدون لوحة أرقام · مفاتيح OmniPoint قابلة للتعديل · لاسلكي · RGB',
      sku: 'HW-KB-APEX-TKL', stock: wh([10, 2], [6, 0], [5, 0], [5, 0]) },
    { id: 'mouse-viper', brand: 'Razer', cat: 'mouse', art: 'mouse', accent: 'slate', price: 5200,
      en: 'Razer Viper V3 Pro Wireless Gaming Mouse', ar: 'ماوس جيمنج لاسلكي Razer Viper V3 Pro',
      specEn: '54 g · 8K polling · optical switches · up to 95 h battery', specAr: '54 جرام · استطلاع 8K · مفاتيح بصريّة · بطارية حتى 95 ساعة',
      sku: 'HW-MSE-VIPER3', stock: wh([12, 2], [9, 1], [6, 0], [6, 0]) },
    { id: 'headset-cloud', brand: 'HyperX', cat: 'headset', art: 'headset', accent: 'blue', price: 4800,
      en: 'HyperX Cloud III Wireless Gaming Headset', ar: 'سماعة جيمنج لاسلكية HyperX Cloud III',
      specEn: 'Wireless · 53 mm drivers · detachable mic · up to 120 h', specAr: 'لاسلكي · مشغلات 53 مم · مايك قابل للفصل · حتى 120 ساعة',
      sku: 'HW-HS-CLOUD3', stock: wh([7, 1], [4, 0], [3, 0], [2, 0]) },
    { id: 'laptop-tuf', brand: 'ASUS', cat: 'laptops', art: 'laptop', accent: 'slate', price: 54990,
      en: 'ASUS TUF Gaming A15 Ryzen 7 RTX 4060 16GB 1TB', ar: 'لابتوب ASUS TUF Gaming A15 Ryzen 7 RTX 4060 رام 16 جيجا و1 تيرا',
      specEn: '15.6" FHD 144 Hz · Ryzen 7 · RTX 4060 8 GB · 16 GB · 1 TB SSD', specAr: '15.6 بوصة FHD 144 هرتز · Ryzen 7 · RTX 4060 8 جيجا · 16 جيجا رام · 1 تيرا SSD',
      sku: 'HW-LAP-TUFA15', stock: wh([5, 1], [3, 0], [2, 0], [2, 0]) },
    { id: 'prebuilt-nile', brand: 'HardwareEG', cat: 'prebuilts', art: 'pc', accent: 'blue', price: 46990,
      en: 'Nile Mid Gaming PC — Ryzen 5 7600 · RTX 5060 8GB · 16GB DDR5', ar: 'تجميعة Nile Mid للألعاب — Ryzen 5 7600 · RTX 5060 8 جيجا · 16 جيجا DDR5',
      specEn: 'Ryzen 5 7600 · RTX 5060 8 GB · 16 GB DDR5 · 1 TB NVMe · 650W Gold', specAr: 'Ryzen 5 7600 · RTX 5060 8 جيجا · 16 جيجا DDR5 · 1 تيرا NVMe · 650 واط Gold',
      sku: 'HW-PC-NILE-MID', stock: wh([3, 0], [2, 0], [1, 0], [1, 0]) },
    { id: 'case-4000d', brand: 'Corsair', cat: 'case', art: 'pc', accent: 'slate', price: 4300,
      en: 'Corsair 4000D Airflow Mid-Tower ATX Case', ar: 'كيسة Corsair 4000D Airflow Mid-Tower ATX',
      specEn: 'Mid-tower · ATX · high-airflow front · tempered glass · 2 fans', specAr: 'ميد تاور · ATX · واجهة تهوية عالية · زجاج مقوى · مروحتين',
      sku: 'HW-CASE-4000D', stock: wh([5, 1], [4, 0], [2, 0], [3, 0]) },
    { id: 'acc-pad', brand: 'Logitech', cat: 'accessories', art: 'accessory', accent: 'slate', price: 1250,
      en: 'Logitech G840 XL Cloth Gaming Mouse Pad', ar: 'ماوس باد قماش Logitech G840 XL للألعاب',
      specEn: '900 × 400 mm · cloth surface · rubber base · stitched edge', specAr: '900 × 400 مم · سطح قماش · قاعدة مطاطية · حواف مخيطة',
      sku: 'HW-ACC-G840XL', stock: wh([0, 0], [0, 0], [0, 0], [0, 0]) },
    { id: 'gpu-4060', brand: 'Gigabyte', cat: 'gpu', art: 'gpu', accent: 'silver', price: 18990,
      en: 'Gigabyte GeForce RTX 4060 Eagle OC 8GB Graphics Card', ar: 'كارت شاشة Gigabyte GeForce RTX 4060 Eagle OC 8 جيجا',
      specEn: '8 GB GDDR6 · PCIe 4.0 · 2 fans · 192-bit · 3 × DisplayPort', specAr: '8 جيجا GDDR6 · PCIe 4.0 · مروحتين · 192 بت · 3 × DisplayPort',
      sku: 'HW-GPU-4060-EAG', stock: wh([0, 0], [2, 0], [1, 0], [0, 0]) },
    { id: 'cpu-14600k', brand: 'Intel', cat: 'cpu', art: 'cpu', accent: 'blue', price: 16700,
      en: 'Intel Core i5-14600K 14-Core LGA 1700 Processor', ar: 'معالج Intel Core i5-14600K 14 نواة LGA 1700',
      specEn: '14 cores · 20 threads · LGA 1700 · up to 5.3 GHz · unlocked', specAr: '14 نواة · 20 خيط · LGA 1700 · حتى 5.3 جيجاهرتز · مفتوح',
      sku: 'HW-CPU-14600K', stock: wh([3, 1], [2, 0], [0, 0], [0, 0]) },
    { id: 'ram-16', brand: 'Kingston', cat: 'ram', art: 'ram', accent: 'blue', price: 2950,
      en: 'Kingston FURY Beast 16GB (2×8GB) DDR4 3200MHz', ar: 'رامات Kingston FURY Beast 16 جيجا (2×8) DDR4 3200MHz',
      specEn: '16 GB kit · 2 × 8 GB · DDR4-3200 · CL16 · Intel XMP', specAr: 'طقم 16 جيجا · 2 × 8 جيجا · DDR4-3200 · CL16 · Intel XMP',
      sku: 'HW-RAM-FURY16', stock: wh([4, 0], [3, 0], [2, 0], [1, 0]) },
    { id: 'ssd-1tb', brand: 'WD', cat: 'storage', art: 'ssd', accent: 'blue', price: 4350,
      en: 'WD Black SN850X 1TB PCIe 4.0 NVMe M.2 SSD', ar: 'هارد SSD WD Black SN850X 1 تيرا PCIe 4.0 NVMe M.2',
      specEn: '1 TB · M.2 2280 · PCIe 4.0 x4 · NVMe · heatsink ready', specAr: '1 تيرا · M.2 2280 · PCIe 4.0 x4 · NVMe · جاهز لمشتت حراري',
      sku: 'HW-SSD-SN850X-1T', stock: wh([6, 1], [4, 0], [3, 0], [2, 0]) },
    { id: 'mb-b760', brand: 'Gigabyte', cat: 'motherboard', art: 'mb', accent: 'blue', price: 6900,
      en: 'Gigabyte B760M DS3H DDR4 Micro-ATX Motherboard', ar: 'لوحة أم Gigabyte B760M DS3H DDR4 Micro-ATX',
      specEn: 'LGA 1700 · Micro-ATX · DDR4 · PCIe 4.0 · M.2', specAr: 'LGA 1700 · Micro-ATX · DDR4 · PCIe 4.0 · M.2',
      sku: 'HW-MB-B760M-DS3H', stock: wh([4, 0], [2, 0], [1, 0], [0, 0]) }
  ];

  const OFFERS = [
    { id: 'offer-core', art: 'gpu', accent: 'blue', en: 'Gaming Core Bundle', ar: 'باقة قلب الجيمنج', offer: 62990,
      items: [{ id: 'gpu-5070', qty: 1 }, { id: 'cpu-9700x', qty: 1 }, { id: 'ram-32', qty: 1 }] },
    { id: 'offer-speed', art: 'ssd', accent: 'slate', en: 'Storage & Speed Bundle', ar: 'باقة السرعة والتخزين', offer: 25990,
      items: [{ id: 'ssd-990pro', qty: 1 }, { id: 'ram-32', qty: 1 }, { id: 'mb-b650', qty: 1 }] },
    { id: 'offer-desk', art: 'monitor', accent: 'blue', en: 'Creator Desk Bundle', ar: 'باقة مكتب الكريتور', offer: 27990,
      items: [{ id: 'monitor-27', qty: 1 }, { id: 'kb-apex', qty: 1 }, { id: 'mouse-viper', qty: 1 }] }
  ];

  const BUILDS = [
    { id: 'build-office', en: 'Office & Study Build', ar: 'تجميعة المكتب والدراسة', noteEn: 'Quiet everyday configuration', noteAr: 'تكوين هادي للاستخدام اليومي',
      items: [{ id: 'cpu-14600k', qty: 1 }, { id: 'mb-b760', qty: 1 }, { id: 'ram-16', qty: 1 }, { id: 'ssd-1tb', qty: 1 }, { id: 'psu-850', qty: 1 }, { id: 'case-4000d', qty: 1 }] },
    { id: 'build-nile', en: 'Nile Mid Gaming Build', ar: 'تجميعة النيل المتوسطة للألعاب', noteEn: 'Mid-range configuration with RTX 4060', noteAr: 'تكوين متوسط مع RTX 4060',
      items: [{ id: 'cpu-9700x', qty: 1 }, { id: 'mb-b650', qty: 1 }, { id: 'ram-32', qty: 1 }, { id: 'gpu-4060', qty: 1 }, { id: 'ssd-1tb', qty: 1 }, { id: 'psu-850', qty: 1 }, { id: 'case-4000d', qty: 1 }, { id: 'cooler-titan', qty: 1 }] },
    { id: 'build-delta', en: 'Delta Enthusiast Build', ar: 'تجميعة الدلتا للمحترفين', noteEn: 'Full setup configuration with RTX 5070', noteAr: 'تكوين كامل مع RTX 5070',
      items: [{ id: 'gpu-5070', qty: 1 }, { id: 'cpu-9700x', qty: 1 }, { id: 'mb-b650', qty: 1 }, { id: 'ram-32', qty: 1 }, { id: 'ssd-990pro', qty: 1 }, { id: 'psu-850', qty: 1 }, { id: 'cooler-titan', qty: 1 }, { id: 'case-4000d', qty: 1 }, { id: 'monitor-27', qty: 1 }] }
  ];

  const BRANDS = [
    { name: 'ASUS', count: 12 }, { name: 'AMD', count: 9 }, { name: 'Intel', count: 11 },
    { name: 'Corsair', count: 8 }, { name: 'Samsung', count: 6 }, { name: 'MSI', count: 10 }
  ];

  const BEST_SELLERS = ['gpu-5070', 'cpu-9700x', 'cooler-titan', 'ssd-990pro', 'mb-b650', 'ram-32', 'monitor-27', 'kb-apex'];
  const FEATURED = ['prebuilt-nile', 'laptop-tuf', 'gpu-4060', 'psu-850'];
  const NEW_ARRIVALS = ['mb-b760', 'ram-16', 'ssd-1tb', 'headset-cloud'];

  const PRODUCT_MAP = {};
  PRODUCTS.forEach(p => { PRODUCT_MAP[p.id] = p; });
  const CATEGORY_MAP = {};
  CATEGORIES.forEach(c => { CATEGORY_MAP[c.key] = c; });

  /* ---------- Authored SVG product art ---------- */
  function fan(cx, cy, r) {
    let blades = '';
    for (let i = 0; i < 7; i++) {
      blades += `<path d="M0 -3 C ${r*.18} -${r*.55} ${r*.62} -${r*.5} ${r*.64} -${r*.12} C ${r*.4} -${r*.05} ${r*.15} -${r*.1} 0 -3Z" fill="#475569" transform="rotate(${i * 360 / 7})"/>`;
    }
    return `<g transform="translate(${cx} ${cy})"><circle r="${r}" fill="#0f172a"/><circle r="${r - 3}" fill="#1e293b"/>${blades}<circle r="${r*.32}" fill="#0f172a" stroke="#64748b" stroke-width="1.5"/><circle r="${r*.15}" fill="#94a3b8"/></g>`;
  }
  const ART = {
    gpu(accent) {
      const body = accent === 'silver' ? '#e2e8f0' : accent === 'blue' ? '#1e3a8a' : '#1e293b';
      const bodyD = accent === 'silver' ? '#cbd5e1' : accent === 'blue' ? '#172554' : '#0f172a';
      const txt = accent === 'silver' ? '#0f172a' : '#e2e8f0';
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="16" y="86" width="176" height="9" rx="2" fill="#0b1220"/>
        <rect x="62" y="90" width="90" height="5" rx="1.5" fill="#d4a843"/>
        <path d="M22 24h150l20 16v40H22a8 8 0 0 1-8-8V32a8 8 0 0 1 8-8z" fill="${body}"/>
        <path d="M22 24h150l20 16v8H20v-16a8 8 0 0 1 2-8z" fill="${bodyD}"/>
        <rect x="108" y="19" width="36" height="9" rx="2" fill="#0b1220" stroke="#475569"/>
        <rect x="34" y="48" width="16" height="6" rx="1.5" fill="${accent === 'blue' ? '#93c5fd' : '#3b82f6'}"/>
        <rect x="34" y="58" width="16" height="6" rx="1.5" fill="${accent === 'blue' ? '#93c5fd' : '#3b82f6'}" opacity=".55"/>
        ${fan(84, 63, 29)}${fan(150, 63, 29)}
        <text x="108" y="36" text-anchor="middle" font-family="Inter,sans-serif" font-size="7.5" font-weight="700" fill="${txt}" letter-spacing=".6">GEFORCE RTX</text>
        <rect x="22" y="82" width="8" height="6" fill="#334155"/><rect x="190" y="34" width="4" height="10" fill="#64748b"/>
      </svg>`;
    },
    cpu(accent) {
      const pcb = accent === 'blue' ? '#1e3a8a' : '#14532d';
      const cap = accent === 'blue' ? '#dbeafe' : '#cbd5e1';
      let pins = '';
      for (let i = 0; i < 9; i++) {
        pins += `<rect x="${54 + i * 12.5}" y="16" width="6" height="4" rx="1" fill="#d4a843"/><rect x="${54 + i * 12.5}" y="90" width="6" height="4" rx="1" fill="#d4a843"/><rect x="16" y="${34 + i * 6}" width="4" height="4" rx="1" fill="#d4a843"/><rect x="200" y="${34 + i * 6}" width="4" height="4" rx="1" fill="#d4a843"/>`;
      }
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">${pins}
        <rect x="20" y="20" width="180" height="70" rx="6" fill="${pcb}"/>
        <rect x="46" y="28" width="128" height="54" rx="5" fill="${cap}"/>
        <rect x="54" y="36" width="112" height="38" rx="3" fill="#94a3b8" opacity=".35"/>
        <path d="M64 48h26M64 56h42M64 64h18" stroke="${pcb}" stroke-width="4" stroke-linecap="round" opacity=".65"/>
        <rect x="150" y="44" width="16" height="22" rx="3" fill="${pcb}"/>
        <circle cx="27" cy="27" r="3" fill="#e2e8f0" opacity=".7"/>
        <text x="108" y="79" text-anchor="middle" font-family="Inter,sans-serif" font-size="6.5" font-weight="700" fill="${pcb}">DEMO CPU</text>
      </svg>`;
    },
    cooler(accent) {
      const fanR = 13;
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <path d="M132 70c14 10 22 12 34 6" stroke="#0f172a" stroke-width="7" fill="none" stroke-linecap="round"/>
        <path d="M132 76c14 10 22 12 34 6" stroke="#334155" stroke-width="7" fill="none" stroke-linecap="round"/>
        <rect x="18" y="26" width="118" height="44" rx="6" fill="#0f172a"/>
        <rect x="23" y="31" width="108" height="34" rx="4" fill="#1e293b"/>
        <g>${fan(39, 48, 13)}${fan(77, 48, 13)}${fan(115, 48, 13)}</g>
        <rect x="18" y="74" width="118" height="3" rx="1.5" fill="#3b82f6"/>
        <rect x="152" y="52" width="44" height="44" rx="9" fill="#0f172a"/>
        <circle cx="174" cy="74" r="15" fill="#1e293b" stroke="${accent === 'blue' ? '#60a5fa' : '#64748b'}" stroke-width="3"/>
        <circle cx="174" cy="74" r="6" fill="#334155"/>
      </svg>`;
    },
    ssd(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="26" y="34" width="168" height="42" rx="5" fill="${accent === 'blue' ? '#172554' : '#0f172a'}"/>
        <rect x="40" y="42" width="44" height="26" rx="2" fill="#1e293b" stroke="#334155"/>
        <rect x="90" y="42" width="44" height="26" rx="2" fill="#1e293b" stroke="#334155"/>
        <rect x="142" y="42" width="28" height="26" rx="2" fill="#1e293b" stroke="#334155"/>
        <text x="62" y="57" text-anchor="middle" font-family="Inter,sans-serif" font-size="5.5" font-weight="700" fill="#e2e8f0">DEMO</text>
        <text x="112" y="57" text-anchor="middle" font-family="Inter,sans-serif" font-size="5.5" font-weight="700" fill="#e2e8f0">NVMe</text>
        <rect x="28" y="76" width="164" height="6" rx="2" fill="#0b1220"/>
        <g fill="#d4a843"><rect x="44" y="76" width="4" height="7"/><rect x="52" y="76" width="4" height="7"/><rect x="60" y="76" width="4" height="7"/><rect x="68" y="76" width="4" height="7"/><rect x="76" y="76" width="4" height="7"/></g>
        <rect x="26" y="50" width="6" height="4" fill="#d4a843"/>
        <circle cx="184" cy="40" r="2.5" fill="#64748b"/>
      </svg>`;
    },
    mb(accent) {
      const pcb = accent === 'blue' ? '#172554' : '#14352a';
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="22" y="12" width="176" height="86" rx="5" fill="${pcb}"/>
        <rect x="34" y="22" width="44" height="40" rx="4" fill="#cbd5e1"/>
        <rect x="42" y="30" width="28" height="24" rx="2" fill="#94a3b8"/>
        <rect x="88" y="20" width="6" height="46" rx="2" fill="#0f172a"/><rect x="98" y="20" width="6" height="46" rx="2" fill="#0f172a"/>
        <rect x="108" y="20" width="6" height="46" rx="2" fill="#0f172a"/><rect x="118" y="20" width="6" height="46" rx="2" fill="#0f172a"/>
        <rect x="34" y="70" width="84" height="9" rx="3" fill="#e2e8f0"/>
        <rect x="34" y="84" width="56" height="7" rx="3" fill="#cbd5e1"/>
        <rect x="140" y="20" width="46" height="26" rx="3" fill="#1e293b"/>
        <rect x="140" y="54" width="46" height="26" rx="3" fill="#1e293b"/>
        <rect x="132" y="88" width="28" height="4" rx="2" fill="#d4a843"/>
        <circle cx="180" cy="90" r="3" fill="#60a5fa"/>
      </svg>`;
    },
    ram(accent) {
      const heat = accent === 'blue' ? '#1e3a8a' : '#1e293b';
      const teeth = n => `<g fill="#d4a843">${Array.from({ length: 12 }, (_, i) => `<rect x="${58 + i * 8.5}" y="${n === 1 ? 72 : 66}" width="4.5" height="7" rx="1"/>`).join('')}</g>`;
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <g transform="rotate(-6 110 55)"><rect x="48" y="28" width="124" height="44" rx="4" fill="${heat}"/><rect x="54" y="33" width="112" height="4" rx="2" fill="#60a5fa"/><text x="110" y="57" text-anchor="middle" font-family="Inter,sans-serif" font-size="8" font-weight="800" fill="#e2e8f0" letter-spacing="1">DEMO RAM</text>${teeth(1)}</g>
        <g transform="rotate(-6 110 55) translate(8 8)"><rect x="48" y="28" width="124" height="44" rx="4" fill="${heat}"/><rect x="54" y="33" width="112" height="4" rx="2" fill="#60a5fa" opacity=".6"/><text x="110" y="57" text-anchor="middle" font-family="Inter,sans-serif" font-size="8" font-weight="800" fill="#e2e8f0" letter-spacing="1">DDR5</text>${teeth(2)}</g>
      </svg>`;
    },
    psu(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="38" y="18" width="144" height="74" rx="7" fill="#0f172a"/>
        <rect x="44" y="24" width="132" height="62" rx="5" fill="#1e293b"/>
        <circle cx="88" cy="55" r="28" fill="#0b1220"/>
        <g stroke="#475569" stroke-width="2.2" fill="none"><circle cx="88" cy="55" r="22"/><circle cx="88" cy="55" r="14"/><circle cx="88" cy="55" r="6"/><path d="M66 55h44M88 33v44M72 39l32 32M104 39 72 71"/></g>
        <rect x="132" y="34" width="32" height="10" rx="2" fill="#0b1220"/><rect x="132" y="50" width="32" height="10" rx="2" fill="#0b1220"/><rect x="132" y="66" width="32" height="10" rx="2" fill="#0b1220"/>
        <rect x="136" y="37" width="6" height="4" fill="#60a5fa"/><rect x="146" y="37" width="6" height="4" fill="#60a5fa"/><rect x="156" y="37" width="4" height="4" fill="#64748b"/>
        <rect x="136" y="53" width="6" height="4" fill="#64748b"/><rect x="146" y="53" width="6" height="4" fill="#64748b"/><rect x="156" y="53" width="4" height="4" fill="#64748b"/>
        <text x="148" y="77" text-anchor="middle" font-family="Inter,sans-serif" font-size="6" font-weight="700" fill="#94a3b8">850W GOLD</text>
      </svg>`;
    },
    monitor(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="30" y="12" width="160" height="68" rx="7" fill="#0f172a"/>
        <rect x="37" y="19" width="146" height="52" rx="3" fill="${accent === 'blue' ? '#1d4ed8' : '#334155'}"/>
        <circle cx="110" cy="48" r="17" fill="#60a5fa" opacity=".45"/><circle cx="146" cy="34" r="9" fill="#93c5fd" opacity=".45"/>
        <path d="M37 61c28-18 44-4 68-14s48-6 78 8v16H37z" fill="#0f172a" opacity=".35"/>
        <rect x="92" y="80" width="36" height="18" fill="#1e293b"/><rect x="70" y="96" width="80" height="6" rx="3" fill="#0f172a"/>
      </svg>`;
    },
    keyboard(accent) {
      let keys = '';
      for (let r = 0; r < 4; r++) for (let c = 0; c < 13; c++) keys += `<rect x="${32 + c * 12.5}" y="${30 + r * 12}" width="10" height="9" rx="2" fill="${r === 0 ? '#334155' : '#1e293b'}"/>`;
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="20" y="22" width="180" height="64" rx="9" fill="#0f172a"/>
        <rect x="25" y="27" width="170" height="50" rx="6" fill="#1e293b"/>
        ${keys}
        <rect x="72" y="78" width="76" height="8" rx="2.5" fill="#475569"/>
        <rect x="25" y="27" width="170" height="3" rx="1.5" fill="${accent === 'blue' ? '#3b82f6' : '#64748b'}"/>
      </svg>`;
    },
    mouse(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <path d="M110 14c30 0 44 26 44 54 0 20-14 30-44 30s-44-10-44-30c0-28 14-54 44-54z" fill="#1e293b"/>
        <path d="M110 14c-22 0-36 18-41 40h41z" fill="#334155"/>
        <path d="M110 14c22 0 36 18 41 40h-41z" fill="#334155"/>
        <path d="M110 14v40" stroke="#0f172a" stroke-width="2"/>
        <rect x="105" y="26" width="10" height="17" rx="5" fill="#0f172a"/><rect x="107.5" y="29" width="5" height="7" rx="2.5" fill="${accent === 'blue' ? '#60a5fa' : '#94a3b8'}"/>
        <path d="M110 58c0 14 0 22 0 36" stroke="#334155" stroke-width="2"/>
        <rect x="70" y="60" width="5" height="12" rx="2.5" fill="#64748b"/><rect x="78" y="62" width="5" height="10" rx="2.5" fill="#475569"/>
        <circle cx="110" cy="76" r="5" fill="#0f172a" stroke="#475569"/>
      </svg>`;
    },
    headset(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <path d="M52 66V50a58 58 0 0 1 116 0v16" fill="none" stroke="#1e293b" stroke-width="11" stroke-linecap="round"/>
        <path d="M58 60V50a52 52 0 0 1 104 0v10" fill="none" stroke="#475569" stroke-width="3" stroke-linecap="round"/>
        <rect x="40" y="54" width="28" height="44" rx="12" fill="#0f172a"/>
        <rect x="44" y="60" width="20" height="32" rx="9" fill="#1e293b" stroke="${accent === 'blue' ? '#60a5fa' : '#64748b'}" stroke-width="2"/>
        <rect x="152" y="54" width="28" height="44" rx="12" fill="#0f172a"/>
        <rect x="156" y="60" width="20" height="32" rx="9" fill="#1e293b" stroke="${accent === 'blue' ? '#60a5fa' : '#64748b'}" stroke-width="2"/>
        <path d="M164 90c-6 12-24 14-34 8" fill="none" stroke="#0f172a" stroke-width="4" stroke-linecap="round"/>
        <circle cx="128" cy="98" r="4" fill="#334155"/>
      </svg>`;
    },
    laptop(accent) {
      let keys = '';
      for (let r = 0; r < 2; r++) for (let c = 0; c < 12; c++) keys += `<rect x="${50 + c * 10}" y="${76 + r * 7}" width="8" height="5" rx="1" fill="#334155"/>`;
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="46" y="12" width="128" height="66" rx="6" fill="#0f172a"/>
        <rect x="53" y="19" width="114" height="52" rx="2" fill="${accent === 'blue' ? '#1d4ed8' : '#0f172a'}"/>
        <path d="M53 52c22-14 38 4 60-8s38-10 54 2v25H53z" fill="#2563eb" opacity=".6"/>
        <rect x="24" y="78" width="172" height="14" rx="4" fill="#cbd5e1"/>
        <rect x="44" y="78" width="132" height="14" rx="2" fill="#94a3b8"/>
        ${keys}
        <rect x="96" y="91" width="28" height="5" rx="2" fill="#64748b"/>
      </svg>`;
    },
    pc(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="64" y="10" width="92" height="92" rx="8" fill="#0f172a"/>
        <rect x="70" y="16" width="56" height="80" rx="4" fill="#111c33"/>
        <rect x="126" y="16" width="24" height="80" rx="4" fill="#1e293b"/>
        <g stroke="#334155" stroke-width="1.5">${Array.from({ length: 9 }, (_, i) => `<path d="M130 ${22 + i * 8}h16"/>`).join('')}</g>
        ${fan(86, 38, 15)}${fan(86, 74, 15)}
        <rect x="98" y="50" width="32" height="15" rx="3" fill="${accent === 'blue' ? '#2563eb' : '#334155'}"/>
        <rect x="70" y="86" width="56" height="6" rx="2" fill="#0b1220"/>
        <circle cx="105" cy="18" r="2" fill="#60a5fa"/>
      </svg>`;
    },
    accessory(accent) {
      return `<svg class="art" viewBox="0 0 220 110" aria-hidden="true">
        <rect x="24" y="30" width="172" height="56" rx="9" fill="#1e293b"/>
        <rect x="31" y="36" width="158" height="44" rx="6" fill="#334155"/>
        <rect x="30" y="35" width="160" height="46" rx="7" fill="none" stroke="${accent === 'blue' ? '#60a5fa' : '#64748b'}" stroke-width="1.5" stroke-dasharray="4 4"/>
        <text x="110" y="62" text-anchor="middle" font-family="Inter,sans-serif" font-size="10" font-weight="800" fill="#cbd5e1" letter-spacing="1.5">XL DEMO PAD</text>
        <path d="M34 88c22 8 130 8 152 0" fill="none" stroke="#0b1220" stroke-width="3"/>
      </svg>`;
    }
  };
  function art(type, accent) {
    return (ART[type] || ART.gpu)(accent || 'slate');
  }

  function catIcon(key) {
    const P = {
      cpu: '<rect x="7" y="7" width="10" height="10" rx="2"/><path d="M9 3v4M12 3v4M15 3v4M9 17v4M12 17v4M15 17v4M3 9h4M3 12h4M3 15h4M17 9h4M17 12h4M17 15h4"/>',
      motherboard: '<rect x="4" y="4" width="16" height="16" rx="2"/><rect x="7" y="7" width="5" height="5" rx="1"/><path d="M15 7v5M17 7v5M7 15h10M7 18h6"/>',
      ram: '<path d="M3 8h18v8H3zM6 16v3M10 16v3M14 16v3M18 16v3M6 11h3M11 11h3M16 11h2"/>',
      storage: '<rect x="4" y="5" width="16" height="14" rx="2"/><path d="M8 9h8M8 12h8M8 15h4"/><circle cx="17" cy="15" r=".6"/>',
      gpu: '<rect x="3" y="6" width="18" height="11" rx="2"/><circle cx="8.5" cy="11.5" r="2.5"/><circle cx="15.5" cy="11.5" r="2.5"/><path d="M7 20v-3M12 20v-3"/>',
      psu: '<rect x="3" y="6" width="18" height="12" rx="2"/><circle cx="10" cy="12" r="3.5"/><path d="M16 9h2M16 12h2M16 15h2"/>',
      monitor: '<rect x="3" y="4" width="18" height="12" rx="2"/><path d="M9 20h6M12 16v4"/>',
      accessory: '<rect x="3" y="8" width="18" height="9" rx="3"/><path d="M8 8v9"/>',
      case: '<path d="M6 3h12v18H6zM9 7h6M9 11h6"/><circle cx="12" cy="16" r="1.5"/>',
      cooling: '<rect x="3" y="4" width="18" height="16" rx="2"/><circle cx="8.5" cy="12" r="2.5"/><circle cx="15.5" cy="12" r="2.5"/>',
      keyboard: '<rect x="2.5" y="6" width="19" height="12" rx="2"/><path d="M6 10h.1M9 10h.1M12 10h.1M15 10h.1M18 10h.1M7 14h10"/>',
      mouse: '<rect x="7" y="3" width="10" height="18" rx="5"/><path d="M12 3v7"/>',
      headset: '<path d="M4 13v-1a8 8 0 0 1 16 0v1"/><rect x="3" y="12" width="4" height="7" rx="2"/><rect x="17" y="12" width="4" height="7" rx="2"/>',
      laptops: '<rect x="4" y="5" width="16" height="10" rx="1.5"/><path d="M2 18h20l-2 2H4z"/>',
      prebuilts: '<rect x="5" y="3" width="14" height="18" rx="2"/><circle cx="12" cy="8" r="2"/><circle cx="12" cy="14" r="2"/><path d="M9 18h6"/>'
    };
    return `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${P[key] || P.gpu}</svg>`;
  }

  /* ---------- Helpers: i18n + stock ---------- */
  let lang = 'en';
  const $ = (sel, root) => (root || document).querySelector(sel);
  const $$ = (sel, root) => Array.from((root || document).querySelectorAll(sel));
  function t(key, vars) {
    let s = (I18N[lang] && I18N[lang][key]) || I18N.en[key] || key;
    if (vars) Object.keys(vars).forEach(k => { s = s.split('{' + k + '}').join(vars[k]); });
    return s;
  }
  function esc(s) {
    return String(s == null ? '' : s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  }
  function money(n) { return Number(n).toLocaleString('en-US'); }
  function egp(n) { return lang === 'ar' ? `${money(n)} ج.م` : `EGP ${money(n)}`; }
  function priceHtml(n) { return `<span class="num">${egp(n)}</span>`; }
  function whName(key) { return t('wh.' + key); }
  function stockOf(p) {
    let avail = 0, res = 0, fulfilling = null;
    const rows = p.stock.map(s => {
      avail += s.avail; res += s.res;
      if (!fulfilling && s.avail > 0) fulfilling = s.key;
      return { key: s.key, avail: s.avail, res: s.res, name: whName(s.key) };
    });
    return { avail, res, fulfilling, rows };
  }
  function stockTone(avail) { return avail <= 0 ? 'out' : avail <= 3 ? 'low' : 'ok'; }
  function pname(p) { return lang === 'ar' ? p.ar : p.en; }
  function pshort(p) { return lang === 'ar' ? (p.shortAr || p.ar) : (p.shortEn || p.en); }
  function pspec(p) { return lang === 'ar' ? p.specAr : p.specEn; }
  function catName(key) { const c = CATEGORY_MAP[key]; return c ? (lang === 'ar' ? c.ar : c.en) : key; }
  function validOffers() {
    return OFFERS.map(o => {
      let total = 0, avail = Infinity, fulfill = null;
      o.items.forEach(it => {
        const p = PRODUCT_MAP[it.id]; const st = stockOf(p);
        total += p.price * it.qty; avail = Math.min(avail, Math.floor(st.avail / it.qty));
        if (!fulfill) fulfill = st.fulfilling;
      });
      return { ...o, total, save: total - o.offer, avail: avail === Infinity ? 0 : avail, fulfilling: fulfill };
    });
  }
  function calcBuild(b) {
    let total = 0, avail = Infinity, limiting = null, rows = [];
    b.items.forEach(it => {
      const p = PRODUCT_MAP[it.id]; const st = stockOf(p);
      total += p.price * it.qty;
      const a = Math.floor(st.avail / it.qty);
      if (a < avail) { avail = a; limiting = st.fulfilling; }
      rows.push({ p, st, qty: it.qty });
    });
    avail = avail === Infinity ? 0 : avail;
    return { ...b, total, avail, rows, fulfilling: limiting, ship: limiting };
  }

  /* ---------- State ---------- */
  const state = {
    page: 'loaded', account: 'guest', lang: 'en', theme: 'light',
    cart: [{ key: 'p:ssd-990pro', qty: 1 }, { key: 'p:cooler-titan', qty: 1 }],
    recent: [], filter: null, authReason: 'account', lastFocus: null, cartReturn: null, protoOpen: false
  };
  const isSignedIn = () => state.account !== 'guest';
  const reduceMotion = () => !!(window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches);
  const scrollBehavior = () => (reduceMotion() ? 'auto' : 'smooth');
  function canFocus(el) {
    return !!(el && el !== document.body && document.contains(el) && !el.closest('[hidden]') && el.getClientRects().length > 0);
  }
  function focusEl(el, preventScroll) {
    if (!canFocus(el)) return false;
    try { el.focus(preventScroll ? { preventScroll: true } : undefined); } catch (e) { try { el.focus(); } catch (e2) { /* ignore */ } }
    return true;
  }
  let announceTimer = null;
  function announce(msg) {
    const el = $('#srStatus'); if (!el || !msg) return;
    el.textContent = '';
    clearTimeout(announceTimer);
    announceTimer = setTimeout(() => { el.textContent = msg; }, 60);
  }
  function closeSuggest() {
    const box = $('#suggest'); const input = $('#searchInput');
    if (box) { box.hidden = true; box.innerHTML = ''; box.removeAttribute('role'); box.removeAttribute('aria-label'); }
    if (input) input.setAttribute('aria-expanded', 'false');
  }

  /* ---------- Rendering: shared blocks ---------- */
  function blockNote(kind) {
    if (kind === 'error') {
      return `<div class="block-note error"><svg class="ic"><use href="#i-alert"/></svg><b>${t('state.errorBlockTitle')}</b><span>${t('state.errorBlockBody')}</span><button type="button" class="btn btn-primary btn-sm" data-retry>${t('state.retry')}</button></div>`;
    }
    return `<div class="block-note"><svg class="ic"><use href="#i-box"/></svg><b>${t('state.emptyBlockTitle')}</b><span>${t('state.emptyBlockBody')}</span><button type="button" class="btn btn-ghost btn-sm" data-retry>${t('state.retry')}</button></div>`;
  }
  function skCard() {
    return `<div class="sk-card"><div class="sk sk-thumb"></div><div class="sk-body"><div class="sk sk-line w40"></div><div class="sk sk-line w80"></div><div class="sk sk-line w60"></div></div></div>`;
  }
  function stockLineHtml(p, st) {
    if (st.avail <= 0) {
      return `<div class="stock-line out"><span class="dot"></span><b>${t('stock.soldOut')}</b><span class="sep">·</span><span>${t('stock.reserved', { n: st.res })}</span></div>`;
    }
    const low = stockTone(st.avail) === 'low' ? ' low' : '';
    return `<div class="stock-line${low}"><span class="dot"></span><span><b>${t('stock.available', { n: st.avail })}</b></span><span class="sep">·</span><span>${t('stock.reserved', { n: st.res })}</span><span class="sep">·</span><span class="ship">${t('stock.shipsFrom', { w: whName(st.fulfilling) })}</span></div>`;
  }
  function productCard(p, opt) {
    opt = opt || {};
    const st = stockOf(p); const out = st.avail <= 0;
    let flag = '';
    if (opt.rank) flag = `<span class="flag" title="${esc(t('best.rank', { n: opt.rank }))}">#${opt.rank}</span>`;
    else if (opt.isNew) flag = `<span class="flag accent">${t('new.flag')}</span>`;
    return `<article class="card${out ? ' is-out' : ''}">
      <div class="thumb">${flag}${art(p.art, p.accent)}</div>
      <div class="body">
        <div class="brandline">${esc(p.brand)} · ${esc(catName(p.cat))}</div>
        <h3><button type="button" data-view="${p.id}" aria-label="${esc(t('product.viewAria', { name: pname(p) }))}">${esc(pname(p))}</button></h3>
        ${stockLineHtml(p, st)}
        <div class="row">
          <div class="price">${priceHtml(p.price)}</div>
          ${out
            ? `<button type="button" class="add-btn" disabled>${t('product.soldout')}</button>`
            : `<button type="button" class="add-btn" data-add-product="${p.id}" aria-label="${esc(t('product.addAria', { name: pname(p) }))}"><svg class="ic"><use href="#i-plus"/></svg>${t('product.add')}</button>`}
        </div>
      </div>
    </article>`;
  }

  /* ---------- Hero ---------- */
  function renderHero() {
    const el = $('#heroVisual');
    if (state.page === 'loading') {
      el.innerHTML = `<div class="hero-loading"><div style="text-align:center;color:var(--muted);font-size:.75rem"><div class="sk" style="width:190px;height:90px;margin:0 auto 12px;border-radius:12px"></div>${t('hero.loading')}</div></div>`;
      return;
    }
    if (state.page === 'error') {
      el.innerHTML = `<div class="hero-empty"><svg class="ic"><use href="#i-alert"/></svg><b>${t('hero.errorTitle')}</b><span>${t('hero.errorBody')}</span><button type="button" class="btn btn-primary btn-sm" data-retry>${t('state.retry')}</button></div>`;
      return;
    }
    if (state.page === 'empty') {
      el.innerHTML = `<div class="hero-empty"><svg class="ic"><use href="#i-box"/></svg><b>${t('hero.emptyTitle')}</b><span>${t('hero.emptyBody')}</span></div>`;
      return;
    }
    const p = PRODUCT_MAP['gpu-5070']; const st = stockOf(p);
    const chips = st.rows.map((s, i) => `<span class="pc-chip${i === 0 && s.key === st.fulfilling ? ' first' : ''}${s.avail <= 0 ? ' zero' : ''}">${esc(whName(s.key))} <b class="num">${s.avail}</b><span class="sr-only"> ${esc(t('chips.available'))}</span><span aria-hidden="true">/</span><span class="num">${s.res}</span><span class="sr-only"> ${esc(t('chips.reserved'))}</span></span>`).join('');
    el.innerHTML = `<button type="button" class="hero-gpu-art" data-view="gpu-5070" aria-label="${esc(t('product.viewAria', { name: pname(p) }))}">${art('gpu', 'slate')}</button>
      <button type="button" class="price-card" data-view="gpu-5070" aria-label="${esc(t('product.viewAria', { name: pname(p) }))}">
        <span class="pc-name" title="${esc(pname(p))}">${esc(pshort(p))}</span>
        <b class="num">${esc(egp(p.price))}</b>
        <span class="pc-avail">${t('hero.avail', { n: st.avail })} · ${t('hero.res', { n: st.res })}</span>
        <span class="pc-split">${chips}</span>
        <span class="pc-ship"><svg class="ic"><use href="#i-truck"/></svg>${t('hero.shipsFrom', { w: whName(st.fulfilling) })} · ${t('hero.priceLabel')}</span>
      </button>`;
  }

  /* ---------- Categories ---------- */
  function categoryStock(key) {
    if (state.page === 'empty') return 0;
    return PRODUCTS.filter(p => p.cat === key).reduce((sum, p) => sum + stockOf(p).avail, 0);
  }
  function renderCategories() {
    const grid = $('#catsGrid'); const more = $('#moreCats');
    if (state.page === 'loading') {
      grid.innerHTML = Array.from({ length: 8 }, () => `<div class="sk sk-cat"></div>`).join('');
      more.innerHTML = ''; return;
    }
    if (state.page === 'error') {
      grid.innerHTML = `<div class="block-note error" style="grid-column:1/-1"><svg class="ic"><use href="#i-alert"/></svg><b>${t('state.errorBlockTitle')}</b><span>${t('state.errorBlockBody')}</span><button type="button" class="btn btn-primary btn-sm" data-retry>${t('state.retry')}</button></div>`;
      more.innerHTML = ''; return;
    }
    const tiles = CATEGORIES.map(c => {
      const n = categoryStock(c.key); const zero = n <= 0;
      const label = zero ? (state.page === 'empty' ? t('state.emptyCat') : t('cats.soldout')) : t('cats.avail', { n });
      return `<button type="button" class="cat" data-cat="${c.key}" aria-label="${esc(catName(c.key) + ' — ' + label)}">
        <span class="cat-ic">${catIcon(c.art)}</span>
        <b>${esc(catName(c.key))}</b>
        <span class="cat-stock${zero ? ' zero' : (n <= 3 ? ' low' : '')}">${esc(label)}</span>
      </button>`;
    });
    grid.innerHTML = tiles.slice(0, 8).join('');
    const rest = CATEGORIES.slice(8).map(c => {
      const n = categoryStock(c.key);
      return `<button type="button" class="more-chip${n <= 0 ? ' zero' : ''}" data-cat="${c.key}">${esc(catName(c.key))} <b class="num">${n}</b></button>`;
    }).join('');
    more.innerHTML = `<span class="more-label">${t('cats.more')}</span>${rest}`;
  }

  /* ---------- Shelves ---------- */
  function renderShelf(gridId, ids, opts) {
    opts = opts || {};
    const grid = $(gridId);
    if (state.page === 'loading') { grid.innerHTML = Array.from({ length: opts.count || ids.length }, skCard).join(''); return; }
    if (state.page === 'error') { grid.innerHTML = blockNote('error'); return; }
    if (state.page === 'empty') { grid.innerHTML = blockNote('empty'); return; }
    grid.innerHTML = ids.map((id, i) => {
      const p = PRODUCT_MAP[id]; if (!p) return '';
      return productCard(p, { rank: opts.ranked ? i + 1 : 0, isNew: opts.isNew && p.id !== '' });
    }).join('');
  }

  /* ---------- Offers ---------- */
  function renderOffers() {
    const grid = $('#offersGrid');
    if (state.page === 'loading') { grid.innerHTML = Array.from({ length: 3 }, skCard).join(''); return; }
    if (state.page === 'error') { grid.innerHTML = blockNote('error'); return; }
    if (state.page === 'empty') { grid.innerHTML = blockNote('empty'); return; }
    grid.innerHTML = validOffers().map(o => {
      const name = lang === 'ar' ? o.ar : o.en;
      const items = o.items.map(it => {
        const p = PRODUCT_MAP[it.id];
        return `<li><span class="qty num">${it.qty}×</span><span class="oname">${esc(pname(p))}</span><span class="oprice num">${esc(egp(p.price * it.qty))}</span></li>`;
      }).join('');
      return `<article class="offer">
        <div class="offer-top"><div class="offer-art">${art(o.art, o.accent)}</div><div><h3>${esc(name)}</h3><span class="offer-tag">${t('offer.kicker')}</span></div></div>
        <ul class="offer-list" aria-label="${t('offers.listLabel')}">${items}</ul>
        <div class="offer-stock${o.avail <= 0 ? ' out' : ''}"><span class="dot"></span>${o.avail > 0 ? esc(t('offers.stockNote', { n: o.avail, w: whName(o.fulfilling) })) : t('offers.stockOut')}</div>
        <div class="offer-foot">
          <div class="offer-price"><span class="was num">${esc(t('offers.was', { p: egp(o.total) }))}</span><span class="now">${priceHtml(o.offer)}</span><span class="save">${esc(t('offers.save', { p: egp(o.save) }))}</span></div>
          <button type="button" class="add-btn" data-add-offer="${o.id}"${o.avail <= 0 ? ' disabled' : ''}><svg class="ic"><use href="#i-plus"/></svg>${o.avail > 0 ? t('offers.add') : t('offers.unavailable')}</button>
        </div>
      </article>`;
    }).join('');
  }

  /* ---------- Builds ---------- */
  function renderBuilds() {
    const grid = $('#buildsGrid');
    if (state.page === 'loading') { grid.innerHTML = Array.from({ length: 3 }, skCard).join(''); return; }
    if (state.page === 'error') { grid.innerHTML = blockNote('error'); return; }
    if (state.page === 'empty') { grid.innerHTML = blockNote('empty'); return; }
    grid.innerHTML = BUILDS.map(b => {
      const calc = calcBuild(b);
      const name = lang === 'ar' ? b.ar : b.en;
      const note = lang === 'ar' ? b.noteAr : b.noteEn;
      const rows = calc.rows.map(r => {
        const out = r.st.avail <= 0;
        return `<tr role="row">
          <td role="cell"><span class="bpart-cat">${esc(catName(r.p.cat))}</span><span class="bpart-name">${esc(pname(r.p))}</span></td>
          <td role="cell"><span class="avail${out ? ' out' : ''}"><span class="dot"></span>${out ? t('builds.out') : esc(t('builds.avail', { w: whName(r.st.fulfilling), n: r.st.avail }))}</span></td>
          <td role="cell" class="amt num">${esc(egp(r.p.price * r.qty))}</td>
        </tr>`;
      }).join('');
      const complete = calc.avail > 0;
      return `<article class="build">
        <div class="build-head"><div><h3>${esc(name)}</h3><p>${esc(note)}</p></div><span class="build-badge">${t('builds.bom')}</span></div>
        <table class="build-table" role="table" aria-label="${esc(t('builds.tableLabel'))}">
          <thead role="rowgroup"><tr role="row"><th role="columnheader">${t('builds.colPart')}</th><th role="columnheader">${t('builds.colStock')}</th><th role="columnheader" class="amt">${t('builds.colPrice')}</th></tr></thead>
          <tbody role="rowgroup">${rows}</tbody>
        </table>
        <div class="build-foot">
          <div class="build-total"><span>${t('builds.total')}</span><b>${priceHtml(calc.total)}</b></div>
          <button type="button" class="add-btn" data-add-build="${b.id}"${!complete ? ' disabled' : ''}><svg class="ic"><use href="#i-plus"/></svg>${t('builds.add')}</button>
        </div>
        <p class="build-note">${complete ? esc(t('builds.complete', { n: calc.avail, w: whName(calc.fulfilling) })) : t('builds.unavailable')} · ${t('builds.note')}</p>
      </article>`;
    }).join('');
  }

  /* ---------- Brands ---------- */
  function renderBrands() {
    const grid = $('#brandsGrid');
    if (state.page === 'loading') { grid.innerHTML = Array.from({ length: 6 }, () => `<div class="sk sk-cat" style="height:86px"></div>`).join(''); return; }
    if (state.page === 'error') { grid.innerHTML = blockNote('error'); return; }
    if (state.page === 'empty') { grid.innerHTML = blockNote('empty'); return; }
    grid.innerHTML = BRANDS.map(b => `<button type="button" class="brand" data-brand="${esc(b.name)}"><b>${esc(b.name)}</b><span>${esc(t('brands.parts', { n: b.count }))}</span></button>`).join('');
  }

  /* ---------- Recently viewed ---------- */
  function renderRecent() {
    const grid = $('#recentGrid'); const clear = $('#clearRecent');
    clear.hidden = state.recent.length === 0;
    if (state.recent.length === 0) {
      grid.innerHTML = `<div class="recent-empty"><svg class="ic"><use href="#i-eye"/></svg><span>${t('recent.empty')}</span></div>`;
      return;
    }
    grid.innerHTML = state.recent.map(id => productCard(PRODUCT_MAP[id])).join('');
  }

  /* ---------- Search + results ---------- */
  function norm(s) {
    return String(s || '').toLowerCase()
      .replace(/[أإآ]/g, 'ا').replace(/ة/g, 'ه').replace(/ى/g, 'ي').replace(/[ًٌٍَُِّْ]/g, '');
  }
  function haystack(p) {
    const c = CATEGORY_MAP[p.cat];
    return norm([p.en, p.ar, p.brand, p.sku, p.specEn, p.specAr, c && c.en, c && c.ar, p.id].join(' '));
  }
  function matchProducts(q) {
    if (state.page === 'empty') return [];
    const tokens = norm(q).split(/\s+/).filter(Boolean);
    if (!tokens.length) return [];
    return PRODUCTS.filter(p => { const h = haystack(p); return tokens.every(tok => h.includes(tok)); });
  }
  function renderSuggest(q) {
    const box = $('#suggest');
    const input = $('#searchInput');
    if (!q || !q.trim()) { closeSuggest(); return; }
    if (state.page === 'loading' || state.page === 'error') { closeSuggest(); return; }
    const all = matchProducts(q);
    const items = all.slice(0, 6);
    if (!items.length) {
      box.removeAttribute('role'); box.removeAttribute('aria-label');
      box.innerHTML = `<div class="suggest-empty" role="status">${t('search.suggestEmpty')}</div>`;
      box.hidden = false;
      input.setAttribute('aria-expanded', 'true');
      return;
    }
    box.setAttribute('role', 'listbox');
    box.setAttribute('aria-label', t('search.suggestLabel'));
    box.innerHTML = items.map((p, i) => {
      const st = stockOf(p);
      return `<button type="button" class="suggest-item" role="option" id="sug-${i}" data-suggest="${p.id}">
        <span class="s-thumb" aria-hidden="true">${art(p.art, p.accent)}</span>
        <span class="s-text"><span class="s-name">${esc(pname(p))}</span><span class="s-meta">${esc(p.brand)} · ${esc(catName(p.cat))} · ${esc(t('stock.available', { n: st.avail }))}</span></span>
        <span class="s-price num">${esc(egp(p.price))}</span>
      </button>`;
    }).join('') + `<button type="button" class="suggest-item suggest-all" role="option" id="sug-all" data-suggest-all>${t('search.viewAll')} (${all.length})</button>`;
    box.hidden = false;
    input.setAttribute('aria-expanded', 'true');
  }
  function clearFilter() {
    const hadFocusInside = $('#results').contains(document.activeElement) || document.activeElement === document.body;
    state.filter = null;
    $('#searchInput').value = '';
    closeSuggest();
    $('#results').hidden = true;
    if (hadFocusInside) $('#searchInput').focus();
  }
  function applyFilter(filter, scroll) {
    state.filter = filter;
    closeSuggest();
    renderResults();
    const sub = $('#resultsSub').textContent;
    if (sub) announce(sub);
    if (scroll && state.filter) {
      const el = $('#results');
      if (!el.hidden) {
        focusEl($('#resultsTitle'), true);
        el.scrollIntoView({ behavior: scrollBehavior(), block: 'start' });
      }
    }
  }
  function renderResults() {
    const sec = $('#results'); const grid = $('#resultsGrid');
    const titleEl = $('#resultsTitle'); const subEl = $('#resultsSub');
    if (!state.filter) { sec.hidden = true; return; }
    sec.hidden = false;
    if (state.page === 'loading') {
      titleEl.textContent = t('results.title'); subEl.textContent = t('state.loadingLabel');
      grid.innerHTML = Array.from({ length: 4 }, skCard).join(''); return;
    }
    if (state.page === 'error') {
      titleEl.textContent = t('results.title'); subEl.textContent = t('state.error.body');
      grid.innerHTML = blockNote('error'); return;
    }
    let items = [];
    if (state.filter.type === 'category') {
      const c = state.filter.key;
      items = state.page === 'empty' ? [] : PRODUCTS.filter(p => p.cat === c);
      titleEl.textContent = t('results.titleCategory', { c: catName(c) });
      subEl.textContent = t('results.subCategory', { n: items.length, c: catName(c) });
      if (!items.length) {
        grid.innerHTML = state.page === 'empty' ? blockNote('empty') : `<div class="block-note"><svg class="ic"><use href="#i-box"/></svg><b>${t('state.emptyBlockTitle')}</b><span>${t('state.emptyBlockBody')}</span></div>`;
        return;
      }
    } else {
      const q = state.filter.q || '';
      items = matchProducts(q);
      titleEl.textContent = state.filter.type === 'brand' ? q : t('results.title');
      subEl.textContent = t('results.sub', { n: items.length, q });
      if (!items.length) {
        grid.innerHTML = `<div class="block-note"><svg class="ic"><use href="#i-search"/></svg><b>${esc(t('results.noneTitle', { q }))}</b><span>${t('results.noneBody')}</span><button type="button" class="btn btn-ghost btn-sm" data-clear-search>${t('results.browse')}</button></div>`;
        return;
      }
    }
    grid.innerHTML = items.map(p => productCard(p)).join('');
  }
  function runSearch(q) {
    q = (q || '').trim();
    if (!q) { clearFilter(); return; }
    applyFilter({ type: 'search', q }, true);
  }

  /* ---------- Cart ---------- */
  function resolveItem(item) {
    const idx = item.key.indexOf(':');
    const type = item.key.slice(0, idx); const id = item.key.slice(idx + 1);
    if (type === 'p') {
      const p = PRODUCT_MAP[id]; if (!p) return null;
      const st = stockOf(p);
      return { key: item.key, name: pname(p), meta: `${p.brand} · ${catName(p.cat)}`, price: p.price, art: p.art, accent: p.accent, max: st.avail };
    }
    if (type === 'o') {
      const o = validOffers().find(x => x.id === id); if (!o) return null;
      return { key: item.key, name: lang === 'ar' ? o.ar : o.en, meta: t('offer.kicker'), price: o.offer, art: o.art, accent: o.accent, max: o.avail };
    }
    if (type === 'b') {
      const raw = BUILDS.find(x => x.id === id); if (!raw) return null;
      const b = calcBuild(raw);
      return { key: item.key, name: lang === 'ar' ? raw.ar : raw.en, meta: t('build.kicker'), price: b.total, art: 'pc', accent: 'blue', max: b.avail };
    }
    return null;
  }
  function renderCart() {
    const body = $('#cartBody'); const foot = $('#cartFoot');
    const count = state.cart.reduce((s, c) => s + c.qty, 0);
    $('#cartCount').textContent = count;
    $('#cartBtn').setAttribute('aria-label', count === 1 ? t('cart.countAriaOne') : t('cart.countAria', { n: count }));
    const items = state.cart.map(ci => {
      const r = resolveItem(ci); return r ? { ...r, qty: ci.qty } : null;
    }).filter(Boolean);
    if (!items.length) {
      body.innerHTML = `<div class="cart-empty"><svg class="ic"><use href="#i-cart"/></svg><b>${t('cart.emptyTitle')}</b><p>${t('cart.emptyBody')}</p><button type="button" class="btn btn-primary btn-sm" data-cart-browse>${t('cart.emptyCta')}</button></div>`;
      foot.innerHTML = ''; return;
    }
    body.innerHTML = items.map(it => `<div class="cart-item">
      <div class="ci-thumb">${art(it.art, it.accent)}</div>
      <div>
        <h3>${esc(it.name)}</h3>
        <div class="ci-meta">${esc(it.meta)} · ${esc(t('stock.available', { n: it.max }))}</div>
        <div class="ci-controls">
          <button type="button" class="qty-btn" data-qty="-1" data-key="${it.key}" aria-label="${t('cart.qtyDec')}"><svg class="ic"><use href="#i-minus"/></svg></button>
          <span class="qty-val num">${it.qty}</span>
          <button type="button" class="qty-btn" data-qty="1" data-key="${it.key}" aria-label="${t('cart.qtyInc')}"><svg class="ic"><use href="#i-plus"/></svg></button>
          <button type="button" class="ci-remove" data-remove="${it.key}" aria-label="${esc(t('cart.remove', { name: it.name }))}"><svg class="ic" style="width:15px;height:15px"><use href="#i-trash"/></svg></button>
        </div>
      </div>
      <div class="ci-price">${priceHtml(it.price * it.qty)}<span class="ci-each">${esc(t('cart.each', { p: egp(it.price) }))}</span></div>
    </div>`).join('');
    const subtotal = items.reduce((s, it) => s + it.price * it.qty, 0);
    const subLabel = count === 1 ? t('cart.subtotalOne') : t('cart.subtotal', { n: count });
    foot.innerHTML = `<div class="cart-line"><span>${subLabel}</span><span class="num">${esc(egp(subtotal))}</span></div>
      <div class="cart-line"><span class="muted">${t('cart.shipping')}</span><span class="muted">${t('cart.shippingNote')}</span></div>
      <div class="cart-line total"><span>${t('cart.total')}</span><span class="num">${esc(egp(subtotal))}</span></div>
      <p class="cart-note"><svg class="ic"><use href="#i-shield"/></svg><span>${isSignedIn() ? t('cart.signedNote') : t('cart.guestNote')}</span></p>
      <button type="button" class="btn btn-primary" id="checkoutBtn">${isSignedIn() ? t('cart.checkout') : t('cart.signinCheckout')}</button>
      <button type="button" class="btn btn-ghost cart-secondary" id="cartContinue">${t('cart.continue')}</button>`;
  }
  function openCart() {
    if ($('#cartDrawer').hidden && canFocus(document.activeElement)) state.cartReturn = document.activeElement;
    $('#cartDrawer').hidden = false; $('#scrim').hidden = false;
    $('#cartBtn').setAttribute('aria-expanded', 'true');
    document.body.classList.add('no-scroll');
    renderCart();
    $('#cartClose').focus();
  }
  function closeCart() {
    const wasOpen = !$('#cartDrawer').hidden;
    $('#cartDrawer').hidden = true; $('#scrim').hidden = true;
    $('#cartBtn').setAttribute('aria-expanded', 'false');
    if ($('#modalLayer').hidden) document.body.classList.remove('no-scroll');
    if (wasOpen && $('#modalLayer').hidden) {
      const trigger = canFocus(state.cartReturn) ? state.cartReturn : null;
      state.cartReturn = null;
      if (!focusEl(trigger, true)) focusEl($('#cartBtn'), true);
    }
  }
  function restoreCartFocus(key, delta) {
    const body = $('#cartBody');
    const controls = Array.from(body.querySelectorAll('[data-qty]'));
    let target = null;
    if (key && delta) {
      target = controls.find(b => b.dataset.key === key && b.dataset.qty === delta) || controls.find(b => b.dataset.key === key) || null;
    }
    if (!target) target = controls[0] || body.querySelector('[data-cart-browse]') || $('#cartClose');
    focusEl(target);
  }
  function addProductToCart(id) {
    const p = PRODUCT_MAP[id]; if (!p) return;
    const st = stockOf(p);
    if (st.avail <= 0) { toast(t('stock.soldOut'), 'warn'); return; }
    const key = 'p:' + id; const ex = state.cart.find(c => c.key === key);
    if (ex) {
      if (ex.qty >= st.avail) { toast(t('cart.maxQty'), 'warn'); return; }
      ex.qty++;
    } else state.cart.push({ key, qty: 1 });
    renderCart(); toast(t('cart.added'));
  }
  function addOfferToCart(id) {
    const o = validOffers().find(x => x.id === id);
    if (!o || o.avail <= 0) { toast(t('offers.unavailable'), 'warn'); return; }
    const key = 'o:' + id; const ex = state.cart.find(c => c.key === key);
    if (ex) {
      if (ex.qty >= o.avail) { toast(t('cart.maxQty'), 'warn'); return; }
      ex.qty++;
    } else state.cart.push({ key, qty: 1 });
    renderCart(); toast(t('cart.bundleAdded'));
  }
  function addBuildToCart(id) {
    const raw = BUILDS.find(x => x.id === id); if (!raw) return;
    const b = calcBuild(raw);
    if (b.avail <= 0) { toast(t('builds.unavailable'), 'warn'); return; }
    const key = 'b:' + id; const ex = state.cart.find(c => c.key === key);
    if (ex) {
      if (ex.qty >= b.avail) { toast(t('cart.maxQty'), 'warn'); return; }
      ex.qty++;
    } else state.cart.push({ key, qty: 1 });
    renderCart(); toast(t('cart.buildAdded'));
  }
  function changeQty(key, delta) {
    const ci = state.cart.find(c => c.key === key); if (!ci) return;
    if (delta < 0) {
      if (ci.qty <= 1) { removeCartItem(key); return; }
      ci.qty--; renderCart(); restoreCartFocus(key, '-1'); return;
    }
    const r = resolveItem(ci);
    if (r && ci.qty >= r.max) { toast(t('cart.maxQty'), 'warn'); return; }
    ci.qty++; renderCart(); restoreCartFocus(key, '1');
  }
  function removeCartItem(key) {
    state.cart = state.cart.filter(c => c.key !== key);
    renderCart(); restoreCartFocus(null, null); toast(t('cart.removed'));
  }

  /* ---------- Toast ---------- */
  let toastTimer = null;
  function toast(msg, kind) {
    const region = $('#toast');
    region.innerHTML = `<div class="toast${kind === 'warn' ? ' warn' : ''}"><svg class="ic"><use href="#i-${kind === 'warn' ? 'alert' : 'check'}"/></svg><span>${esc(msg)}</span></div>`;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => { region.innerHTML = ''; }, 2600);
  }

  /* ---------- Modals ---------- */
  function openModal(html, wide) {
    const layer = $('#modalLayer'); const modal = $('.modal', layer);
    const modalWasOpen = !layer.hidden;
    const drawerOpen = !$('#cartDrawer').hidden;
    const prev = document.activeElement;
    if (!modalWasOpen && !drawerOpen && canFocus(prev)) state.lastFocus = prev;
    $('#modalBody').innerHTML = html;
    modal.classList.toggle('wide', !!wide);
    if (modal.querySelector('#modalTitle')) modal.setAttribute('aria-labelledby', 'modalTitle');
    else modal.removeAttribute('aria-labelledby');
    layer.hidden = false;
    document.body.classList.add('no-scroll');
    const first = modal.querySelector('[data-autofocus]') || modal.querySelector('input, select, button:not([data-close-modal])') || modal;
    setTimeout(() => { try { first.focus(); } catch (e) {} }, 20);
  }
  function closeModal() {
    const layer = $('#modalLayer');
    if (layer.hidden) return;
    const modal = $('.modal', layer);
    layer.hidden = true;
    modal.removeAttribute('aria-labelledby');
    $('#modalBody').innerHTML = '';
    const drawerOpen = !$('#cartDrawer').hidden;
    if (!drawerOpen) document.body.classList.remove('no-scroll');
    const target = drawerOpen ? $('#cartClose') : state.lastFocus;
    state.lastFocus = null;
    if (!focusEl(target, true)) focusEl($('#cartBtn'), true);
  }
  function stepsHtml() {
    return `<div class="inline-note" style="flex-direction:column;gap:6px;align-items:stretch">
      <strong style="font-size:.75rem;color:var(--ink)">${t('gateStepsTitle')}</strong>
      <ol class="steps"><li>${t('gateStep1')}</li><li>${t('gateStep2')}</li><li>${t('gateStep3')}</li></ol>
    </div>`;
  }
  function openAuth(reason) {
    state.authReason = reason || 'account';
    const r = state.authReason;
    const titleKey = r === 'checkout' ? 'auth.titleCheckout' : r === 'b2b' ? 'auth.titleB2b' : 'auth.title';
    const leadKey = r === 'checkout' ? 'auth.reasonCheckout' : r === 'b2b' ? 'auth.reasonB2b' : 'auth.lead';
    openModal(`<h2 id="modalTitle">${t(titleKey)}</h2>
      <p class="lead">${t(leadKey)}</p>
      <form id="authForm" novalidate>
        <div class="field"><label for="authName">${t('auth.name')}</label><input id="authName" name="name" type="text" placeholder="${esc(t('auth.namePh'))}" autocomplete="name"></div>
        <div class="field"><label for="authEmail">${t('auth.email')}</label><input id="authEmail" name="email" type="email" placeholder="${esc(t('auth.emailPh'))}" autocomplete="email" required aria-required="true" data-autofocus></div>
        <div class="field"><label for="authPass">${t('auth.password')}</label><input id="authPass" name="password" type="password" placeholder="${esc(t('auth.passwordPh'))}" autocomplete="current-password" required aria-required="true"></div>
        <div class="dialog-error" id="authError" role="alert"></div>
        <div class="modal-actions"><button type="submit" class="btn btn-primary" id="authSubmit">${t('auth.submit')}</button><button type="button" class="btn btn-ghost" data-close-modal>${t('auth.cancel')}</button></div>
      </form>
      <div class="inline-note"><svg class="ic"><use href="#i-shield"/></svg><span>${t('auth.demoNote')}</span></div>`);
  }
  function openAccount() {
    if (!isSignedIn()) { openAuth('account'); return; }
    const biz = state.account === 'b2b';
    openModal(`<h2 id="modalTitle">${t('account.title')}</h2>
      <p class="lead">${t(biz ? 'account.business' : 'account.individual')} · <span class="num">${t('account.email')}</span></p>
      <div class="inline-note"><svg class="ic"><use href="#i-box"/></svg><span>${t('account.note')}</span></div>
      <div class="modal-actions">
        <button type="button" class="btn btn-primary" data-action="account-b2b">${t('account.b2b')}</button>
        <button type="button" class="btn btn-ghost" data-action="account-orders">${t('account.orders')}</button>
      </div>
      <div class="modal-actions" style="margin-top:8px">
        <button type="button" class="btn btn-ghost" data-action="signout">${t('account.signout')}</button>
        <button type="button" class="btn btn-ghost" data-close-modal>${t('close')}</button>
      </div>`);
  }
  function openB2B() {
    if (state.account === 'guest') {
      openModal(`<h2 id="modalTitle">${t('guestTitle')}</h2>
        <p class="lead">${t('guestBody')}</p>
        ${stepsHtml()}
        <div class="inline-note"><svg class="ic"><use href="#i-user"/></svg><span>${t('gateStatus')}</span></div>
        <div class="modal-actions"><button type="button" class="btn btn-primary" data-action="b2b-signin">${t('signinCta')}</button><button type="button" class="btn btn-ghost" data-close-modal>${t('close')}</button></div>`);
    } else if (state.account === 'signedin') {
      openModal(`<h2 id="modalTitle">${t('gateTitle')}</h2>
        <p class="lead">${t('gateBody')}</p>
        ${stepsHtml()}
        <div class="inline-note warn"><svg class="ic"><use href="#i-shield"/></svg><span>${t('gateStatus')}</span></div>
        <div class="modal-actions"><button type="button" class="btn btn-primary" data-action="demo-b2b">${t('gateDemo')}</button><button type="button" class="btn btn-ghost" data-close-modal>${t('close')}</button></div>`);
    } else {
      openModal(`<h2 id="modalTitle">${t('approvedTitle')}</h2>
        <p class="lead">${t('approvedBody')}</p>
        <div class="inline-note"><svg class="ic"><use href="#i-check"/></svg><span>${t('approvedBadge')} · ${t('approvedOutOfScope')}</span></div>
        <div class="modal-actions"><button type="button" class="btn btn-primary" data-close-modal>${t('close')}</button></div>`);
    }
  }
  function openSupport() {
    openModal(`<h2 id="modalTitle">${t('support.title')}</h2>
      <p class="lead">${t('support.body')}</p>
      <div class="inline-note"><svg class="ic"><use href="#i-truck"/></svg><span>${t('support.hours')}</span></div>
      <div class="inline-note"><svg class="ic"><use href="#i-shield"/></svg><span>${t('support.returns')}</span></div>
      <div class="modal-actions"><button type="button" class="btn btn-primary" data-close-modal>${t('support.close')}</button></div>`);
  }
  function openScope(title, body) {
    openModal(`<h2 id="modalTitle">${esc(title)}</h2>
      <p class="lead">${esc(body)}</p>
      <div class="modal-actions"><button type="button" class="btn btn-primary" data-close-modal>${t('close')}</button></div>`);
  }
  function openCheckoutScope() {
    openModal(`<h2 id="modalTitle">${t('cart.scopeTitle')}</h2>
      <p class="lead">${t('cart.scopeBody')}</p>
      <div class="modal-actions"><button type="button" class="btn btn-primary" data-action="reopen-cart">${t('cart.scopeBack')}</button><button type="button" class="btn btn-ghost" data-close-modal>${t('close')}</button></div>`);
  }
  function addRecent(id) {
    state.recent = [id, ...state.recent.filter(x => x !== id)].slice(0, 4);
    renderRecent();
  }
  function openQuickView(id) {
    const p = PRODUCT_MAP[id]; if (!p) return;
    addRecent(id);
    const st = stockOf(p);
    const maxAvail = Math.max(1, ...st.rows.map(r => r.avail));
    const rows = st.rows.map(r => {
      const isFirst = r.key === st.fulfilling;
      const pct = Math.round((r.avail / maxAvail) * 100);
      return `<div class="qv-wh${r.avail <= 0 ? ' zero' : ''}">
        <span class="wh-name">${esc(r.name)}${isFirst ? `<span class="first-tag">${t('stock.fulfilling')}</span>` : ''}</span>
        <span class="wh-nums">${esc(t('stock.available', { n: r.avail }))} · ${esc(t('stock.reserved', { n: r.res }))}</span>
        <span class="wh-bar"><i style="width:${pct}%"></i></span>
        ${r.avail <= 0 ? `<span class="wh-status">${t('stock.noStock')}</span>` : ''}
      </div>`;
    }).join('');
    const out = st.avail <= 0;
    openModal(`
      <div class="qv-grid">
        <div class="qv-art">${art(p.art, p.accent)}</div>
        <div>
          <h2 class="qv-title" id="modalTitle">${esc(pname(p))}</h2>
          <div class="qv-brand">${esc(p.brand)} · ${esc(catName(p.cat))} · ${t('product.synthetic')}</div>
          <p class="qv-spec">${esc(pspec(p))}</p>
          <div class="qv-price">${priceHtml(p.price)}</div>
          <div class="qv-stock">
            <div class="qv-stock-head"><span>${t('stock.warehouseTitle')}</span><span>${t('stock.totalAvail')}: <b class="num">${st.avail}</b> · ${t('stock.totalRes')}: <b class="num">${st.res}</b></span></div>
            ${rows}
          </div>
        </div>
      </div>
      <div class="qv-foot">
        <button type="button" class="btn btn-primary" data-add-product="${p.id}" data-close-after${out ? ' disabled' : ''}>${out ? t('product.soldout') : t('product.addToCart')}</button>
        <button type="button" class="btn btn-ghost" data-close-modal>${t('close')}</button>
      </div>
      <p class="qv-disclaimer">${t('product.qtyResHint')}<br>${t('product.sku')}: <span class="num">${esc(p.sku)}</span> · ${t('product.shipsValue')} · ${t('product.demoNote')}</p>`, true);
  }

  /* ---------- Language / theme / global rendering ---------- */
  let theme = 'light';
  function applyThemeUI() {
    document.documentElement.setAttribute('data-theme', theme);
    const target = theme === 'dark' ? 'light' : 'dark';
    const targetName = t(target === 'dark' ? 'theme.dark' : 'theme.light');
    const actionLabel = t(target === 'dark' ? 'theme.toDark' : 'theme.toLight');
    const btn = $('#themeBtn');
    if (btn) { btn.setAttribute('aria-label', actionLabel); btn.setAttribute('title', actionLabel); }
    const label = $('#themeLabel'); if (label) label.textContent = targetName;
    const menuVal = $('#menuThemeVal'); if (menuVal) menuVal.textContent = targetName;
    const meta = document.querySelector('meta[name="theme-color"]');
    if (meta) meta.setAttribute('content', theme === 'dark' ? '#0e0c0b' : '#171512');
    $$('#protoPanel [data-theme-opt]').forEach(b => b.classList.toggle('on', b.dataset.themeOpt === theme));
  }
  function setTheme(next) {
    theme = next === 'dark' ? 'dark' : 'light';
    state.theme = theme;
    applyThemeUI();
    try { localStorage.setItem('heg-theme', theme); } catch (e) { /* file:// storage may be unavailable */ }
  }
  function applyI18n() {
    document.documentElement.lang = lang;
    document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
    document.title = lang === 'ar' ? 'HardwareEG — قطع الكمبيوتر توصلك في كل مصر' : 'HardwareEG — Computer parts, delivered across Egypt';
    $$('[data-i18n]').forEach(el => { el.textContent = t(el.getAttribute('data-i18n')); });
    $$('[data-i18n-attr]').forEach(el => {
      el.getAttribute('data-i18n-attr').split(',').forEach(pair => {
        const i = pair.indexOf(':'); if (i < 0) return;
        el.setAttribute(pair.slice(0, i).trim(), t(pair.slice(i + 1).trim()));
      });
    });
    $('#langLabel').textContent = lang === 'en' ? 'العربية' : 'English';
    $('#langBtn').setAttribute('aria-label', t('lang.switch'));
    $('#footLangBtn').textContent = t('footer.langLabel');
    const acctLabel = isSignedIn() ? t('nav.signedin') : t('nav.signin');
    $('#accountLabel').textContent = acctLabel;
    $('#accountBtn').setAttribute('aria-label', acctLabel);
    $('#footSignin').textContent = isSignedIn() ? t('nav.account') : t('nav.signin');
    $('#menuBtn').setAttribute('aria-label', $('#mobileMenu').hidden ? t('nav.menu') : t('nav.menuClose'));
    applyThemeUI();
  }
  function renderProto() {
    $$('#protoPanel [data-state]').forEach(b => b.classList.toggle('on', b.dataset.state === state.page));
    $$('#protoPanel [data-account]').forEach(b => b.classList.toggle('on', b.dataset.account === state.account));
    $$('#protoPanel [data-lang]').forEach(b => b.classList.toggle('on', b.dataset.lang === lang));
    $$('#protoPanel [data-theme-opt]').forEach(b => b.classList.toggle('on', b.dataset.themeOpt === theme));
  }
  function renderAll() {
    applyI18n();
    closeSuggest();
    $('#errorBanner').hidden = state.page !== 'error';
    $('#main').setAttribute('aria-busy', state.page === 'loading' ? 'true' : 'false');
    renderHero();
    renderCategories();
    renderShelf('#bestGrid', BEST_SELLERS, { ranked: true });
    renderShelf('#featGrid', FEATURED, {});
    renderShelf('#newGrid', NEW_ARRIVALS, { isNew: true });
    renderOffers();
    renderBuilds();
    renderBrands();
    renderRecent();
    renderCart();
    renderResults();
    renderProto();
  }
  let loadTimer = null;
  function setPageState(p) {
    clearTimeout(loadTimer);
    state.page = p;
    renderAll();
  }
  function retryLoad() {
    clearTimeout(loadTimer);
    state.page = 'loading'; renderAll();
    loadTimer = setTimeout(() => { state.page = 'loaded'; renderAll(); }, 650);
  }
  function setLang(l) {
    if (l !== 'ar' && l !== 'en') return;
    if (l === lang) return;
    if (!$('#modalLayer').hidden) closeModal();
    state.lang = l; lang = l;
    if (l === 'ar') $('#searchInput').setAttribute('dir', 'rtl'); else $('#searchInput').removeAttribute('dir');
    renderAll();
    try {
      const url = new URL(location.href);
      if (l === 'ar') url.searchParams.set('lang', 'ar'); else url.searchParams.delete('lang');
      history.replaceState(null, '', url.toString());
    } catch (e) { /* file:// may refuse URL updates */ }
  }
  function scrollToId(id) {
    const el = document.getElementById(id);
    if (el) el.scrollIntoView({ behavior: scrollBehavior(), block: 'start' });
  }
  function closeMobileMenu(restore) {
    const m = $('#mobileMenu');
    if (m.hidden) return;
    const hadFocus = m.contains(document.activeElement);
    m.hidden = true;
    $('#menuBtn').setAttribute('aria-expanded', 'false');
    $('#menuBtn').setAttribute('aria-label', t('nav.menu'));
    if (restore !== false && hadFocus) focusEl($('#menuBtn'), true);
  }
  function toggleMobileMenu() {
    const m = $('#mobileMenu'); const open = m.hidden;
    m.hidden = !open;
    $('#menuBtn').setAttribute('aria-expanded', String(open));
    $('#menuBtn').setAttribute('aria-label', open ? t('nav.menuClose') : t('nav.menu'));
  }
  function handleNav(name) {
    closeMobileMenu();
    if (name === 'b2b') { openB2B(); return; }
    if (name === 'support') { openSupport(); return; }
    scrollToId(name);
  }
  function openCategory(key) {
    $('#searchInput').value = '';
    applyFilter({ type: 'category', key }, true);
  }
  function trapFocus(e, container) {
    const f = $$('button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])', container).filter(el => el.offsetParent !== null);
    if (!f.length) return;
    const first = f[0]; const last = f[f.length - 1]; const active = document.activeElement;
    if (!container.contains(active) || active === container) { e.preventDefault(); first.focus(); return; }
    if (e.shiftKey && active === first) { e.preventDefault(); last.focus(); }
    else if (!e.shiftKey && active === last) { e.preventDefault(); first.focus(); }
  }

  /* ---------- Events ---------- */
  function clearFieldError(el) {
    if (!el) return;
    el.removeAttribute('aria-invalid');
    el.removeAttribute('aria-describedby');
    el.removeAttribute('aria-errormessage');
  }
  function setFieldError(el, hasError) {
    if (!el) return;
    if (hasError) {
      el.setAttribute('aria-invalid', 'true');
      el.setAttribute('aria-describedby', 'authError');
      el.setAttribute('aria-errormessage', 'authError');
    } else clearFieldError(el);
  }
  function handleAuthSubmit() {
    const emailEl = $('#authEmail'); const passEl = $('#authPass'); const errEl = $('#authError');
    if (!emailEl || !passEl) return;
    const email = emailEl.value.trim(); const pass = passEl.value;
    const emailOk = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
    const passOk = pass.length > 0;
    if (!emailOk || !passOk) {
      errEl.textContent = t('auth.error');
      setFieldError(emailEl, !emailOk);
      setFieldError(passEl, !passOk);
      (emailOk ? passEl : emailEl).focus();
      return;
    }
    errEl.textContent = '';
    clearFieldError(emailEl); clearFieldError(passEl);
    const btn = $('#authSubmit'); btn.disabled = true; btn.textContent = t('auth.submitting');
    const reason = state.authReason;
    setTimeout(() => {
      state.account = 'signedin';
      closeModal();
      renderAll();
      toast(t('auth.welcome'));
      if (reason === 'checkout') openCart();
      else if (reason === 'b2b') openB2B();
      else openAccount();
    }, 420);
  }

  document.addEventListener('click', e => {
    const tgt = e.target;
    if (!(tgt instanceof Element)) return;

    // Proto bar controls (highest layer, works even over modals)
    const protoToggle = tgt.closest('#protoToggle');
    if (protoToggle) {
      const panel = $('#protoPanel'); const open = panel.hidden;
      panel.hidden = !open; state.protoOpen = open;
      protoToggle.setAttribute('aria-expanded', String(open));
      return;
    }
    const stateBtn = tgt.closest('#protoPanel [data-state]');
    if (stateBtn) { setPageState(stateBtn.dataset.state); return; }
    const acctBtn = tgt.closest('#protoPanel [data-account]');
    if (acctBtn) {
      if (!$('#modalLayer').hidden) closeModal();
      state.account = acctBtn.dataset.account; renderAll(); return;
    }
    const langBtn = tgt.closest('#protoPanel [data-lang]');
    if (langBtn) { setLang(langBtn.dataset.lang); return; }
    const themeOpt = tgt.closest('#protoPanel [data-theme-opt]');
    if (themeOpt) { setTheme(themeOpt.dataset.themeOpt); return; }

    // Modal close / overlay
    const closeEl = tgt.closest('[data-close-modal]');
    if (closeEl) { closeModal(); return; }

    // Modal actions
    const actionEl = tgt.closest('[data-action]');
    if (actionEl) {
      const a = actionEl.dataset.action;
      if (a === 'b2b-signin') { openAuth('b2b'); }
      else if (a === 'demo-b2b') { state.account = 'b2b'; renderAll(); openB2B(); }
      else if (a === 'account-b2b') { openB2B(); }
      else if (a === 'account-orders') { openScope(t('account.orders'), t('account.ordersNote')); }
      else if (a === 'signout') { state.account = 'guest'; closeModal(); renderAll(); toast(t('account.signedout')); }
      else if (a === 'reopen-cart') { closeModal(); openCart(); }
      return;
    }

    // Retry
    if (tgt.closest('#retryBtn') || tgt.closest('[data-retry]')) { retryLoad(); return; }

    // Language toggles
    if (tgt.closest('#langBtn') || tgt.closest('#footLangBtn')) { setLang(lang === 'en' ? 'ar' : 'en'); return; }

    // Theme toggles
    if (tgt.closest('#themeBtn') || tgt.closest('[data-theme-toggle]')) { setTheme(theme === 'dark' ? 'light' : 'dark'); return; }

    // Mobile menu
    if (tgt.closest('#menuBtn')) { toggleMobileMenu(); return; }

    // Navigation
    const navEl = tgt.closest('[data-nav]');
    if (navEl) { handleNav(navEl.dataset.nav); return; }

    // Search suggestions
    const sugg = tgt.closest('[data-suggest]');
    if (sugg) { closeSuggest(); openQuickView(sugg.dataset.suggest); state.lastFocus = $('#searchInput'); return; }
    if (tgt.closest('[data-suggest-all]')) { closeSuggest(); runSearch($('#searchInput').value); return; }

    // Categories, brands, clear search
    const catEl = tgt.closest('[data-cat]');
    if (catEl) { openCategory(catEl.dataset.cat); return; }
    const brandEl = tgt.closest('[data-brand]');
    if (brandEl) { $('#searchInput').value = brandEl.dataset.brand; runSearch(brandEl.dataset.brand); return; }
    if (tgt.closest('#clearSearch') || tgt.closest('[data-clear-search]')) { clearFilter(); return; }

    // View part
    const viewEl = tgt.closest('[data-view]');
    if (viewEl) { openQuickView(viewEl.dataset.view); return; }

    // Add to cart
    const addP = tgt.closest('[data-add-product]');
    if (addP) {
      addProductToCart(addP.dataset.addProduct);
      if (addP.hasAttribute('data-close-after') && !$('#modalLayer').hidden) closeModal();
      return;
    }
    const addO = tgt.closest('[data-add-offer]');
    if (addO) { addOfferToCart(addO.dataset.addOffer); return; }
    const addB = tgt.closest('[data-add-build]');
    if (addB) { addBuildToCart(addB.dataset.addBuild); return; }

    // Cart controls
    const qtyEl = tgt.closest('[data-qty]');
    if (qtyEl) { changeQty(qtyEl.dataset.key, Number(qtyEl.dataset.qty)); return; }
    const remEl = tgt.closest('[data-remove]');
    if (remEl) { removeCartItem(remEl.dataset.remove); return; }
    if (tgt.closest('#checkoutBtn')) {
      if (!isSignedIn()) { closeCart(); openAuth('checkout'); }
      else { closeCart(); openCheckoutScope(); }
      return;
    }
    if (tgt.closest('#cartContinue')) { closeCart(); return; }
    if (tgt.closest('[data-cart-browse]')) { closeCart(); scrollToId('categories'); return; }
    if (tgt.closest('#cartClose') || tgt.closest('#scrim')) { closeCart(); return; }

    // Header actions
    if (tgt.closest('#accountBtn') || tgt.closest('#footSignin')) {
      if (isSignedIn()) openAccount(); else openAuth('account');
      return;
    }
    if (tgt.closest('#cartBtn') || tgt.closest('#footCart')) { openCart(); return; }
    if (tgt.closest('#heroShop')) { scrollToId('categories'); return; }
    if (tgt.closest('#heroBuild')) { scrollToId('builds'); return; }
    if (tgt.closest('#clearRecent')) { state.recent = []; renderRecent(); return; }

    // Click outside suggestions closes them
    if (!tgt.closest('.nav-search') && !$('#suggest').hidden) closeSuggest();
  });

  document.addEventListener('submit', e => {
    if (e.target.id === 'searchForm') {
      e.preventDefault();
      closeSuggest();
      runSearch($('#searchInput').value);
    } else if (e.target.id === 'authForm') {
      e.preventDefault();
      handleAuthSubmit();
    }
  });

  document.addEventListener('input', e => {
    if (e.target && e.target.id === 'searchInput') {
      const v = e.target.value;
      renderSuggest(v);
      if (!v.trim() && state.filter && state.filter.type === 'search') {
        state.filter = null; $('#results').hidden = true;
      }
    } else if (e.target && (e.target.id === 'authEmail' || e.target.id === 'authPass')) {
      if (e.target.getAttribute('aria-invalid') === 'true') clearFieldError(e.target);
      const err = $('#authError'); const form = $('#authForm');
      if (err && form && !form.querySelector('[aria-invalid="true"]')) err.textContent = '';
    }
  });

  document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
      if (!$('#modalLayer').hidden) { closeModal(); return; }
      if (!$('#suggest').hidden) { closeSuggest(); $('#searchInput').focus(); return; }
      if (!$('#mobileMenu').hidden) { closeMobileMenu(); return; }
      if (!$('#cartDrawer').hidden) { closeCart(); return; }
    }
    if (e.key === 'Tab') {
      if (!$('#modalLayer').hidden) trapFocus(e, $('.modal'));
      else if (!$('#cartDrawer').hidden) trapFocus(e, $('#cartDrawer'));
      return;
    }
    if (!$('#suggest').hidden && (e.key === 'ArrowDown' || e.key === 'ArrowUp')) {
      const items = $$('#suggest .suggest-item');
      const active = document.activeElement;
      const idx = items.indexOf(active);
      const onInput = e.target && e.target.id === 'searchInput';
      if (e.key === 'ArrowDown') {
        if (onInput && items[0]) { e.preventDefault(); items[0].focus(); }
        else if (idx >= 0 && idx < items.length - 1) { e.preventDefault(); items[idx + 1].focus(); }
      } else if (idx > 0) { e.preventDefault(); items[idx - 1].focus(); }
      else if (idx === 0 || onInput) { e.preventDefault(); $('#searchInput').focus(); }
    }
  });

  /* ---------- Init ---------- */
  (function init() {
    lang = state.lang;
    try {
      const p = new URLSearchParams(location.search);
      if (p.get('lang') === 'ar') { state.lang = 'ar'; lang = 'ar'; }
      if (['loaded', 'loading', 'empty', 'error'].includes(p.get('state'))) state.page = p.get('state');
      if (['guest', 'signedin', 'b2b'].includes(p.get('account'))) state.account = p.get('account');
      if (p.get('theme') === 'dark' || p.get('theme') === 'light') document.documentElement.setAttribute('data-theme', p.get('theme'));
    } catch (e) { /* ignore */ }
    theme = document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
    state.theme = theme;
    if (lang === 'ar') $('#searchInput').setAttribute('dir', 'rtl');
    renderAll();
  })();
})();
