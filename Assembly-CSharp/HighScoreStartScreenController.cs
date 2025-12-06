using System;
using UnityEngine;

// Token: 0x02000A9A RID: 2714
public class HighScoreStartScreenController : MonoBehaviour
{
	// Token: 0x06005020 RID: 20512 RVA: 0x0016D450 File Offset: 0x0016B650
	private void Start()
	{
		float num = (float)this.root.activeHeight / (float)ScreenResolution.Instance.GetScreenResolutionHeight;
		this._screenWidth = Mathf.CeilToInt((float)ScreenResolution.Instance.GetScreenResolutionWidth * num);
		this.AnimateIntro();
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x0016D494 File Offset: 0x0016B694
	private void AnimateIntro()
	{
		this.SpritePanel1.transform.position = new Vector3(this.SpritePanel1.transform.position.x, (float)this.SpritePanel1.height * 0.5f, this.SpritePanel1.transform.position.z);
		this.TweenPosition1.from.y = (float)this.SpritePanel1.height;
		this.TweenPosition1.to.y = (float)this.SpritePanel1.height;
		this.SpritePanel1.width = this._screenWidth + 20;
		this.SpritePanel2.transform.position = new Vector3(this.SpritePanel2.transform.position.x, 0f, this.SpritePanel2.transform.position.z);
		this.TweenPosition2.from.y = 0f;
		this.TweenPosition2.to.y = 0f;
		this.SpritePanel2.width = this._screenWidth + 20;
		this.SpritePanel3.transform.position = new Vector3(this.SpritePanel3.transform.position.x, (float)(-(float)this.SpritePanel2.height) * 0.5f, this.SpritePanel2.transform.position.z);
		this.TweenPosition3.from.y = (float)(-(float)this.SpritePanel2.height);
		this.TweenPosition3.to.y = (float)(-(float)this.SpritePanel2.height);
		this.SpritePanel3.width = this._screenWidth + 20;
		this.TweenPosition1.enabled = true;
		this.TweenPosition2.enabled = true;
		this.TweenPosition3.enabled = true;
	}

	// Token: 0x04003FF1 RID: 16369
	public UIRoot root;

	// Token: 0x04003FF2 RID: 16370
	public UISprite SpritePanel1;

	// Token: 0x04003FF3 RID: 16371
	public TweenPosition TweenPosition1;

	// Token: 0x04003FF4 RID: 16372
	public UISprite SpritePanel2;

	// Token: 0x04003FF5 RID: 16373
	public TweenPosition TweenPosition2;

	// Token: 0x04003FF6 RID: 16374
	public UISprite SpritePanel3;

	// Token: 0x04003FF7 RID: 16375
	public TweenPosition TweenPosition3;

	// Token: 0x04003FF8 RID: 16376
	public GUIGoals.Direction PanelDirection1;

	// Token: 0x04003FF9 RID: 16377
	public GUIGoals.Direction PanelDirection2;

	// Token: 0x04003FFA RID: 16378
	public GUIGoals.Direction PanelDirection3;

	// Token: 0x04003FFB RID: 16379
	private int _screenWidth;
}
