using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;


namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 子机械模组插件管理对象
	/// </summary>
	internal static class SubMachineModulesPluginManager
	{
		private static _SubMachineModulesObjPluginMng _subMachineModulesPluginMng;
		/// <summary>
		/// 初始化
		/// </summary>
		internal static void Init()
		{
			loadPlugins(out List<SubMachineModulesObjPluginInfo> allsubMachineModulesObjPluginInfos);
			_subMachineModulesPluginMng = new _SubMachineModulesObjPluginMng(allsubMachineModulesObjPluginInfos);
		}

		/// <summary>
		/// 加载子机械模组插件
		/// </summary>
		private static void loadPlugins(out List<SubMachineModulesObjPluginInfo> allsubMachineModulesObjPluginInfos)
		{
			//得到子机械模组插件文件夹
			string sharePluginPath = _SubMachineModulesObjPluginMng.GetPluginPath();
			if (!Directory.Exists(sharePluginPath))
				Directory.CreateDirectory(sharePluginPath);

			var pluginLoad = new SubMachineModulesPluginLoad(sharePluginPath);
			allsubMachineModulesObjPluginInfos = pluginLoad.AllsubMachineModulesObjPluginInfos;;
		}

		/// <summary>
		///  是否包含指定的子机械模组
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <returns>true：包含，false：不包含</returns>
		public static bool ContainSubMMModel(SubMMModel subMMModel)
		{
			return _subMachineModulesPluginMng.ContainSubMMModel(subMMModel);
		}

		/// <summary>
		/// 获取指定子机械模组型号对应的子机械模组实现对象列表
		/// </summary>
		/// <returns>子机械模组实现对象列表</returns>
		public static SubMMObjInfoList GetSubMMObjInfos(SubMMModel subMMModel) 
		{
			return _subMachineModulesPluginMng.GetSubMMObjInfos(subMMModel);
		}

		/// <summary>
		/// 获取子机械模组型号对应的子机械模组（复合子机械模组）对象插件接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="subMMObjID">子机械模组实现对象ID</param>
		/// <returns>子机械模组型号对应的子机械模组（复合子机械模组）对象插件接口实例</returns>
		public static ISubMachineModulesObjMng GetSubMachineModulesMng(SubMMModel subMMModel, Guid subMMObjID)
		{
			return _subMachineModulesPluginMng.GetSubMachineModulesMng(subMMModel, subMMObjID);
		}

		/// <summary>
		/// 获取子机械模组型号对应的子机械模组（复合子机械模组）对象命令执行管理接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="subMMObjID">子机械模组实现对象ID</param>
		/// <returns>子机械模组型号对应的子机械模组（复合子机械模组）对象命令执行管理接口实例</returns>
		public static ISubMachineModulesObjCmdExecutorMng GetSubMachineModulesObjCmdExecutorMng(SubMMModel subMMModel, Guid subMMObjID)
		{			
			return _subMachineModulesPluginMng.GetSubMachineModulesObjCmdExecutorMng(subMMModel, subMMObjID);
		}

		/// <summary>
		/// 获取子机械模组型号对应的子机械模组（复合子机械模组）对象检测标定参数采集管理接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="subMMObjID">子机械模组实现对象ID</param>
		/// <returns>子机械模组型号对应的子机械模组（复合子机械模组）对象检测标定参数采集管理接口实例</returns>
		public static IInspectionCalibrationParamCollectObjMng GetInspectionCalibrationParamCollectObjMng(SubMMModel subMMModel, Guid subMMObjID)
		{
			return _subMachineModulesPluginMng.GetInspectionCalibrationParamCollectObjMng(subMMModel, subMMObjID);
		}
	}
}
