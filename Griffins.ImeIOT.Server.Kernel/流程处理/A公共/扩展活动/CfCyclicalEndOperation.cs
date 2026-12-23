using Griffins.WorkFlow;
using Griffins.WorkFlow.Forge;
using Griffins.WorkFlow.Forge.Abstractions;
using Griffins.WorkFlow.Forge.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 控制流程周期结束操作
    /// </summary>
    public class CfCyclicalEndOperation : GfWorkflowOperationBase
    {
        /// <summary>
        /// 操作名称
        /// </summary>
        public override string Name => "CfCyclicalEndOperation";
        /// <summary>
        ///  注册
        /// </summary>
        public static void Register()
        {
            WorkflowForgeConverter.CheckRegister<CfCyclicalEndOperation>(out string _);
        }
        /// <summary>
        ///  创建 CfCyclicalEndOperation 新实例
        /// </summary>
        public CfCyclicalEndOperation() 
        {
        } 

        /// <summary>
        /// 活动类型常量
        /// </summary>
        public const string ActivityType = "CfCyclicalEndActivity";
        /// <summary>
        /// 获取活动类型
        /// </summary>
        /// <returns>活动类型</returns>
        public override string GetActivityType()
        {
            return ActivityType;
        }

        /// <summary>
        /// 设备执行模式
        /// </summary>
        public ImeExecMode ExecMode { get; set; }

        /// <summary>
        /// 机台编号
        /// </summary>
        public int MTNo { get; set; }
        public override GfWorkflowOperationBase ConvertActivityToOperation(ActivityDefBase activityDef)
        {
            this.ActivityId = activityDef.Id;
            CfCyclicalEndActivityDef  cfCyclicalEndActivityDef= (CfCyclicalEndActivityDef)activityDef;
            this.ExecMode = cfCyclicalEndActivityDef.ExecMode;
            this.MTNo = cfCyclicalEndActivityDef.MTNo;
            return this;
        } 

        protected override Task<(object?,string)> ForgeAsyncCore(object? inputData, IWorkflowFoundry foundry, CancellationToken cancellationToken = default)
        { 

            object workFlowExecCallBack = null;  
            if (foundry.WorkflowContext.WorkFlowCallBackBase != null) 
            { 
                workFlowExecCallBack = foundry.WorkflowContext.WorkFlowCallBackBase;
            }
            if (workFlowExecCallBack == null || !(workFlowExecCallBack is ICompMethodExecCallBack))
                throw new Exception("工作流输入没有设置组件方法执行回调接口");
            ICompMethodExecCallBack iCompMethodExecCallBack = (ICompMethodExecCallBack)workFlowExecCallBack;

            //处理各种情况
            //。。。。。。


            //一个周期结束后，进入下个周期
            //CFRunMngMain.StartWork_MT(mtNo); 
            return Task.FromResult((inputData, "Done"));
        }
    }
}
