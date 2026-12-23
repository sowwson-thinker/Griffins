using GF_Gereric;
using Griffins.ApplicServ.NorthIntf;
using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal static class InformInfoToMapTmlSender
    {
        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            //智制设备机械模组工作状态改变事件
            ImeMMRunInfoBuffer.AfterMMWorkStatusChanged += doAfterMMWorkStatusChanged;
            //智制设备子机械模组工作状态改变事件
            ImeMMRunInfoBuffer.AfterSubMMWorkStatusChanged += doAfterSubMMWorkStatusChanged;
  
            //设备的工作状态改变通知信息
            ServerInfoProcessRegister.RegisterInformInfoProcessDelegate(InformInfo_ImeWorkStatusChanged.InfoKindID, doImeWorkStatusChanged);
			//设备的工艺流程执行周期数变化通知信息
			ServerInfoProcessRegister.RegisterInformInfoProcessDelegate(InformInfo_TPCycleChanged.InfoKindID, doTPCycleChanged);

            //机械模组标准事件信息
            ServerInfoProcessRegister.RegisterInformInfoProcessDelegate(InformInfo_MMEventInfo.InfoKindID, doReceiveMMEventInfo);
            // 子机械模组标准事件信息
            ServerInfoProcessRegister.RegisterInformInfoProcessDelegate(InformInfo_SubMMEventInfo.InfoKindID, doReceiveSubMMEventInfo);
            //告警事件信息
            ServerInfoProcessRegister.RegisterInformInfoProcessDelegate(InformInfo_AlarmEventInfo.InfoKindID, doReceiveAlarmEventInfo);
        }

        /// <summary>
        /// 智制设备机械模组工作状态改变事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void doAfterMMWorkStatusChanged(object sender, ImeMMWorkStatusChangedEventArgs e)
        {
            UIDataObjPropPathValue uiDataObjPropPathValue = new UIDataObjPropPathValue();
            uiDataObjPropPathValue.Alias = MMAlias.ToManagingPointNo(e.MMAlias);
            uiDataObjPropPathValue.ObjInstPropPath = ObjInstPropPath.Parse(ImeUIDataObjPropertyIDConst.MPPropertyID_WorkStatus.ToString());
            uiDataObjPropPathValue.Value = Griffins.GriffinsBaseValue.Create(GiffinsDataConvert.EnumToStr(e.WorkStatus));
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
            iSendInfoToMapTml.AsynSendUIDataObjPropPathValueToAllMapTml(uiDataObjPropPathValue);
		}

        /// <summary>
        /// 智制设备子机械模组工作状态改变事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void doAfterSubMMWorkStatusChanged(object sender, ImeSubMMWorkStatusChangedEventArgs e)
        {
            UIDataObjPropPathValue uiDataObjPropPathValue = new UIDataObjPropPathValue();
            uiDataObjPropPathValue.Alias = SubMMAlias.ToManagingPointNo(e.SubMMAlias);
            uiDataObjPropPathValue.ObjInstPropPath = ObjInstPropPath.Parse(ImeUIDataObjPropertyIDConst.MPPropertyID_WorkStatus.ToString());
            uiDataObjPropPathValue.Value = Griffins.GriffinsBaseValue.Create(GiffinsDataConvert.EnumToStr( e.WorkStatus));
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendUIDataObjPropPathValueToAllMapTml(uiDataObjPropPathValue);
		}

        /// <summary>
        /// 设备的工作状态改变通知信息处理
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="infoNo"></param>
        /// <param name="info"></param>
        private static void doImeWorkStatusChanged(GriffinsInfoKindID infoKind, string infoNo, InformInfoBase info)
        {
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_ImeWorkStatusChanged.InfoKindID, infoNo, info.ToJson());
		}

        /// <summary>
        /// 工艺流程执行周期数变化通知信息处理
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="infoNo"></param>
        /// <param name="info"></param>
        private static void doTPCycleChanged(GriffinsInfoKindID infoKind, string infoNo, InformInfoBase info)
        {
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_TPCycleChanged.InfoKindID, infoNo, info.ToJson());
		}

        /// <summary>
        /// 机械模组标准事件信息处理
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="infoNo"></param>
        /// <param name="info"></param>
        private static void doReceiveMMEventInfo(GriffinsInfoKindID infoKind, string infoNo, InformInfoBase info)
        {
            var informInfo = (InformInfo_MMEventInfo)info;
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_MMEventInfo.InfoKindID, infoNo, informInfo.ToJson());
		}

        /// <summary>
        /// 子机械模组标准事件信息处理
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="infoNo"></param>
        /// <param name="info"></param>
        private static void doReceiveSubMMEventInfo(GriffinsInfoKindID infoKind, string infoNo, InformInfoBase info)
        {
            var informInfo = (InformInfo_SubMMEventInfo)info;
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_SubMMEventInfo.InfoKindID, "", informInfo.ToJson());
		}
        /// <summary>
        /// 告警事件信息
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="infoNo"></param>
        /// <param name="info"></param>
        private static void doReceiveAlarmEventInfo(GriffinsInfoKindID infoKind, string infoNo, InformInfoBase info)
        {
            var informInfo = (InformInfo_AlarmEventInfo)info;
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_AlarmEventInfo.InfoKindID, "", informInfo.ToJson());
		}
    }
}
