using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组(Machine Modules)运行管理主对象
    /// </summary>
    public static class MMRunMngMain
    {
        /// <summary>
        /// 初始化
        /// </summary>
        internal static void Init()
        {
            SubMachineModulesDefPluginManager.Init();
			SubMachineModulesPluginManager.Init();
            MachineModulesPluginManager.Init();
            ImeMMProcessCommSvrMain.Init();
            ImeMMProcessDataBuffer_RunTime.Init();
            InformInfoToMapTmlSender.Init();
        }

        /// <summary>
        /// 启动
        /// </summary>
        internal static void Start()
        {
            ImeMMProcessCommSvrMain.Start();
            //创建所有防呆组ID对应的防撞接口实例
            createAllProofObjData();
            //创建设备能力数据对应的机械模组运行信息
            ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, ImeConfigDataManager.FactoryConfigData, ImeConfigDataManager.InitConfigData, ImeConfigDataManager.CalibrationConfigData);
        }

        /// <summary>
        /// 设备能力数据变化后刷新所有数据
        /// </summary>
        internal static void ImeCapabilityDataChanged()
        {
            //创建所有防呆组ID对应的防撞接口实例
            createAllProofObjData();
            //创建设备能力数据对应的机械模组运行信息
            ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, ImeConfigDataManager.FactoryConfigData, ImeConfigDataManager.InitConfigData, ImeConfigDataManager.CalibrationConfigData);
        }

		/// <summary>
		/// 释放
		/// </summary>
		internal static void Dispose()
		{
			ImeMMRunInfoBuffer.Dispose();
			ImeMMProcessCommSvrMain.Stop();
		}

        private static void createAllProofObjData() 
        {
			//创建所有防呆组ID对应的防撞接口实例
			ImeFoolProofObjDataList imeFoolProofObjDatas = new ImeFoolProofObjDataList();
			if (ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.FoolProofObjDatas != null &&
				ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.FoolProofObjDatas.Count > 0)
			{
				imeFoolProofObjDatas.AddRange(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData.FoolProofObjDatas);
			}			
			TrajectoryCollisionCheckersMng.CreateAllProofObjData(imeFoolProofObjDatas);
		}

		#region  运行时

		#region  机械模组

		/// <summary>
		/// 执行机械模组方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public static GFBaseTypeParamValueList ExecMMMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            if (!mmRunInfo.HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");
            GFBaseTypeParamValueList result = mmRunInfo.MMAutoModeCmdExecutor.ExecMethod(methodID, param);
            return result;
        }

        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public static GFParamValueList ExecMMMethod(MMAlias mmAlias, string methodID, GFParamValueList param)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            if (!mmRunInfo.HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");
            return mmRunInfo.MMAutoModeCmdExecutor.ExecMethod(methodID, param);
        }

        /// <summary>
        ///  执行机械模组通用普通事件
        /// </summary>
        /// <param name="alias">机械模组别名</param>
        /// <param name="instanceName">机械模组实例名称</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="eventID">事件ID</param>
        /// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
        internal static void DoMMGenNormalEvent(MMAlias alias, string instanceName, MMNumber mmNumber, int eventID, GFBaseTypeParamValueList eventParam)
        {
            //如果是自定义事件，触发机械模组自定义事件信息
            if (eventID >= ImeGenNormalEventArgs.MinCustomEventKind)
            {
                //自定义事件
                var informInfoObj = new InformInfo_MMCustomEventInfo(alias, instanceName, mmNumber, eventID, eventParam);
                ServerInnerInfoSender.AsynSendInformInfo(InformInfo_MMCustomEventInfo.InfoKindID, "", informInfoObj);
            }
            else
            {
                //标准事件
                var informInfoObj = new InformInfo_MMEventInfo(alias, instanceName, mmNumber, eventID, eventParam);
                ServerInnerInfoSender.AsynSendInformInfo(InformInfo_MMEventInfo.InfoKindID, "", informInfoObj);
            }
        }

        /// <summary>
        /// 执行机械模组能力方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        public static void ExecMMCabilityMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            mmRunInfo.ExecMMCabilityMethod(methodID, param);
        }

        /// <summary>
        /// 同步执行机械模组能力方法
        /// 等待返回结果
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>能力方法返回结果</returns>
        public static GFBaseTypeParamValueList ExecMMCabilityMethodSync(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            return mmRunInfo.ExecMMCabilityMethodSync(methodID, param);
        }

        /// <summary>
        ///  执行告警事件
        /// </summary>
        /// <param name="alias">机械/子机械模组别名</param>
        /// <param name="instanceName">机械/子机械模组实例名称</param>
        /// <param name="number">机械/子机械模组编号</param>
        /// <param name="compType">类型</param>
        /// <param name="eventID">告警事件ID</param>
        /// <param name="alarmKind">告警种类</param>
        /// <param name="raiseTime">发生时间</param>
        internal static void DoAlarmEvent(string alias, string instanceName, string number, string compType, int eventID, int alarmKind, DateTime raiseTime)
        {
            var informInfoObj = new InformInfo_AlarmEventInfo(alias, instanceName, number, compType, eventID, alarmKind, raiseTime);
            ServerInnerInfoSender.AsynSendInformInfo(InformInfo_AlarmEventInfo.InfoKindID, "", informInfoObj);
        }


        /// <summary>
        /// 机械模组能力事件
        /// </summary>
        public static ImeImeCabilityEventHandler OnReceiveImeCabilityEvent;
        /// <summary>
        ///  执行机械模组能力事件
        /// </summary>
        /// <param name="alias">机械模组别名</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="eventID">能力事件ID</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        internal static void DoOnReceiveImeCabilityEvent(MMAlias alias, MMNumber mmNumber, string eventID, GFBaseTypeParamValueList eventParam)
        {
            if (OnReceiveImeCabilityEvent != null)
                OnReceiveImeCabilityEvent(null, new ImeImeCabilityEventArgs(alias, mmNumber, eventID, eventParam));
        }

        /// <summary>
        /// 执行运行时控制命令
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令执行结果</returns>
        internal static GFBaseTypeParamValueList ExecMMRuntimeCtlCmd(MMAlias mmAlias, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            if (!mmRunInfo.HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");
            return mmRunInfo.MMAutoModeCmdExecutor.ExecRuntimeCtlCmd(cmdID, cmdParam);
        }

        /// <summary>
        ///  执行界面数据对象属性值改变事件
        /// </summary>
        /// <param name="alias">机械模组别名</param>
        /// <param name="instanceName">机械模组实例名称</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="objInstPropPath">属性路径值ID</param>
        /// <param name="value">属性值</param>
        /// <param name="raiseTime">发生时间</param>
        internal static void DoMMUIDataObjPropValChangedEvent(MMAlias alias, string instanceName, MMNumber mmNumber,
            ObjInstPropPath objInstPropPath, GriffinsBaseValue value, DateTime raiseTime)
        {
            var informInfoObj = new InformInfo_MMUIDataObjPropValChangedInfo(alias, instanceName, mmNumber, objInstPropPath, value, raiseTime);
            ServerInnerInfoSender.AsynSendInformInfo(InformInfo_MMUIDataObjPropValChangedInfo.InfoKindID, "", informInfoObj);
        }


        /// <summary>
        /// 获取内部别名对应的子机械模组别名
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="innerAlias">内部别名</param>
        /// <param name="isSubMM">是否为子机械模组，true:是，false：不是</param>
        /// <returns>内部别名对应的子机械模组别名，如果不存在返回SubMMAlias.Unknown</returns>
        internal static SubMMAlias GetSubMMAlias(MMAlias mmAlias, InnerAlias innerAlias, out bool isSubMM)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            return mmRunInfo.GetSubMMAlias(innerAlias, out isSubMM);
        }

        #endregion

        #region  子机械模组（复合子机械模组）

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        internal static GFBaseTypeParamValueList ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            GFBaseTypeParamValueList result = subMMRunInfo.SubMMAutoModeCmdExecutor.ExecMethod(methodID, param);
            return result;
        }

        /// <summary>
        /// 异步执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        internal static async Task<GFBaseTypeParamValueList> AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            GFBaseTypeParamValueList result = await subMMRunInfo.SubMMAutoModeCmdExecutor.AsynExecMethod(methodID, param);
            return result;
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        internal static GFParamValueList ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.SubMMAutoModeCmdExecutor.ExecMethod(methodID, param);
        }

        /// <summary>
        /// 异步执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        internal static Task<GFParamValueList> AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.SubMMAutoModeCmdExecutor.AsynExecMethod(methodID, param);
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法(同步)
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        internal static void ExecSubMMCabilityMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            subMMRunInfo.ExecSubMMCabilityMethod(methodID, param);
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		internal static GFBaseTypeParamValueList ExecSubMMCabilityMethodSync(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            return subMMRunInfo.ExecSubMMCabilityMethodSync(methodID, param);
        }

		/// <summary>
		/// 执行子机械模组运行时控制命令
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数（和命令ID对应的Json字符串）</param>
		/// <returns>命令执行结果（和命令ID对应的Json字符串）</returns>
		internal static GFBaseTypeParamValueList ExecSubMMRuntimeCtlCmd(SubMMAlias subMMAlias, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.SubMMAutoModeCmdExecutor.ExecRuntimeCtlCmd(cmdID, cmdParam);
        }

		/// <summary>
		/// 执行子机械模组运行时控制命令
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数（和命令ID对应的Json字符串）</param>
		/// <returns>命令执行结果（和命令ID对应的Json字符串）</returns>
		public static GFBaseTypeParamValueList ExecCollectCmd(SubMMAlias subMMAlias, string cmdID, GFBaseTypeParamValueList cmdParam)
		{
			SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
			if (subMMRunInfo == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
			if (!subMMRunInfo.HasCreated)
				throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
			return subMMRunInfo.InspectionCalibrationCmdExecutor.ExecCollectCmd(cmdID, cmdParam);
		}

		/// <summary>
		///  执行子机械模组通用普通事件
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="instanceName">子机械模组实例名称</param>
		/// <param name="subMMModel">子机械模组编号</param>
		/// <param name="eventID">事件ID</param>
		/// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
		internal static void DoSubMMGenNormalEvent(SubMMAlias subMMAlias, string instanceName, SubMMModel subMMModel, int eventID, GFBaseTypeParamValueList eventParam)
        {
            //如果是自定义事件，触发子机械模组自定义事件信息
            if (eventID >= ImeGenNormalEventArgs.MinCustomEventKind)
            {
                var informInfoObj = new InformInfo_SubMMCustomEventInfo(subMMAlias, instanceName, subMMModel, eventID, eventParam);
                ServerInnerInfoSender.AsynSendInformInfo(InformInfo_SubMMCustomEventInfo.InfoKindID, "", informInfoObj);
            }
            else
            {
                var informInfoObj = new InformInfo_SubMMEventInfo(subMMAlias, instanceName, subMMModel, eventID, eventParam);
                ServerInnerInfoSender.AsynSendInformInfo(InformInfo_SubMMEventInfo.InfoKindID, "", informInfoObj);
            }
        }

        /// <summary>
        ///  执行界面数据对象属性值改变事件
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="instanceName">子机械模组实例名称</param>
        /// <param name="subMMModel">子机械模组编号</param>
        /// <param name="objInstPropPath">属性路径值ID</param>
        /// <param name="value">属性值</param>
        /// <param name="raiseTime">发生时间</param>
        internal static void DoSubMMUIDataObjPropValChangedEvent(SubMMAlias subMMAlias, string instanceName, SubMMModel subMMModel,
            ObjInstPropPath objInstPropPath, GriffinsBaseValue value, DateTime raiseTime)
        {
            var informInfoObj = new InformInfo_SubMMUIDataObjPropValChangedInfo(subMMAlias, instanceName, subMMModel, objInstPropPath, value, raiseTime);
            ServerInnerInfoSender.AsynSendInformInfo(InformInfo_SubMMUIDataObjPropValChangedInfo.InfoKindID, "", (InformInfoBase)informInfoObj);
        }

        /// <summary>
        /// 获取内部别名对应的子机械模组别名
        /// </summary>
        /// <param name="commSubMMAlias">复合子机械模组实例别名</param>
        /// <param name="innerAlias">内部别名</param>
        /// <param name="isSubMM">是否为子机械模组，true:是，false：不是</param>
        /// <returns>内部别名对应的子机械模组别名，如果不存在返回SubMMAlias.Unknown</returns>
        internal static SubMMAlias GetSubMMAlias(SubMMAlias commSubMMAlias, InnerAlias innerAlias, out bool isSubMM)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(commSubMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在复合子机械模组实例别名对应的子机械模组运行信息");
            return subMMRunInfo.GetSubMMAlias(innerAlias, out isSubMM);
        }

        /// <summary>
        /// 避让
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="position">当前位置</param>
        internal static void Avoidance(SubMMAlias subMMAlias, Vector3 position)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在复合子机械模组实例别名对应的子机械模组运行信息");
            subMMRunInfo.SubMMAutoModeCmdExecutor.Avoidance(position);
        }
		#endregion

		#endregion

		#region  设计时

		/// <summary>
		/// 获取机械模组手动模式命令执行对象接口
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <returns>机械模组手动模式命令执行对象接口</returns>
		internal static IMMManualModeCmdExecutor GetMMManualModeCmdExecutor(MMAlias mmAlias)
        {
            MMRunInfo mmRunInfo = ImeMMRunInfoBuffer.GetMMRunInfo(mmAlias);
            if (mmRunInfo == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组运行信息");
            if (!mmRunInfo.HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");
            return mmRunInfo.MMManualModeCmdExecutor;
        }

		/// <summary>
		/// 获取子机械模组（复合子机械模组）手动模式命令执行对象接口
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <returns>子机械模组（复合子机械模组）手动模式命令执行对象接口</returns>
		internal static ISubMMManualModeCmdExecutor GetSubMMManualModeCmdExecutor(SubMMAlias subMMAlias)
        {
            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.SubMMManualModeCmdExecutor;
        }

		/// <summary>
		/// 获取子机械模组（复合子机械模组）检测标定命令执行接口
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <returns>子机械模组（复合子机械模组）检测标定命令执行接口</returns>
		internal static IInspectionCalibrationCmdExecutor GetSubMMInspectionCalibrationCmdExecutor(SubMMAlias subMMAlias)
		{
			SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
			if (subMMRunInfo == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
			if (!subMMRunInfo.HasCreated)
				throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
			return subMMRunInfo.InspectionCalibrationCmdExecutor;
		}

		#endregion

		#region  系统配置

		#region 刷新机械模组进程数据
		/// <summary>
		///  刷新机械模组进程数据
		/// </summary>
		internal static void Refresh()
        {
            //从各机械模组中重新读取机械模组进程数据,并保存到数据库
            refreshImeAllMMProcessData();
            ImeMMProcessDataBuffer_RunTime.Refresh();
        }

        /// <summary>
        ///   刷新所有机械模组进程数据
        /// </summary>
        private static void refreshImeAllMMProcessData()
        {
            Dictionary<string, ImeMMProcessData> runtimeDict = new Dictionary<string, ImeMMProcessData>();
            // 获取设备包含的所有械模组进程
            string[] allMMProcessIDs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllMMProcessID() ?? new string[0];
            foreach (string processID in allMMProcessIDs)
            {
                runtimeDict[processID] = MMProcessInfoReaderCommand_Server.ReadRunTimeImeMMProcessData(processID);
            }
            ImeIOTKernel.IImeIOTKernelCallBack.IImeMMProcessData.RefreshImeAllMMProcessData(allMMProcessIDs, runtimeDict);
        }

        /// <summary>
        ///   刷新指定机械模组进程数据
        /// </summary>
        internal static void RefreshImeMMProcessData(string processID)
        {
            // 获取设备包含的所有械模组进程
            string[] allMMProcessIDs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllMMProcessID() ?? new string[0];
            bool isValid = false;
            foreach (var mmProcessID in allMMProcessIDs)
            {
                if (string.Compare(mmProcessID, processID, true) == 0)
                {
                    isValid = true;
                    break;
                }
            }
            if (!isValid)
                return;
            refreshImeMMProcessData(processID);
            ImeMMProcessDataBuffer_RunTime.Refresh();
        }

        /// <summary>
        ///   刷新指定机械模组进程数据
        /// </summary>
        private static void refreshImeMMProcessData(string processID)
        {
            // 获取设备包含的所有械模组进程
            string[] allMMProcessIDs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllMMProcessID() ?? new string[0];
            bool isValid = false;
            foreach (var mmProcessID in allMMProcessIDs)
            {
                if (string.Compare(mmProcessID, processID, true) == 0)
                {
                    isValid = true;
                    break;
                }
            }
            if (!isValid)
                return;
            ImeMMProcessData runtimeData = MMProcessInfoReaderCommand_Server.ReadRunTimeImeMMProcessData(processID);
            ImeIOTKernel.IImeIOTKernelCallBack.IImeMMProcessData.RefreshImeMMProcessData(processID, runtimeData);
        }

        #endregion

        #endregion
    }
}
