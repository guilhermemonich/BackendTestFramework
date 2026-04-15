using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class OutputParametersByObjectInvalidObjectException : ExceptionHandler
    {
        private const string _errorMessage = "The object name '{0}' inputted in the OutputParametersByObject doesn't exists in the response.";

        public OutputParametersByObjectInvalidObjectException(string objectName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, objectName), messageBuilder) { }
    }
}