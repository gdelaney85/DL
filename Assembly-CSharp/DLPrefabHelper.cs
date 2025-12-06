using System;
using UnityEngine;

// Token: 0x02000B9B RID: 2971
public static class DLPrefabHelper
{
	// Token: 0x06005964 RID: 22884 RVA: 0x00196A88 File Offset: 0x00194C88
	public static void InstantiatePanelFeedRewardExtended(GameObject parentGO, ResourceData resource, float scaleOffset = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(parentGO, Resources.Load("PanelFeedRewardExtended") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer6);
		gameObject.transform.localPosition = Vector3.forward * 0.5f;
		gameObject.transform.localScale = Vector3.one * ((scaleOffset <= 0f) ? 1.5f : scaleOffset);
		gameObject.GetComponentInChildren<UILabel>().SetText("x" + PrototypeHelper.FormatValueWithPoints(resource.Value), false);
		bool flag = resource.TypeResource == GameResourcesManager.ResourceType.DRAGON;
		bool flag2 = resource.TypeResource == GameResourcesManager.ResourceType.SKIN;
		UISprite componentInChildren = gameObject.transform.GetComponentInChildren<UISprite>();
		if (flag || flag2)
		{
			ContainerDragonBookSkin componentInChildren2 = gameObject.transform.GetComponentInChildren<ContainerDragonBookSkin>();
			componentInChildren2.gameObject.transform.parent.gameObject.SetRecursiveActive(true);
			SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(resource.Type);
			componentInChildren2.SetSkinDragon(dragonSkinsByUniqueSkinId);
			if (flag2)
			{
				componentInChildren.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.SKIN, 0);
				componentInChildren.transform.localPosition -= Vector3.up * 20f;
				componentInChildren.transform.localPosition -= Vector3.right * 5f;
				componentInChildren.transform.localScale *= 0.8f;
			}
		}
		else
		{
			componentInChildren.spriteName = GameResourcesManager.GetIconResource(resource);
		}
	}

	// Token: 0x04004AD9 RID: 19161
	private const float PanelFREPositionOffset = 0.5f;

	// Token: 0x04004ADA RID: 19162
	private const float PanelFREScaleOffset = 1.5f;
}
