using System;
using UnityEngine;

// Token: 0x020002BA RID: 698
[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	// Token: 0x060015F6 RID: 5622 RVA: 0x00052794 File Offset: 0x00050994
	private void OnDragStart()
	{
		if (this.target != null)
		{
			Vector3[] worldCorners = this.target.worldCorners;
			this.mPlane = new Plane(worldCorners[0], worldCorners[1], worldCorners[3]);
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				this.mRayPos = currentRay.GetPoint(distance);
				this.mLocalPos = this.target.cachedTransform.localPosition;
				this.mWidth = this.target.width;
				this.mHeight = this.target.height;
				this.mDragging = true;
			}
		}
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00052854 File Offset: 0x00050A54
	private void OnDrag(Vector2 delta)
	{
		if (this.mDragging && this.target != null)
		{
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				Transform cachedTransform = this.target.cachedTransform;
				cachedTransform.localPosition = this.mLocalPos;
				this.target.width = this.mWidth;
				this.target.height = this.mHeight;
				Vector3 b = currentRay.GetPoint(distance) - this.mRayPos;
				cachedTransform.position += b;
				Vector3 vector = Quaternion.Inverse(cachedTransform.localRotation) * (cachedTransform.localPosition - this.mLocalPos);
				cachedTransform.localPosition = this.mLocalPos;
				NGUIMath.ResizeWidget(this.target, this.pivot, vector.x, vector.y, this.minWidth, this.minHeight, this.maxWidth, this.maxHeight);
				if (this.updateAnchors)
				{
					this.target.BroadcastMessage("UpdateAnchors");
				}
			}
		}
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x00052978 File Offset: 0x00050B78
	private void OnDragEnd()
	{
		this.mDragging = false;
	}

	// Token: 0x04000FC4 RID: 4036
	public UIWidget target;

	// Token: 0x04000FC5 RID: 4037
	public UIWidget.Pivot pivot = UIWidget.Pivot.BottomRight;

	// Token: 0x04000FC6 RID: 4038
	public int minWidth = 100;

	// Token: 0x04000FC7 RID: 4039
	public int minHeight = 100;

	// Token: 0x04000FC8 RID: 4040
	public int maxWidth = 100000;

	// Token: 0x04000FC9 RID: 4041
	public int maxHeight = 100000;

	// Token: 0x04000FCA RID: 4042
	public bool updateAnchors;

	// Token: 0x04000FCB RID: 4043
	private Plane mPlane;

	// Token: 0x04000FCC RID: 4044
	private Vector3 mRayPos;

	// Token: 0x04000FCD RID: 4045
	private Vector3 mLocalPos;

	// Token: 0x04000FCE RID: 4046
	private int mWidth;

	// Token: 0x04000FCF RID: 4047
	private int mHeight;

	// Token: 0x04000FD0 RID: 4048
	private bool mDragging;
}
