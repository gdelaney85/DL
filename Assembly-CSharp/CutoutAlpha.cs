using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000B99 RID: 2969
public class CutoutAlpha : MonoBehaviour
{
	// Token: 0x0600595C RID: 22876 RVA: 0x00196910 File Offset: 0x00194B10
	private void Start()
	{
		this.Disappear();
	}

	// Token: 0x0600595D RID: 22877 RVA: 0x00196918 File Offset: 0x00194B18
	private void Update()
	{
		if (this._cuttingOut)
		{
			this._cooldownCounter += Time.deltaTime;
			this._alphaCutoff = Mathf.Lerp(1f, 0f, this._cooldownCounter / this._cooldownTime);
			base.GetComponent<UITexture>().drawCall.dynamicMaterial.SetFloat("_Cutoff", this._alphaCutoff);
			if (this._cooldownCounter > this._cooldownTime)
			{
				this._cuttingOut = false;
				this.Flare.Flare();
				this.Disappear();
			}
		}
	}

	// Token: 0x0600595E RID: 22878 RVA: 0x001969B0 File Offset: 0x00194BB0
	public void SetShotFlames()
	{
		base.GetComponent<UITexture>().mainTexture = this.FlameTex;
	}

	// Token: 0x0600595F RID: 22879 RVA: 0x001969C4 File Offset: 0x00194BC4
	public void SetShotFireball()
	{
		base.GetComponent<UITexture>().mainTexture = this.FireballTex;
	}

	// Token: 0x06005960 RID: 22880 RVA: 0x001969D8 File Offset: 0x00194BD8
	public void StartCooldown(float seconds)
	{
		base.gameObject.SetActive(true);
		this._cooldownTime = seconds;
		this._cooldownCounter = 0f;
		this._cuttingOut = true;
	}

	// Token: 0x06005961 RID: 22881 RVA: 0x00196A00 File Offset: 0x00194C00
	public void Disappear()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06005962 RID: 22882 RVA: 0x00196A10 File Offset: 0x00194C10
	private IEnumerator DisappearAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.Disappear();
		yield break;
	}

	// Token: 0x04004AD1 RID: 19153
	private bool _cuttingOut;

	// Token: 0x04004AD2 RID: 19154
	private float _alphaCutoff = 1f;

	// Token: 0x04004AD3 RID: 19155
	private float _cooldownCounter;

	// Token: 0x04004AD4 RID: 19156
	private float _cooldownTime;

	// Token: 0x04004AD5 RID: 19157
	public FlareEffect Flare;

	// Token: 0x04004AD6 RID: 19158
	public Texture FlameTex;

	// Token: 0x04004AD7 RID: 19159
	public Texture FireballTex;
}
