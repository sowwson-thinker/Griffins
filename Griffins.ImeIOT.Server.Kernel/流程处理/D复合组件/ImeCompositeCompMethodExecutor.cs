using Griffins.WorkFlow;
using System;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合组件方法执行对象
    /// </summary>
    internal class ImeCompositeCompMethodExecutor : IDisposable
    {
        private IWorkFlowCallBackBase workFlowExecCallBack;
        private ImeCompMethodDefInfo mmMethodDefInfo;
        private ImeCompMethodImplInfo imeCompMMMethodImplInfo;

        private GfFuncExecWorkflowExecutor funcExecWorkflowExecutor;


        public ImeCompositeCompMethodExecutor(IWorkFlowCallBackBase workFlowExecCallBack, ImeCompMethodDefInfo mmMethodDefInfo, ImeCompMethodImplInfo imeCompMMMethodImplInfo)
        {
            this.workFlowExecCallBack = workFlowExecCallBack;
            this.mmMethodDefInfo = mmMethodDefInfo;
            this.imeCompMMMethodImplInfo = imeCompMMMethodImplInfo;

            this.funcExecWorkflowExecutor = GfFuncExecWorkflowExecutor.Create_SubMM(imeCompMMMethodImplInfo.ExecDescData, this.workFlowExecCallBack, string.Empty);
        }

        /// <summary>
        /// 异步执行开始节点机械模组能力方法
        /// </summary>
        /// <param name="param">复合机械模组能力方法参数</param>
        public void AsynExecBeginMethod(GFBaseTypeParamValueList param)
        {
            Task<GFBaseTypeParamValueList> task = funcExecWorkflowExecutor.RunAsync(param);
        }

        /// <summary>
        /// 执行开始节点机械模组能力方法
        /// </summary>
        /// <param name="param">复合机械模组普通方法参数</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        public GFBaseTypeParamValueList ExecBeginMethod(GFBaseTypeParamValueList param)
        {
            return funcExecWorkflowExecutor.Run(param);
        }

        /// <summary>
        /// 释放
        /// </summary>
        public void Dispose()
        {
            this.funcExecWorkflowExecutor?.Dispose();
        }
    }

    /// <summary>
    /// 复合机械模组命令执行对象回调接口
    /// </summary>
    internal interface IImeCompMMCmdExecutorNewCallBack
    {
        /// <summary>
        /// 获取内部别名对应的子机械模组别名
        /// </summary>
        /// <param name="innerAlias"></param>
        /// <returns>内部别名对应的子机械模组别名</returns>
        SubMMAlias GetSubMMAlias(InnerAlias innerAlias);
        /// <summary>
        /// 执行子机械模组能力方法
        /// </summary>
        /// <param name="innerAlias">内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="jsParam">方法参数</param>
        /// <param name="errorMsg">错误信息</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        int ExecSubMM_BscCabilityMethod(InnerAlias innerAlias, string methodID, string jsParam, out string errorMsg);
        /// <summary>
        /// 执行子机械模组普通方法
        /// </summary>
        /// <param name="innerAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="jsParam">方法参数</param>
        /// <param name="objParam">对象方法参数（和方法ID对应的对象类型）</param>
        /// <param name="jsResult">返回结果</param>
        /// <param name="objResult">对象返回结果（和方法ID对应的对象类型）</param>
        /// <param name="errorMsg">错误信息</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        int ExecSubMM_BscNormalMethod(InnerAlias innerAlias, string methodID, string jsParam, object objParam, out string jsResult, out object objResult, out string errorMsg);
        /// <summary>
        ///  触发复合机械模组普通事件
        /// </summary>
        /// <param name="eventKind">事件种类</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        void DoOnReceiveMMNormalEvent(int eventKind, string eventParam);
        /// <summary>
        ///  触发复合机械模组能力事件
        /// </summary>
        /// <param name="eventID">能力事件ID</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        void DoOnReceiveImeCabilityEvent(string eventID, string eventParam);
        /// <summary>
        ///  触发复合机械模组告警事件
        /// </summary>
        /// <param name="eventID">告警事件ID</param>
        /// <param name="alarmKind">告警种类</param>
        /// <param name="raiseTime">发生时间</param>
        void DoAlarmEvent(int eventID, int alarmKind, DateTime raiseTime);
        /// <summary>
        /// 获取指定的子机械模组能力方法的定义信息
        /// </summary>
        /// <param name="innerAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <returns>指定的子机械模组能力方法的定义信息</returns>
        ImeCompMethodDefInfo GetSubMM_BscMethodDefInfo(InnerAlias innerAlias, string methodID);
        /// <summary>
        /// 获取指定的子机械模组能力事件的定义信息
        /// </summary>
        /// <param name="innerAlias">机械模组实例别名</param>
        /// <param name="eventID">事件ID</param>
        /// <returns>指定的子机械模组能力事件的定义信息</returns>
        ImeCompEventDefInfo GetSubMM_BscEventDefInfo(InnerAlias innerAlias, string eventID);
        /// <summary>
        /// 获取当前复合机械模组指定能力方法的定义信息
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <returns>当前复合机械模组指定能力方法的定义信息</returns>
        ImeCompMethodDefInfo GetMMCabilityMethodDefInfo(string methodID);
        /// <summary>
        /// 获取当前复合机械模组指定普通方法的定义信息
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <returns>当前复合机械模组指定普通方法的定义信息</returns>
        ImeCompMethodDefInfo GetMMNormalMethodDefInfo(string methodID);
        /// <summary>
        /// 获取当前复合机械模组指定能力事件的定义信息
        /// </summary>
        /// <param name="eventID">事件ID</param>
        /// <returns>当前复合机械模组指定能力事件的定义信息</returns>
        ImeCompEventDefInfo GetImeCabilityEventDefInfo(string eventID);
        /// <summary>
        /// 获取当前复合机械模组指定普通事件的定义信息
        /// </summary>
        /// <param name="eventID">事件ID</param>
        /// <returns>当前复合机械模组指定普通事件的定义信息</returns>
        ImeCompEventDefInfo GetMMNormalEventDefInfo(int eventID);

        /// <summary>
        /// 创建机械模组进程调用对象接口实例
        /// </summary>
        /// <param name="serverKindID">服务种类标识</param>
        /// <param name="serverID">服务对象标识</param>
        /// <returns>机械模组进程调用对象接口实例</returns>
        ISvrObjCallForMMProcessClient CreateSvrObjCallForMMProcess(ServerKindID serverKindID, ServerObjectID serverID);

    }
}
