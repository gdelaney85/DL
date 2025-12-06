using System;
using UnityEngine;

// Token: 0x02000A0C RID: 2572
[RequireComponent(typeof(Rigidbody))]
public class EffectDeathSpecialEarth : MonoBehaviour
{
	// Token: 0x06004C88 RID: 19592 RVA: 0x00157870 File Offset: 0x00155A70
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

	// Token: 0x06004C89 RID: 19593 RVA: 0x001578F0 File Offset: 0x00155AF0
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

	// Token: 0x04003BF4 RID: 15348
	private const float RotationSpeed = 1000f;

	// Token: 0x04003BF5 RID: 15349
	private Vector3 _initialPosition;

	// Token: 0x04003BF6 RID: 15350
	private float _duration;

	// Token: 0x04003BF7 RID: 15351
	private Vector3 _direction;

	// Token: 0x04003BF8 RID: 15352
	private float _deltaH;

	// Token: 0x04003BF9 RID: 15353
	private float _deltaV;

	// Token: 0x04003BFA RID: 15354
	private float _timeCounter;
}
