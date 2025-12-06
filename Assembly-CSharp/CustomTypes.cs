using System;
using System.IO;
using System.Text;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x0200034C RID: 844
internal static class CustomTypes
{
	// Token: 0x06001C52 RID: 7250 RVA: 0x00084ADC File Offset: 0x00082CDC
	internal static void Register()
	{
		PhotonPeer.RegisterType(typeof(Vector2), 87, new SerializeStreamMethod(CustomTypes.SerializeVector2), new DeserializeStreamMethod(CustomTypes.DeserializeVector2));
		PhotonPeer.RegisterType(typeof(Vector3), 86, new SerializeStreamMethod(CustomTypes.SerializeVector3), new DeserializeStreamMethod(CustomTypes.DeserializeVector3));
		PhotonPeer.RegisterType(typeof(Quaternion), 81, new SerializeStreamMethod(CustomTypes.SerializeQuaternion), new DeserializeStreamMethod(CustomTypes.DeserializeQuaternion));
		PhotonPeer.RegisterType(typeof(PhotonPlayer), 80, new SerializeStreamMethod(CustomTypes.SerializePhotonPlayer), new DeserializeStreamMethod(CustomTypes.DeserializePhotonPlayer));
		PhotonPeer.RegisterType(typeof(MatchInfo), 77, new SerializeMethod(CustomTypes.SerializeMatchInfo), new DeserializeMethod(CustomTypes.DeserializeMatchInfo));
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x00084BBC File Offset: 0x00082DBC
	private static short SerializeVector3(MemoryStream outStream, object customobject)
	{
		Vector3 vector = (Vector3)customobject;
		int num = 0;
		byte[] obj = CustomTypes.memVector3;
		lock (obj)
		{
			byte[] array = CustomTypes.memVector3;
			Protocol.Serialize(vector.x, array, ref num);
			Protocol.Serialize(vector.y, array, ref num);
			Protocol.Serialize(vector.z, array, ref num);
			outStream.Write(array, 0, 12);
		}
		return 12;
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x00084C48 File Offset: 0x00082E48
	private static object DeserializeVector3(MemoryStream inStream, short length)
	{
		Vector3 vector = default(Vector3);
		byte[] obj = CustomTypes.memVector3;
		lock (obj)
		{
			inStream.Read(CustomTypes.memVector3, 0, 12);
			int num = 0;
			Protocol.Deserialize(out vector.x, CustomTypes.memVector3, ref num);
			Protocol.Deserialize(out vector.y, CustomTypes.memVector3, ref num);
			Protocol.Deserialize(out vector.z, CustomTypes.memVector3, ref num);
		}
		return vector;
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x00084CE4 File Offset: 0x00082EE4
	private static short SerializeVector2(MemoryStream outStream, object customobject)
	{
		Vector2 vector = (Vector2)customobject;
		byte[] obj = CustomTypes.memVector2;
		lock (obj)
		{
			byte[] array = CustomTypes.memVector2;
			int num = 0;
			Protocol.Serialize(vector.x, array, ref num);
			Protocol.Serialize(vector.y, array, ref num);
			outStream.Write(array, 0, 8);
		}
		return 8;
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x00084D5C File Offset: 0x00082F5C
	private static object DeserializeVector2(MemoryStream inStream, short length)
	{
		Vector2 vector = default(Vector2);
		byte[] obj = CustomTypes.memVector2;
		lock (obj)
		{
			inStream.Read(CustomTypes.memVector2, 0, 8);
			int num = 0;
			Protocol.Deserialize(out vector.x, CustomTypes.memVector2, ref num);
			Protocol.Deserialize(out vector.y, CustomTypes.memVector2, ref num);
		}
		return vector;
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x00084DE4 File Offset: 0x00082FE4
	private static short SerializeQuaternion(MemoryStream outStream, object customobject)
	{
		Quaternion quaternion = (Quaternion)customobject;
		byte[] obj = CustomTypes.memQuarternion;
		lock (obj)
		{
			byte[] array = CustomTypes.memQuarternion;
			int num = 0;
			Protocol.Serialize(quaternion.w, array, ref num);
			Protocol.Serialize(quaternion.x, array, ref num);
			Protocol.Serialize(quaternion.y, array, ref num);
			Protocol.Serialize(quaternion.z, array, ref num);
			outStream.Write(array, 0, 16);
		}
		return 16;
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x00084E7C File Offset: 0x0008307C
	private static object DeserializeQuaternion(MemoryStream inStream, short length)
	{
		Quaternion quaternion = default(Quaternion);
		byte[] obj = CustomTypes.memQuarternion;
		lock (obj)
		{
			inStream.Read(CustomTypes.memQuarternion, 0, 16);
			int num = 0;
			Protocol.Deserialize(out quaternion.w, CustomTypes.memQuarternion, ref num);
			Protocol.Deserialize(out quaternion.x, CustomTypes.memQuarternion, ref num);
			Protocol.Deserialize(out quaternion.y, CustomTypes.memQuarternion, ref num);
			Protocol.Deserialize(out quaternion.z, CustomTypes.memQuarternion, ref num);
		}
		return quaternion;
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x00084F28 File Offset: 0x00083128
	private static short SerializePhotonPlayer(MemoryStream outStream, object customobject)
	{
		int id = ((PhotonPlayer)customobject).ID;
		byte[] obj = CustomTypes.memPlayer;
		short result;
		lock (obj)
		{
			byte[] array = CustomTypes.memPlayer;
			int num = 0;
			Protocol.Serialize(id, array, ref num);
			outStream.Write(array, 0, 4);
			result = 4;
		}
		return result;
	}

	// Token: 0x06001C5A RID: 7258 RVA: 0x00084F9C File Offset: 0x0008319C
	private static object DeserializePhotonPlayer(MemoryStream inStream, short length)
	{
		byte[] obj = CustomTypes.memPlayer;
		int key;
		lock (obj)
		{
			inStream.Read(CustomTypes.memPlayer, 0, (int)length);
			int num = 0;
			Protocol.Deserialize(out key, CustomTypes.memPlayer, ref num);
		}
		if (PhotonNetwork.networkingPeer.mActors.ContainsKey(key))
		{
			return PhotonNetwork.networkingPeer.mActors[key];
		}
		return null;
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x00085024 File Offset: 0x00083224
	private static byte[] SerializeMatchInfo(object customobject)
	{
		MatchInfo matchInfo = (MatchInfo)customobject;
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			num += Encoding.UTF8.GetBytes(matchInfo.Names[i]).Length;
		}
		MemoryStream memoryStream = new MemoryStream(80 + num);
		memoryStream.Write(BitConverter.GetBytes((int)matchInfo.Category), 0, 4);
		for (int j = 0; j < 4; j++)
		{
			memoryStream.Write(BitConverter.GetBytes(matchInfo.Dragons[j]), 0, 4);
			memoryStream.Write(BitConverter.GetBytes(matchInfo.Skins[j]), 0, 4);
			memoryStream.Write(BitConverter.GetBytes(matchInfo.IsBot[j]), 0, 1);
			memoryStream.Write(BitConverter.GetBytes(matchInfo.DragonLevels[j]), 0, 4);
		}
		for (int k = 0; k < 4; k++)
		{
			memoryStream.Write(BitConverter.GetBytes(matchInfo.PlayerIds[k]), 0, 8);
		}
		memoryStream.Write(BitConverter.GetBytes(matchInfo.Level), 0, 4);
		memoryStream.Write(BitConverter.GetBytes(matchInfo.LoadLevelTime), 0, 4);
		for (int l = 0; l < 4; l++)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(matchInfo.Names[l]);
			memoryStream.Write(BitConverter.GetBytes(bytes.Length), 0, 4);
			memoryStream.Write(bytes, 0, bytes.Length);
		}
		return memoryStream.ToArray();
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x0008519C File Offset: 0x0008339C
	private static object DeserializeMatchInfo(byte[] bytes)
	{
		MatchInfo matchInfo = default(MatchInfo);
		matchInfo.Dragons = new int[4];
		matchInfo.Skins = new int[4];
		matchInfo.Names = new string[4];
		matchInfo.IsBot = new bool[4];
		matchInfo.PlayerIds = new long[4];
		matchInfo.DragonLevels = new int[4];
		int num = 0;
		matchInfo.Category = (MPCategory)BitConverter.ToInt32(bytes, num);
		num += 4;
		for (int i = 0; i < 4; i++)
		{
			matchInfo.Dragons[i] = BitConverter.ToInt32(bytes, num);
			num += 4;
			matchInfo.Skins[i] = BitConverter.ToInt32(bytes, num);
			num += 4;
			matchInfo.IsBot[i] = BitConverter.ToBoolean(bytes, num);
			num++;
			matchInfo.DragonLevels[i] = BitConverter.ToInt32(bytes, num);
			num += 4;
		}
		for (int j = 0; j < 4; j++)
		{
			matchInfo.PlayerIds[j] = BitConverter.ToInt64(bytes, num);
			num += 8;
		}
		matchInfo.Level = BitConverter.ToInt32(bytes, num);
		num += 4;
		matchInfo.LoadLevelTime = BitConverter.ToInt32(bytes, num);
		num += 4;
		for (int k = 0; k < 4; k++)
		{
			int num2 = BitConverter.ToInt32(bytes, num);
			num += 4;
			matchInfo.Names[k] = Encoding.UTF8.GetString(bytes, num, num2);
			num += num2;
		}
		return matchInfo;
	}

	// Token: 0x04001509 RID: 5385
	public static readonly byte[] memVector3 = new byte[12];

	// Token: 0x0400150A RID: 5386
	public static readonly byte[] memVector2 = new byte[8];

	// Token: 0x0400150B RID: 5387
	public static readonly byte[] memQuarternion = new byte[16];

	// Token: 0x0400150C RID: 5388
	public static readonly byte[] memPlayer = new byte[4];
}
