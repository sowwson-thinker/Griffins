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
	/// 一次性读取轴五态：正限位/原点/负限位/报警/使能调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_GetAxisStates : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_GetAxisStates(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 一次性读取轴五态：正限位/原点/负限位/报警/使能调试命令
	/// </summary>
	internal class DevDebugCmd_GetAxisStates : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_GetAxisStates(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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

			bool posLimit = ((GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, MotionControlAxisStatus.PositiveLimit))).State;
			bool home = ((GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, MotionControlAxisStatus.Origin))).State;
			bool negLimit = ((GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, MotionControlAxisStatus.NegativeLimit))).State;
			bool alarm = ((GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, MotionControlAxisStatus.Alarm))).State;
			bool enabled = ((GetAxisStateCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisState, new GetAxisStateByAxisCommandParam(axisIndex, MotionControlAxisStatus.ServoEnable))).State;

			result.SetOK(string.Join(",",
				posLimit ? "1" : "0",
				home ? "1" : "0",
				negLimit ? "1" : "0",
				alarm ? "1" : "0",
				enabled ? "1" : "0"));
			return result;
		}
	}
}
