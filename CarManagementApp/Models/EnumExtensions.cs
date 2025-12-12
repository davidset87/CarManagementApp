using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CarManagementApp.Models
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this System.Enum enumValue)
        {
            if (enumValue == null)
                return string.Empty;

            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            
            if (memberInfo.Length > 0)
            {
                var displayAttribute = memberInfo[0].GetCustomAttribute<DisplayAttribute>();
                return displayAttribute?.GetName() ?? enumValue.ToString();
            }
            
            return enumValue.ToString();
        }
    }
}