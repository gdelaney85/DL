using System;
using System.Collections.Generic;
using SocialPoint.Animation;
using UnityEngine;

namespace DS.Common.GUI
{
	// Token: 0x02000AE1 RID: 2785
	[RequireComponent(typeof(UIScrollView))]
	public class UIScrollViewElementTransformModifier : MonoBehaviour
	{
		// Token: 0x06005268 RID: 21096 RVA: 0x0017BBAC File Offset: 0x00179DAC
		private void Awake()
		{
			this._scrollView = base.GetComponent<UIScrollView>();
			this._startPositions = new Dictionary<Transform, Vector3>();
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x0017BBC8 File Offset: 0x00179DC8
		private void Start()
		{
			if (this._scrollView.movement != UIScrollView.Movement.Horizontal && this._scrollView.movement != UIScrollView.Movement.Vertical)
			{
				UnityEngine.Object.Destroy(this);
			}
			else
			{
				this._isHorizontalMovement = (this._scrollView.movement == UIScrollView.Movement.Horizontal);
			}
		}

		// Token: 0x0600526A RID: 21098 RVA: 0x0017BC18 File Offset: 0x00179E18
		public void ResetStartPositions()
		{
			foreach (object obj in this._scrollView.transform)
			{
				Transform transform = (Transform)obj;
				Vector3 localPosition;
				if (this._startPositions.TryGetValue(transform, out localPosition))
				{
					transform.localPosition = localPosition;
				}
			}
			this._startPositions.Clear();
		}

		// Token: 0x0600526B RID: 21099 RVA: 0x0017BCAC File Offset: 0x00179EAC
		private void LateUpdate()
		{
			foreach (object obj in this.cellParent.transform)
			{
				Transform transform = (Transform)obj;
				if (!(transform.name == "DraggableSurface"))
				{
					Transform transform2 = transform;
					if (transform2.GetComponent<UIDragScrollView>() != null)
					{
						transform2 = transform.GetChild(0);
					}
					Vector3 localPosition;
					if (!this._startPositions.TryGetValue(transform, out localPosition))
					{
						this._startPositions[transform] = transform.localPosition;
						localPosition = transform.localPosition;
					}
					Vector3 vector = this.TransformCenterPosition - (localPosition + this._scrollView.transform.localPosition);
					float num = (!this._isHorizontalMovement) ? vector.y : vector.x;
					float d = (num >= 0f) ? 1f : -1f;
					float value = 1f - Mathf.Clamp(Mathf.Abs(num), this.MinOffsetModifierDistance, this.MaxOffsetModifierDistance) / (this.MaxOffsetModifierDistance - this.MinOffsetModifierDistance);
					float t = EasingCurves.applyEasingCurve(0f, 1f, value, this.OffsetEaseType);
					float t2 = EasingCurves.applyEasingCurve(0f, 1f, value, this.AbsoluteOffsetEaseType);
					transform.transform.localPosition = localPosition + Vector3.Lerp(this.BaseAbsoluteOffsetModifierMagnitude, this.AbsoluteOffsetModifierMagnitude, t2) + d * Vector3.Lerp(this.BaseOffsetModifierMagnitude, this.OffsetModifierMagnitude, t);
					float value2 = 1f - Mathf.Clamp(Mathf.Abs(num), this.MinScaleModifierDistance, this.MaxScaletModifierDistance) / (this.MaxScaletModifierDistance - this.MinScaleModifierDistance);
					transform2.localScale = Vector3.one * EasingCurves.applyEasingCurve(this.BaseScaleModifierMagnitude, this.ScaleModifierMagnitude, value2, this.ScaleEaseType);
				}
			}
		}

		// Token: 0x040042DE RID: 17118
		private UIScrollView _scrollView;

		// Token: 0x040042DF RID: 17119
		private bool _isHorizontalMovement;

		// Token: 0x040042E0 RID: 17120
		public GameObject cellParent;

		// Token: 0x040042E1 RID: 17121
		public Vector3 TransformCenterPosition = new Vector3(0f, 0f, 0f);

		// Token: 0x040042E2 RID: 17122
		public float MinOffsetModifierDistance;

		// Token: 0x040042E3 RID: 17123
		public float MaxOffsetModifierDistance = 300f;

		// Token: 0x040042E4 RID: 17124
		public Vector3 AbsoluteOffsetModifierMagnitude = new Vector3(100f, 0f);

		// Token: 0x040042E5 RID: 17125
		public Vector3 BaseAbsoluteOffsetModifierMagnitude = Vector3.zero;

		// Token: 0x040042E6 RID: 17126
		public Vector3 OffsetModifierMagnitude = Vector3.zero;

		// Token: 0x040042E7 RID: 17127
		public Vector3 BaseOffsetModifierMagnitude = new Vector3(0f, -100f);

		// Token: 0x040042E8 RID: 17128
		public float MinScaleModifierDistance;

		// Token: 0x040042E9 RID: 17129
		public float MaxScaletModifierDistance = 200f;

		// Token: 0x040042EA RID: 17130
		public float ScaleModifierMagnitude = 2f;

		// Token: 0x040042EB RID: 17131
		public float BaseScaleModifierMagnitude = 1f;

		// Token: 0x040042EC RID: 17132
		public EasingCurves.EaseType AbsoluteOffsetEaseType = EasingCurves.EaseType.linear;

		// Token: 0x040042ED RID: 17133
		public EasingCurves.EaseType OffsetEaseType = EasingCurves.EaseType.easeOutSine;

		// Token: 0x040042EE RID: 17134
		public EasingCurves.EaseType ScaleEaseType = EasingCurves.EaseType.easeOutSine;

		// Token: 0x040042EF RID: 17135
		private Dictionary<Transform, Vector3> _startPositions;
	}
}
