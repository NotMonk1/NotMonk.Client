using System;

namespace NotMonk_Client.Admin
{
	internal class Mods
	{
		public static void Awake()
		{

		}

		public static void OnKickAll()
		{
			NetworkSystem.Instance.ReturnToSinglePlayer();
		}
	}
}