using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersByObjectNoDataReturnException : ExceptionHandler
    {
        private const string _errorMessage = "The filter(s) of the InputParameterByObject return no data, but the expected was 1 record";

        public InputParametersByObjectNoDataReturnException(TestMessageBuilder messageBuilder)
            : base(_errorMessage, messageBuilder) { }
    }
}