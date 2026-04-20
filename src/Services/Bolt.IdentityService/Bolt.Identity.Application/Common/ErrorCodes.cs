namespace Bolt.Identity.Application.Common
{
    public static class ErrorCodes
    {
        // General
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
        public const string ValidationError = "VALIDATION_ERROR";

        // 🔐 Authentication
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
        public const string Unauthorized = "UNAUTHORIZED";
        public const string TokenExpired = "TOKEN_EXPIRED";
        public const string InvalidToken = "INVALID_TOKEN";

        // 👤 User
        public const string UserAlreadyExists = "USER_ALREADY_EXISTS";
        public const string UserNotFound = "USER_NOT_FOUND";

        // 🔑 Password
        public const string InvalidPassword = "INVALID_PASSWORD";
        public const string WeakPassword = "WEAK_PASSWORD";

        // 📧 Email
        public const string InvalidEmail = "INVALID_EMAIL";
        public const string EmailNotVerified = "EMAIL_NOT_VERIFIED";

        // 🧾 Validation
        public const string InvalidRequest = "INVALID_REQUEST";
        public const string InvalidJson = "INVALID_JSON";

    }
}
