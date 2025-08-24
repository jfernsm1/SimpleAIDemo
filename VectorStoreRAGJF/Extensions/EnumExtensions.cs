// Copyright (c) Microsoft. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VectorStoreRAGJF.Extensions;

//public enum OrderStatus
//{
//    [Display(Name = "Pending Approval")]
//    Pending,
//    [Display(Name = "In Progress")]
//    InProgress,
//    [Display(Name = "Completed Successfully")]
//    Completed,
//    Cancelled
//}

/// <summary>
/// Extension methods for Enum types to retrieve display names.
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Retrieves the display name of an enum value using the DisplayAttribute.
    /// </summary>
    /// <param name="enumValue"></param>
    /// <returns></returns>
    public static string GetDisplayName(this Enum enumValue)
    {
        return enumValue.GetType()
                        .GetMember(enumValue.ToString())
                        .FirstOrDefault()?
                        .GetCustomAttribute<DisplayAttribute>(false)?
                        .Name ?? enumValue.ToString();
    }
}
