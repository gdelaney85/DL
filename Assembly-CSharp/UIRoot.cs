using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200033E RID: 830
[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	// Token: 0x170003DE RID: 990
	// (get) Token: 0x06001BDE RID: 7134 RVA: 0x0008162C File Offset: 0x0007F82C
	public UIRoot.Constraint constraint
	{
		get
		{
			if (this.fitWidth)
			{
				if (this.fitHeight)
				{
					return UIRoot.Constraint.Fit;
				}
				return UIRoot.Constraint.FitWidth;
			}
			else
			{
				if (this.fitHeight)
				{
					return UIRoot.Constraint.FitHeight;
				}
				return UIRoot.Constraint.Fill;
			}
		}
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x06001BDF RID: 7135 RVA: 0x00081664 File Offset: 0x0007F864
	public UIRoot.Scaling activeScaling
	{
		get
		{
			UIRoot.Scaling scaling = this.scalingStyle;
			if (scaling == UIRoot.Scaling.ConstrainedOnMobiles)
			{
				return UIRoot.Scaling.Constrained;
			}
			return scaling;
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x00081684 File Offset: 0x0007F884
	public int activeHeight
	{
		get
		{
			if (this.activeScaling == UIRoot.Scaling.Flexible)
			{
				Vector2 screenSize = NGUITools.screenSize;
				float num = screenSize.x / screenSize.y;
				if (screenSize.y < (float)this.minimumHeight)
				{
					screenSize.y = (float)this.minimumHeight;
					screenSize.x = screenSize.y * num;
				}
				else if (screenSize.y > (float)this.maximumHeight)
				{
					screenSize.y = (float)this.maximumHeight;
					screenSize.x = screenSize.y * num;
				}
				int num2 = Mathf.RoundToInt((!this.shrinkPortraitUI || screenSize.y <= screenSize.x) ? screenSize.y : (screenSize.y / num));
				return (!this.adjustByDPI) ? num2 : NGUIMath.AdjustByDPI((float)num2);
			}
			UIRoot.Constraint constraint = this.constraint;
			if (constraint == UIRoot.Constraint.FitHeight)
			{
				return this.manualHeight;
			}
			Vector2 screenSize2 = NGUITools.screenSize;
			float num3 = screenSize2.x / screenSize2.y;
			float num4 = (float)this.manualWidth / (float)this.manualHeight;
			switch (constraint)
			{
			case UIRoot.Constraint.Fit:
				return (num4 <= num3) ? this.manualHeight : Mathf.RoundToInt((float)this.manualWidth / num3);
			case UIRoot.Constraint.Fill:
				return (num4 >= num3) ? this.manualHeight : Mathf.RoundToInt((float)this.manualWidth / num3);
			case UIRoot.Constraint.FitWidth:
				return Mathf.RoundToInt((float)this.manualWidth / num3);
			default:
				return this.manualHeight;
			}
		}
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x00081828 File Offset: 0x0007FA28
	public float pixelSizeAdjustment
	{
		get
		{
			int num = Mathf.RoundToInt(NGUITools.screenSize.y);
			return (num != -1) ? this.GetPixelSizeAdjustment(num) : 1f;
		}
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x00081860 File Offset: 0x0007FA60
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		return (!(uiroot != null)) ? 1f : uiroot.pixelSizeAdjustment;
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x00081890 File Offset: 0x0007FA90
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.activeScaling == UIRoot.Scaling.Constrained)
		{
			return (float)this.activeHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x000818F0 File Offset: 0x0007FAF0
	protected virtual void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x00081900 File Offset: 0x0007FB00
	protected virtual void OnEnable()
	{
		UIRoot.list.Add(this);
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x00081910 File Offset: 0x0007FB10
	protected virtual void OnDisable()
	{
		UIRoot.list.Remove(this);
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x00081920 File Offset: 0x0007FB20
	protected virtual void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", componentInChildren);
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
			}
		}
		else
		{
			this.UpdateScale(false);
		}
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x00081984 File Offset: 0x0007FB84
	private void Update()
	{
		this.UpdateScale(true);
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x00081990 File Offset: 0x0007FB90
	public void UpdateScale(bool updateAnchors = true)
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1E-45f || Mathf.Abs(localScale.y - num2) > 1E-45f || Mathf.Abs(localScale.z - num2) > 1E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
					if (updateAnchors)
					{
						base.BroadcastMessage("UpdateAnchors");
					}
				}
			}
		}
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x00081A44 File Offset: 0x0007FC44
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.list.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.list[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x00081A90 File Offset: 0x0007FC90
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.");
		}
		else
		{
			int i = 0;
			int count = UIRoot.list.Count;
			while (i < count)
			{
				UIRoot uiroot = UIRoot.list[i];
				if (uiroot != null)
				{
					uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
				}
				i++;
			}
		}
	}

	// Token: 0x04001498 RID: 5272
	public static List<UIRoot> list = new List<UIRoot>();

	// Token: 0x04001499 RID: 5273
	public UIRoot.Scaling scalingStyle;

	// Token: 0x0400149A RID: 5274
	public int manualWidth = 1280;

	// Token: 0x0400149B RID: 5275
	public int manualHeight = 720;

	// Token: 0x0400149C RID: 5276
	public int minimumHeight = 320;

	// Token: 0x0400149D RID: 5277
	public int maximumHeight = 1536;

	// Token: 0x0400149E RID: 5278
	public bool fitWidth;

	// Token: 0x0400149F RID: 5279
	public bool fitHeight = true;

	// Token: 0x040014A0 RID: 5280
	public bool adjustByDPI;

	// Token: 0x040014A1 RID: 5281
	public bool shrinkPortraitUI;

	// Token: 0x040014A2 RID: 5282
	private Transform mTrans;

	// Token: 0x0200033F RID: 831
	public enum Scaling
	{
		// Token: 0x040014A4 RID: 5284
		Flexible,
		// Token: 0x040014A5 RID: 5285
		Constrained,
		// Token: 0x040014A6 RID: 5286
		ConstrainedOnMobiles
	}

	// Token: 0x02000340 RID: 832
	public enum Constraint
	{
		// Token: 0x040014A8 RID: 5288
		Fit,
		// Token: 0x040014A9 RID: 5289
		Fill,
		// Token: 0x040014AA RID: 5290
		FitWidth,
		// Token: 0x040014AB RID: 5291
		FitHeight
	}
}
