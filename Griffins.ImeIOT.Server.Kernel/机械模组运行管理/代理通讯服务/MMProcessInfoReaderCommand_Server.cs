using GF_Gereric;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组进程信息读接口命令【服务端】
    /// </summary>
    internal static class MMProcessInfoReaderCommand_Server
    {
        public static bool IsMe(string funcCategoryID)
        {
            return string.Compare(funcCategoryID, CommCmd_MMProcessInfoReader.FuncCategoryID, true) == 0;
        }

        #region  【客户端→服务端】

        /// <summary>
        /// 【客户端→服务端】执行普通命令
        /// </summary>
        /// <param name="functionID">功能标识（大小写无关的字符串，去前后空字符，最长32个字符）</param>
        /// <param name="cmdInfo">命令内容（XML的字符串表示，结构和命令ID相关联）</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>执行结果（JSON的字符串表示，结构和命令ID相关联）</returns>
        public static string ExecNormalCommand(string functionID, string cmdInfo, int maxWaitingTime)
        {
            switch (functionID)
            {
                default:
                    throw new Exception("不认识的机械模组代理通讯命令");
            }
        }

        /// <summary>
        /// 【客户端→服务端】执行大数据参数命令
        /// </summary>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="bigData">大数据参数</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        public static byte[] ExecBigDataCommand(string functionID, string param, byte[] bigData, out string responseData, int maxWaitingTime)
        {
            switch (functionID)
            {
                default:
                    throw new Exception("不认识的机械模组代理通讯命令");
            }
        }
        #endregion

        #region  【服务端→客户端】

        /// <summary>
        /// 读指定机械模组进程ID对应的运行时机械模组进程数据
        /// </summary>
        /// <param name="processID">进程ID</param>
        /// <returns>机械模组进程数据</returns>
        public static ImeMMProcessData ReadRunTimeImeMMProcessData(string processID)
        {
            var param = new CommCmd_MMProcessInfoReader.ReadRunTimeImeMMProcessData_Param()
            {
            };
            var response = execSvrCbCommand<CommCmd_MMProcessInfoReader.ReadRunTimeImeMMProcessData_Param, CommCmd_MMProcessInfoReader.ReadRunTimeImeMMProcessData_Response>
                (processID, CommCmd_MMProcessInfoReader.FuncID_ReadRunTimeImeMMProcessData, param);
            return response.Data;
        }

        #region  公共方法
        /// <summary>
        /// 【服务端→客户端】执行回调普通命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>响应数据</returns>
        private static cmdAnsT execSvrCbCommand<cmdAskT, cmdAnsT>(string processID, string functionID, cmdAskT param, int maxWaitingTime = Timeout.Infinite)
            where cmdAskT : Cmd_Param_Base, new()
            where cmdAnsT : Cmd_Response_Base, new()
        {
            string resp = ImeMMProcessCmdExector_Svr.ExecSvrCbCommand(processID, CommCmd_MM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), maxWaitingTime);
            var response = JsonObjConvert.FromJSon<cmdAnsT>(resp);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return response;
        }

        /// <summary>
        /// 【服务端→客户端】执行回调大数据命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="functionID">功能ID（大小写无关的字符串，去前后空字符）</param>
        /// <param name="param">功能参数（JSON的字符串表示，结构和功能ID相关联）</param>
        /// <param name="bigData">大数据</param>
        /// <param name="response">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        private static byte[] execSvrCbBigDataCommand<cmdAskT, cmdAnsT>(string processID, string functionID, cmdAskT param, byte[] bigData, out cmdAnsT response, int maxWaitingTime)
            where cmdAskT : Cmd_Param_Base, new()
            where cmdAnsT : Cmd_Response_Base, new()
        {
            byte[] retData = ImeMMProcessCmdExector_Svr.ExecSvrCbBigDataCommand(processID, CommCmd_MM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), bigData, out string responseData, maxWaitingTime);
            response = JsonObjConvert.FromJSon<cmdAnsT>(responseData);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return retData;
        }
        #endregion

        #endregion      
    }
}
