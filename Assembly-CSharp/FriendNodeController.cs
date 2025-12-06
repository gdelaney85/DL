using System;
using UnityEngine;

// Token: 0x02000C2E RID: 3118
public class FriendNodeController : MonoBehaviour
{
	// Token: 0x06005D44 RID: 23876 RVA: 0x001AB170 File Offset: 0x001A9370
	public void Init(string userId)
	{
		this._userId = userId;
		if (SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.getAvatar(this._userId, new SocialPictureManager.Callback(this.setTexture));
		}
	}

	// Token: 0x06005D45 RID: 23877 RVA: 0x001AB1B0 File Offset: 0x001A93B0
	private void OnDestroy()
	{
		if (this._isTextureDone && SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.cancelGetAvatar(this._userId, new SocialPictureManager.Callback(this.setTexture));
		}
	}

	// Token: 0x06005D46 RID: 23878 RVA: 0x001AB1F4 File Offset: 0x001A93F4
	private void setTexture(Texture texture)
	{
		this.uiAvatarTexture.mainTexture = texture;
		this._isTextureDone = true;
	}

	// Token: 0x04004E05 RID: 19973
	public UITexture uiAvatarTexture;

	// Token: 0x04004E06 RID: 19974
	private string _userId;

	// Token: 0x04004E07 RID: 19975
	private bool _isTextureDone;
}
