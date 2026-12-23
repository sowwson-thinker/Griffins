using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal class MMProcessInfoReader : IMMProcessInfoReader
    {
        /// <summary>
        /// 读指定机械模组进程ID对应的机械模组进程数据
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <returns>指定机械模组进程ID对应的机械模组进程数据</returns>
        ImeMMProcessData IMMProcessInfoReader.ReadRunTimeImeMMProcessData(string processID)
        {
            return MMProcessInfoReaderCommand_Server.ReadRunTimeImeMMProcessData(processID);
        }
    }
}
