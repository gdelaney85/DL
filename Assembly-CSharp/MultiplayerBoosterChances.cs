using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B4B RID: 2891
public class MultiplayerBoosterChances
{
	// Token: 0x060056EA RID: 22250 RVA: 0x00188F50 File Offset: 0x00187150
	public MultiplayerBoosterChances()
	{
		for (int i = 0; i < 4; i++)
		{
			this._chances.Add(new Dictionary<NetworkBoosterType, float>());
		}
	}

	// Token: 0x060056EB RID: 22251 RVA: 0x00188F90 File Offset: 0x00187190
	public NetworkBoosterType GetBoosterForPosition(int position)
	{
		if (position >= 0 && position < this._chances.Count)
		{
			float num = UnityEngine.Random.Range(0f, 100f);
			ICollection<NetworkBoosterType> keys = this._chances[position].Keys;
			foreach (NetworkBoosterType networkBoosterType in keys)
			{
				float num2 = this._chances[position][networkBoosterType];
				if (num <= num2)
				{
					return networkBoosterType;
				}
				num -= this._chances[position][networkBoosterType];
			}
		}
		Debug.LogError("Error getting booster type by position : " + position);
		return NetworkBoosterType.MISSILE;
	}

	// Token: 0x060056EC RID: 22252 RVA: 0x00189074 File Offset: 0x00187274
	public void SetRawData(int position, AttrDic rawDict)
	{
		float num = 0f;
		ICollection<string> keys = rawDict.Keys;
		foreach (string text in keys)
		{
			float num2 = rawDict.GetValue(text).ToFloat();
			this._chances[position][NetworkPowerUp.GetBoosterByString(text)] = num2;
			num += num2;
		}
		if (num < 100f)
		{
			Debug.LogError("The chances for position " + position + " must have a total chance of 100");
		}
	}

	// Token: 0x04004756 RID: 18262
	private List<Dictionary<NetworkBoosterType, float>> _chances = new List<Dictionary<NetworkBoosterType, float>>();
}
