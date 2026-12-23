using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;


namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 机械模组插件管理对象
	/// </summary>
	internal static class MachineModulesPluginManager
	{
		/// <summary>
		/// 注册的机械模组插件字典
		/// </summary>
		private static readonly ConcurrentDictionary<(MMNumber, CategoryID), IMachineModulesPlugin> _registerMMpluginDict = new ConcurrentDictionary<(MMNumber, CategoryID), IMachineModulesPlugin>();
		/// <summary>
		/// MMNumber唯一性守卫
		/// </summary>
		private static readonly ConcurrentDictionary<MMNumber, CategoryID> _mmIndex = new();

		private static _MachineModulesPluginMng _machineModulesPluginMng;

		/// <summary>
		/// 注册机械模组插件
		/// </summary>
		/// <param name="categoryID">机械模组分类ID</param>
		/// <param name="mMNumber">机械模组编号</param>
		/// <param name="objType">机械模组插件类型</param>
		public static void Register(CategoryID categoryID, MMNumber mMNumber, Type objType)
		{
			if (!_mmIndex.TryAdd(mMNumber, categoryID))
				throw new Exception($"机械模组编号：{mMNumber}已经注册了，不可重复注册！");
			IMachineModulesPlugin iMachineModulesPlugin = (IMachineModulesPlugin)objType.InvokeMember(null,
				BindingFlags.DeclaredOnly |
				BindingFlags.Public | BindingFlags.NonPublic |
				BindingFlags.Instance | BindingFlags.CreateInstance, null, null, null);
			if (!_registerMMpluginDict.TryAdd((mMNumber, categoryID), iMachineModulesPlugin))
			{
				_mmIndex.TryRemove(new KeyValuePair<MMNumber, CategoryID>(mMNumber, categoryID));
				throw new Exception($"机械模组编号：{mMNumber}已经注册了，不可重复注册！");
			}
		}

		/// <summary>
		/// 初始化
		/// </summary>
		internal static void Init()
		{
			loadPlugins(out MachineModulesRunTimePluginInfoDict machineModulesRunTimeInfoDict);
			_machineModulesPluginMng = new _MachineModulesPluginMng(machineModulesRunTimeInfoDict);
		}

		/// <summary>
		/// 加载机械模组插件
		/// </summary>
		private static void loadPlugins(out MachineModulesRunTimePluginInfoDict machineModulesRunTimeInfoDict)
		{
			//得到机械模组插件文件夹
			string sharePluginPath = _MachineModulesPluginMng.GetPluginPath();
			if (!Directory.Exists(sharePluginPath))
				Directory.CreateDirectory(sharePluginPath);

			var pluginLoad = new MachineModulesPluginLoad(sharePluginPath);
			machineModulesRunTimeInfoDict = pluginLoad.AllMachineModulesRunTimeInfos;
		}

		/// <summary>
		/// 获取机械模组编号对应的机械模组运行时接口实例
		/// </summary>
		/// <param name="mmNumber">机械模组编号</param>
		/// <param name="categoryID">分类ID</param>
		/// <returns>机械模组编号对应的机械模组运行时接口实例</returns>
		public static IMachineModulesMng GetMachineModulesMng(MMNumber mmNumber, out CategoryID categoryID)
		{
			foreach (var kv in _registerMMpluginDict)
			{
				if (kv.Key.Item1 == mmNumber)
				{
					categoryID = kv.Key.Item2;
					return kv.Value;
				}
			}
			return _machineModulesPluginMng.GetMachineModulesMng(mmNumber, out categoryID);
		}
	}
}
