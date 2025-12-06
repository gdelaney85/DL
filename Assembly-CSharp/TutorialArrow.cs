using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A3F RID: 2623
public class TutorialArrow : MonoBehaviour
{
	// Token: 0x06004D7F RID: 19839 RVA: 0x0015C48C File Offset: 0x0015A68C
	private void Awake()
	{
		TutorialArrow.Instance = this;
	}

	// Token: 0x06004D80 RID: 19840 RVA: 0x0015C494 File Offset: 0x0015A694
	private void Start()
	{
		if (this.movingGameObject == null)
		{
			this.movingGameObject = base.gameObject;
		}
	}

	// Token: 0x06004D81 RID: 19841 RVA: 0x0015C4B4 File Offset: 0x0015A6B4
	private void LateUpdate()
	{
		base.transform.LookAt(Camera.main.transform, Vector3.up);
	}

	// Token: 0x06004D82 RID: 19842 RVA: 0x0015C4DC File Offset: 0x0015A6DC
	public void Highlight()
	{
		base.StartCoroutine(this.HighlightRoutine(0.5f));
	}

	// Token: 0x06004D83 RID: 19843 RVA: 0x0015C4F0 File Offset: 0x0015A6F0
	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++this._highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == this._highlightingIndex)
		{
			iTween.Stop(this.movingGameObject);
			iTween.MoveBy(this.movingGameObject, iTween.Hash(new object[]
			{
				"amount",
				Vector3.forward,
				"time",
				0.3f,
				"easetype",
				"easeOutQuad"
			}));
			iTween.MoveBy(this.movingGameObject, iTween.Hash(new object[]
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

	// Token: 0x04003CCA RID: 15562
	public GameObject movingGameObject;

	// Token: 0x04003CCB RID: 15563
	public static TutorialArrow Instance;

	// Token: 0x04003CCC RID: 15564
	private int _highlightingIndex;
}
