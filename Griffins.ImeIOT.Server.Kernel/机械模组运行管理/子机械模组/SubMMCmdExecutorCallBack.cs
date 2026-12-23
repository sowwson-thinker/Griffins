using Griffins.ApplicServ.NorthIntf;
using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal class SubMMCmdExecutorCallBack : ImeCmdExecutorCallBack, ISubMMCmdExecutorCallBack, IDisposable
    {
        private SubMMModel subMMModel;
        private SubMMAlias alias;
        private string branchID;
        private string instanceName;
        private ImeMMBelongKind belongKind;
        private int[] mtNoes;
        private Guid[] _logicAxises;
		/// <summary>
		/// 逻辑轴位置变化事件
		/// </summary>
		event EventHandler<LogicAxisesPositionChangedEventArgs> positionChanged;

		public SubMMCmdExecutorCallBack(SubMMModel subMMModel, SubMMAlias alias, string branchID, string instanceName, ImeMMBelongKind belongKind, int[] mtNoes)
        {
            this.subMMModel = subMMModel;
            this.alias = alias;
            this.branchID = branchID;
            this.instanceName = instanceName;
            this.belongKind = belongKind;
            this.mtNoes = mtNoes;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="logicAxises">子机械模组实例绑定的逻辑轴列表</param>
        void ISubMMCmdExecutorCallBack.Init(Guid[] logicAxises)
        {
            _logicAxises = logicAxises;
            TrajectoryCollisionCheckersMng.SetSubMMWithLogicAxisesBind(this.alias, logicAxises);
			DevControlCmdExecutorProxy.PositionChanged += devControlCmdExecutorProxy_PositionChanged;
		}

        private void devControlCmdExecutorProxy_PositionChanged(object sender, LogicAxisesPositionChangedEventArgs e)
        {
            if (_logicAxises == null || _logicAxises.Length == 0)
                return;
            List<LogicAxisesConstantValues> newPositions = new List<LogicAxisesConstantValues>();
            foreach (Guid logicAxise in _logicAxises)
            {
                foreach (LogicAxisesConstantValues logicAxisesConstantValues in e.NewPosition)
                {
                    if (logicAxisesConstantValues.Axis == logicAxise)
                    {
                        newPositions.Add(logicAxisesConstantValues);
                    }
                }
            }
            LogicAxisesPositionChangedEventArgs args = new LogicAxisesPositionChangedEventArgs(newPositions.ToArray());
            positionChanged?.Invoke(sender, args);
        }

		///<summary>
		/// 子机械模组型号
		/// </summary>
		SubMMModel ISubMMCmdExecutorCallBack.SubMMModel
        {
            get { return this.subMMModel; }
        }
        /// <summary>
        /// 子机械模组实例别名
        /// </summary>
        SubMMAlias ISubMMCmdExecutorCallBack.Alias
        {
            get { return this.alias; }
        }
        /// <summary>
        /// 子机械模组实例名称
        /// </summary>
        string ISubMMCmdExecutorCallBack.InstanceName
        {
            get { return this.instanceName; }
        }

        /// <summary>
        /// 当前设备运行模式
        /// </summary>
        ImeRunMode ISubMMCmdExecutorCallBack.CurImeRunMode
        {
            get
            {
                return ImeRunModeMng.CurRunMode;
            }
        }
        /// <summary>
        /// 获取出厂配置参数
        /// </summary>
        /// <returns>出厂配置参数，null表示缺省值</returns>
        byte[] ISubMMCmdExecutorCallBack.GetFactoryCfgInfo()
        {
            return ImeConfigDataManager.FactoryConfigData.GetSubMMCfgInfo(this.alias);
        }
        /// <summary>
        /// 写当前配方参数
        /// </summary>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        void ISubMMCmdExecutorCallBack.WritePFCfgInfo(byte[] pfCfgInfo)
        {
            if (belongKind == ImeMMBelongKind.PrivateMT)
            {
                FormulaNumber formulaNumber = ImeIOTKernel.IImeIOTKernelCallBack.GetCurFormulaNumber(mtNoes[0]);
                ImeConfigDataManager.WriteSubMMPFCfgInfo(formulaNumber, this.alias, pfCfgInfo);
            }
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList ISubMMCmdExecutorCallBack.ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
        }

        /// <summary>
        /// 异步执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> ISubMMCmdExecutorCallBack.AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFParamValueList ISubMMCmdExecutorCallBack.ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
        {
            return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFParamValueList> ISubMMCmdExecutorCallBack.AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
        {
            return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
        }


        private ImeSemiNativeSubMMWorkFlowExecutor _workFlowExecutor = null;
        private ImeSemiNativeSubMMWorkFlowExecutor workFlowExecutor
        {
            get
            {
                if (_workFlowExecutor == null)
                {
                    _workFlowExecutor = new ImeSemiNativeSubMMWorkFlowExecutor(this.subMMModel, this.branchID, this.alias);
                }
                return _workFlowExecutor;
            }
        }
        /// <summary>
        /// 执行流程（只是对半原生机械模组有效，否则会报异常）
        /// </summary>
        /// <param name="flowID">流程ID</param>
        /// <param name="param">流程参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList ISubMMCmdExecutorCallBack.ExecFlow(string flowID, GFBaseTypeParamValueList param)
        {
            return workFlowExecutor.Run(flowID, param);
        }

        /// <summary>
        /// 异步执行流程（只是对半原生机械模组有效，否则会报异常）
        /// </summary>
        /// <param name="flowID">流程ID</param>
        /// <param name="param">流程参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> ISubMMCmdExecutorCallBack.AsynExecFlow(string flowID, GFBaseTypeParamValueList param)
        {
            return workFlowExecutor.AsynRun(flowID, param);
        }

        void ISubMMCmdExecutorCallBack.SendToMapTmlStateChanged(string param)
        {
            InformInfo_StatusChanged informInfo_StatusChanged = new InformInfo_StatusChanged(this.alias.ToString(), this.instanceName, ImeIOTConst.CompType_SubMMStr, param);
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
            iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_StatusChanged.InfoKindID, "", informInfo_StatusChanged.ToJson());
        }

        /// <summary>
        /// 获取当前子机械模组实例相关的防撞接口实例列表
        /// </summary>
        /// <returns>当前子机械模组实例相关的防撞接口实例列表</returns>
        List<ITrajectoryCollisionChecker> ISubMMCmdExecutorCallBack.GetTrajectoryCollisionCheckers()
        {
            return TrajectoryCollisionCheckersMng.GetTrajectoryCollisionCheckers(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.FoolProofObjDatas, this.alias);
        }

        /// <summary>
        /// 获取当前子机械模组实例相关的子机械部件实例轮廓信息列表
        /// </summary>
        /// <returns>子机械部件实例轮廓信息列表</returns>
        SubMechCompContourInfoList ISubMMCmdExecutorCallBack.GetSubMechCompContourInfos()
        {
            return TrajectoryCollisionCheckersMng.GetSubMechCompContourInfos(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.FoolProofObjDatas, this.alias);
        }

        /// <summary>
        /// 获取标定项别名对应的的标定方式
        /// </summary>
        /// <param name="calibrationAlias">标定项别名</param>
        /// <returns>标定方式</returns>
        CalibrationMethod ISubMMCmdExecutorCallBack.GetCalibrationMethod(CalibrationAlias calibrationAlias)
        {
            if (calibrationAlias == CalibrationAlias.Unknown || string.IsNullOrWhiteSpace(calibrationAlias.ToString()))
            {
                return CalibrationMethod.Unknown;
            }
            return ImeIOTKernel.IImeIOTKernelCallBack.GetCalibrationItemBase(this.alias, calibrationAlias)?.Method ?? CalibrationMethod.Unknown;
        }

		/// <summary>
		/// 获取标定项标定结果
		/// </summary>
		/// <param name="calibrationAlias">标定项别名</param>
		/// <returns>标定结果</returns>
		byte[] ISubMMCmdExecutorCallBack.GetCalibrationItemResult(CalibrationAlias calibrationAlias)
        {
            if (calibrationAlias == CalibrationAlias.Unknown || string.IsNullOrWhiteSpace(calibrationAlias.ToString()))
            {
                return null;
            }
            return InspCalibJobResultCache.GetCalibrationItemResult(this.alias, calibrationAlias);
		}

        /// <summary>
        /// 执行设备控制指令
        /// </summary>
        /// <param name="devCtlModuleInstID">设备控制模块实例ID</param>
        /// <param name="cmdID">指令ID</param>
        /// <param name="cmdParam">指令参数</param>
        /// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
        /// <returns>指令响应</returns>
        DevControlCmd_Response_Base ISubMMCmdExecutorCallBack.ExecDevCtlCmd(string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime)
        {
            return DevControlCmdExecutorProxy.ExecDevCtlCmd(this.alias, devCtlModuleInstID, cmdID, cmdParam, maxWaitTime);
        }

		/// <summary>
		/// 逻辑轴位置变化事件
		/// </summary>
		event EventHandler<LogicAxisesPositionChangedEventArgs> ISubMMCmdExecutorCallBack.PositionChanged
		{
            add 
            {
                positionChanged += value;
			}
            remove 
            {
                positionChanged -= value;

			}
        }

		/// <summary>
		/// 释放
		/// </summary>
		public void Dispose()
        {
            if (_workFlowExecutor != null)
            {
                _workFlowExecutor.Dispose();
            }
			DevControlCmdExecutorProxy.PositionChanged -= devControlCmdExecutorProxy_PositionChanged;
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="maxWaitingTime">超时时间</param>
		/// <param name="cancellationToken">取消Token</param>
		protected override void _ShowControlPanel(string viewID, int maxWaitingTime, CancellationToken cancellationToken = default)
        {
            ClientShowDlgManager.ShowControlPanel_SubMM(viewID, this.subMMModel, this.alias, this.instanceName,false, maxWaitingTime, cancellationToken);
        }

        /// <summary>
        /// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
        /// </summary>
        /// <param name="viewID">控制面板界面ID</param>
        protected override void _ShowControlPanelAsync(string viewID)
        {
            ClientShowDlgManager.ShowControlPanel_SubMMAsync(viewID, this.subMMModel, this.alias, this.instanceName, false);
        }		
	}
}
