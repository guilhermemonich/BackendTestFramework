using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersByObjectWrongQuantityReturnException : ExceptionHandler
    {
        private const string _errorMessage = "The filter(s) of the InputParameterByObject return {0} records, but was expected {1}";

        public InputParametersByObjectWrongQuantityReturnException(int expected, int obtained, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, obtained, expected), messageBuilder) { }
    }
}