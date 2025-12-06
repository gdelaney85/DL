using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A40 RID: 2624
public class TutorialEnemyArrow : MonoBehaviour
{
	// Token: 0x06004D85 RID: 19845 RVA: 0x0015C524 File Offset: 0x0015A724
	private void Awake()
	{
		TutorialEnemyArrow.Instance = this;
	}

	// Token: 0x06004D86 RID: 19846 RVA: 0x0015C52C File Offset: 0x0015A72C
	private void Start()
	{
		this._baseScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x06004D87 RID: 19847 RVA: 0x0015C55C File Offset: 0x0015A75C
	public void Highlight()
	{
		base.transform.localScale = this._baseScale;
		base.StartCoroutine(this.HighlightRoutine(0.5f));
	}

	// Token: 0x06004D88 RID: 19848 RVA: 0x0015C58C File Offset: 0x0015A78C
	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++this._highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == this._highlightingIndex)
		{
			iTween.Stop(base.gameObject);
			iTween.MoveBy(base.gameObject, iTween.Hash(new object[]
			{
				"amount",
				Vector3.forward,
				"time",
				0.3f,
				"easetype",
				"easeOutQuad"
			}));
			iTween.MoveBy(base.gameObject, iTween.Hash(new object[]
			{
				"amount",
				-Vector3.forward,
				"time",
				0.3f,
				"delay",
				0.3f,
				"easetype",
				"easeInQuad"
			}));
			base.StartCoroutine(this.HighlightRoutine(0.65f));
		}
		yield break;
	}

	// Token: 0x04003CCD RID: 15565
	public static TutorialEnemyArrow Instance;

	// Token: 0x04003CCE RID: 15566
	private Vector3 _baseScale;

	// Token: 0x04003CCF RID: 15567
	private int _highlightingIndex;
}
