using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000773 RID: 1907
	[Tooltip("Iterate through a list of all colliders that fall within a rectangular area.The colliders iterated are sorted in order of increasing Z coordinate. No iteration will take place if there are no colliders within the area.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class GetNextOverlapArea2d : FsmStateAction
	{
		// Token: 0x060039A4 RID: 14756 RVA: 0x000F6E84 File Offset: 0x000F5084
		public override void Reset()
		{
			this.firstCornerGameObject = null;
			this.firstCornerPosition = new FsmVector2
			{
				UseVariable = true
			};
			this.secondCornerGameObject = null;
			this.secondCornerPosition = new FsmVector2
			{
				UseVariable = true
			};
			this.minDepth = new FsmInt
			{
				UseVariable = true
			};
			this.maxDepth = new FsmInt
			{
				UseVariable = true
			};
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.collidersCount = null;
			this.storeNextCollider = null;
			this.loopEvent = null;
			this.finishedEvent = null;
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x000F6F24 File Offset: 0x000F5124
		public override void OnEnter()
		{
			if (this.colliders == null)
			{
				this.colliders = this.GetOverlapAreaAll();
				this.colliderCount = this.colliders.Length;
				this.collidersCount.Value = this.colliderCount;
			}
			this.DoGetNextCollider();
			base.Finish();
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x000F6F74 File Offset: 0x000F5174
		private void DoGetNextCollider()
		{
			if (this.nextColliderIndex >= this.colliderCount)
			{
				this.nextColliderIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.storeNextCollider.Value = this.colliders[this.nextColliderIndex].gameObject;
			if (this.nextColliderIndex >= this.colliderCount)
			{
				this.nextColliderIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.nextColliderIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x000F701C File Offset: 0x000F521C
		private Collider2D[] GetOverlapAreaAll()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.firstCornerGameObject);
			Vector2 value = this.firstCornerPosition.Value;
			if (ownerDefaultTarget != null)
			{
				value.x += ownerDefaultTarget.transform.position.x;
				value.y += ownerDefaultTarget.transform.position.y;
			}
			GameObject value2 = this.secondCornerGameObject.Value;
			Vector2 value3 = this.secondCornerPosition.Value;
			if (value2 != null)
			{
				value3.x += value2.transform.position.x;
				value3.y += value2.transform.position.y;
			}
			if (this.minDepth.IsNone && this.maxDepth.IsNone)
			{
				return Physics2D.OverlapAreaAll(value, value3, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			}
			float num = (!this.minDepth.IsNone) ? ((float)this.minDepth.Value) : float.NegativeInfinity;
			float num2 = (!this.maxDepth.IsNone) ? ((float)this.maxDepth.Value) : float.PositiveInfinity;
			return Physics2D.OverlapAreaAll(value, value3, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value), num, num2);
		}

		// Token: 0x04002B14 RID: 11028
		[ActionSection("Setup")]
		[Tooltip("First corner of the rectangle area using the game object position. \nOr use firstCornerPosition parameter.")]
		public FsmOwnerDefault firstCornerGameObject;

		// Token: 0x04002B15 RID: 11029
		[Tooltip("First Corner of the rectangle area as a world position. \nOr use FirstCornerGameObject parameter. If both define, will add firstCornerPosition to the FirstCornerGameObject position")]
		public FsmVector2 firstCornerPosition;

		// Token: 0x04002B16 RID: 11030
		[Tooltip("Second corner of the rectangle area using the game object position. \nOr use secondCornerPosition parameter.")]
		public FsmGameObject secondCornerGameObject;

		// Token: 0x04002B17 RID: 11031
		[Tooltip("Second Corner rectangle area as a world position. \nOr use SecondCornerGameObject parameter. If both define, will add secondCornerPosition to the SecondCornerGameObject position")]
		public FsmVector2 secondCornerPosition;

		// Token: 0x04002B18 RID: 11032
		[Tooltip("Only include objects with a Z coordinate (depth) greater than this value. leave to none for no effect")]
		public FsmInt minDepth;

		// Token: 0x04002B19 RID: 11033
		[Tooltip("Only include objects with a Z coordinate (depth) less than this value. leave to none")]
		public FsmInt maxDepth;

		// Token: 0x04002B1A RID: 11034
		[UIHint(UIHint.Layer)]
		[ActionSection("Filter")]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002B1B RID: 11035
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002B1C RID: 11036
		[Tooltip("Store the number of colliders found for this overlap.")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmInt collidersCount;

		// Token: 0x04002B1D RID: 11037
		[Tooltip("Store the next collider in a GameObject variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeNextCollider;

		// Token: 0x04002B1E RID: 11038
		[Tooltip("Event to send to get the next collider.")]
		public FsmEvent loopEvent;

		// Token: 0x04002B1F RID: 11039
		[Tooltip("Event to send when there are no more colliders to iterate.")]
		public FsmEvent finishedEvent;

		// Token: 0x04002B20 RID: 11040
		private Collider2D[] colliders;

		// Token: 0x04002B21 RID: 11041
		private int colliderCount;

		// Token: 0x04002B22 RID: 11042
		private int nextColliderIndex;
	}
}
