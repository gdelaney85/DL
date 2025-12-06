using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000686 RID: 1670
	[Tooltip("Randomly flickers a Game Object on/off.")]
	[ActionCategory(ActionCategory.Effects)]
	public class Flicker : ComponentAction<Renderer>
	{
		// Token: 0x060035E5 RID: 13797 RVA: 0x000EA610 File Offset: 0x000E8810
		public override void Reset()
		{
			this.gameObject = null;
			this.frequency = 0.1f;
			this.amountOn = 0.5f;
			this.rendererOnly = true;
			this.realTime = false;
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x000EA648 File Offset: 0x000E8848
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x000EA660 File Offset: 0x000E8860
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.realTime)
			{
				this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.timer += Time.deltaTime;
			}
			if (this.timer > this.frequency.Value)
			{
				bool flag = UnityEngine.Random.Range(0f, 1f) < this.amountOn.Value;
				if (this.rendererOnly)
				{
					if (base.UpdateCache(ownerDefaultTarget))
					{
						base.renderer.enabled = flag;
					}
				}
				else
				{
					ownerDefaultTarget.SetActive(flag);
				}
				this.startTime = this.timer;
				this.timer = 0f;
			}
		}

		// Token: 0x040026DE RID: 9950
		[RequiredField]
		[Tooltip("The GameObject to flicker.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026DF RID: 9951
		[Tooltip("The frequency of the flicker in seconds.")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat frequency;

		// Token: 0x040026E0 RID: 9952
		[HasFloatSlider(0f, 1f)]
		[Tooltip("Amount of time flicker is On (0-1). E.g. Use 0.95 for an occasional flicker.")]
		public FsmFloat amountOn;

		// Token: 0x040026E1 RID: 9953
		[Tooltip("Only effect the renderer, leaving other components active.")]
		public bool rendererOnly;

		// Token: 0x040026E2 RID: 9954
		[Tooltip("Ignore time scale. Useful if flickering UI when the game is paused.")]
		public bool realTime;

		// Token: 0x040026E3 RID: 9955
		private float startTime;

		// Token: 0x040026E4 RID: 9956
		private float timer;
	}
}
