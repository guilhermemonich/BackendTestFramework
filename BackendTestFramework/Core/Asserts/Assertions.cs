using NUnit.Framework;
using BackendTestFramework.Constants;
using BackendTestFramework.Core.Engine;
using BackendTestFramework.Core.Logs;
using BackendTestFramework.Models;

namespace BackendTestFramework.Core.Asserts
{
    public abstract class Assertions : TestDataEngine
    {
        protected TestLogger TestLogger;

        #region Abstract
        protected abstract int GetListCountToAssert(string contentObtained);
        protected virtual List<string> GetPropertiesList() => new List<string>();
        #endregion

        #region Assert Count
        protected void AssertCount(string contentObtained)
        {
            if (TestData.HaveCountOfRecordsValidation())
            {
                int countObtained = GetListCountToAssert(contentObtained);
                int countExpected = TestData.GetCountOfRecords();
                AssertAreEqualInt(countExpected, countObtained, nameof(TestData.CountOfRecords));
            }
        }
        #endregion

        #region Assert OutputParameters
        protected void AssertFields(string contentObtained)
        {
            if (TestData.HaveOutputParameters())
            {
                object obj = GetObjectGeneric(contentObtained);
                List<string> listOutputParameters = TestData.GetOutputParametersKeys();
                foreach (var item in listOutputParameters)
                    AssertGenericProperty(obj, item);
            }
        }

        private void AssertGenericProperty(object classObject, string fieldName)
        {
            string expectedValue = GetExpectedValue(fieldName);
            if (string.IsNullOrEmpty(expectedValue))
                AssertEmptyGenericProperty(classObject, fieldName);
            else
                AssertEqualGenericProperty(classObject, fieldName, expectedValue);
        }

        private void AssertEmptyGenericProperty(object classObject, string fieldName)
        {
            string obtainedValue = GetObtainedValue(classObject, fieldName);
            AssertIsEmpty(obtainedValue, fieldName);
        }

        protected void AssertEqualGenericProperty(object classObject, string fieldName, string expectedValue)
        {
            string obtainedValue = GetObtainedValue(classObject, fieldName);
            AssertAreEqualString(expectedValue, obtainedValue, fieldName);
        }

        protected void AssertEqualGenericProperty(object classObject, string fieldName)
        {
            string expectedValue = GetExpectedValue(fieldName);
            string obtainedValue = GetObtainedValue(classObject, fieldName);
            AssertAreEqualString(expectedValue, obtainedValue, fieldName);
        }

        protected void AssertEqualGenericProperty(string obtainedValue, string fieldName)
        {
            string expectedValue = GetExpectedValue(fieldName);
            AssertAreEqualString(expectedValue, obtainedValue, fieldName);
        }
        #endregion

        #region Assert OutputParametersByObject
        protected void AssertFieldsByObject(string contentObtained)
        {
            if (TestData.HaveOutputParametersByObject())
            {
                object obj = GetObjectGeneric(contentObtained);
                foreach (var item in TestData.GetOutputParametersByObjectKeys())
                    AssertGenericPropertyByObject(obj, item);
            }
        }

        private void AssertGenericPropertyByObject(object classObject, string objectName)
        {
            string expectedValue = GetExpectedValueByObject(objectName);
            if (string.IsNullOrEmpty(expectedValue))
                AssertEmptyGenericPropertyByObject(classObject, objectName);
            else
                AssertEqualGenericPropertyByObject(classObject, objectName, expectedValue);
        }

        private void AssertEmptyGenericPropertyByObject(object classObject, string objectName)
        {
            string obtainedValue = GetObtainedValueByObject(classObject, objectName);
            AssertIsEmpty(obtainedValue, objectName);
        }

        private void AssertEqualGenericPropertyByObject(object classObject, string objectName, string expected)
        {
            string obtainedValue = GetObtainedValueByObject(classObject, objectName);
            AssertAreEqualString(expected, obtainedValue, objectName);
        }
        #endregion

        #region Assert Files
        protected void AssertFiles(string expectedFileContent, string obtainedFileContent)
        {
            AssertFiles(testMethodName, expectedFileContent, obtainedFileContent);
        }

        protected void AssertFiles(string fileName, string expectedFileContent, string obtainedFileContent)
        {
            string prefixFileName = $"{testControllerName}.{testClassName}.{fileName}";
            TestLogger.SaveFileAttach(string.Concat(prefixFileName, LogDescriptions.ExpectedText), expectedFileContent, FileExtensions.Json);
            TestLogger.SaveFileAttach(string.Concat(prefixFileName, LogDescriptions.ObtainedText), obtainedFileContent, FileExtensions.Json);
            AssertAreEqualFiles(expectedFileContent, obtainedFileContent);
        }

        protected void AssertJsonResponseNotEmptyFields(string contentObtained)
        {
            var obj = GetObject(contentObtained);
            foreach (var item in GetPropertiesList())
                AssertIsNotEmptyGenericProperty(obj, item);
        }
        #endregion

        #region Assert NotEmpty
        protected void AssertIsNotEmptyGenericProperty(object classObject, string fieldName, bool hideObtainedValue = false)
        {
            string obtainedValue = GetPropertyValue(classObject, fieldName);

            if (hideObtainedValue == true)
                AssertIsNotEmptySensibleData(obtainedValue, fieldName);
            else
                AssertIsNotEmpty(obtainedValue, fieldName);
        }
        #endregion

        #region Core
        protected void AssertAreEqualInt(int expected, int obtained, string fieldName = LogDescriptions.StatusCodeText)
        {
            AssertAreEqual(expected.ToString(), obtained.ToString(), fieldName);
        }

        protected void AssertAreEqualString(string expected, string obtained, string fieldName)
        {
            AssertAreEqual(expected, obtained, fieldName);
        }

        protected void AssertAreEqual(string expected, string obtained, string fieldName)
        {
            MessageBuilder.AddTestAssertFieldInfo(fieldName, expected, obtained);
            AssertAdapter.AreEqual(expected, obtained);
        }

        private void AssertAreEqualFiles(string expectedFileContent, string obtainedFileContent)
        {
            MessageBuilder.AddAssertingFileInfo();
            AssertAdapter.AreEqual(expectedFileContent, obtainedFileContent);
        }

        protected void AssertIsTrue(bool obtained, string fieldName)
        {
            MessageBuilder.AddTestAssertIsTrueFieldInfo(fieldName, obtained);
            AssertAdapter.IsTrue(obtained);
        }

        protected void AssertIsFalse(bool obtained, string fieldName)
        {
            MessageBuilder.AddTestAssertIsFalseFieldInfo(fieldName, obtained);
            AssertAdapter.IsFalse(obtained);
        }

        protected void AssertIsFalse(bool obtained, int id)
        {
            MessageBuilder.AddTestAssertIsFalseRecordExistsInfo(id, obtained);
            AssertAdapter.IsFalse(obtained);
        }

        private void AssertIsEmpty(string obtained, string fieldName)
        {
            MessageBuilder.AddTestAssertFieldInfo(fieldName, string.Empty, obtained);
            AssertAdapter.IsEmpty(obtained);
        }

        private void AssertIsNotEmpty(string obtained, string fieldName)
        {
            MessageBuilder.AddTestAssertFieldInfo(fieldName, LogDescriptions.NotEmptyText, obtained);
            AssertAdapter.IsNotEmpty(obtained);
        }

        private void AssertIsNotEmptySensibleData(string obtained, string fieldName)
        {
            string result = string.IsNullOrEmpty(obtained) ? LogDescriptions.EmptyText : LogDescriptions.NotEmptyText;
            MessageBuilder.AddTestAssertFieldInfo(fieldName, LogDescriptions.NotEmptyText, result);
            AssertAdapter.IsNotEmpty(obtained);
        }
        #endregion
    }
}