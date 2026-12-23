using Griffins.Commu;
using Griffins.PF;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组运行信息缓存
    /// </summary>
    public static class ImeMMRunInfoBuffer
    {
        private static readonly object _lockObj = new object();
        /// <summary>
        /// 以机械模组别名为主键的机械模组运行信息字典
        /// </summary>
        private static ConcurrentDictionary<MMAlias, MMRunInfo> mmRunInfoDict = new ConcurrentDictionary<MMAlias, MMRunInfo>();
        /// <summary>
        /// 以子机械模组别名为主键的子机械模组运行信息字典
        /// </summary>
        private static ConcurrentDictionary<SubMMAlias, SubMMRunInfo> subMMRunInfoDict = new ConcurrentDictionary<SubMMAlias, SubMMRunInfo>();

		/// <summary>
		///  开始创建设备能力数据对应的机械模组运行信息
		/// </summary>
		/// <param name="imeCapabilityData">设备能力数据</param>
		/// <param name="factoryConfigData">设备出厂配置信息</param>
		/// <param name="initConfigData">设备初始化配置信息</param>
		/// <param name="calibrationConfigData">设备标定配置信息</param>
		internal static void Start(ImeCapabilityData imeCapabilityData, ImeConfigData factoryConfigData, ImeConfigData initConfigData, ImeConfigData calibrationConfigData)
        {
            SyncPoolManager.Instance.ReloadConfig(imeCapabilityData?.SyncObjDefInfo);
            lock (_lockObj)
            {
                try
                {
                    // 1. 停止上一次初始化线程
                    stopCurrentCreatingThread();
                    // 2. 安全清理所有旧状态
                    Dispose();
                    if (imeCapabilityData == null)
                        return;
                    #region  创建机械模组、子机械模组实例的运行信息
                    if (imeCapabilityData.MMs != null && imeCapabilityData.MMs.Count > 0)
                    {
                        foreach (ImeCapabData_MM mm in imeCapabilityData.MMs)
                        {
                            try
                            {
								byte[] initCfgInfo = initConfigData.GetMMCfgInfo(mm.Alias);
                                byte[] factoryCfgInfo = factoryConfigData.GetMMCfgInfo(mm.Alias);
                                byte[] calibrationCfgInfo = calibrationConfigData?.GetMMCfgInfo(mm.Alias);
                                ImeMMBelongKind belongKind = getImeMMBelongKind_MM(imeCapabilityData, mm.Alias, out int[] mtNoes);
                                var mmRunInfo = new MMRunInfo(belongKind, mtNoes, mm, factoryCfgInfo, initCfgInfo, calibrationCfgInfo);
                                mmRunInfo.AfterWorkStatusChanged += doAfterMMWorkStatusChanged;
                                mmRunInfoDict[mm.Alias] = mmRunInfo;
                            }
                            catch (Exception ex)
                            {
                                LogFileWiteManager.WriteErrorLog(ex, mm.InstanceName);
                            }
                        }
                    }
                    if (imeCapabilityData.SubMMs != null && imeCapabilityData.SubMMs.Count > 0)
                    {
                        foreach (ImeCapabData_SubMM subMM in imeCapabilityData.SubMMs)
                        {
                            try
                            {
								byte[] initCfgInfo = initConfigData.GetSubMMCfgInfo(subMM.Alias);
                                byte[] factoryCfgInfo = factoryConfigData.GetSubMMCfgInfo(subMM.Alias);
                                byte[] calibrationCfgInfo = calibrationConfigData?.GetSubMMCfgInfo(subMM.Alias);
                                ImeMMBelongKind belongKind = getImeMMBelongKind_SubMM(imeCapabilityData, subMM.Alias, out int[] mtNoes);
                                var subMMRunInfo = new SubMMRunInfo(belongKind, mtNoes, subMM, factoryCfgInfo, initCfgInfo, calibrationCfgInfo);
                                subMMRunInfo.AfterWorkStatusChanged += doAfterSubMMWorkStatusChanged;
                                subMMRunInfoDict[subMM.Alias] = subMMRunInfo;
                            }
                            catch (Exception ex)
                            {
                                LogFileWiteManager.WriteErrorLog(ex, subMM.InstanceName);
                            }
                        }
                    }                    
                    #endregion

                    #region  填写子机械模组实例所属的机械模组实例

                    foreach (MMRunInfo mmRunInfo in mmRunInfoDict.Values.ToList())
                    {
                        if (mmRunInfo.CapabData.UsesSubMMs != null)
                        {
                            foreach (var usesSubMMData in mmRunInfo.CapabData.UsesSubMMs)
                            {
                                if (subMMRunInfoDict.ContainsKey(usesSubMMData.SubMMAlias))
                                    subMMRunInfoDict[usesSubMMData.SubMMAlias].ParentMMRunInfoes.Add(mmRunInfo);
                            }
                        }
                    }

                    #endregion

                    #region  初始化机台创建是否结束状态

                    if (!imeCapabilityData.IsMutilMT)
                    {
                        mtCreateFinisheds = new bool[1];
                    }
                    else
                    {
                        mtCreateFinisheds = new bool[imeCapabilityData.MTCapabilityDatas.Count];
                    }
                    for (int i = 0; i < mtCreateFinisheds.Length; i++)
                        mtCreateFinisheds[i] = false;
                    #endregion

                    //调用模组初始化之前
                    beforeInit();

                    AfterAllCreateFinished += imeMMRunInfoBuffer_AfterAllCreateFinished;
                    //在线程中开始创建运行实例
                    beginCreateImeMMRunInfo();
                }
                catch (Exception ex)
                {
                    LogFileWiteManager.WriteErrorLog(ex, "创建模组运行实例");
                }
            }
        }

        /// <summary>
        /// 安全停止上一次创建线程
        /// </summary>
        private static void stopCurrentCreatingThread()
        {
            creating = false;

            if (createThread != null && createThread.IsAlive)
            {
                try
                {
                    createThread.Join(100);
                    if (createThread.IsAlive)
                        createThread.Interrupt();
                }
                catch { }
            }

            createThread = null;
        }

        /// <summary>
        /// 安全清理所有旧资源、状态、事件、字典
        /// </summary>
        internal static void Dispose()
        {
            AfterAllCreateFinished -= imeMMRunInfoBuffer_AfterAllCreateFinished;
            // 清理字典
            foreach (var item in subMMRunInfoDict.Values.ToList())
            {
                try
                {
                    item.AfterWorkStatusChanged -= doAfterSubMMWorkStatusChanged;
                    item.SetWorkStatus(ImeWorkStatus.Stop);
                    item.Dispose();
                }
                catch (Exception ex)
                {
                    LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}注销异常");
                }

            }
            foreach (var item in mmRunInfoDict.Values.ToList())
            {
                try
                {
                    item.AfterWorkStatusChanged -= doAfterMMWorkStatusChanged;
                    item.SetWorkStatus(ImeWorkStatus.Stop);
                    item.Dispose();
                }
                catch (Exception ex)
                {
                    LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}注销异常");
                }

            }

            mmRunInfoDict.Clear();
            subMMRunInfoDict.Clear();

            // 重置状态
            allCreateFinished = false;
            mtCreateFinisheds = Array.Empty<bool>();
        }

        private static void imeMMRunInfoBuffer_AfterAllCreateFinished(object sender, EventArgs e)
        {
            try
            {
                afterInit();
                ImeIOTKernel.IImeIOTKernelCallBack.AfterAllInitFinished();
            }
            catch (Exception ex)
            {
                LogFileWiteManager.WriteErrorLog(ex, "所有模组初始化完成后");
            }
        }

        /// <summary>
        /// 初始化模组之前
        /// </summary>
        private static void beforeInit()
        {
            try
            {
                foreach (var item in mmRunInfoDict.Values.ToList())
                {
                    try
                    {
                        item.Executor.BeforeInit();
                    }
                    catch (Exception ex)
                    {
                        LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}模组初始化之前");
                    }
                }
                foreach (var item in subMMRunInfoDict.Values.ToList())
                {
                    try
                    {
                        item.Executor.BeforeInit(item.CapabData.DevicePropValues);
                    }
                    catch (Exception ex)
                    {
                        LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}模组初始化之前");
                    }
                }
            }
            catch (Exception ex)
            {
                LogFileWiteManager.WriteErrorLog(ex, "初始化模组之前");
            }
        }

        /// <summary>
        /// 初始化模组后
        /// </summary>
        private static void afterInit()
        {
            try
            {
                foreach (var item in mmRunInfoDict.Values.ToList())
                {
                    try
                    {
                        item.Executor.AfterInit();
                    }
                    catch (Exception ex)
                    {
                        LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}模组初始化之后");
                    }

                }
                foreach (var item in subMMRunInfoDict.Values.ToList())
                {
                    try
                    {
                        item.Executor.AfterInit();
                    }
                    catch (Exception ex)
                    {
                        LogFileWiteManager.WriteErrorLog(ex, $"{item.CapabData.InstanceName}模组初始化之后");
                    }

                }
            }
            catch (Exception ex)
            {
                LogFileWiteManager.WriteErrorLog(ex, "模组初始化之后");
            }
        }

        #region  判断机械模组实例所属者种类
        private static ImeMMBelongKind getImeMMBelongKind_MM(ImeCapabilityData imeCapabilityData, MMAlias mmAlias, out int[] mtNoes)
        {
            mtNoes = getBelongImeMT_MM(imeCapabilityData, mmAlias);
            return getImeMMBelongKind(mtNoes);
        }

        private static int[] getBelongImeMT_MM(ImeCapabilityData imeCapabilityData, MMAlias mmAlias)
        {
            List<int> imeMTNoList = new List<int>();
            if (imeCapabilityData.MTCapabilityDatas != null)
            {
                foreach (ImeMTCapabilityData imeMTCapabilityData in imeCapabilityData.MTCapabilityDatas)
                {
                    if (imeMTCapabilityData.Aliases == null)
                        continue;
                    foreach (var tmpMMAlias in imeMTCapabilityData.Aliases)
                    {
                        if (tmpMMAlias == mmAlias)
                        {
                            imeMTNoList.Add(imeMTCapabilityData.MTNo);
                            break;
                        }
                    }
                }
            }
            return imeMTNoList.Distinct().ToArray();
        }

        #endregion

        #region  判断子机械模组实例所属者种类
        private static ImeMMBelongKind getImeMMBelongKind_SubMM(ImeCapabilityData imeCapabilityData, SubMMAlias subMMAlias, out int[] mtNoes)
        {
            mtNoes = getBelongImeMT_SubMM(imeCapabilityData, subMMAlias);
            return getImeMMBelongKind(mtNoes);
        }
        private static int[] getBelongImeMT_SubMM(ImeCapabilityData imeCapabilityData, SubMMAlias subMMAlias)
        {
            List<int> imeMTNoList = new List<int>();
            if (imeCapabilityData.MTCapabilityDatas != null)
            {
                foreach (ImeMTCapabilityData imeMTCapabilityData in imeCapabilityData.MTCapabilityDatas)
                {
                    if (imeMTCapabilityData.Aliases == null)
                        continue;
                    foreach (var tmpMMAlias in imeMTCapabilityData.Aliases)
                    {
                        ImeCapabData_MM imeCapabData_MM = imeCapabilityData.GetAllImeCapabData_MMes().Find(tmpMMAlias);
                        if (imeCapabData_MM == null)
                            continue;
                        if (imeCapabData_MM.UsesSubMMs == null)
                            continue;
                        foreach (UsesSubMMData item in imeCapabData_MM.UsesSubMMs)
                        {
                            if (item.SubMMAlias == subMMAlias)
                            {
                                imeMTNoList.Add(imeMTCapabilityData.MTNo);
                                break;
                            }
                        }
                    }
                }
            }
            return imeMTNoList.Distinct().ToArray();
        }
        #endregion

        private static ImeMMBelongKind getImeMMBelongKind(int[] mtNoes)
        {
            if (mtNoes.Length == 0)
            {
                return ImeMMBelongKind.None;
            }
            else if (mtNoes.Length == 1)
            {
                return ImeMMBelongKind.PrivateMT;
            }
            else
            {
                return ImeMMBelongKind.PublicMT;
            }
        }

        /// <summary>
        ///  开始创建实例事件
        /// </summary>
        internal static event EventHandler BeforeCreate;
        private static void doBeforeCreate()
        {
            BeforeCreate?.Invoke(null, EventArgs.Empty);
        }


        private static bool allCreateFinished = false;
        /// <summary>
        ///  实例是否创建完毕，true：创建完毕，false:还没有创建完毕
        /// </summary>
        internal static bool AllCreateFinished
        {
            get
            {
                return allCreateFinished;
            }
        }
        /// <summary>
        ///  所有实例创建完毕后事件
        /// </summary>
        internal static event EventHandler AfterAllCreateFinished;
        private static void doAllAfterCreateFinished()
        {
            AfterAllCreateFinished?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        ///  机台所有实例创建完毕后事件
        /// </summary>
        internal static event ImeMTEventHandler AfterMTCreateFinished;
        private static void doAfterMTCreateFinished(int mtNo)
        {
            AfterMTCreateFinished?.Invoke(null, new ImeMTEventArgs(mtNo));
        }
        private static bool[] mtCreateFinisheds = null;
        /// <summary>
        /// 指定机台是否创建完毕
        /// </summary>
        /// <param name="mtNo">机台编号</param>
        /// <returns></returns>
        internal static bool GetMTCreateFinished(int mtNo)
        {
            return mtCreateFinisheds[mtNo - 1];
        }

        /// <summary>
        /// 机械模组工作状态改变事件
        /// </summary>
        public static event ImeMMWorkStatusChangedEventHandler AfterMMWorkStatusChanged;
        private static void doAfterMMWorkStatusChanged(object sender, ImeMMWorkStatusChangedEventArgs e)
        {
            AfterMMWorkStatusChanged?.Invoke(sender, e);
        }
        /// <summary>
        /// 子机械模组工作状态改变事件
        /// </summary>
        public static event ImeSubMMWorkStatusChangedEventHandler AfterSubMMWorkStatusChanged;
        private static void doAfterSubMMWorkStatusChanged(object sender, ImeSubMMWorkStatusChangedEventArgs e)
        {
            AfterSubMMWorkStatusChanged?.Invoke(sender, e);
        }

        #region 在线程中开始创建运行实例
        private static bool creating = false;
        private static Thread createThread = null;

        private static void beginCreateImeMMRunInfo()
        {
            if (creating)
                return;
            allCreateFinished = false;
            createThread = new Thread(doCreate);
            createThread.IsBackground = true;
            createThread.Start();
        }

        private static void doCreate()
        {
            creating = true;
            try
            {
                doBeforeCreate();

                bool allMMFinished = false;
                bool allSubMMFinished = false;
                while (!allCreateFinished)
                {
                    //避免一直循环而占用CPU
                    Thread.Sleep(5);

                    if (!allMMFinished)
                        allMMFinished = checkInitMMRunInfo();
                    if (!allSubMMFinished)
                        allSubMMFinished = checkInitSubMMRunInfo();

                    allCreateFinished = allMMFinished && allSubMMFinished;

                    checkMTFinished();
                }
            }
            catch (Exception e1)
            {
                doError(e1);
            }
            finally
            {
                creating = false;
            }
            if (allCreateFinished)
                doAllAfterCreateFinished();
        }

        private static void checkMTFinished()
        {
            for (int i = 0; i < mtCreateFinisheds.Length; i++)
            {
                checkMTFinished(i + 1);
            }
        }
        private static void checkMTFinished(int mtNo)
        {
            //如果已经创建完成，跳过
            if (mtCreateFinisheds[mtNo - 1])
                return;

            foreach (MMRunInfo item in mmRunInfoDict.Values.ToList())
            {
                if (!item.ContainMTNo(mtNo))
                    continue;
                if (!item.HasCreated)
                    return;
            }
            foreach (SubMMRunInfo item in subMMRunInfoDict.Values.ToList())
            {
                if (!item.ContainMTNo(mtNo))
                    continue;
                if (!item.HasCreated)
                    return;
            }

            mtCreateFinisheds[mtNo - 1] = true;
            doAfterMTCreateFinished(mtNo);
        }

        private static bool checkInitMMRunInfo()
        {
            bool allMMFinished = true;
            foreach (MMRunInfo item in mmRunInfoDict.Values.ToList())
            {
                //如果该机械模组没有创建成功，继续尝试创建
                if (item.HasCreated)
                    continue;
                try
                {
                    try
                    {
                        if (!item.Init())
                            allMMFinished = false;
                    }
                    catch (CommuException e)
                    {
                        if (e.ErrorID == CommuExceptionErrorID.CommError)
                        {
                            allMMFinished = false;
                            continue;
                        }
                        else
                            throw;
                    }
                }
                catch (Exception e)
                {
                    allMMFinished = false;
                    // 设置创建失败
                    item.SetWorkStatus(ImeWorkStatus.Fail);
                    item.CurExceptionMsg = e.Message;
                    doError(e);
                }
            }
            return allMMFinished;
        }

        private static bool checkInitSubMMRunInfo()
        {
            bool allSubMMFinished = true;
            foreach (SubMMRunInfo item in subMMRunInfoDict.Values.ToList())
            {
                if (item.HasCreated)
                    continue;
                try
                {
                    try
                    {
                        if (!item.Init())
                            allSubMMFinished = false;
                    }
                    catch (CommuException e)
                    {
                        if (e.ErrorID == CommuExceptionErrorID.CommError)
                        {
                            allSubMMFinished = false;
                            continue;
                        }
                        else
                            throw;
                    }
                }
                catch (Exception e)
                {
                    allSubMMFinished = false;
                    // 设置创建失败
                    item.SetWorkStatus(ImeWorkStatus.Fail);
                    item.CurExceptionMsg = e.Message;
                    doError(e);
                }
            }
            return allSubMMFinished;
        }

        private static void doError(Exception e)
        {
            try
            {
                LogFileWiteManager.WriteErrorLog(e);
            }
            catch { }
        }

		#endregion

		/// <summary>
		/// 根据机械模组实例别名获取机械模组运行信息
		/// </summary>
		/// <param name="alias">机械模组别名</param>
		/// <returns>机械模组运行信息</returns>
		internal static MMRunInfo GetMMRunInfo(MMAlias alias)
        {
            if (mmRunInfoDict.TryGetValue(alias, out MMRunInfo mMRunInfo))
                return mMRunInfo;
            return null;
        }

		/// <summary>
		/// 根据子机械模组实例别名获取子机械模组运行信息
		/// </summary>
		/// <param name="alias">子机械模组别名</param>
		/// <returns>子机械模组运行信息</returns>
		internal static SubMMRunInfo GetSubMMRunInfo(SubMMAlias alias)
        {
            if (subMMRunInfoDict.TryGetValue(alias, out SubMMRunInfo subMMRunInfo))
                return subMMRunInfo;
            return null;
        }

		#region 所有设备

		/// <summary>
		/// 是否可以开始工作
		/// </summary>
		/// <returns>True：可以开始工作，False：不可以开始工作</returns>
		/// <exception cref="Exception"></exception>
		public static bool CanStartAllWork()
        {
            List<CanStartWorkResult> canStartWorkResults = new List<CanStartWorkResult>();
            IEnumerable<object> executes = getExecutes();
            canStartWorkResults.AddRange(parallelCanStartWork(executes));
            foreach (var canStartWorkResult in canStartWorkResults)
            {
                if (!canStartWorkResult.CanStart)
                {
                    throw new Exception(canStartWorkResult.ReasonMsg);
                }
            }
            return true;
        }

        /// <summary>
        /// 并行调用所有实例的 CanStartWork，并返回结果列表（同步等待所有完成）
        /// 兼容 IMMCmdExecutor 和 ISubMMCmdExecutor
        /// </summary>
        private static List<CanStartWorkResult> parallelCanStartWork(IEnumerable<object> executors)
        {
            if (executors == null)
                return new List<CanStartWorkResult>();

            var tasks = new List<Task<CanStartWorkResult>>();

            foreach (var executor in executors)
            {
                if (executor is IMMAutoModeCmdExecutor exec)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        try
                        {
                            bool canStart = exec.CanStartWork(out string reasonMsg);
                            return new CanStartWorkResult { CanStart = canStart, ReasonMsg = reasonMsg };
                        }
                        catch (Exception ex)
                        {
                            return new CanStartWorkResult { CanStart = false, ReasonMsg = ex.Message };
                        }
                    }));
                }
                else if (executor is ISubMMAutoModeCmdExecutor subExec)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        try
                        {
                            bool canStart = subExec.CanStartWork(out string reasonMsg);
                            return new CanStartWorkResult { CanStart = canStart, ReasonMsg = reasonMsg };
                        }
                        catch (Exception ex)
                        {
                            return new CanStartWorkResult { CanStart = false, ReasonMsg = ex.Message };
                        }
                    }));
                }
            }

            var taskArray = tasks.ToArray();
            Task.WaitAll(taskArray);

            return taskArray.Select(t => t.Result).ToList();
        }

        private class CanStartWorkResult
        {
            public bool CanStart { get; set; }
            public string ReasonMsg { get; set; }
        }

        /// <summary>
        /// 所有设备开始工作
        /// </summary>
        public static void StartAllWork()
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.StartWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.StartWork(); });
        }

        /// <summary>
        /// 所有设备立即停止工作
        /// </summary>
        public static void EStopAllWork()
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.EStopWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.EStopWork(); });
        }

        /// <summary>
        /// 所有设备停止工作
        /// </summary>
        public static void StopAllWork()
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.StopWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.StopWork(); });
        }

		/// <summary>
		/// 停止工作之后
		/// </summary>
		public static void AfterStopWork()
		{
			execImeMethos(
			delegate (MMRunInfo mmRunInfo) { mmRunInfo.AfterStopWork(); },
			delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.AfterStopWork(); });
		}

		/// <summary>
		/// 所有设备暂停工作
		/// </summary>
		public static void PauseAllWork()
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.Pause(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.Pause(); });
        }

        /// <summary>
        /// 所有设备恢复工作
        /// </summary>
        public static void ResumeAllWork()
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.Resume(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.Resume(); });
        }

        /// <summary>
        /// 所有设备设置运行模式
        /// </summary>
        public static void SetAllRunMode(ImeRunMode imeRunMode)
        {
            execImeMethos(
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.SetRunMode(imeRunMode); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.SetRunMode(imeRunMode); });
        }

        private static void execImeMethos(ImeMMRunInfoDelegate mmDele, ImeSubMMRunInfoDelegate subMMDele)
        {
            if (!AllCreateFinished)
                throw new Exception("所有的运行实例还没有创建成功，不能调用该方法");
            var mmRunInfos = mmRunInfoDict.Values.ToList();
            var subMMRunInfos = subMMRunInfoDict.Values.ToList();

            foreach (MMRunInfo mmRunInfo in mmRunInfos)
            {
                if (!mmRunInfo.HasCreated)
                    throw new Exception($"机械模组运行实例“{mmRunInfo.CapabData.Alias}”还没有创建成功");
            }
            foreach (SubMMRunInfo subMMRunInfo in subMMRunInfos)
            {
                if (!subMMRunInfo.HasCreated)
                    throw new Exception($"子机械模组运行实例“{subMMRunInfo.CapabData.Alias}”还没有创建成功");
            }
            List<Task> taskList = new List<Task>();
            var mMTasks = mmRunInfos.Select(item => Task.Run(() =>
            {
                try
                {
                    mmDele(item);
                }
                catch (Exception ex)
                {
                    throw new Exception($"机械模组“{item.CapabData.Alias}”执行失败", ex);
                }
            })).ToArray();
            taskList.AddRange(mMTasks);
            var subMMTasks = subMMRunInfos.Select(item => Task.Run(() =>
            {
                try
                {
                    subMMDele(item);
                }
                catch (Exception ex)
                {
                    throw new Exception($"子机械模组“{item.CapabData.Alias}”执行失败", ex);
                }
            })).ToArray();
            taskList.AddRange(subMMTasks);
            try
            {
                Task.WaitAll(taskList);
            }
            catch (AggregateException aex)
            {
                throw new AggregateException(
                    "部分子机械模组并行执行失败",
                    aex.Flatten().InnerExceptions);
            }
        }
        private static IEnumerable<object> getExecutes()
        {
            if (!AllCreateFinished)
                throw new Exception("所有的运行实例还没有创建成功，不能调用该方法");
            List<object> executes = new List<object>();
            foreach (MMRunInfo mmRunInfo in mmRunInfoDict.Values.ToList())
            {
                if (!mmRunInfo.HasCreated)
                    throw new Exception($"机械模组运行实例“{mmRunInfo.CapabData.Alias}”还没有创建成功");
                executes.Add(mmRunInfo.Executor);
            }
            foreach (SubMMRunInfo subMMRunInfo in subMMRunInfoDict.Values.ToList())
            {
                if (!subMMRunInfo.HasCreated)
                    throw new Exception($"子机械模组运行实例“{subMMRunInfo.CapabData.Alias}”还没有创建成功");
                executes.Add(subMMRunInfo.Executor);
            }
            return executes;
        }

        #endregion

        #region 机台
        /// <summary>
        /// 询问是否可以开始工作
        /// </summary>
        /// <returns>True:可以开始工作,False:不可以开始工作</returns>
        /// <exception cref="Exception">不可以开始工作异常信息</exception>
        public static bool CanStartWork_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            List<CanStartWorkResult> canStartWorkResults = new List<CanStartWorkResult>();
            IEnumerable<object> executors = getExecutes_MT(belongKind, mtNo);
            canStartWorkResults.AddRange(parallelCanStartWork(executors));
            foreach (var canStartWorkResult in canStartWorkResults)
            {
                if (!canStartWorkResult.CanStart)
                {
                    throw new Exception(canStartWorkResult.ReasonMsg);
                }
            }
            return true;
        }

        /// <summary>
        /// 设置工作模式
        /// </summary>
        public static void SetRunMode_MT(ImeMMBelongKind belongKind, int mtNo, ImeRunMode imeRunMode)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.SetRunMode(imeRunMode); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.SetRunMode(imeRunMode); });
        }

        /// <summary>
        /// 开始工作
        /// </summary>
        public static void StartWork_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.StartWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.StartWork(); });
        }

        /// <summary>
        /// 停止工作
        /// </summary>
        public static void StopWork_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.StopWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.StopWork(); });
        }

        /// <summary>
        /// 停止工作之后
        /// </summary>
        public static void AfterStopWork_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.AfterStopWork(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.AfterStopWork(); });
        }

        /// <summary>
        /// 暂停工作
        /// </summary>
        public static void Pause_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.Pause(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.Pause(); });
        }

        /// <summary>
        /// 恢复工作
        /// </summary>
        public static void Resume_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            execImeMethos_MT(belongKind, mtNo,
            delegate (MMRunInfo mmRunInfo) { mmRunInfo.Resume(); },
            delegate (SubMMRunInfo subMMRunInfo) { subMMRunInfo.Resume(); });
        }

        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="imePfConfigData">智造设备产品配方参数</param>
        internal static void SetPFCfgInfo_MT(ImeMMBelongKind belongKind, int mtNo, ImePFConfigData imePfConfigData)
        {
            execImeMethos_MT(belongKind, mtNo,
                delegate (MMRunInfo mmRunInfo)
                {
                    byte[] pfCfgInfo = imePfConfigData.GetMMCfgInfo(mmRunInfo.CapabData.Alias);
                    mmRunInfo.MMAutoModeCmdExecutor.SetPFCfgInfo(pfCfgInfo);
                },
                delegate (SubMMRunInfo subMMRunInfo)
                {
                    byte[] pfCfgInfo = imePfConfigData.GetSubMMCfgInfo(subMMRunInfo.CapabData.Alias);
                    subMMRunInfo.SubMMAutoModeCmdExecutor.SetPFCfgInfo(pfCfgInfo);
                });
        }

		private static void execImeMethos_MT(ImeMMBelongKind belongKind, int mtNo, ImeMMRunInfoDelegate mmDele, ImeSubMMRunInfoDelegate subMMDele)
        {
            if (!GetMTCreateFinished(mtNo))
                throw new Exception("该机台所有的运行实例还没有创建成功，不能调用该方法");

            foreach (MMRunInfo mmRunInfo in mmRunInfoDict.Values.ToList())
            {
                //所属者种类不一致，跳过
                if (mmRunInfo.BelongKind != belongKind)
                    continue;
                //不是机台所用实例，跳过
                if (mmRunInfo.BelongKind == ImeMMBelongKind.None)
                    continue;
                //不包含指定机台，跳过
                if (!mmRunInfo.ContainMTNo(mtNo))
                    continue;
                if (!mmRunInfo.HasCreated)
                    throw new Exception("该机械模组实例还没有创建成功，不能调用该方法");
                mmDele(mmRunInfo);
            }
            foreach (SubMMRunInfo subMMRunInfo in subMMRunInfoDict.Values.ToList())
            {
                //所属者种类不一致，跳过
                if (subMMRunInfo.BelongKind != belongKind)
                    continue;
                //不是机台所用实例，跳过
                if (subMMRunInfo.BelongKind == ImeMMBelongKind.None)
                    continue;
                //不包含指定机台，跳过
                if (!subMMRunInfo.ContainMTNo(mtNo))
                    continue;
                if (!subMMRunInfo.HasCreated)
                    throw new Exception("该子机械模组实例还没有创建成功，不能调用该方法");
                subMMDele(subMMRunInfo);
            }
        }

        private static IEnumerable<object> getExecutes_MT(ImeMMBelongKind belongKind, int mtNo)
        {
            if (!GetMTCreateFinished(mtNo))
                throw new Exception("该机台所有的运行实例还没有创建成功，不能调用该方法");
            List<object> executes = new List<object>();
            foreach (MMRunInfo mmRunInfo in mmRunInfoDict.Values.ToList())
            {
                //所属者种类不一致，跳过
                if (mmRunInfo.BelongKind != belongKind)
                    continue;
                //不是机台所用实例，跳过
                if (mmRunInfo.BelongKind == ImeMMBelongKind.None)
                    continue;
                //不包含指定机台，跳过
                if (!mmRunInfo.ContainMTNo(mtNo))
                    continue;
                if (!mmRunInfo.HasCreated)
                    throw new Exception("该机械模组实例还没有创建成功，不能调用该方法");
                executes.Add(mmRunInfo.Executor);
            }
            foreach (SubMMRunInfo subMMRunInfo in subMMRunInfoDict.Values.ToList())
            {
                //所属者种类不一致，跳过
                if (subMMRunInfo.BelongKind != belongKind)
                    continue;
                //不是机台所用实例，跳过
                if (subMMRunInfo.BelongKind == ImeMMBelongKind.None)
                    continue;
                //不包含指定机台，跳过
                if (!subMMRunInfo.ContainMTNo(mtNo))
                    continue;
                if (!subMMRunInfo.HasCreated)
                    throw new Exception("该子机械模组实例还没有创建成功，不能调用该方法");
                executes.Add(subMMRunInfo.Executor);
            }
            return executes;
        }

        #endregion
        /// <summary>
        /// 机械模组运行委托
        /// </summary>
        /// <param name="mmRunInfo"></param>
        internal delegate void ImeMMRunInfoDelegate(MMRunInfo mmRunInfo);
        /// <summary>
        /// 子机械模组运行委托
        /// </summary>
        /// <param name="subMMRunInfo"></param>
        internal delegate void ImeSubMMRunInfoDelegate(SubMMRunInfo subMMRunInfo);
    }


    /// <summary>
    /// 机械模组运行信息
    /// </summary>
    internal class MMRunInfo
    {
        private Dictionary<SubMMAlias, UsesSubMMData> usesSubMMDataDict;
        private Dictionary<InnerAlias, UsesSubMMData> usesSubMMDataDictA;

        private MMCmdExecutorCallBack callBack;

		/// <summary>
		/// 创建 MMRunInfo 新实例
		/// </summary>
		/// <param name="belongKind">实例所属者种类</param>
		/// <param name="mtNoes">所属的机台编号列表</param>
		/// <param name="capabData">设备能力数据【机械模组】</param>
		/// <param name="factoryCfgInfo">出厂配置信息,null表示使用缺省值</param>
		/// <param name="initCfgInfo">初始化配置信息,null表示使用缺省值</param>
		/// <param name="calibrationCfgInfo">标定配置信息,null表示使用缺省值</param>
		public MMRunInfo(ImeMMBelongKind belongKind, int[] mtNoes, ImeCapabData_MM capabData, byte[] factoryCfgInfo, byte[] initCfgInfo, byte[] calibrationCfgInfo)
        {
            this.BelongKind = belongKind;
            this.MTNoes = mtNoes;
            this.CapabData = capabData;
			this.FactoryCfgInfo = factoryCfgInfo;
            this.InitCfgInfo = initCfgInfo;
            this.CalibrationCfgInfo = calibrationCfgInfo;
            this.HasCreated = false;
            this.WorkStatus = ImeWorkStatus.Unknown;
            this.CurExceptionMsg = null;
            callBack = new MMCmdExecutorCallBack(capabData.MMNumber, capabData.Alias, capabData.BranchID, capabData.InstanceName, belongKind, mtNoes);
            fillSubMMAliasDict();

            this.SetWorkStatus(ImeWorkStatus.Creating);
            IMachineModulesMng iMachineModulesMng = createMachineModulesMng(out CategoryID categoryID);
            this.CategoryID = categoryID;
            this.Executor = createMMCmdExecutor(iMachineModulesMng);
            this.MMAutoModeCmdExecutor = this.Executor.GetMMAutoModeCmdExecutor();
            this.MMAutoModeCmdExecutor.GenNormalEvent += this.doGenNormalEvent;
            this.MMAutoModeCmdExecutor.CabilityEvent += this.doCabilityEvent;
            this.MMAutoModeCmdExecutor.AlarmEvent += this.doAlarmEvent;

            this.MMManualModeCmdExecutor = this.Executor.GetMMManualModeCmdExecutor();
            this.PropValRW = this.MMAutoModeCmdExecutor.GetUIDataObjPropValRW();
            if (this.PropValRW != null)
                this.PropValRW.UIDataObjPropValChangedEvent += doUIDataObjPropValChangedEvent;
        }

        private void doUIDataObjPropValChangedEvent(object sender, ImePropValChangedEventArgs e)
        {
            MMRunMngMain.DoMMUIDataObjPropValChangedEvent(CapabData.Alias, CapabData.InstanceName, CapabData.MMNumber,
                e.ObjInstPropPath, e.Value, e.RaiseTime);
        }

        private void fillSubMMAliasDict()
        {
            usesSubMMDataDict = new Dictionary<SubMMAlias, UsesSubMMData>();
            usesSubMMDataDictA = new Dictionary<InnerAlias, UsesSubMMData>();
            if (this.CapabData.UsesSubMMs != null)
            {
                foreach (var usesSubMMData in this.CapabData.UsesSubMMs)
                {
                    if (usesSubMMData.SubMMAlias == SubMMAlias.Unknown)
                        continue;
                    usesSubMMDataDict[usesSubMMData.SubMMAlias] = usesSubMMData;
                    usesSubMMDataDictA[usesSubMMData.InnerAlias] = usesSubMMData;
                }
            }
        }

        private IMMCmdExecutor createMMCmdExecutor(IMachineModulesMng iMachineModulesMng)
        {
            IMMCmdExecutor iMMCmdExecutor = iMachineModulesMng.CreateMMCmdExecutor(this.CapabData.Alias, this.FactoryCfgInfo);
            return iMMCmdExecutor;
        }
        private void doGenNormalEvent(object sender, ImeGenNormalEventArgs e)
        {
            MMRunMngMain.DoMMGenNormalEvent(CapabData.Alias, CapabData.InstanceName, CapabData.MMNumber, e.EventKind, e.EventParam);
        }

        private void doCabilityEvent(object sender, ImeCabilityEventArgs e)
        {
            MMRunMngMain.DoOnReceiveImeCabilityEvent(CapabData.Alias, CapabData.MMNumber, e.EventID, e.EventParam);
        }

        private void doAlarmEvent(object sender, ImeAlarmEventArgs e)
        {
            MMRunMngMain.DoAlarmEvent(CapabData.Alias.ToString(), CapabData.InstanceName, CapabData.MMNumber.ToString(), ImeIOTConst.CompType_MMStr, e.EventID, e.AlarmKind, e.RaiseTime);
        }

        private IMachineModulesMng createMachineModulesMng(out CategoryID categoryID)
        {
            //复合机械模组只能在设备服务本地进程内执行，所以先判断是否为复合机械模组
            if (this.CapabData.MMDevCategory == CompDevCategory.Composite)
            {
                var iMachineModulesMng = ImeCompositeMMManager.CreateMachineModulesMng(this.CapabData.MMNumber, this.CapabData.BranchID, out categoryID);
                if (iMachineModulesMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的复合机械模组");

                return iMachineModulesMng;
            }
            else
            {
                if (this.CapabData.IsProxy)
                    return MachineModulesProxyManager.CreateMachineModulesRunTimeProxy(this.CapabData.ProcessID, this.CapabData.MMNumber, out categoryID);
                else
                {
                    var iMachineModulesMng = MachineModulesPluginManager.GetMachineModulesMng(this.CapabData.MMNumber, out categoryID);
                    if (iMachineModulesMng == null)
                        throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的机械模组插件");
                    return iMachineModulesMng;
                }
            }
        }

        /// <summary>
        ///  机械模组的机械模组能力事件列表
        /// </summary>
        public ImeCompEventDefInfoList CabilityEventDefInfoes { get; private set; }
        /// <summary>
        ///  机械模组的机械模组能力方法列表
        /// </summary>
        public ImeCompMethodDefInfoList CabilityMethodDefInfoes { get; private set; }
        /// <summary>
        /// 所属者种类
        /// </summary>
        public ImeMMBelongKind BelongKind { get; }
        /// <summary>
        /// 所属的机台编号列表
        /// </summary>
        public int[] MTNoes { get; }
        /// <summary>
        ///  是否包含指定的机台
        /// </summary>
        /// <param name="mtNo">机台编号</param>
        /// <returns>true:包含，false：不包含</returns>
        public bool ContainMTNo(int mtNo)
        {
            if (this.MTNoes == null)
                return false;
            foreach (int tmpMTNo in this.MTNoes)
            {
                if (tmpMTNo == mtNo)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 设备能力数据【机械模组】
        /// </summary>
        public ImeCapabData_MM CapabData { get; }
		/// <summary>
		/// 出厂配置信息,null表示使用缺省值
		/// </summary>
		public byte[] FactoryCfgInfo { get; private set; }
        /// <summary>
        /// 初始化配置信息,null表示使用缺省值
        /// </summary>
        public byte[] InitCfgInfo { get; private set; }
        /// <summary>
        /// 标定配置信息,null表示使用缺省值
        /// </summary>
        public byte[] CalibrationCfgInfo { get; private set; }
        /// <summary>
        ///  是否已经创建成功
        /// </summary>
        public bool HasCreated { get; private set; }
        /// <summary>
        /// 机械模组名称
        /// </summary>
        public string MMName { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public CategoryID CategoryID { get; set; }
        /// <summary>
        /// 机械模组当前工作状态
        /// </summary>
        public ImeWorkStatus WorkStatus { get; private set; }

        private bool _firstAttempt = true;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns>初始化结果，true:初始化成功，false：初始化失败</returns>
        public bool Init()
        {
            if (!checkGetCabilityDefInfo())
                return false;

            //开始初始化
            if (this.Executor != null)
            {
                // 仅在首次调用时设置 Initing
                if (_firstAttempt)
                {
                    this.SetWorkStatus(ImeWorkStatus.Initing);
                    _firstAttempt = false;
                }
                this.Executor.Init(InitCfgInfo, callBack);
            }

            // 设置创建完成
            this.HasCreated = true;
            this.SetWorkStatus(ImeWorkStatus.Stop);

            return true;
        }

        private bool checkGetCabilityDefInfo()
        {
            try
            {
                IMachineModulesMng iMachineModulesRunTime = createMachineModulesMng(out _);
                IMachineModulesCabilityDef iMachineModulesCabilityDef = iMachineModulesRunTime.CretaeCabilityDef();
                this.CabilityMethodDefInfoes = iMachineModulesCabilityDef.Methods;
                if (this.CabilityMethodDefInfoes == null)
                    this.CabilityMethodDefInfoes = new ImeCompMethodDefInfoList();
                this.CabilityEventDefInfoes = iMachineModulesCabilityDef.Events;
                if (this.CabilityEventDefInfoes == null)
                    this.CabilityEventDefInfoes = new ImeCompEventDefInfoList();
                this.CabilityEventDefInfoes.AddRange(this.CabilityMethodDefInfoes.GetFinishedEventDefInfoes());

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 设置机械模组当前工作状态
        /// </summary>
        /// <param name="workStatus">机械模组当前工作状态</param>
        public void SetWorkStatus(ImeWorkStatus workStatus)
        {
            workStatus = this.WorkStatus.GetCurSetWorkStatus(workStatus);
            if (this.WorkStatus == workStatus)
                return;
            this.WorkStatus = workStatus;
            if (this.WorkStatus != ImeWorkStatus.Fail)
                CurExceptionMsg = null;
            if (AfterWorkStatusChanged != null)
                AfterWorkStatusChanged(this, new ImeMMWorkStatusChangedEventArgs(CapabData.Alias, CapabData.MMNumber, workStatus));

        }
        /// <summary>
        /// 机械模组工作状态改变事件
        /// </summary>
        public event ImeMMWorkStatusChangedEventHandler AfterWorkStatusChanged;

        /// <summary>
        /// 当前异常信息
        /// </summary>
        public string CurExceptionMsg { get; set; }

        ///<summary>
        /// 机械模组命令执行对象实例
        /// </summary>
        public IMMCmdExecutor Executor { get; private set; }
        /// <summary>
        /// 机械模组自动模式命令执行对象接口实例
        /// </summary>
        public IMMAutoModeCmdExecutor MMAutoModeCmdExecutor { get; private set; }
        /// <summary>
        /// 组件界面数据对象属性读写接口实例
        /// </summary>
        public ICompUIDataObjPropValRW PropValRW { get; private set; }
        ///<summary>
        /// 机械模组自动模式命令执行对象接口实例
        /// </summary>
        public IMMManualModeCmdExecutor MMManualModeCmdExecutor { get; private set; }



        /// <summary>
        /// 执行机械模组能力方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        public void ExecMMCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");

            Task.Run(() =>
            {
                try
                {
                    GFBaseTypeParamValueList result = null;
                    try
                    {
                        result = MMAutoModeCmdExecutor.ExecCabilityMethod(methodID, param);
                        if (result == null)
                        {
                            result = new GFBaseTypeParamValueList();
                        }
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecSuccessID, new GriffinsBaseValue(true)));
                    }
                    catch (Exception e)
                    {
                        if (result == null)
                        {
                            result = new GFBaseTypeParamValueList();
                        }
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecSuccessID, new GriffinsBaseValue(false)));
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecErrorMsg, new GriffinsBaseValue(e.Message)));
                        LogFileWiteManager.WriteErrorLog(e.Message);
                    }
                    //执行能力方法执行完成事件
                    string eventID = ImeCompMethodDefInfo.GetFinishedEventID(methodID);
                    doCabilityEvent(null, new ImeCabilityEventArgs(eventID, result));
                }
                catch (GriffinsImeIOTException err1)
                {
                    string errMsg = $"错误码：{err1.ErrCode}，{err1.Message}";
                    LogFileWiteManager.WriteErrorLog(errMsg);
                    var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, errMsg, true);
                    doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                }
                catch (Exception err2)
                {
                    LogFileWiteManager.WriteErrorLog(err2.Message);
                    var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, err2.Message, true);
                    doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                }
            });
        }

        /// <summary>
        /// 执行机械模组能力方法(同步)
        /// 执行完后不触发能力事件
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        public GFBaseTypeParamValueList ExecMMCabilityMethodSync(string methodID, GFBaseTypeParamValueList param)
        {
            if (!HasCreated)
                throw new Exception("机械模组实例别名对应的机械模组运行实例还没有创建成功");

            try
            {
                GFBaseTypeParamValueList result = MMAutoModeCmdExecutor.ExecCabilityMethod(methodID, param);
                return result;
            }
            catch (GriffinsImeIOTException err1)
            {
                string errMsg = $"错误码：{err1.ErrCode}，{err1.Message}";
                LogFileWiteManager.WriteErrorLog(errMsg);
                var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, errMsg, true);
                doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                throw;
            }
            catch (Exception err2)
            {
                LogFileWiteManager.WriteErrorLog(err2.Message);
                var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, err2.Message, true);
                doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                throw;
            }
        }

        /// <summary>
        /// 获取能力事件ID对应的机械模组的能力事件定义信息
        /// </summary>
        /// <param name="eventID">能力事件ID</param>
        /// <returns>能力事件ID对应的机械模组的能力事件定义信息</returns>
        public ImeCompEventDefInfo GetCabilityEventDefInfo(string eventID)
        {
            if (this.CabilityEventDefInfoes == null)
                return null;
            return this.CabilityEventDefInfoes.Find(eventID);
        }

        /// <summary>
        /// 获取能力方法ID对应的机械模组的能力方法定义信息
        /// </summary>
        /// <param name="methodID">能力方法ID</param>
        /// <returns>能力方法ID对应的机械模组的能力方法定义信息</returns>
        public ImeCompMethodDefInfo GetCabilityMethodDefInfo(string methodID)
        {
            if (this.CabilityMethodDefInfoes == null)
                return null;
            return this.CabilityMethodDefInfoes.Find(methodID);
        }

        /// <summary>
        ///  执行接收到子机械模组事件
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="eventID">事件ID</param>
        /// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
        public void DoOnReceiveSubMMEvent(SubMMAlias subMMAlias, int eventID, GFBaseTypeParamValueList eventParam)
        {
            if (MMAutoModeCmdExecutor != null)
            {
                if (!usesSubMMDataDict.ContainsKey(subMMAlias))
                    throw new Exception("该机械模组不使用指定子机械模组别名对应的子机械模组（复合子机械模组）");
                MMAutoModeCmdExecutor.ExecSubMMEvent(usesSubMMDataDict[subMMAlias].InnerAlias, eventID, eventParam);
            }
        }

        /// <summary>
        ///  执行子机械模组能力事件
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="eventID">能力事件ID</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        public void DoSubMMCabilityEvent(SubMMAlias subMMAlias, string eventID, GFBaseTypeParamValueList eventParam)
        {
            if (MMAutoModeCmdExecutor != null)
            {
                if (!usesSubMMDataDict.ContainsKey(subMMAlias))
                    throw new Exception("该机械模组不使用指定子机械模组别名对应的子机械模组（复合子机械模组）");
                MMAutoModeCmdExecutor.ExecSubMMCabilityEvent(usesSubMMDataDict[subMMAlias].InnerAlias, eventID, eventParam);
            }
        }

        /// <summary>
        /// 获取内部别名对应的子机械模组别名
        /// </summary>
        /// <param name="innerAlias">内部别名</param>
        /// <param name="isSubMM">是否为子机械模组，true:是，false：不是</param>
        /// <returns>内部别名对应的子机械模组别名，如果不存在返回SubMMAlias.Unknown</returns>
        public SubMMAlias GetSubMMAlias(InnerAlias innerAlias, out bool isSubMM)
        {
            if (this.usesSubMMDataDictA.ContainsKey(innerAlias))
            {
                isSubMM = true;
                return this.usesSubMMDataDictA[innerAlias].SubMMAlias;
            }
            else
            {
                isSubMM = false;
                return SubMMAlias.Unknown;
            }
        }

        #region  设置工作状态

        public void StartWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Working)
                {
                    this.MMAutoModeCmdExecutor.StartWork();
                    this.SetWorkStatus(ImeWorkStatus.Working);
                }
            });
        }

		public void EStopWork()
		{
			Task.Run(() =>
			{
				this.MMAutoModeCmdExecutor.EStop();
				//this.SetWorkStatus(ImeWorkStatus.Stop);
			});
		}

		public void StopWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Stop)
                {
                    this.MMAutoModeCmdExecutor.StopWork();
                    this.SetWorkStatus(ImeWorkStatus.Stop);
                }
            });
        }

        public void AfterStopWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Stop)
                {
                    this.MMAutoModeCmdExecutor.AfterStopWork();
                }
            });
        }

        public void Pause()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus == ImeWorkStatus.Working)
                {
                    this.MMAutoModeCmdExecutor.Pause();
                    this.SetWorkStatus(ImeWorkStatus.Pause);
                }
            });
        }

        public void Resume()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus == ImeWorkStatus.Pause)
                {
                    this.MMAutoModeCmdExecutor.Resume();
                    this.SetWorkStatus(ImeWorkStatus.Working);
                }
            });
        }

        public void SetRunMode(ImeRunMode imeRunMode)
        {
            Task.Run(() =>
            {
                this.MMAutoModeCmdExecutor.SetRunMode(imeRunMode);
            });
        }
        #endregion

        #region 重新初始化清除旧的事件绑定

        public void Dispose()
        {
            if (this.MMAutoModeCmdExecutor != null)
            {
                this.MMAutoModeCmdExecutor.GenNormalEvent -= this.doGenNormalEvent;
                this.MMAutoModeCmdExecutor.CabilityEvent -= this.doCabilityEvent;
                this.MMAutoModeCmdExecutor.AlarmEvent -= this.doAlarmEvent;
            }
            if (this.PropValRW != null)
            {
                this.PropValRW.UIDataObjPropValChangedEvent -= doUIDataObjPropValChangedEvent;
            }
            usesSubMMDataDict?.Clear();
            usesSubMMDataDictA?.Clear();
            try
            {
                this.Executor.Dispose();
            }
            catch { }
            this.callBack.Dispose();
            this.MMAutoModeCmdExecutor = null;
            this.MMManualModeCmdExecutor = null;
            this.Executor = null;
            this.PropValRW = null;
            this.callBack = null;
        }

        #endregion
    }

    /// <summary>
    /// 子机械模组运行信息
    /// </summary>
    internal class SubMMRunInfo
    {
        private Dictionary<SubMMAlias, UsesSubMMData> usesSubMMDataDict;
        private Dictionary<InnerAlias, UsesSubMMData> usesSubMMDataDictA;
        private SubMMCmdExecutorCallBack callBack;
        private InspectionCalibrationCmdExecutorCallBack inspCalibCallBack;

		/// <summary>
		/// 创建 SubMMRunInfo 新实例
		/// </summary>
		/// <param name="belongKind">所属者种类</param>
		/// <param name="mtNoes">所属的机台编号列表</param>
		/// <param name="capabData">设备能力数据【子机械模组】</param>
		/// <param name="factoryCfgInfo"> 出厂配置信息, null表示使用缺省值</param>
		/// <param name="initCfgInfo"> 初始化配置信息, null表示使用缺省值</param>
		/// <param name="calibrationCfgInfo"> 标定配置信息, null表示使用缺省值</param>
		public SubMMRunInfo(ImeMMBelongKind belongKind, int[] mtNoes, ImeCapabData_SubMM capabData, byte[] factoryCfgInfo, byte[] initCfgInfo, byte[] calibrationCfgInfo)
        {
            this.BelongKind = belongKind;
            this.MTNoes = mtNoes;
            this.CapabData = capabData;
            this.HasCreated = false;
            this.WorkStatus = ImeWorkStatus.Unknown;
            this.CurExceptionMsg = null;
            this.ParentMMRunInfoes = new List<MMRunInfo>();
            this.FactoryCfgInfo = factoryCfgInfo;
            this.InitCfgInfo = initCfgInfo;
            this.CalibrationCfgInfo = calibrationCfgInfo;
            callBack = new SubMMCmdExecutorCallBack(capabData.SubMMModel, capabData.Alias, capabData.BranchID, capabData.InstanceName, belongKind, mtNoes);
            fillSubMMAliasDict();

            this.SetWorkStatus(ImeWorkStatus.Creating);
            ISubMachineModulesDefMng iSubMachineModulesDefMng = createSubMachineModulesMng(out CategoryID categoryID);
            this.CategoryID = categoryID;
            this.SubMMName = iSubMachineModulesDefMng.SubMMName;
            var iSubMachineModulesObjCmdExecutorMng = createSubMachineModulesObjCmdExecutorMng();
            this.Executor = createSubMMCmdExecutor(iSubMachineModulesObjCmdExecutorMng);
            this.SubMMManualModeCmdExecutor = this.Executor.GetSubMMManualModeCmdExecutor();

            this.SubMMAutoModeCmdExecutor = this.Executor.GetSubMMAutoModeCmdExecutor();
            this.SubMMAutoModeCmdExecutor.GenNormalEvent += this.doGenNormalEvent;
            this.SubMMAutoModeCmdExecutor.CabilityEvent += this.doCabilityEvent;
            this.SubMMAutoModeCmdExecutor.AlarmEvent += this.doAlarmEvent;

            this.PropValRW = this.SubMMAutoModeCmdExecutor.GetUIDataObjPropValRW();
            if (this.PropValRW != null)
                this.PropValRW.UIDataObjPropValChangedEvent += doUIDataObjPropValChangedEvent;

            var iInspectionCalibrationParamCollectObjMng = createInspectionCalibrationParamCollectObjMng();
            if (iInspectionCalibrationParamCollectObjMng != null)
            {
                this.InspectionCalibrationCmdExecutor = iInspectionCalibrationParamCollectObjMng.CreateInspectionCalibrationCmdExecutor(capabData.Alias, factoryCfgInfo, calibrationCfgInfo);
                inspCalibCallBack = new InspectionCalibrationCmdExecutorCallBack(capabData.SubMMModel, capabData.Alias, capabData.InstanceName);
			}
        }

        private void doUIDataObjPropValChangedEvent(object sender, ImePropValChangedEventArgs e)
        {
            MMRunMngMain.DoSubMMUIDataObjPropValChangedEvent(CapabData.Alias, CapabData.InstanceName, CapabData.SubMMModel,
                e.ObjInstPropPath, e.Value, e.RaiseTime);
        }


        private void fillSubMMAliasDict()
        {
            usesSubMMDataDict = new Dictionary<SubMMAlias, UsesSubMMData>();
            usesSubMMDataDictA = new Dictionary<InnerAlias, UsesSubMMData>();
            if (this.CapabData.SubMMDevCategory != CompDevCategory.Composite)
                return;
            if (this.CapabData.UsesSubMMs != null)
            {
                foreach (var usesSubMMData in this.CapabData.UsesSubMMs)
                {
                    usesSubMMDataDict[usesSubMMData.SubMMAlias] = usesSubMMData;
                    usesSubMMDataDictA[usesSubMMData.InnerAlias] = usesSubMMData;
                }
            }
        }

        /// <summary>
        /// 创建子机械模组（复合子机械模组）命令执行对象接口
        /// </summary>
        /// <returns></returns>
        private ISubMMCmdExecutor createSubMMCmdExecutor(ISubMachineModulesObjCmdExecutorMng iSubMachineModulesObjCmdExecutorMng)
        {
            ISubMMCmdExecutor iSubMMCmdExecutor = iSubMachineModulesObjCmdExecutorMng.CreateSubMMCmdExecutor(this.CapabData.Alias, this.FactoryCfgInfo);
            return iSubMMCmdExecutor;
        }
        private void doGenNormalEvent(object sender, ImeGenNormalEventArgs e)
        {
            MMRunMngMain.DoSubMMGenNormalEvent(CapabData.Alias, CapabData.InstanceName, CapabData.SubMMModel, e.EventKind, e.EventParam);
            foreach (var m in ParentMMRunInfoes)
                m.DoOnReceiveSubMMEvent(CapabData.Alias, e.EventKind, e.EventParam);
        }

        private void doCabilityEvent(object sender, ImeCabilityEventArgs e)
        {
            foreach (var m in ParentMMRunInfoes)
                m.DoSubMMCabilityEvent(CapabData.Alias, e.EventID, e.EventParam);
        }

        private void doAlarmEvent(object sender, ImeAlarmEventArgs e)
        {
            MMRunMngMain.DoAlarmEvent(CapabData.Alias.ToString(), CapabData.InstanceName, CapabData.SubMMModel.ToString(), ImeIOTConst.CompType_SubMMStr, e.EventID, e.AlarmKind, e.RaiseTime);
        }

        /// <summary>
        /// 创建子机械模组（复合子机械模组）定义接口
        /// </summary>
        /// <param name="categoryID">分类ID</param>
        /// <returns>子机械模组管理对象接口</returns>
        private ISubMachineModulesDefMng createSubMachineModulesMng(out CategoryID categoryID)
        {
            //复合子机械模组只能在设备服务本地进程内执行，所以先判断是否为复合子机械模组
            if (this.CapabData.SubMMDevCategory == CompDevCategory.Composite)
            {
                var iSubMachineModulesDefMng = ImeCompositeSubMMManager.CreateSubMMMng(this.CapabData.SubMMModel, this.CapabData.BranchID, out categoryID);
                if (iSubMachineModulesDefMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的复合子机械模组");
                return iSubMachineModulesDefMng;
            }

            if (this.CapabData.IsProxy)
                return SubMachineModulesProxyManager.CreateSubMachineModulesMngProxy(this.CapabData.ProcessID, this.CapabData.SubMMModel, out categoryID);
            else
            {
                var iSubMachineModulesDefMng = SubMachineModulesDefPluginManager.GetSubMachineModulesDefMng(this.CapabData.SubMMModel, out categoryID);
                if (iSubMachineModulesDefMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的子机械模组插件");
                return iSubMachineModulesDefMng;
            }
        }

		/// <summary>
		/// 创建子机械模组（复合子机械模组）子机械模组对象命令执行管理接口实例
		/// </summary>
		/// <returns>子机械模组对象命令执行管理接口实例</returns>
		private ISubMachineModulesObjCmdExecutorMng createSubMachineModulesObjCmdExecutorMng()
		{
			//复合子机械模组只能在设备服务本地进程内执行，所以先判断是否为复合子机械模组
			if (this.CapabData.SubMMDevCategory == CompDevCategory.Composite)
			{
				var iSubMachineModulesObjCmdExecutorMng = ImeCompositeSubMMManager.CreateSubMachineModulesObjCmdExecutorMng(this.CapabData.SubMMModel, this.CapabData.BranchID);
				if (iSubMachineModulesObjCmdExecutorMng == null)
					throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的复合子机械模组");
				return iSubMachineModulesObjCmdExecutorMng;
			}

			if (this.CapabData.IsProxy)
				return SubMachineModulesProxyManager.CreateSubMachineModulesObjCmdExecutorMng(this.CapabData.ProcessID, this.CapabData.SubMMModel);
			else
			{
				var iSubMachineModulesObjCmdExecutorMng = SubMachineModulesPluginManager.GetSubMachineModulesObjCmdExecutorMng(this.CapabData.SubMMModel, this.CapabData.SubMMObjID);
				if (iSubMachineModulesObjCmdExecutorMng == null)
					throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的子机械模组插件");
				return iSubMachineModulesObjCmdExecutorMng;
			}
		}

        /// <summary>
        /// 创建子机械模组（复合子机械模组）子机械模组对象命令执行管理接口实例
        /// </summary>
        /// <returns>子机械模组对象命令执行管理接口实例</returns>
        private IInspectionCalibrationParamCollectObjMng createInspectionCalibrationParamCollectObjMng()
        {
            //复合子机械模组只能在设备服务本地进程内执行，所以先判断是否为复合子机械模组
            if (this.CapabData.SubMMDevCategory == CompDevCategory.Composite)
            {
                var iInspectionCalibrationParamCollectObjMng = ImeCompositeSubMMManager.CreateInspectionCalibrationParamCollectObjMng(this.CapabData.SubMMModel, this.CapabData.BranchID);

                return iInspectionCalibrationParamCollectObjMng;
            }

            if (this.CapabData.IsProxy)
                return SubMachineModulesProxyManager.CreateInspectionCalibrationParamCollectObjMng(this.CapabData.ProcessID, this.CapabData.SubMMModel);
            else
            {
                var iInspectionCalibrationParamCollectObjMng = SubMachineModulesPluginManager.GetInspectionCalibrationParamCollectObjMng(this.CapabData.SubMMModel, this.CapabData.SubMMObjID);
                ;
                return iInspectionCalibrationParamCollectObjMng;
            }
        }

		/// <summary>
		/// 实例所属者种类
		/// </summary>
		public ImeMMBelongKind BelongKind { get; }
        /// <summary>
        /// 所属的机台编号列表
        /// </summary>
        public int[] MTNoes { get; }
        /// <summary>
        ///  是否包含指定的机台
        /// </summary>
        /// <param name="mtNo">机台编号</param>
        /// <returns>true:包含，false：不包含</returns>
        public bool ContainMTNo(int mtNo)
        {
            if (this.MTNoes == null)
                return false;
            foreach (int tmpMTNo in this.MTNoes)
            {
                if (tmpMTNo == mtNo)
                    return true;
            }
            return false;
        }

        /// <summary>
        ///  子机械模组的能力事件列表
        /// </summary>
        public ImeCompEventDefInfoList CabilityEventDefInfoes { get; private set; }
        /// <summary>
        ///  子机械模组的能力方法列表
        /// </summary>
        public ImeCompMethodDefInfoList CabilityMethodDefInfoes { get; private set; }
        /// <summary>
        /// 设备能力数据【子机械模组】
        /// </summary>
        public ImeCapabData_SubMM CapabData { get; }
		/// <summary>
		/// 出厂配置信息,null表示使用缺省值
		/// </summary>
		public byte[] FactoryCfgInfo { get; private set; }
        /// <summary>
        /// 初始化配置信息,null表示使用缺省值
        /// </summary>
        public byte[] InitCfgInfo { get; private set; }
        /// <summary>
        /// 标定配置信息,null表示使用缺省值
        /// </summary>
        public byte[] CalibrationCfgInfo { get; private set; }
        /// <summary>
        ///  是否已经创建成功
        /// </summary>
        public bool HasCreated { get; private set; }

        /// <summary>
        /// 子机械模组名称
        /// </summary>
        public string SubMMName { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public CategoryID CategoryID { get; set; }
        /// <summary>
        /// 子机械模组当前工作状态
        /// </summary>
        public ImeWorkStatus WorkStatus { get; private set; }

        private bool _firstAttempt = true;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns>初始化结果，true:初始化成功，false：初始化失败</returns>
        public bool Init()
        {
            if (!checkGetCabilityDefInfo())
                return false;

            //开始初始化
            if (this.Executor != null)
            {
                // 仅在首次调用时设置 Initing
                if (_firstAttempt)
                {
                    this.SetWorkStatus(ImeWorkStatus.Initing);
                    _firstAttempt = false;
                }
                this.Executor.Init(this.InitCfgInfo, callBack);
				this.InspectionCalibrationCmdExecutor?.Init(this.InitCfgInfo, inspCalibCallBack);
			}

            this.HasCreated = true;
            SetWorkStatus(ImeWorkStatus.Stop);

            return true;
        }

        private bool checkGetCabilityDefInfo()
        {
            try
            {
				ISubMachineModulesDefMng iSubMachineModulesDefMng = createSubMachineModulesMng(out _);
                ISubMachineModulesCabilityDef iSubMachineModulesCabilityDef = iSubMachineModulesDefMng.CretaeCabilityDef();
                this.CabilityEventDefInfoes = iSubMachineModulesCabilityDef.Events;
                this.CabilityMethodDefInfoes = iSubMachineModulesCabilityDef.Methods;
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 设置子机械模组当前工作状态
        /// </summary>
        /// <param name="workStatus">子机械模组当前工作状态</param>
        public void SetWorkStatus(ImeWorkStatus workStatus)
        {
            workStatus = this.WorkStatus.GetCurSetWorkStatus(workStatus);
            if (this.WorkStatus == workStatus)
                return;
            this.WorkStatus = workStatus;
            if (this.WorkStatus != ImeWorkStatus.Fail)
                CurExceptionMsg = null;
            if (AfterWorkStatusChanged != null)
                AfterWorkStatusChanged(this, new ImeSubMMWorkStatusChangedEventArgs(CapabData.Alias, CapabData.SubMMModel, workStatus));

        }
        /// <summary>
        /// 子机械模组工作状态改变事件
        /// </summary>
        public event ImeSubMMWorkStatusChangedEventHandler AfterWorkStatusChanged;
        /// <summary>
        /// 当前异常信息
        /// </summary>
        public string CurExceptionMsg { get; set; }
        /// <summary>
        /// 子机械模组（复合子机械模组）运行时回调接口实例
        /// </summary>
        public ISubMMCmdExecutor Executor { get; private set; }
        /// <summary>
        /// 子机械模组（复合子机械模组）手动模式命令执行对象接口实例
        /// </summary>
        public ISubMMManualModeCmdExecutor SubMMManualModeCmdExecutor { get; private set; }
        /// <summary>
        /// 组件界面数据对象属性读写接口实例
        /// </summary>
        public ICompUIDataObjPropValRW PropValRW { get; private set; }
        ///<summary>
        /// 子机械模组（复合子机械模组）自动模式命令执行对象接口实例
        /// </summary>
        public ISubMMAutoModeCmdExecutor SubMMAutoModeCmdExecutor { get; private set; }
        /// <summary>
        /// 检测标定命令执行接口
        /// </summary>
        public IInspectionCalibrationCmdExecutor InspectionCalibrationCmdExecutor {  get; private set; }

		/// <summary>
		///  使用到该实例的父机械模组运行信息列表
		/// </summary>
		public List<MMRunInfo> ParentMMRunInfoes { get; private set; }


        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        public void ExecSubMMCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            ImeCompMethodDefInfo methodDefInfo = this.GetCabilityMethodDefInfo(methodID);
            if (methodDefInfo == null)
                throw new Exception("不存在指定能力方法ID对应的子机械模组能力方法定义信息");
            Task.Run(async () =>
            {
                try
                {
                    GFBaseTypeParamValueList result = null;
                    try
                    {
                        if (!methodDefInfo.IsAsyn)
                            result = SubMMAutoModeCmdExecutor.ExecCabilityMethod(methodID, param);
                        else
                        {
                            result = await SubMMAutoModeCmdExecutor.AsynExecCabilityMethod(methodID, param);
                        }
                        if (result == null)
                        {
                            result = new GFBaseTypeParamValueList();
                        }
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecSuccessID, new GriffinsBaseValue(true)));
                    }
                    catch (Exception e)
                    {
                        if (result == null)
                        {
                            result = new GFBaseTypeParamValueList();
                        }
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecSuccessID, new GriffinsBaseValue(false)));
                        result.Add(new GFBaseTypeParamValue(ImeCabilityEventArgs.MethodExecErrorMsg, new GriffinsBaseValue(e.Message)));
                        LogFileWiteManager.WriteErrorLog(e.Message);
                    }
                    //执行能力方法执行完成事件
                    string eventID = ImeCompMethodDefInfo.GetFinishedEventID(methodID);
                    doCabilityEvent(null, new ImeCabilityEventArgs(eventID, result));
                }
                catch (GriffinsImeIOTException ex1)
                {
                    string errMsg = $"错误码：{ex1.ErrCode}，{ex1.Message}";
                    LogFileWiteManager.WriteErrorLog(errMsg);
                    var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, errMsg, true);
                    doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                }
                catch (Exception ex2)
                {
                    LogFileWiteManager.WriteErrorLog(ex2.Message);
                    var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, ex2.Message, true);
                    doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                }
            });
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法(同步)
        /// 执行完不触发能力事件
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecSubMMCabilityMethodSync(string methodID, GFBaseTypeParamValueList param)
        {
            if (!HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            ImeCompMethodDefInfo methodDefInfo = this.GetCabilityMethodDefInfo(methodID);
            if (methodDefInfo == null)
                throw new Exception("不存在指定能力方法ID对应的子机械模组能力方法定义信息");
            try
            {
                GFBaseTypeParamValueList result = null;
                if (!methodDefInfo.IsAsyn)
                    result = SubMMAutoModeCmdExecutor.ExecCabilityMethod(methodID, param);
                else
                {
                    result = Task.Run(() =>
                        SubMMAutoModeCmdExecutor.AsynExecCabilityMethod(methodID, param)
                    ).GetAwaiter().GetResult();
                }
                return result;
            }
            catch (GriffinsImeIOTException ex1)
            {
                string errMsg = $"错误码：{ex1.ErrCode}，{ex1.Message}";
                LogFileWiteManager.WriteErrorLog(errMsg);
                var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, errMsg, true);
                doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                throw;
            }
            catch (Exception ex2)
            {
                LogFileWiteManager.WriteErrorLog(ex2.Message);
                var imeMonitorMsg = new IGNEventParam_ImeMonitorMsg(DateTime.Now, ex2.Message, true);
                doGenNormalEvent(null, new ImeGenNormalEventArgs(IGNEventParam_ImeMonitorMsg.EventKind, imeMonitorMsg.ToGFBaseTypeParamValues()));
                throw;
            }
        }
        /// <summary>
        /// 获取能力事件ID对应的子机械模组的能力事件定义信息
        /// </summary>
        /// <param name="eventID">能力事件ID</param>
        /// <returns>能力事件ID对应的子机械模组的能力事件定义信息</returns>
        public ImeCompEventDefInfo GetCabilityEventDefInfo(string eventID)
        {
            if (this.CabilityEventDefInfoes == null)
                return null;
            return this.CabilityEventDefInfoes.Find(eventID);
        }

        /// <summary>
        /// 获取能力方法ID对应的子机械模组的能力方法定义信息
        /// </summary>
        /// <param name="methodID">能力方法ID</param>
        /// <returns>能力方法ID对应的子机械模组的能力方法定义信息</returns>
        public ImeCompMethodDefInfo GetCabilityMethodDefInfo(string methodID)
        {
            if (this.CabilityMethodDefInfoes == null)
                return null;
            return this.CabilityMethodDefInfoes.Find(methodID);
        }

        /// <summary>
        /// 获取内部别名对应的子机械模组别名
        /// </summary>
        /// <param name="innerAlias">内部别名</param>
        /// <param name="isSubMM">是否为子机械模组，true:是，false：不是</param>
        /// <returns>内部别名对应的子机械模组别名，如果不存在返回SubMMAlias.Unknown</returns>
        public SubMMAlias GetSubMMAlias(InnerAlias innerAlias, out bool isSubMM)
        {
            if (this.usesSubMMDataDictA.TryGetValue(innerAlias, out UsesSubMMData usesSubMMData))
            {
                isSubMM = true;
                return usesSubMMData.SubMMAlias;
            }
            else
            {
                isSubMM = false;
                return SubMMAlias.Unknown;
            }
        }

        #region  设置工作状态

        public void StartWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Working)
                {
                    this.SubMMAutoModeCmdExecutor.StartWork();
                    this.SetWorkStatus(ImeWorkStatus.Working);
                }
            });
        }

		public void EStopWork()
		{
			Task.Run(() =>
			{
				this.SubMMAutoModeCmdExecutor.EStop();
				//this.SetWorkStatus(ImeWorkStatus.Stop);
			});
		}

		public void StopWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Stop)
                {
                    this.SubMMAutoModeCmdExecutor.StopWork();
                    this.SetWorkStatus(ImeWorkStatus.Stop);
                }
            });
        }

        public void AfterStopWork()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus != ImeWorkStatus.Stop)
                {
                    this.SubMMAutoModeCmdExecutor.AfterStopWork();
                }
            });
        }

        public void Pause()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus == ImeWorkStatus.Working)
                {
                    this.SubMMAutoModeCmdExecutor.Pause();
                    this.SetWorkStatus(ImeWorkStatus.Pause);
                }
            });
        }

        public void Resume()
        {
            Task.Run(() =>
            {
                if (this.WorkStatus == ImeWorkStatus.Pause)
                {
                    this.SubMMAutoModeCmdExecutor.Resume();
                    this.SetWorkStatus(ImeWorkStatus.Working);
                }
            });
        }

        public void SetRunMode(ImeRunMode imeRunMode)
        {
            Task.Run(() =>
            {
                this.SubMMAutoModeCmdExecutor.SetRunMode(imeRunMode);
            });
        }
        #endregion

        #region 重新初始化清除旧的事件绑定

        public void Dispose()
        {
            if (this.SubMMAutoModeCmdExecutor != null)
            {
                this.SubMMAutoModeCmdExecutor.GenNormalEvent -= this.doGenNormalEvent;
                this.SubMMAutoModeCmdExecutor.CabilityEvent -= this.doCabilityEvent;
                this.SubMMAutoModeCmdExecutor.AlarmEvent -= this.doAlarmEvent;
            }
            if (this.PropValRW != null)
            {
                this.PropValRW.UIDataObjPropValChangedEvent -= doUIDataObjPropValChangedEvent;
            }
            ParentMMRunInfoes.Clear();
            try
            {
                this.Executor.Dispose();
            }
            catch { }
            this.callBack.Dispose();
            ParentMMRunInfoes = null;
            this.Executor = null;
            SubMMAutoModeCmdExecutor = null;
            SubMMManualModeCmdExecutor = null;
            this.PropValRW = null;
            this.callBack = null;
        }

        #endregion
    }

    /// <summary>
    /// 机械模组、子机械模组实例所属者种类
    /// </summary>
    public enum ImeMMBelongKind
    {
        /// <summary>
        ///  无
        /// </summary>
        None = 0,
        /// <summary>
        ///  机台私有
        /// </summary>
        PrivateMT = 1,
        /// <summary>
        ///  机台共用
        /// </summary>
        PublicMT = 2,
        /// <summary>
        ///  设备能力事件
        /// </summary>
        //ImeEvent = 3,
        /// <summary>
        ///  共用（设备能力事件和机台共用）
        /// </summary>
        //Public = 4,
    }
}
