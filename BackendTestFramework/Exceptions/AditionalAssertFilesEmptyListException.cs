using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class AditionalAssertFilesEmptyListException : ExceptionHandler
    {
        private const string _errorMessage = "You are trying to input contendObtained in a empty AditionalAssertFiles list. Setup this list in TestData json";

        public AditionalAssertFilesEmptyListException(TestMessageBuilder messageBuilder)
            : base(_errorMessage, messageBuilder) { }
    }
}