namespace BackendTestFramework.Interfaces
{
    interface ITestLogger
    {
        void SetLogInfo(string logInfo, string testName);
        void SaveFileAttach(string fileNameOnly, string attachContent, string extension);
        void SaveExpectedAndObtainedFiles(string controllerName, string classTestName, string methodName, string expected, string obtained);
        void SendTestResults();
        void SaveTestRastreability(string controllerName, string classTestName, string testName, string responseContentObtained);
        void WriteTestSummary(string groupTest, string classTest, int countTestPass, int countTestFail, int countTestSkip);
    }
}