using Griffins.Map;
using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 设备运行模式管理
	/// </summary>
	public static class ImeRunModeMng
	{
		/// <summary>
		/// 设备运行模式-配置模式可以跳转的页面类型列表
		/// </summary>
		private static readonly PageTypeID[] configModeCanJumpPageTypes = new PageTypeID[]
		{
			ImeIOTConst.ElectricalMngCfgPage,
			ImeIOTConst.FactoryCfgPage,
			ImeIOTConst.InitCfgPage,
			ImeIOTConst.PPCfgPage,
			ImeIOTConst.DebugPage,
			ImeIOTConst.SysCfgPage,
			ImeIOTConst.FactoryCalibrationCfgPage,
			PageTypeID.GeneralPage,
		};

		/// <summary>
		/// 设备运行模式-工作模式可以跳转的页面类型列表
		/// </summary>
		private static readonly PageTypeID[] workModeCanJumpPageTypes = new PageTypeID[]
		{
			ImeIOTConst.ElectricalMngCfgPage,
			ImeIOTConst.FactoryCfgPage,
			ImeIOTConst.InitCfgPage,
			ImeIOTConst.PPCfgPage,
			ImeIOTConst.DebugPage,
			ImeIOTConst.SysCfgPage,
			ImeIOTConst.FactoryCalibrationCfgPage,
			PageTypeID.GeneralPage,
		};

		/// <summary>
		/// 设备运行模式-老化模式可以跳转的页面类型列表
		/// </summary>
		private static readonly PageTypeID[] agingModeCanJumpPageTypes = new PageTypeID[]
		{
			ImeIOTConst.ElectricalMngCfgPage,
			ImeIOTConst.FactoryCfgPage,
			ImeIOTConst.InitCfgPage,
			ImeIOTConst.PPCfgPage,
			ImeIOTConst.DebugPage,
			ImeIOTConst.SysCfgPage,
			ImeIOTConst.FactoryCalibrationCfgPage,
			PageTypeID.GeneralPage,
		};

		/// <summary>
		///  初始化
		/// </summary>
		internal static void Init()
		{
			//订阅获取可以跳转的页面类型列表信息
			ServerInfoProcessRegister.RegisterSvrInnerCommandExecDelegate(GetCanJumpPageTypesCommand.CommandKindID, GetCanJumpPageTypesCommandExec);
			ServerInfoProcessRegister.RegisterSvrInnerCommandExecDelegate(CanPublishMapDescDataCommand.CommandKindID, CanPublishMapDescDataCommandExec);
		}

		private static CommandResponseBase GetCanJumpPageTypesCommandExec(CommandKindID commandID, CommandParamBase cmdParam)
		{
			GetCanJumpPageTypesCommandResponse response = new GetCanJumpPageTypesCommandResponse();
			switch (_curRunMode)
			{
				case ImeRunMode.ConfigMode:
					response.CanJumpPageTypes = configModeCanJumpPageTypes;
					break;
				case ImeRunMode.WorkMode:
					response.CanJumpPageTypes = workModeCanJumpPageTypes;
					break;
				case ImeRunMode.DryRunMode:
					response.CanJumpPageTypes = agingModeCanJumpPageTypes;
					break;
				default:
					response.CanJumpPageTypes = configModeCanJumpPageTypes;
					break;
			}
			return response;
		}

		private static CommandResponseBase CanPublishMapDescDataCommandExec(CommandKindID commandID, CommandParamBase cmdParam)
		{
			CanPublishMapDescDataCommandParam param = cmdParam as CanPublishMapDescDataCommandParam;
			CanPublishMapDescDataCommandResponse response = new CanPublishMapDescDataCommandResponse();
			if (string.IsNullOrWhiteSpace(param.DataSourceName) || ImeModel.Parse(param.DataSourceName) != ImeIOTSvrConfigMng.ImeModel)
			{
				response.CanPublish = false;
				response.Reason = "图控描述数据数据来源与服务配置不一致";
			}
			else
			{
				response.CanPublish = true;
			}
			return response;
		}

		private static ImeRunMode _curRunMode = ImeRunMode.ConfigMode;
		/// <summary>
		/// 当前设备运行模式
		/// </summary>
		public static ImeRunMode CurRunMode { get { return _curRunMode; } }

		/// <summary>
		/// 设置当前设备运行模式
		/// </summary>
		/// <param name="curRunMode">设备运行模式</param>
		public static void SetCurRunMode(ImeRunMode curRunMode)
		{
			_curRunMode = curRunMode;
			//发送因设备运行模式改变页面可以跳转的页面类型列表改变信息
			InformInfo_CanJumpPageTypesInfo informInfo = null;
			switch (_curRunMode)
			{
				case ImeRunMode.ConfigMode:
					informInfo = new InformInfo_CanJumpPageTypesInfo(configModeCanJumpPageTypes);
					break;
				case ImeRunMode.WorkMode:
					informInfo = new InformInfo_CanJumpPageTypesInfo(workModeCanJumpPageTypes);
					break;
				case ImeRunMode.DryRunMode:
					informInfo = new InformInfo_CanJumpPageTypesInfo(agingModeCanJumpPageTypes);
					break;
				default:
					informInfo = new InformInfo_CanJumpPageTypesInfo(configModeCanJumpPageTypes);
					break;
			}
			//通知图控可以跳转页面类型列表变化
			ServerInnerInfoSender.AsynSendInformInfo(InformInfo_CanJumpPageTypesInfo.InfoKindID, "", informInfo);
			//调用所有模组实例当前工作模式变化
			ImeMMRunInfoBuffer.SetAllRunMode(curRunMode);
		}
	}
}
