using Griffins.Scripting;
using Griffins.WorkFlow;
using Griffins.WorkFlow.Forge;
using Griffins.WorkFlow.Forge.Abstractions;
using Griffins.WorkFlow.Forge.Custom;
using Griffins.WorkFlow.Forge.Operations;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 模组方法执行活动模型操作
    /// </summary>
    public class CompMethodExecOperation : GfWorkflowOperationBase
    {
        /// <summary>
        ///  注册
        /// </summary>
        public static void Register()
        {
            WorkflowForgeConverter.CheckRegister<CompMethodExecOperation>(out string _);
        }

        /// <summary>
        /// 活动名称
        /// </summary>
        public override string Name => "CompMethodExecOperation";

        /// <summary>
        /// 获取活动类型
        /// </summary>
        /// <returns>活动类型</returns>
        public override string GetActivityType()
        {
            return "CompMethodExecActivity";
        }

        /// <summary>
        /// 模组种类
        /// </summary>
        private ImeCompKind _compKind;

        /// <summary>
        /// 模组实例别名
        /// </summary>
        private string _alias;

        /// <summary>
        /// 是否为内部组件
        /// </summary>
        private bool _isInner;

        /// <summary>
        /// 方法ID，支持表达式输入
        /// </summary>
        private ActivityInputPropVal _methodID;

        /// <summary>
        /// 是否为能力方法
        /// </summary>
        private bool _isCabilityMethod;

        /// <summary>
        /// 是否异步执行
        /// </summary>
        public bool _isAsyncExecute { get; set; }
        /// <summary>
        /// 命令参数转换脚本定义列表
        /// </summary>
        private GfFuncExecParamCalcDefList _cmdParamScript;

        public override GfWorkflowOperationBase ConvertActivityToOperation(ActivityDefBase activityDef)
        {
            this.ActivityId = activityDef.Id;
            CompMethodExecActivityDef compMethodExecActivityDef = (CompMethodExecActivityDef)activityDef;
            _compKind = compMethodExecActivityDef.CompKind;
            _alias = compMethodExecActivityDef.Alias;
            _isInner = compMethodExecActivityDef.IsInner;
            _methodID = compMethodExecActivityDef.MethodID;
            _isCabilityMethod = compMethodExecActivityDef.IsCabilityMethod;
            _isAsyncExecute = compMethodExecActivityDef.IsAsyncExecute;
            _cmdParamScript = compMethodExecActivityDef.CmdParamScript;
            return this;
        }

        protected override async Task<(object?, string)> ForgeAsyncCore(object? inputData, IWorkflowFoundry foundry, CancellationToken cancellationToken = default)
        {
            object? workFlowExecCallBack = null;
            if (foundry.WorkflowContext.WorkFlowCallBackBase != null)
            {
                workFlowExecCallBack = foundry.WorkflowContext.WorkFlowCallBackBase;
            }
            if (workFlowExecCallBack == null || !(workFlowExecCallBack is ICompMethodExecCallBack))
                throw new Exception("工作流输入没有设置组件方法执行回调接口");
            ICompMethodExecCallBack? iCompMethodExecCallBack = workFlowExecCallBack as ICompMethodExecCallBack;

            var funcExecParamValues = await getGfFuncExecParamValue(iCompMethodExecCallBack!, foundry, _compKind, _alias, _isInner, _isAsyncExecute);
            execMethod(iCompMethodExecCallBack!, _compKind, _alias, _isInner, _methodID.Value.ToString()!, _isCabilityMethod, funcExecParamValues, _isAsyncExecute, out GFBaseTypeParamValueList resultValues);
            if (resultValues != null)
            {
                inputData = resultValues;
            }
            return (inputData, "Done");
        }
		/// <summary>
		/// 获取高飞方法执行参数值
		/// </summary>
		/// <param name="iCompMethodExecCallBack"></param>
		/// <param name="foundry"></param>
		/// <param name="compKind"></param>
		/// <param name="alias"></param>
		/// <param name="isInner"></param>
		/// <param name="isAsync"></param>
		/// <returns></returns>
		/// <exception cref="NotImplementedException"></exception>
		private async Task<GFBaseTypeParamValueList> getGfFuncExecParamValue(ICompMethodExecCallBack iCompMethodExecCallBack, IWorkflowFoundry foundry, ImeCompKind compKind, string alias, bool isInner,bool isAsync)
        {
            var funcExecParamValues = new GFBaseTypeParamValueList();
            if (_cmdParamScript != null)
            {
                foreach (var param in _cmdParamScript)
                {
                    var funcExecParamValue = new GFBaseTypeParamValue();
                    funcExecParamValue.ID = param.ID;
                    if (param.Expression == null)
                        funcExecParamValue.Value = null;
                    else
                    {
                        switch (param.Expression.Type)
                        {
                            case GfExpressionType.Literal:
                                funcExecParamValue.Value = GriffinsBaseValue.Create(param.DataType, param.Expression.Value.ToString());
                                break;
                            case GfExpressionType.CSharp:
                                {
                                    var scriptExector = new GfScriptExector<object, CompMethodExecScriptGlobals>(param.Expression.Value.ToString()!);
                                    var scriptGlobals = new CompMethodExecScriptGlobals(compKind, alias, isInner, iCompMethodExecCallBack, isAsync, foundry.WorkflowContext);
                                    var result = await scriptExector.ExecAsyn(scriptGlobals);
                                    //====脚本计算结果的数据类型和指定的数据类型是否一致====
                                    checkResult(param.ID, param.DataType, result);
                                    if (result != null)
                                        funcExecParamValue.Value = GriffinsBaseValue.Create(result);
                                    break;
                                }
                            case GfExpressionType.Lambda:
                                {
                                    GfExpression gfExpression = new GfExpression();
                                    gfExpression.Type = GfExpressionType.Lambda;
                                    gfExpression.Value = param.Expression.Value;
                                    var callback = new WorkflowExpressCallBack(foundry.WorkflowContext);
                                    object result = await gfExpression.Eval<object>(callback);
                                    checkResult(param.ID, param.DataType, result);
                                    if (result != null)
                                        funcExecParamValue.Value = GriffinsBaseValue.Create(result);
                                    break;
                                }
                            default:
                                throw new NotImplementedException();
                        }
                    }
                    funcExecParamValues.Add(funcExecParamValue);
                }
            }

            return funcExecParamValues;
        }

		/// <summary>
		/// 执行方法
		/// </summary>
		/// <param name="iCompMethodExecCallBack"></param>
		/// <param name="compKind"></param>
		/// <param name="alias"></param>
		/// <param name="isInner"></param>
		/// <param name="methodID"></param>
		/// <param name="isCabilityMethod"></param>
		/// <param name="funcExecParamValues"></param>
		/// <param name="isAsync"></param>
		private void execMethod(ICompMethodExecCallBack iCompMethodExecCallBack, ImeCompKind compKind, string alias, bool isInner, string methodID, bool isCabilityMethod, GFBaseTypeParamValueList funcExecParamValues,bool isAsync,out GFBaseTypeParamValueList resultValues)
        {
            resultValues = null;

			switch (compKind)
            {
                case ImeCompKind.MM:
                    if (isCabilityMethod)
                    {
                        if (isAsync)
                        {
                            iCompMethodExecCallBack.ExecMMCabilityMethod(new MMAlias(alias), methodID, funcExecParamValues);
                        }
                        else
                        {
                            resultValues = iCompMethodExecCallBack.ExecMMCabilityMethodSync(new MMAlias(alias), methodID, funcExecParamValues);
                        }
                    }
                    else
                        //目前在工作流编辑和触发用例使用场景时从组件中获取到的都是能力方法，固不会执行普通方法
                        iCompMethodExecCallBack.ExecMMMethod(new MMAlias(alias), methodID, funcExecParamValues);
                    break;
                case ImeCompKind.SubMM:
                    if (isCabilityMethod)
                    {
                        if (isInner)
                        {
                            if (isAsync)
                                iCompMethodExecCallBack.ExecInnerSubMMCabilityMethod(new InnerAlias(alias), methodID, funcExecParamValues);
                            else
                                resultValues = iCompMethodExecCallBack.ExecInnerSubMMCabilityMethodSync(new InnerAlias(alias), methodID, funcExecParamValues);
                        }
                        else
                        {
                            if (isAsync)
                                iCompMethodExecCallBack.ExecSubMMCabilityMethod(new SubMMAlias(alias), methodID, funcExecParamValues);
                            else
                                resultValues = iCompMethodExecCallBack.ExecSubMMCabilityMethodSync(new SubMMAlias(alias), methodID, funcExecParamValues);
                        }
                    }
                    else
                    {
                        //目前在工作流编辑和触发用例场景时从组件中获取到的都是能力方法，固不会执行普通方法
                        if (isInner)
                            iCompMethodExecCallBack.ExecInnerSubMMMethod(new InnerAlias(alias), methodID, funcExecParamValues);
                        else
                            iCompMethodExecCallBack.ExecSubMMMethod(new SubMMAlias(alias), methodID, funcExecParamValues);
                    }
                    break;
            }
        }

        /// <summary>
        /// 校验结果值是否为定义的返回值的数据类型
        /// </summary>
        /// <param name="paramId">参数ID，用于异常信息</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="result">结果值</param>
        /// <exception cref="InvalidOperationException"></exception>
        private void checkResult(string paramId, GriffinsBaseDataType targetType, object result)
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
                        $"模组方法执行的参数,Alias:{_alias},paramId:{paramId}，期望Object_Json，但返回空字符串");
                }
            }

            //返回原生CLR对象，通过CLR类型映射为GriffinsBaseDataType再对比
            GriffinsBaseDataType actualType = GriffinsBaseValue.GetBaseDataType(result.GetType());
            if (actualType != targetType)
            {
                throw new InvalidOperationException(
                    $"模组方法执行,Alias:{_alias},paramId:{paramId}，返回CLR类型不匹配。" +
                    $"配置期望:{targetType}，实际CLR类型:{result.GetType().FullName}，映射得到Griffins类型:{actualType}");
            }
        }
       
    }
}
