using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000069 RID: 105
	internal class Pay : MenuBase
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x0001C218 File Offset: 0x0001A418
		protected override void GetGui()
		{
			base.LabelAndTextField("Product: ", ref this.payProduct);
			if (base.Button("Call Pay"))
			{
				this.CallFBPay();
			}
			GUILayout.Space(10f);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001C24C File Offset: 0x0001A44C
		private void CallFBPay()
		{
			FacebookDelegate<IPayResult> callback = new FacebookDelegate<IPayResult>(base.HandleResult);
			FB.Canvas.Pay(this.payProduct, "purchaseitem", 1, null, null, null, null, null, callback);
		}

		// Token: 0x04000572 RID: 1394
		private string payProduct = string.Empty;
	}
}
