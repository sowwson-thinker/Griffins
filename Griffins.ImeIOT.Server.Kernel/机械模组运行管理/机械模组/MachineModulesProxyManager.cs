using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.IO;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组代理管理对象
    /// </summary>
    internal static class MachineModulesProxyManager
    {
        /// <summary>
        /// 创建机械模组运行时代理对象实例
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="categoryID">分类ID</param>
        /// <returns>机械模组运行时代理对象实例</returns>
        public static IMachineModulesMng CreateMachineModulesRunTimeProxy(string processID, MMNumber mmNumber, out CategoryID categoryID)
        {
            var mmProcessMMInfo = getMMProcessMMInfo_RunTime(processID, mmNumber);
            var machineModulesMngProxy = new MachineModulesMngProxy(processID, mmProcessMMInfo);
            categoryID = machineModulesMngProxy.CategoryID;
            return machineModulesMngProxy;
        }

        private static MMBaseInfo getMMProcessMMInfo_RunTime(string processID, MMNumber mmNumber)
        {
            MMBaseInfo mmProcessMMInfo = ImeMMProcessDataBuffer_RunTime.GetMMProcessMMInfo(processID, mmNumber);
            if (mmProcessMMInfo == null)
                mmProcessMMInfo = new MMBaseInfo(mmNumber, string.Format($"机械模组{mmNumber.ToString()}"));
            return mmProcessMMInfo;
        }
    }
}
