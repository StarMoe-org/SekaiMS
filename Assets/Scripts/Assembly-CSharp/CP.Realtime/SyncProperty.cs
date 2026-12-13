using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Diarkis.Lib;

namespace CP.Realtime
{
	public class SyncProperty
	{
		public struct Meta
		{
			public ushort id;

			public byte type;

			public Meta(ushort id, byte type)
			{
				this.id = id;
				this.type = type;
			}
		}

		public const byte TYPE_INVALID = 0;

		public const byte TYPE_BYTE = 1;

		public const byte TYPE_INT32 = 2;

		public const byte TYPE_INT64 = 3;

		public const byte TYPE_STRING = 4;

		public const byte TYPE_FLOAT = 5;

		public const byte TYPE_BOOL = 6;

		public const byte TYPE_OBJECT = 7;

		protected static int ObjectHeaderLength = 5;

		protected static readonly int[] ValueLength = new int[8] { 0, 1, 4, 8, 0, 4, 1, 0 };

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> keyMap;

		protected global::System.Collections.Generic.Dictionary<int, string> idToKeyMap;

		protected global::System.Collections.Generic.Dictionary<string, byte[]> prop;

		protected global::System.Collections.Generic.Dictionary<string, byte[]> objectValue;

		protected global::System.Collections.Generic.HashSet<string> chageProp;

		protected global::System.Collections.Hashtable data;

		protected DynamicPropertyPayload ioObject;

		public int Count => data?.Count ?? 0;

		public global::System.Collections.Generic.HashSet<string> ChageProps => chageProp;

		public SyncProperty()
		{
			prop = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			objectValue = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			chageProp = new global::System.Collections.Generic.HashSet<string>();
			data = new global::System.Collections.Hashtable();
			ioObject = default;
			global::System.Collections.Generic.Dictionary<int, byte[]> values = new global::System.Collections.Generic.Dictionary<int, byte[]>();
			ioObject.values = values;
			CreateKeyMap();
		}

		public virtual void CreateKeyMap()
		{
			keyMap = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta>();
		}

		public void CreateIdToKeyMap()
		{
			idToKeyMap = new global::System.Collections.Generic.Dictionary<int, string>();
			foreach (string key in keyMap.Keys)
			{
				global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary = keyMap;
				idToKeyMap.Add(dictionary[key].id, key);
			}
		}

		public void ImportKeyMap(global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> importMap)
		{
			keyMap = importMap;
			CreateIdToKeyMap();
		}

		public void ClearSendData()
		{
			prop.Clear();
		}

		public void ClearAll()
		{
			ClearSendData();
			chageProp.Clear();
			data.Clear();
		}

		public void ClearChangeProps()
		{
			chageProp.Clear();
		}

		public T Get<T>(string key, T defaultValue = default(T))
		{
			T val;
			if (!keyMap.ContainsKey(key))
			{
				val = defaultValue;
			}
			else
			{
				if (!data.ContainsKey(key))
				{
					return defaultValue;
				}
				Meta meta = keyMap[key];
				object obj = data[key];
				if ((ulong)meta.type << 16 == 458752L)
				{
					T val2 = (T)((obj is T) ? obj : null);
					object obj2 = data[key];
					if (val2 != null)
					{
						if (obj2 == null)
						{
							val = default;
							return val;
						}
						val = (T)((obj2 is T) ? obj2 : null);
						if (val == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						byte[] array;
						if (obj2 != null)
						{
							array = obj2 as byte[];
							if (array == null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							array = null;
						}
						val = global::CP.BinarySerializer.Deserialize<T>(array);
						data[key] = val;
					}
				}
				else
				{
					if (obj == null)
					{
						val = default;
						return val;
					}
					val = (T)((obj is T) ? obj : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
			return val;
		}

		public void DumpKey()
		{
			foreach (object key in data.Keys)
			{
			}
		}

		public void AddSendData(string key, byte data)
		{
			if (CheckType(key, 1))
			{
				prop[key] = global::CP.CustomBitConverter.GetReverseBytes(data, GetPayload(key, ValueLength[1]));
			}
		}

		public void AddSendData(string key, int data)
		{
			if (CheckType(key, 2))
			{
				prop[key] = global::CP.CustomBitConverter.GetReverseBytes(data, GetPayload(key, ValueLength[2]));
			}
		}

		public void AddSendData(string key, long data)
		{
			if (CheckType(key, 3))
			{
				prop[key] = global::CP.CustomBitConverter.GetReverseBytes(data, GetPayload(key, ValueLength[3]));
			}
		}

		public void AddSendData(string key, float data)
		{
			if (CheckType(key, 5))
			{
				prop[key] = global::CP.CustomBitConverter.GetReverseBytes(data, GetPayload(key, ValueLength[5]));
			}
		}

		public void AddSendData(string key, string data)
		{
			if (CheckType(key, 4))
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(data);
				bool flag = prop.ContainsKey(key);
				global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = prop;
				if (flag)
				{
					dictionary[key] = bytes;
				}
				else
				{
					dictionary.Add(key, bytes);
				}
			}
		}

		public void AddSendData(string key, bool data)
		{
			if (CheckType(key, 6))
			{
				prop[key] = global::CP.CustomBitConverter.GetReverseBytes(data, GetPayload(key, ValueLength[6]));
			}
		}

		public void AddSendData<T>(string key, T data)
		{
			if (CheckType(key, 7))
			{
				byte[] value = global::CP.BinarySerializer.Serialize(data);
				bool flag = prop.ContainsKey(key);
				global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = prop;
				if (flag)
				{
					dictionary[key] = value;
				}
				else
				{
					dictionary.Add(key, value);
				}
			}
		}

		public void RemoveData(string key)
		{
			if (!prop.ContainsKey(key))
			{
				prop.Add(key, null);
			}
		}

		public void SetupInitlialData(global::System.Collections.Generic.Dictionary<string, object> initprops)
		{
			ClearSendData();
			foreach (string key in initprops.Keys)
			{
				object obj = initprops[key];
				if (obj != null)
				{
					if (obj is int)
					{
						object obj2 = initprops[key];
						if (obj2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						AddSendData(key, (int)obj2);
						continue;
					}
					if (obj is bool)
					{
						object obj3 = initprops[key];
						if (obj3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						AddSendData(key, (bool)obj3);
						continue;
					}
					if (obj is string)
					{
						object obj4 = initprops[key];
						if (obj4 != null && !(obj4 is string))
						{
							throw new global::System.InvalidCastException();
						}
						AddSendData(key, obj4 as string);
						continue;
					}
					if (obj is float)
					{
						object obj5 = initprops[key];
						if (obj5 == null)
						{
							throw new global::System.NullReferenceException();
						}
						AddSendData(key, (float)obj5);
						continue;
					}
					if (obj is byte)
					{
						object obj6 = initprops[key];
						if (obj6 == null)
						{
							throw new global::System.NullReferenceException();
						}
						AddSendData(key, (byte)obj6);
						continue;
					}
					if (obj is long)
					{
						object obj7 = initprops[key];
						if (obj7 == null)
						{
							throw new global::System.NullReferenceException();
						}
						AddSendData(key, (long)obj7);
						continue;
					}
				}
				object obj8 = initprops[key];
				if (obj8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				AddSendData(key, (long)obj8);
			}
		}

		public byte[] Pack(bool isRSend = true)
		{
			return global::CP.BinarySerializer.Serialize(PackToObject(isRSend));
		}

		public DynamicPropertyPayload PackToObject(bool isRSend = true)
		{
			global::System.Collections.Generic.Dictionary<int, byte[]> values = ioObject.values;
			ioObject.isRSend = (isRSend ? ((byte)1) : ((byte)0));
			values.Clear();
			try
			{
				foreach (string key in prop.Keys)
				{
					Meta meta = keyMap[key];
					bool flag = prop.TryGetValue(key, out var value);
					byte[] value2;
					if (value != null && flag)
					{
						byte[] array = GetObjectValue(key, meta);
						if (array != null)
						{
							value2 = array;
						}
						else
						{
							global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = objectValue;
							int num = value.Length;
							int objectHeaderLength = ObjectHeaderLength;
							bool flag2 = dictionary.TryGetValue(key, out var value3);
							if (value3 != null && flag2 && objectHeaderLength + num == value3.Length)
							{
								array = value3;
								value2 = value3;
							}
							else
							{
								array = (objectValue[key] = new byte[objectHeaderLength + num]);
								if (array.Length == 0)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[0] = meta.type;
								global::System.Buffer.BlockCopy(global::CP.CustomBitConverter.GetReverseBytes(value.Length), 0, array, 1, 4);
								value2 = array;
							}
						}
						global::System.Buffer.BlockCopy(count: value.Length, dstOffset: ObjectHeaderLength, src: value, srcOffset: 0, dst: array);
					}
					else
					{
						value2 = null;
					}
					ioObject.values.Add(meta.id, value2);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				ioObject.values.Clear();
			}
			return ioObject;
		}

		public virtual void Unpack(byte[] payload)
		{
			try
			{
				Unpack(global::CP.BinarySerializer.Deserialize<DynamicPropertyPayload>(payload));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public virtual void Unpack(DynamicPropertyPayload payload)
		{
			try
			{
				chageProp.Clear();
				foreach (int key in payload.values.Keys)
				{
					if (!idToKeyMap.TryGetValue(key, out var value))
					{
						continue;
					}
					if (payload.values.ContainsKey(key) && payload.values[key] != null && payload.values[key].Length != 0)
					{
						bool flag = payload.values.TryGetValue(key, out var value2);
						if (!chageProp.Contains(value))
						{
							bool flag2 = chageProp.Add(value);
						}
						if (!data.ContainsKey(value))
						{
							data.Add(value, null);
						}
						byte b = value2[0];
						int num = global::CP.CustomBitConverter.ToReverseInt32(value2, 1);
						if ((uint)(b + -1) <= 5u)
						{
							switch (b + -1)
							{
							case 5:
							{
								global::System.Collections.Hashtable hashtable2 = data;
								bool flag3 = global::CP.CustomBitConverter.ToBoolean(value2, 5);
								hashtable2[value] = flag3;
								continue;
							}
							case 4:
							{
								global::System.Collections.Hashtable hashtable = data;
								float num2 = global::CP.CustomBitConverter.ToReverseSingle(value2, 5);
								hashtable[value] = num2;
								continue;
							}
							case 3:
							{
								global::System.Collections.Hashtable hashtable5 = data;
								string value3 = global::System.Text.Encoding.UTF8.GetString(value2, 5, num);
								hashtable5[value] = value3;
								continue;
							}
							case 2:
							{
								global::System.Collections.Hashtable hashtable4 = data;
								long num4 = global::CP.CustomBitConverter.ToReverseInt64(value2, 5);
								hashtable4[value] = num4;
								continue;
							}
							case 1:
							{
								global::System.Collections.Hashtable hashtable3 = data;
								int num3 = global::CP.CustomBitConverter.ToReverseInt32(value2, 5);
								hashtable3[value] = num3;
								continue;
							}
							}
							if (5u >= (uint)value2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::System.Collections.Hashtable hashtable6 = data;
							byte b2 = value2[5];
							hashtable6[value] = b2;
						}
						else
						{
							global::System.Collections.Hashtable hashtable7 = data;
							byte[] value4 = global::Diarkis.Lib.Packet.Slice(value2, 5, num);
							hashtable7[value] = value4;
						}
					}
					else if (data.ContainsKey(value))
					{
						data.Remove(value);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private byte[] GetPayload(string key, int length)
		{
			bool flag = prop.TryGetValue(key, out var value);
			return (value != null && flag) ? value : (prop[key] = new byte[length]);
		}

		private byte[] GetObjectValue(string key, Meta meta)
		{
			int[] valueLength = ValueLength;
			int num = valueLength.Length;
			if ((uint)meta.type >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num2 = valueLength[meta.type];
			byte[] array;
			if (num2 != 0)
			{
				bool flag = objectValue.TryGetValue(key, out var value);
				if (value != null && flag)
				{
					array = value;
				}
				else
				{
					array = (objectValue[key] = new byte[ObjectHeaderLength + num2]);
					if (array.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[0] = meta.type;
					global::System.Buffer.BlockCopy(global::CP.CustomBitConverter.GetReverseBytes(num2), 0, array, 1, 4);
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		private bool CheckType(string key, byte type)
		{
			if (keyMap.ContainsKey(key))
			{
				if (keyMap[key].type == type)
				{
					return true;
				}
				global::CP.LogUtility.LogError("[SyncProperty]AddSendDataで間違ったtypeが指定されました " + (byte)type);
				return false;
			}
			global::CP.LogUtility.LogError("[SyncProperty]" + key + "がkeyMapに登録されていないため、送信データへの追加はできません");
			return false;
		}

		public void SetupSendDataCurrentAll()
		{
			ClearSendData();
			foreach (object key2 in data.Keys)
			{
				if (key2 != null && !(key2 is string))
				{
					throw new global::System.InvalidCastException();
				}
				string key = key2 as string;
				if (!keyMap.ContainsKey(key))
				{
					continue;
				}
				Meta meta = keyMap[key];
				if ((uint)(meta.type + -1) > 5u)
				{
					continue;
				}
				switch (meta.type + -1)
				{
				case 5:
				{
					object obj5 = data[key];
					if (obj5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					AddSendData(key, (bool)obj5);
					break;
				}
				case 4:
				{
					object obj3 = data[key];
					if (obj3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					AddSendData(key, (float)obj3);
					break;
				}
				case 3:
				{
					object obj6 = data[key];
					if (obj6 != null && !(obj6 is string))
					{
						throw new global::System.InvalidCastException();
					}
					AddSendData(key, obj6 as string);
					break;
				}
				case 2:
				{
					object obj2 = data[key];
					if (obj2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					AddSendData(key, (long)obj2);
					break;
				}
				case 1:
				{
					object obj4 = data[key];
					if (obj4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					AddSendData(key, (int)obj4);
					break;
				}
				default:
				{
					object obj = data[key];
					if (obj == null)
					{
						throw new global::System.NullReferenceException();
					}
					AddSendData(key, (byte)obj);
					break;
				}
				}
			}
		}
	}
}
