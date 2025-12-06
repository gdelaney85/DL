using System;
using UnityEngine;

// Token: 0x02000A5F RID: 2655
public class CrystalButtonAnimationController : MonoBehaviour
{
	// Token: 0x06004E09 RID: 19977 RVA: 0x0015EF04 File Offset: 0x0015D104
	private void LateUpdate()
	{
		this.badge.gameObject.SetActive(false);
		if (UserState.Instance.FreeGachaIsUnlocked && (UserState.Instance.FreeGachaAvailable || UserState.Instance.ViralGachaAvailable))
		{
			this.ParticlesButton.gameObject.SetActive(true);
			this.ParticlesButton.Play();
			this.buttonGacha.spriteName = "bt-orange_50";
			this.GachaAvailable.SetActive(true);
			this.GachaNotAvailable.SetActive(false);
			this.buttonGacha.GetComponent<TweenRotation>().enabled = true;
		}
		else
		{
			this.ParticlesButton.Stop();
			this.ParticlesButton.gameObject.SetActive(false);
			this.buttonGacha.spriteName = "bt-transparent_50";
			this.GachaAvailable.SetActive(false);
			this.GachaNotAvailable.SetActive(true);
			this.buttonGacha.GetComponent<TweenRotation>().enabled = false;
			this.buttonGacha.transform.localRotation = Quaternion.identity;
		}
	}

	// Token: 0x04003D5D RID: 15709
	public UISprite badge;

	// Token: 0x04003D5E RID: 15710
	public UISprite buttonGacha;

	// Token: 0x04003D5F RID: 15711
	public ParticleSystem ParticlesButton;

	// Token: 0x04003D60 RID: 15712
	public GameObject GachaAvailable;

	// Token: 0x04003D61 RID: 15713
	public GameObject GachaNotAvailable;
}
