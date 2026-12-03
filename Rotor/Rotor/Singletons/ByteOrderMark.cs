using System.IO;

namespace System.Linker.Singletons;

/// <summary>
/// Provides functionality for handling Byte Order Marks (BOM) in streams.
/// </summary>
internal static class ByteOrderMark
{
    private readonly static byte[] ByteOrderMarkBytes;

    static ByteOrderMark()
    {
        ByteOrderMarkBytes = [0xEF, 0xBB, 0xBF];
    }

    /// <summary>
    /// Seeks the stream to the end of its Byte Order Mark (BOM) section if a BOM is present.
    /// If no BOM is detected, the stream is reset to the beginning.
    /// </summary>
    /// <param name="stream">
    /// The input stream to be processed for Byte Order Mark (BOM) detection and adjustment.
    /// </param>
    public static void SeekEnd(Stream stream)
    {
        stream.Seek(0, SeekOrigin.Begin);
        for (int i = 0; i < ByteOrderMarkBytes.Length; ++i)
        {
            if ((byte)stream.ReadByte() == ByteOrderMarkBytes[i]) continue;
            
            stream.Seek(0, SeekOrigin.Begin);
            break;
        }
    }
}