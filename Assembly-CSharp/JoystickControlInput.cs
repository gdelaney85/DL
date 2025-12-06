using System;
using UnityEngine;

// Token: 0x020004BB RID: 1211
public class JoystickControlInput
{
	// Token: 0x060027C3 RID: 10179 RVA: 0x000BC108 File Offset: 0x000BA308
	public JoystickControlInput(string axisXName, string axisYName)
	{
		this._axisXName = axisXName;
		this._axisYName = axisYName;
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x000BC120 File Offset: 0x000BA320
	private float GetAxisX()
	{
		if (CFInput.GetAxis(this._axisXName) != 0f)
		{
			return CFInput.GetAxis(this._axisXName);
		}
		return cInput.GetAxis(this._axisXName);
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x000BC15C File Offset: 0x000BA35C
	private float GetAxisY()
	{
		if (CFInput.GetAxis(this._axisYName) != 0f)
		{
			return CFInput.GetAxis(this._axisYName);
		}
		return cInput.GetAxis(this._axisYName);
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x000BC198 File Offset: 0x000BA398
	public bool Pressed()
	{
		return this.GetAxisX() != 0f || this.GetAxisY() != 0f;
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x000BC1C0 File Offset: 0x000BA3C0
	public Vector2 GetVec()
	{
		return new Vector2(this.GetAxisX(), this.GetAxisY());
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x000BC1D4 File Offset: 0x000BA3D4
	public float GetAngle()
	{
		float num = Vector2.Angle(Vector2.up, this.GetVec());
		if (Vector3.Cross(Vector2.up, this.GetVec()).z > 0f)
		{
			num = 360f - num;
		}
		return num;
	}

	// Token: 0x04001C78 RID: 7288
	private string _axisXName;

	// Token: 0x04001C79 RID: 7289
	private string _axisYName;
}
