using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersNoDataReturnException : ExceptionHandler
    {
        private const string _errorMessage = "The filter(s) of the InputParameter return no data, but the expected was 1 record";

        public InputParametersNoDataReturnException(TestMessageBuilder messageBuilder)
            : base(_errorMessage, messageBuilder) { }
    }
}