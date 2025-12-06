using System;
using UnityEngine;

// Token: 0x02000D34 RID: 3380
public class RequestFriendCellController : MonoBehaviour
{
	// Token: 0x17000B49 RID: 2889
	// (get) Token: 0x06006461 RID: 25697 RVA: 0x001D82F8 File Offset: 0x001D64F8
	public bool IsClicked
	{
		get
		{
			return this._clicked;
		}
	}

	// Token: 0x17000B4A RID: 2890
	// (get) Token: 0x06006462 RID: 25698 RVA: 0x001D8300 File Offset: 0x001D6500
	public string UserId
	{
		get
		{
			return this._userId;
		}
	}

	// Token: 0x06006463 RID: 25699 RVA: 0x001D8308 File Offset: 0x001D6508
	public void Init(string userId, string name)
	{
		this._userId = userId;
		this.nameUser.SetText(name, false);
		if (SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.getAvatar(this._userId, new SocialPictureManager.Callback(this.setTexture));
		}
	}

	// Token: 0x06006464 RID: 25700 RVA: 0x001D8354 File Offset: 0x001D6554
	private void setTexture(Texture texture)
	{
		this.avatarTexture.mainTexture = texture;
		this._isTextureDone = true;
	}

	// Token: 0x06006465 RID: 25701 RVA: 0x001D836C File Offset: 0x001D656C
	private void OnDestroy()
	{
		if (this._isTextureDone && HttpConnectionManager.Instance.FacebookIsConnected() && SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.cancelGetAvatar(this._userId, new SocialPictureManager.Callback(this.setTexture));
		}
	}

	// Token: 0x06006466 RID: 25702 RVA: 0x001D83C0 File Offset: 0x001D65C0
	public void ReloadChecked(bool clicked)
	{
		this._clicked = clicked;
		this.clickedSprite.gameObject.SetActive(this._clicked);
	}

	// Token: 0x06006467 RID: 25703 RVA: 0x001D83E0 File Offset: 0x001D65E0
	public void Clicked()
	{
		this._clicked = !this._clicked;
		this.clickedSprite.gameObject.SetActive(this._clicked);
	}

	// Token: 0x0400561C RID: 22044
	public UILabel nameUser;

	// Token: 0x0400561D RID: 22045
	public UITexture avatarTexture;

	// Token: 0x0400561E RID: 22046
	public UISprite clickedSprite;

	// Token: 0x0400561F RID: 22047
	private bool _isTextureDone;

	// Token: 0x04005620 RID: 22048
	private string _userId;

	// Token: 0x04005621 RID: 22049
	private bool _clicked = true;
}
