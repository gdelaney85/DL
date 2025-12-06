using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Animation
{
	// Token: 0x02000437 RID: 1079
	public class AnimEventHandlers
	{
		// Token: 0x060023AF RID: 9135 RVA: 0x000AB78C File Offset: 0x000A998C
		public bool HasClipEvent(AnimationClip animationClip, string animationString)
		{
			for (int i = 0; i < this.animDictionary.Count; i++)
			{
				KeyValuePair<AnimationClip, List<string>> keyValuePair = this.animDictionary.ElementAt(i);
				if (keyValuePair.Key == animationClip)
				{
					for (int j = 0; j < keyValuePair.Value.Count; j++)
					{
						string a = keyValuePair.Value[j];
						if (a == animationString)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000AB810 File Offset: 0x000A9A10
		public void AddClipEvent(AnimationClip animationClip, string animationString)
		{
			if (!this.HasClipEvent(animationClip, animationString))
			{
				if (this.animDictionary.ContainsKey(animationClip))
				{
					List<string> list = this.animDictionary[animationClip];
					list.Add(animationString);
					this.animDictionary[animationClip] = list;
				}
				else
				{
					List<string> list2 = new List<string>();
					list2.Add(animationString);
					this.animDictionary.Add(animationClip, list2);
				}
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000AB87C File Offset: 0x000A9A7C
		public void AddGameObjectEvent(GameObject animObject, string animationString)
		{
			if (this.gameObjectDictionary.ContainsKey(animObject))
			{
				List<string> list = this.gameObjectDictionary[animObject];
				if (!list.Contains(animationString))
				{
					list.Add(animationString);
					this.gameObjectDictionary[animObject] = list;
				}
			}
			else
			{
				List<string> list2 = new List<string>();
				list2.Add(animationString);
				this.gameObjectDictionary.Add(animObject, list2);
			}
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000AB8E8 File Offset: 0x000A9AE8
		public List<GameObject> GetGameObjectEvents(string animationString)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < this.gameObjectDictionary.Count; i++)
			{
				KeyValuePair<GameObject, List<string>> keyValuePair = this.gameObjectDictionary.ElementAt(i);
				for (int j = 0; j < keyValuePair.Value.Count; j++)
				{
					string a = keyValuePair.Value[j];
					if (a == animationString && !list.Contains(keyValuePair.Key))
					{
						list.Add(keyValuePair.Key);
					}
				}
			}
			return list;
		}

		// Token: 0x04001AD0 RID: 6864
		private readonly Dictionary<AnimationClip, List<string>> animDictionary = new Dictionary<AnimationClip, List<string>>();

		// Token: 0x04001AD1 RID: 6865
		private readonly Dictionary<GameObject, List<string>> gameObjectDictionary = new Dictionary<GameObject, List<string>>();
	}
}
