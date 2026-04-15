using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class SortByInvalidPropertyException : ExceptionHandler
    {
        private const string _errorMessage = "The property '{0}' inputted in the SortBy doesn't exists in the object.";

        public SortByInvalidPropertyException(string propertyName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName), messageBuilder) { }
    }
}