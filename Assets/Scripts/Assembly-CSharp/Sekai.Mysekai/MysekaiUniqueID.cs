using System;

namespace Sekai.Mysekai
{
	public class MysekaiUniqueID : global::System.IEquatable<global::Sekai.Mysekai.MysekaiUniqueID>
	{
		private global::System.Guid _guid;

		public static MysekaiUniqueID InValid { get; } = new MysekaiUniqueID
		{
			_guid = global::System.Guid.Empty
		};

		public global::System.Guid Guid => _guid;

		public MysekaiUniqueID()
		{
			_guid = global::System.Guid.NewGuid();
		}

		public override string ToString()
		{
			return _guid.ToString("N");
		}

		public MysekaiUniqueID(string guid)
		{
			_guid = global::System.Guid.Parse(guid);
		}

		public static MysekaiUniqueID Build(string uniqueId)
		{
			return new MysekaiUniqueID(uniqueId);
		}

		public override int GetHashCode()
		{
			return _guid.GetHashCode();
		}

		public static bool operator ==(MysekaiUniqueID a, MysekaiUniqueID b)
		{
			if (a is not null && b is not null)
			{
				return a._guid == b._guid;
			}
			return a is null && b is null;
		}

		public static bool operator !=(MysekaiUniqueID a, MysekaiUniqueID b)
		{
			return !(a == b);
		}

		public bool Equals(MysekaiUniqueID other)
		{
			if (this is not null && other is not null)
			{
				return _guid == other._guid;
			}
			return this is null && other is null;
		}

		public override bool Equals(object obj)
		{
			if (this is null)
			{
				return this is null && obj == null;
			}
			if (obj == null)
			{
				return this is null && obj == null;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			if (!(obj is MysekaiUniqueID))
			{
				throw new global::System.InvalidCastException();
			}
			return Equals(obj as MysekaiUniqueID);
		}
	}
}
