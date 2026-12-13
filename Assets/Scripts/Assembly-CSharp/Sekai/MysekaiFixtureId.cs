using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CP;
using UnitGenerator;

namespace Sekai
{
	[global::UnitGenerator.UnitOfAttribute(typeof(int), global::UnitGenerator.UnitGenerateOptions.Validate)]
	[global::System.ComponentModel.TypeConverterAttribute(typeof(MysekaiFixtureIdTypeConverter))]
	public struct MysekaiFixtureId : global::System.IEquatable<global::Sekai.MysekaiFixtureId>, global::System.IFormattable
	{
		private class MysekaiFixtureIdTypeConverter : global::System.ComponentModel.TypeConverter
		{
			private static readonly global::System.Type WrapperType = typeof(MysekaiFixtureId);

			private static readonly global::System.Type ValueType = typeof(int);

			public override bool CanConvertFrom(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Type sourceType)
			{
				if (!(sourceType == WrapperType))
				{
					if (sourceType == ValueType)
					{
						return true;
					}
					return base.CanConvertFrom(context, sourceType);
				}
				return true;
			}

			public override bool CanConvertTo(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Type destinationType)
			{
				if (!(destinationType == WrapperType))
				{
					if (destinationType == ValueType)
					{
						return true;
					}
					return base.CanConvertTo(context, destinationType);
				}
				return true;
			}

			public override object ConvertFrom(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Globalization.CultureInfo culture, object value)
			{
				if (value != null)
				{
					global::System.Type type = value.GetType();
					if (type == typeof(MysekaiFixtureId))
					{
						return (MysekaiFixtureId)value;
					}
					if (!(type == typeof(int)))
					{
						return base.ConvertFrom(context, culture, value);
					}
					int value2 = (int)value;
					new MysekaiFixtureId
					{
						value = value2
					}.Validate();
					return new MysekaiFixtureId
					{
						value = value2
					};
				}
				return base.ConvertFrom(context, culture, value);
			}

			public override object ConvertTo(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Globalization.CultureInfo culture, object value, global::System.Type destinationType)
			{
				if (value != null)
				{
					if (!(value is MysekaiFixtureId))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					MysekaiFixtureId mysekaiFixtureId = (MysekaiFixtureId)value;
					if (destinationType == WrapperType)
					{
						return mysekaiFixtureId;
					}
					if (!(destinationType == ValueType))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					return mysekaiFixtureId.value;
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		private int value;

		public int AsPrimitive()
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			return mysekaiFixtureId.value;
		}

		public MysekaiFixtureId(int value)
		{
			this.value = value;
			Validate();
		}

		private void Validate()
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			if (mysekaiFixtureId.value <= 0)
			{
				global::CP.LogUtility.LogError("不正なMysekaiFixtureIdです : " + (int)mysekaiFixtureId.value);
			}
		}

		public static explicit operator int(MysekaiFixtureId value)
		{
			return value.value;
		}

		public static explicit operator MysekaiFixtureId(int value)
		{
			new MysekaiFixtureId
			{
				value = value
			}.Validate();
			return new MysekaiFixtureId
			{
				value = value
			};
		}

		public bool Equals(MysekaiFixtureId other)
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			return ((int)mysekaiFixtureId.value).Equals(other.value);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				if (type == typeof(MysekaiFixtureId))
				{
					MysekaiFixtureId reference = (MysekaiFixtureId)obj;
					MysekaiFixtureId mysekaiFixtureId = this;
					MysekaiFixtureId mysekaiFixtureId2 = reference;
					return ((int)mysekaiFixtureId.value).Equals(mysekaiFixtureId2.value);
				}
				bool flag = type == typeof(int);
				MysekaiFixtureId mysekaiFixtureId3 = this;
				if (flag)
				{
					int obj2 = (int)obj;
					return ((int)mysekaiFixtureId3.value).Equals(obj2);
				}
				return ((int)mysekaiFixtureId3.value).Equals(obj);
			}
			return false;
		}

		public static bool operator ==(MysekaiFixtureId x, MysekaiFixtureId y)
		{
			return global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public static bool operator !=(MysekaiFixtureId x, MysekaiFixtureId y)
		{
			return !global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public override int GetHashCode()
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			return ((int)mysekaiFixtureId.value).GetHashCode();
		}

		public override string ToString()
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			return ((int)mysekaiFixtureId.value).ToString();
		}

		public string ToString(string? format, global::System.IFormatProvider? formatProvider)
		{
			MysekaiFixtureId mysekaiFixtureId = this;
			return ((int)mysekaiFixtureId.value).ToString(format, formatProvider);
		}
	}
}
