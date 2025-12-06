using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D43 RID: 3395
public class ButtonSoundOnClick : MonoBehaviour
{
	// Token: 0x060064B3 RID: 25779 RVA: 0x001D9620 File Offset: 0x001D7820
	private void OnClick()
	{
		MasterAudio.PlaySoundAndForget(this.Sound.ToString(), 1f, null, 0f, null);
	}

	// Token: 0x04005679 RID: 22137
	public ButtonSoundOnClick.ButtonSound Sound;

	// Token: 0x02000D44 RID: 3396
	public enum ButtonSound
	{
		// Token: 0x0400567B RID: 22139
		UIDefaultButton,
		// Token: 0x0400567C RID: 22140
		UIMapButton,
		// Token: 0x0400567D RID: 22141
		UICloseButton,
		// Token: 0x0400567E RID: 22142
		UIShopButton,
		// Token: 0x0400567F RID: 22143
		UIPauseButton,
		// Token: 0x04005680 RID: 22144
		UISlideButton,
		// Token: 0x04005681 RID: 22145
		UIUpgrade,
		// Token: 0x04005682 RID: 22146
		UIPlay
	}
}
