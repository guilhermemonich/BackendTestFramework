using System.Text;
using NUnit.Framework;
using BackendTestFramework.Constants;
using BackendTestFramework.Utils;
using BackendTestFramework.Models;
using BackendTestFramework.Models.Responses;
using BackendTestFramework.Services.Http;
using BackendTestFramework.Core.Asserts;
using BackendTestFramework.Models.Enums;

namespace BackendTestFramework.Core
{
    public abstract class TestFramework : StatusAssertions
    {
        #region Variables/Attributes
        protected int _countTestPass = 0;
        protected int _countTestFail = 0;
        protected int _countTestSkip = 0;

        protected string version;
        protected Encoding encoding;
        protected List<TestData> listTestData = new List<TestData>();
        #endregion

        #region Abstract Methods
        protected abstract void LoadTokens();
        #endregion

        #region NUnit Setup and Tear Downs
        [TearDown]
        public virtual void TearDown()
        {
            ComputeTestResults();
            TestLogger.SaveTestRastreability(testControllerName, testClassName, testMethodName, BaseResponse.ResponseContent);
        }

        [OneTimeTearDown]
        public virtual void OneTimeTearDown()
        {
            TestLogger.WriteTestSummary(testControllerName, testClassName, _countTestPass, _countTestFail, _countTestSkip);
        }
        #endregion

        #region Requests/Responses
        protected virtual BaseHttpResponse ExecuteRequest(TokenResponse token)
        {
            SetUpRequest(token);
            BaseHttpResponse Result = BaseClient.MakeRequest();
            return Result;
        }

        protected virtual void SetUpRequest(TokenResponse token)
        {
            BaseClient.SetAuthorizationHeader(token.AccessToken);
            var pathParameters = GetPathParametersInRequest();
            BaseClient.SetPathParams(pathParameters);
            var queryParameters = GetQueryParametersInRequest();
            BaseClient.SetQueryParams(queryParameters);
            var bodyParameters = SetBodyRequest();
            BaseClient.SetBodyParams(bodyParameters);
        }
        #endregion

        #region Parameters
        private bool BaseUrlHavePathParemeterVersion()
        {
            return BaseClient.Request.Uri.Contains(Tags.ParameterVersion);
        }

        private Dictionary<string, string> AddPathParameterVersion(string versionValue)
        {
            var result = new Dictionary<string, string>();
            if (BaseUrlHavePathParemeterVersion())
                result.Add(Tags.Version, versionValue.ToString());
            return result;
        }

        private Dictionary<string, string> GetPathParametersInRequest()
        {
            var result = AddPathParameterVersion(version);
            var pathParameters = GetListOfPathParameters();
            foreach (var item in pathParameters)
            {
                var keyValue = TestData.GetPathParameterByName(item);
                result.Add(keyValue.Key, keyValue.Value);
            }
            return result;
        }

        private Dictionary<string, string> GetQueryParametersInRequest()
        {
            var result = new Dictionary<string, string>();
            var queryParameters = GetListOfQueryParameters();
            foreach (var item in queryParameters)
            {
                var keyValuePair = TestData.GetQueryParameterByName(item);
                if (string.IsNullOrEmpty(keyValuePair.Key) == false)
                    result.Add(keyValuePair.Key, keyValuePair.Value);
            }
            return result;
        }

        private Dictionary<string, object> GetBodyParametersInRequest()
        {
            var result = new Dictionary<string, object>();
            var bodyParameters = GetListOfBodyParameters();
            foreach (var item in bodyParameters)
            {
                var keyValuePair = TestData.GetBodyParameterByName(item);
                if (string.IsNullOrEmpty(keyValuePair.Key) == false)
                    result.Add(keyValuePair.Key, keyValuePair.Value);
            }
            return result;
        }

        private string SetBodyRequest()
        {
            if (!TestData.HaveRequestBody())
                TestData.RequestBody = TestData.HaveBodyParameters() ? JsonHelper.JsonPretty(JsonHelper.JsonSerialize(GetBodyParametersInRequest())) : string.Empty;
            return TestData.RequestBody;
        }

        private List<string> GetListOfPathParameters()
        {
            return TestData.GetPathParameterKeys();
        }

        private List<string> GetListOfQueryParameters()
        {
            return TestData.GetQueryParameterKeys();
        }

        private List<string> GetListOfBodyParameters()
        {
            return TestData.GetBodyParameterKeys();
        }
        #endregion

        #region Data
        protected List<TestData> LoadJsonTestData(string controllerName, string folderName)
        {
            string fileName = string.Concat(folderName, "Data");
            string testDataJson = FilesHelper.GetTestResourceFileJson(FileTypeEnum.TestData, controllerName, folderName, fileName, encoding);
            return JsonHelper.JsonDeserialize<List<TestData>>(testDataJson);
        }

        private TestData GetTestDataByTestName()
        {
            return listTestData.Find(x => x.TestName == testMethodName);
        }

        private void PopulateTestDataRequestBody(Encoding? encoding)
        {
            TestData.RequestBody = GetRequestFile(encoding);
        }

        protected void PopulateTestData(bool haveRequestFile = false, Encoding? encoding = null)
        {
            TestData = GetTestDataByTestName();
            if (haveRequestFile)
                PopulateTestDataRequestBody(encoding);
        }

        public void ComputeTestResults()
        {
            var TestResult = TestContext.CurrentContext.Result;
            _countTestPass += TestResult.PassCount;
            _countTestFail += TestResult.FailCount;
            _countTestSkip += TestResult.SkipCount;
        }
        #endregion
    }
}