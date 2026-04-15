using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class AditionalAssertFilesNonexistentIdException : ExceptionHandler
    {
        private const string _errorMessage = "The id '{0}' that you are trying to insert contentObtained doesn't exists in AditionalAssertFiles list.";

        public AditionalAssertFilesNonexistentIdException(int id, TestMessageBuilder messageBuilder)
            : base(string.Format(_errorMessage, id), messageBuilder)
        {

        }
    }
}