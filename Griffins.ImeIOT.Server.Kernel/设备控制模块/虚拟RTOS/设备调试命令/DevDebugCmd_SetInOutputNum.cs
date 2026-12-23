using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using Newtonsoft.JsonG.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 设置输入/输出模拟量调试命令
	/// </summary>
	internal class DevDebugCmdCheckCollision_SetInOutputNum : IDevDebugCmdCheckCollision
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmdCheckCollision_SetInOutputNum(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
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
	/// 设置输入/输出模拟量调试命令
	/// </summary>
	internal class DevDebugCmd_SetInOutputNum : IDevDebugCmd
	{
		GFBaseTypeParamValueList _param;
		VirtualRTOSDevControlCmdExecutor _virtualRTOSDevControlCmdExecutor;
		public DevDebugCmd_SetInOutputNum(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor, GFBaseTypeParamValueList param)
		{
			this._virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			_param = param;
		}

		GFBaseTypeParamValueList IDevDebugCmd.ExecCmd()
		{
			GFBaseTypeParamValueList result = new GFBaseTypeParamValueList();

			// 写输入输出模拟量：参数支持IOGuid / Guid + AnalogValue / Value
			if (!_param.TryGetGuid("IOGuid", out Guid guid) && !_param.TryGetGuid("Guid", out guid))
			{
				result.SetError("缺少参数IOGuid/Guid");
				return result;
			}
			if (!_param.TryGetDouble("AnalogValue", out double analogValue) && !_param.TryGetDouble("Value", out analogValue))
			{
				result.SetError("缺少参数AnalogValue/Value");
				return result;
			}
			if (!_virtualRTOSDevControlCmdExecutor.TryGetCard(_param, result, out IMotionControl motionCard))
			{
				return result;
			}
			SetInOutputNumCommandResponse rst = (SetInOutputNumCommandResponse)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.SetInOutputNum, new SetInOutputNumCommandParam(guid, analogValue));
			double v = rst.Result;
			result.SetOK(v.ToString());
			return result;
		}
	}
}
