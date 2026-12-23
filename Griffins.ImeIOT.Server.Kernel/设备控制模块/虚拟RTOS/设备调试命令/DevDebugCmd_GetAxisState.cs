using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 读取轴状态位（限位/报警/使能等）调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_GetAxisState : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_GetAxisState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 读取轴状态位（限位/报警/使能等）调试命令
	/// </summary>
	internal class DevDebugCmd_GetAxisState : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_GetAxisState(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}

		GFBaseTypeParamValueList IDevDebugCmd.ExecCmd()
		{
			GFBaseTypeParamValueList result = new GFBaseTypeParamValueList();
			if (!_virtualRTOSDevControlCmdExecutor.TryGetCard(_param, result, out IMotionControl motionCard))
			{
				return result;
			}
			//一次性读取五态：正限位 / 原点 / 负限位 / 报警 / 使能
			if (!_virtualRTOSDevControlCmdExecutor.TryGetAxisIndex(_param,out int axisIndex)) {  result.SetError("缺少参数AxisIndex"); return result; }

			MotionControlAxisStatus motionStatus = MotionControlAxisStatus.Alarm;
			string statusStr = _param.GetString("MotionStatus");
			if (string.IsNullOrWhiteSpace(statusStr)) statusStr = _param.GetString("Status");
			if (!string.IsNullOrWhiteSpace(statusStr))
			{
				if (int.TryParse(statusStr, out int sInt))
					motionStatus = (MotionControlAxisStatus)sInt;
				else if (!Enum.TryParse(statusStr, true, out motionStatus))
				{
					result.SetError("参数MotionStatus/Status无效");
					return result;
				}
			}
			GetAxisStateCommandResponse rst = (GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, motionStatus));
			bool v = rst.State;
			result.SetOK(v.ToString());
			return result;
		}
	}
}
