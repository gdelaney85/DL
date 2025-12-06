using System;

// Token: 0x02000376 RID: 886
public class PhotonMessageInfo
{
	// Token: 0x06001D69 RID: 7529 RVA: 0x0008C7D0 File Offset: 0x0008A9D0
	public PhotonMessageInfo()
	{
		this.sender = PhotonNetwork.player;
		this.timeInt = (int)(PhotonNetwork.time * 1000.0);
		this.photonView = null;
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x0008C80C File Offset: 0x0008AA0C
	public PhotonMessageInfo(PhotonPlayer player, int timestamp, PhotonView view)
	{
		this.sender = player;
		this.timeInt = timestamp;
		this.photonView = view;
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x06001D6B RID: 7531 RVA: 0x0008C82C File Offset: 0x0008AA2C
	public double timestamp
	{
		get
		{
			uint num = (uint)this.timeInt;
			double num2 = num;
			return num2 / 1000.0;
		}
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x0008C850 File Offset: 0x0008AA50
	public override string ToString()
	{
		return string.Format("[PhotonMessageInfo: Sender='{1}' Senttime={0}]", this.timestamp, this.sender);
	}

	// Token: 0x04001685 RID: 5765
	private int timeInt;

	// Token: 0x04001686 RID: 5766
	public PhotonPlayer sender;

	// Token: 0x04001687 RID: 5767
	public PhotonView photonView;
}
