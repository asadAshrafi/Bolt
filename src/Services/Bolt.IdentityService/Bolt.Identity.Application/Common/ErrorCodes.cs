namespace Bolt.Identity.Application.Common
{
    public record Error(string Code, string Message);

    public static class ErrorCodes
    {
        // General
        public static readonly Error InternalServerError = new(
            "INTERNAL_SERVER_ERROR", "An unexpected error occurred on the server.");
        public static readonly Error ValidationError = new(
            "VALIDATION_ERROR", "One or more validation errors occurred.");

        // Product
        public static readonly Error ProductNotFound = new(
            "PRODUCT_NOT_FOUND", "The requested product was not found.");
        public static readonly Error ProductAlreadyExists = new(
            "PRODUCT_ALREADY_EXISTS", "A product with the same details already exists.");

        // Category
        public static readonly Error CategoryNotFound = new(
            "CATEGORY_NOT_FOUND", "The requested category was not found.");

        // Auth
        public static readonly Error Unauthorized = new(
            "UNAUTHORIZED", "You are not authorized to access this resource.");


        // --- Registration ---
        public static readonly Error EmailAlreadyExists = new(
            "EMAIL_ALREADY_EXISTS", "An account with this email already exists.");

        // --- Email verification ---
        public static readonly Error InvalidOrExpiredVerificationLink = new(
            "INVALID_VERIFICATION_LINK", "Invalid or expired verification link.");

        // --- Login ---
        public static readonly Error InvalidCredentials = new(
            "INVALID_CREDENTIALS", "Invalid email or password.");

        public static readonly Error AccountLockedOut = new(
            "ACCOUNT_LOCKED_OUT", "Account temporarily locked. Try again later.");

        public static readonly Error EmailNotVerified = new(
            "EMAIL_NOT_VERIFIED", "Please verify your email before logging in.");

        // --- Refresh token ---
        public static readonly Error InvalidRefreshToken = new(
            "INVALID_REFRESH_TOKEN", "Invalid refresh token.");

        public static readonly Error RefreshTokenReuseDetected = new(
            "REFRESH_TOKEN_REUSE_DETECTED",
            "Refresh token invalid. All sessions have been revoked for security.");
    }
}