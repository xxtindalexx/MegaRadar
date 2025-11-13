using System;
using System.Drawing;
using Decal.Adapter.Wrappers;

namespace MegaRadar
{
	/// <summary>
	/// Tracks when a player killed by another player will turn PK again (5 minute NPK timer)
	/// </summary>
	public class NPKTimer : IDisposable
	{
		private string playerName;
		private string killerName;
		private readonly DateTime deathTime;
		private int counter;  // Counts seconds
		private bool disposed;
		private PluginCore core;

		public NPKTimer(PluginCore pluginCore, string name, string killer, DateTime death)
		{
			core = pluginCore;
			playerName = name;
			killerName = killer;
			deathTime = death;
			counter = 0;
		}

		public void Tick()
		{
			if (counter <= 300)  // 5 minutes = 300 seconds
			{
				counter++;

				// Alert at 10 seconds remaining (290 seconds elapsed)
				if (counter == 290)
				{
					core.SendChatMessage($"[NPK Timer] {playerName} will be PK again in 10 seconds!", 6);
				}
				// Final alert when timer expires
				else if (counter == 300)
				{
					core.SendChatMessage($"[NPK Timer] {playerName} is now PK again!", 6);
					Dispose();
				}
			}
		}

		public string GetPlayerName() => playerName;

		public string GetKillerName() => killerName;

		public DateTime GetDeathTime() => deathTime;

		public int GetSecondsRemaining() => Math.Max(0, 300 - counter);

		public void Dispose()
		{
			if (!disposed)
			{
				playerName = null;
				killerName = null;
				disposed = true;
			}
		}
	}

	/// <summary>
	/// Tracks offensive PK tag (when I cast a spell on a target)
	/// Target cannot recall for 20 seconds
	/// </summary>
	public class OffensivePKTagTimer : IDisposable
	{
		private int targetId;
		private string targetName;
		private int counter;
		private bool disposed;
		private PluginCore core;

		public OffensivePKTagTimer(PluginCore pluginCore, int id, string name)
		{
			core = pluginCore;
			targetId = id;
			targetName = name;
			counter = 0;
		}

		public void Tick()
		{
			if (counter <= 20)
			{
				counter++;

				// Alert at 5 seconds remaining
				if (counter == 15)
				{
					if (core.IsPkTagNotifyEnabled())
					{
						core.SendChatMessage($"[PK Tag] {targetName} can recall in 5 seconds", 5);
						core.ShowPKTagWarningText(targetName, 5);
					}
				}
				// Final alert when timer expires
				else if (counter == 20)
				{
					if (core.IsPkTagNotifyEnabled())
					{
						core.SendChatMessage($"[PK Tag] {targetName} can now recall!", 5);
						// Show D3D text above the target's head
						core.ShowPKTagTextAbovePlayer(targetId, $"{targetName} can RECALL!");
					}
					Dispose();
				}
			}
		}

		public void Reset()
		{
			counter = 0;
		}

		public int GetTargetId() => targetId;

		public int GetSecondsRemaining() => Math.Max(0, 20 - counter);

		public void Dispose()
		{
			if (!disposed)
			{
				targetName = null;
				disposed = true;
			}
		}
	}

	/// <summary>
	/// Tracks defensive PK tag (when someone casts a spell on me)
	/// I cannot recall for 20 seconds
	/// </summary>
	public class DefensivePKTagTimer : IDisposable
	{
		private int attackerId;
		private string attackerName;
		private int counter;
		private bool disposed;
		private PluginCore core;

		public DefensivePKTagTimer(PluginCore pluginCore, int id, string name)
		{
			core = pluginCore;
			attackerId = id;
			attackerName = name;
			counter = 0;
		}

		public void Tick()
		{
			if (counter <= 20)
			{
				counter++;

				// Alert immediately when timer expires (can recall again)
				if (counter == 20)
				{
					if (core.IsPkTagNotifyEnabled())
					{
						core.SendChatMessage($"[PK Tag] You can now recall!", 5);
						core.ShowRecallAvailableText();
					}
					Dispose();
				}
			}
		}

		public void Reset()
		{
			counter = 0;
		}

		public int GetAttackerId() => attackerId;

		public int GetSecondsRemaining() => Math.Max(0, 20 - counter);

		public void Dispose()
		{
			if (!disposed)
			{
				attackerName = null;
				disposed = true;
			}
		}
	}
}
