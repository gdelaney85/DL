using System;
using System.Collections;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089F RID: 2207
	[Tooltip("CSimilar to ScaleTo but incredibly less expensive for usage inside the Update function or similar looping situations involving a 'live' set of changing values. Does not utilize an EaseType.")]
	[ActionCategory("iTween")]
	public class iTweenScaleUpdate : FsmStateAction
	{
		// Token: 0x06003EF1 RID: 16113 RVA: 0x0010D61C File Offset: 0x0010B81C
		public override void Reset()
		{
			this.transformScale = new FsmGameObject
			{
				UseVariable = true
			};
			this.vectorScale = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x0010D664 File Offset: 0x0010B864
		public override void OnEnter()
		{
			this.hash = new Hashtable();
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			if (this.transformScale.IsNone)
			{
				this.hash.Add("scale", (!this.vectorScale.IsNone) ? this.vectorScale.Value : Vector3.zero);
			}
			else if (this.vectorScale.IsNone)
			{
				this.hash.Add("scale", this.transformScale.Value.transform);
			}
			else
			{
				this.hash.Add("scale", this.transformScale.Value.transform.localScale + this.vectorScale.Value);
			}
			this.hash.Add("time", (!this.time.IsNone) ? this.time.Value : 1f);
			this.DoiTween();
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x0010D7AC File Offset: 0x0010B9AC
		public override void OnExit()
		{
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x0010D7B0 File Offset: 0x0010B9B0
		public override void OnUpdate()
		{
			this.hash.Remove("scale");
			if (this.transformScale.IsNone)
			{
				this.hash.Add("scale", (!this.vectorScale.IsNone) ? this.vectorScale.Value : Vector3.zero);
			}
			else if (this.vectorScale.IsNone)
			{
				this.hash.Add("scale", this.transformScale.Value.transform);
			}
			else
			{
				this.hash.Add("scale", this.transformScale.Value.transform.localScale + this.vectorScale.Value);
			}
			this.DoiTween();
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x0010D894 File Offset: 0x0010BA94
		private void DoiTween()
		{
			iTween.ScaleUpdate(this.go, this.hash);
		}

		// Token: 0x0400311C RID: 12572
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400311D RID: 12573
		[Tooltip("Scale To a transform scale.")]
		public FsmGameObject transformScale;

		// Token: 0x0400311E RID: 12574
		[Tooltip("A scale vector the GameObject will animate To.")]
		public FsmVector3 vectorScale;

		// Token: 0x0400311F RID: 12575
		[Tooltip("The time in seconds the animation will take to complete. If transformScale is set, this is used as an offset.")]
		public FsmFloat time;

		// Token: 0x04003120 RID: 12576
		private Hashtable hash;

		// Token: 0x04003121 RID: 12577
		private GameObject go;
	}
}
