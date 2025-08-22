namespace App.Framework
{
    public static class DefaultMessages
    {
        private static Dictionary<string, string> messages = new();
        public static void SetMessage(string key, string value) 
        {
            messages.TryAdd(key, value);
        }
        public static string GetMessage(string key, string defaultValue = null) 
        {
            messages.TryGetValue(key, out var value);

            if (defaultValue is null)
                defaultValue = key;

            if (string.IsNullOrEmpty(value))
                value = defaultValue;

            return value;
        }

        public static class Keys 
        {
            public static class Messages 
            {
                public const string Success = "Messages.Success";
            }

            public static class Errors 
            {
                public const string NotFound = "Errors.NotFound";
                public const string Internal = "Errors.Internal";
                public const string BadRequest = "Errors.BadRequest";
                public const string Unauthorized = "Errors.Unauthorized";
                public const string UnprocessableEntity = "Errors.UnprocessableEntity";
                public const string Conflict = "Errors.Conflict";
                public const string Concurrency = "Errors.Concurrency";
                public const string PreconditionFailed = "Errors.PreconditionFailed";
            }
        }
    }
}
