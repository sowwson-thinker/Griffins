using Griffins.PF.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Kernel
{
    /// <summary>
    /// 设计时机械模组进程数据缓存
    /// </summary>
    internal static class ImeMMProcessDataBuffer_DesignTime
    {
        /// <summary>
        ///  以机械模组进程ID为主键的机械模组进程数据字典
        /// </summary>
        private static ConcurrentDictionary<string, ImeMMProcessData> processDataDict = new ConcurrentDictionary<string, ImeMMProcessData>();
        /// <summary>
        /// 以机械模组编号为主键的机械模组进程ID字典
        /// </summary>
        private static ConcurrentDictionary<MMNumber, List<string>> mmNumberProcessIDDict = new ConcurrentDictionary<MMNumber, List<string>>();
        /// <summary>
        /// 以子机械模组型号为主键的机械模组进程ID字典
        /// </summary>
        private static ConcurrentDictionary<SubMMModel, List<string>> subMMModelProcessIDDict = new ConcurrentDictionary<SubMMModel, List<string>>();
  
        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            //从数据库中读出缓存的机械模组进程数据
            readImeMMProcessData();
        }

        private static void readImeMMProcessData()
        {
            if (!_ServerStaticInfo.CheckHasConfiged())
                return;

            Dictionary<string, MMBaseInfoList> processMMDict;
            Dictionary<string, SubMMBaseInfoList> processSubMMDict;

            TDA_MMProcessDataMM tDA_MMProcessDataMM = new TDA_MMProcessDataMM();
            tDA_MMProcessDataMM.DbConnection.Open();
            try
            {
                processMMDict = tDA_MMProcessDataMM.GetDesignTimeMMInfoesDict();

                var tDA_MMProcessDataSubMM = new TDA_MMProcessDataSubMM(tDA_MMProcessDataMM.DbConnection);
                processSubMMDict = tDA_MMProcessDataSubMM.GetDesignTimeSubMMInfoesDict();
            }
            finally
            {
                tDA_MMProcessDataMM.DbConnection.Close();
            }
            foreach(string processID in processMMDict.Keys)
            {
                ImeMMProcessData imeMMProcessData = new ImeMMProcessData();
                imeMMProcessData.ProcessID = processID;
                imeMMProcessData.MMInfoes = processMMDict[processID];
                processDataDict[processID] = imeMMProcessData;
            }
            foreach (string processID in processSubMMDict.Keys)
            {
                ImeMMProcessData imeMMProcessData;
                if (processDataDict.ContainsKey(processID))
                    imeMMProcessData = processDataDict[processID];
                else
                {
                    imeMMProcessData = new ImeMMProcessData();
                    imeMMProcessData.ProcessID = processID;
                }
                imeMMProcessData.SubMMInfoes = processSubMMDict[processID];
            }
            foreach (string processID in processDataDict.Keys)
            {
                ImeMMProcessData imeMMProcessData = processDataDict[processID];
                fillDict(processID, imeMMProcessData);
            }
        }

        private static void fillDict(string processID, ImeMMProcessData imeMMProcessData)
        {
            foreach (var item in imeMMProcessData.MMInfoes)
            {
                List<string> processIDList;
                if (mmNumberProcessIDDict.ContainsKey(item.MMNumber))
                    processIDList = mmNumberProcessIDDict[item.MMNumber];
                else
                {
                    processIDList = new List<string>();
                    mmNumberProcessIDDict[item.MMNumber] = processIDList;
                }
                processIDList.Add(processID);
            }
            foreach (var item in imeMMProcessData.SubMMInfoes)
            {
                List<string> processIDList;
                if (subMMModelProcessIDDict.ContainsKey(item.SubMMModel))
                    processIDList = subMMModelProcessIDDict[item.SubMMModel];
                else
                {
                    processIDList = new List<string>();
                    subMMModelProcessIDDict[item.SubMMModel] = processIDList;
                }
                processIDList.Add(processID);
            }
        }

        /// <summary>
        ///  刷新
        /// </summary>
        public static void Refresh()
        {
            processDataDict.Clear();
            mmNumberProcessIDDict.Clear();
            subMMModelProcessIDDict.Clear();

            readImeMMProcessData();
        }


        public static MMBaseInfo GetMMProcessMMInfo(string processID, MMNumber mmNumber)
        {
            ImeMMProcessData imeMMProcessData = GetImeMMProcessData(processID);
            if (imeMMProcessData == null)
                return null;
            return imeMMProcessData.MMInfoes.Find(mmNumber);
        }

        public static SubMMBaseInfo GetMMProcessSubMMInfo(string processID, SubMMModel subMMModel)
        {
            ImeMMProcessData imeMMProcessData = GetImeMMProcessData(processID);
            if (imeMMProcessData == null)
                return null;
            return imeMMProcessData.SubMMInfoes.Find(subMMModel);
        }

        public static ImeMMProcessData GetImeMMProcessData(string processID)
        {
            if (string.IsNullOrEmpty(processID))
                throw new Exception("机械模组进程ID不可为空");
            if (processDataDict.ContainsKey(processID))
                return processDataDict[processID];
            else
                return null;
        }

        /// <summary>
        /// 获取机械模组编号对应的机械模组进程ID列表
        /// </summary>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组编号对应的机械模组进程ID列表</returns>
        public static string[] GetProcessIDs(MMNumber mmNumber)
        {
            if (mmNumberProcessIDDict.ContainsKey(mmNumber))
                return mmNumberProcessIDDict[mmNumber].ToArray();
            else
                return null;
        }

        /// <summary>
        /// 获取子机械模组型号对应的机械模组进程ID列表
        /// </summary>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组型号对应的机械模组进程ID列表</returns>
        public static string[] GetProcessIDs(SubMMModel subMMModel)
        {
            if (subMMModelProcessIDDict.ContainsKey(subMMModel))
                return subMMModelProcessIDDict[subMMModel].ToArray();
            else
                return null;
        }
    }
}
