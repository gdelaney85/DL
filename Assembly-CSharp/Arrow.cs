using System;
using UnityEngine;

// Token: 0x02000C1F RID: 3103
public class Arrow : MonoBehaviour
{
	// Token: 0x06005CE1 RID: 23777 RVA: 0x001A87C8 File Offset: 0x001A69C8
	private void Start()
	{
		this.SetupTarget();
	}

	// Token: 0x06005CE2 RID: 23778 RVA: 0x001A87D0 File Offset: 0x001A69D0
	private void SetupTarget()
	{
		if (this._uitexture == null)
		{
			this._uitexture = base.GetComponent<UITexture>();
		}
		if (this.targetToPoint)
		{
			this._target = this.targetToPoint;
		}
		else if (SharedDataDragon.Instance.nodeMapController != null)
		{
			this._target = SharedDataDragon.Instance.nodeMapController.GetTargetAuxiliarArrow(this.typeArrow);
		}
		if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
		{
			this.Disable(false);
		}
		else if (SharedDataDragon.Instance.nodeMapController.NodemapUnlocked && !SharedDataDragon.Instance.nodeMapController.NodeMapCompleted)
		{
			if (this._uitexture != null)
			{
				this._uitexture.enabled = (this._target != null);
			}
		}
		else
		{
			this.Disable(false);
		}
	}

	// Token: 0x06005CE3 RID: 23779 RVA: 0x001A88CC File Offset: 0x001A6ACC
	private void Update()
	{
		if (SharedDataDragon.Instance.nodeMapController.NodemapUnlocked && this._target && !SharedDataDragon.Instance.nodeMapController.NodeMapCompleted)
		{
			this._offset += Time.deltaTime / 0.5f * 0.1f * (float)this._direction;
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime > 0.5f)
			{
				this._deltaTime = 0f;
				this._direction *= -1;
			}
			float z = base.transform.position.z;
			Vector3 position = Vector3.up * this._offset + this._target.transform.position + Vector3.up * 0.4f;
			position.z = z;
			base.transform.position = position;
		}
	}

	// Token: 0x06005CE4 RID: 23780 RVA: 0x001A89D4 File Offset: 0x001A6BD4
	public void Reload()
	{
		this.SetupTarget();
	}

	// Token: 0x06005CE5 RID: 23781 RVA: 0x001A89DC File Offset: 0x001A6BDC
	public void Enable(bool animated = false)
	{
		if (animated)
		{
			this._uitexture.enabled = true;
			iTween.FadeTo(base.gameObject, iTween.Hash(new object[]
			{
				"alpha",
				1f,
				"time",
				0.2f
			}));
		}
		else if (this._uitexture != null)
		{
			this._uitexture.enabled = true;
		}
	}

	// Token: 0x06005CE6 RID: 23782 RVA: 0x001A8A60 File Offset: 0x001A6C60
	public void Disable(bool animated = false)
	{
		if (animated)
		{
			iTween.FadeTo(base.gameObject, iTween.Hash(new object[]
			{
				"alpha",
				0f,
				"time",
				0.2f
			}));
		}
		else if (this._uitexture != null)
		{
			this._uitexture.enabled = false;
		}
	}

	// Token: 0x04004DB0 RID: 19888
	private const float kMaxTime = 0.5f;

	// Token: 0x04004DB1 RID: 19889
	private const float kDistanceToPlayer = 0.4f;

	// Token: 0x04004DB2 RID: 19890
	private const float kDistancePosition = 0.1f;

	// Token: 0x04004DB3 RID: 19891
	public Arrow.TypeArrow typeArrow;

	// Token: 0x04004DB4 RID: 19892
	public GameObject targetToPoint;

	// Token: 0x04004DB5 RID: 19893
	private GameObject _target;

	// Token: 0x04004DB6 RID: 19894
	private float _offset;

	// Token: 0x04004DB7 RID: 19895
	private float _deltaTime;

	// Token: 0x04004DB8 RID: 19896
	private int _direction = -1;

	// Token: 0x04004DB9 RID: 19897
	private UITexture _uitexture;

	// Token: 0x02000C20 RID: 3104
	public enum TypeArrow
	{
		// Token: 0x04004DBB RID: 19899
		Dragon,
		// Token: 0x04004DBC RID: 19900
		NormalMap,
		// Token: 0x04004DBD RID: 19901
		MiniMap
	}
}
