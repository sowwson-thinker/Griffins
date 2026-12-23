using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	internal class VirtualRTOSDevControlModuleMng : IDevControlModuleMng
	{
		/// <summary>
		/// 创建设备控制模块配置接口
		/// </summary>
		/// <returns>设备控制模块配置接口</returns>
		IDevControlModuleCfg IDevControlModuleMng.CreateDevControlModuleCfg()
		{
			return new VirtualRTOSDevControlModuleCfg();
		}

		/// <summary>
		/// 创建设备控制指令执行接口
		/// </summary>
		/// <returns>设备控制指令执行接口</returns>
		IDevControlCmdExecutor IDevControlModuleMng.CreateDevControlCmdExecutor()
		{
			return new VirtualRTOSDevControlCmdExecutor();
		}
	}
}
