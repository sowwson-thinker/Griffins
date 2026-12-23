using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal class SvrObjCallForMMProcessClient : ISvrObjCallForMMProcessClient
    {
        private ServerKindID serverKindID;
        private ServerObjectID serverID;
        private bool opened;
        private Guid handle;
        public SvrObjCallForMMProcessClient(ServerKindID serverKindID, ServerObjectID serverID) 
        {
            opened = false;
            this.serverKindID = serverKindID;
            this.serverID = serverID;
        }

        /// <summary>
        /// 打开
        /// </summary>
        void ISvrObjCallForMMProcessClient.Open()
        {
            handle = CallForMMProcessCmdExectorMng.Open(serverKindID, serverID);
            opened = true;
        }
        /// <summary>
        /// 关闭
        /// </summary>
        void ISvrObjCallForMMProcessClient.Close()
        {
            CallForMMProcessCmdExectorMng.Close(handle);
            opened = false;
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
            var cmdExector = CallForMMProcessCmdExectorMng.GetSvrObjCallForMMProcess(handle);
            return cmdExector.ExecCmd(cmdID, cmdParam,out jsResult,out errorMsg);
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
            var cmdExector = CallForMMProcessCmdExectorMng.GetSvrObjCallForMMProcess(handle);
            return cmdExector.ExecBigDataCmd(cmdID, cmdParam, bigData, out jsResult, out responseBigData, out errorMsg);
        }
    }
}
