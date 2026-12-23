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
	/// 设置轴当前位置调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_SetAxisPos : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_SetAxisPos(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 设置轴当前位置调试命令
	/// </summary>
	internal class DevDebugCmd_SetAxisPos : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_SetAxisPos(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
			// 获取轴当前位置（PositionType支持枚举名或数值；默认Command）
			if (!_virtualRTOSDevControlCmdExecutor.TryGetAxisIndex(_param,out int axisIndex)) {  result.SetError("缺少参数AxisIndex"); return result; }

			if (!_param.TryGetDouble("AxisPos", out double axisPos) && !_param.TryGetDouble("Pos", out axisPos))
			{
				result.SetError("缺少参数AxisPos/Pos");
				return result;
			}
			SetAxisPosCommandResponse rst = (SetAxisPosCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.SetAxisPos, new SetAxisPosCommandParam(axisIndex, axisPos));
			double r = rst.Result;
			result.SetOK(r.ToString());
			return result;
		}
	}
}
