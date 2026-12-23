using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevCtlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionCalc;
using Griffins.ImeIOT.Generic.MotionControl;
using Griffins.ImeIOT.Generic.Vision;
using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 虚拟RTOS设备控制指令执行接口
	/// </summary>
	internal class VirtualRTOSDevControlCmdExecutor : IDevControlCmdExecutor, IDisposable
	{
		private VirtualRTOSDevCtlModuleCfgData _virtualRTOSDevCtlModuleCfgData;

		private IDevControlCmdExecutorCallBack _callBack;

		private event EventHandler<LogicAxisesPositionChangedEventArgs> _positionChanged;

		//管理所有运控卡的实例和IO的实例和视觉的实例，并且需要订阅运控卡的轴位置变化事件，将物理轴转为逻辑轴抛出事件
		private readonly Dictionary<Guid, (IMotionControl MotionControl, MotionControlCategoryID[] SupportMotionControlCategoryIDs)> motionCardDict = new Dictionary<Guid, (IMotionControl, MotionControlCategoryID[])>();

		// 运行时映射表：轴别名 -> 轴信息（按卡GUID分组；可读取AxisInformation所有属性）
		private readonly Dictionary<Guid, Dictionary<string, AxisInformation>> axisAliasToAxisInfoByCardGuid =
			new Dictionary<Guid, Dictionary<string, AxisInformation>>();

		// 运行时映射表：IO别名 -> IO信息（按卡GUID分组；可读取IOStateInformation所有属性）
		private readonly Dictionary<Guid, Dictionary<string, IOStateInformation>> ioAliasToIoInfoByCardGuid =
			new Dictionary<Guid, Dictionary<string, IOStateInformation>>();

		/// <summary>
		/// 以逻辑相机为key，视觉驱动为value的字典
		/// </summary>
		private readonly Dictionary<Guid, IVisionDriver> visionInstanceDic = new Dictionary<Guid, IVisionDriver>();

		#region IDevControlCmdExecutor 接口成员
		void IDevControlCmdExecutor.Init(byte[] cfgInfo, IDevControlCmdExecutorCallBack callBack)
		{
			_virtualRTOSDevCtlModuleCfgData = new VirtualRTOSDevCtlModuleCfgData();
			_virtualRTOSDevCtlModuleCfgData.FromBytes(cfgInfo);
			_callBack = callBack;
			initData();
			ServerInfoProcessRegister.UnRegisterSvrInnerCommandExecDelegate(ResetAllAxisAlarmAndEnableSvrInnerCommand.CommandKindID, resetAllAxisAlarmAndEnable_SvrInnerCommandExec);
			ServerInfoProcessRegister.RegisterSvrInnerCommandExecDelegate(ResetAllAxisAlarmAndEnableSvrInnerCommand.CommandKindID, resetAllAxisAlarmAndEnable_SvrInnerCommandExec);
		}

		IDevControlCmdBase IDevControlCmdExecutor.CreateDevControlCmd(string cmdID, DevControlCmd_Param_Base param)
		{
			IDevControlCmd iDevControlCmd = DevControlCmdPluginMng.CreateDevControlCmd(cmdID, param);
			IDevControlCmdCallBack callBack = new DevControlCmdCallBack(this);
			iDevControlCmd.Init(callBack);
			return iDevControlCmd;
		}

		IDevControlCmdCheckCollision IDevControlCmdExecutor.CreateDevControlCmdCollision(string cmdID, DevControlCmd_Param_Base param)
		{
			IDevControlCmdCheckCollision iDevControlCmdCheckCollision = DevControlCmdPluginMng.CreateDevControlCmdCheckCollision(cmdID, param);
			return iDevControlCmdCheckCollision;
		}

		IDevDebugCmd IDevControlCmdExecutor.CreateDevDebugCmd(string cmdID, GFBaseTypeParamValueList param)
		{
			switch (cmdID)
			{
				case DebugCmdConst.RtCmdAbsoluteMove://绝对运动
					return new DevDebugCmd_AbsoluteMove(this, param);
				case DebugCmdConst.RtCmdAxisStop://轴停止
					return new DevDebugCmd_AxisStop(this, param);
				case DebugCmdConst.RtCmdServoOn://伺服使能开关
					return new DevDebugCmd_ServoOn(this, param);
				case DebugCmdConst.RtCmdClearAxisAlarm://清除轴报警
					return new DevDebugCmd_ClearAxisAlarm(this, param);
				case DebugCmdConst.RtCmdHomed://回零
					return new DevDebugCmd_Home(this, param);
				case DebugCmdConst.RtCmdJogMove://点动/连续运动
					return new DevDebugCmd_JogMove(this, param);
				case DebugCmdConst.RtCmdRelativeMove://相对定位运动
					return new DevDebugCmd_RelativeMove(this, param);
				case DebugCmdConst.RtCmdSetOutputState://设置输出口状态
					return new DevDebugCmd_SetOutputState(this, param);
				case DebugCmdConst.RtCmdGetInOutputState://读取输入/输出口状态
					return new DevDebugCmd_GetInOutputState(this, param);
				case DebugCmdConst.RtCmdGetInputState://读取输入口状态
					return new DevDebugCmd_GetInputState(this, param);
				case DebugCmdConst.RtCmdGetOutputState://读取输出口状态
					return new DevDebugCmd_GetOutputState(this, param);
				case DebugCmdConst.RtCmdGetIOState://读取 IO 状态
					return new DevDebugCmd_GetIOState(this, param);
				case DebugCmdConst.RtCmdSetInOutputNum://设置输入/输出模拟量
					return new DevDebugCmd_SetInOutputNum(this, param);
				case DebugCmdConst.RtCmdGetAxisPos://读取轴当前位置
					return new DevDebugCmd_GetAxisPos(this, param);
				case DebugCmdConst.RtCmdGetAxisState://读取轴状态位（限位/报警/使能等）
					return new DevDebugCmd_GetAxisState(this, param);
				case DebugCmdConst.RtCmdGetAxisStates://一次性读取轴五态：正限位/原点/负限位/报警/使能
					return new DevDebugCmd_GetAxisStates(this, param);
				case DebugCmdConst.RtCmdSetAxisPos://设置轴当前位置
					return new DevDebugCmd_SetAxisPos(this, param);
				case DebugCmdConst.RtCmdWaitAxisStop://等待轴停止
					return new DevDebugCmd_WaitAxisStop(this, param);

				case DebugCmdConst.RtCmdGetElectricalFactoryCfg://读取电气工厂配置
					return new DevDebugCmd_GetElectricalFactoryCfg(this, param);
				case DebugCmdConst.RtCmdGetAxisConfigList://读取轴配置列表 JSON
					return new DevDebugCmd_GetAxisConfigList(this, param);
				case DebugCmdConst.RtCmdGetIoConfigList://读取 IO 配置列表 JSON
					return new DevDebugCmd_GetIoConfigList(this, param);
			}
			return null;
		}


		IDevDebugCmdCheckCollision IDevControlCmdExecutor.CreateDevDebugCmdCheckCollision(string cmdID, GFBaseTypeParamValueList param)
		{
			switch (cmdID)
			{
				case DebugCmdConst.RtCmdAbsoluteMove://绝对运动
					return new DevDebugCmdCheckCollision_AbsoluteMove(this, param);
				case DebugCmdConst.RtCmdAxisStop://轴停止
					return new DevDebugCmdCheckCollision_AxisStop(this, param);
				case DebugCmdConst.RtCmdServoOn://伺服使能开关
					return new DevDebugCmdCheckCollision_ServoOn(this, param);
				case DebugCmdConst.RtCmdClearAxisAlarm://清除轴报警
					return new DevDebugCmdCheckCollision_ClearAxisAlarm(this, param);
				case DebugCmdConst.RtCmdHomed://回零
					return new DevDebugCmdCheckCollision_Home(this, param);
				case DebugCmdConst.RtCmdJogMove://点动/连续运动
					return new DevDebugCmdCheckCollision_JogMove(this, param);
				case DebugCmdConst.RtCmdRelativeMove://相对定位运动
					return new DevDebugCmdCheckCollision_RelativeMove(this, param);
				case DebugCmdConst.RtCmdSetOutputState://设置输出口状态
					return new DevDebugCmdCheckCollision_SetOutputState(this, param);
				case DebugCmdConst.RtCmdGetInOutputState://读取输入/输出口状态
					return new DevDebugCmdCheckCollision_GetInOutputState(this, param);
				case DebugCmdConst.RtCmdGetInputState://读取输入口状态
					return new DevDebugCmdCheckCollision_GetInputState(this, param);
				case DebugCmdConst.RtCmdGetOutputState://读取输出口状态
					return new DevDebugCmdCheckCollision_GetOutputState(this, param);
				case DebugCmdConst.RtCmdGetIOState://读取 IO 状态
					return new DevDebugCmdCheckCollision_GetIOState(this, param);
				case DebugCmdConst.RtCmdSetInOutputNum://设置输入/输出模拟量
					return new DevDebugCmdCheckCollision_SetInOutputNum(this, param);
				case DebugCmdConst.RtCmdGetAxisPos://读取轴当前位置
					return new DevDebugCmdCheckCollision_GetAxisPos(this, param);
				case DebugCmdConst.RtCmdGetAxisState://读取轴状态位（限位/报警/使能等）
					return new DevDebugCmdCheckCollision_GetAxisState(this, param);
				case DebugCmdConst.RtCmdGetAxisStates://一次性读取轴五态：正限位/原点/负限位/报警/使能
					return new DevDebugCmdCheckCollision_GetAxisStates(this, param);
				case DebugCmdConst.RtCmdSetAxisPos://设置轴当前位置
					return new DevDebugCmdCheckCollision_SetAxisPos(this, param);
				case DebugCmdConst.RtCmdWaitAxisStop://等待轴停止
					return new DevDebugCmdCheckCollision_WaitAxisStop(this, param);

				case DebugCmdConst.RtCmdGetElectricalFactoryCfg://读取电气工厂配置
					return new DevDebugCmdCheckCollision_GetElectricalFactoryCfg(this, param);
				case DebugCmdConst.RtCmdGetAxisConfigList://读取轴配置列表 JSON
					return new DevDebugCmdCheckCollision_GetAxisConfigList(this, param);
				case DebugCmdConst.RtCmdGetIoConfigList://读取 IO 配置列表 JSON
					return new DevDebugCmdCheckCollision_GetIoConfigList(this, param);
			}
			return null;
		}

		event EventHandler<LogicAxisesPositionChangedEventArgs> IDevControlCmdExecutor.PositionChanged
		{
			add
			{
				_positionChanged += value;
			}
			remove
			{
				_positionChanged -= value;
			}
		}
		#endregion

		void IDisposable.Dispose()
		{
			foreach (var card in motionCardDict)
			{
				card.Value.MotionControl.CloseMotionCard(0);
				card.Value.MotionControl.PositionChanged -= motionCard_PositionChanged;
			}
			// 运控实例清理
			motionCardDict.Clear();
			// 轴信息清理
			axisAliasToAxisInfoByCardGuid.Clear();
			// IO信息清理
			ioAliasToIoInfoByCardGuid.Clear();
			// 视觉实例清理
			visionInstanceDic.Clear();
			ServerInfoProcessRegister.UnRegisterSvrInnerCommandExecDelegate(ResetAllAxisAlarmAndEnableSvrInnerCommand.CommandKindID, resetAllAxisAlarmAndEnable_SvrInnerCommandExec);
		}

		/// <summary>
		/// 通过逻辑轴找到物理轴
		/// </summary>
		/// <param name="logicAxises">逻辑轴</param>
		/// <param name="iMotionControl">逻辑轴对应的运控卡驱动接口实例</param>
		/// <param name="supportMotionControlCategoryIDs">运控卡驱动支持的运控卡分类ID列表</param>
		/// <returns>物理轴</returns>
		int GetPhysicalAxisByLogicAxises(Guid logicAxises, out IMotionControl iMotionControl, out MotionControlCategoryID[] supportMotionControlCategoryIDs)
		{
			foreach (var cardAlias in axisAliasToAxisInfoByCardGuid)
			{
				foreach (var axis in cardAlias.Value)
				{
					if (axis.Value.AxisGuid == logicAxises)
					{
						if (motionCardDict.TryGetValue(cardAlias.Key, out var motionControl))
						{
							iMotionControl = motionControl.MotionControl;
							supportMotionControlCategoryIDs = motionControl.SupportMotionControlCategoryIDs;
							return axis.Value.AxisNo;
						}
					}
				}
			}
			throw new Exception($"未找到逻辑轴关联的运控卡");
		}

		public VirtualRTOSDevCtlModuleCfgData VirtualRTOSDevCtlModuleCfgData
		{
			get
			{
				return _virtualRTOSDevCtlModuleCfgData;
			}
		}

		public bool TryGetAxisIndex(GFBaseTypeParamValueList cmdParam, out int axisIndex)
		{
			// 1) 数字轴号优先
			if (cmdParam.TryGetInt("AxisIndex", out axisIndex) || cmdParam.TryGetInt("Axis", out axisIndex))
				return true;
			// 2) 轴别名（AxisAlias/AxisName）反查轴号
			string axisAlias = cmdParam.GetString("AxisAlias");
			if (string.IsNullOrWhiteSpace(axisAlias))
				axisAlias = cmdParam.GetString("AxisName");
			if (string.IsNullOrWhiteSpace(axisAlias))
				axisAlias = cmdParam.GetString("Axis");

			if (string.IsNullOrWhiteSpace(axisAlias))
			{
				axisIndex = 0;
				return false;
			}

			if (!cmdParam.TryGetGuid("CardGuid", out Guid cardGuid))
			{
				axisIndex = 0;
				return false;
			}

			if (axisAliasToAxisInfoByCardGuid.TryGetValue(cardGuid, out var map) &&
				map != null &&
				map.TryGetValue(axisAlias, out var axisInfo) &&
				axisInfo != null)
			{
				axisIndex = axisInfo.AxisNo;
				return true;
			}

			axisIndex = 0;
			return false;
		}

		public bool TryGetLogicalAxis(Guid cardGuid, int axisIndex, out Guid logicalAxis)
		{
			if (axisAliasToAxisInfoByCardGuid.TryGetValue(cardGuid, out var map))
			{
				AxisInformation axisInformation = map.Values.FirstOrDefault(info => info.AxisNo == axisIndex);
				if (axisInformation != null)
				{
					logicalAxis = axisInformation.AxisGuid;
					return true;
				}
			}
			logicalAxis = Guid.Empty;
			return false;
		}

		public bool TryGetAxisLockTimeout(GFBaseTypeParamValueList cmdParam, out int timeout)
		{
			if (cmdParam.TryGetInt("AxisLockTimeout", out timeout) || cmdParam.TryGetInt("TimeOut", out timeout))
			{
				if (timeout <= 0)
					timeout = 3000;
				return true;
			}

			timeout = 3000;
			return true;
		}

		public bool TryGetIoChannel(GFBaseTypeParamValueList cmdParam, out string ioChannel)
		{
			// 1) 数字通道号优先
			if (cmdParam.TryGetString("IOChannel", out ioChannel) || cmdParam.TryGetString("Channel", out ioChannel))
				return true;
			return false;
		}

		public bool TryGetCard(GFBaseTypeParamValueList cmdParam, GFBaseTypeParamValueList result, out IMotionControl motionCard)
		{
			motionCard = null;
			if (!cmdParam.TryGetGuid("CardGuid", out Guid cardGuid))
			{
				result.SetError("缺少参数CardGuid或格式无效");
				return false;
			}

			if (!motionCardDict.TryGetValue(cardGuid, out var motionCardTup) || motionCardTup.MotionControl == null)
			{
				result.SetError($"未找到运控卡实例: {cardGuid}");
				return false;
			}
			motionCard = motionCardTup.MotionControl;
			return true;
		}

		public Guid LockAxisOrFail(GFBaseTypeParamValueList cmdParam, GFBaseTypeParamValueList result, IMotionControl motionCard, out bool locked)
		{
			locked = false;
			if (!TryGetAxisIndex(cmdParam, out int axisIndex))
			{
				result.SetError("缺少参数AxisIndex");
				return Guid.Empty;
			}

			TryGetAxisLockTimeout(cmdParam, out int timeout);
			try
			{
				LockAxisCommandResult lockAxisCommandResult = (LockAxisCommandResult)motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.LockAxis, new LockAxisCommandParam(axisIndex, 3000));
				Guid axisGuid = lockAxisCommandResult.AxisGuid;
				locked = true;
				return axisGuid;
			}
			catch (Exception ex)
			{
				result.SetError($"轴锁定失败: {ex.Message}");
				return Guid.Empty;
			}
		}

		public void ExecuteWithAxisLock(GFBaseTypeParamValueList cmdParam, GFBaseTypeParamValueList result, IMotionControl card, Action<Guid> action)
		{
			bool locked;
			Guid axisGuid = LockAxisOrFail(cmdParam, result, card, out locked);
			if (!locked)
				return;

			try
			{
				action(axisGuid);
			}
			finally
			{
				card.ExecCmd(MotionControlCategoryBaseCmdIds.UnLockAxis, new UnLockAxisCommandParam(axisGuid));
			}
		}



		private void initData()
		{
			EletronicFactoryParameters? factoryParams = _virtualRTOSDevCtlModuleCfgData.EletronicFactoryParameters;
			if (factoryParams == null)
			{
				return;
			}
			if (factoryParams.MotionControlCardInformations == null || factoryParams.MotionControlCardInformations.Count == 0)
			{
				return;
			}
			initMotionCard(factoryParams);
			initVision();
			buildRuntimeAliasMaps(factoryParams);
			resetAllAxisAlarmAndEnableCore();
		}

		private void initMotionCard(EletronicFactoryParameters factoryParams)
		{
			motionCardDict.Clear();
			foreach (MotionControlCardInformations card in factoryParams.MotionControlCardInformations)
			{
				if (card == null || card.MotionCardID == Guid.Empty)
				{
					continue;
				}
				IMotionControl motionCard = MotionControlPluginMng.CreateMotionControl(card.MotionControlID, out MotionControlCategoryID[] supportMotionControlCategoryID);
				if (card.MotionControlFactoryParameters != null)
				{
					motionCard.ExecCmd(MotionControlCategoryBaseCmdIds.SetFactoryParameters, new SetFactoryParametersCmdParam(card.MotionControlFactoryParameters));
				}

				// 轴驱动高级参数（平台不解析，按轴下发给驱动；驱动在初始化时应用）
				if (_virtualRTOSDevCtlModuleCfgData.AxisInformations != null &&
					_virtualRTOSDevCtlModuleCfgData.AxisInformations.Length > 0)
				{
					foreach (AxisInformation axisInfo in _virtualRTOSDevCtlModuleCfgData.AxisInformations)
					{
						if (axisInfo.MotionCardGuid != card.MotionCardID)
						{
							continue;
						}
						if (axisInfo.AxisDriverCfgInfo == null || axisInfo.AxisDriverCfgInfo.Length == 0)
						{
							continue;
						}
						motionCard.SetAxisCfgInfo(axisInfo.AxisNo, axisInfo.AxisDriverCfgInfo);
					}
				}

				int ret = motionCard.IniMotionCard(0, card.MotionCardCfgInfo);
				if (ret != 0)
				{
					LogFileWiteManager.WriteErrorLog($"运控卡初始化失败，运控卡类型ID：{card.MotionControlID}，运控卡名称:{card.MotionCardName}");
					throw new InvalidOperationException(string.Format("运控卡初始化失败", card.MotionControlID, card.MotionCardName, ret));
				}
				motionCard.PositionChanged += motionCard_PositionChanged;
				motionCardDict.Add(card.MotionCardID, (motionCard, supportMotionControlCategoryID));
			}
		}

		private void initVision()
		{
			if (_virtualRTOSDevCtlModuleCfgData.VisionInformations == null ||
				_virtualRTOSDevCtlModuleCfgData.VisionInformations.Count == 0)
				return;
			foreach (VisionFactoryParameter visionFactoryParameter in _virtualRTOSDevCtlModuleCfgData.VisionInformations)
			{
				if (visionFactoryParameter.VisionInfomation != null)
				{
					IVisionDriver iVisionDriver = VisionPluginManager.CreateVisionDriver(visionFactoryParameter.VisionInfomation.VisionDriverGuid);
					iVisionDriver.Init(visionFactoryParameter.VisionConfigInfo);
					visionInstanceDic.TryAdd(visionFactoryParameter.VisionInfomation.VisionGuid, iVisionDriver);
				}
			}
		}

		/// <summary>
		/// 构建轴别名和IO别名到配置对象的运行时映射表。
		/// </summary>
		/// <param name="factoryParams">工厂配置参数对象。</param>
		private void buildRuntimeAliasMaps(EletronicFactoryParameters factoryParams)
		{
			axisAliasToAxisInfoByCardGuid.Clear();
			ioAliasToIoInfoByCardGuid.Clear();

			foreach (MotionControlCardInformations card in factoryParams.MotionControlCardInformations)
			{
				if (card == null || card.MotionCardID == Guid.Empty)
				{
					continue;
				}
				Guid cardGuid = card.MotionCardID;

				Dictionary<string, AxisInformation> axisMap;
				if (!axisAliasToAxisInfoByCardGuid.TryGetValue(cardGuid, out axisMap))
				{
					axisMap = new Dictionary<string, AxisInformation>(StringComparer.OrdinalIgnoreCase);
					axisAliasToAxisInfoByCardGuid[cardGuid] = axisMap;
				}

				Dictionary<string, IOStateInformation> ioMap;
				if (!ioAliasToIoInfoByCardGuid.TryGetValue(cardGuid, out ioMap))
				{
					ioMap = new Dictionary<string, IOStateInformation>(StringComparer.OrdinalIgnoreCase);
					ioAliasToIoInfoByCardGuid[cardGuid] = ioMap;
				}

				AxisInformation[] axisInformations = _virtualRTOSDevCtlModuleCfgData.AxisInformations;

				// 轴别名：AxisInformation.AxisName -> AxisInformation
				if (axisInformations != null)
				{
					foreach (var axis in axisInformations)
					{
						if (axis == null)
							continue;
						if (string.IsNullOrWhiteSpace(axis.AxisName))
							continue;
						axisMap[axis.AxisName] = axis; // 同一别名覆盖（保留全部属性）
					}
				}

				var ioStateInformations = _virtualRTOSDevCtlModuleCfgData.IOStateInformations;
				// IO别名：IOStateInformation.IOName -> IOStateInformation（保留全部属性；通道号按需从ChannelId解析）
				if (ioStateInformations != null)
				{
					foreach (var io in ioStateInformations)
					{
						if (io == null)
							continue;
						if (string.IsNullOrWhiteSpace(io.IOName))
							continue;
						ioMap[io.IOName] = io; // 同一别名覆盖（保留全部属性）
					}
				}
			}
		}

		/// <summary>
		/// 上电并使所有运控卡的所有轴「清除报警 + 使能」。
		/// 步骤与 AfterInit 完全一致：
		/// 1) 写入上电IO并等待配置的上电时间（未配置上电IO时跳过）；
		/// 2) 逐卡逐轴：锁轴 → 清除轴报警 → 下使能 → 上使能 → 解锁轴。
		/// 急停松开后由总机械模组通过 ResetAllAxisAlarmAndEnable 普通方法调用。
		/// </summary>
		private void resetAllAxisAlarmAndEnableCore()
		{
			if (_virtualRTOSDevCtlModuleCfgData.PowerIOStateGuid != Guid.Empty)
			{
				IStateReadWrite baseStateIO = CreateStateIoInstance(_virtualRTOSDevCtlModuleCfgData.PowerIOStateGuid);
				baseStateIO.Write(true);
				Thread.Sleep(_virtualRTOSDevCtlModuleCfgData.PowerTime);
			}
			foreach (var card in motionCardDict)
			{
				for (int i = 0; i < card.Value.MotionControl.SupportAxisNum; i++)
				{
					LockAxisCommandResult lockAxisCommandResult = (LockAxisCommandResult)card.Value.MotionControl.ExecCmd(MotionControlCategoryBaseCmdIds.LockAxis, new LockAxisCommandParam(i, 3000));
					Guid guid = lockAxisCommandResult.AxisGuid;
					card.Value.MotionControl.ExecCmd(MotionControlCategoryBaseCmdIds.ClearAxisAlarm, new ClearAxisAlarmCommandParam(guid));
					card.Value.MotionControl.ExecCmd(MotionControlCategoryBaseCmdIds.AxisEnabled, new AxisEnabledCommandParam(i, false));
					card.Value.MotionControl.ExecCmd(MotionControlCategoryBaseCmdIds.AxisEnabled, new AxisEnabledCommandParam(i, true));
					card.Value.MotionControl.ExecCmd(MotionControlCategoryBaseCmdIds.UnLockAxis, new UnLockAxisCommandParam(guid));
				}
			}
		}

		/// <summary>
		/// 根据运控卡GUID和通道号实时创建状态IO实例。
		/// </summary>
		/// <param name="ioGuid">逻辑IO</param>
		/// <returns>实时创建的状态IO实例。</returns>
		public IStateReadWrite CreateStateIoInstance(Guid ioGuid)
		{
			if (_virtualRTOSDevCtlModuleCfgData?.IOStateInformations == null)
			{
				throw new InvalidOperationException("未配置IO状态量信息");
			}

			IOStateInformation ioInfo = _virtualRTOSDevCtlModuleCfgData.IOStateInformations.FirstOrDefault(x => x != null && x.IOGuid == ioGuid);
			if (ioInfo == null)
			{
				throw new InvalidOperationException(string.Format("未找到对应IOGUID的IO状态量信息：", ioGuid));
			}

			Guid cardGuid = ioInfo.DeviceGuid;
			string channelId = ioInfo.ChannelId;
			if (!motionCardDict.TryGetValue(cardGuid, out var motionCard) || motionCard.MotionControl == null)
			{
				// 实现思路：实时创建状态IO实例前先校验运控卡实例是否存在，避免在运行期读写状态量时出现隐蔽空引用。
				throw new InvalidOperationException(string.Format("未找到所属运控卡实例：", cardGuid));
			}

			if (string.IsNullOrWhiteSpace(channelId))
			{
				// 实现思路：通道号仍然走统一资源化校验，保证按需创建和原有异常出口一致。
				throw new InvalidOperationException(string.Format("IO状态量未配置通道号：", ioInfo.IOName));
			}

			IStateReadWrite iStateReadWrite = StateReadWriteFactory.CreateMotionState(channelId, motionCard.MotionControl);
			//iStateReadWrite.Init(JsonObjConvert.ToJSonBytes(new IOStateInitParameters
			//{
			//	deviceID = cardGuid.ToString(),
			//	channelID = channelId,
			//	deviceGuid = cardGuid,
			//}));
			iStateReadWrite.Init(null);
			//ioStateDict.TryAdd(ioGuid, iStateReadWrite);
			return iStateReadWrite;
		}

		public IStateReadWrite CreateStateIoInstance(Guid cardGuid, string channelId, string deviceId = "0")
		{
			if (!motionCardDict.TryGetValue(cardGuid, out var motionCard) || motionCard.MotionControl == null)
			{
				// 实现思路：实时创建状态IO实例前先校验运控卡实例是否存在，避免在运行期读写状态量时出现隐蔽空引用。
				throw new InvalidOperationException(string.Format("未找到所属运控卡实例：", cardGuid));
			}

			if (string.IsNullOrWhiteSpace(channelId))
			{
				// 实现思路：通道号仍然走统一资源化校验，保证按需创建和原有异常出口一致。
				throw new InvalidOperationException(string.Format("未指定通道号"));
			}

			IStateReadWrite stateIo = StateReadWriteFactory.CreateMotionState(channelId, motionCard.MotionControl);
			//stateIo.Init(JsonObjConvert.ToJSonBytes(new IOStateInitParameters
			//{
			//	deviceID = deviceId,
			//	channelID = channelId,
			//	deviceGuid = cardGuid,
			//}));
			stateIo.Init(null);
			return stateIo;
		}

		private void motionCard_PositionChanged(object sender, AxisPositionChangedEventArgs e)
		{
			if (e.NewPosition == null || e.NewPosition.Count == 0)
				return;
			if (_virtualRTOSDevCtlModuleCfgData.AxisInformations != null &&
				_virtualRTOSDevCtlModuleCfgData.AxisInformations.Length > 0)
			{
				List<LogicAxisesConstantValues> logicAxisesConstantValues = new List<LogicAxisesConstantValues>();
				foreach (AxisInformation axisInfo in _virtualRTOSDevCtlModuleCfgData.AxisInformations)
				{
					if (axisInfo.MotionCardGuid == Guid.Empty)
					{
						continue;
					}
					if (axisInfo.AxisDriverCfgInfo == null || axisInfo.AxisDriverCfgInfo.Length == 0)
					{
						continue;
					}
					if (e.NewPosition.TryGetValue(axisInfo.AxisNo, out double position))
					{
						LogicAxisesConstantValues logicAxisesConstantValue = new LogicAxisesConstantValues()
						{
							Axis = axisInfo.AxisGuid,
							PositionValue = position
						};
						logicAxisesConstantValues.Add(logicAxisesConstantValue);
					}
				}
				if (logicAxisesConstantValues.Count > 0)
				{
					var eventArgs = new LogicAxisesPositionChangedEventArgs(logicAxisesConstantValues.ToArray());
					_positionChanged?.Invoke(sender, eventArgs);
				}
			}
		}

		private CommandResponseBase resetAllAxisAlarmAndEnable_SvrInnerCommandExec(CommandKindID commandID, CommandParamBase cmdParam)
		{
			ResetAllAxisAlarmAndEnableResponse response = new ResetAllAxisAlarmAndEnableResponse();
			try
			{
				resetAllAxisAlarmAndEnableCore();
				response.Success = true;
			}
			catch (Exception ex)
			{
				response.Success = false;
				response.ErrorMsg = ex.Message;
			}
			return response;
		}

		#region 内部类型


		/// <summary>
		/// 设备控制指令回调接口实现
		/// </summary>
		private class DevControlCmdCallBack : IDevControlCmdCallBack
		{
			private VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor;
			/// <summary>
			/// 创建 DevControlCmdCallBack 新实例
			/// </summary>
			public DevControlCmdCallBack(VirtualRTOSDevControlCmdExecutor virtualRTOSDevControlCmdExecutor)
			{
				this.virtualRTOSDevControlCmdExecutor = virtualRTOSDevControlCmdExecutor;
			}

			/// <summary>
			/// 通过逻辑轴找到物理轴
			/// </summary>
			/// <param name="logicAxises">逻辑轴</param>
			/// <param name="iMotionControl">逻辑轴对应的运控卡驱动接口实例</param>
			/// <param name="supportMotionControlCategoryIDs">运控卡驱动支持的运控卡分类ID列表</param>
			/// <returns>物理轴</returns>
			int IDevControlCmdCallBack.GetPhysicalAxisByLogicAxises(Guid logicAxises, out IMotionControl iMotionControl, out MotionControlCategoryID[] supportMotionControlCategoryIDs)
			{
				return virtualRTOSDevControlCmdExecutor.GetPhysicalAxisByLogicAxises(logicAxises, out iMotionControl, out supportMotionControlCategoryIDs);
			}

			IStateReadWrite IDevControlCmdCallBack.GetStateReadWrite(Guid logicIO)
			{
				return virtualRTOSDevControlCmdExecutor.CreateStateIoInstance(logicIO);
			}

			IVisionDriver IDevControlCmdCallBack.GetVisionDriver(Guid logicVision)
			{
				if (virtualRTOSDevControlCmdExecutor.visionInstanceDic.TryGetValue(logicVision, out IVisionDriver iVisionDriver))
				{
					return iVisionDriver;
				}
				throw new Exception($"未找到{logicVision}对应的视觉驱动实例");
			}

			/// <summary>
			/// 执行设备控制指令（转发到设备控制模块执行代理）
			/// </summary>
			/// <param name="subMMAlias">执行指令的子机械模组实例别名</param>
			/// <param name="devCtlModuleInstID">设备控制模块实例ID</param>
			/// <param name="cmdID">指令ID</param>
			/// <param name="cmdParam">指令参数</param>
			/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
			/// <returns>指令响应</returns>
			DevControlCmd_Response_Base IDevControlCmdCallBack.ExecDevCtlCmd(SubMMAlias subMMAlias, string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime)
			{
				return virtualRTOSDevControlCmdExecutor._callBack.ExecDevCtlCmd(subMMAlias, devCtlModuleInstID, cmdID, cmdParam, maxWaitTime);
			}
		}

		#endregion
	}

	/// <summary>
	/// 设备控制指令执行回调接口
	/// </summary>
	internal class VirtualRTOSDevControlCmdExecutorCallBack : IDevControlCmdExecutorCallBack
	{
		DevControlCmd_Response_Base IDevControlCmdExecutorCallBack.ExecDevCtlCmd(SubMMAlias subMMAlias, string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime)
		{
			return DevControlCmdExecutorProxy.ExecDevCtlCmd(subMMAlias, devCtlModuleInstID, cmdID, cmdParam, maxWaitTime);
		}

	}
}
