using RestSharp;
using NUnit.Framework;
using BackendTestFramework.Utils;
using BackendTestFramework.Models.Enums;
using BackendTestFramework.Models.Responses;
using BackendTestFramework.Models.Responses.ClientError;
using BackendTestFramework.Models;

namespace BackendTestFramework.Core.Asserts
{
    public abstract class StatusAssertions : Assertions
    {
        #region Assert Status
        protected void AssertStatus()
        {
            MessageBuilder.AddTestInfo(testControllerName, testClassName, testMethodName, TestData.ToString(), BaseResponse);

            int statusCodeExpected = TestData.GetStatusCode();
            int statusCodeObtained = BaseResponse.GetStatusCodeInt();

            AssertAreEqualInt(statusCodeExpected, statusCodeObtained);
        }

        protected void AssertStatusAuth(RestResponse restResponse)
        {
            int statusCodeExpected = TestData.GetStatusCode();
            int statusCodeObtained = RestSharpUtils.GetResponseStatusCode(restResponse);

            MessageBuilder.AddTestInfo(testControllerName, testClassName, testMethodName, TestData.ToString(), restResponse);
            AssertAreEqualInt(statusCodeExpected, statusCodeObtained);
        }
        #endregion

        #region Assert Files
        protected void AssertCompareWithFiles(string contentExpected, string? obtained = null, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertFileCompareWithBaseResponse(contentExpected, obtained, assertType);

            AssertAditionalFiles();
        }

        protected void AssertFileCompareWithBaseResponse(string contentExpected, string? obtained = null, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            BaseResponse.Content = assertType == AssertTypeEnum.ObtainedFile ? BaseResponse.ResponseContent : GetContent(BaseResponse.ResponseContent);
            string contentObtained = string.IsNullOrEmpty(obtained) ? BaseResponse.Content : obtained;

            try
            {
                AssertCount(contentObtained);
                AssertFields(contentObtained);
                AssertFieldsByObject(contentObtained);
            }
            catch (AssertionException ex)
            {
                TestLogger.SaveExpectedAndObtainedFiles(testControllerName, testClassName, testMethodName, contentExpected, contentObtained);
                throw;
            }

            if (assertType != AssertTypeEnum.OnlyProperties)
                AssertFiles(contentExpected, contentObtained);
        }

        protected void AssertAditionalFiles(string? obtained = null, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            if (TestData.HaveAditionalAssertFiles())
            {
                foreach (var item in TestData.GetAditionalAssertFilesList())
                {
                    string contentExpected = string.Empty;
                    try
                    {
                        contentExpected = GetExpectedFile(item.ResolvedEncoding, item.FileName);
                        AssertFiles(item.FileName, contentExpected, item.ContentObtained);
                    }
                    catch (AssertionException ex)
                    {
                        TestLogger.SaveExpectedAndObtainedFiles(testControllerName, testClassName, testMethodName, contentExpected, item.ContentObtained);
                        throw;
                    }
                }
            }
        }

        protected void AssertCompareWithErrorFile<T>(string contentExpected)
        {
            BaseResponse.Content = GetInternalResponseContent<T>(BaseResponse);
            string contentObtained = BaseResponse.Content;

            try
            {
                AssertCount(contentObtained);
                AssertFields(contentObtained);
                AssertFieldsByObject(contentObtained);
            }
            catch (AssertionException ex)
            {
                TestLogger.SaveExpectedAndObtainedFiles(testControllerName, testClassName, testMethodName, contentExpected, contentObtained);
                throw ex;
            }

            AssertFiles(contentExpected, contentObtained);
        }

        protected void AssertErrorStatusComparePropertiesGeneric<TError>(string contentExpected, string? typeNameForMessage = null)
            where TError : class
        {
            AssertStatus();

            string contentObtained = GetResponseContent(BaseResponse);

            var expected = JsonHelper.JsonDeserialize<TError>(contentExpected);
            var obtained = JsonHelper.JsonDeserialize<TError>(contentObtained);

            try
            {
                var type = typeof(TError);
                var statusProp = type.GetProperty("Status");
                var titleProp = type.GetProperty("Title");
                var detailProp = type.GetProperty("Detail");

                if (statusProp == null || titleProp == null || detailProp == null)
                    throw new NullReferenceException("Missing required properties [Status | Title | Detail].");

                var expStatus = (int)(statusProp.GetValue(expected) ?? throw new NullReferenceException());
                var obtStatus = (int)(statusProp.GetValue(obtained) ?? throw new NullReferenceException());
                var expTitle = (string)(titleProp.GetValue(expected) ?? throw new NullReferenceException());
                var obtTitle = (string)(titleProp.GetValue(obtained) ?? throw new NullReferenceException());
                var expDetail = (string)(detailProp.GetValue(expected) ?? throw new NullReferenceException());
                var obtDetail = (string)(detailProp.GetValue(obtained) ?? throw new NullReferenceException());

                AssertAreEqualInt(expStatus, obtStatus, nameof(expStatus));
                AssertAreEqualString(expTitle, obtTitle, nameof(expTitle));
                AssertAreEqualString(expDetail, obtDetail, nameof(expDetail));
            }
            catch (NullReferenceException)
            {
                var name = typeNameForMessage ?? typeof(TError).Name;
                throw new AssertionException($"The automation was unable to read the fields [Title | Status | Detail] of the object {name}");
            }
        }
        #endregion

        #region Assert Compare With Files

        #region Succesful Responses (200-299)
        protected void AssertStatusSuccessfulRecordDeleted(int id, bool obtained)
        {
            AssertStatus();

            AssertIsFalse(obtained, id);
        }

        protected void AssertStatusSuccessfulCompareWithFile(string contentExpected, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertFileCompareWithBaseResponse(contentExpected, obtained: null, assertType);
        }

        protected void AssertStatusSuccessfulCompareWithMultipleFiles(string contentExpected, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertCompareWithFiles(contentExpected, obtained: null, assertType);
        }

        protected void AssertStatus200Empty(string contentExpected)
        {
            AssertStatus();
            string contentObtained = GetResponseContent(BaseResponse);
            AssertFiles(contentExpected, contentObtained);
        }

        protected void AssertStatus200CompareWithDynamicFile()
        {
            AssertStatus();
            string contentObtained = GetResponseContent(BaseResponse);
            AssertJsonResponseNotEmptyFields(contentObtained);
        }

        protected void AssertStatus200CompareWithFile(string contentExpected, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertFileCompareWithBaseResponse(contentExpected, obtained: null, assertType);
        }

        protected void AssertStatus201CompareWithFile(string contentExpected, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertFileCompareWithBaseResponse(contentExpected, obtained: null, assertType);
        }

        protected void AssertStatus201CompareWithFiles(string contentExpected, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertCompareWithFiles(contentExpected, obtained: null, assertType);
        }

        protected void AssertStatus204WithCompare(string contentExpected, string contentObtained, AssertTypeEnum assertType = AssertTypeEnum.Normal)
        {
            AssertStatus();

            AssertFileCompareWithBaseResponse(contentExpected, contentObtained, assertType);
        }
        #endregion

        #region Client Error Responses (400-499)
        protected void AssertStatus400CompareWithFile(string contentExpected)
        {
            AssertStatus();

            string contentObtained = GetResponseContent(BaseResponse);
            AssertFiles(contentExpected, contentObtained);
        }

        protected void AssertStatus400CompareWithFile<T>(string contentExpected)
        {
            AssertStatus();

            AssertCompareWithErrorFile<T>(contentExpected);
        }

        protected void AssertStatus404CompareWithFile(string contentExpected)
        {
            AssertStatus();

            AssertCompareWithErrorFile<ErrorStatus404FileResponse>(contentExpected);
        }

        protected void AssertStatus404CompareWithFile<T>(string contentExpected)
        {
            AssertStatus();

            AssertCompareWithErrorFile<T>(contentExpected);
        }
        #endregion

        #region Server Error Responses (500-599)
        protected void AssertStatus500CompareWithFile<T>(string contentExpected)
        {
            AssertStatus();

            AssertCompareWithErrorFile<T>(contentExpected);
        }
        #endregion

        #endregion

        #region Assert Compare Properties
        protected void AssertStatus200CompareProperties()
        {
            AssertStatus();

            BaseResponse.Content = GetContent(BaseResponse.ResponseContent);
            string contentObtained = BaseResponse.Content;

            try
            {
                AssertCount(contentObtained);
                AssertFields(contentObtained);
                AssertFieldsByObject(contentObtained);
            }
            catch (AssertionException ex)
            {
                throw ex;
            }
        }

        protected void AssertStatus400CompareProperties(string contentExpected)
            => AssertErrorStatusComparePropertiesGeneric<ErrorStatus400Response>(contentExpected, typeNameForMessage: nameof(ErrorStatus400Response));

        protected void AssertStatus404CompareProperties(string contentExpected)
            => AssertErrorStatusComparePropertiesGeneric<ErrorStatus404Response>(contentExpected, typeNameForMessage: nameof(ErrorStatus404Response));
        #endregion

        #region Default Asserts
        protected void AssertStatus200()
        {
            AssertStatus();
        }

        protected void AssertStatus201()
        {
            AssertStatus();
        }

        protected void AssertStatus204()
        {
            AssertStatus();
        }

        protected void AssertStatus401()
        {
            AssertStatus();
        }

        protected void AssertStatus404()
        {
            AssertStatus();
        }
        #endregion

        #region Auth Asserts
        protected void AssertStatus200Auth(RestResponse restResponse)
        {
            AssertStatusAuth(restResponse);

            TokenResponse TokenResponseObtained = JsonHelper.JsonDeserialize<TokenResponse>(RestSharpUtils.GetResponseContent(restResponse));
            AssertIsNotEmptyGenericProperty(TokenResponseObtained, nameof(TokenResponseObtained.AccessToken), true);
            AssertEqualGenericProperty(TokenResponseObtained, nameof(TokenResponseObtained.ExpiresIn));
            AssertEqualGenericProperty(TokenResponseObtained, nameof(TokenResponseObtained.TokenType));
        }

        protected void AssertStatus400Auth(RestResponse restResponse)
        {
            AssertStatusAuth(restResponse);

            ErrorStatus400AuthResponse ErrorObtained = JsonHelper.JsonDeserialize<ErrorStatus400AuthResponse>(RestSharpUtils.GetResponseContent(restResponse));
            AssertEqualGenericProperty(ErrorObtained, nameof(ErrorObtained.Error));
            AssertEqualGenericProperty(ErrorObtained, nameof(ErrorObtained.ErrorDescription));
        }

        protected void AssertStatus401Auth(RestResponse restResponse)
        {
            AssertStatusAuth(restResponse);
        }

        protected void AssertStatus403Auth(RestResponse restResponse)
        {
            AssertStatusAuth(restResponse);

            ErrorStatus403Response ErrorObtained = JsonHelper.JsonDeserialize<ErrorStatus403Response>(RestSharpUtils.GetResponseContent(restResponse));
            AssertEqualGenericProperty(ErrorObtained, nameof(ErrorObtained.Error));
            AssertEqualGenericProperty(ErrorObtained, nameof(ErrorObtained.ErrorDescription));
        }

        protected void AssertStatus404Auth(RestResponse restResponse)
        {
            AssertStatusAuth(restResponse);
        }
        #endregion
    }
}