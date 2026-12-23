using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 读取输入口状态调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_GetInputState : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_GetInputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}
		bool IDevDebugCmdCheckCollision.NeedCheckCollision
		{
			get
			{
				return false;
			}
		}

		LogicAxisesPathConstantValues IDevDebugCmdCheckCollision.GetInterferenceDetectMotionTrajectory()
		{
			return default;
		}
	}

	/// <summary>
	/// 读取输入口状态调试命令
	/// </summary>
	internal class DevDebugCmd_GetInputState : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_GetInputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}

		GFBaseTypeParamValueList IDevDebugCmd.ExecCmd()
		{
			GFBaseTypeParamValueList result = new GFBaseTypeParamValueList();
			// 读输入状态量
			if (!_virtualRTOSDevControlCmdExecutor.TryGetIoChannel(_param,out string ioChannel)) { result.SetError("缺少参数IOChannel/ChannelID"); return result; }
			if (!_param.TryGetGuid("CardGuid", out Guid cardGuid))
			{
				result.SetError("缺少参数CardGuid或格式无效");
				return result;
			}
			IStateReadWrite baseStateIO = _virtualRTOSDevControlCmdExecutor.CreateStateIoInstance(cardGuid, ioChannel, "0");
			bool v = baseStateIO.Read();
			result.SetOK(v.ToString());
			return result;
		}
	}
}
