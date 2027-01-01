namespace Application;

public static class ErrorCatalog
{
    public static class Category
    {
        public const string NotFound = $"{nameof(Category)}.{nameof(NotFound)}";
        public const string NameArExists = $"{nameof(Category)}.{nameof(NameArExists)}";
        public const string NameEnExists = $"{nameof(Category)}.{nameof(NameEnExists)}";
        public const string Failure = $"{nameof(Category)}.{nameof(Failure)}";
        public const string DeleteFailed = $"{nameof(Category)}.{nameof(DeleteFailed)}";
    }
}
