using Griffins.ApplicServ.NorthIntf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal class MMCmdExecutorCallBack : ImeCmdExecutorCallBack, IMMCmdExecutorCallBack, IDisposable
    {
        private Dictionary<InnerAlias, UsesSubMMData> usesSubMMDataDict;
        private MMNumber mmNumber;
        private MMAlias alias;
        private string branchID;
        private string instanceName;
        private ImeMMBelongKind belongKind;
        private int[] mtNoes;

        public MMCmdExecutorCallBack(MMNumber mmNumber, MMAlias alias, string branchID, string instanceName, ImeMMBelongKind belongKind, int[] mtNoes)
        {
            this.mmNumber = mmNumber;
            this.alias = alias;
            this.branchID = branchID;
            this.instanceName = instanceName;
            this.belongKind = belongKind;
            this.mtNoes = mtNoes;
            fillInnerAliasDict();
        }
        private void fillInnerAliasDict()
        {
            usesSubMMDataDict = new Dictionary<InnerAlias, UsesSubMMData>();
            ImeCapabData_MM imeCapabData_MM = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.alias);
            if (imeCapabData_MM == null)
                return;

            if (imeCapabData_MM.UsesSubMMs != null)
                foreach (var usesSubMMData in imeCapabData_MM.UsesSubMMs)
                    usesSubMMDataDict[usesSubMMData.InnerAlias] = usesSubMMData;
        }

        ///<summary>
        /// 机械模组编号
        /// </summary>
        MMNumber IMMCmdExecutorCallBack.MMNumber
        {
            get { return this.mmNumber; }
        }
        /// <summary>
        /// 机械模组实例别名
        /// </summary>
        MMAlias IMMCmdExecutorCallBack.Alias
        {
            get { return this.alias; }
        }

        /// <summary>
        /// 机械模组实例名称
        /// </summary>
        string IMMCmdExecutorCallBack.InstanceName
        {
            get { return this.instanceName; }
        }

        /// <summary>
        /// 当前设备运行模式
        /// </summary>
        ImeRunMode IMMCmdExecutorCallBack.CurImeRunMode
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
        byte[] IMMCmdExecutorCallBack.GetFactoryCfgInfo()
        {
            return ImeConfigDataManager.FactoryConfigData.GetMMCfgInfo(this.alias);
        }

        /// <summary>
        /// 写当前机械模组配方参数
        /// </summary>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        void IMMCmdExecutorCallBack.WritePFCfgInfo(byte[] pfCfgInfo)
        {
            if (belongKind == ImeMMBelongKind.PrivateMT)
            {
                FormulaNumber formulaNumber = ImeIOTKernel.IImeIOTKernelCallBack.GetCurFormulaNumber(mtNoes[0]);
                ImeConfigDataManager.WriteMMPFCfgInfo(formulaNumber, this.alias, pfCfgInfo);
            }
        }

        /// <summary>
        /// 获取子机械模组实例名称
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <returns>子机械模组实例名称</returns>
        string IMMCmdExecutorCallBack.GetSubMMInstanceName(InnerAlias innerAlias)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            SubMMAlias subMMAlias = usesSubMMDataDict[innerAlias].SubMMAlias;
            return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes()?.Find(subMMAlias)?.InstanceName;
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList IMMCmdExecutorCallBack.ExecSubMMMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            return MMRunMngMain.ExecSubMMMethod(usesSubMMDataDict[innerAlias].SubMMAlias, methodID, param);
        }

        /// <summary>
        /// 异步执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> IMMCmdExecutorCallBack.AsynExecSubMMMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            return MMRunMngMain.AsynExecSubMMMethod(usesSubMMDataDict[innerAlias].SubMMAlias, methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFParamValueList IMMCmdExecutorCallBack.ExecSubMMMethod(InnerAlias innerAlias, string methodID, GFParamValueList param)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            return MMRunMngMain.ExecSubMMMethod(usesSubMMDataDict[innerAlias].SubMMAlias, methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFParamValueList> IMMCmdExecutorCallBack.AsynExecSubMMMethod(InnerAlias innerAlias, string methodID, GFParamValueList param)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            return MMRunMngMain.AsynExecSubMMMethod(usesSubMMDataDict[innerAlias].SubMMAlias, methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <param name="errorMsg">错误信息</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        void IMMCmdExecutorCallBack.ExecSubMMCabilityMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            if (!usesSubMMDataDict.ContainsKey(innerAlias))
                throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
            MMRunMngMain.ExecSubMMCabilityMethod(usesSubMMDataDict[innerAlias].SubMMAlias, methodID, param);
        }

        /// <summary>
        /// 通过子机械模组内部别名得到对应的子机械模组实例别名
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <returns>对应的子机械模组实例别名</returns>
        SubMMAlias IMMCmdExecutorCallBack.GetSubMMAlias(InnerAlias innerAlias)
        {
            if (usesSubMMDataDict.ContainsKey(innerAlias))
                return usesSubMMDataDict[innerAlias].SubMMAlias;
            throw new Exception("该机械模组不存在指定内部别名对应的子机械模组");
        }

        private ImeSemiNativeMMWorkFlowExecutor _workFlowExecutor = null;
        private ImeSemiNativeMMWorkFlowExecutor workFlowExecutor
        {
            get
            {
                if (_workFlowExecutor == null)
                {
                    _workFlowExecutor = new ImeSemiNativeMMWorkFlowExecutor(this.mmNumber, this.branchID, this.alias);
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
        GFBaseTypeParamValueList IMMCmdExecutorCallBack.ExecFlow(string flowID, GFBaseTypeParamValueList param)
        {
            return workFlowExecutor.Run(flowID, param);
        }

        /// <summary>
        /// 异步执行流程（只是对半原生机械模组有效，否则会报异常）
        /// </summary>
        /// <param name="flowID">流程ID</param>
        /// <param name="param">流程参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> IMMCmdExecutorCallBack.AsynExecFlow(string flowID, GFBaseTypeParamValueList param)
        {
            return workFlowExecutor.AsynRun(flowID, param);
        }

        void IMMCmdExecutorCallBack.SendToMapTmlStateChanged(string param)
        {
            InformInfo_StatusChanged informInfo_StatusChanged = new InformInfo_StatusChanged(this.alias.ToString(), this.instanceName, ImeIOTConst.CompType_MMStr, param);
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
            iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_StatusChanged.InfoKindID, "", informInfo_StatusChanged.ToJson());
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
        }

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
		/// <param name="cancellationToken">取消Token</param>
		protected override void _ShowControlPanel(string viewID, int maxWaitingTime, CancellationToken cancellationToken = default)
        {
            ClientShowDlgManager.ShowControlPanel_MM(viewID, this.mmNumber, this.alias, this.instanceName, maxWaitingTime, cancellationToken);
        }

        /// <summary>
        /// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
        /// </summary>
        /// <param name="viewID">控制面板界面ID</param>
        protected override void _ShowControlPanelAsync(string viewID)
        {
            ClientShowDlgManager.ShowControlPanel_MMAsync(viewID, this.mmNumber, this.alias, this.instanceName);
        }
    }
}
