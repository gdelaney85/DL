using System;
using Ionic.Zlib;

// Token: 0x02000529 RID: 1321
public static class HttpEncoding
{
	// Token: 0x06002CD4 RID: 11476 RVA: 0x000CC3B8 File Offset: 0x000CA5B8
	public static bool IsCompressed(string enc)
	{
		return enc == "deflate" || enc == "gzip";
	}

	// Token: 0x06002CD5 RID: 11477 RVA: 0x000CC3D8 File Offset: 0x000CA5D8
	public static byte[] Encode(byte[] data, string enc)
	{
		if (string.IsNullOrEmpty(enc))
		{
			return data;
		}
		if (enc == "deflate")
		{
			return DeflateStream.CompressBuffer(data);
		}
		if (enc == "gzip")
		{
			return GZipStream.CompressBuffer(data);
		}
		throw new InvalidOperationException("Unknown encoding.");
	}

	// Token: 0x06002CD6 RID: 11478 RVA: 0x000CC42C File Offset: 0x000CA62C
	public static byte[] Decode(byte[] data, string enc)
	{
		if (string.IsNullOrEmpty(enc))
		{
			return data;
		}
		if (enc == "deflate")
		{
			return DeflateStream.UncompressBuffer(data);
		}
		if (enc == "gzip")
		{
			return GZipStream.UncompressBuffer(data);
		}
		throw new InvalidOperationException("Unknown encoding.");
	}

	// Token: 0x04002021 RID: 8225
	public const string Deflate = "deflate";

	// Token: 0x04002022 RID: 8226
	public const string Gzip = "gzip";

	// Token: 0x04002023 RID: 8227
	public static readonly string[] CompressedEncodings = new string[]
	{
		"deflate",
		"gzip"
	};

	// Token: 0x04002024 RID: 8228
	public static string DefaultBodyCompression = "gzip";
}
