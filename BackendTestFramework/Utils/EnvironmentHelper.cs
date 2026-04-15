namespace BackendTestFramework.Utils
{
    public class EnvironmentHelper
    {
        public static string GetEnvironmentVariable(string environmentVariableName)
        {
            return Environment.GetEnvironmentVariable(environmentVariableName);
        }
    }
}