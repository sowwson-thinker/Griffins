using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal class VarValueRW : IVarValueRW
    {
        /// <summary>
        ///  设置变量值
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <param name="varValue">变量值</param>
        void IVarValueRW.SetVarValue(string varID, object varValue)
        {
            VarBufffer.SetVarValue(varID, varValue);
        }
        /// <summary>
        /// 获取变量值
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <returns>变量值</returns>
        object IVarValueRW.GetVarValue(string varID)
        {
            return VarBufffer.GetVarValue(varID);
        }

        /// <summary>
        ///  设置跨进程变量值(变量值平台自动转换为json字节数组存储，跨进程变量使用完成需要调用DisposeIPCVar进行释放)
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <param name="varValue">变量值</param>
        void IVarValueRW.SetIPCVarValue(string varID, object varValue)
        {
            VarBufffer.SetIPCVarValue(varID, varValue);
        }
        /// <summary>
        /// 获取跨进程变量值(平台自动对转换为json字节数组变量值进行反序列化，跨进程变量使用完成需要调用DisposeIPCVar进行释放)
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <param name="type">变量值类型</param>
        /// <returns>变量值</returns>
        object IVarValueRW.GetIPCVarValue(string varID, Type type)
        {
            return VarBufffer.GetIPCVarValue(varID, type);
        }
        /// <summary>
        ///  设置跨进程变量值(跨进程变量使用完成需要调用DisposeIPCVar进行释放)
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <param name="varValue">变量值</param>
        void IVarValueRW.SetIPCVarValue(string varID, byte[] varValue)
        {
            VarBufffer.SetIPCVarValue(varID, varValue);
        }
        /// <summary>
        /// 获取跨进程变量值(跨进程变量使用完成需要调用DisposeIPCVar进行释放)
        /// </summary>
        /// <param name="varID">变量ID</param>
        /// <returns>变量值</returns>
        byte[] IVarValueRW.GetIPCVarValue(string varID)
        {
            return VarBufffer.GetIPCVarValue(varID);
        }
        /// <summary>
        ///  释放跨进程变量
        /// </summary>
        /// <param name="varID">变量ID</param>
        void IVarValueRW.DisposeIPCVar(string varID)
        {
            VarBufffer.DisposeIPCVar(varID);
        }
    }
}
