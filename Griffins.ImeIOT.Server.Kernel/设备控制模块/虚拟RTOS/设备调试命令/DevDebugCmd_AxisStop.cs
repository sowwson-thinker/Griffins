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
	/// 轴停止调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_AxisStop : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_AxisStop(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 轴停止调试命令
	/// </summary>
	internal class DevDebugCmd_AxisStop : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_AxisStop(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
			_virtualRTOSDevControlCmdExecutor.ExecuteWithAxisLock(_param, result, motionCard, axisGuid =>
			{
				MotionControlAxisStopTypeConstants stopType = MotionControlAxisStopTypeConstants.DecelerationStop;
				string stopTypeStr = _param.GetString("StopType");
				if (!string.IsNullOrWhiteSpace(stopTypeStr))
				{
					if (int.TryParse(stopTypeStr, out int stopTypeInt))
						stopType = (MotionControlAxisStopTypeConstants)stopTypeInt;
					else if (!Enum.TryParse(stopTypeStr, true, out stopType))
					{
						result.SetError("参数StopType无效");
						return;
					}
				}
				AxisStopCommandResponse rst = (AxisStopCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.AxisStop, new AxisStopCommandParam(axisGuid, stopType));
				int r = rst.Result;
				if (r == 0)
					result.SetOK(r.ToString());
				else
					result.SetError($"AxisStop返回错误码: {r}", r.ToString());
			});
			return result;
		}
	}
}
