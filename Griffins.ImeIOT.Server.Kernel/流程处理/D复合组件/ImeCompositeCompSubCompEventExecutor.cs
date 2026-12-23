using Griffins.WorkFlow;
using System;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合组件所包含的子机械模组的事件执行对象
    /// </summary>
    internal class ImeCompositeCompSubCompEventExecutor : IDisposable
    {
        private IWorkFlowCallBackBase workFlowExecCallBack;
        private FuncExecFlowDescData imeCompMMExecDescData;
        private GfFuncExecWorkflowExecutor funcExecWorkflowExecutor;

        public ImeCompositeCompSubCompEventExecutor(IWorkFlowCallBackBase workFlowExecCallBack, FuncExecFlowDescData imeCompMMExecDescData, GFParamDefInfoList inputParamObjPropes)
        {
            this.workFlowExecCallBack = workFlowExecCallBack;
            this.imeCompMMExecDescData = imeCompMMExecDescData;
            this.funcExecWorkflowExecutor = GfFuncExecWorkflowExecutor.Create_SubMM(imeCompMMExecDescData, this.workFlowExecCallBack, string.Empty);
        }

        /// <summary>
        ///  同步执行
        /// </summary>
        /// <param name="inputParam">输入事件参数（Json字符串）</param>
        public GFBaseTypeParamValueList Exec(GFBaseTypeParamValueList inputParam)
        {
            return funcExecWorkflowExecutor.Run(inputParam);
        }

        /// <summary>
        ///  异步执行
        /// </summary>
        /// <param name="inputParam">输入事件参数（Json字符串）</param>
        public void AsynExec(GFBaseTypeParamValueList inputParam)
        {
            Task<GFBaseTypeParamValueList> task = funcExecWorkflowExecutor.RunAsync(inputParam);
        }

        /// <summary>
        /// 释放
        /// </summary>
        public void Dispose()
        {
            this.funcExecWorkflowExecutor?.Dispose();

        }
    }
}
