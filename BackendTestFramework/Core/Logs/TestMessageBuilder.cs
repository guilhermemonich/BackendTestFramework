using System.Text;
using RestSharp;
using NUnit.Framework.Interfaces;
using BackendTestFramework.Constants;
using BackendTestFramework.Interfaces;
using BackendTestFramework.Services.Http;
using BackendTestFramework.Utils;

namespace BackendTestFramework.Core.Logs
{
    public class TestMessageBuilder : ITestMessageBuilder
    {
        private StringBuilder LogMessage { get; }

        public TestMessageBuilder()
        {
            LogMessage = new StringBuilder();
        }

        public string GetLogMessage()
        {
            return LogMessage.ToString();
        }

        public void AddLogMessageText(string text)
        {
            LogMessage.AppendLine(text);
        }

        private void AddLogMessageEmptyLine()
        {
            AddLogMessageText(string.Empty);
        }

        //Just for tests - Refactor this later
        public void AddTestInfo(string testControllerName, string testClassName, string testMethodName, string testData, RestResponse response)
        {
            AddInputParametersInfo(testData);
            AddTestContextInfo(testControllerName, testClassName, testMethodName);
            AddRequestAndReponseInfo(response);
            AddLogMessageEmptyLine();
            AddLogMessageText(LogDescriptions.FieldAsserts);
        }

        private void AddRequestAndReponseInfo(RestResponse response)
        {
            AddLogMessageEmptyLine();
            AddLogMessageText(LogDescriptions.ResponseInfos);
            AddLogMessageText(string.Concat(LogDescriptions.AbsolutePath, response.ResponseUri.AbsolutePath));
            AddLogMessageText(string.Concat(LogDescriptions.AbsoluteUri, response.ResponseUri.AbsoluteUri));
        }

        public void AddTestInfo(string testControllerName, string testClassName, string testMethodName, string testData, BaseHttpResponse response)
        {
            AddInputParametersInfo(testData);
            AddTestContextInfo(testControllerName, testClassName, testMethodName);
            AddRequestAndReponseInfo(response);
            AddLogMessageEmptyLine();
            AddLogMessageText(LogDescriptions.FieldAsserts);
        }

        private void AddInputParametersInfo(string testData)
        {
            AddLogMessageText(LogDescriptions.InputParameters);
            AddLogMessageText(testData);
        }

        private void AddTestContextInfo(string testControllerName, string testClassName, string testMethodName)
        {
            AddLogMessageEmptyLine();
            AddLogMessageText(LogDescriptions.TestContextInfos);
            AddLogMessageText(string.Concat(LogDescriptions.Summary, testControllerName));
            AddLogMessageText(string.Concat(LogDescriptions.ClassName, testClassName));
            AddLogMessageText(string.Concat(LogDescriptions.TestName, testMethodName));
            AddLogMessageText(string.Concat(LogDescriptions.TestAssembly, TestNameHelper.GetTestAssembly()));
        }

        private void AddRequestAndReponseInfo(BaseHttpResponse response)
        {
            AddLogMessageEmptyLine();
            AddLogMessageText(LogDescriptions.ResponseInfos);
            AddLogMessageText(string.Concat(LogDescriptions.AbsolutePath, response.AbsolutePath));
            AddLogMessageText(string.Concat(LogDescriptions.AbsoluteUri, response.AbsoluteUri));
        }

        public void AddTestAssertFieldInfo(string fieldName, string expected, string obtained)
        {
            AddLogMessageText($"{fieldName} Expected: {expected} | {fieldName} Obtained: {obtained}");
        }

        public void AddTestAssertIsTrueFieldInfo(string fieldName, bool obtained)
        {
            AddLogMessageText($"Field Name Expected: {fieldName} | Obtained: {obtained}");
        }

        public void AddTestAssertIsFalseFieldInfo(string fieldName, bool obtained)
        {
            AddLogMessageText($"Field Name Expected: {fieldName} | Obtained: {obtained}");
        }

        public void AddTestAssertIsFalseRecordExistsInfo(int id, bool obtained)
        {
            AddLogMessageText($"Record ID: {id} | Exists in DB: {obtained}. Expected: False");
        }

        public void AddAssertingFileInfo()
        {
            AddLogMessageText(LogDescriptions.AssertingFiles);
        }

        public void AddTestCodeErrorInfo(Exception ex)
        {
            AddLogMessageText(string.Concat(LogDescriptions.ErrorMessage, ex.Message));
            AddLogMessageText(string.Concat(LogDescriptions.StackTrace, ex.StackTrace));
        }

        public void AddTestResult(TestStatus testStatus)
        {
            AddLogMessageText(string.Concat(LogDescriptions.TestResult, testStatus));
            AddLogMessageText(LogDescriptions.TestFinished);
        }
    }
}