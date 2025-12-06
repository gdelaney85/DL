using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000739 RID: 1849
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Rotates a GameObject based on mouse movement. Minimum and Maximum values can be used to constrain the rotation.")]
	public class MouseLook2 : ComponentAction<Rigidbody>
	{
		// Token: 0x060038BB RID: 14523 RVA: 0x000F3908 File Offset: 0x000F1B08
		public override void Reset()
		{
			this.gameObject = null;
			this.axes = MouseLook2.RotationAxes.MouseXAndY;
			this.sensitivityX = 15f;
			this.sensitivityY = 15f;
			this.minimumX = -360f;
			this.maximumX = 360f;
			this.minimumY = -60f;
			this.maximumY = 60f;
			this.everyFrame = true;
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000F398C File Offset: 0x000F1B8C
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			if (!base.UpdateCache(ownerDefaultTarget) && base.rigidbody)
			{
				base.rigidbody.freezeRotation = true;
			}
			this.DoMouseLook();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000F3A00 File Offset: 0x000F1C00
		public override void OnUpdate()
		{
			this.DoMouseLook();
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000F3A08 File Offset: 0x000F1C08
		private void DoMouseLook()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Transform transform = ownerDefaultTarget.transform;
			switch (this.axes)
			{
			case MouseLook2.RotationAxes.MouseXAndY:
				transform.localEulerAngles = new Vector3(this.GetYRotation(), this.GetXRotation(), 0f);
				break;
			case MouseLook2.RotationAxes.MouseX:
				transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, this.GetXRotation(), 0f);
				break;
			case MouseLook2.RotationAxes.MouseY:
				transform.localEulerAngles = new Vector3(-this.GetYRotation(), transform.localEulerAngles.y, 0f);
				break;
			}
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000F3AD0 File Offset: 0x000F1CD0
		private float GetXRotation()
		{
			this.rotationX += Input.GetAxis("Mouse X") * this.sensitivityX.Value;
			this.rotationX = MouseLook2.ClampAngle(this.rotationX, this.minimumX, this.maximumX);
			return this.rotationX;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000F3B24 File Offset: 0x000F1D24
		private float GetYRotation()
		{
			this.rotationY += Input.GetAxis("Mouse Y") * this.sensitivityY.Value;
			this.rotationY = MouseLook2.ClampAngle(this.rotationY, this.minimumY, this.maximumY);
			return this.rotationY;
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x000F3B78 File Offset: 0x000F1D78
		private static float ClampAngle(float angle, FsmFloat min, FsmFloat max)
		{
			if (!min.IsNone && angle < min.Value)
			{
				angle = min.Value;
			}
			if (!max.IsNone && angle > max.Value)
			{
				angle = max.Value;
			}
			return angle;
		}

		// Token: 0x04002A06 RID: 10758
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002A07 RID: 10759
		[Tooltip("The axes to rotate around.")]
		public MouseLook2.RotationAxes axes;

		// Token: 0x04002A08 RID: 10760
		[RequiredField]
		public FsmFloat sensitivityX;

		// Token: 0x04002A09 RID: 10761
		[RequiredField]
		public FsmFloat sensitivityY;

		// Token: 0x04002A0A RID: 10762
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat minimumX;

		// Token: 0x04002A0B RID: 10763
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat maximumX;

		// Token: 0x04002A0C RID: 10764
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat minimumY;

		// Token: 0x04002A0D RID: 10765
		[HasFloatSlider(-360f, 360f)]
		[RequiredField]
		public FsmFloat maximumY;

		// Token: 0x04002A0E RID: 10766
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002A0F RID: 10767
		private float rotationX;

		// Token: 0x04002A10 RID: 10768
		private float rotationY;

		// Token: 0x0200073A RID: 1850
		public enum RotationAxes
		{
			// Token: 0x04002A12 RID: 10770
			MouseXAndY,
			// Token: 0x04002A13 RID: 10771
			MouseX,
			// Token: 0x04002A14 RID: 10772
			MouseY
		}
	}
}
