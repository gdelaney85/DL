using System;
using System.Collections;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088B RID: 2187
	[Tooltip("Rotates a GameObject to look at a supplied Transform or Vector3 over time.")]
	[ActionCategory("iTween")]
	public class iTweenLookUpdate : FsmStateAction
	{
		// Token: 0x06003E8B RID: 16011 RVA: 0x00109014 File Offset: 0x00107214
		public override void Reset()
		{
			this.transformTarget = new FsmGameObject
			{
				UseVariable = true
			};
			this.vectorTarget = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
			this.axis = iTweenFsmAction.AxisRestriction.none;
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x00109060 File Offset: 0x00107260
		public override void OnEnter()
		{
			this.hash = new Hashtable();
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			if (this.transformTarget.IsNone)
			{
				this.hash.Add("looktarget", (!this.vectorTarget.IsNone) ? this.vectorTarget.Value : Vector3.zero);
			}
			else if (this.vectorTarget.IsNone)
			{
				this.hash.Add("looktarget", this.transformTarget.Value.transform);
			}
			else
			{
				this.hash.Add("looktarget", this.transformTarget.Value.transform.position + this.vectorTarget.Value);
			}
			this.hash.Add("time", (!this.time.IsNone) ? this.time.Value : 1f);
			this.hash.Add("axis", (this.axis != iTweenFsmAction.AxisRestriction.none) ? Enum.GetName(typeof(iTweenFsmAction.AxisRestriction), this.axis) : string.Empty);
			this.DoiTween();
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x001091E4 File Offset: 0x001073E4
		public override void OnExit()
		{
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001091E8 File Offset: 0x001073E8
		public override void OnUpdate()
		{
			this.hash.Remove("looktarget");
			if (this.transformTarget.IsNone)
			{
				this.hash.Add("looktarget", (!this.vectorTarget.IsNone) ? this.vectorTarget.Value : Vector3.zero);
			}
			else if (this.vectorTarget.IsNone)
			{
				this.hash.Add("looktarget", this.transformTarget.Value.transform);
			}
			else
			{
				this.hash.Add("looktarget", this.transformTarget.Value.transform.position + this.vectorTarget.Value);
			}
			this.DoiTween();
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x001092CC File Offset: 0x001074CC
		private void DoiTween()
		{
			iTween.LookUpdate(this.go, this.hash);
		}

		// Token: 0x0400305D RID: 12381
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400305E RID: 12382
		[Tooltip("Look at a transform position.")]
		public FsmGameObject transformTarget;

		// Token: 0x0400305F RID: 12383
		[Tooltip("A target position the GameObject will look at. If Transform Target is defined this is used as a look offset.")]
		public FsmVector3 vectorTarget;

		// Token: 0x04003060 RID: 12384
		[Tooltip("The time in seconds the animation will take to complete.")]
		public FsmFloat time;

		// Token: 0x04003061 RID: 12385
		[Tooltip("Restricts rotation to the supplied axis only. Just put there strinc like 'x' or 'xz'")]
		public iTweenFsmAction.AxisRestriction axis;

		// Token: 0x04003062 RID: 12386
		private Hashtable hash;

		// Token: 0x04003063 RID: 12387
		private GameObject go;
	}
}
