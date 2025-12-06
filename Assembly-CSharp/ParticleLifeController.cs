using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AE9 RID: 2793
public class ParticleLifeController : MonoBehaviour
{
	// Token: 0x0600529C RID: 21148 RVA: 0x0017D0A0 File Offset: 0x0017B2A0
	public void Init(Vector3 basePos, Vector3 anEndPos, float aTimeReach, float aTimePrep, float aTimeMove)
	{
		this.endPos = anEndPos;
		this.timePreparation = aTimePrep;
		this.timeMove = aTimeMove;
		this.ed = new EventDelegate(delegate()
		{
			this.OnReachPos();
		});
		TweenPosition tweenPosition = TweenPosition.Begin(base.gameObject, aTimeReach, base.transform.localPosition + basePos);
		tweenPosition.AddOnFinished(this.ed);
	}

	// Token: 0x0600529D RID: 21149 RVA: 0x0017D108 File Offset: 0x0017B308
	private void OnReachPos()
	{
		TweenPosition component = base.gameObject.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.RemoveOnFinished(this.ed);
		}
		base.StartCoroutine(this.WaitAndMove());
	}

	// Token: 0x0600529E RID: 21150 RVA: 0x0017D148 File Offset: 0x0017B348
	private IEnumerator WaitAndMove()
	{
		yield return new WaitForSeconds(this.timePreparation);
		TweenPosition twp = TweenPosition.Begin(base.gameObject, this.timeMove, this.endPos);
		this.ed = new EventDelegate(delegate()
		{
			this.OnReachEnd();
		});
		twp.AddOnFinished(this.ed);
		yield break;
	}

	// Token: 0x0600529F RID: 21151 RVA: 0x0017D164 File Offset: 0x0017B364
	private void OnReachEnd()
	{
		base.StartCoroutine(this.WaitAndKill());
	}

	// Token: 0x060052A0 RID: 21152 RVA: 0x0017D174 File Offset: 0x0017B374
	private IEnumerator WaitAndKill()
	{
		yield return new WaitForSeconds(0.15f);
		NGUITools.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x060052A1 RID: 21153 RVA: 0x0017D190 File Offset: 0x0017B390
	public void InitDragonStadiumType(Vector3 basePos, Vector3 anEndPos, float aTimeReach, float aTimePrep, float aTimeMove, bool rotating)
	{
		this.endPos = anEndPos;
		this.timePreparation = aTimePrep;
		this.timeMove = aTimeMove;
		this.initPos = basePos;
		this.dragonStadiumType = true;
		this._rotating = rotating;
		this.timeMin = aTimePrep - 0.3f;
		this.timeMax = aTimePrep + 0.3f;
		this.moveMin = aTimeMove - 0.3f;
		this.moveMax = aTimeMove - 0.3f;
		this.SetStateAppear();
	}

	// Token: 0x060052A2 RID: 21154 RVA: 0x0017D208 File Offset: 0x0017B408
	private void InitRotation()
	{
		if (!this._rotating)
		{
			return;
		}
		base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, (float)UnityEngine.Random.Range(0, 360)));
		this._rotationFactor = UnityEngine.Random.Range(0.5f, 2f);
		this._rotationFactor *= (float)((UnityEngine.Random.value <= 0.5f) ? 1 : -1);
	}

	// Token: 0x060052A3 RID: 21155 RVA: 0x0017D288 File Offset: 0x0017B488
	private void SetStateAppear()
	{
		this.InitRotation();
		base.transform.position = base.transform.position + this.initPos;
		base.transform.localScale = Vector3.zero;
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one * UnityEngine.Random.Range(2f / this._scaleFactor * 0.8f, 2f / this._scaleFactor * 1.2f),
			"time",
			UnityEngine.Random.Range(this.timeMin, this.timeMax),
			"easetype",
			iTween.EaseType.easeInOutSine,
			"oncomplete",
			"SetMoving"
		}));
	}

	// Token: 0x060052A4 RID: 21156 RVA: 0x0017D368 File Offset: 0x0017B568
	private void SetMoving()
	{
		float num = UnityEngine.Random.Range(this.moveMin, this.moveMax);
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"islocal",
			false,
			"position",
			this.endPos,
			"time",
			num,
			"easetype",
			iTween.EaseType.easeInOutSine,
			"oncomplete",
			"Destroy"
		}));
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one * UnityEngine.Random.Range(0.8f, 1.2f),
			"time",
			num,
			"easetype",
			iTween.EaseType.easeInOutSine
		}));
	}

	// Token: 0x060052A5 RID: 21157 RVA: 0x0017D45C File Offset: 0x0017B65C
	private void Destroy()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060052A6 RID: 21158 RVA: 0x0017D46C File Offset: 0x0017B66C
	private void Update()
	{
		if (this.dragonStadiumType && this._rotating)
		{
			base.transform.Rotate(new Vector3(0f, 0f, Time.deltaTime * 270f * this._rotationFactor));
		}
	}

	// Token: 0x04004337 RID: 17207
	private const float kScaleMin = 0.8f;

	// Token: 0x04004338 RID: 17208
	private const float kScaleMax = 1.2f;

	// Token: 0x04004339 RID: 17209
	private const float kTimeMin = 0f;

	// Token: 0x0400433A RID: 17210
	private const float kTimeMax = 0.3f;

	// Token: 0x0400433B RID: 17211
	private const float kMoveMin = 0.6f;

	// Token: 0x0400433C RID: 17212
	private const float kMoveMax = 1.4f;

	// Token: 0x0400433D RID: 17213
	private const float kScaleFactor = 2f;

	// Token: 0x0400433E RID: 17214
	private float timePreparation = 0.3f;

	// Token: 0x0400433F RID: 17215
	private float timeMove = 0.3f;

	// Token: 0x04004340 RID: 17216
	private Vector3 initPos;

	// Token: 0x04004341 RID: 17217
	private Vector3 endPos;

	// Token: 0x04004342 RID: 17218
	private EventDelegate ed;

	// Token: 0x04004343 RID: 17219
	private bool dragonStadiumType;

	// Token: 0x04004344 RID: 17220
	private float timeMin;

	// Token: 0x04004345 RID: 17221
	private float timeMax;

	// Token: 0x04004346 RID: 17222
	private float moveMin;

	// Token: 0x04004347 RID: 17223
	private float moveMax;

	// Token: 0x04004348 RID: 17224
	private float _rotationFactor = 1f;

	// Token: 0x04004349 RID: 17225
	private float _scaleFactor = 1f;

	// Token: 0x0400434A RID: 17226
	private bool _rotating;
}
