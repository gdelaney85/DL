using System;

// Token: 0x0200038B RID: 907
public class Region
{
	// Token: 0x06001EAE RID: 7854 RVA: 0x000918D0 File Offset: 0x0008FAD0
	public static CloudRegionCode Parse(string codeAsString)
	{
		codeAsString = codeAsString.ToLower();
		CloudRegionCode result = CloudRegionCode.none;
		if (Enum.IsDefined(typeof(CloudRegionCode), codeAsString))
		{
			result = (CloudRegionCode)((int)Enum.Parse(typeof(CloudRegionCode), codeAsString));
		}
		return result;
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x00091914 File Offset: 0x0008FB14
	internal static CloudRegionFlag ParseFlag(string codeAsString)
	{
		codeAsString = codeAsString.ToLower();
		CloudRegionFlag result = (CloudRegionFlag)0;
		if (Enum.IsDefined(typeof(CloudRegionFlag), codeAsString))
		{
			result = (CloudRegionFlag)((int)Enum.Parse(typeof(CloudRegionFlag), codeAsString));
		}
		return result;
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x00091958 File Offset: 0x0008FB58
	public override string ToString()
	{
		return string.Format("'{0}' \t{1}ms \t{2}", this.Code, this.Ping, this.HostAndPort);
	}

	// Token: 0x0400172A RID: 5930
	public CloudRegionCode Code;

	// Token: 0x0400172B RID: 5931
	public string HostAndPort;

	// Token: 0x0400172C RID: 5932
	public int Ping;
}
