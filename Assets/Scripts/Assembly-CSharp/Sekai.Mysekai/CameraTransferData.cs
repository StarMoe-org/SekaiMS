namespace Sekai.Mysekai
{
	public class CameraTransferData
	{
		public float Pitch { get; }

		public float Yaw { get; }

		public float FOV { get; }

		public float Distance { get; }

		public CameraTransferData(float pitch, float yaw, float fov, float distance)
		{
			Pitch = pitch;
			Yaw = yaw;
			FOV = fov;
			Distance = distance;
		}
	}
}
