using NUnit.Framework.Interfaces;
using BackendTestFramework.Services.Http;

namespace BackendTestFramework.Interfaces
{
    interface ITestMessageBuilder
    {
        string GetLogMessage();
        void AddLogMessageText(string text);
        void AddTestInfo(string testControllerName, string testClassName, string testMethodName, string testData, BaseHttpResponse response);
        void AddTestAssertFieldInfo(string fieldName, string expected, string obtained);
        void AddTestAssertIsTrueFieldInfo(string fieldName, bool obtained);
        void AddTestAssertIsFalseFieldInfo(string fieldName, bool obtained);
        void AddTestAssertIsFalseRecordExistsInfo(int id, bool obtained);
        void AddAssertingFileInfo();
        void AddTestCodeErrorInfo(Exception ex);
        void AddTestResult(TestStatus testStatus);
    }
}