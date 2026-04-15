using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BackendTestFramework.Utils
{
    public class DecimalConverter : JsonConverter
    {
        public static readonly DecimalConverter Instance = new DecimalConverter();

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(decimal) || objectType == typeof(decimal?);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (!(reader.Value is string value))
            {
                if (objectType == typeof(decimal?))
                    return null;

                return default(decimal);
            }

            if (decimal.TryParse(value, out var result))
                return result;

            if (objectType == typeof(decimal?))
                return null;

            return default(decimal);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var d = default(decimal?);

            if (value != null)
            {
                d = value as decimal?;
                if (d.HasValue)
                    d = new decimal(decimal.ToDouble(d.Value));
            }

            JToken.FromObject(d ?? 0).WriteTo(writer);
        }
    }
}