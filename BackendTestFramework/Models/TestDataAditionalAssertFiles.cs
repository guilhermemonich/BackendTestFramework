using System.Text;
using Newtonsoft.Json;

namespace BackendTestFramework.Models
{
    public class TestDataAditionalAssertFiles()
    {
        public int Id { get; set; }
        public bool IsFileNameCustomized { get; set; }
        public string? FileName { get; set; }
        public string? ContentObtained { get; set; }
        public string? EncodingName { get; set; }
        [JsonIgnore]
        public Encoding? ResolvedEncoding { get; set; }
    }
}