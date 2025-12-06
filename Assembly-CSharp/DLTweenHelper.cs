using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000B9C RID: 2972
public static class DLTweenHelper
{
	// Token: 0x06005965 RID: 22885 RVA: 0x00196C1C File Offset: 0x00194E1C
	public static IEnumerator ChangeAlphaFromTo(UIWidget uiWidget, float duration, float alphaFrom, float alphaTo, Action onComplete = null)
	{
		uiWidget.alpha = alphaFrom;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.alpha = Mathf.Lerp(alphaFrom, alphaTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	// Token: 0x06005966 RID: 22886 RVA: 0x00196C78 File Offset: 0x00194E78
	public static IEnumerator ChangeColorTo(UIWidget uiWidget, float duration, Color colorTo, Action onComplete = null)
	{
		Color colorFrom = uiWidget.color;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	// Token: 0x06005967 RID: 22887 RVA: 0x00196CC4 File Offset: 0x00194EC4
	public static IEnumerator ChangeColorFromTo(UIWidget uiWidget, float duration, Color colorFrom, Color colorTo, Action onComplete = null)
	{
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	// Token: 0x06005968 RID: 22888 RVA: 0x00196D20 File Offset: 0x00194F20
	public static IEnumerator ChangeScaleTo(UIWidget uiWidget, float duration, Vector3 scaleTo, Action onComplete = null)
	{
		Vector3 scaleFrom = uiWidget.transform.localScale;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	// Token: 0x06005969 RID: 22889 RVA: 0x00196D6C File Offset: 0x00194F6C
	public static IEnumerator ChangeScaleFromTo(UIWidget uiWidget, float scaleTime, Vector3 scaleFrom, Vector3 scaleTo, Action onComplete = null)
	{
		float fTimer = 0f;
		float midTime = scaleTime * 0.5f;
		bool canScale = true;
		while (canScale)
		{
			fTimer += Time.deltaTime;
			if (fTimer < midTime)
			{
				uiWidget.transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, fTimer / scaleTime);
			}
			else if (fTimer > midTime && fTimer < scaleTime)
			{
				uiWidget.transform.localScale = Vector3.Lerp(scaleTo, scaleFrom, fTimer / scaleTime);
			}
			else if (fTimer > scaleTime)
			{
				fTimer = 0f;
				canScale = false;
			}
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}
}
