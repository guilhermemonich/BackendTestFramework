using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class SqlFilesException : ExceptionHandler
    {
        private const string _errorMessage = "The file '{0}' inputted in the SetupSqlFiles or TearDownSqlFiles was not found.";

        public SqlFilesException(string propertyName, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, propertyName), messageBuilder) { }
    }
}