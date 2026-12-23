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
	/// 等待轴停止调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_WaitAxisStop : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_WaitAxisStop(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 等待轴停止调试命令
	/// </summary>
	internal class DevDebugCmd_WaitAxisStop : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_WaitAxisStop(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
				int timeOut = 3000;
				_param.TryGetInt("TimeOut", out timeOut);
				WaitAxisStopCommandResponse rst = (WaitAxisStopCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.WaitAxisStop, new WaitAxisStopCommandParam(axisGuid, timeOut));
				int r = rst.Result;
				if (r == 0)
					result.SetOK(r.ToString());
				else
					result.SetError($"WaitAxisStop返回错误码: {r}", r.ToString());
			});
			return result;
		}
	}
}
