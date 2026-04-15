using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class OutputParametersByObjectInvalidPropertyException : ExceptionHandler
    {
        private const string _errorMessage = "The property '{0}' inputted in the OutputParametersByObject doesn't exists in the object '{1}'.";

        public OutputParametersByObjectInvalidPropertyException(string propertyName, string objectName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName, objectName), messageBuilder) { }
    }
}