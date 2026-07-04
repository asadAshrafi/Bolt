namespace Bolt.Catalog.Application.Common
{
    public record Error(string Code, string Message);

    public static class ErrorCodes
    {
        // General
        public static readonly Error InternalServerError = new("INTERNAL_SERVER_ERROR", "An unexpected error occurred on the server.");
        public static readonly Error ValidationError = new("VALIDATION_ERROR", "One or more validation errors occurred.");

        // Product
        public static readonly Error ProductNotFound = new("PRODUCT_NOT_FOUND", "The requested product was not found.");
        public static readonly Error ProductAlreadyExists = new("PRODUCT_ALREADY_EXISTS", "A product with the same details already exists.");

        // Category
        public static readonly Error CategoryNotFound = new("CATEGORY_NOT_FOUND", "The requested category was not found.");

        // Auth
        public static readonly Error Unauthorized = new("UNAUTHORIZED", "You are not authorized to access this resource.");
    }
}
