using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000783 RID: 1923
	[Tooltip("Casts a Ray against all Colliders in the scene. A raycast is conceptually like a laser beam that is fired from a point in space along a particular direction. Any object making contact with the beam can be detected and reported. Use GetRaycastHit2dInfo to get more detailed info.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class RayCast2d : FsmStateAction
	{
		// Token: 0x060039F4 RID: 14836 RVA: 0x000F8AAC File Offset: 0x000F6CAC
		public override void Reset()
		{
			this.fromGameObject = null;
			this.fromPosition = new FsmVector2
			{
				UseVariable = true
			};
			this.direction = new FsmVector2
			{
				UseVariable = true
			};
			this.space = Space.Self;
			this.minDepth = new FsmInt
			{
				UseVariable = true
			};
			this.maxDepth = new FsmInt
			{
				UseVariable = true
			};
			this.distance = 100f;
			this.hitEvent = null;
			this.storeDidHit = null;
			this.storeHitObject = null;
			this.storeHitPoint = null;
			this.storeHitNormal = null;
			this.storeHitDistance = null;
			this.repeatInterval = 1;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.debugColor = Color.yellow;
			this.debug = false;
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x000F8B94 File Offset: 0x000F6D94
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.fromGameObject);
			if (ownerDefaultTarget != null)
			{
				this._transform = ownerDefaultTarget.transform;
			}
			this.DoRaycast();
			if (this.repeatInterval.Value == 0)
			{
				base.Finish();
			}
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x000F8BE8 File Offset: 0x000F6DE8
		public override void OnUpdate()
		{
			this.repeat--;
			if (this.repeat == 0)
			{
				this.DoRaycast();
			}
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x000F8C0C File Offset: 0x000F6E0C
		private void DoRaycast()
		{
			this.repeat = this.repeatInterval.Value;
			if (Math.Abs(this.distance.Value) < Mathf.Epsilon)
			{
				return;
			}
			Vector2 value = this.fromPosition.Value;
			if (this._transform != null)
			{
				value.x += this._transform.position.x;
				value.y += this._transform.position.y;
			}
			float a = float.PositiveInfinity;
			if (this.distance.Value > 0f)
			{
				a = this.distance.Value;
			}
			Vector2 normalized = this.direction.Value.normalized;
			if (this._transform != null && this.space == Space.Self)
			{
				Vector3 vector = this._transform.TransformDirection(new Vector3(this.direction.Value.x, this.direction.Value.y, 0f));
				normalized.x = vector.x;
				normalized.y = vector.y;
			}
			RaycastHit2D info;
			if (this.minDepth.IsNone && this.maxDepth.IsNone)
			{
				info = Physics2D.Raycast(value, normalized, a, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			}
			else
			{
				float num = (!this.minDepth.IsNone) ? ((float)this.minDepth.Value) : float.NegativeInfinity;
				float num2 = (!this.maxDepth.IsNone) ? ((float)this.maxDepth.Value) : float.PositiveInfinity;
				info = Physics2D.Raycast(value, normalized, a, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value), num, num2);
			}
			Fsm.RecordLastRaycastHit2DInfo(base.Fsm, info);
			bool flag = info.collider != null;
			this.storeDidHit.Value = flag;
			if (flag)
			{
				this.storeHitObject.Value = info.collider.gameObject;
				this.storeHitPoint.Value = info.point;
				this.storeHitNormal.Value = info.normal;
				this.storeHitDistance.Value = info.fraction;
				base.Fsm.Event(this.hitEvent);
			}
			if (this.debug.Value)
			{
				float d = Mathf.Min(a, 1000f);
				Vector3 vector2 = new Vector3(value.x, value.y, 0f);
				Vector3 a2 = new Vector3(normalized.x, normalized.y, 0f);
				Vector3 end = vector2 + a2 * d;
				Debug.DrawLine(vector2, end, this.debugColor.Value);
			}
		}

		// Token: 0x04002BA2 RID: 11170
		[ActionSection("Setup")]
		[Tooltip("Start ray at game object position. \nOr use From Position parameter.")]
		public FsmOwnerDefault fromGameObject;

		// Token: 0x04002BA3 RID: 11171
		[Tooltip("Start ray at a vector2 world position. \nOr use Game Object parameter.")]
		public FsmVector2 fromPosition;

		// Token: 0x04002BA4 RID: 11172
		[Tooltip("A vector2 direction vector")]
		public FsmVector2 direction;

		// Token: 0x04002BA5 RID: 11173
		[Tooltip("Cast the ray in world or local space. Note if no Game Object is specified, the direction is in world space.")]
		public Space space;

		// Token: 0x04002BA6 RID: 11174
		[Tooltip("The length of the ray. Set to -1 for infinity.")]
		public FsmFloat distance;

		// Token: 0x04002BA7 RID: 11175
		[Tooltip("Only include objects with a Z coordinate (depth) greater than this value. leave to none for no effect")]
		public FsmInt minDepth;

		// Token: 0x04002BA8 RID: 11176
		[Tooltip("Only include objects with a Z coordinate (depth) less than this value. leave to none")]
		public FsmInt maxDepth;

		// Token: 0x04002BA9 RID: 11177
		[Tooltip("Event to send if the ray hits an object.")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmEvent hitEvent;

		// Token: 0x04002BAA RID: 11178
		[UIHint(UIHint.Variable)]
		[Tooltip("Set a bool variable to true if hit something, otherwise false.")]
		public FsmBool storeDidHit;

		// Token: 0x04002BAB RID: 11179
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the game object hit in a variable.")]
		public FsmGameObject storeHitObject;

		// Token: 0x04002BAC RID: 11180
		[Tooltip("Get the 2d position of the ray hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 storeHitPoint;

		// Token: 0x04002BAD RID: 11181
		[Tooltip("Get the 2d normal at the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 storeHitNormal;

		// Token: 0x04002BAE RID: 11182
		[Tooltip("Get the distance along the ray to the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeHitDistance;

		// Token: 0x04002BAF RID: 11183
		[ActionSection("Filter")]
		[Tooltip("Set how often to cast a ray. 0 = once, don't repeat; 1 = everyFrame; 2 = every other frame... \nSince raycasts can get expensive use the highest repeat interval you can get away with.")]
		public FsmInt repeatInterval;

		// Token: 0x04002BB0 RID: 11184
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002BB1 RID: 11185
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002BB2 RID: 11186
		[ActionSection("Debug")]
		[Tooltip("The color to use for the debug line.")]
		public FsmColor debugColor;

		// Token: 0x04002BB3 RID: 11187
		[Tooltip("Draw a debug line. Note: Check Gizmos in the Game View to see it in game.")]
		public FsmBool debug;

		// Token: 0x04002BB4 RID: 11188
		private Transform _transform;

		// Token: 0x04002BB5 RID: 11189
		private int repeat;
	}
}
