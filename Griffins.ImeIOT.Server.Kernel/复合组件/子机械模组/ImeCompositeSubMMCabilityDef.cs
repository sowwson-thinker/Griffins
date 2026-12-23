using System;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合子机械模组能力定义接口实现
    /// </summary>
    internal class ImeCompositeSubMMCabilityDef : ICompSubMMCabilityDef
    {
        private ImeCompositeSubMMConfigData imeCompSubMMConfigData;
        private ImeCompositeCompIntfImplInfo imeCompMMIntfImplInfo;
        public ImeCompositeSubMMCabilityDef(ImeCompositeSubMMConfigData imeCompSubMMConfigData, string branchID)
        {
            this.imeCompSubMMConfigData = imeCompSubMMConfigData;
            this.imeCompMMIntfImplInfo = imeCompSubMMConfigData.IntfImplInfoes.Find(branchID);
            if (imeCompMMIntfImplInfo == null)
                throw new Exception($"不存在分支{branchID}对应的复合子机械模组接口实现信息");
        }
        /// <summary>
        ///  机械模组包含的子机械模组能力数据列表
        /// </summary>
        CompContainSubMMDataList ICompSubMMCabilityDef.SubMMs
        {
            get { return imeCompMMIntfImplInfo.SubMMs; }
        }

        /// <summary>
        ///  机械模组的机械模组能力事件列表
        /// </summary>
        ImeCompEventDefInfoList ISubMachineModulesCabilityDef.Events
        {
            get { return imeCompSubMMConfigData.IntfDefInfo.CabilityEventDefInfoes; }
        }
        /// <summary>
        ///  机械模组的机械模组能力方法列表
        /// </summary>
        ImeCompMethodDefInfoList ISubMachineModulesCabilityDef.Methods
        {
            get { return imeCompSubMMConfigData.IntfDefInfo.CabilityMethodDefInfoes; }
        }

        /// <summary>
        /// 子机械模组界面数据对象属性定义信息列表，如果不支持返回null
        /// </summary>
        ImeCompPropDefInfoList ISubMachineModulesCabilityDef.UIDataObjProps
        {
            get { return null; }
        }
        /// <summary>
        /// 子机械模组界面数据对象命令定义信息列表，如果不支持返回null
        /// </summary>
        ImeCompMethodDefInfoList ISubMachineModulesCabilityDef.UICommands
        {
            get { return null; }
        }

        /// <summary>
        /// 设备属性列表，提供给设备模板定义时使用
        /// </summary>
        DevicePropertyInfoList ISubMachineModulesCabilityDef.DeviceProps
        {
            get { return null; }
        }

        /// <summary>
        /// 创建子机械模组定义信息服务接口实例
        /// </summary>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="factoryCfgInfo">出厂配置信息</param>
        /// <param name="devicePropValues">设备属性值列表</param>
        /// <returns>机械模组定义信息服务接口实例</returns>
        ISubMachineModulesDefSvr ISubMachineModulesCabilityDef.CreateISubMachineModulesDefSvr(SubMMAlias alias, byte[] factoryCfgInfo, GFBaseTypePropValueList devicePropValues)
        {
            return null;
        }
    }
}
