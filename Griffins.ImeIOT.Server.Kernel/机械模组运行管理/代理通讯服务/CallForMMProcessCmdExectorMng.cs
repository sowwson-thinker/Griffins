using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    ///  机械模组进程调用命令执行对象管理对象
    /// </summary>
    internal static class CallForMMProcessCmdExectorMng
    {
        static CallForMMProcessCmdExectorMng()
        {
            overTimeProcessTask();
        }

        #region 超时命令执行对象处理
        private static void overTimeProcessTask()
        {
            Delegate_CreateTask noActiveMaintainDele = delegate ()
            {
                return new NoActivePersonProcesstain();
            };
            GriffinsTimeSpanTaskInfo griffinsTimeSpanTaskInfo = new GriffinsTimeSpanTaskInfo(noActiveMaintainDele);
            griffinsTimeSpanTaskInfo.TimeSpanMins = 60 * 6;
            griffinsTimeSpanTaskInfo.DoOnLastTimeNotFinished = false;
            griffinsTimeSpanTaskInfo.IsBackground = false;
            SvrTaskManager.AddTask(griffinsTimeSpanTaskInfo);
        }
        private class NoActivePersonProcesstain : IGriffinsTask
        {
            void IGriffinsTask.Exec()
            {
                //自动清除长时间没有使用的配置管理的对象

                autoCheckDelCallForMMProcessCmdExectorDict();
            }
        }

        #endregion

        private static ConcurrentDictionary<Guid, SvrObjCallForMMProcessCmdExector> handle_CmdExectorDict = new ConcurrentDictionary<Guid, SvrObjCallForMMProcessCmdExector>();

        private static void autoCheckDelCallForMMProcessCmdExectorDict()
        {
            List<Guid> handles = new List<Guid>();
            foreach (Guid handle in handle_CmdExectorDict.Keys)
            {
                TimeSpan ts = DateTime.Now - handle_CmdExectorDict[handle].LastUsesTime;
                if (ts.TotalMinutes > 60)
                    handles.Add(handle);
            }
            foreach (Guid handle in handles)
            {
                handle_CmdExectorDict.TryRemove(handle, out SvrObjCallForMMProcessCmdExector cmdExector);
                if (cmdExector != null)
                {
                    cmdExector.Close();
                }
            }
        }

        /// <summary>
        /// 打开
        /// </summary>
        /// <param name="serverKindID">服务种类标识</param>
        /// <param name="serverID">服务对象标识</param>
        /// <returns>机械模组进程调用命令执行对象实例句柄</returns>
        public static Guid Open(ServerKindID serverKindID, ServerObjectID serverID)
        {
            ServerObjectTag serverObjectTag = new ServerObjectTag(serverKindID, serverID);
            var cmdExector = new SvrObjCallForMMProcessCmdExector(serverObjectTag);
            cmdExector.Open();
            handle_CmdExectorDict.TryAdd(cmdExector.Handle, cmdExector);
            return cmdExector.Handle;
        }

        /// <summary>
        ///  关闭
        /// </summary>
        ///<param name="handle">机械模组进程调用命令执行对象实例句柄</param>
        public static void Close(Guid handle)
        {
            if (!handle_CmdExectorDict.ContainsKey(handle))
                return;
            handle_CmdExectorDict.TryRemove(handle, out SvrObjCallForMMProcessCmdExector cmdExector);
            if (cmdExector != null)
                cmdExector.Close();
        }

        /// <summary>
        /// 获取对象实例句柄对应的机械模组进程调用命令执行对象
        /// </summary>
        /// <param name="handle">机械模组进程调用命令执行对象实例句柄</param>
        /// <returns>对象实例句柄对应的机械模组进程调用命令执行对象</returns>
        public static ISvrObjCallForMMProcess GetSvrObjCallForMMProcess(Guid handle)
        {
            if (!handle_CmdExectorDict.ContainsKey(handle))
                throw new Exception("不存在对象实例句柄对应的机械模组进程调用命令执行对象实例");
            var cmdExector = handle_CmdExectorDict[handle];
            cmdExector.LastUsesTime = DateTime.Now;
            return cmdExector;
        }

        #region 内部类型

        /// <summary>
        /// 机械模组进程调用命令执行对象
        /// 说明：由于机械模组进程是通过调用机械模组进程命令方式来对设备进行配置的，而这些命令是无状态的，所以找个对象实例必须在服务端进行保存，因此需要提供
        /// 打开和关闭操作
        /// </summary>
        private class SvrObjCallForMMProcessCmdExector : ISvrObjCallForMMProcess
        {
            private bool opened;
            private ISvrObjCallForMMProcess iCallForMMProcess;
            /// <summary>
            /// 创建 SvrObjCallForMMProcessCmdExector 新实例
            /// </summary>
            /// <param name="serverObjectTag">服务对象标签</param>
            public SvrObjCallForMMProcessCmdExector(ServerObjectTag serverObjectTag)
            {
                this.ServerObjectTag = serverObjectTag;
                this.opened = false;
                this.iCallForMMProcess = null;
                this.Handle = Guid.NewGuid();
                this.LastUsesTime = DateTime.Now;
            }
            /// <summary>
            /// 服务端配置管理的对象句柄
            /// </summary>
            public Guid Handle { get; }
            /// <summary>
            /// 服务对象标签
            /// </summary>
            public ServerObjectTag ServerObjectTag { get; }
            /// <summary>
            ///  最后使用时间
            /// </summary>
            internal DateTime LastUsesTime { get; set; }
            /// <summary>
            /// 打开，
            /// </summary>
            public void Open()
            {
                object instance = ImeIOTKernel.IImeIOTKernelCallBack.IServiceProvider.GetDataSvr(this.ServerObjectTag.ServerKindID, this.ServerObjectTag.ServerID);
                if (!(instance is ISvrObjCallForMMProcess))
                    throw new Exception("指定的服务对象没有实现ICallForMMProcess接口");
                this.iCallForMMProcess = (ISvrObjCallForMMProcess)instance;
                this.opened = true;
            }
            /// <summary>
            /// 关闭，
            /// </summary>
            public void Close()
            {
                this.iCallForMMProcess = null;
                this.opened = false;
            }

            /// <summary>
            /// 执行命令
            /// </summary>
            /// <param name="cmdID">命令ID</param>
            /// <param name="cmdParam">命令参数（和命令ID对应的Json字符串）</param>
            /// <param name="jsResult">返回结果（和命令ID对应的Json字符串）</param>
            /// <param name="errorMsg">错误信息</param>
            /// <returns>错误码（0：成功， 其它：错误）</returns>
            int ISvrObjCallForMMProcess.ExecCmd(string cmdID, string cmdParam, out string jsResult, out string errorMsg)
            {
                if (!this.opened)
                    throw new Exception("请先执行打开操作");
                return this.iCallForMMProcess.ExecCmd(cmdID, cmdParam, out jsResult, out errorMsg);
            }

            /// <summary>
            /// 执行大数据命令
            /// </summary>
            /// <param name="cmdID">命令ID</param>
            /// <param name="cmdParam">命令参数（和命令ID对应的Json字符串）</param>
            /// <param name="bigData">大数据参数</param>
            /// <param name="jsResult">返回结果（和命令ID对应的Json字符串）</param>
            /// <param name="responseBigData">返回的大数据结果</param>
            /// <param name="errorMsg">错误信息</param>
            /// <returns>错误码（0：成功， 其它：错误）</returns>
            int ISvrObjCallForMMProcess.ExecBigDataCmd(string cmdID, string cmdParam, byte[] bigData, out string jsResult, out byte[] responseBigData, out string errorMsg)
            {
                if (!this.opened)
                    throw new Exception("请先执行打开操作");
                return this.iCallForMMProcess.ExecBigDataCmd(cmdID, cmdParam, bigData, out jsResult, out responseBigData, out errorMsg);
            }

        }

        #endregion
    }
}
