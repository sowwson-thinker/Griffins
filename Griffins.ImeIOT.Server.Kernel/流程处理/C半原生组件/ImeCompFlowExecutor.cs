using Griffins.WorkFlow;
using System;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 半原生组件流程执行对象
    /// </summary>
    internal class ImeCompFlowExecutor : IDisposable
    {
        private IWorkFlowCallBackBase workFlowExecCallBack;
        private ImeCompFlowExecInfo imeCompFlowExecInfo;
        private GfFuncExecWorkflowExecutor funcExecWorkflowExecutor;

        public ImeCompFlowExecutor(ImeCompKind imeCompKind, string alias, IWorkFlowCallBackBase workFlowExecCallBack, ImeCompFlowExecInfo imeCompFlowExecInfo)
        {
            this.workFlowExecCallBack = workFlowExecCallBack;
            this.imeCompFlowExecInfo = imeCompFlowExecInfo;
            if (imeCompKind == ImeCompKind.MM)
                this.funcExecWorkflowExecutor = GfFuncExecWorkflowExecutor.Create_MM(imeCompFlowExecInfo.ExecDescData, this.workFlowExecCallBack, alias);
            else
                this.funcExecWorkflowExecutor = GfFuncExecWorkflowExecutor.Create_SubMM(imeCompFlowExecInfo.ExecDescData, this.workFlowExecCallBack, alias);
        }

        /// <summary>
        /// 异步执行工作流
        /// </summary>
        /// <param name="param">输入参数</param>
        /// <returns>返回结果</returns>
        public Task<GFBaseTypeParamValueList> AsyncRun(GFBaseTypeParamValueList param)
        {
            return funcExecWorkflowExecutor.RunAsync(param);
        }

        /// <summary>
        /// 执行工作流
        /// </summary>
        /// <param name="param">输入参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList Run(GFBaseTypeParamValueList param)
        {
            return funcExecWorkflowExecutor.Run(param);
        }

        /// <summary>
        /// 释放
        /// </summary>
        public void Dispose()
        {
            this.funcExecWorkflowExecutor.Dispose();
        }
    }
}
