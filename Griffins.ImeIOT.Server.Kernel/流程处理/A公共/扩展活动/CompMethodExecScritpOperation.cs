using Griffins.Scripting;
using Griffins.WorkFlow;
using Griffins.WorkFlow.Forge;
using Griffins.WorkFlow.Forge.Abstractions;
using Griffins.WorkFlow.Forge.Operations;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    ///模组方法执行脚本操作定义
    /// </summary>
    public class CompMethodExecScritpOperation : GfWorkflowOperationBase
    {
        public override string Name => "CompMethodExecScritpOperation";

        /// <summary>
        /// 组件种类
        /// </summary>
        private ImeCompKind _compKind;
        /// <summary>
        /// 组件别名
        /// </summary>
        private string _alias;
        /// <summary>
        /// 是否内部组件
        /// </summary>
        private bool _isInner;
        /// <summary>
        /// 待执行的脚本代码
        /// </summary>
        private string _script;
        /// <summary>
        /// 脚本返回值要求的Griffins基础数据类型，Unknown代表不校验返回类型
        /// </summary>
        private GriffinsBaseDataType _dataType;

        /// <summary>
        /// 获取活动类型
        /// </summary>
        /// <returns>活动类型</returns>
        public override string GetActivityType()
        {
            return "CompMethodExecScritpActivity";
        }

        /// <summary>
        ///  注册
        /// </summary>
        public static void Register()
        {
            WorkflowForgeConverter.CheckRegister<CompMethodExecScritpOperation>(out string _);
        }

        /// <summary>
        ///  创建 CompMethodExecScritpOperation 新实例
        /// </summary>
        public CompMethodExecScritpOperation()
        {
        }

        public override GfWorkflowOperationBase ConvertActivityToOperation(ActivityDefBase activityDef)
        {
            this.ActivityId = activityDef.Id;
            CompMethodExecScritpActivityDef compMethodExecScritpActivityDef = (CompMethodExecScritpActivityDef)activityDef;
            _compKind = compMethodExecScritpActivityDef.CompKind;
            _alias = compMethodExecScritpActivityDef.Alias;
            _isInner = compMethodExecScritpActivityDef.IsInner;
            _script = compMethodExecScritpActivityDef.Script;
            _dataType = compMethodExecScritpActivityDef.DataType;
            return this;
        }

        protected override async Task<(object?, string)> ForgeAsyncCore(object? inputData, IWorkflowFoundry foundry, CancellationToken cancellationToken = default)
        {
            // 如果没有指定脚本，则无需执行任何操作
            if (string.IsNullOrWhiteSpace(_script))
                throw new ArgumentNullException(nameof(_script));

            object workFlowExecCallBack = null;
            if (foundry.WorkflowContext.WorkFlowCallBackBase != null)
                workFlowExecCallBack = foundry.WorkflowContext.WorkFlowCallBackBase;
            if (workFlowExecCallBack == null || !(workFlowExecCallBack is ICompMethodExecCallBack))
                throw new Exception("工作流执行上下文没有设置【组件方法执行】工作流回调接口");

            ICompMethodExecCallBack iCompMethodExecCallBack = (ICompMethodExecCallBack)workFlowExecCallBack;
            var scriptExector = new GfScriptExector<object, CompMethodExecScriptGlobals>(_script);
            var scriptGlobals = new CompMethodExecScriptGlobals(_compKind, _alias, _isInner, iCompMethodExecCallBack, true, foundry.WorkflowContext);
            object? result = await scriptExector.ExecAsyn(scriptGlobals);
            //返回值校验
            checkResult(_dataType, result);
            // result为null返回inputData，否则返回脚本执行结果
            var outputResult = result ?? inputData;
            return (outputResult, "Done");
        }
        /// <summary>
        /// 校验结果值是否为定义的返回值的数据类型
        /// </summary>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="result">结果值</param>
        /// <exception cref="InvalidOperationException"></exception>
        private void checkResult(GriffinsBaseDataType targetType,object result)
        {
            if (targetType == GriffinsBaseDataType.Unknown)
                return;
            // 场景：目标是Object_Json，允许直接返回json字符串
            if (targetType == GriffinsBaseDataType.Object_Json)
            {
                if (result is string jsonStr)
                {
                    // 简单判定：非空json字符串即视为满足Object_Json
                    if (!string.IsNullOrWhiteSpace(jsonStr))
                        return;
                    throw new InvalidOperationException(
                        $"模组方法执行脚本,Alias:{_alias}，期望Object_Json，但返回空字符串");
                }
            }

            //返回原生CLR对象，通过CLR类型映射为GriffinsBaseDataType再对比
            GriffinsBaseDataType actualType = GriffinsBaseValue.GetBaseDataType(result.GetType());
            if (actualType != targetType)
            {
                throw new InvalidOperationException(
                    $"模组方法执行脚本,Alias:{_alias}，脚本返回CLR类型不匹配。" +
                    $"配置期望:{targetType}，实际CLR类型:{result.GetType().FullName}，映射得到Griffins类型:{actualType}");
            }
        }
    }
}
