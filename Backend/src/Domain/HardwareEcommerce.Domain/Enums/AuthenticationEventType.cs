namespace HardwareEcommerce.Domain.Enums;

public enum AuthenticationEventType
{
    RegistrationSubmitted = 1,
    RegistrationUpdated = 2,
    VerificationCodeIssued = 3,
    EmailDeliveryFailed = 4,
    RegistrationVerified = 5,
    RegistrationVerificationFailed = 6,
    SignInStep1Succeeded = 7,
    SignInStep1Failed = 8,
    SignInStep1RateLimited = 9,
    SignInTokenIssued = 10,
    SignInStep2Succeeded = 11,
    SignInStep2Failed = 12,
    GoogleSignInStarted = 13,
    SignInWithGoogleSucceeded = 14,
    SignInWithGoogleFailed = 15,
    GoogleLoginLinked = 16,
    GoogleAccountActivated = 17,
    PasswordResetRequested = 18,
    PasswordResetCompleted = 19,
    PasswordResetFailed = 20,
    SessionCreated = 21,
    TokenRefreshed = 22,
    RefreshTokenReuseDetected = 23,
    SessionRevoked = 24,
    SignedOut = 25
}
