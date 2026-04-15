using BackendTestFramework.Models.Dtos;
using BackendTestFramework.Utils;

namespace BackendTestFramework.Models
{
    public class TestData
    {
        #region Properties
        public required string TestName { get; set; }
        public required string StatusCode { get; set; }
        public string? SortBy { get; set; }
        public string? DataByObject { get; set; }
        public string? RequestBody { get; set; }
        public int? CountOfRecords { get; set; }
        public Dictionary<string, int>? CountOfRecordsByObject { get; set; }
        public Dictionary<string, string>? PathParameters { get; set; }
        public Dictionary<string, string>? QueryParameters { get; set; }
        public Dictionary<string, object>? RequestBodyParameters { get; set; }
        public Dictionary<string, string>? InputParameters { get; set; }
        public Dictionary<string, string>? InputParametersByObject { get; set; }
        public Dictionary<string, string>? OutputParameters { get; set; }
        public Dictionary<string, string>? OutputParametersByObject { get; set; }
        public List<string>? FieldsToAssertPdf { get; set; }
        public List<SqlFileDto>? SetupSqlFiles { get; set; }
        public List<SqlFileDto>? TearDownSqlFiles { get; set; }
        public List<JsonFileDto>? SetupJsonFiles { get; set; }
        public List<JsonFileDto>? TearDownJsonFiles { get; set; }
        public List<TestDataAditionalAssertFiles>? AditionalAssertFiles { get; set; }
        #endregion

        #region TestName
        public string GetTestName()
        {
            return TestName;
        }
        #endregion

        #region StatusCode
        public int GetStatusCode()
        {
            return Convert.ToInt32(StatusCode);
        }
        #endregion

        #region SortBy
        public string GetSortBy()
        {
            return SortBy;
        }

        public bool HaveSortBy()
        {
            return !string.IsNullOrEmpty(GetSortBy());
        }
        #endregion

        #region DataByObject
        public string GetDataByObject()
        {
            return DataByObject;
        }

        public bool HaveDataByObject()
        {
            return !string.IsNullOrEmpty(GetDataByObject());
        }
        #endregion

        #region RequestBody
        public string GetRequestBody()
        {
            return RequestBody;
        }

        public bool HaveRequestBody()
        {
            return !string.IsNullOrEmpty(GetRequestBody());
        }
        #endregion

        #region CountOfRecords
        public int GetCountOfRecords()
        {
            return CountOfRecords.HasValue ? Convert.ToInt32(CountOfRecords) : 0;
        }

        public bool HaveCountOfRecordsValidation()
        {
            return GetCountOfRecords() > 0;
        }
        #endregion

        #region PathParameters
        public List<string> GetPathParameterKeys()
        {
            return PathParameters?.Keys.ToList() ?? new List<string>();
        }

        public KeyValuePair<string, string> GetPathParameterByName(string parameterName)
        {
            return PathParameters.FirstOrDefault(x => x.Key == parameterName);
        }
        #endregion

        #region QueryParameters
        public List<string> GetQueryParameterKeys()
        {
            return QueryParameters?.Keys.ToList() ?? new List<string>();
        }

        public KeyValuePair<string, string> GetQueryParameterByName(string parameterName)
        {
            return QueryParameters.FirstOrDefault(x => x.Key == parameterName);
        }
        #endregion

        #region BodyParameters
        public List<string> GetBodyParameterKeys()
        {
            return RequestBodyParameters?.Keys.ToList() ?? new List<string>();
        }

        public KeyValuePair<string, object> GetBodyParameterByName(string parameterName)
        {
            return RequestBodyParameters.FirstOrDefault(x => x.Key == parameterName);
        }

        public bool HaveBodyParameters()
        {
            return GetBodyParameterKeys()?.Count > 0;
        }
        #endregion

        #region InputParameters
        public List<string> GetInputParametersKeys()
        {
            return InputParameters?.Keys.ToList();
        }

        private KeyValuePair<string, string> GetInputParameterUsingParameterName(string parameterName)
        {
            return InputParameters.FirstOrDefault(x => x.Key == parameterName);
        }

        public string GetValueOfInputParameter(string parameterName)
        {
            return GetInputParameterUsingParameterName(parameterName).Value;
        }

        public bool HaveInputParameters()
        {
            return GetInputParametersKeys()?.Count > 0;
        }
        #endregion

        #region InputParametersByObject
        public List<string> GetInputParametersByObjectKeys()
        {
            return InputParametersByObject?.Keys.ToList();
        }

        private KeyValuePair<string, string> GetInputParameterByObjectUsingParameterName(string parameterName)
        {
            return InputParametersByObject.FirstOrDefault(x => x.Key == parameterName);
        }

        public string GetValueOfInputParameterByObject(string parameterName)
        {
            return GetInputParameterByObjectUsingParameterName(parameterName).Value;
        }

        public bool HaveInputParametersByObject()
        {
            return GetInputParametersByObjectKeys()?.Count > 0;
        }
        #endregion

        #region OutputParameters
        public List<string> GetOutputParametersKeys()
        {
            return OutputParameters?.Keys.ToList();
        }

        private KeyValuePair<string, string> GetOutputParameterUsingParameterName(string parameterName)
        {
            return OutputParameters.FirstOrDefault(x => x.Key == parameterName);
        }

        public string GetValueOfOutputParameter(string parameterName)
        {
            return GetOutputParameterUsingParameterName(parameterName).Value;
        }

        public bool HaveOutputParameters()
        {
            return GetOutputParametersKeys()?.Count > 0;
        }
        #endregion

        #region OutputParametersByObject
        public List<string> GetOutputParametersByObjectKeys()
        {
            return OutputParametersByObject?.Keys.ToList();
        }

        private KeyValuePair<string, string> GetOutputParameterByObjectUsingParameterName(string parameterName)
        {
            return OutputParametersByObject.FirstOrDefault(x => x.Key == parameterName);
        }

        public string GetValueOfOutputParameterByObject(string parameterName)
        {
            return GetOutputParameterByObjectUsingParameterName(parameterName).Value;
        }

        public bool HaveOutputParametersByObject()
        {
            return GetOutputParametersByObjectKeys()?.Count > 0;
        }
        #endregion

        #region SetupSqlFiles
        public List<string> GetSetupSqlFiles()
        {
            return SetupSqlFiles?.AsEnumerable().Select(x => x.FileName).ToList();
        }

        public bool HaveSetupSqlFiles()
        {
            return GetSetupSqlFiles()?.Count > 0;
        }
        #endregion

        #region TearDownSqlFiles
        public List<string> GetTearDownSqlFiles()
        {
            return TearDownSqlFiles?.AsEnumerable().Select(x => x.FileName).ToList();
        }

        public bool HaveTearDownSqlFiles()
        {
            return GetTearDownSqlFiles()?.Count > 0;
        }
        #endregion

        #region SetupJsonFiles
        public List<string> GetSetupJsonFiles()
        {
            return SetupJsonFiles?.AsEnumerable().Select(x => x.FileName).ToList();
        }

        public bool HaveSetupJsonFiles()
        {
            return GetSetupJsonFiles()?.Count > 0;
        }

        public List<string> GetSetupJsonFilesList()
        {
            return HaveSetupJsonFiles() ? GetSetupJsonFiles() : new List<string>();
        }
        #endregion

        #region TearDownJsonFiles
        public List<string> GetTearDownJsonFiles()
        {
            return TearDownJsonFiles?.AsEnumerable().Select(x => x.FileName).ToList();
        }

        public bool HaveTearDownJsonFiles()
        {
            return GetTearDownJsonFiles()?.Count > 0;
        }

        public List<string> GetTearDownJsonFilesList()
        {
            return HaveTearDownJsonFiles() ? GetTearDownJsonFiles() : new List<string>();
        }
        #endregion

        #region AditionalAssertFiles
        public List<TestDataAditionalAssertFiles> GetAditionalAssertFiles()
        {
            return AditionalAssertFiles?.AsEnumerable().ToList();
        }

        public bool HaveAditionalAssertFiles()
        {
            return GetAditionalAssertFiles()?.Count > 0;
        }

        public List<TestDataAditionalAssertFiles> GetAditionalAssertFilesList()
        {
            return HaveAditionalAssertFiles() ? GetAditionalAssertFiles() : new List<TestDataAditionalAssertFiles>();
        }
        #endregion

        #region ToString
        public override string ToString()
        {
            return JsonHelper.JsonSerialize(this);
        }
        #endregion

        #region Normalize
        public void Normalize()
        {
            if (AditionalAssertFiles is null || AditionalAssertFiles.Count == 0)
                return;

            foreach (var item in AditionalAssertFiles)
            {
                if (item is null) continue;

                if (!item.IsFileNameCustomized)
                    item.FileName = $"{TestName}_{item.Id}";

                item.ResolvedEncoding = FilesHelper.GetEncodingByName(item?.EncodingName);
            }
        }
        #endregion
    }
}