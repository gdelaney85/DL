using System;
using System.Collections.Generic;
using LitJson;

// Token: 0x020001FB RID: 507
public class BMUrls
{
	// Token: 0x06001063 RID: 4195 RVA: 0x000325B8 File Offset: 0x000307B8
	public BMUrls()
	{
		this.downloadUrls = new Dictionary<string, string>
		{
			{
				"WebPlayer",
				string.Empty
			},
			{
				"Standalones",
				string.Empty
			},
			{
				"IOS",
				string.Empty
			},
			{
				"Android",
				string.Empty
			},
			{
				"WP8",
				string.Empty
			}
		};
		this.outputs = new Dictionary<string, string>
		{
			{
				"WebPlayer",
				string.Empty
			},
			{
				"Standalones",
				string.Empty
			},
			{
				"IOS",
				string.Empty
			},
			{
				"Android",
				string.Empty
			},
			{
				"WP8",
				string.Empty
			}
		};
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00032690 File Offset: 0x00030890
	public string GetInterpretedDownloadUrl(BuildPlatform platform, string texfmt = null)
	{
		return BMUtility.InterpretPath(this.downloadUrls[platform.ToString()], platform, texfmt);
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x000326B0 File Offset: 0x000308B0
	public string GetInterpretedOutputPath(BuildPlatform platform, string texfmt = null)
	{
		return BMUtility.InterpretPath(this.outputs[platform.ToString()], platform, texfmt);
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x000326D0 File Offset: 0x000308D0
	public static string StandarizeTextureFormat(string txtfmt)
	{
		string text = txtfmt.ToLowerInvariant();
		switch (text)
		{
		case "atitc":
		case "atc":
			return "ATC";
		case "dxt":
		case "s3tc":
		case "dxtc":
			return "DXT";
		case "pvr":
		case "pvrtc":
			return "PVRTC";
		case "etc":
		case "etc1":
			return "ETC";
		case "etc2":
			return "ETC2";
		}
		return string.Empty;
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x000327D0 File Offset: 0x000309D0
	public static string GetBestTextureFormatSupport()
	{
		if (BMUrls._bestTextureFormatSupport == null)
		{
			BMUrls._bestTextureFormatSupport = BMUrls.StandarizeTextureFormat("etc");
		}
		return BMUrls._bestTextureFormatSupport;
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x000327F0 File Offset: 0x000309F0
	public static string SerializeToString(BMUrls urls)
	{
		return JsonMapper.ToJson(urls);
	}

	// Token: 0x04000980 RID: 2432
	public Dictionary<string, string> downloadUrls;

	// Token: 0x04000981 RID: 2433
	public Dictionary<string, string> outputs;

	// Token: 0x04000982 RID: 2434
	public BuildPlatform bundleTarget = BuildPlatform.Standalones;

	// Token: 0x04000983 RID: 2435
	public bool useEditorTarget;

	// Token: 0x04000984 RID: 2436
	public bool downloadFromOutput;

	// Token: 0x04000985 RID: 2437
	public bool offlineCache;

	// Token: 0x04000986 RID: 2438
	public string androidSubTarget;

	// Token: 0x04000987 RID: 2439
	private static string _bestTextureFormatSupport;
}
