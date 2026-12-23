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
	/// 读取轴当前位置调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_GetAxisPos : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_GetAxisPos(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 读取轴当前位置调试命令
	/// </summary>
	internal class DevDebugCmd_GetAxisPos : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_GetAxisPos(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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

			MotionControlAxisPositionType posType = MotionControlAxisPositionType.Command;
			string posTypeStr = _param.GetString("PositionType");
			if (string.IsNullOrWhiteSpace(posTypeStr)) posTypeStr = _param.GetString("PosType");
			if (!string.IsNullOrWhiteSpace(posTypeStr))
			{
				if (int.TryParse(posTypeStr, out int pInt))
					posType = (MotionControlAxisPositionType)pInt;
				else if (!Enum.TryParse(posTypeStr, true, out posType))
				{
					result.SetError("参数PositionType/PosType无效");
					return result;
				}
			}
			GetAxisPosCommandResponse rst = (GetAxisPosCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisPos, new GetAxisPosByAxisCommandParam(axisIndex, posType));
			double pos = rst.Position;
			result.SetOK(pos.ToString());
			return result;
		}
	}
}
