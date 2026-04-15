using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class InputParametersInvalidPropertyException : ExceptionHandler
    {
        private const string _errorMessage = "The property '{0}' inputted in the InputParameters doesn't exists in the object.";

        public InputParametersInvalidPropertyException(string propertyName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName), messageBuilder) { }
    }
}