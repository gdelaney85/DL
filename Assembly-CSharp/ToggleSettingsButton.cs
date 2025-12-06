using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D38 RID: 3384
public class ToggleSettingsButton : MonoBehaviour
{
	// Token: 0x06006474 RID: 25716 RVA: 0x001D8764 File Offset: 0x001D6964
	private void Awake()
	{
		if (this.isAudioSounds)
		{
			bool isActive;
			if (PersistentAudioSettings.MixerVolume != null)
			{
				float? mixerVolume = PersistentAudioSettings.MixerVolume;
				isActive = (mixerVolume != null && mixerVolume.Value > 0f);
			}
			else
			{
				isActive = true;
			}
			this._isActive = isActive;
		}
		else
		{
			bool isActive2;
			if (PersistentAudioSettings.MusicVolume != null)
			{
				float? musicVolume = PersistentAudioSettings.MusicVolume;
				isActive2 = (musicVolume != null && musicVolume.Value > 0f);
			}
			else
			{
				isActive2 = true;
			}
			this._isActive = isActive2;
		}
		this.refreshState();
	}

	// Token: 0x06006475 RID: 25717 RVA: 0x001D8804 File Offset: 0x001D6A04
	private void updateAudio()
	{
		if (this.isAudioSounds)
		{
			PersistentAudioSettings.MixerVolume = new float?((!this._isActive) ? 0f : 1f);
		}
		else
		{
			PersistentAudioSettings.MusicVolume = new float?((!this._isActive) ? 0f : 1f);
		}
	}

	// Token: 0x06006476 RID: 25718 RVA: 0x001D886C File Offset: 0x001D6A6C
	public void onclick()
	{
		this._isActive = !this._isActive;
		this.updateAudio();
		this.refreshState();
	}

	// Token: 0x06006477 RID: 25719 RVA: 0x001D888C File Offset: 0x001D6A8C
	private void refreshState()
	{
		this.label.alignment = ((!this._isActive) ? NGUIText.Alignment.Right : NGUIText.Alignment.Left);
		this.label.SetText((!this._isActive) ? "OFF" : "ON", false);
		if (this.BackgroundSprite != null)
		{
			this.BackgroundSprite.spriteName = ((!this._isActive) ? this._backgroundDisabled : this._backgroundActive);
		}
		this.buttonToggle.transform.localPosition = ((!this._isActive) ? this.StartPoint.transform.localPosition : this.EndPoint.transform.localPosition);
	}

	// Token: 0x04005630 RID: 22064
	public bool isAudioSounds = true;

	// Token: 0x04005631 RID: 22065
	private string _backgroundActive = "bg-toggle-on";

	// Token: 0x04005632 RID: 22066
	private string _backgroundDisabled = "bg-toggle-off";

	// Token: 0x04005633 RID: 22067
	private bool _isActive;

	// Token: 0x04005634 RID: 22068
	public GameObject StartPoint;

	// Token: 0x04005635 RID: 22069
	public GameObject EndPoint;

	// Token: 0x04005636 RID: 22070
	public UISprite buttonToggle;

	// Token: 0x04005637 RID: 22071
	public UILabel label;

	// Token: 0x04005638 RID: 22072
	public UISprite BackgroundSprite;
}
