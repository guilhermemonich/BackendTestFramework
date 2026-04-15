using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class OutputParametersInvalidPropertyException : ExceptionHandler
    {
        private const string _errorMessage = "The property '{0}' inputted in the OutputParameters doesn't exists in the response.";

        public OutputParametersInvalidPropertyException(string propertyName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName), messageBuilder) { }
    }
}