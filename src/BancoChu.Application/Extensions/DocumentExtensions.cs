using System.Text.RegularExpressions;

namespace BancoChu.Application.Extensions
{
    public static class DocumentExtensions
    {
        public static string OnlyNumbers(this string document)
        {
            if (string.IsNullOrWhiteSpace(document))
                return string.Empty;

            return Regex.Replace(document, @"[^\d]", "");
        }
    }
}