/* HardwareEG customer registration & sign-in prototype — synthetic demo data only.
   Flow, states and API copy follow specs/001-customer-registration-sign-in/contracts/ui-flows.md */
(function () {
  'use strict';

  /* ---------- i18n ---------- */
  const I18N = {
    en: {
      skip: 'Skip to account form',
      announce: 'Secure account access · Prices in EGP · Egypt only',
      'lang.switch': 'Switch language to Arabic',
      'logo.aria': 'HardwareEG storefront',
      'nav.back': 'Back to storefront',
      'theme.dark': 'Dark', 'theme.light': 'Light',
      'theme.toDark': 'Switch to dark mode', 'theme.toLight': 'Switch to light mode',
      'footer.demo': 'Synthetic demo prototype · no real account, email or code is sent.',
      'footer.brand': 'HardwareEG', 'footer.version': 'Prototype v1 · Registration & sign-in',
      'proto.label': 'Prototype controls', 'proto.screen': 'Screen', 'proto.state': 'State',
      'proto.session': 'Session', 'proto.phone': 'Phone', 'proto.lang': 'Lang', 'proto.theme': 'Theme', 'proto.viewport': 'Viewport',
      'proto.note': 'Synthetic demo data. Switch screens, per-screen states, session, phone status, language, theme and viewport width (including 320px).',
      'proto.sessionGuest': 'Guest', 'proto.sessionSignedin': 'Signed in',
      'proto.phoneNo': 'No phone', 'proto.phoneYes': 'Has phone',
      'proto.langEn': 'EN', 'proto.langAr': 'العربية',
      'proto.themeLight': 'Light', 'proto.themeDark': 'Dark',
      'proto.viewportNarrow': '320', 'proto.viewportMobile': 'Mobile', 'proto.viewportTablet': 'Tablet', 'proto.viewportDesktop': 'Desktop',
      'screen.register': 'Register', 'screen.verifyEmail': 'Verify email', 'screen.signIn': 'Sign in',
      'screen.verifySignIn': 'Sign-in code', 'screen.forgot': 'Forgot password', 'screen.reset': 'Reset password',
      'screen.account': 'Account', 'screen.checkout': 'Checkout gate',
      'state.default': 'Default', 'state.loading': 'Loading', 'state.validation': 'Validation errors',
      'state.emailInUse': 'Email in use', 'state.rateLimited': 'Rate limited', 'state.deliveryFailed': 'Delivery failed', 'state.networkError': 'Network error',
      'state.invalid': 'Invalid code', 'state.expired': 'Expired code', 'state.locked': 'Locked code',
      'state.resendLoading': 'Resend loading', 'state.resendRateLimited': 'Resend rate-limited',
      'state.invalidCredentials': 'Invalid credentials', 'state.googleLoading': 'Google redirecting',
      'state.googleCancelled': 'Google cancelled', 'state.googleFailed': 'Google failed', 'state.googleUnverified': 'Google unverified email',
      'state.sessionExpired': 'Session expired', 'state.success': 'Success',
      'state.policyError': 'Password policy errors', 'state.invalidCode': 'Invalid code', 'state.expiredCode': 'Expired code', 'state.lockedCode': 'Locked code',
      'state.authenticated': 'Authenticated', 'state.signedOut': 'Signed out',
      'state.blocked': 'Guest blocked', 'state.phoneRequired': 'Phone required', 'state.allowed': 'Allowed', 'state.checking': 'Checking eligibility',

      'ctx.title': 'The parts counter, now with your account.',
      'ctx.lede': "Sign in to save your cart, finish checkout and follow your orders. Guests can still browse and build a cart — an account is only required when you're ready to order.",
      'ctx.welcomeAria': 'Welcome to HardwareEG',
      'ctx.welcomeTag': 'Welcome',
      'ctx.welcomeTitle': 'All the PC hardware and parts you need, in one place.',
      'ctx.welcomeBody': 'Welcome to HardwareEG — from essential components to the finishing touches, find what your build needs in one store.',
      'ctx.factPrice': 'Prices in EGP, shown before any buy decision',
      'ctx.factStock': 'Stock is tracked per warehouse — Available vs Reserved, Cairo fulfilled first',
      'ctx.factReturns': 'Manufacturing-defect returns: 15 days, reviewed by support',
      'ctx.factPay': 'Checkout requires an account. Guests browse and fill a cart freely.',
      'ctx.foot': 'HardwareEG demo · No real emails or codes are sent from this prototype.',

      'form.showPw': 'Show password', 'form.hidePw': 'Hide password',
      'field.name': 'Full name', 'field.namePh': 'Nour Hassan',
      'field.email': 'Email', 'field.emailPh': 'name@example.com',
      'field.password': 'Password', 'field.passwordPh': 'Enter a password',
      'field.newPassword': 'New password', 'field.confirm': 'Confirm password', 'field.confirmPh': 'Re-enter your new password',
      'field.code': '6-digit code', 'field.codePh': '000000',
      'err.nameReq': 'Enter your full name.',
      'err.emailReq': 'Enter your email address.',
      'err.emailFmt': 'Enter a valid email address, like name@example.com.',
      'err.pwReq': 'Enter a password.',
      'err.pwMin': 'Password must be at least 8 characters.',
      'err.confirmReq': 'Re-enter your new password.',
      'err.confirmMatch': "Passwords don't match.",
      'err.codeReq': 'Enter the 6-digit code from your email.',
      'err.codeFmt': 'The code must be 6 digits.',
      'err.fixTitle': 'Check the highlighted fields',
      'err.generic': 'Something went wrong. Please try again.',

      'reg.title': 'Create your account',
      'reg.lede': "Register with your name, email and password. We'll email you a 6-digit code to confirm your address.",
      'reg.pwHint': 'Use 8 or more characters.',
      'reg.submit': 'Create account', 'reg.submitting': 'Creating account…',
      'reg.phoneNote': "No phone number needed yet. You can add one to your account later — it's required before you place an order.",
      'reg.or': 'or', 'reg.google': 'Continue with Google',
      'reg.googleNote': 'No email code needed when you use Google.',
      'reg.have': 'Already have an account?', 'reg.signin': 'Sign in',
      'reg.emailInUseTitle': 'This email is already registered',
      'reg.emailInUseBody': "No new account was created. Sign in with this email, or recover your password if you can't get in.",
      'reg.rateTitle': 'Too many attempts',
      'reg.rateBody': "You've requested codes too many times. Wait about 15 minutes, then try again. No account was created.",
      'reg.deliveryTitle': "We couldn't send the verification email",
      'reg.deliveryBody': "Your registration is saved but not active. Check the address and try sending the code again.",
      'reg.deliveryRetry': 'Retry sending code',
      'reg.networkTitle': 'Connection problem',
      'reg.networkBody': "We couldn't reach the server. Check your connection and try again.",
      'reg.retry': 'Try again',
      'reg.loadingNote': 'Creating your account and sending the code…',
      'reg.emailInUseSignin': 'Sign in', 'reg.emailInUseForgot': 'Forgot password',

      'ver.title': 'Check your email',
      'ver.lede': 'We sent a 6-digit code to confirm your email address. Enter it below — the code expires in 10 minutes.',
      'ver.sentTo': 'Code sent to', 'ver.expires': 'Expires in 10 minutes',
      'ver.submit': 'Verify email', 'ver.submitting': 'Verifying…',
      'ver.resend': 'Resend code', 'ver.resending': 'Sending a new code…',
      'ver.change': 'Change email', 'ver.backToRegister': 'Back to registration',
      'ver.successNote': "Email verified. You're signed in — taking you to your account…",
      'ver.invalidTitle': "That code isn't right",
      'ver.invalidBody': 'Check the 6 digits and try again. You have up to 5 attempts per code.',
      'ver.expiredTitle': 'This code has expired',
      'ver.expiredBody': 'Request a new code to finish verifying your email.',
      'ver.expiredRetry': 'Send a new code',
      'ver.lockedTitle': 'Too many wrong attempts',
      'ver.lockedBody': 'This code is locked. Request a new code to continue. Your account stays inactive until your email is verified.',
      'ver.lockedRetry': 'Send a new code',
      'ver.resendRateTitle': 'Please wait before requesting another code',
      'ver.resendRateBody': 'Too many code requests. You can request a new code in about 12 minutes.',
      'ver.resendDeliveryTitle': "We couldn't send a new code",
      'ver.resendDeliveryBody': "The email service didn't respond. Try resending — your pending registration is safe.",
      'ver.resendRetry': 'Retry resend',
      'ver.resentToast': 'A new code is on its way',
      'ver.oldCodeNote': 'Older codes stop working once a new one is sent.',
      'ver.accountNote': "Your account isn't active until this code is confirmed.",

      'si.title': 'Welcome back',
      'si.lede': "Sign in with your email and password. We'll email a 6-digit code as a second step.",
      'si.submit': 'Continue', 'si.submitting': 'Checking details…',
      'si.google': 'Continue with Google', 'si.googleLoading': 'Redirecting to Google…',
      'si.googleNote': 'Google sign-in skips the emailed code.',
      'si.forgot': 'Forgot password?', 'si.noAccount': 'New to HardwareEG?', 'si.create': 'Create account',
      'si.invalidTitle': 'Email or password is incorrect',
      'si.invalidBody': "Check your details and try again. For your security, we don't say which one is wrong.",
      'si.rateTitle': 'Too many sign-in attempts',
      'si.rateBody': 'For your security, sign-in is paused for a short cool-down. Wait about 15 minutes, then try again. No code was sent.',
      'si.googleCancelTitle': 'Google sign-in was cancelled',
      'si.googleCancelBody': "No account or session was created. Try again whenever you're ready.",
      'si.googleFailedTitle': "Google sign-in didn't work",
      'si.googleFailedBody': "We couldn't complete sign-in with Google. No account was created. Try again.",
      'si.googleUnverifiedTitle': "Google didn't confirm your email",
      'si.googleUnverifiedBody': 'Use a Google account with a verified email address. No account was created or accessed.',
      'si.retryGoogle': 'Try Google again',
      'si.sessionExpiredTitle': 'Your session has ended',
      'si.sessionExpiredBody': 'Sign in again to pick up where you left off.',
      'si.returnCheckoutTitle': 'Sign in to continue to checkout',
      'si.returnCheckoutBody': "Your cart is saved. Once you sign in, we'll take you straight back to checkout.",
      'si.passwordResetTitle': 'Password updated',
      'si.passwordResetBody': 'Sign in with your new password to continue.',
      'si.signedOutTitle': "You've been signed out",
      'si.signedOutBody': 'Your session ended on this device. Sign in again to use your account.',
      'si.newCodeTitle': 'Enter your email and password again',
      'si.newCodeBody': 'A new sign-in code needs a fresh password check. You can request one now.',
      'toast.googleSignedIn': 'Signed in with Google (demo)',
      'toast.sessionEnded': 'Your session ended. Sign in again to continue.',

      'vs.title': 'Enter your sign-in code',
      'vs.lede': 'We sent a 6-digit code to your email. Enter it to finish signing in — it expires in 10 minutes.',
      'vs.sentTo': 'Code sent to',
      'vs.submit': 'Sign in', 'vs.submitting': 'Signing in…',
      'vs.resend': 'Get a new code', 'vs.resendNote': 'Issuing a new code requires entering your email and password again.',
      'vs.back': 'Back to sign in',
      'vs.invalidTitle': "That code isn't right",
      'vs.invalidBody': 'Check the 6 digits and try again. You can request a new code if you need one.',
      'vs.expiredTitle': 'This code has expired',
      'vs.expiredBody': 'Request a new code by restarting sign-in with your email and password.',
      'vs.lockedTitle': 'Too many wrong attempts',
      'vs.lockedBody': 'This sign-in code is locked. Restart sign-in to get a new code.',
      'vs.resendRateTitle': 'Too many code requests',
      'vs.resendRateBody': "You've requested codes too many times. Restart sign-in in about 12 minutes.",
      'vs.resendDeliveryTitle': "We couldn't send a new code",
      'vs.resendDeliveryBody': "The email service didn't respond. Restart sign-in to request a new code.",
      'vs.restart': 'Restart sign-in',

      'fp.title': 'Forgot your password?',
      'fp.lede': "Enter your email address and we'll send a 6-digit reset code if the account has an email password.",
      'fp.submit': 'Send reset code', 'fp.submitting': 'Sending…',
      'fp.successTitle': 'Check your email',
      'fp.successBody': "If an account exists for {email}, we've sent a 6-digit reset code. It expires in 10 minutes.",
      'fp.successNote': "For security, this message is the same whether or not an account exists. Google-only accounts receive a reminder to continue with Google.",
      'fp.enterCode': 'Enter reset code', 'fp.back': 'Back to sign in',
      'fp.rateTitle': 'Too many requests',
      'fp.rateBody': 'Wait about 15 minutes before requesting another reset code.',
      'fp.networkTitle': 'Connection problem',
      'fp.networkBody': "We couldn't send the request. Check your connection and try again.",
      'fp.retry': 'Try again',

      'rp.title': 'Set a new password',
      'rp.lede': 'Enter the 6-digit code from your email and choose a new password.',
      'rp.emailLabel': 'Email', 'rp.codeLabel': '6-digit reset code',
      'rp.newPw': 'New password', 'rp.pwHint': 'At least 8 characters.', 'rp.confirm': 'Confirm new password',
      'rp.submit': 'Update password', 'rp.submitting': 'Updating password…',
      'rp.sessionNote': 'Updating your password signs out every active session on all devices.',
      'rp.resend': 'Send a new reset code', 'rp.requestNew': 'Request new code',
      'rp.resendRateTitle': 'Too many reset code requests',
      'rp.resendRateBody': 'Wait about 12 minutes before requesting another code.',
      'rp.back': 'Back to sign in',
      'rp.invalidTitle': "That reset code isn't right",
      'rp.invalidBody': 'Check the 6 digits and try again, or request a new reset code.',
      'rp.expiredTitle': 'This reset code has expired',
      'rp.expiredBody': 'Request a new reset code to set your password.',
      'rp.lockedTitle': 'Too many wrong attempts',
      'rp.lockedBody': 'This reset code is locked. Request a new reset code to continue.',
      'rp.successTitle': 'Password updated',
      'rp.successBody': 'Your password changed and all active sessions were signed out. Sign in with your new password.',
      'rp.goSignin': 'Continue to sign in',
      'rp.resendToast': 'A new reset code is on its way',

      'ac.title': 'Your account',
      'ac.lede': "You're signed in. Refresh the page and you stay signed in; signing out ends this demo session.",
      'ac.individual': 'Individual customer', 'ac.verified': 'Email verified', 'ac.synthetic': 'Synthetic demo account',
      'ac.loadingTitle': 'Checking your session…', 'ac.loadingBody': 'Restoring your signed-in state.',
      'ac.signedOutTitle': "You're signed out",
      'ac.signedOutBody': 'Sign in to see your account. Your session may have ended or you signed out.',
      'ac.signedOutCta': 'Sign in',
      'ac.details': 'Account details', 'ac.fullName': 'Full name', 'ac.email': 'Email',
      'ac.methods': 'Sign-in methods', 'ac.methodEmail': 'Email + password', 'ac.methodGoogle': 'Google',
      'ac.session': 'Session', 'ac.access': 'Access credential', 'ac.accessVal': '15 minutes',
      'ac.accessSub': "Renewed automatically while you're active",
      'ac.refresh': 'Refresh window', 'ac.refreshVal': '30 days rolling', 'ac.refreshSub': 'Rotated on every renewal',
      'ac.cookie': 'Cookies', 'ac.cookieVal': 'HttpOnly · Secure', 'ac.cookieSub': 'Not readable by page scripts',
      'ac.signout': 'Sign out', 'ac.signingOut': 'Signing out…',
      'ac.phone': 'Phone number', 'ac.phoneMissing': 'Not added — required before placing an order',
      'ac.phoneAdded': 'Added (demo)',
      'ac.phoneNote': 'Adding a phone number is part of profile management (Feature 1.2), outside this prototype.',
      'ac.signedOutToast': 'Signed out',

      'ck.title': 'Checkout gate',
      'ck.lede': 'This protected-route demo shows the authentication gate and the phone-number guard before an order can be placed.',
      'ck.cartTitle': 'Demo cart · synthetic data', 'ck.synthetic': 'Synthetic demo amounts',
      'ck.item1': 'GeForce RTX 5070 12GB', 'ck.item1Meta': 'Qty 1 · Ships from Cairo',
      'ck.item2': 'Ryzen 7 9700X', 'ck.item2Meta': 'Qty 1 · Ships from Obour',
      'ck.total': 'Total (2 items)', 'ck.totalVal': 'EGP 46,980',
      'ck.blockedTitle': 'Sign in to continue to checkout',
      'ck.blockedBody': 'Your cart is saved. Guests can browse and fill a cart, but an account is required before an order can be placed.',
      'ck.blockedSignin': 'Sign in to continue', 'ck.blockedRegister': 'Create account',
      'ck.phoneTitle': 'Add a phone number before ordering',
      'ck.phoneBody': "You're signed in, but your account has no phone number yet. Order creation stays blocked until you add one.",
      'ck.phoneNote': 'Adding a phone number is part of profile management (Feature 1.2). For this demo, use “Add phone (demo)” or the Phone toggle in the prototype controls.',
      'ck.addPhone': 'Add phone (demo)',
      'ck.phoneAddedToast': 'Demo phone added: +20 100 000 0000',
      'ck.allowedTitle': "You're ready to check out",
      'ck.allowedBody': 'Your customer session is valid and your account has a phone number. Order creation is allowed to continue.',
      'ck.allowedContinue': 'Continue to checkout',
      'ck.allowedToast': 'This prototype stops at the auth gate — full checkout is Epic 06.',
      'ck.checkingTitle': 'Checking your session and checkout eligibility…',
      'ck.checkingBody': 'Verifying your session and phone number.',
      'ck.account': 'Signed in as', 'ck.gatePill': 'Permission-restricted state',
      'ck.phonePresentLabel': 'Phone on account', 'ck.phoneStatusYes': 'Added (demo)', 'ck.phoneStatusNo': 'Missing',
      'ck.sessionLabel': 'Session', 'ck.sessionActive': 'Active customer session', 'ck.sessionNone': 'Guest — not signed in'
    },
    ar: {
      skip: 'تخطَّ إلى نموذج الحساب',
      announce: 'دخول آمن لحسابك · الأسعار بالجنيه المصري · مصر فقط',
      'lang.switch': 'التبديل إلى الإنجليزية',
      'logo.aria': 'متجر HardwareEG',
      'nav.back': 'ارجع للمتجر',
      'theme.dark': 'ليلي', 'theme.light': 'نهاري',
      'theme.toDark': 'التبديل إلى الوضع الليلي', 'theme.toLight': 'التبديل إلى الوضع النهاري',
      'footer.demo': 'نموذج أولي ببيانات تجريبية اصطناعية · مفيش حساب أو إيميل أو كود حقيقي بيتبعت.',
      'footer.brand': 'HardwareEG', 'footer.version': 'نموذج أولي v1 · التسجيل وتسجيل الدخول',
      'proto.label': 'أدوات النموذج', 'proto.screen': 'الشاشة', 'proto.state': 'الحالة',
      'proto.session': 'الجلسة', 'proto.phone': 'الموبايل', 'proto.lang': 'اللغة', 'proto.theme': 'الثيم', 'proto.viewport': 'العرض',
      'proto.note': 'بيانات تجريبية اصطناعية. بدّل الشاشات والحالات والجلسة والموبايل واللغة والثيم وعرض الشاشة (بما في ذلك 320 بكسل).',
      'proto.sessionGuest': 'زائر', 'proto.sessionSignedin': 'مسجّل دخول',
      'proto.phoneNo': 'من غير موبايل', 'proto.phoneYes': 'معاه موبايل',
      'proto.langEn': 'EN', 'proto.langAr': 'العربية',
      'proto.themeLight': 'نهاري', 'proto.themeDark': 'ليلي',
      'proto.viewportNarrow': '320', 'proto.viewportMobile': 'موبايل', 'proto.viewportTablet': 'تابلت', 'proto.viewportDesktop': 'ديسكتوب',
      'screen.register': 'التسجيل', 'screen.verifyEmail': 'تأكيد الإيميل', 'screen.signIn': 'تسجيل الدخول',
      'screen.verifySignIn': 'كود الدخول', 'screen.forgot': 'نسيت كلمة السر', 'screen.reset': 'تعيين كلمة سر',
      'screen.account': 'الحساب', 'screen.checkout': 'بوابة الدفع',
      'state.default': 'افتراضي', 'state.loading': 'جاري التحميل', 'state.validation': 'أخطاء التحقق',
      'state.emailInUse': 'الإيميل مستخدم', 'state.rateLimited': 'محاولات كتير', 'state.deliveryFailed': 'فشل إرسال الإيميل', 'state.networkError': 'مشكلة اتصال',
      'state.invalid': 'كود غلط', 'state.expired': 'الكود انتهى', 'state.locked': 'الكود مقفول',
      'state.resendLoading': 'إعادة إرسال…', 'state.resendRateLimited': 'إعادة الإرسال محدودة',
      'state.invalidCredentials': 'بيانات غلط', 'state.googleLoading': 'تحويل لـ Google',
      'state.googleCancelled': 'Google اتلغى', 'state.googleFailed': 'Google فشل', 'state.googleUnverified': 'إيميل Google مش مؤكد',
      'state.sessionExpired': 'الجلسة انتهت', 'state.success': 'نجاح',
      'state.policyError': 'سياسة كلمة السر', 'state.invalidCode': 'كود غلط', 'state.expiredCode': 'الكود انتهى', 'state.lockedCode': 'الكود مقفول',
      'state.authenticated': 'مسجّل دخول', 'state.signedOut': 'مسجّل خروج',
      'state.blocked': 'محجوب للزوار', 'state.phoneRequired': 'مطلوب موبايل', 'state.allowed': 'مسموح', 'state.checking': 'جاري التحقق',

      'ctx.title': 'عدة قطع الكمبيوتر، وبقت بحساب كمان.',
      'ctx.lede': 'سجّل دخولك عشان تحفظ سلتك، تكمّل الدفع وتتابع طلباتك. الزوار يقدروا يتفرجوا ويملوا سلة براحتهم — الحساب مطلوب بس لما تحب تعمل أوردر.',
      'ctx.welcomeAria': 'أهلًا بيك في HardwareEG',
      'ctx.welcomeTag': 'أهلًا بيك',
      'ctx.welcomeTitle': 'كل قطع الكمبيوتر والهاردوير اللي محتاجها في مكان واحد.',
      'ctx.welcomeBody': 'أهلًا بيك في HardwareEG — من الأساسيات لتفاصيل التجميعة، هتلاقي كل اللي تجميعتك محتاجاه.',
      'ctx.factPrice': 'الأسعار بالجنيه المصري وواضحة قبل أي قرار شراء',
      'ctx.factStock': 'المخزون متسجل لكل مخزن — متاح مقابل محجوز، والتوريد من القاهرة الأول',
      'ctx.factReturns': 'إرجاع عيوب الصناعة: خلال 15 يوم بمراجعة الدعم',
      'ctx.factPay': 'الدفع محتاج حساب. الزوار يتفرجوا ويملوا سلة براحتهم.',
      'ctx.foot': 'نموذج HardwareEG التجريبي · مفيش إيميلات أو أكواد حقيقية بتتبعت.',

      'form.showPw': 'إظهار كلمة السر', 'form.hidePw': 'إخفاء كلمة السر',
      'field.name': 'الاسم بالكامل', 'field.namePh': 'نور حسن',
      'field.email': 'الإيميل', 'field.emailPh': 'name@example.com',
      'field.password': 'كلمة السر', 'field.passwordPh': 'اكتب كلمة السر',
      'field.newPassword': 'كلمة السر الجديدة', 'field.confirm': 'تأكيد كلمة السر', 'field.confirmPh': 'اكتب كلمة السر الجديدة تاني',
      'field.code': 'الكود المكوّن من 6 أرقام', 'field.codePh': '000000',
      'err.nameReq': 'اكتب اسمك بالكامل.',
      'err.emailReq': 'اكتب عنوان الإيميل.',
      'err.emailFmt': 'اكتب إيميل صحيح، زي name@example.com.',
      'err.pwReq': 'اكتب كلمة السر.',
      'err.pwMin': 'كلمة السر لازم تكون 8 حروف على الأقل.',
      'err.confirmReq': 'أكّد كلمة السر الجديدة.',
      'err.confirmMatch': 'كلمتين السر مش متطابقتين.',
      'err.codeReq': 'اكتب الكود المكوّن من 6 أرقام اللي وصلك في الإيميل.',
      'err.codeFmt': 'الكود لازم يكون 6 أرقام.',
      'err.fixTitle': 'راجع الخانات المحددة',
      'err.generic': 'حصلت مشكلة. جرّب تاني.',

      'reg.title': 'اعمل حسابك',
      'reg.lede': 'سجّل باسمك وإيميلك وكلمة السر. هنبعتلك كود من 6 أرقام على إيميلك عشان نأكد العنوان.',
      'reg.pwHint': 'استخدم 8 حروف أو أكتر.',
      'reg.submit': 'إنشاء الحساب', 'reg.submitting': 'جاري إنشاء الحساب…',
      'reg.phoneNote': 'مش مطلوب موبايل دلوقتي. تقدر تضيفه لحسابك بعدين — مطلوب قبل إنشاء الأوردر.',
      'reg.or': 'أو', 'reg.google': 'كمّل بحساب Google',
      'reg.googleNote': 'مش هتحتاج كود إيميل لو استخدمت Google.',
      'reg.have': 'عندك حساب بالفعل؟', 'reg.signin': 'سجّل دخولك',
      'reg.emailInUseTitle': 'الإيميل ده متسجل بالفعل',
      'reg.emailInUseBody': 'مفيش حساب جديد اتعمل. سجّل دخولك بالإيميل ده، أو استرجع كلمة السر لو مش قادر تدخل.',
      'reg.rateTitle': 'محاولات كتير',
      'reg.rateBody': 'طلبت أكواد كتير أوي. استنى حوالي 15 دقيقة وجرّب تاني. مفيش حساب اتعمل.',
      'reg.deliveryTitle': 'معرفناش نبعت إيميل التأكيد',
      'reg.deliveryBody': 'تسجيلك محفوظ بس مش مفعّل. راجع العنوان وجرّب تبعت الكود تاني.',
      'reg.deliveryRetry': 'إعادة إرسال الكود',
      'reg.networkTitle': 'مشكلة في الاتصال',
      'reg.networkBody': 'معرفناش نوصل للسيرفر. راجع اتصالك بالإنترنت وجرّب تاني.',
      'reg.retry': 'جرّب تاني',
      'reg.loadingNote': 'جاري إنشاء حسابك وإرسال الكود…',
      'reg.emailInUseSignin': 'سجّل دخولك', 'reg.emailInUseForgot': 'نسيت كلمة السر',

      'ver.title': 'بص على إيميلك',
      'ver.lede': 'بعتنا كود من 6 أرقام لتأكيد إيميلك. اكتبه تحت — الكود بينتهي خلال 10 دقايق.',
      'ver.sentTo': 'الكود اتبعت لـ', 'ver.expires': 'بينتهي خلال 10 دقايق',
      'ver.submit': 'تأكيد الإيميل', 'ver.submitting': 'جاري التأكيد…',
      'ver.resend': 'إعادة إرسال الكود', 'ver.resending': 'جاري إرسال كود جديد…',
      'ver.change': 'تغيير الإيميل', 'ver.backToRegister': 'الرجوع للتسجيل',
      'ver.successNote': 'تم تأكيد الإيميل. سجّلت دخولك — هنوديك على حسابك…',
      'ver.invalidTitle': 'الكود ده مش صح',
      'ver.invalidBody': 'راجع الـ 6 أرقام وجرّب تاني. عندك 5 محاولات لكل كود.',
      'ver.expiredTitle': 'الكود ده انتهى',
      'ver.expiredBody': 'اطلب كود جديد عشان تكمّل تأكيد إيميلك.',
      'ver.expiredRetry': 'ابعت كود جديد',
      'ver.lockedTitle': 'محاولات غلط كتير',
      'ver.lockedBody': 'الكود ده اتقفل. اطلب كود جديد عشان تكمّل. حسابك هيفضل مش مفعّل لحد ما تأكد إيميلك.',
      'ver.lockedRetry': 'ابعت كود جديد',
      'ver.resendRateTitle': 'استنى قبل ما تطلب كود تاني',
      'ver.resendRateBody': 'طلبات الكود كتير. تقدر تطلب كود جديد خلال 12 دقيقة تقريبًا.',
      'ver.resendDeliveryTitle': 'معرفناش نبعت كود جديد',
      'ver.resendDeliveryBody': 'خدمة الإيميل مردّتش. جرّب تبعت تاني — تسجيلك المعلّق محفوظ.',
      'ver.resendRetry': 'إعادة إرسال الكود',
      'ver.resentToast': 'كود جديد في الطريق إليك',
      'ver.oldCodeNote': 'الأكواد القديمة بتتوقف أول ما يتبعت كود جديد.',
      'ver.accountNote': 'حسابك مش هيتفعّل غير لما يتأكد الكود ده.',

      'si.title': 'أهلًا بيك تاني',
      'si.lede': 'سجّل دخولك بالإيميل وكلمة السر. هنبعتلك كود من 6 أرقام على إيميلك كخطوة تانية.',
      'si.submit': 'كمّل', 'si.submitting': 'جاري مراجعة البيانات…',
      'si.google': 'كمّل بحساب Google', 'si.googleLoading': 'جاري التحويل لـ Google…',
      'si.googleNote': 'الدخول بـ Google مش محتاج كود إيميل.',
      'si.forgot': 'نسيت كلمة السر؟', 'si.noAccount': 'أول مرة معانا؟', 'si.create': 'اعمل حساب',
      'si.invalidTitle': 'الإيميل أو كلمة السر غلط',
      'si.invalidBody': 'راجع بياناتك وجرّب تاني. لأمانك، مش هنقول أنهي واحدة الغلط.',
      'si.rateTitle': 'محاولات دخول كتير',
      'si.rateBody': 'لأمانك، الدخول متوقف مؤقتًا لفترة قصيرة. استنى حوالي 15 دقيقة وجرّب تاني. مفيش كود اتبعت.',
      'si.googleCancelTitle': 'تسجيل الدخول بـ Google اتلغى',
      'si.googleCancelBody': 'مفيش حساب أو جلسة اتعملت. جرّب تاني وقت ما تحب.',
      'si.googleFailedTitle': 'الدخول بـ Google مكمّلش',
      'si.googleFailedBody': 'معرفناش نكمّل الدخول بـ Google. مفيش حساب اتعمل. جرّب تاني.',
      'si.googleUnverifiedTitle': 'Google مأكدش إيميلك',
      'si.googleUnverifiedBody': 'استخدم حساب Google بإيميل مؤكد. مفيش حساب اتعمل أو اتفتح.',
      'si.retryGoogle': 'جرّب Google تاني',
      'si.sessionExpiredTitle': 'جلستك انتهت',
      'si.sessionExpiredBody': 'سجّل دخولك تاني عشان تكمّل من حيث ما وقفت.',
      'si.returnCheckoutTitle': 'سجّل دخولك عشان تكمّل الدفع',
      'si.returnCheckoutBody': 'سلتك محفوظة. أول ما تسجّل دخولك هنديك على الدفع على طول.',
      'si.passwordResetTitle': 'كلمة السر اتحدثت',
      'si.passwordResetBody': 'سجّل دخولك بكلمة السر الجديدة عشان تكمّل.',
      'si.signedOutTitle': 'خرجت من حسابك',
      'si.signedOutBody': 'جلستك انتهت على الجهاز ده. سجّل دخولك تاني عشان تستخدم حسابك.',
      'si.newCodeTitle': 'ادخل الإيميل وكلمة السر تاني',
      'si.newCodeBody': 'عشان نبعت كود دخول جديد لازم نتأكد من كلمة السر تاني. تقدر تطلبه دلوقتي.',
      'toast.googleSignedIn': 'سجّلت دخولك بـ Google (تجريبي)',
      'toast.sessionEnded': 'جلستك انتهت. سجّل دخولك تاني عشان تكمّل.',

      'vs.title': 'اكتب كود الدخول',
      'vs.lede': 'بعتنا كود من 6 أرقام على إيميلك. اكتبه عشان تخلّص تسجيل الدخول — بينتهي خلال 10 دقايق.',
      'vs.sentTo': 'الكود اتبعت لـ',
      'vs.submit': 'سجّل دخولك', 'vs.submitting': 'جاري تسجيل الدخول…',
      'vs.resend': 'اطلب كود جديد', 'vs.resendNote': 'عشان يتبعت كود جديد لازم تدخل الإيميل وكلمة السر تاني.',
      'vs.back': 'ارجع لتسجيل الدخول',
      'vs.invalidTitle': 'الكود ده مش صح',
      'vs.invalidBody': 'راجع الـ 6 أرقام وجرّب تاني. تقدر تطلب كود جديد لو محتاج.',
      'vs.expiredTitle': 'الكود ده انتهى',
      'vs.expiredBody': 'اطلب كود جديد عن طريق إعادة تسجيل الدخول بالإيميل وكلمة السر.',
      'vs.lockedTitle': 'محاولات غلط كتير',
      'vs.lockedBody': 'كود الدخول ده اتقفل. ابدأ تسجيل الدخول من الأول عشان يوصلك كود جديد.',
      'vs.resendRateTitle': 'طلبات كود كتير',
      'vs.resendRateBody': 'طلبت أكواد كتير أوي. ابدأ تسجيل الدخول تاني خلال 12 دقيقة تقريبًا.',
      'vs.resendDeliveryTitle': 'معرفناش نبعت كود جديد',
      'vs.resendDeliveryBody': 'خدمة الإيميل مردّتش. ابدأ تسجيل الدخول تاني عشان تطلب كود جديد.',
      'vs.restart': 'ابدأ تسجيل الدخول من الأول',

      'fp.title': 'نسيت كلمة السر؟',
      'fp.lede': 'اكتب إيميلك وهنبعتلك كود من 6 أرقام لإعادة التعيين لو الحساب عنده كلمة سر على الإيميل.',
      'fp.submit': 'إرسال كود إعادة التعيين', 'fp.submitting': 'جاري الإرسال…',
      'fp.successTitle': 'بص على إيميلك',
      'fp.successBody': 'لو فيه حساب بالإيميل {email}، بعتنالك كود من 6 أرقام لإعادة التعيين. بينتهي خلال 10 دقايق.',
      'fp.successNote': 'لأمانك، الرسالة دي نفسها سواء الحساب موجود أو لأ. حسابات Google بس هيوصّلها تذكير إنها تكمّل بـ Google.',
      'fp.enterCode': 'اكتب كود إعادة التعيين', 'fp.back': 'ارجع لتسجيل الدخول',
      'fp.rateTitle': 'طلبات كتير',
      'fp.rateBody': 'استنى حوالي 15 دقيقة قبل ما تطلب كود إعادة تعيين تاني.',
      'fp.networkTitle': 'مشكلة في الاتصال',
      'fp.networkBody': 'معرفناش نبعت الطلب. راجع اتصالك وجرّب تاني.',
      'fp.retry': 'جرّب تاني',

      'rp.title': 'حدد كلمة سر جديدة',
      'rp.lede': 'اكتب الكود المكوّن من 6 أرقام اللي في إيميلك واختار كلمة سر جديدة.',
      'rp.emailLabel': 'الإيميل', 'rp.codeLabel': 'كود إعادة التعيين (6 أرقام)',
      'rp.newPw': 'كلمة السر الجديدة', 'rp.pwHint': '8 حروف على الأقل.', 'rp.confirm': 'تأكيد كلمة السر الجديدة',
      'rp.submit': 'تحديث كلمة السر', 'rp.submitting': 'جاري تحديث كلمة السر…',
      'rp.sessionNote': 'تحديث كلمة السر هيسجّل خروج كل الجلسات المفتوحة على كل الأجهزة.',
      'rp.resend': 'ابعت كود إعادة تعيين جديد', 'rp.requestNew': 'اطلب كود جديد',
      'rp.resendRateTitle': 'طلبات كود إعادة تعيين كتير',
      'rp.resendRateBody': 'استنى حوالي 12 دقيقة قبل ما تطلب كود تاني.',
      'rp.back': 'ارجع لتسجيل الدخول',
      'rp.invalidTitle': 'كود إعادة التعيين مش صح',
      'rp.invalidBody': 'راجع الـ 6 أرقام وجرّب تاني، أو اطلب كود إعادة تعيين جديد.',
      'rp.expiredTitle': 'كود إعادة التعيين انتهى',
      'rp.expiredBody': 'اطلب كود إعادة تعيين جديد عشان تحدد كلمة السر.',
      'rp.lockedTitle': 'محاولات غلط كتير',
      'rp.lockedBody': 'كود إعادة التعيين اتقفل. اطلب كود جديد عشان تكمّل.',
      'rp.successTitle': 'كلمة السر اتحدثت',
      'rp.successBody': 'كلمة السر اتغيرت وكل الجلسات المفتوحة خرجت. سجّل دخولك بكلمة السر الجديدة.',
      'rp.goSignin': 'كمّل لتسجيل الدخول',
      'rp.resendToast': 'كود إعادة تعيين جديد في الطريق إليك',

      'ac.title': 'حسابك',
      'ac.lede': 'إنت مسجّل دخول. حدّث الصفحة وهتفضل مسجّل — وتسجيل الخروج بينهي الجلسة التجريبية.',
      'ac.individual': 'عميل فردي', 'ac.verified': 'الإيميل مؤكد', 'ac.synthetic': 'حساب تجريبي اصطناعي',
      'ac.loadingTitle': 'جاري التحقق من جلستك…', 'ac.loadingBody': 'جاري استرجاع حالة تسجيل الدخول.',
      'ac.signedOutTitle': 'إنت مش مسجّل دخول',
      'ac.signedOutBody': 'سجّل دخولك عشان تشوف حسابك. ممكن تكون جلستك انتهت أو خرجت.',
      'ac.signedOutCta': 'سجّل دخولك',
      'ac.details': 'بيانات الحساب', 'ac.fullName': 'الاسم بالكامل', 'ac.email': 'الإيميل',
      'ac.methods': 'طرق الدخول', 'ac.methodEmail': 'إيميل + كلمة سر', 'ac.methodGoogle': 'Google',
      'ac.session': 'الجلسة', 'ac.access': 'صلاحية الدخول', 'ac.accessVal': '15 دقيقة',
      'ac.accessSub': 'بتتجدد تلقائيًا طالما إنت نشط',
      'ac.refresh': 'مدة التجديد', 'ac.refreshVal': '30 يوم متجددة', 'ac.refreshSub': 'بتتغير مع كل تجديد',
      'ac.cookie': 'الكوكيز', 'ac.cookieVal': 'HttpOnly · Secure', 'ac.cookieSub': 'مش مقروءة من سكربتات الصفحة',
      'ac.signout': 'تسجيل الخروج', 'ac.signingOut': 'جاري تسجيل الخروج…',
      'ac.phone': 'رقم الموبايل', 'ac.phoneMissing': 'غير مضاف — مطلوب قبل إنشاء أوردر',
      'ac.phoneAdded': 'مضاف (تجريبي)',
      'ac.phoneNote': 'إضافة رقم الموبايل جزء من إدارة الملف الشخصي (الميزة 1.2) وبرّه النموذج ده.',
      'ac.signedOutToast': 'خرجت من حسابك',

      'ck.title': 'بوابة الدفع',
      'ck.lede': 'العرض ده لصفحة محمية بيوضح بوابة تسجيل الدخول وحماية رقم الموبايل قبل إنشاء أي أوردر.',
      'ck.cartTitle': 'سلة تجريبية · بيانات اصطناعية', 'ck.synthetic': 'مبالغ تجريبية اصطناعية',
      'ck.item1': 'GeForce RTX 5070 12GB', 'ck.item1Meta': 'الكمية 1 · الشحن من القاهرة',
      'ck.item2': 'Ryzen 7 9700X', 'ck.item2Meta': 'الكمية 1 · الشحن من العبور',
      'ck.total': 'الإجمالي (2 قطعة)', 'ck.totalVal': 'EGP 46,980',
      'ck.blockedTitle': 'سجّل دخولك عشان تكمّل الدفع',
      'ck.blockedBody': 'سلتك محفوظة. الزوار يقدروا يتفرجوا ويملوا سلة، بس الحساب مطلوب قبل إنشاء أي أوردر.',
      'ck.blockedSignin': 'سجّل دخولك وكمّل', 'ck.blockedRegister': 'اعمل حساب',
      'ck.phoneTitle': 'ضيف رقم موبايل قبل الأوردر',
      'ck.phoneBody': 'إنت مسجّل دخول، بس حسابك لسه مفيهوش رقم موبايل. إنشاء الأوردر هيفضل متوقف لحد ما تضيفه.',
      'ck.phoneNote': 'إضافة رقم الموبايل جزء من إدارة الملف الشخصي (الميزة 1.2). للنموذج ده استخدم زر «إضافة موبايل (تجريبي)» أو تبديل الموبايل في أدوات النموذج.',
      'ck.addPhone': 'إضافة موبايل (تجريبي)',
      'ck.phoneAddedToast': 'تمت إضافة موبايل تجريبي: ‎+20 100 000 0000',
      'ck.allowedTitle': 'جاهز تكمّل الدفع',
      'ck.allowedBody': 'جلستك كعميل سارية وحسابك عليه رقم موبايل. إنشاء الأوردر مسموح يكمّل.',
      'ck.allowedContinue': 'كمّل للدفع',
      'ck.allowedToast': 'النموذج ده بيقف عند بوابة الدخول — الدفع الكامل في الإيبك 06.',
      'ck.checkingTitle': 'جاري التحقق من الجلسة وأهلية الدفع…',
      'ck.checkingBody': 'بنتأكد من جلستك ورقم الموبايل.',
      'ck.account': 'مسجّل دخول بـ', 'ck.gatePill': 'حالة مقيّدة الصلاحية',
      'ck.phonePresentLabel': 'الموبايل على الحساب', 'ck.phoneStatusYes': 'مضاف (تجريبي)', 'ck.phoneStatusNo': 'ناقص',
      'ck.sessionLabel': 'الجلسة', 'ck.sessionActive': 'جلسة عميل سارية', 'ck.sessionNone': 'زائر — مش مسجّل دخول'
    }
  };
  Object.assign(I18N.en, {
    'step.oneOfTwo': 'Step 1 of 2', 'step.twoOfTwo': 'Step 2 of 2', 'step.password': 'Password',
    'step.emailCode': 'Email code', 'step.resetCode': 'Reset code',
    'toast.welcomeBack': 'Welcome back (demo)', 'toast.codeSent': 'Code sent to your email (demo)',
    'code.metaLeft': '6 digits · numbers only',
    'ver.loadingNote': 'Checking your code and signing you in…',
    'vs.loadingNote': 'Checking your code and finishing sign-in…'
  });
  Object.assign(I18N.ar, {
    'step.oneOfTwo': 'الخطوة 1 من 2', 'step.twoOfTwo': 'الخطوة 2 من 2', 'step.password': 'كلمة السر',
    'step.emailCode': 'كود الإيميل', 'step.resetCode': 'كود إعادة التعيين',
    'toast.welcomeBack': 'أهلًا بيك تاني (تجريبي)', 'toast.codeSent': 'الكود اتبعت على إيميلك (تجريبي)',
    'code.metaLeft': '6 أرقام · أرقام فقط',
    'ver.loadingNote': 'جاري التحقق من الكود وتسجيل دخولك…',
    'vs.loadingNote': 'جاري التحقق من الكود وإنهاء تسجيل الدخول…'
  });

  /* ---------- constants & state ---------- */
  const $ = (sel, root) => (root || document).querySelector(sel);
  const $$ = (sel, root) => Array.from((root || document).querySelectorAll(sel));

  const ROUTES = {
    register: '/register', verifyEmail: '/verify-email', signIn: '/sign-in', verifySignIn: '/sign-in/verify',
    forgot: '/forgot-password', reset: '/reset-password', account: '/account', checkout: '/checkout'
  };
  const SCREEN_ORDER = ['register', 'verifyEmail', 'signIn', 'verifySignIn', 'forgot', 'reset', 'account', 'checkout'];
  const SCREEN_STATES = {
    register: ['default', 'loading', 'validation', 'emailInUse', 'rateLimited', 'deliveryFailed', 'networkError'],
    verifyEmail: ['default', 'loading', 'invalid', 'expired', 'locked', 'resendLoading', 'resendRateLimited', 'deliveryFailed'],
    signIn: ['default', 'loading', 'invalidCredentials', 'rateLimited', 'googleLoading', 'googleCancelled', 'googleFailed', 'googleUnverified', 'sessionExpired'],
    verifySignIn: ['default', 'loading', 'invalid', 'expired', 'locked', 'resendRateLimited', 'deliveryFailed'],
    forgot: ['default', 'loading', 'success', 'rateLimited', 'networkError'],
    reset: ['default', 'loading', 'policyError', 'invalidCode', 'expiredCode', 'lockedCode', 'resendRateLimited', 'success'],
    account: ['default', 'loading', 'authenticated', 'signedOut'],
    checkout: ['default', 'blocked', 'phoneRequired', 'allowed', 'checking']
  };
  const NOTICES = {
    signedOut: { kind: 'info', icon: 'info', title: 'si.signedOutTitle', body: 'si.signedOutBody' },
    returnCheckout: { kind: 'info', icon: 'cart', title: 'si.returnCheckoutTitle', body: 'si.returnCheckoutBody' },
    passwordReset: { kind: 'success', icon: 'check-circle', title: 'si.passwordResetTitle', body: 'si.passwordResetBody' },
    newCode: { kind: 'info', icon: 'key', title: 'si.newCodeTitle', body: 'si.newCodeBody' },
    sessionExpired: { kind: 'warn', icon: 'clock', title: 'si.sessionExpiredTitle', body: 'si.sessionExpiredBody' }
  };
  const DEFAULT_USER = { fullName: 'Nour Hassan', email: 'nour.hassan@example.com', authMethods: ['email'] };
  const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  const STORE_KEY = 'heg-auth-prototype-v1';

  let lang = 'en';
  let theme = 'light';
  let viewport = 'desktop';
  let timer = null;
  let toastTimer = null;

  const S = {
    screen: 'register', state: 'default', signedIn: false, hasPhone: false, signingOut: false,
    user: Object.assign({}, DEFAULT_USER), pending: null, email: '', returnTo: null, notice: null,
    errors: {}, form: {}
  };

  /* ---------- helpers ---------- */
  function t(key, vars) {
    const dict = I18N[lang] || I18N.en;
    let s = dict[key];
    if (s === undefined) s = I18N.en[key];
    if (s === undefined) s = key;
    if (vars) Object.keys(vars).forEach(k => { s = s.split('{' + k + '}').join(String(vars[k])); });
    return s;
  }
  function esc(v) {
    return String(v === undefined || v === null ? '' : v)
      .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
  }
  function ic(name, cls) {
    return '<svg class="ic' + (cls ? ' ' + cls : '') + '" aria-hidden="true"><use href="#i-' + name + '"/></svg>';
  }
  function runAfter(ms, fn) {
    clearTimeout(timer);
    timer = setTimeout(fn, ms);
  }
  function fieldVal(name, fallback) {
    const f = S.form[S.screen];
    if (f && f[name] !== undefined) return f[name];
    return fallback === undefined ? '' : fallback;
  }
  function screenEmail() {
    if (S.email) return S.email;
    if (S.screen === 'register' && S.form.register && S.form.register.email) return S.form.register.email;
    if (S.form.signIn && S.form.signIn.email) return S.form.signIn.email;
    if (S.user && S.user.email) return S.user.email;
    return DEFAULT_USER.email;
  }
  function toast(msg, kind) {
    const region = $('#toast');
    if (!region) return;
    region.innerHTML = '<div class="toast' + (kind === 'warn' ? ' warn' : '') + '">' + ic(kind === 'warn' ? 'alert' : 'check') + '<span>' + esc(msg) + '</span></div>';
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => { region.innerHTML = ''; }, 3400);
  }
  function syncQuery() {
    try {
      const params = new URLSearchParams(location.search);
      params.set('lang', lang);
      params.set('theme', theme);
      params.set('viewport', viewport);
      ['screen', 'state', 'session', 'phone', 'email'].forEach(k => params.delete(k));
      const qs = params.toString();
      history.replaceState(null, '', location.pathname + (qs ? '?' + qs : '') + '#' + ROUTES[S.screen]);
    } catch (e) { /* ignore */ }
  }
  function persist() {
    try {
      sessionStorage.setItem(STORE_KEY, JSON.stringify({
        screen: S.screen, signedIn: S.signedIn, hasPhone: S.hasPhone, user: S.user,
        email: S.email, returnTo: S.returnTo
      }));
    } catch (e) { /* ignore */ }
    // Keep shareable URL params in sync with live state so reload restores the same setup
    // and one-shot demo params (state/session/phone/email) do not snap back over user edits.
    syncQuery();
  }
  function effectiveAccountState() {
    if (S.state === 'loading') return 'loading';
    if (S.state === 'signedOut' || (S.state === 'default' && !S.signedIn)) return 'signedOut';
    return 'authenticated';
  }
  function effectiveCheckoutState() {
    if (S.state !== 'default') return S.state;
    if (!S.signedIn) return 'blocked';
    if (!S.hasPhone) return 'phoneRequired';
    return 'allowed';
  }

  /* ---------- static chrome ---------- */
  function applyLangUI() {
    document.documentElement.lang = lang;
    document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
    document.title = lang === 'ar' ? 'HardwareEG — إنشاء حساب وتسجيل دخول' : 'HardwareEG — Register & sign in';
    $$('[data-i18n]').forEach(el => {
      if (el.id === 'themeLabel') return;
      el.textContent = t(el.getAttribute('data-i18n'));
    });
    $$('[data-i18n-attr]').forEach(el => {
      el.getAttribute('data-i18n-attr').split(',').forEach(pair => {
        const parts = pair.split(':');
        if (parts.length === 2) el.setAttribute(parts[1].trim(), t(parts[0].trim()));
      });
    });
    const ll = $('#langLabel');
    if (ll) ll.textContent = lang === 'en' ? 'العربية' : 'English';
  }
  function applyThemeUI() {
    const dark = theme === 'dark';
    document.documentElement.setAttribute('data-theme', theme);
    const label = $('#themeLabel');
    if (label) label.textContent = t(dark ? 'theme.light' : 'theme.dark');
    const btn = $('#themeBtn');
    if (btn) {
      const key = dark ? 'theme.toLight' : 'theme.toDark';
      btn.setAttribute('aria-label', t(key));
      btn.setAttribute('title', t(key));
    }
    const meta = document.querySelector('meta[name="theme-color"]');
    if (meta) meta.setAttribute('content', dark ? '#0e0c0b' : '#171512');
  }
  function setTheme(next) {
    theme = next === 'dark' ? 'dark' : 'light';
    try { localStorage.setItem('heg-theme', theme); } catch (e) { /* ignore */ }
    applyThemeUI();
    persist();
    renderProto();
  }
  function setLang(next) {
    lang = next === 'ar' ? 'ar' : 'en';
    try { localStorage.setItem('heg-lang', lang); } catch (e) { /* ignore */ }
    applyLangUI();
    applyThemeUI();
    persist();
    renderApp();
    renderProto();
  }
  function setViewport(next) {
    viewport = ['desktop', 'tablet', 'mobile', 'narrow'].includes(next) ? next : 'desktop';
    const frame = $('#previewFrame');
    if (frame) frame.dataset.viewport = viewport;
    persist();
    renderProto();
  }

  /* ---------- shared markup ---------- */
  function welcomeMark() {
    return '<span class="welcome-mark" aria-hidden="true"><svg viewBox="0 0 24 24"><path d="M7 4h2.4v6.2h5.2V4H17v16h-2.4v-6.8H9.4V20H7z" fill="currentColor"/></svg></span>';
  }
  function contextPanel() {
    return '<aside class="context-panel" aria-label="' + esc(t('ctx.welcomeAria')) + '">' +
      '<div><h2>' + esc(t('ctx.title')) + '</h2><p class="ctx-lede">' + esc(t('ctx.lede')) + '</p></div>' +
      '<section class="welcome-card">' +
        '<div class="welcome-head">' +
          '<span class="welcome-brand">' + welcomeMark() + '<span>Hardware<span class="logo-accent">EG</span></span></span>' +
          '<span class="welcome-tag">' + esc(t('ctx.welcomeTag')) + '</span>' +
        '</div>' +
        '<h3 class="welcome-title">' + esc(t('ctx.welcomeTitle')) + '</h3>' +
        '<p class="welcome-text">' + esc(t('ctx.welcomeBody')) + '</p>' +
      '</section>' +
      '<div class="ctx-facts">' +
        '<div class="ctx-fact">' + ic('check') + '<span>' + esc(t('ctx.factPrice')) + '</span></div>' +
        '<div class="ctx-fact">' + ic('check') + '<span>' + esc(t('ctx.factStock')) + '</span></div>' +
        '<div class="ctx-fact">' + ic('check') + '<span>' + esc(t('ctx.factReturns')) + '</span></div>' +
        '<div class="ctx-fact">' + ic('lock') + '<span>' + esc(t('ctx.factPay')) + '</span></div>' +
      '</div>' +
      '<p class="ctx-foot">' + esc(t('ctx.foot')) + '</p>' +
    '</aside>';
  }
  function banner(kind, iconName, titleKey, bodyKey, actionsHtml) {
    const role = kind === 'danger' ? 'alert' : 'status';
    return '<div class="notice ' + kind + '" role="' + role + '">' + ic(iconName) +
      '<div class="notice-body"><strong>' + esc(t(titleKey)) + '</strong><span>' + esc(t(bodyKey)) + '</span>' +
      (actionsHtml ? '<div class="notice-actions">' + actionsHtml + '</div>' : '') +
      '</div></div>';
  }
  function noticeBanner(key) {
    const n = NOTICES[key];
    if (!n) return '';
    return banner(n.kind, n.icon, n.title, n.body, '');
  }
  function cardHead(titleKey, ledeKey, opts) {
    opts = opts || {};
    let h = '<div class="auth-card-head">';
    if (opts.steps) h += opts.steps;
    h += '<h1 id="screenTitle" tabindex="-1">' + esc(t(titleKey)) + '</h1>';
    if (ledeKey) h += '<p class="lede">' + esc(t(ledeKey)) + '</p>';
    h += '</div>';
    return h;
  }
  function stepsHtml(active, doneLabel) {
    // Functional progress for two-step flows: Password -> Email code (or Reset code)
    const secondLabel = doneLabel === 'reset' ? 'step.resetCode' : 'step.emailCode';
    return '<div class="step-row" aria-label="' + esc(t(active === 1 ? 'step.oneOfTwo' : 'step.twoOfTwo')) + '">' +
      '<span class="step-pill ' + (active === 1 ? 'on' : 'done') + '">' + (active === 1 ? '' : ic('check')) + esc(t('step.password')) + '</span>' +
      '<span class="step-arrow" aria-hidden="true">&rarr;</span>' +
      '<span class="step-pill ' + (active === 2 ? 'on' : '') + '">' + esc(t(secondLabel)) + '</span>' +
    '</div>';
  }
  function emailChip() {
    return '<div class="email-chip">' + ic('mail') + '<span class="num" style="direction:ltr;unicode-bidi:isolate">' + esc(screenEmail()) + '</span></div>';
  }
  function errorSummary(errs) {
    const keys = Object.keys(errs || {});
    if (!keys.length) return '';
    return '<div class="error-summary" role="alert"><strong>' + ic('alert') + esc(t('err.fixTitle')) + '</strong><ul>' +
      keys.map(k => '<li><button type="button" data-focus-field="' + esc(k) + '">' + esc(t(errs[k])) + '</button></li>').join('') +
      '</ul></div>';
  }
  function fieldHtml(o) {
    const err = o.errorKey ? t(o.errorKey) : '';
    const described = [o.hint ? o.id + '-hint' : '', o.id + '-err'].filter(Boolean).join(' ');
    const attrs = [
      'class="control' + (o.controlClass ? ' ' + o.controlClass : '') + '"',
      'id="' + o.id + '"', 'name="' + o.name + '"', 'type="' + (o.type || 'text') + '"',
      'value="' + esc(o.value || '') + '"',
      'placeholder="' + esc(t(o.ph || '')) + '"',
      'autocomplete="' + (o.autocomplete || 'off') + '"',
      o.inputmode ? 'inputmode="' + o.inputmode + '"' : '',
      o.maxlength ? 'maxlength="' + o.maxlength + '"' : '',
      o.required ? 'required aria-required="true"' : '',
      o.errorKey ? 'aria-invalid="true"' : '',
      'aria-describedby="' + described + '"',
      o.disabled ? 'disabled' : '',
      o.extra || ''
    ].filter(Boolean).join(' ');
    return '<div class="field">' +
      '<label for="' + o.id + '">' + esc(t(o.label)) + '</label>' +
      '<input ' + attrs + '>' +
      (o.hint ? '<span class="hint" id="' + o.id + '-hint">' + esc(t(o.hint)) + '</span>' : '') +
      '<span class="field-err" id="' + o.id + '-err" data-err="' + o.name + '" role="alert"' + (err ? '' : ' hidden') + '>' + ic('alert') + '<span>' + esc(err) + '</span></span>' +
    '</div>';
  }
  function pwFieldHtml(o) {
    const err = o.errorKey ? t(o.errorKey) : '';
    const described = [o.hint ? o.id + '-hint' : '', o.id + '-err'].filter(Boolean).join(' ');
    return '<div class="field">' +
      '<label for="' + o.id + '">' + esc(t(o.label)) + '</label>' +
      '<div class="pw-wrap">' +
        '<input class="control" id="' + o.id + '" name="' + o.name + '" type="password" value="' + esc(o.value || '') + '" placeholder="' + esc(t(o.ph || '')) + '" autocomplete="' + (o.autocomplete || 'new-password') + '"' +
        (o.required ? ' required aria-required="true"' : '') +
        (o.errorKey ? ' aria-invalid="true"' : '') +
        ' aria-describedby="' + described + '"' + (o.disabled ? ' disabled' : '') + '>' +
        '<button type="button" class="pw-toggle" data-pw-toggle="' + o.name + '" aria-label="' + esc(t('form.showPw')) + '" aria-pressed="false">' + ic('eye') + '</button>' +
      '</div>' +
      (o.hint ? '<span class="hint" id="' + o.id + '-hint">' + esc(t(o.hint)) + '</span>' : '') +
      '<span class="field-err" id="' + o.id + '-err" data-err="' + o.name + '" role="alert"' + (err ? '' : ' hidden') + '>' + ic('alert') + '<span>' + esc(err) + '</span></span>' +
    '</div>';
  }
  function codeFieldHtml(o) {
    const err = o.errorKey ? t(o.errorKey) : '';
    return '<div class="field">' +
      '<label for="' + o.id + '">' + esc(t(o.label)) + '</label>' +
      '<input class="control code-control" id="' + o.id + '" name="' + o.name + '" type="text" value="' + esc(o.value || '') + '" placeholder="' + esc(t('field.codePh')) + '" inputmode="numeric" autocomplete="one-time-code" maxlength="6" pattern="[0-9]{6}" spellcheck="false" autocapitalize="off" dir="ltr"' +
      (o.required ? ' required aria-required="true"' : '') +
      (o.errorKey ? ' aria-invalid="true"' : '') +
      ' aria-describedby="' + o.id + '-err"' + (o.disabled ? ' disabled' : '') + '>' +
      '<div class="code-meta"><span>' + esc(t('code.metaLeft')) + '</span><span>' + esc(t(o.metaKey || 'ver.expires')) + '</span></div>' +
      '<span class="field-err" id="' + o.id + '-err" data-err="' + o.name + '" role="alert"' + (err ? '' : ' hidden') + '>' + ic('alert') + '<span>' + esc(err) + '</span></span>' +
    '</div>';
  }
  function submitBtn(labelKey, loadingKey, loading) {
    return '<button class="btn btn-primary btn-block" type="submit"' + (loading ? ' disabled aria-busy="true"' : '') + '>' +
      (loading ? '<span class="spinner" aria-hidden="true"></span><span>' + esc(t(loadingKey)) + '</span>' : esc(t(labelKey))) +
    '</button>';
  }
  function googleBtn(labelKey, loadingKey, loading, disabled) {
    const busy = !!loading;
    return '<button class="btn btn-google btn-block" type="button" data-action="google"' + (busy || disabled ? ' disabled aria-busy="' + busy + '"' : '') + '>' +
      (busy ? '<span class="spinner" aria-hidden="true"></span><span>' + esc(t(loadingKey)) + '</span>' : '<svg class="g-mark" viewBox="0 0 24 24" aria-hidden="true"><use href="#i-google"/></svg><span>' + esc(t(labelKey)) + '</span>') +
    '</button>';
  }
  function authNote(iconName, text) {
    return '<div class="auth-note">' + ic(iconName) + '<span>' + text + '</span></div>';
  }

  /* ---------- screen cards ---------- */
  function registerCard() {
    const loading = S.state === 'loading';
    const isValidation = S.state === 'validation';
    let errs = S.errors;
    if (isValidation && !Object.keys(errs).length) errs = { fullName: 'err.nameReq', email: 'err.emailFmt', password: 'err.pwMin' };
    const vName = fieldVal('fullName', isValidation ? 'Nour Hassan' : '');
    const vEmail = fieldVal('email', isValidation ? 'nour.hassan@' : '');
    const vPw = fieldVal('password', isValidation ? '12345' : '');
    let h = cardHead('reg.title', 'reg.lede');
    if (S.notice) h += noticeBanner(S.notice);
    if (S.state === 'emailInUse') h += banner('danger', 'mail', 'reg.emailInUseTitle', 'reg.emailInUseBody',
      '<button type="button" class="btn btn-primary btn-sm" data-go="signIn" data-prefill-email="1">' + esc(t('reg.emailInUseSignin')) + '</button>' +
      '<button type="button" class="btn btn-ghost btn-sm" data-go="forgot" data-prefill-email="1">' + esc(t('reg.emailInUseForgot')) + '</button>');
    if (S.state === 'rateLimited') h += banner('warn', 'clock', 'reg.rateTitle', 'reg.rateBody',
      '<button type="button" class="btn btn-ghost btn-sm" data-action="reset-state">' + esc(t('reg.retry')) + '</button>');
    if (S.state === 'deliveryFailed') h += banner('danger', 'alert', 'reg.deliveryTitle', 'reg.deliveryBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="retry-register-delivery">' + esc(t('reg.deliveryRetry')) + '</button>');
    if (S.state === 'networkError') h += banner('danger', 'alert', 'reg.networkTitle', 'reg.networkBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="retry-register">' + esc(t('reg.retry')) + '</button>');
    if (loading) h += banner('info', 'info', 'reg.submitting', 'reg.loadingNote', '');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="register" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      fieldHtml({ id: 'regName', name: 'fullName', label: 'field.name', ph: 'field.namePh', value: vName, autocomplete: 'name', required: true, errorKey: errs.fullName, disabled: loading }) +
      fieldHtml({ id: 'regEmail', name: 'email', label: 'field.email', type: 'email', ph: 'field.emailPh', value: vEmail, autocomplete: 'email', inputmode: 'email', required: true, errorKey: errs.email, disabled: loading }) +
      pwFieldHtml({ id: 'regPw', name: 'password', label: 'field.password', ph: 'field.passwordPh', hint: 'reg.pwHint', value: vPw, autocomplete: 'new-password', required: true, errorKey: errs.password, disabled: loading }) +
      authNote('phone', esc(t('reg.phoneNote'))) +
      submitBtn('reg.submit', 'reg.submitting', loading) +
    '</form>' +
    '<div class="divider">' + esc(t('reg.or')) + '</div>' +
    googleBtn('reg.google', 'si.googleLoading', S.state === 'googleLoading', loading) +
    '<p class="google-note">' + esc(t('reg.googleNote')) + '</p>' +
    '<div class="form-foot"><span>' + esc(t('reg.have')) + '</span><button type="button" class="btn-link" data-go="signIn">' + esc(t('reg.signin')) + '</button></div>';
    return h;
  }

  function verifyEmailCard() {
    const loading = S.state === 'loading';
    const resending = S.state === 'resendLoading';
    const isValidation = S.state === 'validation';
    const errs = S.errors;
    const vCode = fieldVal('code', '');
    let h = cardHead('ver.title', 'ver.lede', { steps: stepsHtml(2) });
    if (S.notice) h += noticeBanner(S.notice);
    h += '<div class="field" style="margin-bottom:16px"><span class="hint">' + esc(t('ver.sentTo')) + '</span>' + emailChip() + '</div>';
    if (S.state === 'invalid') h += banner('danger', 'alert', 'ver.invalidTitle', 'ver.invalidBody', '');
    if (S.state === 'expired') h += banner('danger', 'clock', 'ver.expiredTitle', 'ver.expiredBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="resend-verify">' + esc(t('ver.expiredRetry')) + '</button>');
    if (S.state === 'locked') h += banner('danger', 'lock', 'ver.lockedTitle', 'ver.lockedBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="resend-verify">' + esc(t('ver.lockedRetry')) + '</button>');
    if (S.state === 'resendRateLimited') h += banner('warn', 'clock', 'ver.resendRateTitle', 'ver.resendRateBody', '');
    if (S.state === 'deliveryFailed') h += banner('danger', 'alert', 'ver.resendDeliveryTitle', 'ver.resendDeliveryBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="resend-verify">' + esc(t('ver.resendRetry')) + '</button>');
    if (loading) h += banner('info', 'info', 'ver.submitting', 'ver.loadingNote', '');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="verifyEmail" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      codeFieldHtml({ id: 'verCode', name: 'code', label: 'field.code', value: vCode, required: true, errorKey: errs.code, disabled: loading, metaKey: 'ver.expires' }) +
      authNote('shield', esc(t('ver.accountNote')) + ' ' + esc(t('ver.oldCodeNote'))) +
      submitBtn('ver.submit', 'ver.submitting', loading) +
    '</form>' +
    '<div class="actions-row" style="margin-top:10px">' +
      '<button type="button" class="btn btn-ghost btn-block" data-action="resend-verify"' + (resending || loading ? ' disabled' : '') + '>' +
        (resending ? '<span class="spinner" aria-hidden="true"></span><span>' + esc(t('ver.resending')) + '</span>' : ic('refresh') + '<span>' + esc(t('ver.resend')) + '</span>') +
      '</button>' +
    '</div>' +
    '<div class="form-foot"><button type="button" class="btn-link" data-go="register">' + esc(t('ver.change')) + '</button></div>';
    return h;
  }

  function signInCard() {
    const loading = S.state === 'loading';
    const isValidation = S.state === 'validation';
    const errs = S.errors;
    const googleBusy = S.state === 'googleLoading';
    const vEmail = fieldVal('email', (S.form.signIn && S.form.signIn.email) || S.email || '');
    const vPw = fieldVal('password', '');
    let h = cardHead('si.title', 'si.lede', { steps: stepsHtml(1) });
    if (S.notice) h += noticeBanner(S.notice);
    if (S.state === 'sessionExpired' && S.notice !== 'sessionExpired') h += noticeBanner('sessionExpired');
    if (S.state === 'invalidCredentials') h += banner('danger', 'alert', 'si.invalidTitle', 'si.invalidBody', '');
    if (S.state === 'rateLimited') h += banner('warn', 'clock', 'si.rateTitle', 'si.rateBody', '');
    if (S.state === 'googleCancelled') h += banner('warn', 'alert', 'si.googleCancelTitle', 'si.googleCancelBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="google">' + esc(t('si.retryGoogle')) + '</button>');
    if (S.state === 'googleFailed') h += banner('danger', 'alert', 'si.googleFailedTitle', 'si.googleFailedBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="google">' + esc(t('si.retryGoogle')) + '</button>');
    if (S.state === 'googleUnverified') h += banner('danger', 'shield', 'si.googleUnverifiedTitle', 'si.googleUnverifiedBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="google">' + esc(t('si.retryGoogle')) + '</button>');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="signIn" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      fieldHtml({ id: 'siEmail', name: 'email', label: 'field.email', type: 'email', ph: 'field.emailPh', value: vEmail, autocomplete: 'email', inputmode: 'email', required: true, errorKey: errs.email, disabled: loading }) +
      pwFieldHtml({ id: 'siPw', name: 'password', label: 'field.password', ph: 'field.passwordPh', value: vPw, autocomplete: 'current-password', required: true, errorKey: errs.password, disabled: loading }) +
      '<div class="form-foot end"><button type="button" class="btn-link" data-go="forgot" data-prefill-email="1">' + esc(t('si.forgot')) + '</button></div>' +
      submitBtn('si.submit', 'si.submitting', loading) +
    '</form>' +
    '<div class="divider">' + esc(t('reg.or')) + '</div>' +
    googleBtn('si.google', 'si.googleLoading', googleBusy, loading) +
    '<p class="google-note">' + esc(t('si.googleNote')) + '</p>' +
    '<div class="form-foot"><span>' + esc(t('si.noAccount')) + '</span><button type="button" class="btn-link" data-go="register">' + esc(t('si.create')) + '</button></div>';
    return h;
  }

  function verifySignInCard() {
    const loading = S.state === 'loading';
    const errs = S.errors;
    const vCode = fieldVal('code', '');
    let h = cardHead('vs.title', 'vs.lede', { steps: stepsHtml(2) });
    h += '<div class="field" style="margin-bottom:16px"><span class="hint">' + esc(t('vs.sentTo')) + '</span>' + emailChip() + '</div>';
    if (S.state === 'invalid') h += banner('danger', 'alert', 'vs.invalidTitle', 'vs.invalidBody', '');
    if (S.state === 'expired') h += banner('danger', 'clock', 'vs.expiredTitle', 'vs.expiredBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="restart-signin">' + esc(t('vs.restart')) + '</button>');
    if (S.state === 'locked') h += banner('danger', 'lock', 'vs.lockedTitle', 'vs.lockedBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="restart-signin">' + esc(t('vs.restart')) + '</button>');
    if (S.state === 'resendRateLimited') h += banner('warn', 'clock', 'vs.resendRateTitle', 'vs.resendRateBody', '');
    if (S.state === 'deliveryFailed') h += banner('danger', 'alert', 'vs.resendDeliveryTitle', 'vs.resendDeliveryBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="restart-signin">' + esc(t('vs.restart')) + '</button>');
    if (loading) h += banner('info', 'info', 'vs.submitting', 'vs.loadingNote', '');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="verifySignIn" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      codeFieldHtml({ id: 'vsCode', name: 'code', label: 'field.code', value: vCode, required: true, errorKey: errs.code, disabled: loading, metaKey: 'ver.expires' }) +
      authNote('info', esc(t('vs.resendNote'))) +
      submitBtn('vs.submit', 'vs.submitting', loading) +
    '</form>' +
    '<div class="actions-row" style="margin-top:10px">' +
      '<button type="button" class="btn btn-ghost btn-block" data-action="restart-signin"' + (loading ? ' disabled' : '') + '>' + ic('refresh') + '<span>' + esc(t('vs.resend')) + '</span></button>' +
    '</div>' +
    '<div class="form-foot"><button type="button" class="btn-link" data-go="signIn">' + esc(t('vs.back')) + '</button></div>';
    return h;
  }

  function forgotCard() {
    const loading = S.state === 'loading';
    const errs = S.errors;
    const vEmail = fieldVal('email', (S.form.signIn && S.form.signIn.email) || S.email || '');
    if (S.state === 'success') {
      const email = screenEmail();
      const body = t('fp.successBody', { email: email });
      return '<div class="result-panel">' +
        '<div class="gate-icon">' + ic('mail') + '</div>' +
        '<h1 class="gate-title" id="screenTitle" tabindex="-1">' + esc(t('fp.successTitle')) + '</h1>' +
        '<p class="gate-body">' + esc(body) + '</p>' +
        authNote('shield', esc(t('fp.successNote'))) +
        '<div class="gate-actions">' +
          '<button type="button" class="btn btn-primary btn-block" data-action="to-reset">' + esc(t('fp.enterCode')) + '</button>' +
          '<button type="button" class="btn btn-ghost btn-block" data-go="signIn">' + esc(t('fp.back')) + '</button>' +
        '</div>' +
      '</div>';
    }
    let h = cardHead('fp.title', 'fp.lede');
    if (S.notice) h += noticeBanner(S.notice);
    if (S.state === 'rateLimited') h += banner('warn', 'clock', 'fp.rateTitle', 'fp.rateBody',
      '<button type="button" class="btn btn-ghost btn-sm" data-action="reset-state">' + esc(t('fp.retry')) + '</button>');
    if (S.state === 'networkError') h += banner('danger', 'alert', 'fp.networkTitle', 'fp.networkBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="retry-forgot">' + esc(t('fp.retry')) + '</button>');
    if (loading) h += banner('info', 'info', 'fp.submitting', 'fp.lede', '');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="forgot" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      fieldHtml({ id: 'fpEmail', name: 'email', label: 'field.email', type: 'email', ph: 'field.emailPh', value: vEmail, autocomplete: 'email', inputmode: 'email', required: true, errorKey: errs.email, disabled: loading }) +
      submitBtn('fp.submit', 'fp.submitting', loading) +
    '</form>' +
    '<div class="form-foot"><button type="button" class="btn-link" data-go="signIn">' + esc(t('fp.back')) + '</button></div>';
    return h;
  }

  function resetCard() {
    if (S.state === 'success') {
      return '<div class="result-panel">' +
        '<div class="gate-icon ok">' + ic('check-circle') + '</div>' +
        '<h1 class="gate-title" id="screenTitle" tabindex="-1">' + esc(t('rp.successTitle')) + '</h1>' +
        '<p class="gate-body">' + esc(t('rp.successBody')) + '</p>' +
        '<div class="gate-actions">' +
          '<button type="button" class="btn btn-primary btn-block" data-action="post-reset-signin">' + esc(t('rp.goSignin')) + '</button>' +
        '</div>' +
      '</div>';
    }
    const loading = S.state === 'loading';
    const isPolicy = S.state === 'policyError';
    let errs = S.errors;
    if (isPolicy && !Object.keys(errs).length) errs = { password: 'err.pwMin', confirm: 'err.confirmMatch' };
    const vEmail = fieldVal('email', S.email || (S.form.signIn && S.form.signIn.email) || '');
    const vCode = fieldVal('code', isPolicy ? '123456' : '');
    const vPw = fieldVal('password', isPolicy ? 'short' : '');
    const vConfirm = fieldVal('confirm', isPolicy ? 'differs' : '');
    let h = cardHead('rp.title', 'rp.lede');
    if (S.notice) h += noticeBanner(S.notice);
    if (S.state === 'invalidCode') h += banner('danger', 'alert', 'rp.invalidTitle', 'rp.invalidBody', '');
    if (S.state === 'expiredCode') h += banner('danger', 'clock', 'rp.expiredTitle', 'rp.expiredBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="reset-request-new">' + esc(t('rp.requestNew')) + '</button>');
    if (S.state === 'lockedCode') h += banner('danger', 'lock', 'rp.lockedTitle', 'rp.lockedBody',
      '<button type="button" class="btn btn-primary btn-sm" data-action="reset-request-new">' + esc(t('rp.requestNew')) + '</button>');
    if (S.state === 'resendRateLimited') h += banner('warn', 'clock', 'rp.resendRateTitle', 'rp.resendRateBody', '');
    if (loading) h += banner('info', 'info', 'rp.submitting', 'rp.sessionNote', '');
    h += errorSummary(errs);
    h += '<form class="form" id="screenForm" data-screen="reset" novalidate' + (loading ? ' aria-busy="true"' : '') + '>' +
      fieldHtml({ id: 'rpEmail', name: 'email', label: 'rp.emailLabel', type: 'email', ph: 'field.emailPh', value: vEmail, autocomplete: 'email', inputmode: 'email', required: true, errorKey: errs.email, disabled: loading }) +
      codeFieldHtml({ id: 'rpCode', name: 'code', label: 'rp.codeLabel', value: vCode, required: true, errorKey: errs.code, disabled: loading, metaKey: 'ver.expires' }) +
      pwFieldHtml({ id: 'rpPw', name: 'password', label: 'rp.newPw', ph: 'field.passwordPh', hint: 'rp.pwHint', value: vPw, autocomplete: 'new-password', required: true, errorKey: errs.password, disabled: loading }) +
      pwFieldHtml({ id: 'rpConfirm', name: 'confirm', label: 'rp.confirm', ph: 'field.confirmPh', value: vConfirm, autocomplete: 'new-password', required: true, errorKey: errs.confirm, disabled: loading }) +
      authNote('shield', esc(t('rp.sessionNote'))) +
      submitBtn('rp.submit', 'rp.submitting', loading) +
    '</form>' +
    '<div class="actions-row" style="margin-top:10px">' +
      '<button type="button" class="btn btn-ghost btn-block" data-action="resend-reset"' + (loading ? ' disabled' : '') + '>' + ic('refresh') + '<span>' + esc(t('rp.resend')) + '</span></button>' +
    '</div>' +
    '<div class="form-foot"><button type="button" class="btn-link" data-go="signIn">' + esc(t('rp.back')) + '</button></div>';
    return h;
  }

  function initials(name) {
    const parts = String(name || '').trim().split(/\s+/).filter(Boolean);
    if (!parts.length) return 'HE';
    return parts.slice(0, 2).map(p => p.charAt(0).toUpperCase()).join('');
  }
  function methodsLabel() {
    const methods = (S.user && S.user.authMethods) || ['email'];
    return methods.map(m => t(m === 'google' ? 'ac.methodGoogle' : 'ac.methodEmail')).join(' · ');
  }
  function accountCard() {
    const eff = effectiveAccountState();
    if (eff === 'loading') {
      return cardHead('ac.loadingTitle', 'ac.loadingBody') +
        '<div class="skeleton" aria-hidden="true">' +
          '<div style="display:flex;align-items:center;gap:14px"><div class="sk h52"></div><div style="flex:1"><div class="sk h20 w60" style="margin-bottom:8px"></div><div class="sk w40"></div></div></div>' +
          '<div class="sk h96" style="margin-top:8px"></div>' +
          '<div class="sk w75"></div><div class="sk w60"></div><div class="sk w40"></div>' +
        '</div>' +
        '<p class="sr-only" role="status">' + esc(t('ac.loadingTitle')) + '</p>';
    }
    if (eff === 'signedOut') {
      return '<div class="result-panel">' +
        '<div class="gate-icon">' + ic('lock') + '</div>' +
        '<h1 class="gate-title" id="screenTitle" tabindex="-1">' + esc(t('ac.signedOutTitle')) + '</h1>' +
        '<p class="gate-body">' + esc(t('ac.signedOutBody')) + '</p>' +
        '<div class="gate-actions"><button type="button" class="btn btn-primary btn-block" data-go="signIn">' + esc(t('ac.signedOutCta')) + '</button></div>' +
      '</div>';
    }
    const name = (S.user && S.user.fullName) || DEFAULT_USER.fullName;
    const email = (S.user && S.user.email) || DEFAULT_USER.email;
    const signingOut = !!S.signingOut;
    let h = cardHead('ac.title', 'ac.lede');
    h += '<div class="account-head">' +
      '<div class="avatar" aria-hidden="true">' + esc(initials(name)) + '</div>' +
      '<div class="account-head-info"><b>' + esc(name) + '</b><span class="acc-email num">' + esc(email) + '</span>' +
        '<div class="pill-row">' +
          '<span class="pill">' + ic('user') + esc(t('ac.individual')) + '</span>' +
          '<span class="pill ok">' + ic('check') + esc(t('ac.verified')) + '</span>' +
          '<span class="pill">' + esc(t('ac.synthetic')) + '</span>' +
        '</div>' +
      '</div>' +
    '</div>';
    h += '<dl class="meta-list">' +
      '<div class="meta-row"><dt>' + esc(t('ac.fullName')) + '</dt><dd>' + esc(name) + '</dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ac.email')) + '</dt><dd class="num">' + esc(email) + '</dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ac.methods')) + '</dt><dd>' + esc(methodsLabel()) + '</dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ac.phone')) + '</dt><dd>' + (S.hasPhone ? esc(t('ac.phoneAdded')) : esc(t('ac.phoneMissing'))) + '</dd></div>' +
    '</dl>';
    h += '<h2 style="font-size:0.9375rem;font-weight:700;letter-spacing:-.01em;margin-bottom:8px">' + esc(t('ac.session')) + '</h2>';
    h += '<dl class="meta-list">' +
      '<div class="meta-row"><dt>' + esc(t('ac.access')) + '</dt><dd>' + esc(t('ac.accessVal')) + '<span class="sub">' + esc(t('ac.accessSub')) + '</span></dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ac.refresh')) + '</dt><dd>' + esc(t('ac.refreshVal')) + '<span class="sub">' + esc(t('ac.refreshSub')) + '</span></dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ac.cookie')) + '</dt><dd>' + esc(t('ac.cookieVal')) + '<span class="sub">' + esc(t('ac.cookieSub')) + '</span></dd></div>' +
    '</dl>';
    h += authNote('info', esc(t('ac.phoneNote')));
    h += '<div class="actions-row" style="margin-top:16px">' +
      '<button type="button" class="btn btn-ghost btn-block" data-action="signout"' + (signingOut ? ' disabled aria-busy="true"' : '') + '>' +
        (signingOut ? '<span class="spinner" aria-hidden="true"></span><span>' + esc(t('ac.signingOut')) + '</span>' : ic('lock') + '<span>' + esc(t('ac.signout')) + '</span>') +
      '</button>' +
    '</div>';
    return h;
  }

  function cartMini() {
    return '<div class="cart-mini">' +
      '<div class="cart-mini-head"><span>' + esc(t('ck.cartTitle')) + '</span><span class="demo-tag">' + esc(t('ck.synthetic')) + '</span></div>' +
      '<div class="cart-line"><div class="cl-name"><b>' + esc(t('ck.item1')) + '</b><span>' + esc(t('ck.item1Meta')) + '</span></div><span class="cl-price num">EGP 39,990</span></div>' +
      '<div class="cart-line"><div class="cl-name"><b>' + esc(t('ck.item2')) + '</b><span>' + esc(t('ck.item2Meta')) + '</span></div><span class="cl-price num">EGP 6,990</span></div>' +
      '<div class="cart-total"><span>' + esc(t('ck.total')) + '</span><span class="num">' + esc(t('ck.totalVal')) + '</span></div>' +
    '</div>';
  }
  function checkoutCard() {
    const eff = effectiveCheckoutState();
    let h = cardHead('ck.title', 'ck.lede');
    h += cartMini();
    if (eff === 'checking') {
      h += '<div class="result-panel">' +
        '<div class="gate-icon">' + ic('clock') + '</div>' +
        '<h2 class="gate-title">' + esc(t('ck.checkingTitle')) + '</h2>' +
        '<p class="gate-body">' + esc(t('ck.checkingBody')) + '</p>' +
        '<div class="skeleton" style="width:100%;max-width:320px" aria-hidden="true"><div class="sk w75"></div><div class="sk w60"></div><div class="sk w40"></div></div>' +
      '</div>';
    } else if (eff === 'blocked') {
      h += '<div class="gate-icon">' + ic('lock') + '</div>' +
        '<h2 class="gate-title">' + esc(t('ck.blockedTitle')) + '</h2>' +
        '<p class="gate-body">' + esc(t('ck.blockedBody')) + '</p>' +
        '<div class="gate-actions">' +
          '<button type="button" class="btn btn-primary btn-block" data-action="checkout-signin">' + esc(t('ck.blockedSignin')) + '</button>' +
          '<button type="button" class="btn btn-ghost btn-block" data-action="checkout-register">' + esc(t('ck.blockedRegister')) + '</button>' +
        '</div>';
    } else if (eff === 'phoneRequired') {
      h += '<div class="gate-icon warn">' + ic('phone') + '</div>' +
        '<h2 class="gate-title">' + esc(t('ck.phoneTitle')) + '</h2>' +
        '<p class="gate-body">' + esc(t('ck.phoneBody')) + '</p>' +
        '<div class="gate-actions">' +
          '<button type="button" class="btn btn-primary btn-block" data-action="add-phone">' + esc(t('ck.addPhone')) + '</button>' +
          '<button type="button" class="btn btn-ghost btn-block" data-go="account">' + esc(t('ac.title')) + '</button>' +
        '</div>' +
        authNote('info', esc(t('ck.phoneNote')));
    } else {
      h += '<div class="gate-icon ok">' + ic('check-circle') + '</div>' +
        '<h2 class="gate-title">' + esc(t('ck.allowedTitle')) + '</h2>' +
        '<p class="gate-body">' + esc(t('ck.allowedBody')) + '</p>' +
        '<div class="gate-actions">' +
          '<button type="button" class="btn btn-primary btn-block" data-action="continue-checkout">' + esc(t('ck.allowedContinue')) + '</button>' +
        '</div>';
    }
    h += '<dl class="meta-list" style="margin-top:18px;margin-bottom:0">' +
      '<div class="meta-row"><dt>' + esc(t('ck.sessionLabel')) + '</dt><dd>' + esc(S.signedIn ? t('ck.sessionActive') + ((S.user && S.user.email) ? ' · ' + S.user.email : '') : t('ck.sessionNone')) + '</dd></div>' +
      '<div class="meta-row"><dt>' + esc(t('ck.phonePresentLabel')) + '</dt><dd>' + esc(S.hasPhone ? t('ck.phoneStatusYes') : t('ck.phoneStatusNo')) + '</dd></div>' +
    '</dl>';
    h += '<p class="demo-foot">' + esc(t('footer.demo')) + '</p>';
    return h;
  }

  function renderScreen() {
    switch (S.screen) {
      case 'register': return registerCard();
      case 'verifyEmail': return verifyEmailCard();
      case 'signIn': return signInCard();
      case 'verifySignIn': return verifySignInCard();
      case 'forgot': return forgotCard();
      case 'reset': return resetCard();
      case 'account': return accountCard();
      case 'checkout': return checkoutCard();
      default: return registerCard();
    }
  }

  function renderApp(opts) {
    opts = opts || {};
    const app = $('#app');
    if (!app) return;
    app.innerHTML = '<div class="auth-wrap"><div class="auth-grid">' +
      '<section class="auth-card" aria-labelledby="screenTitle">' + renderScreen() + '</section>' +
      contextPanel() +
    '</div></div>';
    renderProto();
    if (opts.focusTitle) {
      const title = $('#screenTitle');
      if (title) title.focus({ preventScroll: false });
      try { window.scrollTo({ top: 0, behavior: 'auto' }); } catch (e) { /* ignore */ }
    }
  }

  function focusFirstInvalid() {
    const f = $('#app [aria-invalid="true"]');
    if (f) f.focus();
  }

  /* ---------- prototype controls ---------- */
  function chipBtn(attr, value, label, active) {
    return '<button type="button" ' + attr + '="' + esc(value) + '" class="' + (active ? 'on' : '') + '">' + esc(label) + '</button>';
  }
  function renderProto() {
    const sc = $('#protoScreens');
    if (sc) sc.innerHTML = SCREEN_ORDER.map(s => chipBtn('data-proto-screen', s, t('screen.' + s), S.screen === s)).join('');
    const st = $('#protoStates');
    if (st) st.innerHTML = (SCREEN_STATES[S.screen] || ['default']).map(s => chipBtn('data-proto-state', s, t('state.' + s), S.state === s)).join('');
    const se = $('#protoSession');
    if (se) se.innerHTML = chipBtn('data-proto-session', 'guest', t('proto.sessionGuest'), !S.signedIn) +
      chipBtn('data-proto-session', 'signedin', t('proto.sessionSignedin'), S.signedIn);
    const ph = $('#protoPhone');
    if (ph) ph.innerHTML = chipBtn('data-proto-phone', 'no', t('proto.phoneNo'), !S.hasPhone) +
      chipBtn('data-proto-phone', 'yes', t('proto.phoneYes'), S.hasPhone);
    const la = $('#protoLang');
    if (la) la.innerHTML = chipBtn('data-proto-lang', 'en', t('proto.langEn'), lang === 'en') +
      chipBtn('data-proto-lang', 'ar', 'العربية', lang === 'ar');
    const th = $('#protoTheme');
    if (th) th.innerHTML = chipBtn('data-proto-theme', 'light', t('proto.themeLight'), theme === 'light') +
      chipBtn('data-proto-theme', 'dark', t('proto.themeDark'), theme === 'dark');
    const vp = $('#protoViewport');
    if (vp) vp.innerHTML = ['narrow', 'mobile', 'tablet', 'desktop'].map(v =>
      chipBtn('data-proto-viewport', v, t('proto.viewport' + v.charAt(0).toUpperCase() + v.slice(1)), viewport === v)).join('');
  }

  /* ---------- navigation & flows ---------- */
  function go(screen, opts) {
    opts = opts || {};
    clearTimeout(timer);
    if (!SCREEN_ORDER.includes(screen)) screen = 'register';
    S.screen = screen;
    S.state = opts.state || 'default';
    S.errors = {};
    S.notice = opts.notice || null;
    S.signingOut = false;
    if (screen === 'verifyEmail' && !S.email) S.email = (S.form.register && S.form.register.email && S.form.register.email.trim()) || S.user.email || DEFAULT_USER.email;
    if (screen === 'verifySignIn' && !S.email) S.email = (S.form.signIn && S.form.signIn.email && S.form.signIn.email.trim()) || S.user.email || DEFAULT_USER.email;
    if (screen === 'reset') {
      if (!S.form.reset) S.form.reset = { email: S.email || '' };
      if (!S.form.reset.email) S.form.reset.email = S.email || '';
    }
    try { history.replaceState(null, '', '#' + ROUTES[screen]); } catch (e) { /* ignore */ }
    persist();
    renderApp({ focusTitle: true });
    if (opts.toast) toast(t(opts.toast));
  }

  function setValidationState(errs) {
    S.errors = errs;
    S.state = S.screen === 'reset' ? 'policyError' : 'validation';
    renderApp();
    focusFirstInvalid();
  }

  function handleSubmit(screen) {
    if (S.state === 'loading') return;
    const f = S.form[screen] || {};
    if (screen === 'register') {
      const fullName = (f.fullName || '').trim();
      const email = (f.email || '').trim().toLowerCase();
      const password = f.password || '';
      const errs = {};
      if (!fullName) errs.fullName = 'err.nameReq';
      if (!email) errs.email = 'err.emailReq'; else if (!EMAIL_RE.test(email)) errs.email = 'err.emailFmt';
      if (!password) errs.password = 'err.pwReq'; else if (password.length < 8) errs.password = 'err.pwMin';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(850, () => {
        S.pending = { fullName, email };
        S.email = email;
        S.form.verifyEmail = { code: '' };
        S.form.register = Object.assign({}, S.form.register, { email });
        go('verifyEmail', { toast: 'toast.codeSent' });
      });
      return;
    }
    if (screen === 'verifyEmail') {
      const code = ((f.code || '')).trim();
      const errs = {};
      if (!code) errs.code = 'err.codeReq'; else if (!/^\d{6}$/.test(code)) errs.code = 'err.codeFmt';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(900, () => {
        S.signedIn = true;
        if (S.pending) {
          S.user = { fullName: S.pending.fullName, email: S.pending.email, authMethods: ['email'] };
          S.email = S.pending.email;
        } else if (!S.user) {
          S.user = Object.assign({}, DEFAULT_USER);
        }
        S.pending = null;
        const dest = S.returnTo === 'checkout' ? 'checkout' : 'account';
        S.returnTo = null;
        go(dest, { toast: 'toast.welcomeBack' });
      });
      return;
    }
    if (screen === 'signIn') {
      const email = (f.email || '').trim().toLowerCase();
      const password = f.password || '';
      const errs = {};
      if (!email) errs.email = 'err.emailReq'; else if (!EMAIL_RE.test(email)) errs.email = 'err.emailFmt';
      if (!password) errs.password = 'err.pwReq';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(850, () => {
        S.email = email;
        S.user = { fullName: (S.user && S.user.fullName) || DEFAULT_USER.fullName, email: email, authMethods: ['email'] };
        S.form.verifySignIn = { code: '' };
        go('verifySignIn', { toast: 'toast.codeSent' });
      });
      return;
    }
    if (screen === 'verifySignIn') {
      const code = ((f.code || '')).trim();
      const errs = {};
      if (!code) errs.code = 'err.codeReq'; else if (!/^\d{6}$/.test(code)) errs.code = 'err.codeFmt';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(900, () => {
        S.signedIn = true;
        S.pending = null;
        const dest = S.returnTo === 'checkout' ? 'checkout' : 'account';
        S.returnTo = null;
        go(dest, { toast: 'toast.welcomeBack' });
      });
      return;
    }
    if (screen === 'forgot') {
      const email = (f.email || '').trim().toLowerCase();
      const errs = {};
      if (!email) errs.email = 'err.emailReq'; else if (!EMAIL_RE.test(email)) errs.email = 'err.emailFmt';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(850, () => {
        S.email = email;
        S.form.forgot = { email: email };
        S.form.reset = { email: email, code: '', password: '', confirm: '' };
        S.state = 'success';
        renderApp({ focusTitle: true });
      });
      return;
    }
    if (screen === 'reset') {
      const email = (f.email || '').trim().toLowerCase();
      const code = ((f.code || '')).trim();
      const password = f.password || '';
      const confirm = f.confirm || '';
      const errs = {};
      if (!email) errs.email = 'err.emailReq'; else if (!EMAIL_RE.test(email)) errs.email = 'err.emailFmt';
      if (!code) errs.code = 'err.codeReq'; else if (!/^\d{6}$/.test(code)) errs.code = 'err.codeFmt';
      if (!password) errs.password = 'err.pwReq'; else if (password.length < 8) errs.password = 'err.pwMin';
      if (!confirm) errs.confirm = 'err.confirmReq'; else if (confirm !== password) errs.confirm = 'err.confirmMatch';
      if (Object.keys(errs).length) return setValidationState(errs);
      S.errors = {}; S.state = 'loading'; renderApp();
      runAfter(950, () => {
        S.email = email;
        S.signedIn = false;
        S.state = 'success';
        persist();
        renderApp({ focusTitle: true });
      });
      return;
    }
  }

  function startGoogle() {
    if (S.state === 'loading' || S.state === 'googleLoading') return;
    S.state = 'googleLoading';
    S.errors = {};
    renderApp();
    runAfter(950, () => {
      S.signedIn = true;
      S.pending = null;
      const val = (S.form[S.screen] && S.form[S.screen].email) || '';
      const email = (val.trim().toLowerCase()) || (S.user && S.user.email) || DEFAULT_USER.email;
      const fullName = (S.form.register && S.form.register.fullName && S.form.register.fullName.trim()) || (S.form.signIn && S.form.signIn.fullName) || 'Nour Hassan';
      S.user = { fullName: fullName, email: email, authMethods: ['google'] };
      S.email = email;
      const dest = S.returnTo === 'checkout' ? 'checkout' : 'account';
      S.returnTo = null;
      go(dest, { toast: 'toast.googleSignedIn' });
    });
  }

  function handleAction(action) {
    if (!action) return;
    if (action === 'google') { startGoogle(); return; }
    if (action === 'reset-state') { S.state = 'default'; S.errors = {}; renderApp(); return; }
    if (action === 'retry-register' || action === 'retry-register-delivery') {
      const f = S.form.register || {};
      const email = (f.email || '').trim().toLowerCase() || S.email || DEFAULT_USER.email;
      const fullName = (f.fullName || '').trim() || 'Nour Hassan';
      S.state = 'loading'; S.errors = {};
      renderApp();
      runAfter(850, () => {
        S.pending = { fullName, email };
        S.email = email;
        S.form.verifyEmail = { code: '' };
        go('verifyEmail', { toast: 'toast.codeSent' });
      });
      return;
    }
    if (action === 'resend-verify') {
      if (S.state === 'resendLoading' || S.state === 'loading') return;
      S.state = 'resendLoading'; S.errors = {};
      renderApp();
      runAfter(750, () => {
        S.state = 'default';
        renderApp();
        toast(t('ver.resentToast'));
      });
      return;
    }
    if (action === 'restart-signin') {
      go('signIn', { notice: 'newCode' });
      return;
    }
    if (action === 'to-reset') {
      S.state = 'default';
      go('reset');
      return;
    }
    if (action === 'post-reset-signin') {
      go('signIn', { notice: 'passwordReset' });
      return;
    }
    if (action === 'retry-forgot') {
      const email = ((S.form.forgot && S.form.forgot.email) || '').trim().toLowerCase() || S.email || DEFAULT_USER.email;
      S.state = 'loading'; S.errors = {};
      renderApp();
      runAfter(850, () => {
        S.email = email;
        S.form.forgot = { email: email };
        S.form.reset = { email: email, code: '', password: '', confirm: '' };
        S.state = 'success';
        renderApp({ focusTitle: true });
      });
      return;
    }
    if (action === 'resend-reset') {
      toast(t('rp.resendToast'));
      return;
    }
    if (action === 'reset-request-new') {
      S.form.forgot = { email: ((S.form.reset && S.form.reset.email) || S.email || '').trim() };
      go('forgot');
      return;
    }
    if (action === 'checkout-signin') {
      S.returnTo = 'checkout';
      S.form.signIn = S.form.signIn || {};
      if (!S.form.signIn.email && S.email) S.form.signIn.email = S.email;
      go('signIn', { notice: 'returnCheckout' });
      return;
    }
    if (action === 'checkout-register') {
      S.returnTo = 'checkout';
      go('register', { notice: 'returnCheckout' });
      return;
    }
    if (action === 'add-phone') {
      S.hasPhone = true;
      persist();
      renderApp();
      toast(t('ck.phoneAddedToast'));
      return;
    }
    if (action === 'continue-checkout') {
      toast(t('ck.allowedToast'));
      return;
    }
    if (action === 'signout') {
      if (S.signingOut) return;
      S.signingOut = true;
      renderApp();
      runAfter(650, () => {
        S.signedIn = false;
        S.signingOut = false;
        S.returnTo = null;
        go('signIn', { notice: 'signedOut' });
        toast(t('ac.signedOutToast'));
      });
      return;
    }
  }

  /* ---------- events ---------- */
  document.addEventListener('click', e => {
    const target = e.target;
    if (!target || !target.closest) return;

    const protoToggle = target.closest('#protoToggle');
    if (protoToggle) {
      const panel = $('#protoPanel');
      const open = panel.hidden;
      panel.hidden = !open;
      protoToggle.setAttribute('aria-expanded', String(open));
      return;
    }
    const pScreen = target.closest('[data-proto-screen]');
    if (pScreen) { go(pScreen.getAttribute('data-proto-screen')); return; }
    const pState = target.closest('[data-proto-state]');
    if (pState) {
      S.state = pState.getAttribute('data-proto-state');
      S.errors = {};
      S.notice = null;
      if (S.screen === 'forgot' && S.state === 'success' && !S.email) S.email = (S.form.forgot && S.form.forgot.email) || DEFAULT_USER.email;
      renderApp();
      return;
    }
    const pSession = target.closest('[data-proto-session]');
    if (pSession) {
      S.signedIn = pSession.getAttribute('data-proto-session') === 'signedin';
      if (S.signedIn && !S.user) S.user = Object.assign({}, DEFAULT_USER);
      S.state = 'default'; S.errors = {}; S.notice = null;
      persist();
      renderApp();
      return;
    }
    const pPhone = target.closest('[data-proto-phone]');
    if (pPhone) {
      S.hasPhone = pPhone.getAttribute('data-proto-phone') === 'yes';
      S.state = 'default';
      persist();
      renderApp();
      return;
    }
    const pLang = target.closest('[data-proto-lang]');
    if (pLang) { setLang(pLang.getAttribute('data-proto-lang')); return; }
    const pTheme = target.closest('[data-proto-theme]');
    if (pTheme) { setTheme(pTheme.getAttribute('data-proto-theme')); return; }
    const pViewport = target.closest('[data-proto-viewport]');
    if (pViewport) { setViewport(pViewport.getAttribute('data-proto-viewport')); return; }

    if (target.closest('#langBtn')) { setLang(lang === 'en' ? 'ar' : 'en'); return; }
    if (target.closest('#themeBtn')) { setTheme(theme === 'dark' ? 'light' : 'dark'); return; }

    const pwToggle = target.closest('[data-pw-toggle]');
    if (pwToggle) {
      const wrap = pwToggle.closest('.pw-wrap');
      const input = wrap && wrap.querySelector('input');
      if (!input) return;
      const show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      pwToggle.setAttribute('aria-pressed', String(show));
      pwToggle.setAttribute('aria-label', t(show ? 'form.hidePw' : 'form.showPw'));
      pwToggle.innerHTML = ic(show ? 'eye-off' : 'eye');
      input.focus();
      return;
    }

    const focusField = target.closest('[data-focus-field]');
    if (focusField) {
      const name = focusField.getAttribute('data-focus-field');
      const input = document.querySelector('#screenForm [name="' + name + '"]');
      if (input) input.focus();
      return;
    }

    const goEl = target.closest('[data-go]');
    if (goEl) {
      const targetScreen = goEl.getAttribute('data-go');
      const prefill = goEl.hasAttribute('data-prefill-email');
      if (targetScreen === 'forgot') {
        const fromSignIn = (S.form.signIn && S.form.signIn.email) || '';
        S.form.forgot = { email: prefill && fromSignIn ? fromSignIn.trim() : (S.form.forgot && S.form.forgot.email) || '' };
      }
      if (targetScreen === 'signIn' && prefill && S.screen === 'register') {
        const regEmail = (S.form.register && S.form.register.email) || '';
        S.form.signIn = Object.assign({}, S.form.signIn, { email: regEmail.trim() });
      }
      if (targetScreen === 'reset' && !S.form.reset) S.form.reset = { email: S.email || '' };
      go(targetScreen);
      return;
    }

    const actionEl = target.closest('[data-action]');
    if (actionEl) { handleAction(actionEl.getAttribute('data-action')); return; }
  });

  document.addEventListener('submit', e => {
    const form = e.target.closest('form[data-screen]');
    if (!form) return;
    e.preventDefault();
    const values = {};
    const formData = new FormData(form);
    formData.forEach((v, k) => { values[k] = String(v); });
    S.form[S.screen] = Object.assign({}, S.form[S.screen] || {}, values);
    handleSubmit(form.dataset.screen);
  });

  document.addEventListener('input', e => {
    const el = e.target;
    if (!el || !el.closest || !el.closest('#screenForm') || !el.name) return;
    let v = el.value;
    if (el.getAttribute('inputmode') === 'numeric') {
      const stripped = v.replace(/\D/g, '').slice(0, 6);
      if (stripped !== v) { v = stripped; el.value = stripped; }
    }
    const scr = S.screen;
    S.form[scr] = S.form[scr] || {};
    S.form[scr][el.name] = v;
    if (el.getAttribute('aria-invalid') === 'true') {
      el.removeAttribute('aria-invalid');
      const errEl = document.getElementById(el.id + '-err');
      if (errEl) errEl.hidden = true;
      delete S.errors[el.name];
      if (!Object.keys(S.errors).length) {
        const summary = $('.error-summary');
        if (summary) summary.hidden = true;
      }
    }
  });

  document.addEventListener('click', e => {
    const skip = e.target && e.target.closest && e.target.closest('.skip-link');
    if (!skip) return;
    e.preventDefault();
    const app = $('#app');
    if (app) app.focus();
  });

  window.addEventListener('hashchange', () => {
    const route = location.hash.replace(/^#\/?/, '');
    for (let i = 0; i < SCREEN_ORDER.length; i++) {
      if (ROUTES[SCREEN_ORDER[i]].slice(1) === route && S.screen !== SCREEN_ORDER[i]) {
        go(SCREEN_ORDER[i]);
        return;
      }
    }
  });

  document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
      const panel = $('#protoPanel');
      const toggle = $('#protoToggle');
      if (panel && !panel.hidden) {
        panel.hidden = true;
        if (toggle) toggle.setAttribute('aria-expanded', 'false');
      }
    }
  });

  /* ---------- init ---------- */
  (function init() {
    try {
      const savedLang = localStorage.getItem('heg-lang');
      if (savedLang === 'ar' || savedLang === 'en') lang = savedLang;
    } catch (e) { /* ignore */ }
    try {
      const saved = sessionStorage.getItem(STORE_KEY);
      if (saved) {
        const d = JSON.parse(saved);
        if (SCREEN_ORDER.includes(d.screen)) S.screen = d.screen;
        S.signedIn = !!d.signedIn;
        S.hasPhone = !!d.hasPhone;
        if (d.user && typeof d.user === 'object') S.user = Object.assign({}, DEFAULT_USER, d.user);
        if (typeof d.email === 'string') S.email = d.email;
        if (typeof d.returnTo === 'string') S.returnTo = d.returnTo;
      }
    } catch (e) { /* ignore */ }

    let params;
    try { params = new URLSearchParams(location.search); } catch (e) { params = new URLSearchParams(''); }
    if (params.get('lang') === 'ar' || params.get('lang') === 'en') lang = params.get('lang');
    theme = document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
    if (params.get('theme') === 'dark' || params.get('theme') === 'light') {
      theme = params.get('theme');
      document.documentElement.setAttribute('data-theme', theme);
    }
    const route = location.hash.replace(/^#\/?/, '');
    for (let i = 0; i < SCREEN_ORDER.length; i++) {
      if (ROUTES[SCREEN_ORDER[i]].slice(1) === route) { S.screen = SCREEN_ORDER[i]; break; }
    }
    const qScreen = params.get('screen');
    if (qScreen && SCREEN_ORDER.includes(qScreen)) S.screen = qScreen;
    const qState = params.get('state');
    if (qState) S.state = qState;
    const qSession = params.get('session');
    if (qSession === 'signedin') S.signedIn = true;
    else if (qSession === 'guest') S.signedIn = false;
    const qPhone = params.get('phone');
    if (qPhone === 'yes') S.hasPhone = true;
    else if (qPhone === 'no') S.hasPhone = false;
    const qViewport = params.get('viewport');
    if (['desktop', 'tablet', 'mobile', 'narrow'].includes(qViewport)) viewport = qViewport;
    const qEmail = params.get('email');
    if (qEmail) {
      S.email = qEmail;
      if (S.screen === 'reset') S.form.reset = { email: qEmail, code: '', password: '', confirm: '' };
      if (S.screen === 'verifyEmail') S.form.verifyEmail = { code: '' };
      if (S.screen === 'verifySignIn') S.form.verifySignIn = { code: '' };
    }
    if (!SCREEN_STATES[S.screen].includes(S.state)) S.state = 'default';
    S.errors = {};
    const frame = $('#previewFrame');
    if (frame) frame.dataset.viewport = viewport;
    try { history.replaceState(null, '', '#' + ROUTES[S.screen]); } catch (e) { /* ignore */ }
    applyLangUI();
    applyThemeUI();
    renderApp({ focusTitle: false });
    renderProto();
  })();
})();
