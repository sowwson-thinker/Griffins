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
	/// 绝对定位运动调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_AbsoluteMove : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_AbsoluteMove(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
			//if (!_param.TryGetGuid("CardGuid", out Guid cardGuid))
			//{
			//	throw new Exception("缺少参数CardGuid或格式无效");
			//}
			//if (!_virtualRTOSDevControlCmdExecutor.TryGetAxisIndex(_param, out int axisIndex))
			//{
			//	throw new Exception("缺少参数AxisIndex");
			//}
			//if (!_virtualRTOSDevControlCmdExecutor.TryGetLogicalAxis(cardGuid, axisIndex, out Guid logicalAxis))
			//{
			//	throw new Exception("未找到逻辑轴");
			//}
			//if (!_param.TryGetDouble("Pos", out double pos))
			//{
			//	throw new Exception("缺少参数Pos");
			//}
			//LogicAxisesPathConstantValues logicAxisesPathConstantValues = new LogicAxisesPathConstantValues();
			//int groupID = logicAxisesPathConstantValues.AddGroup();
			//logicAxisesPathConstantValues.SetPosition(groupID, logicalAxis, pos);
			//return logicAxisesPathConstantValues;
			return default;
		}
	}

	/// <summary>
	/// 绝对定位运动调试命令
	/// </summary>
	internal class DevDebugCmd_AbsoluteMove : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_AbsoluteMove(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
				if (!_param.TryGetInt("MotionType", out int motionType)) { result.SetError("缺少参数MotionType"); return; }
				if (!_param.TryGetDouble("Pos", out double pos)) { result.SetError("缺少参数Pos"); return; }
				if (!_param.TryGetDouble("StartSpeed", out double startSpeed)) { result.SetError("缺少参数StartSpeed"); return; }
				if (!_param.TryGetDouble("MaxSpeed", out double maxSpeed)) { result.SetError("缺少参数MaxSpeed"); return; }
				if (!_param.TryGetDouble("AccTimeT", out double accTimeT)) { result.SetError("缺少参数AccTimeT"); return; }
				if (!_param.TryGetDouble("DecTimeT", out double decTimeT)) { result.SetError("缺少参数DecTimeT"); return; }
				if (!_param.TryGetDouble("AccTimeS", out double accTimeS)) { result.SetError("缺少参数AccTimeS"); return; }
				if (!_param.TryGetDouble("DecTimeS", out double decTimeS)) { result.SetError("缺少参数DecTimeS"); return; }

				AbsoluteMoveCommandResponse rst = (AbsoluteMoveCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.AbsoluteMove, new AbsoluteMoveCommandParam(axisGuid, motionType, pos, startSpeed, maxSpeed, accTimeT, decTimeT, accTimeS, decTimeS));
				int r = rst.Result;
				if (r == 0) 
					result.SetOK(r.ToString()); 
				else 
					result.SetError($"AbsoluteMove返回错误码: {r}", r.ToString());
			});
			return result;
		}
	}
}
