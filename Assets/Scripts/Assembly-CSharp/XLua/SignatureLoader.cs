using System;
using System.Security.Cryptography;

namespace XLua
{
	public class SignatureLoader
	{
		private LuaEnv.CustomLoader userLoader;

		private global::System.Security.Cryptography.RSACryptoServiceProvider rsa;

		private global::System.Security.Cryptography.SHA1 sha;

		public SignatureLoader(string publicKey, LuaEnv.CustomLoader loader)
		{
			rsa = new global::System.Security.Cryptography.RSACryptoServiceProvider();
			rsa.ImportCspBlob(global::System.Convert.FromBase64String(publicKey));
			sha = new global::System.Security.Cryptography.SHA1CryptoServiceProvider();
			userLoader = loader;
		}

		private byte[] load_and_verify(ref string filepath)
		{
			byte[] array = userLoader(ref filepath);
			if (array != null)
			{
				string text;
				string text2;
				if (array.Length > 127)
				{
					byte[] array2 = new byte[128];
					byte[] array3 = new byte[array.Length + -128];
					global::System.Array.Copy(array, array2, 128);
					global::System.Array.Copy(array, 128, array3, 0, array3.Length);
					if (rsa.VerifyData(array3, sha, array2))
					{
						return array3;
					}
					text = filepath;
					text2 = " has invalid signature!";
				}
				else
				{
					text = filepath;
					text2 = " length less than 128!";
				}
				throw new global::System.InvalidProgramException(text + text2);
			}
			return null;
		}

		public static implicit operator LuaEnv.CustomLoader(SignatureLoader signatureLoader)
		{
			return signatureLoader.load_and_verify;
		}
	}
}
