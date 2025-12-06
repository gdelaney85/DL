using System;
using System.Collections;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089A RID: 2202
	[Tooltip("Similar to RotateTo but incredibly less expensive for usage inside the Update function or similar looping situations involving a 'live' set of changing values. Does not utilize an EaseType.")]
	[ActionCategory("iTween")]
	public class iTweenRotateUpdate : FsmStateAction
	{
		// Token: 0x06003ED7 RID: 16087 RVA: 0x0010C6CC File Offset: 0x0010A8CC
		public override void Reset()
		{
			this.transformRotation = new FsmGameObject
			{
				UseVariable = true
			};
			this.vectorRotation = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
			this.space = Space.World;
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x0010C718 File Offset: 0x0010A918
		public override void OnEnter()
		{
			this.hash = new Hashtable();
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			if (this.transformRotation.IsNone)
			{
				this.hash.Add("rotation", (!this.vectorRotation.IsNone) ? this.vectorRotation.Value : Vector3.zero);
			}
			else if (this.vectorRotation.IsNone)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform);
			}
			else if (this.space == Space.World)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.eulerAngles + this.vectorRotation.Value);
			}
			else
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.localEulerAngles + this.vectorRotation.Value);
			}
			this.hash.Add("time", (!this.time.IsNone) ? this.time.Value : 1f);
			this.hash.Add("islocal", this.space == Space.Self);
			this.DoiTween();
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x0010C8C8 File Offset: 0x0010AAC8
		public override void OnExit()
		{
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x0010C8CC File Offset: 0x0010AACC
		public override void OnUpdate()
		{
			this.hash.Remove("rotation");
			if (this.transformRotation.IsNone)
			{
				this.hash.Add("rotation", (!this.vectorRotation.IsNone) ? this.vectorRotation.Value : Vector3.zero);
			}
			else if (this.vectorRotation.IsNone)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform);
			}
			else if (this.space == Space.World)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.eulerAngles + this.vectorRotation.Value);
			}
			else
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.localEulerAngles + this.vectorRotation.Value);
			}
			this.DoiTween();
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x0010C9F8 File Offset: 0x0010ABF8
		private void DoiTween()
		{
			iTween.RotateUpdate(this.go, this.hash);
		}

		// Token: 0x040030F3 RID: 12531
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040030F4 RID: 12532
		[Tooltip("Rotate to a transform rotation.")]
		public FsmGameObject transformRotation;

		// Token: 0x040030F5 RID: 12533
		[Tooltip("A rotation the GameObject will animate from.")]
		public FsmVector3 vectorRotation;

		// Token: 0x040030F6 RID: 12534
		[Tooltip("The time in seconds the animation will take to complete. If transformRotation is set, this is used as an offset.")]
		public FsmFloat time;

		// Token: 0x040030F7 RID: 12535
		[Tooltip("Whether to animate in local or world space.")]
		public Space space;

		// Token: 0x040030F8 RID: 12536
		private Hashtable hash;

		// Token: 0x040030F9 RID: 12537
		private GameObject go;
	}
}
