using System;
using System.IO;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x0200059A RID: 1434
	public class ImageUtils
	{
		// Token: 0x0600315F RID: 12639 RVA: 0x000D77B0 File Offset: 0x000D59B0
		public static void CreateDirectory(string dirName)
		{
			if (!Directory.Exists(dirName))
			{
				Directory.CreateDirectory(dirName);
			}
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x000D77C4 File Offset: 0x000D59C4
		public static Error SaveTextureToFile(Texture2D texture, string fileName)
		{
			try
			{
				byte[] buffer = texture.EncodeToPNG();
				string directoryName = Path.GetDirectoryName(fileName);
				ImageUtils.CreateDirectory(directoryName);
				FileStream fileStream = File.Open(fileName, FileMode.Create);
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(buffer);
				fileStream.Close();
			}
			catch (Exception ex)
			{
				return new Error("Could not write the file. " + ex.ToString());
			}
			return null;
		}
	}
}
