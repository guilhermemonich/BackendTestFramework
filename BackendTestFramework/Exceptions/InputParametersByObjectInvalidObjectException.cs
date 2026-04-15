using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersByObjectInvalidObjectException : ExceptionHandler
    {
        private const string _errorMessage = "The object name '{0}' inputted in the InputParametersByObject doesn't exists in the response.";

        public InputParametersByObjectInvalidObjectException(string objectName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, objectName), messageBuilder)
        {

        }
    }
}