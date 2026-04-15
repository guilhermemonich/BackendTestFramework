using RestSharp;
using Newtonsoft.Json;
using System.Text;
using System.Reflection;
using BackendTestFramework.Core.Logs;
using BackendTestFramework.Exceptions;
using BackendTestFramework.Models;
using BackendTestFramework.Models.Enums;
using BackendTestFramework.Services.Http;
using BackendTestFramework.Utils;

namespace BackendTestFramework.Core.Engine
{
    public abstract class TestDataEngine
    {
        #region Variables
        protected string projectName;
        protected string testClassName;
        protected string testMethodName;
        protected string testControllerName;
        protected TestData TestData;
        protected TestMessageBuilder MessageBuilder;
        protected BaseHttpClient BaseClient;
        protected BaseHttpResponse BaseResponse;
        protected RestResponse RestResponse;
        protected RestClient RestClient;
        #endregion

        #region Get Objects Abstracts
        protected abstract object GetObject(string contentObtained);
        protected abstract object GetListObject(string contentObtained);
        protected abstract object GetObjectByInputParameters();
        protected abstract ResponseTypeEnum GetResponseType();
        #endregion

        #region Set
        protected void SetPropertyValue(object classObject, string propertyName, string propertyValue)
        {
            PropertyInfo PropertyInfo = classObject.GetType().GetProperty(propertyName);
            PropertyInfo.SetValue(classObject, propertyValue);
        }

        protected void SetTestClassName()
        {
            testClassName = TestNameHelper.GetTestClassName();
        }

        protected void SetTestMethodName()
        {
            testMethodName = TestNameHelper.GetTestMethodName();
        }

        protected void SetTestControllerName(string controllerName)
        {
            testControllerName = controllerName;
        }

        protected void SetAditionalContentObtained(int id, string contentObtained)
        {
            if (TestData.AditionalAssertFiles is null)
                throw new AditionalAssertFilesEmptyListException(MessageBuilder);

            var item = TestData.AditionalAssertFiles.FirstOrDefault(x => x.Id == id) ??
                throw new AditionalAssertFilesNonexistentIdException(id, MessageBuilder);
            
            item.ContentObtained = contentObtained;
        }
        #endregion

        #region Get Object
        protected object GetObjectGeneric(string contentObtained)
        {
            object obj;
            bool haveDataByObject = TestData.HaveDataByObject();
            bool haveInputParameters = TestData.HaveInputParameters();
            bool haveInputParametersByObject = TestData.HaveInputParametersByObject();

            if (haveDataByObject)
                obj = GetObjectUsingFieldDataByObject();
            else if (haveInputParameters && haveInputParametersByObject)
                obj = GetObjectByInputParametersByObject(GetObjectByInputParameters());
            else if (haveInputParameters)
                obj = GetObjectByInputParameters();
            else if (haveInputParametersByObject)
                obj = GetObjectByInputParametersByObject();
            else
                obj = GetResponseType() == ResponseTypeEnum.Object ? GetObject(contentObtained) : GetListObject(contentObtained);

            return obj;
        }

        protected object GetObjectByContent<T>(string contentObtained)
        {
            return JsonHelper.JsonDeserialize<T>(contentObtained);
        }

        protected object GetObjectByInputParametersAndCount<T>()
        {
            string contentObtained = GetResponseContent(BaseResponse);
            if (TestData.GetCountOfRecords() > 1)
                return GetObjectsByInputParameters<T>(contentObtained);
            else
                return GetObjectByInputParameters<T>(contentObtained);
        }

        protected T GetObjectByInputParameters<T>(string responseContent)
        {
            List<T> listObject = GetObjectsByInputParameters<T>(responseContent);
            return ValidateAndReturnInputParametersResult(listObject);
        }

        protected List<T> GetObjectsByInputParameters<T>(string responseContent)
        {
            Type ClassType = typeof(T);
            List<string> listInputParameters = TestData.GetInputParametersKeys();
            List<T> listObject = JsonHelper.JsonDeserialize<List<T>>(responseContent);

            foreach (var item in listInputParameters)
            {
                PropertyInfo PropertyInfo = ClassType.GetProperty(item);
                if (PropertyInfo == null)
                    throw new InputParametersInvalidPropertyException(item, MessageBuilder);
                else
                {
                    string propertyFilteringValue = TestData.GetValueOfInputParameter(item);
                    listObject = listObject.Where(x => (PropertyInfo.GetValue(x) ?? string.Empty).ToString() == propertyFilteringValue).ToList();
                }
            }
            return listObject;
        }

        private object GetObjectByInputParametersByObject()
        {
            string contentObtained = GetResponseContent(BaseResponse);
            object classObject = GetObject(contentObtained);
            object objFiltered = GetObjectByInputParametersByObject(classObject);

            return objFiltered;
        }

        private object GetObjectByInputParametersByObject(object classObject)
        {
            string fullObjectName = TestData.GetInputParametersByObjectKeys().First();
            string filteringValue = TestData.GetValueOfInputParameterByObject(fullObjectName);
            List<string> listOfObjectsToFind = GetlistOfObjectsByName(fullObjectName);
            string propertyName = GetPropertyNameFromObjectList(listOfObjectsToFind);

            object objFounded = GetObjectByClassObjectAndObjectName(classObject, listOfObjectsToFind);
            object objFiltered = FilterObjectUsingInputParametersByObject(objFounded, propertyName, filteringValue);
            return objFiltered;
        }

        private object GetObjectUsingFieldDataByObject()
        {
            string contentObtained = GetResponseContent(BaseResponse);
            string fullObjectName = TestData.GetDataByObject();
            List<string> listOfObjectsToFind = GetlistOfObjectsByName(fullObjectName);

            object classObject = GetObject(contentObtained);
            object objFounded = GetObjectByClassObjectAndObjectName(classObject, listOfObjectsToFind, false);
            return objFounded;
        }

        private object GetObjectByClassObjectAndObjectName(object classObject, List<string> listOfObjects, bool havePropertyToFilter = true)
        {
            List<string> listClassObjectsToFilter = havePropertyToFilter ? GetClassesNamesFromObjectList(listOfObjects) : listOfObjects;
            Type ClassType = classObject.GetType();

            foreach (var item in listClassObjectsToFilter)
            {
                PropertyInfo ClassPropertyInfo = ClassType.GetProperty(item);
                if (ClassPropertyInfo == null)
                    throw new InputParametersByObjectInvalidObjectException(item, MessageBuilder);
                else
                {
                    ClassType = ClassPropertyInfo.PropertyType;
                    classObject = ClassPropertyInfo.GetValue(classObject, null);
                }
            }
            return classObject;
        }

        private object FilterObjectUsingInputParametersByObject<T>(T obj, string propertyName, string propertyFilteringValue)
        {
            Type ClassType = GetTypeOfGenericObjectList(obj);
            PropertyInfo PropertyInfo = ClassType.GetProperty(propertyName);

            if (PropertyInfo == null)
                throw new InputParametersByObjectInvalidPropertyException(propertyName, ClassType.Name, MessageBuilder);
            else
            {
                List<object> listObject = ((IEnumerable<T>)obj).Cast<object>().ToList();
                listObject = listObject.Where(x => (PropertyInfo.GetValue(x) ?? string.Empty).ToString() == propertyFilteringValue).ToList();
                return ValidateAndReturnInputParametersByObjectResult(listObject);
            }
        }
        #endregion

        #region Get Property
        protected string GetPropertyValueByObject(object classObject, List<string> listOfObjects)
        {
            object obj = classObject;
            string propertyName = GetPropertyNameFromObjectList(listOfObjects);
            List<string> objects = GetClassesNamesFromObjectList(listOfObjects);

            Type ClassType = classObject.GetType();
            PropertyInfo ClassPropertyInfo = ClassType.GetProperty(objects.First());

            foreach (var item in objects)
            {
                ClassPropertyInfo = ClassType.GetProperty(item);

                if (ClassPropertyInfo == null)
                    throw new OutputParametersByObjectInvalidObjectException(item, MessageBuilder);
                else
                {
                    ClassType = ClassPropertyInfo.PropertyType;
                    obj = ClassPropertyInfo.GetValue(obj, null);
                }
            }

            PropertyInfo PropertyInfo = ClassPropertyInfo.PropertyType.GetProperty(propertyName);
            if (PropertyInfo == null)
                throw new OutputParametersByObjectInvalidPropertyException(propertyName, ClassType.Name, MessageBuilder);
            else
            {
                string obtainedValue = GetPropertyValue(obj, PropertyInfo);
                return obtainedValue;
            }
        }

        protected string GetPropertyNameFromObjectList(List<string> listObjects)
        {
            return listObjects.Last();
        }

        private PropertyInfo GetPropertyInfo(object classObject, string propertyName)
        {
            Type ClassType = classObject.GetType();
            PropertyInfo PropertyInfo = ClassType.GetProperty(propertyName);
            return PropertyInfo;
        }

        protected string GetPropertyValue(object classObject, string propertyName)
        {
            PropertyInfo PropertyInfo = GetPropertyInfo(classObject, propertyName);
            object objectValue = PropertyInfo.GetValue(classObject);
            string propertyObtainedValue = objectValue != null ? objectValue.ToString() : string.Empty;
            return propertyObtainedValue;
        }

        private string GetPropertyValue(object classObject, PropertyInfo propertyInfo)
        {
            object objectValue = propertyInfo.GetValue(classObject);
            string propertyObtainedValue = objectValue != null ? objectValue.ToString() : string.Empty;
            return propertyObtainedValue;
        }

        private string GetPropertyValueInPropertiesWithClassType(object classObject, string propertyName)
        {
            bool foundProperty = false;
            string obtainedValue = string.Empty;
            Type ClassType = classObject.GetType();
            List<PropertyInfo> ListClassProperties = ClassType.GetProperties().Where(x => x.PropertyType.FullName.Contains(projectName)).ToList();
            foreach (var item in ListClassProperties)
            {
                PropertyInfo ClassPropertyInfo = ClassType.GetProperty(item.Name);
                PropertyInfo PropertyInfo = ClassPropertyInfo.PropertyType.GetProperty(propertyName);
                if (PropertyInfo != null)
                {
                    foundProperty = true;
                    object obj = ClassPropertyInfo.GetValue(classObject, null);
                    obtainedValue = GetPropertyValue(obj, PropertyInfo);
                    break;
                }
            }
            if (foundProperty)
                return obtainedValue;
            else
                throw new OutputParametersInvalidPropertyException(propertyName, MessageBuilder);
        }

        protected List<string> GetPropertiesOfClass<T>()
        {
            //Refactor this method to one line later
            List<string> listProperties = new List<string>();
            PropertyInfo[] PropertyInfoArray = typeof(T).GetProperties();

            foreach (var item in PropertyInfoArray)
                listProperties.Add(item.Name);

            return listProperties;

            //PropertyInfo[] PropertyInfoArray = typeof(T).GetProperties();
            //List<string> listProperties = typeof(T).GetProperties().Select(x => x.Name).ToList();
            //return listProperties;
        }
        #endregion

        #region Get Values
        protected string GetExpectedValue(string fieldName)
        {
            return TestData.GetValueOfOutputParameter(fieldName);
        }

        protected string GetExpectedValueByObject(string fieldName)
        {
            return TestData.GetValueOfOutputParameterByObject(fieldName);
        }

        protected string GetObtainedValue(object classObject, string fieldName)
        {
            PropertyInfo PropertyInfo = GetPropertyInfo(classObject, fieldName);
            if (PropertyInfo == null)
                return GetPropertyValueInPropertiesWithClassType(classObject, fieldName);
            else
                return GetPropertyValue(classObject, PropertyInfo);
        }

        protected string GetObtainedValueByObject(object classObject, string objectName)
        {
            List<string> listOfObjects = GetlistOfObjectsByName(objectName);
            return GetPropertyValueByObject(classObject, listOfObjects);
        }
        #endregion

        #region Gets
        protected string GetResponseContent(RestResponse response)
        {
            return RestSharpUtils.GetResponseContent(response);
        }

        protected string GetResponseContent(BaseHttpResponse response)
        {
            return RestSharpUtils.GetHttpResponseContent(response);
        }

        protected string GetInternalResponseContent<T>(BaseHttpResponse response)
        {
            string responseObtained = GetResponseContent(response);
            var objObtained = GetObjectByContent<T>(responseObtained);
            string contentObtained = JsonHelper.JsonSerialize(objObtained);
            return contentObtained;
        }

        protected string GetContent(string responseContent)
        {
            bool haveSortBy = TestData.HaveSortBy();

            string content = JsonHelper.JsonSerialize(GetObjectGeneric(responseContent));
            if (haveSortBy)
                content = SortContentByField(content);

            return content;
        }

        protected string SortContentByField(string content)
        {
            object obj = GetListObject(content);
            string contentSorted = SortListByField(obj, content);
            return contentSorted;
        }

        protected string SortListByField<T>(T obj, string content)
        {
            string propertyName = TestData.GetSortBy();
            Type ClassType = GetTypeOfGenericObjectList(obj);
            PropertyInfo PropertyInfo = ClassType.GetProperty(propertyName);

            if (PropertyInfo == null)
                throw new SortByInvalidPropertyException(propertyName, MessageBuilder);
            else
            {
                List<object> listObject = ((IEnumerable<T>)obj).Cast<object>().ToList();
                listObject = listObject.OrderBy(x => (PropertyInfo.GetValue(x) ?? string.Empty).ToString()).ToList();
                content = JsonHelper.JsonSerialize(listObject);
            }
            return content;
        }

        protected int GetCountOfRecordsOfTheContent<T>(string contentObtained)
        {
            try
            {
                List<T> listObjectsOfContent = JsonHelper.JsonDeserialize<List<T>>(contentObtained);
                return listObjectsOfContent.Count;
            }
            catch (JsonSerializationException ex)
            {
                T obj = JsonHelper.JsonDeserialize<T>(contentObtained);
                if (string.IsNullOrEmpty(obj.ToString()))
                    throw ex;
                else
                    return 1;
            }
        }

        protected string GetExpectedFile(Encoding? encoding = null, string? fileName = null)
        {
            return GetFile(FileTypeEnum.Expected, encoding, fileName);
        }

        protected string GetRequestFile(Encoding? encoding = null)
        {
            return GetFile(FileTypeEnum.Request, encoding);
        }

        protected string GetFile(FileTypeEnum fileTypeEnum, Encoding? encoding, string? fileName = null)
        {
            encoding = encoding ?? Encoding.GetEncoding(FilesHelper.GetDefaultEncoding());
            string fileNameUsed = string.IsNullOrEmpty(fileName) ? testMethodName : fileName;
            return FilesHelper.GetTestResourceFileJson(fileTypeEnum, testControllerName, testClassName, fileNameUsed, encoding);
        }

        protected List<string> GetlistOfObjectsByName(string objectName)
        {
            List<string> listObjects = objectName.Split('.').ToList();
            return listObjects;
        }

        protected List<string> GetClassesNamesFromObjectList(List<string> objects)
        {
            List<string> listClassesNames = objects;
            listClassesNames.Remove(GetPropertyNameFromObjectList(objects));
            return listClassesNames;
        }

        private Type GetTypeOfGenericObjectList(object obj)
        {
            Type ClassType = obj.GetType();
            Type ListType = ClassType.GetInterfaces().Where(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>)).First();
            Type ItemType = ListType.GetGenericArguments()[0];
            return ItemType;
        }
        #endregion

        #region Validators
        private T ValidateAndReturnInputParametersResult<T>(List<T> listObject)
        {
            if (listObject.Count == 0)
                throw new InputParametersNoDataReturnException(MessageBuilder);
            else if (listObject.Count > 1)
                throw new InputParametersWrongQuantityReturnException(1, listObject.Count, MessageBuilder);
            else
                return listObject.First();
        }

        private object ValidateAndReturnInputParametersByObjectResult(List<object> listObject)
        {
            int expectedCount = TestData.GetCountOfRecords();
            if (expectedCount > 1)
                return listObject;
            else
            {
                if (listObject.Count == 0)
                    throw new InputParametersByObjectNoDataReturnException(MessageBuilder);
                else if (listObject.Count > 1)
                    throw new InputParametersByObjectWrongQuantityReturnException(1, listObject.Count, MessageBuilder);
                else
                    return listObject.First();
            }
        }
        #endregion
    }
}