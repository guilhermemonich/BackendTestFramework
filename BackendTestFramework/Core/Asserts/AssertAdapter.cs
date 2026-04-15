using NUnit.Framework;

namespace BackendTestFramework.Core.Asserts
{
    public static class AssertAdapter
    {
        public static void AreEqual<T>(T expected, T obtained, string message = "")
            => Assert.That(obtained, Is.EqualTo(expected), message);

        public static void IsTrue(bool condition, string message = "")
            => Assert.That(condition, Is.True, message);

        public static void IsFalse(bool condition, string message = "")
            => Assert.That(condition, Is.False, message);

        public static void IsEmpty(string value, string message = "")
            => Assert.That(value, Is.Empty, message);

        public static void IsNotEmpty(string value, string message = "")
            => Assert.That(value, Is.Not.Empty, message);

        public static void Fail(string message)
            => Assert.Fail(message);
    }
}