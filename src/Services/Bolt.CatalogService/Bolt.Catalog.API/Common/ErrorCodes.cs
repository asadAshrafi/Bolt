namespace Bolt.Catalog.API.Common
{
    public static class ErrorCodes
    {
        // General
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
        public const string ValidationError = "VALIDATION_ERROR";

        // Product
        public const string ProductNotFound = "PRODUCT_NOT_FOUND";
        public const string ProductAlreadyExists = "PRODUCT_ALREADY_EXISTS";

        // Category
        public const string CategoryNotFound = "CATEGORY_NOT_FOUND";

        // Auth (future)
        public const string Unauthorized = "UNAUTHORIZED";
    }
}
