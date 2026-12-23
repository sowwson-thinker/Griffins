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
	/// 设置输出口状态调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_SetOutputState : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_SetOutputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 设置输出口状态调试命令
	/// </summary>
	internal class DevDebugCmd_SetOutputState : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_SetOutputState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}

		GFBaseTypeParamValueList IDevDebugCmd.ExecCmd()
		{
			GFBaseTypeParamValueList result = new GFBaseTypeParamValueList();
			// 写输出状态量：参数支持IOChannel/ChannelID + Value/IsHave
			if (!_virtualRTOSDevControlCmdExecutor.TryGetIoChannel(_param, out string ioChannel)) { result.SetError("缺少参数IOChannel/ChannelID"); return result; }
			//需要先锁IO，再验证参数，最后写状态并解锁
			//Guid guid = card.LockIO(ioChannel);
			if (!_param.TryGetGuid("CardGuid", out Guid cardGuid))
			{
				result.SetError("缺少参数CardGuid或格式无效");
				return result;
			}

			if (!_param.TryGetBool("Value", out bool isHave) && !_param.TryGetBool("IsHave", out isHave))
			{
				result.SetError("缺少参数Value/IsHave");
				return result;
			}

			// 实现思路：输出状态量写入也按需创建实例，避免依赖全局状态IO缓存字典。
			IStateReadWrite baseStateIO = _virtualRTOSDevControlCmdExecutor.CreateStateIoInstance(cardGuid, ioChannel, "0");

			//int i = card.UnLockIO(guid);
			baseStateIO.Write(isHave);
			baseStateIO.Read();
			return result;
		}
	}
}
