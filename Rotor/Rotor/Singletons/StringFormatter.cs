namespace System.Linker.Singletons;

using Runtime.CompilerServices;

/// <summary>
/// Provides methods for formatting strings.
/// </summary>
unsafe internal static class StringFormatter
{
    /// <summary>
    /// Processes the input string to match the format of a property in code.
    /// </summary>
    /// <param name="input">The input string to be formatted.</param>
    public static string CodeProperty(string input)
    {
        const string fallback = "_";
        if (string.IsNullOrEmpty(input)) return fallback;

        int len = input.Length;
        Span<char> buffer = stackalloc char[len];
        int j = 0;

        fixed (char* pInput = input)
        {
            for (int i = 0; i < len; i++)
            {
                char c = Unsafe.Add(ref Unsafe.AsRef<char>(pInput), i);
                if (char.IsLetterOrDigit(c))
                {
                    buffer[j++] = c;
                }
            }
        }

        if (j == 0) return fallback;

        fixed (char* pBuffer = buffer)
        {
            if (char.IsLetter(pBuffer[0])) return new string(pBuffer, 0, j);
            
            //Fallback to heap allocation
            var arr = new char[j + 1];
            arr[0] = '_';
            buffer.Slice(0, j).CopyTo(arr.AsSpan(1));
            return new string(arr);
        }
    }
}