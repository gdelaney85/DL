using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000BBC RID: 3004
public class TutorialArrowBehavior : MonoBehaviour
{
	// Token: 0x06005A47 RID: 23111 RVA: 0x0019B0C4 File Offset: 0x001992C4
	private void Start()
	{
		if (ScreenResolution.Instance.IsMobile)
		{
			base.transform.localScale = Vector3.one * 2f;
		}
		if (this.pointJumpButton)
		{
			if (ScreenResolution.Instance.IsMobile)
			{
				base.transform.localPosition = new Vector3(650f, -432f, 0f);
			}
			else if (ScreenResolution.Instance.IsTabletMini)
			{
				base.transform.localPosition = new Vector3(738f, -545f, 0f);
			}
			else
			{
				base.transform.localPosition = new Vector3(738f, -542f, 0f);
			}
		}
		this._initialPosition = base.transform.position;
		switch (this.Animation)
		{
		case TutorialArrowBehavior.AnimType.Scale:
			base.StartCoroutine(this.StartAnimationScale());
			break;
		case TutorialArrowBehavior.AnimType.MoveLeft:
			base.StartCoroutine(this.StartAnimationMoveLeft());
			break;
		case TutorialArrowBehavior.AnimType.MoveRight:
			if (this.DoubleAnim)
			{
				base.StartCoroutine(this.StartAnimationMoveRightDouble());
			}
			else
			{
				base.StartCoroutine(this.StartAnimationMoveRight());
			}
			break;
		}
	}

	// Token: 0x06005A48 RID: 23112 RVA: 0x0019B214 File Offset: 0x00199414
	private IEnumerator StartAnimationScale()
	{
		yield return new WaitForSeconds(this.Interval);
		iTween.ScaleBy(base.gameObject, Vector3.one * 1.5f, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.ScaleTo(base.gameObject, Vector3.one, this.AnimDuration / 2f);
		base.StartCoroutine(this.StartAnimationScale());
		yield break;
	}

	// Token: 0x06005A49 RID: 23113 RVA: 0x0019B230 File Offset: 0x00199430
	private IEnumerator StartAnimationMoveLeft()
	{
		yield return new WaitForSeconds(this.Interval);
		iTween.MoveBy(base.gameObject, base.transform.right * 0.2f, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, this._initialPosition, this.AnimDuration / 2f);
		base.StartCoroutine(this.StartAnimationMoveLeft());
		yield break;
	}

	// Token: 0x06005A4A RID: 23114 RVA: 0x0019B24C File Offset: 0x0019944C
	private IEnumerator StartAnimationMoveRight()
	{
		yield return new WaitForSeconds(this.Interval);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, this._initialPosition, this.AnimDuration / 2f);
		base.StartCoroutine(this.StartAnimationMoveRight());
		yield break;
	}

	// Token: 0x06005A4B RID: 23115 RVA: 0x0019B268 File Offset: 0x00199468
	private IEnumerator StartAnimationMoveRightDouble()
	{
		yield return new WaitForSeconds(this.Interval);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, this._initialPosition, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, this.AnimDuration / 2f);
		yield return new WaitForSeconds(this.AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, this._initialPosition, this.AnimDuration / 2f);
		base.StartCoroutine(this.StartAnimationMoveRightDouble());
		yield break;
	}

	// Token: 0x04004B32 RID: 19250
	public float Interval = 0.5f;

	// Token: 0x04004B33 RID: 19251
	public float AnimDuration = 0.2f;

	// Token: 0x04004B34 RID: 19252
	public bool pointJumpButton;

	// Token: 0x04004B35 RID: 19253
	public bool DoubleAnim;

	// Token: 0x04004B36 RID: 19254
	private Vector3 _initialPosition;

	// Token: 0x04004B37 RID: 19255
	public TutorialArrowBehavior.AnimType Animation;

	// Token: 0x02000BBD RID: 3005
	public enum AnimType
	{
		// Token: 0x04004B39 RID: 19257
		Scale,
		// Token: 0x04004B3A RID: 19258
		MoveLeft,
		// Token: 0x04004B3B RID: 19259
		MoveRight
	}
}
