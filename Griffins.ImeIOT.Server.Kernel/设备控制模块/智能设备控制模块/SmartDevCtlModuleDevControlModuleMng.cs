using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server
{
	/// <summary>
	/// 智能设备控制模块设备控制模块管理接口
	/// </summary>
	internal class SmartDevCtlModuleDevControlModuleMng : IDevControlModuleMng
	{
		/// <summary>
		/// 创建设备控制模块配置接口
		/// </summary>
		/// <returns>设备控制模块配置接口</returns>
		IDevControlModuleCfg IDevControlModuleMng.CreateDevControlModuleCfg()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// 创建设备控制指令执行接口
		/// </summary>
		/// <returns>设备控制指令执行接口</returns>
		IDevControlCmdExecutor IDevControlModuleMng.CreateDevControlCmdExecutor()
		{
			throw new NotImplementedException();
		}
	}
}
