using System;
using UnityEngine;

// Token: 0x02000A94 RID: 2708
public class HeartLivesTime : MonoBehaviour
{
	// Token: 0x06005007 RID: 20487 RVA: 0x0016CA04 File Offset: 0x0016AC04
	private void Start()
	{
		this.TimeLeftForNextLife.SetText(PrototypeHelper.FormatTimeMinSec(UserState.Instance.GetNextLifeTimeLeft()), false);
		this.FillHeart();
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x0016CA28 File Offset: 0x0016AC28
	private void Update()
	{
		if (NodemapScenesController.Instance != null && !NodemapScenesController.Instance.commonElementsObj.updateGui)
		{
			return;
		}
		if (UserState.Instance.Lives < UserState.Instance.MaxLivesToRegenerate)
		{
			this.TimeLeftForNextLife.SetText(PrototypeHelper.FormatTimeMinSec(UserState.Instance.GetNextLifeTimeLeft()), false);
		}
		else
		{
			this.TimeLeftForNextLife.SetKey("MaxLives", false);
		}
		this.ActualLifes.SetText("x" + UserState.Instance.Lives, false);
		this.FillHeart();
	}

	// Token: 0x06005009 RID: 20489 RVA: 0x0016CAD0 File Offset: 0x0016ACD0
	private void FillHeart()
	{
		this.SpriteHeart.fillAmount = ((!UserState.Instance.HasNoLives) ? 1f : 0f);
	}

	// Token: 0x0600500A RID: 20490 RVA: 0x0016CAFC File Offset: 0x0016ACFC
	public GameObject GetHeartsForFade()
	{
		this.HeartPlus.gameObject.SetActive(true);
		return this.HeartPlus.gameObject;
	}

	// Token: 0x0600500B RID: 20491 RVA: 0x0016CB1C File Offset: 0x0016AD1C
	public void ReleaseHeartsForFade()
	{
		this.HeartPlus.gameObject.SetActive(false);
	}

	// Token: 0x04003FC6 RID: 16326
	public UILabel ActualLifes;

	// Token: 0x04003FC7 RID: 16327
	public UILabel TimeLeftForNextLife;

	// Token: 0x04003FC8 RID: 16328
	public UIWidget HeartPlus;

	// Token: 0x04003FC9 RID: 16329
	public UISprite SpriteHeart;
}
