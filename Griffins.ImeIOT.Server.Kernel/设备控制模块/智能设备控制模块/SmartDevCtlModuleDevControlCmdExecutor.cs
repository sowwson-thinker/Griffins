using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 智能设备控制模块设备控制指令执行接口
	/// </summary>
	internal class SmartDevCtlModuleDevControlCmdExecutor : IDevControlCmdExecutor
	{
		void IDevControlCmdExecutor.Init(byte[] cfgInfo, IDevControlCmdExecutorCallBack callBack)
		{
			throw new NotImplementedException();
		}

		IDevControlCmdBase IDevControlCmdExecutor.CreateDevControlCmd(string cmdID, DevControlCmd_Param_Base param)
		{
			throw new NotImplementedException();
		}

		IDevControlCmdCheckCollision IDevControlCmdExecutor.CreateDevControlCmdCollision(string cmdID, DevControlCmd_Param_Base param)
		{
			throw new NotImplementedException();
		}

		IDevDebugCmd IDevControlCmdExecutor.CreateDevDebugCmd(string cmdID, GFBaseTypeParamValueList param)
		{
			throw new NotImplementedException();
		}

		IDevDebugCmdCheckCollision IDevControlCmdExecutor.CreateDevDebugCmdCheckCollision(string cmdID, GFBaseTypeParamValueList param)
		{
			throw new NotImplementedException();
		}

		event EventHandler<LogicAxisesPositionChangedEventArgs> IDevControlCmdExecutor.PositionChanged
		{
			add
			{
				throw new NotImplementedException();
			}

			remove
			{
				throw new NotImplementedException();
			}
		}
	}

	/// <summary>
	/// 设备控制指令执行回调接口
	/// </summary>
	internal class SmartDevCtlModuleCmdExecutorCallBack : IDevControlCmdExecutorCallBack
	{
		DevControlCmd_Response_Base IDevControlCmdExecutorCallBack.ExecDevCtlCmd(SubMMAlias subMMAlias, string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime)
		{
			throw new NotImplementedException();
		}
	}
}
