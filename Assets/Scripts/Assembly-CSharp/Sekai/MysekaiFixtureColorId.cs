using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CP;
using UnitGenerator;

namespace Sekai
{
	[global::System.ComponentModel.TypeConverterAttribute(typeof(MysekaiFixtureColorIdTypeConverter))]
	[global::UnitGenerator.UnitOfAttribute(typeof(int), global::UnitGenerator.UnitGenerateOptions.Validate)]
	public struct MysekaiFixtureColorId : global::System.IEquatable<global::Sekai.MysekaiFixtureColorId>, global::System.IFormattable
	{
		private class MysekaiFixtureColorIdTypeConverter : global::System.ComponentModel.TypeConverter
		{
			private static readonly global::System.Type WrapperType = typeof(MysekaiFixtureColorId);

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
					if (type == typeof(MysekaiFixtureColorId))
					{
						return (MysekaiFixtureColorId)value;
					}
					if (!(type == typeof(int)))
					{
						return base.ConvertFrom(context, culture, value);
					}
					int value2 = (int)value;
					new MysekaiFixtureColorId
					{
						value = value2
					}.Validate();
					return new MysekaiFixtureColorId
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
					if (!(value is MysekaiFixtureColorId))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					MysekaiFixtureColorId mysekaiFixtureColorId = (MysekaiFixtureColorId)value;
					if (destinationType == WrapperType)
					{
						return mysekaiFixtureColorId;
					}
					if (!(destinationType == ValueType))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					return mysekaiFixtureColorId.value;
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		private int value;

		public int AsArrayIndex()
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return mysekaiFixtureColorId.value + -1;
		}

		public int AsPrimitive()
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return mysekaiFixtureColorId.value;
		}

		public MysekaiFixtureColorId(int value)
		{
			this.value = value;
			Validate();
		}

		private void Validate()
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			if (mysekaiFixtureColorId.value <= 0)
			{
				global::CP.LogUtility.LogError("不正なMysekaiFixtureColorIdです : " + (int)mysekaiFixtureColorId.value);
			}
		}

		public static explicit operator int(MysekaiFixtureColorId value)
		{
			return value.value;
		}

		public static explicit operator MysekaiFixtureColorId(int value)
		{
			new MysekaiFixtureColorId
			{
				value = value
			}.Validate();
			return new MysekaiFixtureColorId
			{
				value = value
			};
		}

		public bool Equals(MysekaiFixtureColorId other)
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return ((int)mysekaiFixtureColorId.value).Equals(other.value);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				if (type == typeof(MysekaiFixtureColorId))
				{
					MysekaiFixtureColorId reference = (MysekaiFixtureColorId)obj;
					MysekaiFixtureColorId mysekaiFixtureColorId = this;
					MysekaiFixtureColorId mysekaiFixtureColorId2 = reference;
					return ((int)mysekaiFixtureColorId.value).Equals(mysekaiFixtureColorId2.value);
				}
				bool flag = type == typeof(int);
				MysekaiFixtureColorId mysekaiFixtureColorId3 = this;
				if (flag)
				{
					int obj2 = (int)obj;
					return ((int)mysekaiFixtureColorId3.value).Equals(obj2);
				}
				return ((int)mysekaiFixtureColorId3.value).Equals(obj);
			}
			return false;
		}

		public static bool operator ==(MysekaiFixtureColorId x, MysekaiFixtureColorId y)
		{
			return global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public static bool operator !=(MysekaiFixtureColorId x, MysekaiFixtureColorId y)
		{
			return !global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public override int GetHashCode()
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return ((int)mysekaiFixtureColorId.value).GetHashCode();
		}

		public override string ToString()
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return ((int)mysekaiFixtureColorId.value).ToString();
		}

		public string ToString(string? format, global::System.IFormatProvider? formatProvider)
		{
			MysekaiFixtureColorId mysekaiFixtureColorId = this;
			return ((int)mysekaiFixtureColorId.value).ToString(format, formatProvider);
		}
	}
}
