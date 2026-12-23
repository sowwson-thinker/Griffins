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
    /// 标定检测计算参数采集活动模型操作
    /// </summary>
    public class InspCalibParamCollecOperation : GfWorkflowOperationBase
    {
        /// <summary>
        /// 注册
        /// </summary>
        public static void Register()
        {
            WorkflowForgeConverter.CheckRegister<InspCalibParamCollecOperation>(out string _);
        }

        /// <summary>
        /// 活动名称
        /// </summary>
        public override string Name => "InspCalibParamCollecOperation";

        /// <summary>
        /// 获取活动类型
        /// </summary>
        /// <returns>活动类型</returns>
        public override string GetActivityType()
        {
            return "InspCalibParamCollecActivity";
        }

        /// <summary>
        /// 模组实例别名
        /// </summary>
        private string _alias;

        /// <summary>
        /// 采集命令ID
        /// </summary>
        private ActivityInputPropVal _cmdID;

        /// <summary>
        /// 命令参数转换脚本定义列表
        /// </summary>
        private GfFuncExecParamCalcDefList _cmdParamScript;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityDef"></param>
        /// <returns></returns>
        public override GfWorkflowOperationBase ConvertActivityToOperation(ActivityDefBase activityDef)
        {
            this.ActivityId = activityDef.Id;
            var def = (InspCalibParamCollecActivityDef)activityDef;

            _alias = def.Alias;
            _cmdID = def.CmdID;
            _cmdParamScript = def.CmdParamScript;

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputData"></param>
        /// <param name="foundry"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        protected override async Task<(object?, string)> ForgeAsyncCore(object? inputData, IWorkflowFoundry foundry, CancellationToken cancellationToken = default)
        {
            var workFlowExecCallBack = foundry.WorkflowContext.WorkFlowCallBackBase;
            if (workFlowExecCallBack == null || !(workFlowExecCallBack is ISubMMInspCalibCmdExecCallBack))
                throw new Exception("工作流输入没有设置组件方法执行回调接口");

            var callback = (ISubMMInspCalibCmdExecCallBack)workFlowExecCallBack;

            if (_cmdID == null)
                throw new InvalidOperationException($"Alias:{_alias}，采集命令ID(CmdID)未配置");

            string cmdIdValue = _cmdID.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cmdIdValue))
                throw new InvalidOperationException($"Alias:{_alias}，采集命令ID值为空");

            var funcExecParamValues = await getGfFuncExecParamValue(foundry);
            var resultValues = callback.ExecCollectCmd(new SubMMAlias(_alias), cmdIdValue, funcExecParamValues);

            if (resultValues != null)
                inputData = resultValues;

            return (inputData, "Done");
        }

        /// <summary>
        /// 获取高飞方法执行参数值
        /// </summary>
        /// <param name="foundry"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<GFBaseTypeParamValueList> getGfFuncExecParamValue(IWorkflowFoundry foundry)
        {
            var funcExecParamValues = new GFBaseTypeParamValueList();
            if (_cmdParamScript == null)
                return funcExecParamValues;

            foreach (var param in _cmdParamScript)
            {
                var funcExecParamValue = new GFBaseTypeParamValue
                {
                    ID = param.ID
                };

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
                                var scriptExector = new GfScriptExector<object, GenericWFGfScriptExectorGlobalsObj>(param.Expression.Value.ToString()!);
                                var scriptGlobals = new GenericWFGfScriptExectorGlobalsObj(foundry.WorkflowContext);
                                var result = await scriptExector.ExecAsyn(scriptGlobals);
                                CheckResult(param.ID, param.DataType, result);
                                if (result != null)
                                {
                                    funcExecParamValue.Value = GriffinsBaseValue.Create(result);
                                }
                                break;
                            }

                        case GfExpressionType.Lambda:
                            {
                                var gfExpression = new GfExpression
                                {
                                    Type = GfExpressionType.Lambda,
                                    Value = param.Expression.Value
                                };
                                var callback = new WorkflowExpressCallBack(foundry.WorkflowContext);
                                var result = await gfExpression.Eval<object>(callback);

                                CheckResult(param.ID, param.DataType, result);
                                if (result != null)
                                {
                                    funcExecParamValue.Value = GriffinsBaseValue.Create(result);
                                }
                                break;
                            }

                        default:
                            throw new NotImplementedException($"不支持的表达式类型：{param.Expression.Type}");
                    }
                }

                funcExecParamValues.Add(funcExecParamValue);
            }

            return funcExecParamValues;
        }

        /// <summary>
        /// 校验结果值是否为定义的返回值的数据类型
        /// </summary>
        /// <param name="paramId">参数ID，用于异常信息</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="result">结果值</param>
        /// <exception cref="InvalidOperationException"></exception>
        private void CheckResult(string paramId, GriffinsBaseDataType targetType, object result)
        {
            if (targetType == GriffinsBaseDataType.Unknown)
                return;

            // 场景：目标是Object_Json，允许直接返回json字符串
            if (targetType == GriffinsBaseDataType.Object_Json)
            {
                if (result is string jsonStr)
                {
                    if (!string.IsNullOrWhiteSpace(jsonStr))
                        return;

                    throw new InvalidOperationException(
                        $"模组方法执行的参数,Alias:{_alias},paramId:{paramId}，期望Object_Json，但返回空字符串");
                }
            }

            // 返回原生CLR对象，通过CLR类型映射为GriffinsBaseDataType再对比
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
