using Newtonsoft.Json;

namespace App.Framework.Srialization.Newtonsoft
{
    public class NewtonsoftSerilizer : ISerilizer
    {
        private readonly JsonSerializerSettings settings;

        public NewtonsoftSerilizer()
        {
            settings = new JsonSerializerSettings();
            settings.ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor;
        }

        public NewtonsoftSerilizer(JsonSerializerSettings settings)
        {
            this.settings = settings;
        }

        public string Serialize<T>(T input)
        {
            return JsonConvert.SerializeObject(input, settings);
        }
        public T Deserialize<T>(string input)
        {
            if(string.IsNullOrWhiteSpace(input))
                return default(T);

            return JsonConvert.DeserializeObject<T>(input);
        }
    }
}
