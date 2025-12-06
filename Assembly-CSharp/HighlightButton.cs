using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A2F RID: 2607
public class HighlightButton : MonoBehaviour
{
	// Token: 0x06004D2C RID: 19756 RVA: 0x0015AF9C File Offset: 0x0015919C
	private void Start()
	{
		this._baseScale = base.transform.localScale;
	}

	// Token: 0x06004D2D RID: 19757 RVA: 0x0015AFB0 File Offset: 0x001591B0
	public void HighLight()
	{
		base.transform.localScale = this._baseScale;
		this._highlighting = true;
		base.StartCoroutine(this.HighlightRoutine(0.5f));
	}

	// Token: 0x06004D2E RID: 19758 RVA: 0x0015AFE8 File Offset: 0x001591E8
	public void HightLightGlide()
	{
		base.transform.localScale = this._baseScale;
		this._highlighting = true;
		base.StartCoroutine(this.HighlightRoutineGlide(0.5f));
	}

	// Token: 0x06004D2F RID: 19759 RVA: 0x0015B020 File Offset: 0x00159220
	public void StopHighLight()
	{
		base.transform.localScale = this._baseScale;
		this._highlighting = false;
	}

	// Token: 0x06004D30 RID: 19760 RVA: 0x0015B03C File Offset: 0x0015923C
	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++this._highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == this._highlightingIndex && this._highlighting)
		{
			iTween.Stop(base.gameObject);
			iTween.ScaleBy(base.gameObject, iTween.Hash(new object[]
			{
				"name",
				"FakeJoystickUp",
				"amount",
				Vector3.one * 1.5f,
				"time",
				0.3f
			}));
			iTween.ScaleBy(base.gameObject, iTween.Hash(new object[]
			{
				"name",
				"FakeJoystickDown",
				"amount",
				Vector3.one * 0.6666667f,
				"time",
				0.3f,
				"delay",
				0.3f
			}));
			base.StartCoroutine(this.HighlightRoutine(0.8f));
		}
		yield break;
	}

	// Token: 0x06004D31 RID: 19761 RVA: 0x0015B068 File Offset: 0x00159268
	private IEnumerator HighlightRoutineGlide(float delay)
	{
		yield return new WaitForSeconds(delay);
		iTween.Stop(base.gameObject);
		iTween.ScaleBy(base.gameObject, iTween.Hash(new object[]
		{
			"name",
			"FakeJoystickUp",
			"amount",
			Vector3.one * 1.5f,
			"time",
			0.3f,
			"oncomplete",
			"RestoreScale",
			"oncompletetarget",
			base.gameObject
		}));
		yield break;
	}

	// Token: 0x06004D32 RID: 19762 RVA: 0x0015B094 File Offset: 0x00159294
	private void RestoreScale()
	{
		iTween.Stop(base.gameObject);
		iTween.ScaleBy(base.gameObject, iTween.Hash(new object[]
		{
			"name",
			"FakeJoystickDown",
			"amount",
			Vector3.one * 0.6666667f,
			"time",
			0.3f,
			"delay",
			2f,
			"oncomplete",
			"Scale",
			"oncompletetarget",
			base.gameObject,
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x06004D33 RID: 19763 RVA: 0x0015B154 File Offset: 0x00159354
	private void Scale()
	{
		iTween.Stop(base.gameObject);
		if (this._highlighting)
		{
			iTween.ScaleBy(base.gameObject, iTween.Hash(new object[]
			{
				"name",
				"FakeJoystickUp",
				"amount",
				Vector3.one * 1.5f,
				"time",
				0.3f,
				"delay",
				1f,
				"oncomplete",
				"RestoreScale",
				"oncompletetarget",
				base.gameObject,
				"ignoretimescale",
				true
			}));
		}
		else
		{
			base.transform.localScale = this._baseScale;
		}
	}

	// Token: 0x04003C87 RID: 15495
	private bool _highlighting;

	// Token: 0x04003C88 RID: 15496
	private Vector3 _baseScale;

	// Token: 0x04003C89 RID: 15497
	private int _highlightingIndex;
}
