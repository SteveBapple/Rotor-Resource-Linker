namespace System.Linker.Friends;

/// <summary>
/// Provides extension methods for formatting and transforming strings.
/// </summary>
internal static class Strings
{
    /// <summary>
    /// Converts the input string into a formatted code-friendly property name representation.
    /// </summary>
    /// <param name="value">The string to be converted into a code property name.</param>
    /// <returns>
    /// A string formatted to be a valid code property name.
    /// If the string is empty or <c>null</c>, an underscore (_) is returned.
    /// </returns>
    public static string ToCodeProperty(this string value)
    => Singletons::StringFormatter.CodeProperty(value);
}