using log4net;
using System.Text;
using NUnit.Framework;
using BackendTestFramework.Constants;
using BackendTestFramework.Interfaces;
using BackendTestFramework.Utils;

namespace BackendTestFramework.Core.Logs
{
    public class TestLogger : ITestLogger
    {
        private ILog _logger;
        private TestMessageBuilder _messageBuilder;

        public TestLogger(ILog logger, ref TestMessageBuilder messageBuilder)
        {
            _messageBuilder = messageBuilder;
            _logger = logger;
        }

        private void AddLogInfo(string logInfo)
        {
            _logger.Info(logInfo);
        }

        public void SetLogInfo(string logInfo, string testName)
        {
            GlobalContext.Properties["LogFileName"] = string.Concat(testName, FileExtensions.Text);

            string pathConfigFile = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $@"..\..\..\Log4net.config"));
            log4net.Config.XmlConfigurator.Configure(new FileInfo(pathConfigFile));

            AddLogInfo(LogDescriptions.Dashes);
            AddLogInfo(string.Concat(LogDescriptions.ExecutionStarted, testName));
            AddLogInfo(LogDescriptions.Dashes);
            AddLogInfo(logInfo);
        }

        public void SaveFileAttach(string fileNameOnly, string attachContent, string extension = FileExtensions.Text)
        {
            string fileNameFull = $"{fileNameOnly}{extension}";
            string filePath = Path.Combine(Path.GetTempPath(), fileNameFull);
            FilesHelper.SaveFile(filePath, attachContent);
            TestContext.AddTestAttachment(filePath);
        }

        public void SaveExpectedAndObtainedFiles(string controllerName, string classTestName, string methodName, string expected, string obtained)
        {
            string prefixFileName = $"{controllerName}.{classTestName}.{methodName}";
            SaveFileAttach(string.Concat(prefixFileName, LogDescriptions.ExpectedText), expected, FileExtensions.Json);
            SaveFileAttach(string.Concat(prefixFileName, LogDescriptions.ObtainedText), obtained, FileExtensions.Json);
        }

        public void SaveTestRastreability(string controllerName, string classTestName, string testName, string responseContentObtained)
        {
            SendTestResults();
            string prefixFileName = $"{controllerName}.{classTestName}.{testName}";
            var logMessage = _messageBuilder.GetLogMessage();
            SaveFileAttach(prefixFileName, logMessage);
            SaveFileAttach(string.Concat(prefixFileName, Tags.ResponseContent), responseContentObtained, FileExtensions.Json);
            SetLogInfo(logMessage, testName);
        }

        public void SendTestResults()
        {
            _messageBuilder.AddTestResult(TestContext.CurrentContext.Result.Outcome.Status);
        }

        public void WriteTestSummary(string groupTest, string classTest, int countTestPass, int countTestFail, int countTestSkip)
        {
            var TestSummary = new StringBuilder();
            TestSummary.AppendLine($"\nTest Summary");
            TestSummary.AppendLine($"Group Test: {groupTest}");
            TestSummary.AppendLine($"Class Test: {classTest}");
            TestSummary.AppendLine($"Assertions Pass: {countTestPass}");
            TestSummary.AppendLine($"Assertions Fail: {countTestFail}");
            TestSummary.AppendLine($"Assertions Skip: {countTestSkip}");
            TestSummary.AppendLine($"Group Test Finished");
            TestContext.Progress.WriteLine(TestSummary.ToString());
        }
    }
}