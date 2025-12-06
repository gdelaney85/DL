using System;
using UnityEngine;

// Token: 0x02000A0D RID: 2573
[RequireComponent(typeof(Rigidbody))]
public class EffectDeathSpecialPharaoh : MonoBehaviour
{
	// Token: 0x06004C8B RID: 19595 RVA: 0x001579C8 File Offset: 0x00155BC8
	public void SetEffectParams(float duration, Vector3 from, float deltaHorizontal, float deltaVertical)
	{
		this._initialPosition = base.transform.position;
		this._duration = duration;
		this._direction = base.transform.position - from;
		this._direction.y = 0f;
		this._direction.Normalize();
		this._deltaH = deltaHorizontal;
		this._deltaV = deltaVertical;
		this._timeCounter = 0f;
		base.GetComponent<Rigidbody>().freezeRotation = false;
	}

	// Token: 0x06004C8C RID: 19596 RVA: 0x00157A48 File Offset: 0x00155C48
	private void FixedUpdate()
	{
		this._timeCounter += Time.fixedDeltaTime;
		Vector3 vector = this._initialPosition;
		vector.y += Mathf.Lerp(0f, this._deltaV, Mathf.Sqrt(this._timeCounter / this._duration));
		vector += Vector3.Lerp(Vector3.zero, this._direction * this._deltaH, Mathf.Sqrt(this._timeCounter / this._duration));
		base.GetComponent<Rigidbody>().MovePosition(vector);
		Quaternion rhs = Quaternion.Euler(1000f * Time.fixedDeltaTime, 0f, 0f);
		base.GetComponent<Rigidbody>().MoveRotation(base.GetComponent<Rigidbody>().rotation * rhs);
	}

	// Token: 0x04003BFB RID: 15355
	private const float RotationSpeed = 1000f;

	// Token: 0x04003BFC RID: 15356
	private Vector3 _initialPosition;

	// Token: 0x04003BFD RID: 15357
	private float _duration;

	// Token: 0x04003BFE RID: 15358
	private Vector3 _direction;

	// Token: 0x04003BFF RID: 15359
	private float _deltaH;

	// Token: 0x04003C00 RID: 15360
	private float _deltaV;

	// Token: 0x04003C01 RID: 15361
	private float _timeCounter;
}
