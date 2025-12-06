using System;
using UnityEngine;

// Token: 0x02000DC9 RID: 3529
public class BezierCurve
{
	// Token: 0x06006BE3 RID: 27619 RVA: 0x001FAF08 File Offset: 0x001F9108
	public BezierCurve(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
	{
		this._precacheDistanceDivisions = 100;
		this.Set(v0, v1, v2, v3);
	}

	// Token: 0x06006BE4 RID: 27620 RVA: 0x001FAF24 File Offset: 0x001F9124
	public void Set(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
	{
		this._v0 = v0;
		this._v1 = v1;
		this._v2 = v2;
		this._v3 = v3;
		this.PrecacheDistance();
	}

	// Token: 0x17000C32 RID: 3122
	// (get) Token: 0x06006BE5 RID: 27621 RVA: 0x001FAF4C File Offset: 0x001F914C
	public float distance
	{
		get
		{
			return this._precacheDistance[this._precacheDistanceDivisions - 1];
		}
	}

	// Token: 0x06006BE6 RID: 27622 RVA: 0x001FAF60 File Offset: 0x001F9160
	public Vector3 Eval(float t)
	{
		float num = Mathf.Pow(1f - t, 3f);
		float num2 = Mathf.Pow(1f - t, 2f);
		float num3 = Mathf.Pow(t, 2f);
		float num4 = Mathf.Pow(t, 3f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		Vector3 result = new Vector3(num * this._v0.x + 3f * num2 * t * this._v1.x + 3f * (1f - t) * num3 * this._v2.x + num4 * this._v3.x, num * this._v0.y + 3f * num2 * t * this._v1.y + 3f * (1f - t) * num3 * this._v2.y + num4 * this._v3.y, num * this._v0.z + 3f * num2 * t * this._v1.z + 3f * (1f - t) * num3 * this._v2.z + num4 * this._v3.z);
		return result;
	}

	// Token: 0x06006BE7 RID: 27623 RVA: 0x001FB0C8 File Offset: 0x001F92C8
	public Vector3 EvalDerivative(float t)
	{
		float num = Mathf.Pow(1f - t, 2f);
		float num2 = Mathf.Pow(t, 2f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		Vector3 result = new Vector3(3f * num * (this._v1.x - this._v0.x) + 6f * (1f - t) * t * (this._v2.x - this._v1.x) + 3f * num2 * (this._v3.x - this._v2.x), 3f * num * (this._v1.y - this._v0.y) + 6f * (1f - t) * t * (this._v2.y - this._v1.y) + 3f * num2 * (this._v3.y - this._v2.y), 3f * num * (this._v1.z - this._v0.z) + 6f * (1f - t) * t * (this._v2.z - this._v1.z) + 3f * num2 * (this._v3.z - this._v2.z));
		return result;
	}

	// Token: 0x06006BE8 RID: 27624 RVA: 0x001FB25C File Offset: 0x001F945C
	public Vector4 GetAtDistance(float distance)
	{
		float a = 0f;
		float num = 2f;
		Vector3 vector = Vector3.zero;
		if (distance >= 0f)
		{
			for (int i = 0; i < this._precacheDistance.Length; i++)
			{
				float num2 = this._precacheDistance[i];
				if (num2 >= distance)
				{
					float t = Mathf.InverseLerp(a, num2, distance);
					num = Mathf.Lerp((float)i / (float)this._precacheDistance.Length, ((float)i + 1f) / (float)this._precacheDistance.Length, t);
					break;
				}
			}
		}
		if (num <= 1f)
		{
			vector = this.Eval(num);
		}
		Vector4 result = new Vector4(vector.x, vector.y, vector.z, num);
		return result;
	}

	// Token: 0x06006BE9 RID: 27625 RVA: 0x001FB324 File Offset: 0x001F9524
	protected void PrecacheDistance()
	{
		Vector3 a = Vector3.zero;
		this._precacheDistance = new float[this._precacheDistanceDivisions];
		float num = 1f / (float)this._precacheDistanceDivisions;
		float num2 = num;
		for (int i = 0; i < this._precacheDistanceDivisions; i++)
		{
			Vector3 vector = this.Eval(num2);
			this._precacheDistance[i] = Vector3.Distance(a, vector);
			if (i != 0)
			{
				this._precacheDistance[i] += this._precacheDistance[i - 1];
			}
			num2 += num;
			a = vector;
		}
	}

	// Token: 0x04005ADF RID: 23263
	[SerializeField]
	protected Vector3 _v0;

	// Token: 0x04005AE0 RID: 23264
	[SerializeField]
	protected Vector3 _v1;

	// Token: 0x04005AE1 RID: 23265
	[SerializeField]
	protected Vector3 _v2;

	// Token: 0x04005AE2 RID: 23266
	[SerializeField]
	protected Vector3 _v3;

	// Token: 0x04005AE3 RID: 23267
	[SerializeField]
	protected int _precacheDistanceDivisions;

	// Token: 0x04005AE4 RID: 23268
	[SerializeField]
	protected float[] _precacheDistance;
}
