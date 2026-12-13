using System;

namespace Diarkis.Modules.Timed
{
	public class Number
	{
		private int _current;

		private int _min;

		private int _max;

		private int _step;

		private int _direction;

		private int _interval;

		private int _updated;

		public Number(int current, int min, int max, int step, int interval)
		{
			_current = current;
			_min = min;
			_max = max;
			_step = step;
			_interval = interval;
			_updated = 0;
			_direction = 0;
		}

		public void Incrementer()
		{
			_direction = 1;
		}

		public void Decrementer()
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

		public int GetCurrentValue()
		{
			if (_direction != 0)
			{
				if (_updated == 0)
				{
					return 0;
				}
				int num = Now_();
				int interval = _interval;
				int updated = _updated;
				int step = _step;
				switch (_direction)
				{
				default:
					return 0;
				case 1:
				{
					int current2 = _current;
					int max = _max;
					int num10 = current2;
					int num11 = num - updated;
					int num12 = interval;
					int num13 = num11;
					int result2;
					if (num10 + num12 switch
					{
						0 => 0, 
						-1 => -num13, 
						_ => num13 / num12, 
					} * step > max)
					{
						result2 = max;
					}
					else
					{
						int num14 = current2;
						int num15 = num - updated;
						int num16 = interval;
						int num17 = num15;
						result2 = num14 + num16 switch
						{
							0 => 0, 
							-1 => -num17, 
							_ => num17 / num16, 
						} * step;
					}
					return result2;
				}
				case 2:
				{
					int current = _current;
					int min = _min;
					int num2 = current;
					int num3 = num - updated;
					int num4 = interval;
					int num5 = num3;
					int result;
					if (num2 - num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					} * step < min)
					{
						result = min;
					}
					else
					{
						int num6 = current;
						int num7 = num - updated;
						int num8 = interval;
						int num9 = num7;
						result = num6 - num8 switch
						{
							0 => 0, 
							-1 => -num9, 
							_ => num9 / num8, 
						} * step;
					}
					return result;
				}
				}
			}
			return 0;
		}

		public bool IsIncrementer()
		{
			return _direction == 1;
		}

		public bool IsDecrementer()
		{
			return _direction == 2;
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
