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
	/// 伺服使能开关调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_ServoOn : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_ServoOn(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 伺服使能开关调试命令
	/// </summary>
	internal class DevDebugCmd_ServoOn : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_ServoOn(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
			// 使能开关：接口为AxisEnabled(int axis, bool isEnabled)，不需要轴锁Guid
			if (!_virtualRTOSDevControlCmdExecutor.TryGetAxisIndex(_param, out int axisIndex))
			{
				result.SetError("缺少参数AxisIndex");
				return result;
			}
			if (!_param.TryGetBool("IsEnabled", out bool isEnabled) && !_param.TryGetBool("On", out isEnabled))
			{
				result.SetError("缺少参数IsEnabled/On");
				return result;
			}
			AxisEnabledCommandResponse rst = (AxisEnabledCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.AxisEnabled, new AxisEnabledCommandParam(axisIndex, isEnabled));
			int r = rst.Result;
			if (r == 0)
				result.SetOK(r.ToString());
			else
				result.SetError($"ServoOn返回错误码: {r}", r.ToString());
			return result;
		}
	}
}
