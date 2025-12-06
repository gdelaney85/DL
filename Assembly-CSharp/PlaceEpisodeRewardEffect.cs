using System;
using UnityEngine;

// Token: 0x02000A36 RID: 2614
public class PlaceEpisodeRewardEffect : MonoBehaviour
{
	// Token: 0x06004D4D RID: 19789 RVA: 0x0015B6D0 File Offset: 0x001598D0
	public void Init(Transform dest, float time, int rolls)
	{
		this._dest = dest;
		this._effectTime = time;
		this._finalRotation = dest.rotation.eulerAngles + (float)rolls * Vector3.up * 360f;
	}

	// Token: 0x06004D4E RID: 19790 RVA: 0x0015B71C File Offset: 0x0015991C
	private void Start()
	{
		this._initialPos = base.transform.position;
		this._initialRotation = base.transform.rotation.eulerAngles;
		this._initialScale = base.transform.localScale;
	}

	// Token: 0x06004D4F RID: 19791 RVA: 0x0015B764 File Offset: 0x00159964
	private void Update()
	{
		if (!this._finished)
		{
			this._time += Time.deltaTime;
			float t = Mathf.Pow(this._time / this._effectTime, 0.4f);
			base.transform.position = Vector3.Lerp(this._initialPos, this._dest.position, t);
			base.transform.rotation = Quaternion.Euler(Vector3.Lerp(this._initialRotation, this._finalRotation, t));
			base.transform.localScale = Vector3.Lerp(this._initialScale, this._dest.localScale, t);
			if (this._time >= this._effectTime)
			{
				this.OnFinishAction();
				this._finished = true;
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x04003C90 RID: 15504
	public Action OnFinishAction;

	// Token: 0x04003C91 RID: 15505
	private bool _finished;

	// Token: 0x04003C92 RID: 15506
	private Vector3 _initialPos;

	// Token: 0x04003C93 RID: 15507
	private Vector3 _initialRotation;

	// Token: 0x04003C94 RID: 15508
	private Vector3 _initialScale;

	// Token: 0x04003C95 RID: 15509
	private Transform _dest;

	// Token: 0x04003C96 RID: 15510
	private float _effectTime;

	// Token: 0x04003C97 RID: 15511
	private Vector3 _finalRotation;

	// Token: 0x04003C98 RID: 15512
	private float _time;
}
