using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;


namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 子机械模组定义插件管理对象
	/// </summary>
	internal static class SubMachineModulesDefPluginManager
	{
		private static _SubMachineModulesDefPluginMng _subMachineModulesDefPluginMng;
		/// <summary>
		/// 初始化
		/// </summary>
		internal static void Init()
		{
			loadPlugins(out SubMachineModulesDefPluginInfoDict subMachineModulesDefPluginInfoDict);
			_subMachineModulesDefPluginMng = new _SubMachineModulesDefPluginMng(subMachineModulesDefPluginInfoDict);
		}

		/// <summary>
		/// 加载子机械模组插件
		/// </summary>
		private static void loadPlugins(out SubMachineModulesDefPluginInfoDict subMachineModulesDefPluginInfoDict)
		{
			//得到子机械模组插件文件夹
			string sharePluginPath = _SubMachineModulesDefPluginMng.GetPluginPath();
			if (!Directory.Exists(sharePluginPath))
				Directory.CreateDirectory(sharePluginPath);

			var pluginLoad = new SubMachineModulesDefPluginLoad(sharePluginPath);
			subMachineModulesDefPluginInfoDict = pluginLoad.AllSubMachineModulesRunTimeInfos;;
		}

		/// <summary>
		///  是否包含指定的子机械模组
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <returns>true：包含，false：不包含</returns>
		public static bool ContainSubMMModel(SubMMModel subMMModel)
		{
			return _subMachineModulesDefPluginMng.ContainSubMMModel(subMMModel);
		}

		/// <summary>
		/// 获取子机械模组型号对应的子机械模组（复合子机械模组）插件定义接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="categoryID">分类ID</param>
		/// <returns>子机械模组型号对应的子机械模组（复合子机械模组）插件定义接口实例</returns>
		public static ISubMachineModulesDefMng GetSubMachineModulesDefMng(SubMMModel subMMModel, out CategoryID categoryID)
		{
			return _subMachineModulesDefPluginMng.GetSubMachineModulesDefMng(subMMModel, out categoryID);
		}
	}
}
