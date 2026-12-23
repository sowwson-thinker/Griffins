using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    ///  机械模组进程通讯服务主对象
    /// </summary>
    internal static class ImeMMProcessCommSvrMain
    {
        // 代理机械模组、子机械模组服务端通讯命令执行管理对象
        public static ImeMMProcessSvrCommCmdExecManager CommCmdExecManager { get; private set; }
		public static void Init()
        {
            CommCmdExecManager = new ImeMMProcessSvrCommCmdExecManager();
            ImeMMProcessCmdExector_Svr.Init();
        }

		/// <summary>
		/// 启动
		/// </summary>
		public static void Start()
        {
            CommCmdExecManager.Start();
        }

		/// <summary>
		/// 停止
		/// </summary>
		public static void Stop()
        {
            CommCmdExecManager.Stop();
        }

		/// <summary>
		/// 设置是否写调试日志
		/// </summary>
		/// <param name="writeDebugLog">是否写调试日志</param>
		public static void SetWriteDebugLog(bool writeDebugLog)
        {
            if (CommCmdExecManager != null)
                CommCmdExecManager.WriteDebugLog = writeDebugLog;
        }

		/// <summary>
		/// 创建机械模组进程信息读接口实例
		/// </summary>
		/// <returns>机械模组进程信息读接口实例</returns>
		public static IMMProcessInfoReader CreateMMProcessInfoReader()
        {
            return new MMProcessInfoReader();
        }
    }
}
