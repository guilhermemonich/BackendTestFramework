using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class UnexpectedSatusCodeException : ExceptionHandler
    {
        private const string _errorMessage = "This error occurs because the StatusResponse was different from what was expected. Expected Status: {0}. Obtained Status: {1}";

        public UnexpectedSatusCodeException(int expected, int obtained, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, expected, obtained), messageBuilder) { }
    }
}