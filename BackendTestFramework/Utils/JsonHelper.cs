using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BackendTestFramework.Utils
{
    public class JsonHelper
    {
        public static T JsonDeserialize<T>(string stringJson)
        {
            return JsonConvert.DeserializeObject<T>(stringJson);
        }

        public static object JsonDeserializeGeneric(string stringJson)
        {
            return JsonConvert.DeserializeObject(stringJson);
        }

        public static T JsonDeserializeWithDecimal<T>(string stringJson)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { DecimalConverter.Instance }
            };
            return JsonConvert.DeserializeObject<T>(stringJson, settings);
        }

        public static string JsonSerialize(object classType)
        {
            return JsonConvert.SerializeObject(classType);
        }

        public static string JsonSerializeWithDecimal(object classType)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                FloatParseHandling = FloatParseHandling.Decimal,
                Converters = new List<JsonConverter> { DecimalConverter.Instance }
            };
            return JsonConvert.SerializeObject(classType, settings);
        }

        public static string JsonPretty(string json)
        {
            return JValue.Parse(json).ToString(Formatting.Indented);
        }
    }
}