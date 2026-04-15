using BackendTestFramework.Core.Logs;

namespace BackendTestFramework.Exceptions
{
    public class ExceptionHandler : Exception
    {
        public ExceptionHandler(string errorMessage, TestMessageBuilder messageBuilder) : base(errorMessage)
        {
            messageBuilder.AddLogMessageText(errorMessage);
        }
    }
}