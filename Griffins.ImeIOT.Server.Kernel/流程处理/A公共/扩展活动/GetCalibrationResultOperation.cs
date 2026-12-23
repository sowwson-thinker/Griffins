using Griffins.WorkFlow;
using Griffins.WorkFlow.Forge;
using Griffins.WorkFlow.Forge.Abstractions;
using Griffins.WorkFlow.Forge.Operations;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.WorkFlow
{
    /// <summary>
    /// 获取标定结果活动模型操作
    /// </summary>
    public class GetCalibrationResultOperation : GfWorkflowOperationBase
    {
        /// <summary>
        ///  注册
        /// </summary>
        public static void Register()
        {
            WorkflowForgeConverter.CheckRegister<GetCalibrationResultOperation>(out string _);
        }

        /// <summary>
        /// 活动名称
        /// </summary>
        public override string Name => "GetCalibrationResultOperation";

        /// <summary>
        /// 获取活动类型
        /// </summary>
        /// <returns>活动类型</returns>
        public override string GetActivityType()
        {
            return "GetCalibrationResultActivity";
        }

        /// <summary>
        /// 标定项别名
        /// </summary>
        private string _alias;

        /// <summary>
        /// 标定子机械模组别名
        /// </summary>
        private string _subMMAlias;

        public override GfWorkflowOperationBase ConvertActivityToOperation(ActivityDefBase activityDef)
        {
            this.ActivityId = activityDef.Id;
            GetCalibrationResultActivityDef compMethodExecActivityDef = (GetCalibrationResultActivityDef)activityDef;
            _alias = compMethodExecActivityDef.Alias;
            _subMMAlias = compMethodExecActivityDef.SubMMAlias;
            return this;
        }

        protected override async Task<(object?, string)> ForgeAsyncCore(object? inputData, IWorkflowFoundry foundry, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(_subMMAlias)) 
                throw new Exception("标定子机械模组别名 未配置");
            if (string.IsNullOrEmpty(_alias))
                throw new Exception("标定项别名 未配置");
            object? workFlowExecCallBack = null;
            if (foundry.WorkflowContext.WorkFlowCallBackBase != null)
            {
                workFlowExecCallBack = foundry.WorkflowContext.WorkFlowCallBackBase;
            }
            if (workFlowExecCallBack == null || !(workFlowExecCallBack is ISubMMInspCalibCmdExecCallBack))
                throw new Exception("工作流输入没有设置组件方法执行回调接口");
			ISubMMInspCalibCmdExecCallBack? iCompMethodExecCallBack = workFlowExecCallBack as ISubMMInspCalibCmdExecCallBack;
            GFBaseTypeParamValueList resultValues = iCompMethodExecCallBack.GetCalibrationItemResult(SubMMAlias.Parse(_subMMAlias), CalibrationAlias.Parse(_alias));
            if (resultValues != null)
            {
                inputData = resultValues;
            }
            return (inputData, "Done");
        }
    }
}
