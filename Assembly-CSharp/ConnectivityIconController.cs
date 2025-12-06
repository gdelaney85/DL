using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A5A RID: 2650
public class ConnectivityIconController : MonoBehaviour
{
	// Token: 0x06004DF8 RID: 19960 RVA: 0x0015E93C File Offset: 0x0015CB3C
	public void WifiOn()
	{
		if (this.state == ConnectivityIconController.IconState.On_shown || this.state == ConnectivityIconController.IconState.Disappearing || this.state == ConnectivityIconController.IconState.Not_shown)
		{
			return;
		}
		this.state = ConnectivityIconController.IconState.On_shown;
		this.wifiIcon.spriteName = "ic-wifiOn";
		base.StartCoroutine(this.WaitAndDisappearRight());
	}

	// Token: 0x06004DF9 RID: 19961 RVA: 0x0015E994 File Offset: 0x0015CB94
	private IEnumerator WaitAndDisappearRight()
	{
		yield return new WaitForSeconds(this.waitToDisappear);
		TweenPosition.Begin(this.wifiIcon.gameObject, this.appearTime, new Vector3(this.wifiIcon.transform.localPosition.x - 130f, this.wifiIcon.transform.localPosition.y, 0f));
		this.state = ConnectivityIconController.IconState.Not_shown;
		yield break;
	}

	// Token: 0x06004DFA RID: 19962 RVA: 0x0015E9B0 File Offset: 0x0015CBB0
	public void WifiOff()
	{
		if (this.state == ConnectivityIconController.IconState.Off_shown)
		{
			return;
		}
		this.wifiIcon.spriteName = "ic-wifiOff";
		if (this.state == ConnectivityIconController.IconState.Not_shown)
		{
			TweenPosition.Begin(this.wifiIcon.gameObject, this.appearTime, new Vector3(this.wifiIcon.transform.localPosition.x + 130f, this.wifiIcon.transform.localPosition.y, 0f));
		}
		this.state = ConnectivityIconController.IconState.Off_shown;
	}

	// Token: 0x04003D3A RID: 15674
	private const string wifiOnText = "ic-wifiOn";

	// Token: 0x04003D3B RID: 15675
	private const string wifiOffText = "ic-wifiOff";

	// Token: 0x04003D3C RID: 15676
	public UISprite wifiIcon;

	// Token: 0x04003D3D RID: 15677
	private float appearTime = 0.3f;

	// Token: 0x04003D3E RID: 15678
	private float waitToDisappear = 3f;

	// Token: 0x04003D3F RID: 15679
	private ConnectivityIconController.IconState state;

	// Token: 0x02000A5B RID: 2651
	private enum IconState
	{
		// Token: 0x04003D41 RID: 15681
		Not_shown,
		// Token: 0x04003D42 RID: 15682
		Off_shown,
		// Token: 0x04003D43 RID: 15683
		On_shown,
		// Token: 0x04003D44 RID: 15684
		Disappearing
	}
}
