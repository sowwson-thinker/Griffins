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
	/// 点动/连续运动调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_JogMove : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_JogMove(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 点动/连续运动调试命令
	/// </summary>
	internal class DevDebugCmd_JogMove : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_JogMove(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
			// 点动/连续运动：这里用VelocityMove实现；Direction可选（用于控制MaxSpeed方向）
			_virtualRTOSDevControlCmdExecutor.ExecuteWithAxisLock(_param, result, motionCard, axisGuid =>
			{
				if (!_param.TryGetInt("MotionType", out int motionType)) { result.SetError("缺少参数MotionType"); return; }
				if (!_param.TryGetDouble("StartSpeed", out double startSpeed)) { result.SetError("缺少参数StartSpeed"); return; }
				if (!_param.TryGetDouble("MaxSpeed", out double maxSpeed)) { result.SetError("缺少参数MaxSpeed"); return; }
				if (!_param.TryGetDouble("AccTimeT", out double accTimeT)) { result.SetError("缺少参数AccTimeT"); return; }
				if (!_param.TryGetDouble("DecTimeT", out double decTimeT)) { result.SetError("缺少参数DecTimeT"); return; }
				if (!_param.TryGetDouble("AccTimeS", out double accTimeS)) { result.SetError("缺少参数AccTimeS"); return; }
				if (!_param.TryGetDouble("DecTimeS", out double decTimeS)) { result.SetError("缺少参数DecTimeS"); return; }

				if (_param.TryGetDouble("Direction", out double dir))
					maxSpeed = Math.Abs(maxSpeed) * (dir >= 0 ? 1 : -1);
				VelocityMoveCommandResponse rst = (VelocityMoveCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.VelocityMove, new VelocityMoveCommandParam(axisGuid, motionType, startSpeed, maxSpeed, accTimeT, decTimeT, accTimeS, decTimeS));
				int r = rst.Result;
				if (r == 0) 
					result.SetOK(r.ToString()); 
				else 
					result.SetError($"JogMove返回错误码: {r}", r.ToString());
			});
			return result;
		}
	}
}
