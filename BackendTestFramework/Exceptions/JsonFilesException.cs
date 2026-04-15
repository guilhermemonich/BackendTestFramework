using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class JsonFilesException : ExceptionHandler
    {
        private const string _errorMessage = "The file '{0}' inputted in the SetupJsonFiles or TearDownJsonFiles was not found.";

        public JsonFilesException(string propertyName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName), messageBuilder) { }
    }
}