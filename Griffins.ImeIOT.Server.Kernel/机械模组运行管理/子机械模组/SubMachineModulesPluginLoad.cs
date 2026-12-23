using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using System.IO;
using Griffins.PF;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 子机械模组插件管理对象
	/// </summary>
	internal class SubMachineModulesPluginLoad : CompanyPluginManagerBase
	{
		private _SubMachineModulesObjPluginLoad _subMachineModulesPluginLoad;
		/// <summary>
		/// 创建SubMachineModulesPluginLoad新实例
		/// </summary>
		/// <param name="plugInPath">插件路径</param>
		public SubMachineModulesPluginLoad(string plugInPath)
			: base(plugInPath)
		{
			_subMachineModulesPluginLoad = new _SubMachineModulesObjPluginLoad();
			this.Load();
		}

		/// <summary>
		/// 子机械模组插件运行时信息字典
		/// </summary>
		public List<SubMachineModulesObjPluginInfo> AllsubMachineModulesObjPluginInfos
		{
			get { return _subMachineModulesPluginLoad.AllsubMachineModulesObjPluginInfos; }
		}

		#region 重载基类的函数
		/// <summary>
		/// 加载插件前
		/// </summary>
		/// <param name="plugInPath">插件所在目录</param>
		protected sealed override void OnBeforeLoad(string plugInPath)
		{
			_subMachineModulesPluginLoad.OnBeforeLoad(plugInPath);
		}

		/// <summary>
		/// 取要加载的插件种类
		/// </summary>
		/// <returns>要加载的插件种类</returns>
		protected sealed override Guid GetPluginKind()
		{
			return _subMachineModulesPluginLoad.GetPluginKind();
		}
		/// <summary>
		/// 检查是否插件管理类
		/// </summary>
		/// <param name="pluginFilename">插件文件路径</param>
		/// <param name="pluginID">插件ID</param>
		/// <param name="pluginDescription">插件描述</param>
		/// <param name="t">检查类的类型信息</param>
		protected sealed override void CheckAddPlugInMngClass(string pluginFilename, Guid pluginID, string pluginDescription, Type t)
		{
			_subMachineModulesPluginLoad.CheckAddPlugInMngClass(pluginFilename, pluginID, pluginDescription, t);
		}
		#endregion
	}
}
