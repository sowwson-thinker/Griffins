using Griffins.ApplicServ.NorthIntf;
using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 防撞实例管理
	/// </summary>
	public static class TrajectoryCollisionCheckersMng
	{
		/// <summary>
		/// 以子机械模组实例别名为键，绑定逻辑轴列表为值的字典
		/// </summary>
		private static ConcurrentDictionary<SubMMAlias, Guid[]> subMMBindlogicAxisesDict = new ConcurrentDictionary<SubMMAlias, Guid[]>();

		/// <summary>
		/// 防呆组ID对应的防撞接口实例
		/// </summary>
		public static ConcurrentDictionary<string, ITrajectoryCollisionChecker> ProofObjDataDict = new ConcurrentDictionary<string, ITrajectoryCollisionChecker>();

		/// <summary>
		/// 创建所有防呆组ID对应的防撞接口实例
		/// </summary>
		/// <param name="imeFoolProofObjDatas">防呆数据对象列表</param>
		public static void CreateAllProofObjData(ImeFoolProofObjDataList imeFoolProofObjDatas)
		{
			ProofObjDataDict.Clear();
			if (imeFoolProofObjDatas == null || imeFoolProofObjDatas.Count == 0)
			{
				return;
			}
			foreach (ImeFoolProofObjData imeFoolProofObjData in imeFoolProofObjDatas)
			{
				TrajectoryCollisionCheckerCallBack callBack = new TrajectoryCollisionCheckerCallBack(imeFoolProofObjData.ID);
				byte[] cfgParam = null;
				if (imeFoolProofObjData?.StrategyInfo != null)
				{
					cfgParam = GF_Gereric.JsonObjConvert.ToJSonBytes(imeFoolProofObjData?.StrategyInfo);
				}
				ITrajectoryCollisionChecker iTrajectoryCollisionChecker = create(imeFoolProofObjData.FoolProofKind, imeFoolProofObjData.FoolProofObjID);
				iTrajectoryCollisionChecker.Init(imeFoolProofObjData.ContourInfos, cfgParam, callBack);
				ProofObjDataDict.TryAdd(imeFoolProofObjData.ID, iTrajectoryCollisionChecker);
			}
		}

		/// <summary>
		/// 获取子机械模组实例关联的防撞接口实例列表
		/// </summary>
		/// <param name="imeFoolProofObjDatas">防呆数据对象列表</param>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <returns>子机械模组实例关联的防撞接口实例列表</returns>
		public static List<ITrajectoryCollisionChecker> GetTrajectoryCollisionCheckers(ImeFoolProofObjDataList imeFoolProofObjDatas, SubMMAlias subMMAlias)
		{
			if (imeFoolProofObjDatas == null || imeFoolProofObjDatas.Count == 0)
			{
				return null;
			}
			List<ITrajectoryCollisionChecker> iTrajectoryCollisionCheckers = new List<ITrajectoryCollisionChecker>();
			foreach (ImeFoolProofObjData imeFoolProofObjData in imeFoolProofObjDatas)
			{
				if (imeFoolProofObjData.ContainedSubMMs==null|| imeFoolProofObjData.ContainedSubMMs.Length==0)
				{
					continue;
				}
				if (!imeFoolProofObjData.ContainedSubMMs.Contains(subMMAlias)) 
				{
					continue;
				}
				if (ProofObjDataDict.TryGetValue(imeFoolProofObjData.ID, out ITrajectoryCollisionChecker iTrajectoryCollisionChecker))
				{
					iTrajectoryCollisionCheckers.Add(iTrajectoryCollisionChecker);
				}
			}
			return iTrajectoryCollisionCheckers;
		}

		/// <summary>
		/// 获取子机械模组实例相关的子机械部件实例轮廓信息列表
		/// </summary>
		/// <param name="imeFoolProofObjDatas">防呆数据对象列表</param>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <returns>子机械部件实例轮廓信息列表</returns>
		public static SubMechCompContourInfoList GetSubMechCompContourInfos(ImeFoolProofObjDataList imeFoolProofObjDatas, SubMMAlias subMMAlias)
		{
			if (imeFoolProofObjDatas == null || imeFoolProofObjDatas.Count == 0)
			{
				return null;
			}
			SubMechCompContourInfoList subMechCompContourInfos = new SubMechCompContourInfoList();
			foreach (ImeFoolProofObjData imeFoolProofObjData in imeFoolProofObjDatas)
			{
				if (imeFoolProofObjData.ContainedSubMMs == null || imeFoolProofObjData.ContainedSubMMs.Length == 0)
				{
					continue;
				}
				if (!imeFoolProofObjData.ContainedSubMMs.Contains(subMMAlias))
				{
					continue;
				}
				if (imeFoolProofObjData.ContourInfos == null || imeFoolProofObjData.ContourInfos.Count == 0)
				{
					continue;
				}
				foreach (SubMechCompContourInfo subMechCompContourInfo in imeFoolProofObjData.ContourInfos)
				{
					if (subMechCompContourInfo.ContainedSubMMs == null || subMechCompContourInfo.ContainedSubMMs.Length == 0)
					{
						continue;
					}
					if (subMechCompContourInfo.ContainedSubMMs.Contains(subMMAlias))
					{
						subMechCompContourInfos.Add(subMechCompContourInfo);
					}
				}
			}
			return subMechCompContourInfos;
		}


		/// <summary>
		/// 设置子机械模组实例与逻辑轴绑定
		/// </summary>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <param name="logicAxises">绑定逻辑轴列表</param>
		public static void SetSubMMWithLogicAxisesBind(SubMMAlias subMMAlias, Guid[] logicAxises)
		{
			subMMBindlogicAxisesDict.AddOrUpdate(
				key: subMMAlias,
				addValueFactory: _ => logicAxises,
				updateValueFactory: (_, _) => logicAxises// 整体替换为新数组
			);
		}

		/// <summary>
		/// 如果运行轨迹存在碰撞，则会等待其他部件移动到安全位置
		/// </summary>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <param name="iDevControlCmdCheckCollision">设备控制指令防碰撞接口实例</param>
		/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
		public static void TrajectoryCollisionCheck(SubMMAlias subMMAlias, IDevControlCmdCheckCollision iDevControlCmdCheckCollision, int maxWaitTime)
		{
			//判断是否需要防呆
			if (iDevControlCmdCheckCollision.NeedCheckCollision)
			{
				LogicAxisesPathConstantValues logicAxisesPathConstantValues = iDevControlCmdCheckCollision.GetInterferenceDetectMotionTrajectory();
				oneSubMMTrajectoryCollisionCheck(subMMAlias, maxWaitTime, logicAxisesPathConstantValues);
			}
		}

		/// <summary>
		/// 判断是否会发生碰撞
		/// </summary>
		/// <param name="iDevDebugCmdCheckCollision">设备调试命令防碰撞接口实例</param>
		/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
		/// <returns>True：会发生碰撞，False：不会发生碰撞</returns>
		public static void TrajectoryCollisionCheck(IDevDebugCmdCheckCollision iDevDebugCmdCheckCollision, int maxWaitTime)
		{
			//判断是否需要防呆
			if (iDevDebugCmdCheckCollision.NeedCheckCollision)
			{
				LogicAxisesPathConstantValues logicAxisesPathConstantValues = iDevDebugCmdCheckCollision.GetInterferenceDetectMotionTrajectory();
				//得到关联的子机械模组实例列表
				List<SubMMAlias> subMMAliases= getInvolvedSubMMs(logicAxisesPathConstantValues);
				if (subMMAliases.Count == 0)
				{
					return;
				}
				// 并行执行各模组的防撞检测，分别收集超时与其他异常
				var timeoutAliases = new ConcurrentBag<SubMMAlias>();
				var otherExceptions = new ConcurrentBag<Exception>();
				Parallel.ForEach(subMMAliases, subMMAlias =>
				{
					try
					{
						oneSubMMTrajectoryCollisionCheck(subMMAlias, maxWaitTime, logicAxisesPathConstantValues);
					}
					catch (TimeoutException)
					{
						// 预期内的防呆超时，单独汇总
						timeoutAliases.Add(subMMAlias);
					}
					catch (Exception ex)
					{
						// 意外异常（防撞接口实现抛错等），记录模组与原始异常
						otherExceptions.Add(new InvalidOperationException($"子机械模组实例{subMMAlias}防撞检测发生异常", ex));
					}
				});

				// 防呆超时：与单模组版本语义一致
				if (!timeoutAliases.IsEmpty)
				{
					throw new TimeoutException($"子机械模组实例{string.Join(",", timeoutAliases)}等待防撞放行超时");
				}

				// 意外异常：统一上抛，保留全部原始信息
				if (!otherExceptions.IsEmpty)
				{
					throw new AggregateException("并行防撞检测存在异常", otherExceptions);
				}
			}
		}

		/// <summary>
		/// 位置上报
		/// </summary>
		/// <param name="logicAxisesConstantValues">逻辑轴对应位置信息列表</param>
		public static void ReportPosition(LogicAxisesConstantValues[] logicAxisesConstantValues)
		{
			//调用防呆对象
		}

		/// <summary>
		/// 处理一个子机械模组实例防呆检测
		/// </summary>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <param name="maxWaitTime">最长等待时间</param>
		/// <param name="logicAxisesPathConstantValues">运行轨迹</param>
		/// <exception cref="TimeoutException">等待防呆处理超时异常</exception>
		private static void oneSubMMTrajectoryCollisionCheck(SubMMAlias subMMAlias, int maxWaitTime, LogicAxisesPathConstantValues logicAxisesPathConstantValues)
		{
			//调用防呆对象
			List<ITrajectoryCollisionChecker> iTrajectoryCollisionCheckers = GetTrajectoryCollisionCheckers(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.FoolProofObjDatas, subMMAlias);
			if (iTrajectoryCollisionCheckers == null || iTrajectoryCollisionCheckers.Count == 0)
			{
				return;
			}
			// 收集所有需要等待放行的事件
			var waitEvents = new List<AutoResetEvent>();
			bool hasCollision = false;
			foreach (var iTrajectoryCollisionChecker in iTrajectoryCollisionCheckers)
			{
				AutoResetEvent autoResetEvent = null;
				Vector3? trajPosion = null;
				// 检测该子部件实例是否会发生碰撞
				bool isCollision = iTrajectoryCollisionChecker.CheckCollision(
					logicAxisesPathConstantValues,
					out trajPosion,
					out autoResetEvent);
				if (!trajPosion.HasValue)
				{
					trajPosion = Vector3.NaN;
				}
				System.Diagnostics.Debug.WriteLine($"碰撞检测=>子机械模组实例{subMMAlias}检测是否会发生碰撞：{isCollision},位置：{trajPosion}");
				if (isCollision)
				{
					hasCollision = true;
					if (autoResetEvent != null)
					{
						waitEvents.Add(autoResetEvent);
					}
				}
			}
			// 如果有任何子部件实例发生碰撞，等待所有放行信号
			if (hasCollision && waitEvents.Count > 0)
			{
				// 等待所有碰撞检测事件放行
				bool allSignaled = WaitHandle.WaitAll(
					waitEvents.ToArray(),
					maxWaitTime);
				System.Diagnostics.Debug.WriteLine($"碰撞检测=>碰撞等待结果为:{allSignaled}");
				if (!allSignaled)
				{
					throw new TimeoutException($"子机械模组实例{subMMAlias}等待防撞放行超时");
				}
			}
		}

		/// <summary>
		/// 找出轨迹中涉及的子机械模组实例（其绑定的逻辑轴出现在轨迹任一组的任一位置中）
		/// </summary>
		private static List<SubMMAlias> getInvolvedSubMMs(LogicAxisesPathConstantValues path)
		{
			// 1. 收集整条轨迹中出现过的所有逻辑轴号
			var usedAxes = new HashSet<Guid>();
			if (path.Groups != null)
			{
				foreach (var group in path.Groups)
				{
					if (group.Axises == null)
					{
						continue;
					}
					foreach (var item in group.Axises)
					{
						usedAxes.Add(item.Axis);
					}
				}
			}

			// 2. 遍历字典，绑定轴与轨迹轴有交集的模组即为涉及的模组
			var result = new List<SubMMAlias>();
			foreach (var kvp in subMMBindlogicAxisesDict)
			{
				if (kvp.Value == null)
				{
					continue;
				}
				foreach (var axis in kvp.Value)
				{
					if (usedAxes.Contains(axis))
					{
						result.Add(kvp.Key);
						break; // 该模组已命中，无需继续比对其余轴
					}
				}
			}
			return result;
		}

		/// <summary>
		/// 根据实现对象创建轨迹防撞预检(防撞接口)实现对象
		/// </summary>
		/// <param name="foolProofKind">防呆处理方式</param>
		/// <param name="foolProofObjID">防呆实现对象ID 说明：在FoolProofKind为Server时有效</param>
		/// <returns>轨迹防撞预检(防撞接口)实例</returns>
		private static ITrajectoryCollisionChecker create(FoolProofKind foolProofKind, Guid foolProofObjID)
		{
			switch (foolProofKind)
			{
				case FoolProofKind.GenericObj:
					return new GenericTrajectoryCollisionChecker();
				case FoolProofKind.Server:
					return null;
				default:
					return new GenericTrajectoryCollisionChecker();
			}
		}

		#region 防撞回调接口

		/// <summary>
		/// 防撞回调接口实现
		/// </summary>
		private class TrajectoryCollisionCheckerCallBack : ITrajectoryCollisionCheckerCallBack
		{
			private string id;
			/// <summary>
			/// 创建 TrajectoryCollisionCheckerCallBack 实例
			/// </summary>
			/// <param name="id">防呆组ID</param>
			public TrajectoryCollisionCheckerCallBack(string id)
			{
				this.id = id;
			}

			void ITrajectoryCollisionCheckerCallBack.SetSubMMAvoidance(SubMMAlias subMMAlias, Vector3 position)
			{
				MMRunMngMain.Avoidance(subMMAlias, position);
			}

			/// <summary>
			/// 子机械部件实例位置变化发送当前位置到终端
			/// </summary>
			/// <param name="instID">子机械部件实例</param>
			/// <param name="curPosition">当前位置</param>
			void ITrajectoryCollisionCheckerCallBack.SendSubMechCompInst(Guid instID, Vector3 curPosition) 
			{
				InformInfo_SubMechCompInstCurPosition informInfo = new InformInfo_SubMechCompInstCurPosition(id, instID, curPosition);
				INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
				ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
				iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_SubMechCompInstCurPosition.InfoKindID, "", informInfo.ToJson());
			}

			/// <summary>
			/// 发送子机械部件实例对应的运行轨迹信息字典在指定位置会发生碰撞
			/// </summary>
			/// <param name="subMechCompTrajectorys">子机械部件实例对应的运行轨迹信息字典</param>
			/// <param name="collisionPosition">会碰撞位置</param>
			void ITrajectoryCollisionCheckerCallBack.SendSubMechCompInstsPreCollision(Dictionary<Guid, Vector3[]> subMechCompTrajectorys, Vector3 collisionPosition) 
			{
				InformInfo_TrajectoryCollision informInfo = new InformInfo_TrajectoryCollision(id, subMechCompTrajectorys, collisionPosition);
				INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
				ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
				iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_TrajectoryCollision.InfoKindID, "", informInfo.ToJson());
			}
		}

		#endregion
	}
}
