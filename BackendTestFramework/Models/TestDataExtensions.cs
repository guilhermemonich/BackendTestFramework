namespace BackendTestFramework.Models
{
    public static class TestDataExtensions
    {
        public static void NormalizeAll(this IEnumerable<TestData>? list)
        {
            if (list is null) return;
            foreach (var testData in list)
                testData?.Normalize();
        }
    }
}