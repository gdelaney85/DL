using System;
using UnityEngine;

// Token: 0x02000A59 RID: 2649
public class ChangeResolution : MonoBehaviour
{
	// Token: 0x06004DF4 RID: 19956 RVA: 0x0015E880 File Offset: 0x0015CA80
	private void Awake()
	{
		int getScreenResolutionWidth = ScreenResolution.Instance.GetScreenResolutionWidth;
		if (getScreenResolutionWidth == Screen.width)
		{
			RenderData.SetResolutionScreen();
		}
		RenderData.SetTextureQuality();
		RenderData.SetupDistanceFieldVariants();
	}

	// Token: 0x06004DF5 RID: 19957 RVA: 0x0015E8B4 File Offset: 0x0015CAB4
	private void Start()
	{
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = new Action(this.AnimateLogo);
	}

	// Token: 0x06004DF6 RID: 19958 RVA: 0x0015E8EC File Offset: 0x0015CAEC
	private void AnimateLogo()
	{
		if (this.AudioLogo != null)
		{
			this.AudioLogo.Play();
		}
		this.AnimationGO.gameObject.SetActive(true);
	}

	// Token: 0x04003D38 RID: 15672
	public GameObject AnimationGO;

	// Token: 0x04003D39 RID: 15673
	public AudioSource AudioLogo;
}
