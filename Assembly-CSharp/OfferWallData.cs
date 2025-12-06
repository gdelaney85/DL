using System;

// Token: 0x02000B52 RID: 2898
public class OfferWallData
{
	// Token: 0x06005744 RID: 22340 RVA: 0x0018996C File Offset: 0x00187B6C
	public OfferWallData(bool enableForAndroid, bool enableForIOS)
	{
		this.Enable = enableForAndroid;
	}

	// Token: 0x17000A9E RID: 2718
	// (get) Token: 0x06005745 RID: 22341 RVA: 0x0018997C File Offset: 0x00187B7C
	// (set) Token: 0x06005746 RID: 22342 RVA: 0x00189984 File Offset: 0x00187B84
	public bool Enable { get; private set; }
}
