using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000904 RID: 2308
public class SplineCamera : MonoBehaviour
{
	// Token: 0x06004101 RID: 16641 RVA: 0x0011BB98 File Offset: 0x00119D98
	private void Start()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
	}

	// Token: 0x06004102 RID: 16642 RVA: 0x0011BBAC File Offset: 0x00119DAC
	private void Update()
	{
		if (!this._player)
		{
			this._player = GameObject.FindGameObjectWithTag("Player");
		}
	}

	// Token: 0x06004103 RID: 16643 RVA: 0x0011BBDC File Offset: 0x00119DDC
	private Vector3 getRelativePosition(Transform origin, Vector3 position)
	{
		Vector3 lhs = position - origin.position;
		Vector3 zero = Vector3.zero;
		zero.x = Vector3.Dot(lhs, origin.right.normalized);
		zero.y = Vector3.Dot(lhs, origin.up.normalized);
		zero.z = Vector3.Dot(lhs, origin.forward.normalized);
		return zero;
	}

	// Token: 0x06004104 RID: 16644 RVA: 0x0011BC50 File Offset: 0x00119E50
	public void setIndex(int index)
	{
		this._indexSpline = index;
	}

	// Token: 0x06004105 RID: 16645 RVA: 0x0011BC5C File Offset: 0x00119E5C
	private void FixedUpdate()
	{
		float num = Vector2.Distance(new Vector2(this._player.transform.position.x, this._player.transform.position.z), new Vector2(this.pointsSpline[this._indexSpline].transform.position.x, this.pointsSpline[this._indexSpline].transform.position.z));
		float num2 = Vector2.Distance(new Vector2(this.pointsSpline[this._indexSpline + 1].transform.position.x, this.pointsSpline[this._indexSpline + 1].transform.position.z), new Vector2(this.pointsSpline[this._indexSpline].transform.position.x, this.pointsSpline[this._indexSpline].transform.position.z));
		num = Mathf.Min(num, num2);
		Quaternion b = Quaternion.Lerp(this.pointsSpline[this._indexSpline].transform.rotation, this.pointsSpline[this._indexSpline + 1].transform.rotation, num / num2);
		Camera.main.transform.rotation = Quaternion.Lerp(Camera.main.transform.rotation, b, 0.1f);
		Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, -Camera.main.transform.forward * 6.68f + this._player.transform.position + Vector3.up, 0.3f);
	}

	// Token: 0x040033E9 RID: 13289
	public List<GameObject> pointsSpline;

	// Token: 0x040033EA RID: 13290
	private GameObject _player;

	// Token: 0x040033EB RID: 13291
	private int _indexSpline;
}
