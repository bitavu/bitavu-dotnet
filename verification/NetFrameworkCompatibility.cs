#if NETFRAMEWORK
// Supplies the newer members the verification program uses when it runs on .NET Framework.
using System.Net;
using System.Security.Cryptography;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

internal static class NetFrameworkCompatibility
{
    extension(SHA256)
    {
        public static byte[] HashData(byte[] source)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(source);
        }
    }

    extension(HttpStatusCode)
    {
        public static HttpStatusCode TooManyRequests => (HttpStatusCode)429;
    }

    public static bool Contains(this string value, string search, StringComparison comparison) =>
        value.IndexOf(search, comparison) >= 0;

    public static Task CancelAsync(this CancellationTokenSource source)
    {
        source.Cancel();
        return Task.CompletedTask;
    }
}
#endif
