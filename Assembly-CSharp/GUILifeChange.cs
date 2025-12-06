using System;
using UnityEngine;

// Token: 0x02000A2C RID: 2604
public class GUILifeChange : MonoBehaviour
{
	// Token: 0x06004D1A RID: 19738 RVA: 0x0015A604 File Offset: 0x00158804
	public void Init(int damage, float deltaVertical, bool good, bool stayMoreTime = false)
	{
		if (!stayMoreTime)
		{
			this._animTime = this._fallingTime;
		}
		this._label.SetText(damage.ToString(), false);
		this._deltaVertical = deltaVertical;
		this.SetColors(good);
	}

	// Token: 0x06004D1B RID: 19739 RVA: 0x0015A648 File Offset: 0x00158848
	private void Start()
	{
		this._initialPos = base.transform.localPosition;
	}

	// Token: 0x06004D1C RID: 19740 RVA: 0x0015A65C File Offset: 0x0015885C
	private void Update()
	{
		this._time += Time.deltaTime;
		base.transform.localPosition = Vector3.Lerp(this._initialPos, this._initialPos + Vector3.up * this._deltaVertical, Mathf.Sqrt(this._time / this._fallingTime));
		if (this._time > this._animTime / 2f)
		{
			this._label.alpha = Mathf.Lerp(1f, 0f, (this._time - this._animTime / 3f) / (this._animTime / 3f));
		}
		if (this._label.alpha <= 0f)
		{
			this._label.gameObject.SetActive(false);
		}
		if (this.LookAtCamera)
		{
			base.transform.LookAt(Camera.main.transform.position);
		}
		if (this._time > this._animTime)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06004D1D RID: 19741 RVA: 0x0015A778 File Offset: 0x00158978
	private void SetColors(bool good)
	{
		if (good)
		{
			this._label.gradientTop = Color.green;
			this._label.gradientBottom = new Color(0f, 1f, 0.5f);
		}
		else
		{
			this._label.gradientTop = Color.red;
			this._label.gradientBottom = new Color(1f, 0.5f, 0f);
		}
	}

	// Token: 0x04003C74 RID: 15476
	public UILabel _label;

	// Token: 0x04003C75 RID: 15477
	private float _deltaVertical = 1f;

	// Token: 0x04003C76 RID: 15478
	private Vector3 _initialPos;

	// Token: 0x04003C77 RID: 15479
	private float _fallingTime = 1.5f;

	// Token: 0x04003C78 RID: 15480
	private float _animTime = 2.5f;

	// Token: 0x04003C79 RID: 15481
	private float _time;

	// Token: 0x04003C7A RID: 15482
	public bool LookAtCamera = true;
}
