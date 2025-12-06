using System;
using UnityEngine;

// Token: 0x02000CB6 RID: 3254
public class ChestDestroy : MonoBehaviour
{
	// Token: 0x06006051 RID: 24657 RVA: 0x001BF2BC File Offset: 0x001BD4BC
	private void Start()
	{
		this._originalPosition = base.transform.position;
		iTween.RotateBy(base.gameObject, iTween.Hash(new object[]
		{
			"y",
			30f,
			"time",
			this.destroyTime,
			"easetype",
			"easeInOutCubic"
		}));
	}

	// Token: 0x06006052 RID: 24658 RVA: 0x001BF32C File Offset: 0x001BD52C
	private void Update()
	{
		if (this._canAnimate)
		{
			this._timeCount += Time.deltaTime;
			float t = this._timeCount / this.destroyTime;
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.zero, t);
		}
		if (this._canAnimate && base.transform.localScale.x <= 0.3f)
		{
			this._canAnimate = false;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this._originalPosition, Quaternion.LookRotation(Vector3.up), -1);
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x040051CB RID: 20939
	public float destroyTime = 1f;

	// Token: 0x040051CC RID: 20940
	private bool _canAnimate = true;

	// Token: 0x040051CD RID: 20941
	private Vector3 _originalPosition;

	// Token: 0x040051CE RID: 20942
	private float _timeCount;
}
