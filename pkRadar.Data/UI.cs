namespace MegaRadar.Data;

public class UI
{
	public string ServerName { get; set; }

	public string PlayerName { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public bool UsePointer { get; set; }

	public bool UseMarkers { get; set; }

	public bool UseAlerts { get; set; }

	public bool UsePkAlerts { get; set; }

	public bool UseDebuffIcons { get; set; }

	public bool UseTargetHUD { get; set; }

	public bool AutoLockEnabled { get; set; }

	public bool WarDetectEnabled { get; set; }

	public bool DebuffLoggingEnabled { get; set; }

	public bool TugakDetectEnabled { get; set; }

	public bool TugakSoundEnabled { get; set; }

	public bool TargetLockedSoundEnabled { get; set; }
	public bool WarDetectSoundEnabled { get; set; }
	public bool PkTagNotifyEnabled { get; set; }
	public int DeathTimerMinutes { get; set; }

	public bool PortalTrackEnabled { get; set; }
	public bool PortalTrackToSelf { get; set; }
	public bool PortalTrackToAlleg { get; set; }
	public bool PortalTrackToFellow { get; set; }

	public bool UseMiniHud { get; set; }

	public bool LogOnVitae { get; set; }

	public bool LogOnLowComps { get; set; }

	public bool LogOnRemotePw { get; set; }

	public bool LogOnDeath { get; set; }

	public bool AnnounceDeath { get; set; }

	public bool LogOnTier3Rare { get; set; }

	public bool PeriodicFixBusy { get; set; }

	public bool PeriodicMove { get; set; }

	public bool PeriodicSpin { get; set; }

	public bool MeleeToSpeed { get; set; }

	public string RelogRange { get; set; }

	public string RelogInterval { get; set; }

	public int YieldSpellID { get; set; }
}
