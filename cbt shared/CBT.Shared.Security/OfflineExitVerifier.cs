using System;
using System.Security.Cryptography;
using System.Text;

namespace CBT.Shared.Security;

public static class OfflineExitVerifier
{
	private const string Prefix = "pbkdf2-sha256";

	public const int DefaultIterations = 300000;

	private const int SaltSize = 16;

	private const int HashSize = 32;

	public static string Create(string password, int iterations = 300000)
	{
		byte[] bytes = RandomNumberGenerator.GetBytes(16);
		byte[] inArray = Derive(password, bytes, iterations);
		return $"{"pbkdf2-sha256"}${iterations}${Convert.ToBase64String(bytes)}${Convert.ToBase64String(inArray)}";
	}

	public static bool Verify(string password, string? verifier)
	{
		if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(verifier))
		{
			return false;
		}
		string[] array = verifier.Split('$');
		if (array.Length != 4 || array[0] != "pbkdf2-sha256")
		{
			return false;
		}
		if (!int.TryParse(array[1], out var result) || result < 1000 || result > 10000000)
		{
			return false;
		}
		try
		{
			byte[] salt = Convert.FromBase64String(array[2]);
			byte[] array2 = Convert.FromBase64String(array[3]);
			return CryptographicOperations.FixedTimeEquals(Derive(password, salt, result), array2);
		}
		catch (FormatException)
		{
			return false;
		}
	}

	private static byte[] Derive(string password, byte[] salt, int iterations)
	{
		return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, 32);
	}
}
