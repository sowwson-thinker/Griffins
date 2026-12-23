using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// GFBaseTypeParamValueList 扩展类
	/// </summary>
	internal static class GFBaseTypeParamValueListExtend
	{
		/// <summary>
		/// 设置参数值列表默认值
		/// </summary>
		/// <param name="gFBaseTypeParamValues">参数值列表</param>
		public static void SetDefault(this GFBaseTypeParamValueList gFBaseTypeParamValues)
		{
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("Result", new GriffinsBaseValue("0")));
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("errorMsg", new GriffinsBaseValue("")));
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("data", new GriffinsBaseValue("")));
		}

		/// <summary>
		/// 设置成功
		/// </summary>
		/// <param name="gFBaseTypeParamValues">参数值列表</param>
		/// <param name="data">数据</param>
		public static void SetOK(this GFBaseTypeParamValueList gFBaseTypeParamValues, string data = null)
		{
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("Result", new GriffinsBaseValue("0")));
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("errorMsg", new GriffinsBaseValue("")));
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("data", new GriffinsBaseValue(data ?? "")));
		}

		/// <summary>
		/// 设置错误信息
		/// </summary>
		/// <param name="gFBaseTypeParamValues">参数值列表</param>
		/// <param name="errorMsg">错误信息</param>
		/// <param name="resultCode">结果编码</param>
		public static void SetError(this GFBaseTypeParamValueList gFBaseTypeParamValues, string errorMsg, string resultCode = "-1")
		{
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("Result", new GriffinsBaseValue(resultCode)));
			gFBaseTypeParamValues.Add(new GFBaseTypeParamValue("errorMsg", new GriffinsBaseValue(errorMsg)));
		}

		public static string GetString(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key)
		{
			GriffinsBaseValue v = gFBaseTypeParamValues?[key];
			return v?.ToString();
		}

		public static bool TryGetGuid(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out Guid guid)
		{
			guid = Guid.Empty;
			string s = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(s) && Guid.TryParse(s, out guid);
		}

		public static bool TryGetInt(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out int value)
		{
			value = 0;
			string s = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(s) && int.TryParse(s, out value);
		}

		public static bool TryGetDouble(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out double value)
		{
			value = 0;
			string s = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(s) && double.TryParse(s, out value);
		}

		public static bool TryGetDecimal(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out decimal value)
		{
			value = 0;
			string s = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(s) && decimal.TryParse(s, out value);
		}

		public static bool TryGetBool(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out bool value)
		{
			value = false;
			string s = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(s) && bool.TryParse(s, out value);
		}

		public static bool TryGetString(this GFBaseTypeParamValueList gFBaseTypeParamValues, string key, out string value)
		{
			value = gFBaseTypeParamValues.GetString(key);
			return !string.IsNullOrWhiteSpace(value);
		}
	}
}
