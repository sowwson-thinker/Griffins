using GF_Gereric;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 变量缓存
	/// </summary>
	internal static class VarBufffer
	{
		/// <summary>
		/// 进程内变量缓存
		/// </summary>
		private static ConcurrentDictionary<string, object> varDict = new ConcurrentDictionary<string, object>();
		/// <summary>
		/// 本进程持有的IPC变量共享内存注册表(负责持有句柄与生命周期)
		/// </summary>
		private static readonly ConcurrentDictionary<string, MemoryMappedFile> mmfDict = new ConcurrentDictionary<string, MemoryMappedFile>();
		/// <summary>
		/// 本进程持有的IPC变量互斥体注册表
		/// </summary>
		private static readonly ConcurrentDictionary<string, Mutex> mutexDict = new ConcurrentDictionary<string, Mutex>();

		/// <summary>
		///  设置变量值
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <param name="varValue">变量值</param>
		public static void SetVarValue(string varID, object varValue)
		{
			varDict[varID] = varValue;
		}
		/// <summary>
		/// 获取变量值
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <returns>变量值</returns>
		public static object GetVarValue(string varID)
		{
			return varDict.TryGetValue(varID, out object varValue) ? varValue : null;
		}

		/// <summary>
		///  设置跨进程变量值(变量值平台自动转换为json字节数组存储，跨进程变量使用完成需要调用DisposeIPCVar进行释放)
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <param name="varValue">变量值</param>
		public static void SetIPCVarValue(string varID, object varValue)
		{
			byte[] varValueBytes = JsonObjConvert.ToJSonBytes(varValue);
			SetIPCVarValue(varID, varValueBytes);
		}
		/// <summary>
		/// 获取跨进程变量值(平台自动对转换为json字节数组变量值进行反序列化，跨进程变量使用完成需要调用DisposeIPCVar进行释放)
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <param name="type">变量值类型</param>
		/// <returns>变量值</returns>
		public static object GetIPCVarValue(string varID, Type type)
		{
			byte[] varValueBytes = GetIPCVarValue(varID);
			if (varValueBytes == null)
				return null;
			return JsonObjConvert.FromJSonBytes(varValueBytes, type);
		}
		/// <summary>
		/// 设置跨进程变量值(跨进程变量使用完成需要调用DisposeIPCVar进行释放，共享内存按实际字节长度+4容量创建，容量不足时自动重建)
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <param name="varValue">变量值</param>
		public static void SetIPCVarValue(string varID, byte[] varValue)
		{
			if (varValue == null)
				throw new ArgumentNullException(nameof(varValue));

			string mapName = getMemoryMapName(varID);
			Mutex mutex = mutexDict.GetOrAdd(getMutexName(mapName), _ => new Mutex(false, getMutexName(mapName)));

			mutex.WaitOne();
			try
			{
				int capacity = varValue.Length + 4;
				// 优先取本进程注册表，再尝试按名称打开已有映射
				if (!mmfDict.TryGetValue(mapName, out MemoryMappedFile mmf))
				{
					try
					{
						mmf = MemoryMappedFile.OpenExisting(mapName);
					}
					catch
					{
						mmf = null;
					}
				}

				bool reused = false;
				if (mmf != null)
				{
					using (var accessor = mmf.CreateViewAccessor())
						reused = (int)accessor.Capacity >= capacity;
				}

				if (reused)
				{
					// 已有映射容量足够，直接复用
					writeIPCValue(mmf, varValue);
					mmfDict[mapName] = mmf;
				}
				else
				{
					// 不存在或容量不足，释放旧映射后按实际长度重建
					if (mmf != null)
						mmf.Dispose();
					mmf = MemoryMappedFile.CreateOrOpen(mapName, capacity);
					mmfDict[mapName] = mmf;
					// 其他进程仍持有旧映射句柄时，CreateOrOpen会打开旧的小容量映射，此处显式校验
					using (var accessor = mmf.CreateViewAccessor())
					{
						if ((int)accessor.Capacity < capacity)
							throw new InvalidOperationException($"IPC变量重建失败，容量不足(其他进程可能仍持有旧映射): {varID}");
					}
					writeIPCValue(mmf, varValue);
				}
			}
			finally
			{
				mutex.ReleaseMutex();
			}
		}
		/// <summary>
		/// 获取跨进程变量值(跨进程变量使用完成需要调用DisposeIPCVar进行释放，变量不存在时返回null)
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <returns>变量值</returns>
		public static byte[] GetIPCVarValue(string varID)
		{
			string mapName = getMemoryMapName(varID);
			// 优先取本进程注册表，非本进程创建的变量按名称打开
			if (!mmfDict.TryGetValue(mapName, out MemoryMappedFile mmf))
			{
				try
				{
					mmf = MemoryMappedFile.OpenExisting(mapName);
				}
				catch
				{
					return null;
				}
			}
			if (!mutexDict.TryGetValue(getMutexName(mapName), out Mutex mutex))
			{
				try
				{
					mutex = Mutex.OpenExisting(getMutexName(mapName));
				}
				catch
				{
					return null;
				}
			}

			mutex.WaitOne();
			try
			{
				using (var accessor = mmf.CreateViewAccessor())
				{
					int capacity = (int)accessor.Capacity;
					int len = accessor.ReadInt32(0);
					// 长度头校验，防止共享内存数据损坏导致越界读写
					if (len < 0 || len > capacity - 4)
						throw new InvalidOperationException($"IPC变量数据损坏(长度非法): {varID}");
					byte[] varValue = new byte[len];
					accessor.ReadArray<byte>(4, varValue, 0, len);
					return varValue;
				}
			}
			finally
			{
				mutex.ReleaseMutex();
			}
		}
		/// <summary>
		///  释放跨进程变量(仅释放本进程持有的句柄，跨进程变量由创建方进程负责释放，释放前与读写操作互斥)
		/// </summary>
		/// <param name="varID">变量ID</param>
		public static void DisposeIPCVar(string varID)
		{
			string mapName = getMemoryMapName(varID);
			if (mutexDict.TryRemove(getMutexName(mapName), out Mutex mutex))
				mutex.Dispose();
			if (mmfDict.TryRemove(mapName, out MemoryMappedFile mmf))
				mmf.Dispose();
		}

		/// <summary>
		/// 写入长度头与变量值到共享内存(调用方需已持有互斥体)
		/// </summary>
		private static void writeIPCValue(MemoryMappedFile mmf, byte[] varValue)
		{
			using (var accessor = mmf.CreateViewAccessor())
			{
				byte[] lenBytes = BitConverter.GetBytes(varValue.Length);
				accessor.WriteArray<byte>(0, lenBytes, 0, 4);
				accessor.WriteArray<byte>(4, varValue, 0, varValue.Length);
			}
		}

		private static string getMemoryMapName(string varID)
		{
			return $"GF_Ime_{varID}";
		}
		private static string getMutexName(string name)
		{
			return $"{name}_Mutex";
		}
	}
}
