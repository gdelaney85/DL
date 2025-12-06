using System;
using System.Collections.Generic;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000624 RID: 1572
	[NoActionTargets]
	[Tooltip("Transfer a value from one array to another, basically a copy/cut paste action on steroids.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArrayTransferValue : FsmStateAction
	{
		// Token: 0x06003457 RID: 13399 RVA: 0x000E4910 File Offset: 0x000E2B10
		public override void Reset()
		{
			this.arraySource = null;
			this.arrayTarget = null;
			this.indexToTransfer = null;
			this.copyType = ArrayTransferValue.ArrayTransferType.Copy;
			this.pasteType = ArrayTransferValue.ArrayPasteType.AsLastItem;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000E494C File Offset: 0x000E2B4C
		public override void OnEnter()
		{
			this.DoTransferValue();
			base.Finish();
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000E495C File Offset: 0x000E2B5C
		private void DoTransferValue()
		{
			if (this.arraySource.IsNone || this.arrayTarget.IsNone)
			{
				return;
			}
			int value = this.indexToTransfer.Value;
			if (value < 0 || value >= this.arraySource.Length)
			{
				base.Fsm.Event(this.indexOutOfRange);
				return;
			}
			object obj = this.arraySource.Values[value];
			if ((ArrayTransferValue.ArrayTransferType)this.copyType.Value == ArrayTransferValue.ArrayTransferType.Cut)
			{
				List<object> list = new List<object>(this.arraySource.Values);
				list.RemoveAt(value);
				this.arraySource.Values = list.ToArray();
			}
			else if ((ArrayTransferValue.ArrayTransferType)this.copyType.Value == ArrayTransferValue.ArrayTransferType.nullify)
			{
				this.arraySource.Values.SetValue(null, value);
			}
			if ((ArrayTransferValue.ArrayPasteType)this.pasteType.Value == ArrayTransferValue.ArrayPasteType.AsFirstItem)
			{
				List<object> list2 = new List<object>(this.arrayTarget.Values);
				list2.Insert(0, obj);
				this.arrayTarget.Values = list2.ToArray();
			}
			else if ((ArrayTransferValue.ArrayPasteType)this.pasteType.Value == ArrayTransferValue.ArrayPasteType.AsLastItem)
			{
				this.arrayTarget.Resize(this.arrayTarget.Length + 1);
				this.arrayTarget.Set(this.arrayTarget.Length - 1, obj);
			}
			else if ((ArrayTransferValue.ArrayPasteType)this.pasteType.Value == ArrayTransferValue.ArrayPasteType.InsertAtSameIndex)
			{
				if (value >= this.arrayTarget.Length)
				{
					base.Fsm.Event(this.indexOutOfRange);
				}
				List<object> list3 = new List<object>(this.arrayTarget.Values);
				list3.Insert(value, obj);
				this.arrayTarget.Values = list3.ToArray();
			}
			else if ((ArrayTransferValue.ArrayPasteType)this.pasteType.Value == ArrayTransferValue.ArrayPasteType.ReplaceAtSameIndex)
			{
				if (value >= this.arrayTarget.Length)
				{
					base.Fsm.Event(this.indexOutOfRange);
				}
				else
				{
					this.arrayTarget.Set(value, obj);
				}
			}
		}

		// Token: 0x04002542 RID: 9538
		[RequiredField]
		[Tooltip("The Array Variable source.")]
		[UIHint(UIHint.Variable)]
		public FsmArray arraySource;

		// Token: 0x04002543 RID: 9539
		[RequiredField]
		[Tooltip("The Array Variable target.")]
		[UIHint(UIHint.Variable)]
		public FsmArray arrayTarget;

		// Token: 0x04002544 RID: 9540
		[Tooltip("The index to transfer.")]
		[MatchFieldType("array")]
		public FsmInt indexToTransfer;

		// Token: 0x04002545 RID: 9541
		[ActionSection("Transfer Options")]
		[ObjectType(typeof(ArrayTransferValue.ArrayTransferType))]
		public FsmEnum copyType;

		// Token: 0x04002546 RID: 9542
		[ObjectType(typeof(ArrayTransferValue.ArrayPasteType))]
		public FsmEnum pasteType;

		// Token: 0x04002547 RID: 9543
		[ActionSection("Result")]
		[Tooltip("Event sent if this array source does not contains that element (described below)")]
		public FsmEvent indexOutOfRange;

		// Token: 0x02000625 RID: 1573
		public enum ArrayTransferType
		{
			// Token: 0x04002549 RID: 9545
			Copy,
			// Token: 0x0400254A RID: 9546
			Cut,
			// Token: 0x0400254B RID: 9547
			nullify
		}

		// Token: 0x02000626 RID: 1574
		public enum ArrayPasteType
		{
			// Token: 0x0400254D RID: 9549
			AsFirstItem,
			// Token: 0x0400254E RID: 9550
			AsLastItem,
			// Token: 0x0400254F RID: 9551
			InsertAtSameIndex,
			// Token: 0x04002550 RID: 9552
			ReplaceAtSameIndex
		}
	}
}
