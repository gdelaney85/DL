using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AE7 RID: 2791
[RequireComponent(typeof(UIProgressBar))]
public class FillBarController : MonoBehaviour
{
	// Token: 0x0600528D RID: 21133 RVA: 0x0017C89C File Offset: 0x0017AA9C
	private void SetProgressBar(string layer)
	{
		this.progressBar = base.gameObject.GetComponent<UIProgressBar>();
		this.progressBar.foregroundWidget = this.fillBar;
		this.progressBar.backgroundWidget = this.backgroundBar;
		this.progressBarMark = this.markBar.gameObject.GetComponent<UIProgressBar>();
		this.progressBarMark.foregroundWidget = this.markBar;
		this.progressBarMark.backgroundWidget = this.backgroundBar;
		if (this.particleParent.transform.childCount == 0)
		{
			GameObject gameObject = Resources.Load("GUI/PFX_StatusBar_loop") as GameObject;
			gameObject = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			gameObject.transform.parent = this.particleParent.transform;
			gameObject.transform.localScale = new Vector3(1f, 1f, 360f);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer(layer));
			this.particleParent.SetActive(false);
		}
		this.particleWidget = this.particleMover.GetComponent<UIWidget>();
		this.particleWidget.width = this.fillBar.width;
	}

	// Token: 0x0600528E RID: 21134 RVA: 0x0017C9CC File Offset: 0x0017ABCC
	public void Reset()
	{
		if (this.particleWidget != null)
		{
			this.particleWidget.width = (int)(0f * this.initialPercentage);
		}
		this.animating = false;
		if (this.particleParent.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(this.particleParent.transform.GetChild(0).gameObject);
		}
	}

	// Token: 0x0600528F RID: 21135 RVA: 0x0017CA3C File Offset: 0x0017AC3C
	public void SetStartSize(float startValue, string layer)
	{
		this.SetProgressBar(layer);
		this.progressBar.value = startValue;
		this.progressBarMark.value = startValue;
	}

	// Token: 0x06005290 RID: 21136 RVA: 0x0017CA60 File Offset: 0x0017AC60
	public void SetMarkBarTime(float timeMarkBar)
	{
		this.timeToIncreaseMarkBar = timeMarkBar;
		this.timePassed = timeMarkBar * this.initialPercentage;
	}

	// Token: 0x06005291 RID: 21137 RVA: 0x0017CA78 File Offset: 0x0017AC78
	public void SetSize(float startValue, float endValue, int amountToIncrease, Action onFinishAction, Action onBarReachMax)
	{
		this.SetProgressBar("GUILevel3");
		this.finishedAnimation = onFinishAction;
		this.barReachesMax = onBarReachMax;
		this.timesToIncrease = amountToIncrease;
		this.initialPercentage = startValue;
		this.endPercentage = ((this.timesToIncrease <= 0) ? endValue : 1f);
		this.remainingPercentage = endValue;
		this.reachedMax = false;
		this.timePassed = this.timeToIncreaseMarkBar * this.initialPercentage;
		this.animating = true;
		this.animatingMarkBar = true;
		this.animatingProgressBar = false;
	}

	// Token: 0x06005292 RID: 21138 RVA: 0x0017CB04 File Offset: 0x0017AD04
	private IEnumerator WaitAndAnimate()
	{
		yield return new WaitForSeconds(0.3f);
		this.animatingProgressBar = true;
		this.particleWidget.width = (int)((float)this.fillBar.width * this.initialPercentage);
		this.particleParent.SetActive(true);
		yield break;
	}

	// Token: 0x06005293 RID: 21139 RVA: 0x0017CB20 File Offset: 0x0017AD20
	private void ModifyMarkBar()
	{
		this.timePassed += Time.unscaledDeltaTime;
		float num = Mathf.Lerp(this.initialPercentage, this.endPercentage, this.timePassed / ((this.timeToIncreaseMarkBar <= 0f) ? 1f : this.timeToIncreaseMarkBar));
		if (this.timeToIncreaseMarkBar == 0f)
		{
			num = this.endPercentage;
		}
		if (num >= 1f)
		{
			num = 1f;
			this.reachedMax = true;
		}
		else if (num <= -1f)
		{
			num = -1f;
			this.reachedMax = true;
		}
		this.progressBarMark.value = num;
		this.particleWidget.width = (int)(num * (float)this.fillBar.width);
		if (this.reachedMax && this.barReachesMax != null)
		{
			this.timePassed = this.initialPercentage * this.timeToIncrease;
			this.animatingMarkBar = false;
			base.StartCoroutine(this.WaitAndAnimate());
			this.reachedMax = false;
			this.particleParent.SetActive(false);
		}
		else if (!this.reachedMax && this.timesToIncrease == 0 && num == this.endPercentage)
		{
			this.timePassed = this.initialPercentage * this.timeToIncrease;
			this.animatingMarkBar = false;
			base.StartCoroutine(this.WaitAndAnimate());
			this.particleParent.SetActive(false);
		}
	}

	// Token: 0x06005294 RID: 21140 RVA: 0x0017CC94 File Offset: 0x0017AE94
	private void ModifyBar()
	{
		this.timePassed += Time.unscaledDeltaTime;
		float num = Mathf.Lerp(this.initialPercentage, this.endPercentage, this.timePassed / this.timeToIncrease);
		if (num >= 1f)
		{
			num = 1f;
			this.reachedMax = true;
		}
		else if (num <= -1f)
		{
			num = -1f;
			this.reachedMax = true;
		}
		this.progressBar.value = num;
		this.particleWidget.width = (int)(num * (float)this.fillBar.width);
		if (this.reachedMax && this.barReachesMax != null)
		{
			this.barReachesMax();
		}
		else if (!this.reachedMax && this.timesToIncrease == 0 && num == this.endPercentage)
		{
			this.animating = false;
			this.particleParent.SetActive(false);
			if (this.FinishFullBar)
			{
				this.progressBar.value = 1f;
			}
			if (this.finishedAnimation != null)
			{
				this.finishedAnimation();
			}
		}
	}

	// Token: 0x06005295 RID: 21141 RVA: 0x0017CDBC File Offset: 0x0017AFBC
	private void Update()
	{
		if (!this.animating)
		{
			return;
		}
		if (this.animatingMarkBar)
		{
			this.ModifyMarkBar();
		}
		if (this.animatingProgressBar)
		{
			if (this.reachedMax)
			{
				if (this.timesToIncrease > 0)
				{
					this.reachedMax = false;
					this.timesToIncrease--;
					this.timePassed = 0f;
					this.initialPercentage = 0f;
					float value;
					if (this.timesToIncrease > 0)
					{
						this.endPercentage = 1f;
						value = 0f;
					}
					else if (this.FinishFullBar)
					{
						this.endPercentage = this.remainingPercentage;
						value = 1f;
					}
					else
					{
						this.endPercentage = this.remainingPercentage;
						value = this.endPercentage;
					}
					this.progressBarMark.value = value;
				}
			}
			else
			{
				this.ModifyBar();
			}
		}
	}

	// Token: 0x0400431A RID: 17178
	[HideInInspector]
	public bool FinishFullBar;

	// Token: 0x0400431B RID: 17179
	public UISprite backgroundBar;

	// Token: 0x0400431C RID: 17180
	public UISprite markBar;

	// Token: 0x0400431D RID: 17181
	public UISprite fillBar;

	// Token: 0x0400431E RID: 17182
	public bool vertical;

	// Token: 0x0400431F RID: 17183
	private bool animating;

	// Token: 0x04004320 RID: 17184
	private int timesToIncrease;

	// Token: 0x04004321 RID: 17185
	private float initialPercentage;

	// Token: 0x04004322 RID: 17186
	private float endPercentage;

	// Token: 0x04004323 RID: 17187
	private float remainingPercentage;

	// Token: 0x04004324 RID: 17188
	private Action finishedAnimation;

	// Token: 0x04004325 RID: 17189
	private Action barReachesMax;

	// Token: 0x04004326 RID: 17190
	private UIProgressBar progressBar;

	// Token: 0x04004327 RID: 17191
	private UIProgressBar progressBarMark;

	// Token: 0x04004328 RID: 17192
	public GameObject particleMover;

	// Token: 0x04004329 RID: 17193
	public GameObject particleParent;

	// Token: 0x0400432A RID: 17194
	private UIWidget particleWidget;

	// Token: 0x0400432B RID: 17195
	private GameObject particleEffect;

	// Token: 0x0400432C RID: 17196
	private bool animatingMarkBar;

	// Token: 0x0400432D RID: 17197
	private bool animatingProgressBar;

	// Token: 0x0400432E RID: 17198
	private bool reachedMax;

	// Token: 0x0400432F RID: 17199
	private float timeToIncrease = 1f;

	// Token: 0x04004330 RID: 17200
	private float timeToIncreaseMarkBar = 1f;

	// Token: 0x04004331 RID: 17201
	private float timePassed;
}
