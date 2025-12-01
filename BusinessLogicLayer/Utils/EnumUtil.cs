using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BusinessLogicLayer.Utils
{
    public static class EnumUtil
    {
        public static string GetEnumDisplayName(this Enum @enum)
        {
            return @enum.GetType()
                        .GetMember(@enum.ToString())
                        .First()
                        .GetCustomAttribute<DisplayAttribute>()?
                        .GetName() ?? @enum.ToString();
        }

        public static T GetEnumFromString<T>(string value) where T : struct, Enum
        {
            if (Enum.TryParse(value, out T @enum))
            {
                return @enum;
            }

            throw new InvalidDataException($"Invalid enum value of type {typeof(T)}");
        }

        public static List<string> GetEnumValuesAsListString<T>()
        {
            return [.. Enum.GetValues(typeof(T)).Cast<T>().Select(e => e?.ToString())];
        }
    }
}
