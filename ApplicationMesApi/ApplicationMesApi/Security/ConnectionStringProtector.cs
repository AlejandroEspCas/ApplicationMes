using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace ApplicationMesApi.Security;

/// <summary>
/// Encrypts and decrypts the connection string stored in appsettings.json.
/// AES-256-CBC with a key derived (SHA-256) from the secret stored under
/// <c>Encryption:PublicKey</c>. A random IV is generated per encryption and
/// prepended to the ciphertext before Base64 encoding.
/// </summary>
public static class ConnectionStringProtector
{
    public const string PublicKeyPath = "Encryption:PublicKey";
    public const string ConnectionStringName = "DefaultConnection";

    private const int KeyLength = 32;
    private const int IvLength = 16;

    public static string Encrypt(string publicKey, string plainText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKey);

        using var aes = Aes.Create();
        aes.Key = DeriveKey(publicKey);
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        var payload = new byte[IvLength + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, payload, 0, IvLength);
        Buffer.BlockCopy(cipherBytes, 0, payload, IvLength, cipherBytes.Length);

        return Convert.ToBase64String(payload);
    }

    public static string Decrypt(string publicKey, string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);

        byte[] data;

        try
        {
            data = Convert.FromBase64String(payload);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("The encrypted connection string is not valid Base64.", ex);
        }

        if (data.Length <= IvLength || (data.Length - IvLength) % 16 != 0)
        {
            throw new InvalidOperationException("The encrypted connection string has an invalid length.");
        }

        using var aes = Aes.Create();
        aes.Key = DeriveKey(publicKey);
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.IV = data.AsSpan(0, IvLength).ToArray();

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(data, IvLength, data.Length - IvLength);

        return Encoding.UTF8.GetString(plainBytes);
    }

    /// <summary>
    /// Reads the encrypted connection string and the key from configuration and
    /// returns the decrypted value. Fails fast with an actionable message.
    /// </summary>
    public static string Resolve(IConfiguration configuration)
    {
        var payload = configuration.GetConnectionString(ConnectionStringName);
        var publicKey = configuration[PublicKeyPath];

        if (string.IsNullOrWhiteSpace(payload))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured.");
        }

        if (string.IsNullOrWhiteSpace(publicKey))
        {
            throw new InvalidOperationException(
                $"'{PublicKeyPath}' is not configured. Run scripts/encrypt-connection-string.ps1 to generate one.");
        }

        try
        {
            return Decrypt(publicKey, payload);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException(
                "The connection string could not be decrypted. Verify ConnectionStrings:DefaultConnection and Encryption:PublicKey.",
                ex);
        }
    }

    /// <summary>
    /// Used by the design-time DbContext factory, which must keep working while
    /// the connection string is still in plain text.
    /// </summary>
    public static bool TryDecrypt(string? publicKey, string? payload, out string value)
    {
        value = string.Empty;

        if (string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(payload))
        {
            return false;
        }

        try
        {
            value = Decrypt(publicKey, payload);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static byte[] DeriveKey(string publicKey) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(publicKey));
}
