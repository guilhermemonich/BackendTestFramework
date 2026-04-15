using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersWrongQuantityReturnException : ExceptionHandler
    {
        private const string _errorMessage = "The filter(s) of the InputParameter return {0} records, but was expected {1}";

        public InputParametersWrongQuantityReturnException(int expected, int obtained, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, obtained, expected), messageBuilder) { }
    }
}