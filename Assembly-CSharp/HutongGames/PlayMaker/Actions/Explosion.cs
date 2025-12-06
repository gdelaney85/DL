using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000681 RID: 1665
	[Tooltip("Applies an explosion Force to all Game Objects with a Rigid Body inside a Radius.")]
	[ActionCategory(ActionCategory.Physics)]
	public class Explosion : FsmStateAction
	{
		// Token: 0x060035CE RID: 13774 RVA: 0x000EA0E4 File Offset: 0x000E82E4
		public override void Reset()
		{
			this.center = null;
			this.upwardsModifier = 0f;
			this.forceMode = ForceMode.Force;
			this.everyFrame = false;
		}

		// Token: 0x060035CF RID: 13775 RVA: 0x000EA10C File Offset: 0x000E830C
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x060035D0 RID: 13776 RVA: 0x000EA11C File Offset: 0x000E831C
		public override void OnEnter()
		{
			this.DoExplosion();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x000EA138 File Offset: 0x000E8338
		public override void OnFixedUpdate()
		{
			this.DoExplosion();
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x000EA140 File Offset: 0x000E8340
		private void DoExplosion()
		{
			Collider[] array = Physics.OverlapSphere(this.center.Value, this.radius.Value);
			foreach (Collider collider in array)
			{
				Rigidbody component = collider.gameObject.GetComponent<Rigidbody>();
				if (component != null && this.ShouldApplyForce(collider.gameObject))
				{
					component.AddExplosionForce(this.force.Value, this.center.Value, this.radius.Value, this.upwardsModifier.Value, this.forceMode);
				}
			}
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x000EA1E8 File Offset: 0x000E83E8
		private bool ShouldApplyForce(GameObject go)
		{
			int num = ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value);
			return (1 << go.layer & num) > 0;
		}

		// Token: 0x040026C8 RID: 9928
		[RequiredField]
		[Tooltip("The world position of the center of the explosion.")]
		public FsmVector3 center;

		// Token: 0x040026C9 RID: 9929
		[RequiredField]
		[Tooltip("The strength of the explosion.")]
		public FsmFloat force;

		// Token: 0x040026CA RID: 9930
		[RequiredField]
		[Tooltip("The radius of the explosion. Force falls of linearly with distance.")]
		public FsmFloat radius;

		// Token: 0x040026CB RID: 9931
		[Tooltip("Applies the force as if it was applied from beneath the object. This is useful since explosions that throw things up instead of pushing things to the side look cooler. A value of 2 will apply a force as if it is applied from 2 meters below while not changing the actual explosion position.")]
		public FsmFloat upwardsModifier;

		// Token: 0x040026CC RID: 9932
		[Tooltip("The type of force to apply.")]
		public ForceMode forceMode;

		// Token: 0x040026CD RID: 9933
		[UIHint(UIHint.Layer)]
		public FsmInt layer;

		// Token: 0x040026CE RID: 9934
		[UIHint(UIHint.Layer)]
		[Tooltip("Layers to effect.")]
		public FsmInt[] layerMask;

		// Token: 0x040026CF RID: 9935
		[Tooltip("Invert the mask, so you effect all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x040026D0 RID: 9936
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
