using System;

namespace Diarkis.Modules.Timed
{
	public class State
	{
		private int _circular;

		private int[] _states;

		private int _current;

		private int _direction;

		private int _interval;

		private int _updated;

		public State(int[] states, int interval)
		{
			_states = states;
			_circular = 0;
			_direction = 0;
			_updated = 0;
			_interval = interval;
		}

		public void Circular()
		{
			_circular = 1;
		}

		public void NonCircular()
		{
			_circular = 2;
		}

		public void Forward()
		{
			_direction = 1;
		}

		public void Backward()
		{
			_direction = 2;
		}

		public void Update(int current, int updated)
		{
			_current = current;
			_updated = updated;
		}

		public void Start()
		{
			_updated = Now_();
		}

		public int GetCurrentState()
		{
			if (_circular != 0)
			{
				if (_direction == 0)
				{
					return _states[0];
				}
				if (_updated == 0)
				{
					return _states[0];
				}
				int currentPos_ = GetCurrentPos_();
				int circular = _circular;
				if (circular != 2 && circular == 1)
				{
					return GetCircular_(currentPos_);
				}
				return GetNonCircular_(currentPos_);
			}
			return _states[0];
		}

		private int GetCurrentPos_()
		{
			int num = Now_();
			int interval = _interval;
			int updated = _updated;
			switch (_direction)
			{
			case 1:
			{
				int circular2 = _circular;
				int current2 = _current;
				if (circular2 == 1)
				{
					int num15 = current2;
					int num16 = num - updated;
					int num17 = interval;
					int num18 = num16;
					return num15 + num17 switch
					{
						0 => 0, 
						-1 => -num18, 
						_ => num18 / num17, 
					};
				}
				int num19 = _states.Length;
				int num20 = current2;
				int num21 = num - updated;
				int num22 = interval;
				int num23 = num21;
				int result;
				if (num20 + num22 switch
				{
					0 => 0, 
					-1 => -num23, 
					_ => num23 / num22, 
				} > num19 + -1)
				{
					result = num19 + -1;
				}
				else
				{
					int num24 = current2;
					int num25 = num - updated;
					int num26 = interval;
					int num27 = num25;
					result = num24 + num26 switch
					{
						0 => 0, 
						-1 => -num27, 
						_ => num27 / num26, 
					};
				}
				return result;
			}
			default:
				return 0;
			case 2:
			{
				int circular = _circular;
				int current = _current;
				if (circular == 1)
				{
					int num2 = current;
					int num3 = num - updated;
					int num4 = interval;
					int num5 = num3;
					return num2 - num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					};
				}
				int num6 = current;
				int num7 = num - updated;
				int num8 = interval;
				int num9 = num7;
				int num10 = num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				};
				int num11 = current;
				int num12 = num - updated;
				int num13 = interval;
				int num14 = num12;
				return num10 & ~((int)((uint)(num11 - num13 switch
				{
					0 => 0, 
					-1 => -num14, 
					_ => num14 / num13, 
				}) >> 31 << 31) >> 31);
			}
			}
		}

		private int GetCircular_(int pos)
		{
			int[] states = _states;
			int num;
			long num2;
			if ((uint)pos >> 31 << 31 == 0)
			{
				num = pos;
				num2 = (uint)pos;
			}
			else if (_direction != 2)
			{
				num = pos;
				num2 = (uint)pos;
			}
			else
			{
				int num3 = states.Length;
				int num4 = pos;
				while (num4 + num3 < 0)
				{
					num4 += num3;
				}
				num = num4 + num3;
				num2 = (uint)(num4 + num3);
			}
			int num5 = states.Length;
			if (num > num5 + -1)
			{
				int num6 = num;
				int num7 = num;
				int num8 = num5;
				int num9 = num7;
				num2 = (uint)(num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * num5);
			}
			return states[(nint)num2];
		}

		private int GetNonCircular_(int pos)
		{
			int[] states = _states;
			long num2;
			if ((uint)pos >> 31 << 31 == 0)
			{
				int num = states.Length;
				num2 = ((num + -1 >= pos) ? ((uint)pos) : ((uint)(num + -1)));
			}
			else
			{
				num2 = 0L;
			}
			return states[(nint)num2];
		}

		private int Now_()
		{
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			double totalSeconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalSeconds;
			int result;
			if (totalSeconds == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num = totalSeconds;
				result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}
	}
}
