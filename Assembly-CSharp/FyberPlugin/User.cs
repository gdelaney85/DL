using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using FyberPlugin.LitJson;
using UnityEngine;

namespace FyberPlugin
{
	// Token: 0x020000C9 RID: 201
	public class User
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x00021BEC File Offset: 0x0001FDEC
		protected static void NativePut(string json)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.user.UserWrapper", new object[0]))
			{
				androidJavaObject.CallStatic("put", new object[]
				{
					json
				});
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00021C50 File Offset: 0x0001FE50
		protected static string GetJsonMessage(string key)
		{
			string result;
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.user.UserWrapper", new object[0]))
			{
				result = androidJavaObject.CallStatic<string>("get", new object[]
				{
					key
				});
			}
			return result;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00021CB8 File Offset: 0x0001FEB8
		public static void SetAge(int age)
		{
			User.Put("age", age);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00021CCC File Offset: 0x0001FECC
		public static DateTime? GetBirthdate()
		{
			string s = User.Get<string>("birthdate");
			DateTime value;
			if (DateTime.TryParseExact(s, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
			{
				return new DateTime?(value);
			}
			return null;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00021D0C File Offset: 0x0001FF0C
		public static void SetBirthdate(DateTime birthdate)
		{
			User.Put("birthdate", birthdate);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00021D20 File Offset: 0x0001FF20
		public static void SetGender(UserGender gender)
		{
			User.Put("gender", gender);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00021D34 File Offset: 0x0001FF34
		public static void SetSexualOrientation(UserSexualOrientation sexualOrientation)
		{
			User.Put("sexual_orientation", sexualOrientation);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00021D48 File Offset: 0x0001FF48
		public static void SetEthnicity(UserEthnicity ethnicity)
		{
			User.Put("ethnicity", ethnicity);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00021D5C File Offset: 0x0001FF5C
		public static Location GetLocation()
		{
			return User.Get<Location>("fyberlocation");
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00021D68 File Offset: 0x0001FF68
		public static void SetLocation(Location location)
		{
			User.Put("fyberlocation", location);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00021D78 File Offset: 0x0001FF78
		public static void SetMaritalStatus(UserMaritalStatus maritalStatus)
		{
			User.Put("marital_status", maritalStatus);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00021D8C File Offset: 0x0001FF8C
		public static void SetNumberOfChildrens(int numberOfChildrens)
		{
			User.Put("children", numberOfChildrens);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00021DA0 File Offset: 0x0001FFA0
		public static void SetAnnualHouseholdIncome(int annualHouseholdIncome)
		{
			User.Put("annual_household_income", annualHouseholdIncome);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00021DB4 File Offset: 0x0001FFB4
		public static void SetEducation(UserEducation education)
		{
			User.Put("education", education);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00021DC8 File Offset: 0x0001FFC8
		public static string GetZipcode()
		{
			return User.Get<string>("zipcode");
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00021DD4 File Offset: 0x0001FFD4
		public static void SetZipcode(string zipcode)
		{
			User.Put("zipcode", zipcode);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00021DE4 File Offset: 0x0001FFE4
		public static string[] GetInterests()
		{
			return User.Get<string[]>("interests");
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00021DF0 File Offset: 0x0001FFF0
		public static void SetInterests(string[] interests)
		{
			User.Put("interests", interests);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00021E00 File Offset: 0x00020000
		public static void SetIap(bool iap)
		{
			User.Put("iap", iap);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00021E14 File Offset: 0x00020014
		public static void SetIapAmount(float iap_amount)
		{
			User.Put("iap_amount", (double)iap_amount);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00021E28 File Offset: 0x00020028
		public static void SetNumberOfSessions(int numberOfSessions)
		{
			User.Put("number_of_sessions", numberOfSessions);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00021E3C File Offset: 0x0002003C
		public static void SetPsTime(long ps_time)
		{
			User.Put("ps_time", ps_time);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00021E50 File Offset: 0x00020050
		public static void SetLastSession(long lastSession)
		{
			User.Put("last_session", lastSession);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00021E64 File Offset: 0x00020064
		public static void SetConnection(UserConnection connection)
		{
			User.Put("connection", connection);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00021E78 File Offset: 0x00020078
		public static string GetDevice()
		{
			return User.Get<string>("device");
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00021E84 File Offset: 0x00020084
		public static void SetDevice(string device)
		{
			User.Put("device", device);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00021E94 File Offset: 0x00020094
		public static string GetAppVersion()
		{
			return User.Get<string>("app_version");
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00021EA0 File Offset: 0x000200A0
		public static void SetAppVersion(string appVersion)
		{
			User.Put("app_version", appVersion);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00021EB0 File Offset: 0x000200B0
		public static void PutCustomValue(string key, string value)
		{
			User.Put(key, value);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00021EBC File Offset: 0x000200BC
		public static string GetCustomValue(string key)
		{
			return User.Get<string>(key);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00021EC4 File Offset: 0x000200C4
		private static void Put(string key, object value)
		{
			string json = User.GeneratePutJsonString(key, value);
			User.NativePut(json);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00021EE0 File Offset: 0x000200E0
		protected static T Get<T>(string key)
		{
			string jsonMessage = User.GetJsonMessage(key);
			User.JsonResponse<T> jsonResponse = JsonMapper.ToObject<User.JsonResponse<T>>(jsonMessage);
			if (jsonResponse.success)
			{
				return jsonResponse.value;
			}
			Debug.Log(jsonResponse.error);
			return default(T);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00021F24 File Offset: 0x00020124
		private static string GeneratePutJsonString(string key, object value)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("action", "put");
			dictionary.Add("key", key);
			dictionary.Add("type", value.GetType().ToString());
			if (value is DateTime)
			{
				dictionary.Add("value", ((DateTime)value).ToString("yyyy/MM/dd"));
			}
			else
			{
				dictionary.Add("value", value);
			}
			return JsonMapper.ToJson(dictionary);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00021FAC File Offset: 0x000201AC
		protected static string GenerateGetJsonString(string key)
		{
			return JsonMapper.ToJson(new Dictionary<string, string>
			{
				{
					"action",
					"get"
				},
				{
					"key",
					key
				}
			});
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00021FE4 File Offset: 0x000201E4
		public static int? GetAge()
		{
			return User.Get<int?>("age");
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00021FF0 File Offset: 0x000201F0
		public static UserGender? GetGender()
		{
			return User.Get<UserGender?>("gender");
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00021FFC File Offset: 0x000201FC
		public static UserSexualOrientation? GetSexualOrientation()
		{
			return User.Get<UserSexualOrientation?>("sexual_orientation");
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00022008 File Offset: 0x00020208
		public static UserEthnicity? GetEthnicity()
		{
			return User.Get<UserEthnicity?>("ethnicity");
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00022014 File Offset: 0x00020214
		public static UserMaritalStatus? GetMaritalStatus()
		{
			return User.Get<UserMaritalStatus?>("marital_status");
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00022020 File Offset: 0x00020220
		public static int? GetNumberOfChildrens()
		{
			return User.Get<int?>("children");
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0002202C File Offset: 0x0002022C
		public static int? GetAnnualHouseholdIncome()
		{
			return User.Get<int?>("annual_household_income");
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00022038 File Offset: 0x00020238
		public static UserEducation? GetEducation()
		{
			return User.Get<UserEducation?>("education");
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00022044 File Offset: 0x00020244
		public static bool? GetIap()
		{
			return User.Get<bool?>("iap");
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00022050 File Offset: 0x00020250
		public static float? GetIapAmount()
		{
			double? num = User.Get<double?>("iap_amount");
			return (num == null) ? null : new float?((float)num.Value);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00022090 File Offset: 0x00020290
		public static int? GetNumberOfSessions()
		{
			return User.Get<int?>("number_of_sessions");
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0002209C File Offset: 0x0002029C
		public static long? GetPsTime()
		{
			return User.Get<long?>("ps_time");
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000220A8 File Offset: 0x000202A8
		public static long? GetLastSession()
		{
			return User.Get<long?>("last_session");
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000220B4 File Offset: 0x000202B4
		public static UserConnection? GetConnection()
		{
			return User.Get<UserConnection?>("connection");
		}

		// Token: 0x04000644 RID: 1604
		protected const string AGE = "age";

		// Token: 0x04000645 RID: 1605
		protected const string BIRTHDATE = "birthdate";

		// Token: 0x04000646 RID: 1606
		protected const string GENDER = "gender";

		// Token: 0x04000647 RID: 1607
		protected const string SEXUAL_ORIENTATION = "sexual_orientation";

		// Token: 0x04000648 RID: 1608
		protected const string ETHNICITY = "ethnicity";

		// Token: 0x04000649 RID: 1609
		protected const string MARITAL_STATUS = "marital_status";

		// Token: 0x0400064A RID: 1610
		protected const string NUMBER_OF_CHILDRENS = "children";

		// Token: 0x0400064B RID: 1611
		protected const string ANNUAL_HOUSEHOLD_INCOME = "annual_household_income";

		// Token: 0x0400064C RID: 1612
		protected const string EDUCATION = "education";

		// Token: 0x0400064D RID: 1613
		protected const string ZIPCODE = "zipcode";

		// Token: 0x0400064E RID: 1614
		protected const string INTERESTS = "interests";

		// Token: 0x0400064F RID: 1615
		protected const string IAP = "iap";

		// Token: 0x04000650 RID: 1616
		protected const string IAP_AMOUNT = "iap_amount";

		// Token: 0x04000651 RID: 1617
		protected const string NUMBER_OF_SESSIONS = "number_of_sessions";

		// Token: 0x04000652 RID: 1618
		protected const string PS_TIME = "ps_time";

		// Token: 0x04000653 RID: 1619
		protected const string LAST_SESSION = "last_session";

		// Token: 0x04000654 RID: 1620
		protected const string CONNECTION = "connection";

		// Token: 0x04000655 RID: 1621
		protected const string DEVICE = "device";

		// Token: 0x04000656 RID: 1622
		protected const string APP_VERSION = "app_version";

		// Token: 0x04000657 RID: 1623
		protected const string LOCATION = "fyberlocation";

		// Token: 0x020000CA RID: 202
		[Obfuscation(Exclude = true)]
		private class JsonResponse<T>
		{
			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x0600076E RID: 1902 RVA: 0x000220C8 File Offset: 0x000202C8
			// (set) Token: 0x0600076F RID: 1903 RVA: 0x000220D0 File Offset: 0x000202D0
			public bool success { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000770 RID: 1904 RVA: 0x000220DC File Offset: 0x000202DC
			// (set) Token: 0x06000771 RID: 1905 RVA: 0x000220E4 File Offset: 0x000202E4
			public string key { get; set; }

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x06000772 RID: 1906 RVA: 0x000220F0 File Offset: 0x000202F0
			// (set) Token: 0x06000773 RID: 1907 RVA: 0x000220F8 File Offset: 0x000202F8
			public T value { get; set; }

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000774 RID: 1908 RVA: 0x00022104 File Offset: 0x00020304
			// (set) Token: 0x06000775 RID: 1909 RVA: 0x0002210C File Offset: 0x0002030C
			public string error { get; set; }
		}
	}
}
