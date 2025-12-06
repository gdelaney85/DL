using System;
using UnityEngine;

// Token: 0x02000900 RID: 2304
public class RotateAroundCinematic : MonoBehaviour
{
	// Token: 0x060040E3 RID: 16611 RVA: 0x0011AC64 File Offset: 0x00118E64
	private void Start()
	{
		this._destDistanceToPivot = Vector3.Distance(PrototypeHelper.HorizontalComponents(this.Destination.position), PrototypeHelper.HorizontalComponents(this.Pivot.position));
		this._existCameraScroll = (Camera.main.GetComponent<CameraRailAutomatic>() != null);
	}

	// Token: 0x060040E4 RID: 16612 RVA: 0x0011ACB4 File Offset: 0x00118EB4
	private bool CanRotateAround()
	{
		return !IGameController.IGCInstance.Is2DLevel && !this._existCameraScroll;
	}

	// Token: 0x060040E5 RID: 16613 RVA: 0x0011ACD4 File Offset: 0x00118ED4
	private void FixedUpdate()
	{
		if (this.Destination == null || this.Pivot == null || this.Orientation == null)
		{
			return;
		}
		Vector3 vector = base.transform.position;
		if ((GameController.instance && this.CanRotateAround()) || NetworkGameController.instance)
		{
			Vector3 vector2 = this.Destination.position - this.Pivot.position;
			vector2.y = 0f;
			Vector3 vector3 = base.transform.position - this.Pivot.position;
			vector3.y = 0f;
			float num = Vector3.Angle(vector2, vector3);
			if (num > 1f)
			{
				float num2 = (Vector3.Cross(vector3, vector2).y <= 0f) ? -1f : 1f;
				float num3 = 1f;
				if (num < 30f)
				{
					num3 = num / 30f;
				}
				vector = this.RotatePointAround(base.transform.position, this.Pivot.position, Vector3.up, Mathf.Min(num, this.Elasticity * 30f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
			}
		}
		Vector3 a = PrototypeHelper.HorizontalComponents(this.Pivot.position) - PrototypeHelper.HorizontalComponents(vector);
		if (a.magnitude > this._destDistanceToPivot)
		{
			vector += a * this.HorizontalDeltaIncrement;
		}
		float y = vector.y;
		float y2 = this.Destination.position.y;
		vector.y = Mathf.Lerp(y, y2, this.Elasticity * Time.fixedDeltaTime * 2f);
		base.transform.position = vector;
		if ((GameController.instance && this.CanRotateAround()) || NetworkGameController.instance)
		{
			base.transform.LookAt(this.Pivot.position + Vector3.up * 1.5f);
		}
		else
		{
			Vector3 normalized = (this.Pivot.position + Vector3.up * 1.5f - base.transform.position).normalized;
			Quaternion b = Quaternion.LookRotation(normalized);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.fixedDeltaTime * 1.5f);
		}
	}

	// Token: 0x060040E6 RID: 16614 RVA: 0x0011AF8C File Offset: 0x0011918C
	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = rotation * vector;
		return center + vector;
	}

	// Token: 0x040033C9 RID: 13257
	public float Elasticity = 0.3f;

	// Token: 0x040033CA RID: 13258
	public Transform Pivot;

	// Token: 0x040033CB RID: 13259
	public Transform Orientation;

	// Token: 0x040033CC RID: 13260
	public Transform Destination;

	// Token: 0x040033CD RID: 13261
	public float HorizontalDeltaIncrement = 0.005f;

	// Token: 0x040033CE RID: 13262
	private float _destDistanceToPivot;

	// Token: 0x040033CF RID: 13263
	private bool _existCameraScroll;
}
