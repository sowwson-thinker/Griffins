using Griffins.WorkFlow;
using Griffins.WorkFlow.Executor;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 高飞功能执行工作流执行对象
    /// </summary>
    public class GfFuncExecWorkflowExecutor
    {
        private bool _disposed;
        /// <summary>
        /// 工作流执行实例ID
        /// </summary>
        private readonly string _instanceId;
        /// <summary>
        ///  创建执行机械模组的GfFuncExecWorkflowExecutor对象实例
        /// </summary>
        /// <param name="funcExecFlowDescData">功能执行流程描述数据</param>
        /// <param name="callBack">工作流执行回调接口</param>
        /// <param name="alais">机械模组实例别名</param>
        /// <returns>执行机械模组的GfFuncExecWorkflowExecutor对象实例</returns>
        public static GfFuncExecWorkflowExecutor Create_MM(FuncExecFlowDescData funcExecFlowDescData, IWorkFlowCallBackBase callBack, string alais)
        {
            return new GfFuncExecWorkflowExecutor(funcExecFlowDescData, callBack, ImeCompKind.MM, alais);
        }

		/// <summary>
		///  创建执行子机械模组的GfFuncExecWorkflowExecutor对象实例
		/// </summary>
		/// <param name="funcExecFlowDescData">功能执行流程描述数据</param>
		/// <param name="callBack">工作流执行回调接口</param>
		/// <param name="alais">子机械模组实例别名</param>
		/// <returns>执行子机械模组的GfFuncExecWorkflowExecutor对象实例</returns>
		public static GfFuncExecWorkflowExecutor Create_SubMM(FuncExecFlowDescData funcExecFlowDescData, IWorkFlowCallBackBase callBack,string alais)
        {
            return new GfFuncExecWorkflowExecutor(funcExecFlowDescData, callBack, ImeCompKind.SubMM, alais);
        }


        /// <summary>
        /// 创建 GfFuncExecWorkflowExecutor 新实例
        /// </summary>
        /// <param name="funcExecFlowDescData">功能执行流程描述数据</param>
        /// <param name="callBack">工作流执行回调接口</param>
        /// <param name="compKind">模组种类</param>
        /// <param name="alias">实例别名</param>
        public GfFuncExecWorkflowExecutor(FuncExecFlowDescData funcExecFlowDescData, IWorkFlowCallBackBase callBack, ImeCompKind compKind, string alias)
        {
            GfWorkflowDefModel workflowDefModel = funcExecFlowDescData.ToGfWorkflowDefModel(compKind, alias);
            workflowDefModel.Outputs.Add(new GfWfOutputDef
            {
                ID = FuncExecFlowDescData.OutputName_ExpResult,
                DisplayName = "脚本执行结果",
            });
            _instanceId = GfWorkflowExecutorFactory.CreateGfWorkflowExecutor(workflowDefModel, callBack);
        }

        /// <summary>
        /// 执行工作流
        /// </summary>
        /// <param name="input">工作流输入参数字典</param>
        /// <param name="timeout">执行等待时间</param>
        /// <returns>工作流执行结果</returns>
        public GFBaseTypeParamValueList Run(GFBaseTypeParamValueList input = null, TimeSpan? timeout = null)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(GfFuncExecWorkflowExecutor));

            GfWfOutputValueDict outputes = GfWorkflowExecutorFactory.Run(this._instanceId, toGfWfInputValueDict(input), timeout);
            return toGfFuncExecParamValueDict(outputes);
        }

        /// <summary>
        /// 异步执行工作流
        /// </summary>
        /// <param name="input">工作流输入参数字典</param>
        /// <param name="timeout">执行等待时间</param>
        /// <returns>工作流执行结果</returns>
        public async Task<GFBaseTypeParamValueList> RunAsync(GFBaseTypeParamValueList input = null, TimeSpan? timeout = null)
        {
            return await RunAsync(input, timeout, CancellationToken.None);
        }
        /// <summary>
        /// 异步执行工作流
        /// </summary>
        /// <param name="input">工作流输入参数字典</param>
        /// <param name="timeout">执行等待时间</param>
        /// <param name="cancellationToken">取消令牌</param> 
        /// <returns>工作流执行结果</returns>
        public async Task<GFBaseTypeParamValueList> RunAsync(GFBaseTypeParamValueList input, TimeSpan? timeout, CancellationToken cancellationToken)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(GfFuncExecWorkflowExecutor));

            GfWfOutputValueDict outputes = await GfWorkflowExecutorFactory.RunAsync(this._instanceId, toGfWfInputValueDict(input), timeout, cancellationToken);
            return toGfFuncExecParamValueDict(outputes);
        }
        /// <summary>
        /// 立即停止指定工作流实例
        /// </summary>
        public void StopImmediately()
        {
            if (_disposed)
                return;
            GfWorkflowExecutorFactory.StopImmediately(this._instanceId);
        }
        /// <summary>
        ///  释放已注册工作流
        /// </summary>
        /// <returns></returns>
        public bool Dispose()
        {
            if (_disposed)
                return true;

            GfWorkflowExecutorFactory.RemoveGfWorkflowExecutor(this._instanceId);
            _disposed = true;
            return true;
        }

        private GfWfInputValueDict toGfWfInputValueDict(GFBaseTypeParamValueList gfFuncExecParamValues)
        {
            if (gfFuncExecParamValues == null) 
                return null;
            GfWfInputValueDict gfWfInputValueDict = new GfWfInputValueDict();
            foreach (var item in gfFuncExecParamValues)
                gfWfInputValueDict[item.ID] = item.Value;
            return gfWfInputValueDict;
        }

        private GFBaseTypeParamValueList toGfFuncExecParamValueDict(GfWfOutputValueDict gfWfOutputValueDict)
        {
            if (gfWfOutputValueDict == null)
                return null;
            if (gfWfOutputValueDict.ContainsKey(FuncExecFlowDescData.OutputName_ExpResult))
            {
                GriffinsBaseValue result = gfWfOutputValueDict[FuncExecFlowDescData.OutputName_ExpResult];
                if (result == null) 
                {
                    return null;
                }
                return result.ToObject<GFBaseTypeParamValueList>();
            }
            else
                return null;
        }

    }
}
