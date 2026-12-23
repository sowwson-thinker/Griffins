using System;


namespace Griffins.ImeIOT.Server.Kernel
{
    internal class ImeCompositeMMCabilityDef : IMachineModulesCabilityDef
    {
        private ImeCompositeMMConfigData imeCompMMConfigData;
        private ImeCompositeCompIntfImplInfo imeCompMMIntfImplInfo;
        public ImeCompositeMMCabilityDef(ImeCompositeMMConfigData imeCompMMConfigData, string branchID)
        {
            this.imeCompMMConfigData = imeCompMMConfigData;
            this.imeCompMMIntfImplInfo = imeCompMMConfigData.IntfImplInfoes.Find(branchID);
            if (imeCompMMIntfImplInfo == null)
                throw new Exception($"不存在版本{branchID}对应的复合机械模组接口实现信息");
        }

        /// <summary>
        ///  机械模组包含的子机械模组能力数据列表
        /// </summary>
        CompContainSubMMDataList IMachineModulesCabilityDef.SubMMs
        {
            get { return imeCompMMIntfImplInfo.SubMMs; }
        }
        /// <summary>
        ///  机械模组的机械模组能力事件列表
        /// </summary>
        ImeCompEventDefInfoList IMachineModulesCabilityDef.Events
        {
            get { return imeCompMMConfigData.IntfDefInfo.CabilityEventDefInfoes; }
        }
        /// <summary>
        ///  机械模组的机械模组能力方法列表
        /// </summary>
        ImeCompMethodDefInfoList IMachineModulesCabilityDef.Methods
        {
            get { return imeCompMMConfigData.IntfDefInfo.CabilityMethodDefInfoes; }
        }

        /// <summary>
        /// 机械模组界面数据对象属性定义信息列表，如果不支持返回null
        /// </summary>
        ImeCompPropDefInfoList IMachineModulesCabilityDef.UIDataObjProps
        {
            get { return null; }
        }
        /// <summary>
        /// 机械模组界面数据对象命令定义信息列表，如果不支持返回null
        /// </summary>
        ImeCompMethodDefInfoList IMachineModulesCabilityDef.UICommands
        {
            get { return null; }
        }

		/// <summary>
		/// 创建机械模组定义信息服务接口实例
		/// </summary>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="factoryCfgInfo">出厂配置信息</param>
		/// <returns>机械模组定义信息服务接口实例</returns>
		IMachineModulesDefSvr IMachineModulesCabilityDef.CreateIMachineModulesDefSvr(MMAlias alias, byte[] factoryCfgInfo) 
        {
            return null;
        }
	}
}
