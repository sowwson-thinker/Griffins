using Griffins.WorkFlow;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 子机械模组检测标定命令执行回调接口
	/// </summary>
	public class SubMMInspCalibCmdExecCallBack : ISubMMInspCalibCmdExecCallBack
	{
		/// <summary>
		/// 创建 CompMethodExecCallBack 新实例
		/// </summary>		

		public SubMMInspCalibCmdExecCallBack()
        {
            
        }

		/// <summary>
		/// 执行采集命令
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数</param>
		/// <returns>命令执行结果</returns>
		GFBaseTypeParamValueList ISubMMInspCalibCmdExecCallBack.ExecCollectCmd(SubMMAlias subMMAlias, string cmdID, GFBaseTypeParamValueList cmdParam)
		{
			return MMRunMngMain.ExecCollectCmd(subMMAlias, cmdID, cmdParam);
		}

		/// <summary>
		/// 获取标定项标定结果
		/// </summary>
		/// <param name="subMMAlias">子机械模组别名</param>
		/// <param name="alias">标定项别名</param>
		/// <returns>标定结果</returns>
		GFBaseTypeParamValueList ISubMMInspCalibCmdExecCallBack.GetCalibrationItemResult(SubMMAlias subMMAlias, CalibrationAlias alias)
		{
			GFBaseTypeParamValueList gFBaseTypeParamValues = new GFBaseTypeParamValueList();
			byte[]? data = InspCalibJobResultCache.GetCalibrationItemResult(subMMAlias, alias);
			if (data != null)
			{
				ObjectValue_Bytes objectValue_Bytes = new ObjectValue_Bytes();
				objectValue_Bytes.Object_ID = Guid.Empty;
				objectValue_Bytes.DataVal = data;
				GriffinsBaseValue griffinsBaseValue = new GriffinsBaseValue(objectValue_Bytes);
				gFBaseTypeParamValues.Add(new GFBaseTypeParamValue()
				{
					ID = "CalibItemResult",
					Value = griffinsBaseValue
				});
			}
			return gFBaseTypeParamValues;
		}

		AutoResetEvent IWorkFlowCallBackBase.GetSyncObj(Guid syncObjID)
		{
			return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
		}

		object IWorkFlowCallBackBase.ExecGenCommand(string cmdCategoryID, string cmdID, object cmdArgs, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
		{
			throw new NotImplementedException();
		}
	}
}
