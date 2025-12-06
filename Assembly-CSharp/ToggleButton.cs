using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D37 RID: 3383
public class ToggleButton : MonoBehaviour
{
	// Token: 0x06006470 RID: 25712 RVA: 0x001D8568 File Offset: 0x001D6768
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
		if (!this._isActive)
		{
			base.transform.GetComponentInChildren<UISprite>().spriteName = this._backgroundDisabled;
			this.buttonToggle.transform.position = this.EndPoint.transform.position;
		}
	}

	// Token: 0x06006471 RID: 25713 RVA: 0x001D8644 File Offset: 0x001D6844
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

	// Token: 0x06006472 RID: 25714 RVA: 0x001D86AC File Offset: 0x001D68AC
	public void onclick()
	{
		this._isActive = !this._isActive;
		base.transform.GetComponentInChildren<UISprite>().spriteName = ((!this._isActive) ? this._backgroundDisabled : this._backgroundActive);
		Vector3 localPosition = (!this._isActive) ? this.EndPoint.transform.localPosition : this.StartPoint.transform.localPosition;
		this.buttonToggle.transform.localPosition = localPosition;
		this.updateAudio();
	}

	// Token: 0x04005629 RID: 22057
	public bool isAudioSounds = true;

	// Token: 0x0400562A RID: 22058
	private string _backgroundActive = "bg-switch-enable";

	// Token: 0x0400562B RID: 22059
	private string _backgroundDisabled = "bg-switch-disable";

	// Token: 0x0400562C RID: 22060
	private bool _isActive;

	// Token: 0x0400562D RID: 22061
	public GameObject StartPoint;

	// Token: 0x0400562E RID: 22062
	public GameObject EndPoint;

	// Token: 0x0400562F RID: 22063
	public UISprite buttonToggle;
}
