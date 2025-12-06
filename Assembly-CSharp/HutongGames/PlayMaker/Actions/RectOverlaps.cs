using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BF RID: 1983
	[Tooltip("Tests if 2 Rects overlap.")]
	[ActionCategory(ActionCategory.Rect)]
	public class RectOverlaps : FsmStateAction
	{
		// Token: 0x06003B13 RID: 15123 RVA: 0x000FCDA0 File Offset: 0x000FAFA0
		public override void Reset()
		{
			this.rect1 = new FsmRect
			{
				UseVariable = true
			};
			this.rect2 = new FsmRect
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x000FCDF4 File Offset: 0x000FAFF4
		public override void OnEnter()
		{
			this.DoRectOverlap();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000FCE10 File Offset: 0x000FB010
		public override void OnUpdate()
		{
			this.DoRectOverlap();
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x000FCE18 File Offset: 0x000FB018
		private void DoRectOverlap()
		{
			if (this.rect1.IsNone || this.rect2.IsNone)
			{
				return;
			}
			bool flag = RectOverlaps.Intersect(this.rect1.Value, this.rect2.Value);
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x000FCE90 File Offset: 0x000FB090
		public static bool Intersect(Rect a, Rect b)
		{
			RectOverlaps.FlipNegative(ref a);
			RectOverlaps.FlipNegative(ref b);
			bool flag = a.xMin < b.xMax;
			bool flag2 = a.xMax > b.xMin;
			bool flag3 = a.yMin < b.yMax;
			bool flag4 = a.yMax > b.yMin;
			return flag && flag2 && flag3 && flag4;
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x000FCF08 File Offset: 0x000FB108
		public static void FlipNegative(ref Rect r)
		{
			if (r.width < 0f)
			{
				r.x -= (r.width *= -1f);
			}
			if (r.height < 0f)
			{
				r.y -= (r.height *= -1f);
			}
		}

		// Token: 0x04002CC4 RID: 11460
		[RequiredField]
		[Tooltip("First Rectangle.")]
		public FsmRect rect1;

		// Token: 0x04002CC5 RID: 11461
		[Tooltip("Second Rectangle.")]
		[RequiredField]
		public FsmRect rect2;

		// Token: 0x04002CC6 RID: 11462
		[Tooltip("Event to send if the Rects overlap.")]
		public FsmEvent trueEvent;

		// Token: 0x04002CC7 RID: 11463
		[Tooltip("Event to send if the Rects do not overlap.")]
		public FsmEvent falseEvent;

		// Token: 0x04002CC8 RID: 11464
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a variable.")]
		public FsmBool storeResult;

		// Token: 0x04002CC9 RID: 11465
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
