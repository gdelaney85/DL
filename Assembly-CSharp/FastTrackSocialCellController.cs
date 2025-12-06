using System;
using UnityEngine;

// Token: 0x02000A6C RID: 2668
public class FastTrackSocialCellController : MonoBehaviour
{
	// Token: 0x06004E6E RID: 20078 RVA: 0x00161FC0 File Offset: 0x001601C0
	public void SetInfo(RankingCellData rcd)
	{
		if (!string.IsNullOrEmpty(rcd.provider))
		{
			this.Thumbnail.SetFriend(rcd.provider, rcd.externalID.ToString(), null);
		}
		else
		{
			TextureDownloader textureDownloader = this.Thumbnail.gameObject.AddComponent<TextureDownloader>();
			this.Thumbnail.enabled = false;
			textureDownloader.LoadingSprite = this.Thumbnail.LoadingObj;
			textureDownloader.TextureObject = this.Thumbnail.PortraitTexture;
			textureDownloader.SetTexture("dragon_no_thumbnail");
		}
		this.nameLabel.SetText(rcd.name, false);
		this.pointsLabel.SetText(rcd.points.ToString(), false);
		if (rcd.id == ServiceLocator.Instance.HttpManager.UserId)
		{
			this.nameLabel.color = this.yellow;
			this.pointsLabel.color = this.yellow;
		}
	}

	// Token: 0x04003DE4 RID: 15844
	public FriendPortrait Thumbnail;

	// Token: 0x04003DE5 RID: 15845
	public UILabel nameLabel;

	// Token: 0x04003DE6 RID: 15846
	public UILabel pointsLabel;

	// Token: 0x04003DE7 RID: 15847
	private Color yellow = new Color(0.9411765f, 0.70980394f, 0f);
}
