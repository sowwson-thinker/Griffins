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
	/// 读取输入/输出口状态调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_GetInOutputState : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_GetInOutputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 读取输入/输出口状态调试命令
	/// </summary>
	internal class DevDebugCmd_GetInOutputState : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_GetInOutputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}

		GFBaseTypeParamValueList IDevDebugCmd.ExecCmd()
		{
			GFBaseTypeParamValueList result = new GFBaseTypeParamValueList();
			if (!_virtualRTOSDevControlCmdExecutor.TryGetIoChannel(_param, out string ioChannel)) { result.SetError("缺少参数IOChannel/ChannelID"); return result; }

			if (!_param.TryGetGuid("CardGuid", out Guid cardGuid))
			{
				result.SetError("缺少参数CardGuid或格式无效");
				return result;
			}
			// 读输入输出状态量：参数支持IOChannel/ChannelID + CardGuid（用于定位具体卡实例，因为不同卡的IO通道可能重叠）
			// 实现思路：去掉预创建字典，改成按卡GUID+通道号实时创建状态IO实例，避免状态缓存和装配成本。
			IStateReadWrite baseStateIO = _virtualRTOSDevControlCmdExecutor.CreateStateIoInstance(cardGuid, ioChannel, "0");
			bool i = baseStateIO.Read();
			result.SetOK(i.ToString());
			return result;
		}
	}
}
