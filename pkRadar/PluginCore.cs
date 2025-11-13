using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using VirindiViewService;
using VirindiViewService.Controls;
using MegaRadar.Data;
using MegaRadar.Properties;
using MegaRadar.Views;
using DecalWrite = Decal.Adapter.Wrappers.WriteTextFormats;
using VVSWrite = VirindiViewService.WriteTextFormats;


namespace MegaRadar;

[FriendlyName("MegaRadar")]
public class PluginCore : PluginBase
{
	public struct MovementDetected
	{
		private CoordsObject prev;

		private CoordsObject current;

		private WorldObject obj;

		private bool hasMoved;

		public MovementDetected(WorldObject obj1)
		{
			prev = obj1.Coordinates();
			current = prev;
			obj = obj1;
			hasMoved = false;
		}

		public CoordsObject getPreviousCoordindates()
		{
			return prev;
		}

		public WorldObject getObject()
		{
			return obj;
		}

		public bool isObject(WorldObject obj1)
		{
			bool result = false;
			if (obj == obj1)
			{
				result = true;
			}
			return result;
		}

		public void updateCoords(CoordsObject c1)
		{
			prev = current;
			current = c1;
			if (!prev.Equals(current))
			{
				hasMoved = true;
			}
		}

		public bool objMoved()
		{
			return hasMoved;
		}
	}

	private XMLRepository DB;

	private MainView Form;

	private MiniHudView MiniHud;

	private Timer Refresher;

	private D3DObj PointArrow;

	private int LastSelected = 0;

	private Dictionary<int, D3DObj> Shapes;

	private static Dictionary<int, DeathInfo> DeathTimers;

	private List<Dictionary<int, D3DObj>> Debuffs = new List<Dictionary<int, D3DObj>>();

	private D3DObj PlayerText;

	private string PlayerTextCurrent = "";

	private List<string> PreFound;

	private bool Init = false;

	private bool UseMarkers = false;

	private bool UsePointer = false;

	private bool UseAlerts = false;

	private bool UsePkAlerts = false;

	private bool UseDebuffIcons = false;

	private bool UseTargetHUD = false;

	private bool AutoLockEnabled = false;

	private bool WarDetectEnabled = false;

	private bool DebuffLoggingEnabled = false;

	private bool TugakDetectEnabled = false;
	private D3DObj TugakText = null;
	private D3DObj TugakShapeMarker = null;
	private System.Threading.Timer TugakRemoveTimer = null;

	// PK Tag recall text
	private D3DObj RecallAvailableText = null;
	private D3DObj PKTagWarningText = null;
	private System.Threading.Timer PKTagWarningRemoveTimer = null;
	private System.Threading.Timer RecallTextRemoveTimer = null;
	// NPK Timer D3D alerts
	private D3DObj NPKAlert10SecText = null;
	private D3DObj NPKAlert0SecText = null;
	private System.Threading.Timer NPKAlert10SecRemoveTimer = null;
	private System.Threading.Timer NPKAlert0SecRemoveTimer = null;

	// Sound alert toggles
	private bool TugakSoundEnabled = true;
	private bool TargetLockedSoundEnabled = true;
	private bool WarDetectSoundEnabled = true;

	// CheatCentral Achievement System
	private D3DObj AchievementText = null;
	private System.Threading.Timer AchievementRemoveTimer = null;
	private Dictionary<int, System.Threading.Timer> CheatCheckboxTimers = new Dictionary<int, System.Threading.Timer>();
	private bool PkTagNotifyEnabled = true;

	// Yield spell configuration
	private int YieldSpellID = 280;
	private int DeathTimerMinutes = 5;

	// Portal tracking options
	private bool PortalTrackEnabled = false;
	private bool PortalTrackToSelf = false;
	private bool PortalTrackToAlleg = false;
	private bool PortalTrackToFellow = false;

	// Player tracking for portal/recall announcements
	private class TrackedPlayer
	{
		public string Name { get; set; }
		public CoordsObject LastCoords { get; set; }
		public int LastLandblock { get; set; }
		public int MonarchId { get; set; }
		public int AllegianceId { get; set; }
		public int Vitae { get; set; }
	}
	private Dictionary<int, TrackedPlayer> TrackedPlayers = new Dictionary<int, TrackedPlayer>();

	private int LockedTargetId = 0;

	// Track recent spell words by caster for war detection
	private Dictionary<string, SpellCastInfo> recentSpellCasts = new Dictionary<string, SpellCastInfo>();

	// Track players who have recently targeted/damaged you
	private Dictionary<string, DateTime> playersTargetingMe = new Dictionary<string, DateTime>();

	// Track recent alerts to prevent duplicates
	private Dictionary<string, DateTime> recentAlerts = new Dictionary<string, DateTime>();

	// Track recent spell alerts to prevent duplicate alerts from enchantment system
	private Dictionary<string, DateTime> recentSpellAlerts = new Dictionary<string, DateTime>();

	private class SpellCastInfo
	{
		public string SpellWords { get; set; }
		public DateTime CastTime { get; set; }
		public bool AlertedAlready { get; set; }
	}

	private bool LogOnVitae = false;

	private bool LogOnLowComps = false;

	private bool LogOnRemotePw = false;

	private bool LogOnDeath = false;

	private bool AnnounceDeath = false;

	private bool LogOnTier3Rare = false;

	private bool PeriodicFixBusy = false;

	private bool PeriodicMove = false;

	private bool PeriodicSpin = false;

	private static bool ANY_GUILD = true;

	private bool MeleeToSpeed = false;

	private string RelogRange = "";

	private string RelogInterval = "";

	private DateTime LastAction;

	private bool Authorized = false;

	private string CharacterAuthIds = null;

	private string MonarchAuthIds = null;

	private bool PkLog = false;

	private bool LogoutFlag = false;

	private bool LoggingOut = false;

	private int PeriodicCheckTick = 15;

	private bool gLoginComplete = false;

	private static bool gLoginPortalSpace = false;

	private static int pkLogRange;

	private static int gMonarchId = 0;

	private int gCharacterId = 0;

	private string gMonarchName = "";

	private int NumberOfEnemies;

	private int NumberOfFriends;

	private int LogInState = 0;

	private bool holdingWindow = false;

	private static bool gOutside = false;

	private int LogoutTick = 0;

	private List<MovementDetected> gMovement = new List<MovementDetected>();

	private Dictionary<int, DebuffedObject> DebuffTracker = new Dictionary<int, DebuffedObject>();

	private SoundPlayer EnemySound;

	private SoundPlayer DefinedSound;

	private SoundPlayer TugakSound;

	private SoundPlayer TargetLockedSound;

	private SoundPlayer WarDetectSound;

	private SoundPlayer AchievementSound;

	private readonly bool debugging = false;

	private readonly bool whiteworld = false;

	private readonly int debugging_level = 1;

	private readonly TimeSpan AFK_Threshold = TimeSpan.FromSeconds(30.0);

	private HudView TargetHud;

	private HudEmulator TargetSurface;

	private TargetInfo target = new TargetInfo();

	private int TargetHudDrawingXOffset = 0;

	private int TargetHudDrawingYOffset = 20;

	private int YMarginOffset = 0;

	private int vTankStartTicks = 0;

	private bool vTankStarted = false;

	private const int CHARMIN_MONARCH_ID = 1342177758;

	private const int DARKSIDE_MONARCH_ID = 1342177426;

	private const bool USE_AUTHORIZATION = false;

	// Tier 3+ Rare WCIDs for auto-logout
	private static readonly HashSet<int> Tier3PlusRares = new HashSet<int>
	{
		// Tier 3
		30250, 30251, 30252, 30258, 52034,
		// Tier 4
		30352, 30353, 30354, 30355, 30356, 30357, 30358, 30359, 30360, 30361,
		30362, 30363, 30364, 30365, 30366, 30367, 30368, 30369, 30370, 30371,
		30372, 30373, 30510, 30511, 30512, 30513, 30514, 30515, 30516, 30517,
		30518, 30519, 30520, 30521, 30522, 30523, 30524, 30525, 30526, 30527,
		30528, 30529, 30530, 30531, 30532, 30533, 30534,
		// Tier 5
		30074, 30075, 30076, 30077, 30078, 30079, 30080, 30081, 30082, 30083,
		30084, 30085, 30086, 30087, 30088, 30089, 30090, 30091, 30092, 30093,
		30094, 30095, 30096, 30097, 30098, 30099, 30100, 30101, 30102, 30103,
		30104, 30105, 30106, 30110, 30111, 30112, 30113, 30114, 30115, 30116,
		30117, 30118, 30119, 30120, 30121, 30122, 30123, 30124, 30125, 30126,
		30127, 30128, 30129, 30130, 30131, 30132, 30133, 30134, 30135, 30136,
		30137, 30139, 30140, 30141, 30142, 30143, 30144, 30145, 30146, 30147,
		30148, 30149, 30150, 30151, 30152, 30153, 30154, 30155, 30156, 30157,
		30158, 30159, 30160, 30161, 30162, 30163, 30164, 30165, 30166, 30167,
		30168, 30169, 30171, 30173, 30174, 30175, 30176, 30179, 30180, 30247,
		30248, 30249, 30253, 30254, 30318, 30936,
		// Tier 6
		30302, 30303, 30304, 30305, 30306, 30307, 30308, 30309, 30310, 30311,
		30312, 30313, 30314, 30315, 30316, 30317, 30318, 30319, 30320, 30321,
		30322, 30323, 30324, 30325, 30326, 30327, 30328, 45461, 30330, 30331,
		30332, 30333, 30334, 30335, 30336, 30337, 30338, 30339, 30340, 30341,
		30342, 30343, 30344, 30345, 30346, 30347, 30348, 30349, 30350, 30351,
		30374, 30375, 30376, 30377, 30378, 42662, 42663, 42664, 42665, 42666, 43848
	};

	// Track which tier 3+ rares we've already seen to avoid repeated logout attempts
	private HashSet<int> SeenTier3Rares = new HashSet<int>();

	private Entry[] Entries;

	private Entry[] gPks;

	private Entry[] gFriends;

	private static List<string> gSquelchAlert;

	private Timer Beeper;

	private Timer LogoutTimer;

	private Timer VTankStartTimer;

	private Timer VitalsTimer;

	private Timer GeneralTimer;

	private Timer StartupTimer;

	private static Timer RelogTimer = new Timer();

	private static int RelogTicks = 0;

	// PK Timer infrastructure
	private Timer PkTimerTick;
	private Dictionary<int, OffensivePKTagTimer> OffensiveTagTimers = new Dictionary<int, OffensivePKTagTimer>();
	private DefensivePKTagTimer DefensiveTagTimer = null;

	// NPK Alert tracking (for Death Timer D3D text)
	private HashSet<int> NPKAlerted10Sec = new HashSet<int>();  // Track who we've alerted at 10 seconds
	private HashSet<int> NPKAlerted0Sec = new HashSet<int>();   // Track who we've alerted at 0 seconds

	private static int RelogTimeSec;

	private static DateTime RelogTime;

	private static bool Relog = false;

	private static string LastLoggedByPlayerName = "something";

	public const int WM_KEYDOWN = 256;

	public const int WM_KEYUP = 257;

	public const int VK_INSERT = 45;

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern bool PostMessage(IntPtr hhwnd, uint msg, IntPtr wparam, UIntPtr lparam);

	[DllImport("user32.dll")]
	public static extern bool SetWindowText(IntPtr hWnd, string text);

	private void SendInsert()
	{
		PostMessage(CoreManager.Current.Decal.Hwnd, 256u, (IntPtr)45, (UIntPtr)22151169uL);
		PostMessage(CoreManager.Current.Decal.Hwnd, 257u, (IntPtr)45, (UIntPtr)3243376641u);
	}

	private void SendInsert(int repeats)
	{
		for (int i = 0; i < repeats; i++)
		{
			PostMessage(CoreManager.Current.Decal.Hwnd, 256u, (IntPtr)45, (UIntPtr)22151169uL);
			PostMessage(CoreManager.Current.Decal.Hwnd, 257u, (IntPtr)45, (UIntPtr)3243376641u);
		}
	}

	private void ClickFellowName()
	{
		SendMouseClick(1851, 514);
	}

	private void SendMouseClick(int x, int y)
	{
		SendMouseClickCheck(CoreManager.Current.Decal.Hwnd, (short)x, (short)y);
	}

	private void SendMouseClickCheck(IntPtr wnd, short x, short y)
	{
		int num = (y << 16) | (x & 0xFFFF);
		PostMessage(wnd, 512u, (IntPtr)0, (UIntPtr)(ulong)num);
		PostMessage(wnd, 513u, (IntPtr)1, (UIntPtr)(ulong)num);
		PostMessage(wnd, 514u, (IntPtr)0, (UIntPtr)(ulong)num);
	}

	private void LogIn()
	{
		DB.SetLoggingInFlag();
		StartupTimer.Start();
		SendMouseClick(348, 389);
	}

	private void UpdateWindowTitle(string title)
	{
		SetWindowText(CoreManager.Current.Decal.Hwnd, title);
	}

	protected override void Startup()
	{
		try
		{
			DebugLog("Startup() called");
			DebugLog("[pkRadar] Build 2025-11-08-00:00 LOADING...");
			DB = new XMLRepository();

			// Initialize location manager for dungeon/landblock translation
			LocationManager.Initialize();

			// Initialize war spell detector for hostile spell detection
			WarSpellDetector.Initialize();

			Shapes = new Dictionary<int, D3DObj>();
			if (DeathTimers == null)
			{
				DeathTimers = new Dictionary<int, DeathInfo>();
			}
			for (int i = 0; i < 12; i++)
			{
				Dictionary<int, D3DObj> item = new Dictionary<int, D3DObj>();
				Debuffs.Add(item);
			}
			PreFound = new List<string>();
			Entries = DB.GetEntries();
			gPks = DB.GetEnemies();
			gFriends = DB.GetFriends();
			bool flag = false;
			CoreManager.Current.PluginInitComplete += Current_PluginInitComplete;
			Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
			Core.CharacterFilter.Death += CharacterFilter_DeathEvent;
			Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
			Core.CharacterFilter.SpellCast += SpellCast;
			if (RelogTimer.Enabled)
			{
				gLoginPortalSpace = false;
				Relog = false;
				PkLog = false;
				DB.ClearLoggingInFlag();
			}
			Beeper = new Timer();
			Beeper.Interval = 500;
			Beeper.Tick += Beeper_Tick;
			LogoutTimer = new Timer();
			LogoutTimer.Interval = 1000;
			LogoutTimer.Tick += LogoutTimer_Tick;
			VTankStartTimer = new Timer();
			VTankStartTimer.Interval = 1000;
			VTankStartTimer.Tick += VTankStartTimer_Tick;
			GeneralTimer = new Timer();
			GeneralTimer.Interval = 10000;
			GeneralTimer.Tick += GeneralTimer_Tick;
			StartupTimer = new Timer();
			StartupTimer.Interval = 30000;
			StartupTimer.Tick += StartupTimer_Tick;
			PkTimerTick = new Timer();
			PkTimerTick.Interval = 1000;  // 1 second
			PkTimerTick.Tick += PkTimerTick_Tick;
			PkTimerTick.Start();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception12: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	[DllImport("Kernel32.dll")]
	public static extern bool Beep(int dwFreq, int dwDuration);

	private void Beeper_Tick(object sender, EventArgs e)
	{
	}

	private void LogoutTimer_Tick(object sender, EventArgs e)
	{
		LogoutTick++;
		DebugPrintString("Ensuring you log out!", 128, 0, 5);
		switch (LogoutTick)
		{
		case 2:
			ChatInterface.InvokeChatParser("/vt start");
			break;
		case 5:
			ChatInterface.InvokeChatParser("/vt start");
			ChatInterface.InvokeChatParser("/vt opt set enablecombat false");
			ChatInterface.InvokeChatParser("/vt opt set enablelooting false");
			break;
		case 20:
			Host.Actions.Logout();
			break;
		case 60:
			Environment.Exit(0);
			break;
		}
	}

	private void GeneralTimer_Tick(object sender, EventArgs e)
	{
		switch (LogInState)
		{
		case 0:
			ChatInterface.InvokeChatParser("/powersaver 5000");
			GeneralTimer.Interval = 15000;
			LogInState = 1;
			break;
		case 1:
			ChatInterface.InvokeChatParser("/powersaver 2500");
			GeneralTimer.Interval = 5000;
			LogInState = 2;
			break;
		case 2:
			ChatInterface.InvokeChatParser("/powersaver 1000");
			GeneralTimer.Interval = 2000;
			LogInState = 3;
			break;
		case 3:
			ChatInterface.InvokeChatParser("/powersaver 5");
			GeneralTimer.Stop();
			LogInState = 4;
			break;
		}
	}

	private void StartupTimer_Tick(object sender, EventArgs e)
	{
		DB.ClearLoggingInFlag();
		StartupTimer.Stop();
	}

	private void VTankStartTimer_Tick(object sender, EventArgs e)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		if (!vTankStarted)
		{
			ChatInterface.InvokeChatParser("/vt start");
			ChatInterface.InvokeChatParser("/vt opt set enablecombat true");
			ChatInterface.InvokeChatParser("/vt opt set enablelooting true");
			vTankStartTicks++;
			if (vTankStartTicks < 5)
			{
				if (!MeleeToSpeed)
				{
					VTankStartTimer.Stop();
					VTankStartTimer.Dispose();
				}
				vTankStarted = true;
			}
		}
		if (MeleeToSpeed && (int)Host.Actions.CombatMode == 2)
		{
			SendInsert(6);
			VTankStartTimer.Stop();
			VTankStartTimer.Dispose();
		}
	}

	private void PkTimerTick_Tick(object sender, EventArgs e)
	{
		try
		{
			// Tick all offensive PK tag timers
			var expiredOffensive = new List<int>();
			foreach (var kvp in OffensiveTagTimers)
			{
				kvp.Value.Tick();
				if (kvp.Value.GetSecondsRemaining() == 0)
				{
					expiredOffensive.Add(kvp.Key);
				}
			}
			foreach (var key in expiredOffensive)
			{
				OffensiveTagTimers[key].Dispose();
				OffensiveTagTimers.Remove(key);
			}

			// Tick defensive PK tag timer if exists
			if (DefensiveTagTimer != null)
			{
				DefensiveTagTimer.Tick();
				if (DefensiveTagTimer.GetSecondsRemaining() == 0)
				{
					DefensiveTagTimer.Dispose();
					DefensiveTagTimer = null;
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("PkTimerTick Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected override void Shutdown()
	{
		try
		{
			if (Beeper.Enabled)
			{
				Beeper.Stop();
			}
			Beeper = null;
			if (Relog)
			{
				RelogTimer.Start();
				RelogTime = DateTime.Now;
			}
			GeneralTimer.Stop();
			ChatInterface.InvokeChatParser("/powersaver 5");
			Refresher.Stop();
			VitalsTimer.Stop();
			VTankStartTimer.Stop();
			LogoutTimer.Stop();

			// Cleanup PK Timers
			if (PkTimerTick != null)
			{
				PkTimerTick.Stop();
				PkTimerTick.Dispose();
				PkTimerTick = null;
			}

			// Dispose all offensive PK tag timers
			foreach (var kvp in OffensiveTagTimers)
			{
				kvp.Value.Dispose();
			}
			OffensiveTagTimers.Clear();

			// Dispose defensive PK tag timer if exists
			if (DefensiveTagTimer != null)
			{
				DefensiveTagTimer.Dispose();
				DefensiveTagTimer = null;
			}

			// Cleanup recall available text
			RemoveRecallAvailableText();

			DestroyTargetHudView();
			RemoveTugakVisual();
			Core.ItemSelected -= Core_ItemSelected;
			Core.ContainerOpened -= Core_ContainerOpened;
			Core.CommandLineText -= Core_CommandLineText;
			Core.ChatBoxMessage -= Core_ChatBoxMessage;
			CoreManager.Current.PluginInitComplete -= Current_PluginInitComplete;
			Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
			Core.WorldFilter.CreateObject -= WorldFilter_CreateObject;
			Core.WorldFilter.MoveObject -= WorldFilter_MoveObject;
			Core.WorldFilter.ReleaseObject -= WorldFilter_ReleaseObject;
			Core.ItemDestroyed -= Core_ItemDestroyed;
			Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
			Core.CharacterFilter.Death -= CharacterFilter_DeathEvent;
			Core.CharacterFilter.SpellCast -= SpellCast;
			Form.Dispose();
			Form = null;
			if (MiniHud != null)
			{
				MiniHud.Dispose();
				MiniHud = null;
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception13: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void DebugLog(string message)
	{
		try
		{
			string logPath = @"C:\Games\pkRadar_startup.txt";

			// Clear log file if it's older than 7 days
			if (System.IO.File.Exists(logPath))
			{
				DateTime lastWrite = System.IO.File.GetLastWriteTime(logPath);
				if ((DateTime.Now - lastWrite).TotalDays > 3)
				{
					System.IO.File.Delete(logPath);
				}
			}

			string timestamp = DateTime.Now.ToString("MM/dd/yyyy h:mm:ss tt");
			System.IO.File.AppendAllText(logPath, $"{timestamp} - {message}\n");
		}
		catch { }
	}

	// Public method for timers to send chat messages
	public void SendChatMessage(string message, int color)
	{
		try
		{
			Host.Actions.AddChatText(message, color);
		}
		catch { }
	}

	// Public method to check if PK Tag notifications are enabled
	public bool IsPkTagNotifyEnabled()
	{
		return PkTagNotifyEnabled;
	}

	// Public method to show D3D text above player's head
	public void ShowRecallAvailableText()
	{
		try
		{
			// Remove existing text if any
			RemoveRecallAvailableText();

			// Create D3D text above player's head (bright green, fully opaque)
			int playerId = Core.CharacterFilter.Id;
			RecallAvailableText = Core.D3DService.MarkObjectWith3DText(playerId, "You can RECALL!", "Times New Roman", Color.Lime.ToArgb());
			RecallAvailableText.Scale(0.4f);  // Large text for visibility
			RecallAvailableText.Anchor(playerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(playerId) + 0.3f);
			RecallAvailableText.ScaleZ = 0.4f;
			RecallAvailableText.PBounce = 1f;
			RecallAvailableText.Autoscale = true;
			RecallAvailableText.HBounce = 0f;
			RecallAvailableText.OrientToCamera(true);
			RecallAvailableText.Visible = true;

			// Set timer to remove text after 5 seconds
			RecallTextRemoveTimer = new System.Threading.Timer(RemoveRecallTextCallback, null, 5000, System.Threading.Timeout.Infinite);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemoveRecallTextCallback(object state)
	{
		try
		{
			RemoveRecallAvailableText();
		}
		catch { }
	}

	private void RemoveRecallAvailableText()
	{
		try
		{
			if (RecallAvailableText != null)
			{
				((DisposableByRefObject)RecallAvailableText).Dispose();
				RecallAvailableText = null;
			}

			if (RecallTextRemoveTimer != null)
			{
				RecallTextRemoveTimer.Dispose();
				RecallTextRemoveTimer = null;
			}
	}
	catch { }
}

public void ShowPKTagWarningText(string playerName, int secondsRemaining)
	{
		try
		{
			RemovePKTagWarningText();

			int playerId = Core.CharacterFilter.Id;
			PKTagWarningText = Core.D3DService.MarkObjectWith3DText(playerId, $"{playerName} can recall in {secondsRemaining}s!", "Times New Roman", Color.Purple.ToArgb());
			PKTagWarningText.Scale(0.4f);
			PKTagWarningText.Anchor(playerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(playerId) + 0.3f);
			PKTagWarningText.ScaleZ = 0.4f;
			PKTagWarningText.PBounce = 1f;
			PKTagWarningText.Autoscale = true;
			PKTagWarningText.HBounce = 0f;
			PKTagWarningText.OrientToCamera(true);
			PKTagWarningText.Visible = true;

			// Auto-remove after 3 seconds
			PKTagWarningRemoveTimer = new System.Threading.Timer(RemovePKTagWarningCallback, null, 3000, System.Threading.Timeout.Infinite);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	// Show D3D text above the user's head (not the target's)
	public void ShowPKTagTextAbovePlayer(int targetId, string message)
	{
		try
		{
			WorldObject target = Core.WorldFilter[targetId];
			if (target != null)
			{
				// Display above YOUR head, not the target's head
				int playerId = Core.CharacterFilter.Id;
				D3DObj textObj = Core.D3DService.MarkObjectWith3DText(playerId, message, "Times New Roman", Color.Purple.ToArgb());
				textObj.Scale(0.4f);
				textObj.Anchor(playerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(playerId) + 0.3f);
				textObj.ScaleZ = 0.4f;
				textObj.PBounce = 1f;
				textObj.Autoscale = true;
				textObj.HBounce = 0f;
				textObj.OrientToCamera(true);
				textObj.Visible = true;

				// Auto-remove after 5 seconds
				System.Threading.Timer removeTimer = new System.Threading.Timer((state) => {
					try { ((DisposableByRefObject)textObj).Dispose(); } catch { }
				}, null, 5000, System.Threading.Timeout.Infinite);
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemovePKTagWarningCallback(object state)
	{
		try
		{
			RemovePKTagWarningText();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemovePKTagWarningText()
	{
		try
		{
			if (PKTagWarningRemoveTimer != null)
			{
				PKTagWarningRemoveTimer.Dispose();
				PKTagWarningRemoveTimer = null;
			}

			if (PKTagWarningText != null)
			{
				((DisposableByRefObject)PKTagWarningText).Dispose();
				PKTagWarningText = null;
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	public void ShowNPKAlert10Sec(int targetPlayerId, string victimName, string verb, int secondsRemaining)
	{
		try
		{
			// Remove existing text if any
			RemoveNPKAlert10SecText();

			// Create D3D text above the target player's head (bright yellow)
			NPKAlert10SecText = Core.D3DService.MarkObjectWith3DText(targetPlayerId, $"{victimName} {verb} RED in {secondsRemaining} seconds!", "Times New Roman", Color.Yellow.ToArgb());
			NPKAlert10SecText.Scale(0.4f);
			NPKAlert10SecText.Anchor(targetPlayerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(targetPlayerId) + 0.3f);
			NPKAlert10SecText.ScaleZ = 0.4f;
			NPKAlert10SecText.PBounce = 1f;
			NPKAlert10SecText.Autoscale = true;
			NPKAlert10SecText.HBounce = 0f;
			NPKAlert10SecText.OrientToCamera(true);
			NPKAlert10SecText.Visible = true;

			// Set timer to remove text after 3 seconds
			NPKAlert10SecRemoveTimer = new System.Threading.Timer(RemoveNPKAlert10SecCallback, null, 3000, System.Threading.Timeout.Infinite);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemoveNPKAlert10SecCallback(object state)
	{
		try
		{
			RemoveNPKAlert10SecText();
		}
		catch { }
	}

	private void RemoveNPKAlert10SecText()
	{
		try
		{
			if (NPKAlert10SecText != null)
			{
				((DisposableByRefObject)NPKAlert10SecText).Dispose();
				NPKAlert10SecText = null;
			}

			if (NPKAlert10SecRemoveTimer != null)
			{
				NPKAlert10SecRemoveTimer.Dispose();
				NPKAlert10SecRemoveTimer = null;
			}
		}
		catch { }
	}

	public void ShowNPKAlert0Sec(int targetPlayerId, string victimName, string verb)
	{
		try
		{
			// Remove existing text if any
			RemoveNPKAlert0SecText();

			// Create D3D text above the player who is turning red (bright red)
			NPKAlert0SecText = Core.D3DService.MarkObjectWith3DText(targetPlayerId, $"{victimName} {verb} RED NOW!", "Times New Roman", Color.Red.ToArgb());
			NPKAlert0SecText.Scale(0.5f);
			NPKAlert0SecText.Anchor(targetPlayerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(targetPlayerId) + 0.3f);
			NPKAlert0SecText.ScaleZ = 0.5f;
			NPKAlert0SecText.PBounce = 1f;
			NPKAlert0SecText.Autoscale = true;
			NPKAlert0SecText.HBounce = 0f;
			NPKAlert0SecText.OrientToCamera(true);
			NPKAlert0SecText.Visible = true;

			// Set timer to remove text after 5 seconds
			NPKAlert0SecRemoveTimer = new System.Threading.Timer(RemoveNPKAlert0SecCallback, null, 5000, System.Threading.Timeout.Infinite);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemoveNPKAlert0SecCallback(object state)
	{
		try
		{
			RemoveNPKAlert0SecText();
		}
		catch { }
	}

	private void RemoveNPKAlert0SecText()
	{
		try
		{
			if (NPKAlert0SecText != null)
			{
				((DisposableByRefObject)NPKAlert0SecText).Dispose();
				NPKAlert0SecText = null;
			}

			if (NPKAlert0SecRemoveTimer != null)
			{
				NPKAlert0SecRemoveTimer.Dispose();
				NPKAlert0SecRemoveTimer = null;
			}
		}
		catch { }
	}

	protected unsafe void Current_PluginInitComplete(object sender, EventArgs e)
	{
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		try
		{
			DebugLog("PluginInitComplete called");
			DebugLog($"Host is {(Host != null ? "NOT NULL" : "NULL")}");
			DebugLog($"DB is {(DB != null ? "NOT NULL" : "NULL")}");
			DebugLog($"Core is {(Core != null ? "NOT NULL" : "NULL")}");

			DebugLog("About to call DB.GetUI");
			UI uI = DB.GetUI(Core.CharacterFilter.Server, Core.CharacterFilter.Name);
			DebugLog($"DB.GetUI returned, uI is {(uI != null ? "NOT NULL" : "NULL")}");

			DebugLog("About to create MainView");
			Form = new MainView(Host, DB, uI);
			DebugLog($"MainView created, Form is {(Form != null ? "NOT NULL" : "NULL")}");
			DebugLog($"Form.View is {(Form.View != null ? "NOT NULL" : "NULL")}");

			DebugLog("About to check Form.PkList");
			if (Form.PkList != null)
			{
				int colCount = Form.PkList.ColumnCount;
				DebugLog($"Form.PkList is NOT NULL, columns = {colCount}");
			}
			else
			{
				DebugLog("Form.PkList is NULL!");
			}

			DebugLog("About to create MiniHudView");
			MiniHud = new MiniHudView();
			MiniHud.View.Visible = uI.UseMiniHud;
			DebugLog($"MiniHudView created, MiniHud is {(MiniHud != null ? "NOT NULL" : "NULL")}");

			Host.Actions.AddChatText("=== PkRadar Build 2025-11-08-00:00 LOADED ===", 5);
			DebugLog("Build 2025-11-08-00:00 message sent to chat");
			DebugLog("Registering core event handlers");
			Core.WorldFilter.CreateObject += WorldFilter_CreateObject;
			Core.WorldFilter.MoveObject += WorldFilter_MoveObject;
			Core.WorldFilter.ReleaseObject += WorldFilter_ReleaseObject;
			Core.ItemDestroyed += Core_ItemDestroyed;
			Core.ItemSelected += Core_ItemSelected;
			Core.ContainerOpened += Core_ContainerOpened;
			Core.CommandLineText += Core_CommandLineText;
			Core.ChatBoxMessage += Core_ChatBoxMessage;

			DebugLog("Creating SoundPlayers");
			EnemySound = new SoundPlayer(Resources.EnemySpotted);
				DefinedSound = new SoundPlayer(Resources.Whoomp);
				TugakSound = new SoundPlayer(Resources.RunAwayLittleGirl);
				TargetLockedSound = new SoundPlayer(Resources.TargetLocked);
				WarDetectSound = new SoundPlayer(Resources.PewPew);
				AchievementSound = new SoundPlayer(Resources.Trolled);

			DebugLog("SoundPlayers created");
			DebugLog($"[pkRadar] Sounds loaded: Tugak={TugakSound != null}, TargetLock={TargetLockedSound != null}, WarDetect={WarDetectSound != null}");

			DebugLog("Initializing LocationManager");
			LocationManager.Initialize();
			DebugLog("LocationManager initialized");

			DebugLog("Creating timers");
			Refresher = new Timer();
			Refresher.Interval = 1000;
			Refresher.Tick += Refresher_Tick;
			Refresher.Start();
			VitalsTimer = new Timer();
			VitalsTimer.Interval = 500;
			VitalsTimer.Tick += VitalsTimer_Tick;
			VitalsTimer.Start();
			RelogTimer.Interval = 1000;
			RelogTimer.Tick += RelogTimer_Tick;
			DebugLog("Timers created");

			DebugLog("Populating ObjClass dropdown");
			DebugLog($"Form.ObjClass is {(Form.ObjClass != null ? "NOT NULL" : "NULL")}");
			Form.ObjClass.AddItem("Any", (object)(-1));
			ObjectClass[] array = (ObjectClass[])Enum.GetValues(typeof(ObjectClass));
			Array.Sort(array, (ObjectClass x, ObjectClass y) => ((object)(*(ObjectClass*)(&x))/*cast due to .constrained prefix*/).ToString().CompareTo(((object)(*(ObjectClass*)(&y))/*cast due to .constrained prefix*/).ToString()));
			ObjectClass[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				ObjectClass val = array2[num];
				Form.ObjClass.AddItem(((object)(*(ObjectClass*)(&val))/*cast due to .constrained prefix*/).ToString(), (object)((Enum)(*(ObjectClass*)(&val))/*cast due to .constrained prefix*/).GetTypeCode());
			}
			DebugLog("ObjClass populated");

			DebugLog("Registering event handlers");
			DebugLog("Registering list click handlers");
			Form.DefinedList.Click += TrackerList_Click;
			Form.MonsterList.Click += TrackerList_Click;
			Form.CorpseList.Click += TrackerList_Click;
			Form.MeleeList.Click += MeleeList_Click;
			Form.PortalList.Click += TrackerList_Click;
			Form.NPCList.Click += TrackerList_Click;
			DebugLog("Registering player list handlers");
			DebugLog($"Form.PkList is {(Form.PkList != null ? "NOT NULL" : "NULL")}");
			Form.PkList.Click += PkList_Click;
			DebugLog("Form.PkList.Click handler registered");
			Form.FriendList.Click += GuildList_Click;
			DebugLog($"Form.TestList0 is {(Form.TestList0 != null ? "NOT NULL" : "NULL")}");
			Form.TestList0.Click += PkList_Click;
			DebugLog("Form.TestList0.Click handler registered");
			Form.TestList1.Click += GuildList_Click;
			Form.DeathTimersList.Click += DeathTimersList_Click;
			Form.OverrideTrustedList.Click += OverrideTrustedList_Click;
			((HudControl)Form.OverrideLogBtn).Hit += OverrideLogBtn_Hit;
			DebugLog("Registering button handlers");
			((HudControl)Form.AddSelected).Hit += AddSelected_Hit;
			((HudControl)Form.AddCustom).Hit += AddCustom_Hit;
			((HudControl)Form.Reload).Hit += Reload_Hit;
			((HudControl)Form.Rescan).Hit += Rescan_Hit;
			Form.SettingList.Click += SettingList_Click;
			DebugLog("Registering checkbox handlers");
			Form.Pointer.Change += Pointer_Change;
			Form.Mark.Change += Mark_Change;
			Form.Beeper.Change += Beeper_Change;
			Form.PkAlert.Change += PkAlert_Change;
			Form.DebuffIcons.Change += DebuffIcons_Change;
			Form.TargetHUD.Change += TargetHUD_Change;
			Form.WarDetect.Change += WarDetect_Change;
			Form.DebuffLogging.Change += DebuffLogging_Change;
			Form.TugakDetect.Change += TugakDetect_Change;
			Form.PkTagNotify.Change += PkTagNotify_Change;
			// Safely register sound checkbox event handlers (may not exist in older compiled views)
			try
			{
				if (Form.TugakSoundEnabled != null)
					Form.TugakSoundEnabled.Change += TugakSoundEnabled_Change;
			}
			catch { }

			try
			{
				if (Form.TargetLockedSoundEnabled != null)
					Form.TargetLockedSoundEnabled.Change += TargetLockedSoundEnabled_Change;
				Form.WarDetectSoundEnabled.Change += WarDetectSoundEnabled_Change;
			}
			catch { }

			try
			{
				if (Form.YieldSpellIDTextBox != null)
					Form.YieldSpellIDTextBox.Change += YieldSpellIDTextBox_Change;

			}
			catch { }
			DebugLog($"[pkRadar] Sound checkboxes found: Tugak={Form.TugakSoundEnabled != null}, TargetLock={Form.TargetLockedSoundEnabled != null}");
			DebugLog($"[pkRadar] Sound flags: TugakSoundEnabled={TugakSoundEnabled}, TargetLockedSoundEnabled={TargetLockedSoundEnabled}");
			((HudControl)MiniHud.Btn1).Hit += MiniHudBtn1_Hit;
			((HudControl)MiniHud.Btn2).Hit += MiniHudBtn2_Hit;
			((HudControl)MiniHud.Btn3).Hit += MiniHudBtn3_Hit;
			((HudControl)MiniHud.Btn4).Hit += MiniHudBtn4_Hit;
			((HudControl)MiniHud.Btn5).Hit += MiniHudBtn5_Hit;
			((HudControl)MiniHud.Btn6).Hit += MiniHudBtn6_Hit;
			((HudControl)MiniHud.Btn7).Hit += MiniHudBtn7_Hit;
			((HudControl)MiniHud.Btn8).Hit += MiniHudBtn8_Hit;
			((HudControl)MiniHud.Btn9).Hit += MiniHudBtn9_Hit;
			((HudControl)MiniHud.Btn10).Hit += MiniHudBtn10_Hit;
			((HudControl)MiniHud.Btn11).Hit += MiniHudBtn11_Hit;
			((HudControl)MiniHud.Btn12).Hit += MiniHudBtn12_Hit;
			((HudControl)MiniHud.Btn13).Hit += MiniHudBtn13_Hit;
			((HudControl)MiniHud.Btn14).Hit += MiniHudBtn14_Hit;
			((HudControl)MiniHud.Btn15).Hit += MiniHudBtn15_Hit;
			((HudControl)MiniHud.Btn16).Hit += MiniHudBtn16_Hit;
			((HudControl)MiniHud.Btn17).Hit += MiniHudBtn17_Hit;
			((HudControl)MiniHud.Btn18).Hit += MiniHudBtn18_Hit;
			((HudControl)MiniHud.Btn19).Hit += MiniHudBtn19_Hit;
			((HudControl)MiniHud.Btn20).Hit += MiniHudBtn20_Hit;
			((HudControl)MiniHud.Btn21).Hit += MiniHudBtn21_Hit;
			((HudControl)MiniHud.Btn22).Hit += MiniHudBtn22_Hit;
			((HudControl)MiniHud.Btn23).Hit += MiniHudBtn23_Hit;
			((HudControl)MiniHud.Btn24).Hit += MiniHudBtn24_Hit;
			((HudControl)MiniHud.Btn25).Hit += MiniHudBtn25_Hit;
			((HudControl)MiniHud.Btn26).Hit += MiniHudBtn26_Hit;
			((HudControl)MiniHud.Btn27).Hit += MiniHudBtn27_Hit;
			DebugLog("Registering relog handlers");
			Form.RelogEnableCb.Change += RelogCb_Change;
			Form.RelogVitaeCb.Change += RelogVitaeCb_Change;
			Form.RelogRemoteLogCb.Change += RelogRemoteLogCb_Change;
			Form.RelogLowCompCb.Change += RelogLowCompCb_Change;
			Form.RelogDeathCb.Change += RelogDeathCb_Change;
			Form.RelogDeathAnnounceCb.Change += RelogDeathAnnounceCb_Change;

			// CheatCentral Achievement checkboxes
			if (Form.Option1 != null) Form.Option1.Change += (s, e) => TriggerAchievement(1, "Master of Invisibility", "Successfully convinced yourself you're invisible. Everyone can still see you.");
			if (Form.Option2 != null) Form.Option2.Change += (s, e) => TriggerAchievement(2, "The Legendary Picker", "You've unlocked the ability to pick up items that don't exist. Congratulations!");
			if (Form.Option3 != null) Form.Option3.Change += (s, e) => TriggerAchievement(3, "Frequent Flyer", "Teleported directly to the ban list. ETA: 30 seconds.");
			if (Form.Option4 != null) Form.Option4.Change += (s, e) => TriggerAchievement(4, "The Augmentor", "You now have all elemental augs! (In your dreams)");
			if (Form.Option5 != null) Form.Option5.Change += (s, e) => TriggerAchievement(5, "Speed Demon", "Casting spells at the speed of... exactly the same speed as before.");
			if (Form.Option6 != null) Form.Option6.Change += (s, e) => TriggerAchievement(6, "Smooth Criminal", "Your animations are now perfectly broken in a legal way.");
			if (Form.Option7 != null) Form.Option7.Change += (s, e) => TriggerAchievement(7, "Neo's Apprentice", "You can now dodge wars! (Spoiler: No you can't)");
			if (Form.Option8 != null) Form.Option8.Change += (s, e) => TriggerAchievement(8, "Master Tinker", "Your tinkering success rate is now... still determined by RNG.");
			if (Form.Option9 != null) Form.Option9.Change += (s, e) => TriggerAchievement(9, "Long Distance Relationship", "You can now cast spells from anywhere! (Within normal range)");
			if (Form.Option10 != null) Form.Option10.Change += (s, e) => TriggerAchievement(10, "Made of Steel", "+10 Damage Resist applied! (Placebo effect: 100%)");
			if (Form.Option11 != null) Form.Option11.Change += (s, e) => TriggerAchievement(11, "Glass Cannon", "+10 Damage Rating! The numbers in your head are very impressive.");
			if (Form.Option12 != null) Form.Option12.Change += (s, e) => TriggerAchievement(12, "Script Kiddie", "Successfully crashed nothing. Your hacking career is off to a great start!");
			if (Form.Option13 != null) Form.Option13.Change += (s, e) => TriggerAchievement(13, "Speed Hacker", "Running at normal speed... MENACINGLY!");
			if (Form.Option14 != null) Form.Option14.Change += (s, e) => TriggerAchievement(14, "Literally Unkillable", "God mode enabled! (God is currently unavailable)");
			if (Form.Option15 != null) Form.Option15.Change += (s, e) => TriggerAchievement(15, "Sonic The Hedgehog", "+900 Run Skill! You're still running at 250 like everyone else.");
			if (Form.Option16 != null) Form.Option16.Change += (s, e) => TriggerAchievement(16, "Free Magic", "Spell components are now optional! (Server disagrees)");
			if (Form.Option17 != null) Form.Option17.Change += (s, e) => TriggerAchievement(17, "The Hydration Station", "You're now thirsting players! (They're still killing you)");
			if (Form.Option18 != null) Form.Option18.Change += (s, e) => TriggerAchievement(18, "The Duplicator", "Item duplication successful! Check your inventory for... nothing.");
			if (Form.Option19 != null) Form.Option19.Change += (s, e) => TriggerAchievement(19, "Identity Crisis", "Unlimited accounts enabled! WB Legal is calling...");
			if (Form.Option20 != null) Form.Option20.Change += (s, e) => TriggerAchievement(20, "Ghost Protocol", "You are now immune to detection! (Spoiler: You're not)");
			if (Form.Option21 != null) Form.Option21.Change += (s, e) => TriggerAchievement(21, "The XP Fairy", "Congratulations! You've granted yourself 0 XP. Admin privileges not found.");
			Form.RelogTier3RareCb.Change += RelogTier3RareCb_Change;
			Form.RelogFixBusy.Change += RelogFixBusy_Change;
			Form.RelogMove.Change += RelogMove_Change;
			Form.RelogSpin.Change += RelogSpin_Change;
			Form.RelogMeleeToSpeed.Change += RelogDualWield_Change;
			Form.RelogRangeValue.Change += RelogRangeValue_Change;
			Form.RelogIntervalValue.Change += RelogIntervalValue_Change;
			Form.View.Moved += View_Moved;
			Form.View.Resize += View_Resize;
			DebugLog("Event handlers registered");

			DebugLog("Registering View events");
			UpdateOverrideTrustedListUI();
			RelogTimer.Stop();
			UpdateWindowTitle("Asheron's Call");
			RelogTicks = 0;
			ChatInterface.InvokeChatParser("/powersaver 5");

			DebugLog("Setting View.Visible = true");
			DebugLog($"View.Visible = {Form.View.Visible}");
			DebugLog("PluginInitComplete finished successfully");
		}
		catch (Exception ex)
		{
			DebugLog($"PluginInitComplete Exception: {ex.Message}");
			DebugLog($"StackTrace: {ex.StackTrace}");
			Host.Actions.AddChatText("Radar Exception14: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void Core_ContainerOpened(object sender, ContainerOpenedEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int itemGuid = e.ItemGuid;
			HudList.HudListRowAccessor val = null;
			if (itemGuid == 0)
			{
				return;
			}
			for (int i = 0; i < Form.CorpseList.RowCount; i++)
			{
				val = Form.CorpseList[i];
				HudStaticText val2 = (HudStaticText)val[5];
				if (Convert.ToInt32(val2.Text) == itemGuid)
				{
					((HudStaticText)val[1]).TextColor = Color.Red;
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception15:" + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void Beeper_Change(object sender, EventArgs e)
	{
		try
		{
			UseAlerts = Form.Beeper.Checked;
			if (UseAlerts)
			{
				if (Form.DefinedList.RowCount > 0 && !Beeper.Enabled)
				{
					Beeper.Start();
				}
			}
			else if (Beeper.Enabled)
			{
				Beeper.Stop();
			}
			SaveUI();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception16: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void View_Resize(object sender, EventArgs e)
	{
		SaveUI();
	}

	private void View_Moved(object sender, EventArgs e)
	{
		SaveUI();
	}

	private void SaveUI()
	{
		try
		{
			ResetAfkTimer();
			UI obj = new UI
			{
				ServerName = Core.CharacterFilter.Server,
				PlayerName = Core.CharacterFilter.Name,
				Height = ((ViewProperties)Form.View).Height,
				Width = ((ViewProperties)Form.View).Width,
				X = Form.View.Location.X,
				Y = Form.View.Location.Y,
				UsePointer = UsePointer,
				UseMarkers = UseMarkers,
				UseAlerts = UseAlerts,
				UsePkAlerts = UsePkAlerts,
				UseDebuffIcons = UseDebuffIcons,
				UseTargetHUD = UseTargetHUD,
				AutoLockEnabled = AutoLockEnabled,
				WarDetectEnabled = WarDetectEnabled,
				DebuffLoggingEnabled = DebuffLoggingEnabled,
				TugakDetectEnabled = TugakDetectEnabled,
				TugakSoundEnabled = TugakSoundEnabled,
				TargetLockedSoundEnabled = TargetLockedSoundEnabled,
				WarDetectSoundEnabled = WarDetectSoundEnabled,
				PkTagNotifyEnabled = PkTagNotifyEnabled,
				UseMiniHud = MiniHud.View.Visible,
				LogOnVitae = LogOnVitae,
				LogOnLowComps = LogOnLowComps,
				LogOnRemotePw = LogOnRemotePw,
				LogOnDeath = LogOnDeath,
				AnnounceDeath = AnnounceDeath,
				LogOnTier3Rare = LogOnTier3Rare,
				PeriodicFixBusy = PeriodicFixBusy,
				PeriodicMove = PeriodicMove,
				PeriodicSpin = PeriodicSpin,
				MeleeToSpeed = MeleeToSpeed,
				RelogRange = RelogRange,
				RelogInterval = RelogInterval,
				YieldSpellID = YieldSpellID,
				DeathTimerMinutes = DeathTimerMinutes,
				PortalTrackEnabled = PortalTrackEnabled,
				PortalTrackToSelf = PortalTrackToSelf,
				PortalTrackToAlleg = PortalTrackToAlleg,
				PortalTrackToFellow = PortalTrackToFellow
			};
			DebugLog($"[SAVE] Saving TugakSoundEnabled={obj.TugakSoundEnabled}, TargetLockedSoundEnabled={obj.TargetLockedSoundEnabled}");
			DB.SaveUI(obj);
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception17: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void TargetHUD_Change(object sender, EventArgs e)
	{
		try
		{
			UseTargetHUD = Form.TargetHUD.Checked;
			if (!UseTargetHUD)
			{
				TargetHud.Visible = false;
			}
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void PkAlert_Change(object sender, EventArgs e)
	{
		try
		{
			UsePkAlerts = Form.PkAlert.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogCb_Change(object sender, EventArgs e)
	{
		try
		{
			Relog = Form.RelogEnableCb.Checked;
			gLoginPortalSpace = Relog;
			DebugPrintString("Relog: " + Relog, 128, 1, 5);
			if (Relog)
			{
				DrawFloatingString(FloatingText.RELOGGING_ON);
			}
			else if (PlayerTextCurrent == FloatingText.RELOGGING_ON)
			{
				RemoveFloatingString();
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogVitaeCb_Change(object sender, EventArgs e)
	{
		try
		{
			LogOnVitae = Form.RelogVitaeCb.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogLowCompCb_Change(object sender, EventArgs e)
	{
		try
		{
			LogOnLowComps = Form.RelogLowCompCb.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogRemoteLogCb_Change(object sender, EventArgs e)
	{
		try
		{
			LogOnRemotePw = Form.RelogRemoteLogCb.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogDeathCb_Change(object sender, EventArgs e)
	{
		try
		{
			LogOnDeath = Form.RelogDeathCb.Checked;
			SaveUI();
			DebugPrintString("LogOnDeath: " + LogOnDeath, 128, 0, 5);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogDeathAnnounceCb_Change(object sender, EventArgs e)
	{
		try
		{
			AnnounceDeath = Form.RelogDeathAnnounceCb.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogTier3RareCb_Change(object sender, EventArgs e)
	{
		try
		{
			LogOnTier3Rare = Form.RelogTier3RareCb.Checked;

			// When enabling the checkbox, populate SeenTier3Rares with existing inventory rares
			// to avoid logging out for armor/jewelry already equipped
			if (LogOnTier3Rare)
			{
				PopulateSeenTier3Rares();
			}

			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void PopulateSeenTier3Rares()
	{
		try
		{
			SeenTier3Rares.Clear();
			int count = 0;
			foreach (WorldObject item in Core.WorldFilter.GetInventory())
			{
				if (Tier3PlusRares.Contains(item.Type))
				{
					SeenTier3Rares.Add(item.Id);
					count++;
				}
			}
			if (count > 0)
			{
				Host.Actions.AddChatText("MegaRadar: Ignoring " + count + " existing tier 3+ rare(s) in inventory", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception in PopulateSeenTier3Rares: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void RelogFixBusy_Change(object sender, EventArgs e)
	{
		try
		{
			PeriodicFixBusy = Form.RelogFixBusy.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogMove_Change(object sender, EventArgs e)
	{
		try
		{
			PeriodicMove = Form.RelogMove.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogSpin_Change(object sender, EventArgs e)
	{
		try
		{
			PeriodicSpin = Form.RelogSpin.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogDualWield_Change(object sender, EventArgs e)
	{
		try
		{
			MeleeToSpeed = Form.RelogMeleeToSpeed.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RelogRangeValue_Change(object sender, EventArgs e)
	{
		try
		{
			RelogRange = Form.RelogRangeValue.Text;
			char[] separator = new char[1] { '-' };
			string[] array = RelogRange.Split(separator);
			Random random = new Random();
			try
			{
				pkLogRange = GetRandomValue(int.Parse(array[0]), int.Parse(array[1]));
				DebugPrintString("Lower: " + array[0] + " - Upper: " + array[1], 128, 1, 5);
			}
			catch (Exception ex)
			{
				DebugPrintString("RelogRangeValue_Change Exception1: " + ex.Message, 128, 0, 5);
				pkLogRange = int.Parse(array[0]);
				DebugPrintString("Lower: " + array[0], 128, 1, 5);
			}
			if (pkLogRange < 90)
			{
				DebugPrintString("Logging Range is currently " + pkLogRange + ". This is low and could result you your death! Recommended minimum value of 110", 128, 1, 5);
			}
			DebugPrintString("pkLogRange: " + pkLogRange, 128, 1, 5);
			SaveUI();
			DebugPrintString("RelogRange Saved: " + RelogRange, 128, 1, 5);
		}
		catch (Exception ex2)
		{
			DebugPrintString("RelogRangeValue_Change Exception2: " + ex2.Message, 128, 0, 5);
		}
	}

	private void RelogIntervalValue_Change(object sender, EventArgs e)
	{
		try
		{
			RelogInterval = Form.RelogIntervalValue.Text;
			char[] separator = new char[1] { '-' };
			string[] array = RelogInterval.Split(separator);
			int num = 60;
			Random random = new Random();
			try
			{
				num = GetRandomValue(int.Parse(array[0]) * 60, int.Parse(array[1]) * 60);
				DebugPrintString("Lower: " + array[0] + " - Upper: " + array[1], 128, 1, 5);
			}
			catch (Exception ex)
			{
				DebugPrintString("RelogIntervalValue_Change Exception1: " + ex.Message, 128, 0, 5);
				num = int.Parse(array[0]) * 60;
				DebugPrintString("Lower: " + array[0], 128, 1, 5);
			}
			DebugPrintString("logTime: " + num, 128, 1, 5);
			SaveUI();
			RelogTimeSec = num;
			DebugPrintString("RelogInterval Saved: " + RelogInterval, 128, 1, 5);
		}
		catch (Exception ex2)
		{
			DebugPrintString("RelogIntervalValue_Change Exception2: " + ex2.Message, 128, 0, 5);
		}
	}

	private void SetRandomRelogInterval()
	{
		try
		{
			char[] separator = new char[1] { '-' };
			string[] array = RelogInterval.Split(separator);
			int num = 60;
			Random random = new Random();
			try
			{
				num = (RelogTimeSec = GetRandomValue(int.Parse(array[0]) * 60, int.Parse(array[1]) * 60));
				DebugPrintString("Lower: " + array[0] + " - Upper: " + array[1], 128, 1, 5);
			}
			catch (Exception ex)
			{
				DebugPrintString("SetRandomRelogInterval Exception1: " + ex.Message, 128, 0, 5);
				num = (RelogTimeSec = int.Parse(array[0]) * 60);
				DebugPrintString("Lower: " + array[0], 128, 1, 5);
			}
			RelogTimeSec = num;
			DebugPrintString("RelogTimeSec: " + num, 128, 1, 5);
		}
		catch (Exception ex2)
		{
			DebugPrintString("SetRandomRelogInterval Exception2: " + ex2.Message, 128, 0, 5);
		}
	}

	private void SetRandomRelogRange()
	{
		try
		{
			char[] separator = new char[1] { '-' };
			string[] array = RelogRange.Split(separator);
			Random random = new Random();
			try
			{
				pkLogRange = GetRandomValue(int.Parse(array[0]), int.Parse(array[1]));
				DebugPrintString("Lower: " + array[0] + " - Upper: " + array[1], 128, 1, 5);
			}
			catch (Exception ex)
			{
				DebugPrintString("SetRandomRelogRange Exception1: " + ex.Message, 128, 0, 5);
				pkLogRange = int.Parse(array[0]);
				DebugPrintString("Lower: " + array[0], 128, 1, 5);
			}
			if (pkLogRange < 90)
			{
				DebugPrintString("Logging Range is currently " + pkLogRange + ". This is low and could result you your death! Recommended minimum value of 110", 128, 1, 5);
			}
			DebugPrintString("pkLogRange: " + pkLogRange, 128, 1, 5);
		}
		catch (Exception ex2)
		{
			DebugPrintString("SetRandomRelogRange Exception2: " + ex2.Message, 128, 0, 5);
		}
	}

	private int GetRandomValue(int min, int max)
	{
		Random random = new Random();
		return random.Next(min, max);
	}

	private void DebuffIcons_Change(object sender, EventArgs e)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		try
		{
			UseDebuffIcons = Form.DebuffIcons.Checked;
			if (UseDebuffIcons)
			{
				HudList.HudListRowAccessor val = null;
				for (int i = 0; i < Form.PkList.RowCount; i++)
				{
					val = Form.PkList[i];
					HudStaticText val2 = (HudStaticText)val[18];
					int num = Convert.ToInt32(val2.Text);
					if (Core.Actions.IsValidObject(num) && DebuffTracker.ContainsKey(num))
					{
						DrawFloatingIcons(DebuffTracker[num]);
					}
				}
			}
			else
			{
				HudList.HudListRowAccessor val3 = null;
				for (int j = 0; j < Form.PkList.RowCount; j++)
				{
					val3 = Form.PkList[j];
					HudStaticText val4 = (HudStaticText)val3[18];
					int num2 = Convert.ToInt32(val4.Text);
					if (Core.Actions.IsValidObject(num2) && DebuffTracker.ContainsKey(num2))
					{
						DeleteAllFloatingIcons();
					}
				}
			}
			SaveUI();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("DebuffIcons_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}


	private void WarDetect_Change(object sender, EventArgs e)
	{
		try
		{
			WarDetectEnabled = Form.WarDetect.Checked;
			SaveUI();

			if (WarDetectEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] War Detection enabled", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] War Detection disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("WarDetect_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void DebuffLogging_Change(object sender, EventArgs e)
	{
		try
		{
			DebuffLoggingEnabled = Form.DebuffLogging.Checked;
			SaveUI();

			if (DebuffLoggingEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] Debuff Logging enabled - Logging to C:\\Games\\pkRadar_debuffs.txt", 5);
				CleanupOldDebuffLogs(); // Clean up entries older than 1 day
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] Debuff Logging disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("DebuffLogging_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void TugakDetect_Change(object sender, EventArgs e)
	{
		try
		{
			TugakDetectEnabled = Form.TugakDetect.Checked;
			SaveUI();

			if (TugakDetectEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] Tugak Detection enabled - Watching for Tugak Blast spells", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] Tugak Detection disabled", 5);
				// Remove visual if exists
				RemoveTugakVisual();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("TugakDetect_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void TugakSoundEnabled_Change(object sender, EventArgs e)
	{
		try
		{
			TugakSoundEnabled = Form.TugakSoundEnabled.Checked;
			DebugLog($"[CHANGE] TugakSoundEnabled changed to {TugakSoundEnabled}, calling SaveUI()");
			SaveUI();

			if (TugakSoundEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] Tugak alert sound enabled", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] Tugak alert sound disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("TugakSoundEnabled_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void TargetLockedSoundEnabled_Change(object sender, EventArgs e)
	{
		try
		{
			TargetLockedSoundEnabled = Form.TargetLockedSoundEnabled.Checked;
			DebugLog($"[CHANGE] TargetLockedSoundEnabled changed to {TargetLockedSoundEnabled}, calling SaveUI()");
			SaveUI();

			if (TargetLockedSoundEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] Target locked sound enabled", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] Target locked sound disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("TargetLockedSoundEnabled_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}
	private void WarDetectSoundEnabled_Change(object sender, EventArgs e)
	{
		try
		{
			WarDetectSoundEnabled = Form.WarDetectSoundEnabled.Checked;
			DebugLog($"[CHANGE] WarDetectSoundEnabled changed to {WarDetectSoundEnabled}, calling SaveUI()");
			SaveUI();

			if (WarDetectSoundEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] War detect sound enabled", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] War detect sound disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("WarDetectSoundEnabled_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}


	private void PkTagNotify_Change(object sender, EventArgs e)
	{
		try
		{
			PkTagNotifyEnabled = Form.PkTagNotify.Checked;
			DebugLog($"[CHANGE] PkTagNotifyEnabled changed to {PkTagNotifyEnabled}, calling SaveUI()");
			SaveUI();

			if (PkTagNotifyEnabled)
			{
				Host.Actions.AddChatText("[pkRadar] PK Tag notifications enabled", 5);
			}
			else
			{
				Host.Actions.AddChatText("[pkRadar] PK Tag notifications disabled", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("PkTagNotify_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}
	private void YieldSpellIDTextBox_Change(object sender, EventArgs e)
	{
		try
		{
			if (int.TryParse(Form.YieldSpellIDTextBox.Text, out int spellId))
			{
				YieldSpellID = spellId;
				SaveUI();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("YieldSpellIDTextBox_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void DeathTimerTextBox_Change(object sender, EventArgs e)
	{
		try
		{
			if (int.TryParse(Form.DeathTimerTextBox.Text, out int minutes))
			{
				if (minutes > 0)
				{
					DeathTimerMinutes = minutes;
					SaveUI();
					Host.Actions.AddChatText($"[pkRadar] Death timer set to {minutes} minutes", 5);
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("DeathTimerTextBox_Change Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void PortalTrackEnabled_Change(object sender, EventArgs e)
	{
		try
		{
			PortalTrackEnabled = Form.PortalTrackEnabled.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void PortalTrackToSelf_Change(object sender, EventArgs e)
	{
		try
		{
			PortalTrackToSelf = Form.PortalTrackToSelf.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void PortalTrackToAlleg_Change(object sender, EventArgs e)
	{
		try
		{
			PortalTrackToAlleg = Form.PortalTrackToAlleg.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void PortalTrackToFellow_Change(object sender, EventArgs e)
	{
		try
		{
			PortalTrackToFellow = Form.PortalTrackToFellow.Checked;
			SaveUI();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void RemoveTugakVisual()
	{
		try
		{
			if (TugakText != null)
			{
				((DisposableByRefObject)TugakText).Dispose();
				TugakText = null;
			}

			if (TugakShapeMarker != null)
			{
				((DisposableByRefObject)TugakShapeMarker).Dispose();
				TugakShapeMarker = null;
			}

			if (TugakRemoveTimer != null)
			{
				TugakRemoveTimer.Dispose();
				TugakRemoveTimer = null;
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void DisplayTugakVisual(WorldObject caster, string spellWords)
	{
		try
		{
			if (!TugakDetectEnabled) return;

			// Remove any existing visual
			RemoveTugakVisual();

			// Get spell name from WarSpellDetector
			string spellName = WarSpellDetector.GetSpellNameFromWords(spellWords);
			if (string.IsNullOrEmpty(spellName))
			{
				spellName = spellWords; // Fallback to raw spell words
			}

			// Display alert message
			Host.Actions.AddChatText($"[TUGAK DETECTED!] {caster.Name} cast {spellName}!", 5);
			DebugLog($"[TUGAK] Tugak detected! TugakSoundEnabled={TugakSoundEnabled}");

			// Play Tugak alert sound
			if (TugakSoundEnabled)
			{
				DebugLog("[TUGAK] About to call PlayTugakSound()");
				PlayTugakSound();
			}
			else
			{
				DebugLog("[TUGAK] TugakSoundEnabled is FALSE, not playing sound");
			}

			// Create D3D warning text above caster (bright red, fully opaque)
			TugakText = Core.D3DService.MarkObjectWith3DText(caster.Id, $"{caster.Name} is casting Tugak, move away!", "Times New Roman", Color.Red.ToArgb());
			TugakText.Scale(0.35f);  // Large text for visibility
			TugakText.Anchor(caster.Id, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(caster.Id) + 0.3f);
			TugakText.ScaleZ = 0.35f;
			TugakText.PBounce = 1f;
			TugakText.Autoscale = true;
			TugakText.HBounce = 0f;
			TugakText.OrientToCamera(true);
			TugakText.Visible = true;

			// Create ring shape marker around caster - semi-transparent red (rgba(255, 0, 0, 0.54))
			TugakShapeMarker = Core.D3DService.MarkObjectWithShape(caster.Id, D3DShape.Ring, Color.FromArgb(138, 255, 0, 0).ToArgb());
			TugakShapeMarker.Scale(4f);  // Scale up the ring to be large and visible around player
			TugakShapeMarker.Anchor(caster.Id, 0f, 0f, 0f, 0.5f);  // Position ring at ground level

			// Set timer to remove visual after 6 seconds (longer persistence)
			TugakRemoveTimer = new System.Threading.Timer(
				(state) =>
				{
					try
					{
						RemoveTugakVisual();
					}
					catch { }
				},
				null,
				6000,  // 6 seconds
				System.Threading.Timeout.Infinite
			);
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText($"DisplayTugakVisual Exception: {ex.Message}", 5);
			DB.RecordException(ex);
		}
	}

	private void CastSpellOnSelected(int spellId)
	{
		try
		{
			int targetId = 0;

			// First priority: Use LastSelected if valid (clicked from UI)
			if (LastSelected > 0 && Core.Actions.IsValidObject(LastSelected))
			{
				targetId = LastSelected;
				DebugLog($"CastSpellOnSelected: Using LastSelected={targetId}");
			}
			// Second priority: Use current in-game target
			else if (Core.Actions.CurrentSelection > 0 && Core.Actions.IsValidObject(Core.Actions.CurrentSelection))
			{
				targetId = Core.Actions.CurrentSelection;
				DebugLog($"CastSpellOnSelected: Using CurrentSelection={targetId}");
			}

			// Cast spell on target if we have one
			if (targetId > 0)
			{
				Host.Actions.CastSpell(spellId, targetId);
				DebugLog($"Cast spell {spellId} on target {targetId}");
			}
			else
			{
				Host.Actions.AddChatText("[MiniHud] No valid target selected.", 5);
				DebugLog("CastSpellOnSelected: No valid target found");
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("CastSpellOnSelected Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void MiniHudBtn1_Hit(object sender, EventArgs e) => CastSpellOnSelected(4326);
	private void MiniHudBtn2_Hit(object sender, EventArgs e) => CastSpellOnSelected(4306);
	private void MiniHudBtn3_Hit(object sender, EventArgs e) => CastSpellOnSelected(4294);
	private void MiniHudBtn4_Hit(object sender, EventArgs e) => CastSpellOnSelected(4322);
	private void MiniHudBtn5_Hit(object sender, EventArgs e) => CastSpellOnSelected(4292);
	private void MiniHudBtn6_Hit(object sender, EventArgs e) => CastSpellOnSelected(4302);
	private void MiniHudBtn7_Hit(object sender, EventArgs e) => CastSpellOnSelected(4643);
	private void MiniHudBtn8_Hit(object sender, EventArgs e) => CastSpellOnSelected(4645);
	private void MiniHudBtn9_Hit(object sender, EventArgs e) => CastSpellOnSelected(4644);
	private void MiniHudBtn10_Hit(object sender, EventArgs e) => CastSpellOnSelected(4487);
	private void MiniHudBtn11_Hit(object sender, EventArgs e) => CastSpellOnSelected(4489);
	private void MiniHudBtn12_Hit(object sender, EventArgs e) => CastSpellOnSelected(4573);
	private void MiniHudBtn13_Hit(object sender, EventArgs e) => CastSpellOnSelected(4597);
	private void MiniHudBtn14_Hit(object sender, EventArgs e) => CastSpellOnSelected(4633);
	private void MiniHudBtn15_Hit(object sender, EventArgs e) => CastSpellOnSelected(4543);
	private void MiniHudBtn16_Hit(object sender, EventArgs e) => CastSpellOnSelected(4527);
	private void MiniHudBtn17_Hit(object sender, EventArgs e) => CastSpellOnSelected(4579);
	private void MiniHudBtn18_Hit(object sender, EventArgs e) => CastSpellOnSelected(4635);
	private void MiniHudBtn19_Hit(object sender, EventArgs e) => CastSpellOnSelected(4473);
	private void MiniHudBtn20_Hit(object sender, EventArgs e) => CastSpellOnSelected(4475);
	private void MiniHudBtn21_Hit(object sender, EventArgs e) => CastSpellOnSelected(4477);
	private void MiniHudBtn22_Hit(object sender, EventArgs e) => CastSpellOnSelected(4481);
	private void MiniHudBtn23_Hit(object sender, EventArgs e) => CastSpellOnSelected(4479);
	private void MiniHudBtn24_Hit(object sender, EventArgs e) => CastSpellOnSelected(4312);
	private void MiniHudBtn25_Hit(object sender, EventArgs e) => CastSpellOnSelected(4483);
	private void MiniHudBtn26_Hit(object sender, EventArgs e) => CastSpellOnSelected(4485);
	private void MiniHudBtn27_Hit(object sender, EventArgs e) => CastSpellOnSelected(4308);

	private void Mark_Change(object sender, EventArgs e)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		try
		{
			UseMarkers = Form.Mark.Checked;
			if (UseMarkers)
			{
				HudList.HudListRowAccessor val = null;
				for (int i = 0; i < Form.DefinedList.RowCount; i++)
				{
					val = Form.DefinedList[i];
					HudStaticText val2 = (HudStaticText)val[5];
					int num = Convert.ToInt32(val2.Text);
					if (Core.Actions.IsValidObject(num))
					{
						D3DObj val3 = Core.D3DService.MarkObjectWithShape(num, (D3DShape)1, Color.LightGreen.ToArgb());
						val3.Scale(2f);
						val3.PBounce = 1f;
						val3.Autoscale = false;
						val3.HBounce = 1f;
						val3.Visible = true;
						if (!Shapes.ContainsKey(num))
						{
							Shapes.Add(num, val3);
						}
					}
				}
			}
			else
			{
				List<int> list = new List<int>();
				foreach (int key in Shapes.Keys)
				{
					list.Add(key);
				}
				foreach (int item in list)
				{
					((DisposableByRefObject)Shapes[item]).Dispose();
					Shapes.Remove(item);
				}
			}
			SaveUI();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception18: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void Pointer_Change(object sender, EventArgs e)
	{
		try
		{
			UsePointer = Form.Pointer.Checked;
			if (!UsePointer)
			{
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
					PointArrow = null;
				}
				LastSelected = 0;
			}
			SaveUI();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception19: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void Core_CommandLineText(object sender, ChatParserInterceptEventArgs e)
	{
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Expected I4, but got Unknown
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Invalid comparison between Unknown and I4
		try
		{
			WorldObject val = Core.WorldFilter[Core.CharacterFilter.Id];
			if (e.Text.Equals("/adeath"))
			{
				DeathInfo deathInfo = new DeathInfo();
				deathInfo.ID = Core.CharacterFilter.Id;
				deathInfo.Name = Core.CharacterFilter.Name;
				deathInfo.DeathTime = DateTime.Now - TimeSpan.FromMinutes(4.75);
				DeathTimers.Add(deathInfo.ID, deathInfo);
				AddDeathTimer(deathInfo);
				deathInfo = new DeathInfo();
				deathInfo.ID = 123456;
				deathInfo.Name = "Test1";
				deathInfo.DeathTime = DateTime.Now - TimeSpan.FromMinutes(4.5);
				DeathTimers.Add(deathInfo.ID, deathInfo);
				AddDeathTimer(deathInfo);
				deathInfo = new DeathInfo();
				deathInfo.ID = 234567;
				deathInfo.Name = "aTest2";
				deathInfo.DeathTime = DateTime.Now - TimeSpan.FromMinutes(3.0);
				DeathTimers.Add(deathInfo.ID, deathInfo);
				AddDeathTimer(deathInfo);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/furiousmage"))
			{
				ANY_GUILD = true;
				gMonarchId = Core.WorldFilter[Core.CharacterFilter.Id].Values((LongValueKey)218103820);
				Host.Actions.AddChatText("Your Monarch is: " + gMonarchId, 5);
				Host.Actions.AddChatText("Authorized" + gMonarchName, 6);
				Rescan();
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/tlb"))
			{
				if (gOutside)
				{
					gOutside = false;
					Host.Actions.AddChatText("Landblock check ON", 5);
				}
				else
				{
					gOutside = true;
					Host.Actions.AddChatText("Landblock check OFF", 5);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/ds"))
			{
				string text = e.Text.Remove(0, 3);
				text.Trim();
				DrawFloatingStringOnObject(Host.Actions.CurrentSelection, text);
				Host.Actions.AddChatText("Last logged by: " + LastLoggedByPlayerName, 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/loggedby"))
			{
				Host.Actions.AddChatText("Last logged by: " + LastLoggedByPlayerName, 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/setflag"))
			{
				DB.SetLoggingInFlag();
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/clearflag"))
			{
				DB.ClearLoggingInFlag();
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/checkflag"))
			{
				bool loggingInFlag = DB.GetLoggingInFlag();
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/pksquelch") || e.Text.Contains("/squelchpk"))
			{
				string text = e.Text.Remove(0, 10);
				gSquelchAlert.Add(text.Trim().ToLower());
				foreach (string item in gSquelchAlert)
				{
					Host.Actions.AddChatText("Currently Squelched Alerts for: " + item.ToString(), 5);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/cmode"))
			{
				CombatState combatMode = Host.Actions.CombatMode;
				CombatState val2 = combatMode;
                CombatState val3 = val2;
                string text;
                switch (val3 - 1)
                {
                    case CombatState.Peace:
                        text = "Peace Mode";
                        break;

                    case CombatState.Melee:
                        text = "Melee Mode";
                        break;

                    case CombatState.Missile:
                        text = "Missile Mode";
                        break;

                    case CombatState.Magic:
                        text = "Magic Mode";
                        break;

                    default:
                        text = "Unknown";
                        break;
                }
                Host.Actions.AddChatText("CombatState = " + text, 5);
                ((EatableEventArgs)e).Eat = true;
            }
			if (e.Text.Equals("/hud on"))
			{
				Host.Actions.AddChatText("Target Hud ON = ", 5);
				TargetHud.Visible = true;
				UseTargetHUD = true;
				Form.TargetHUD.Checked = true;
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/hud off"))
			{
				Host.Actions.AddChatText("Target Hud OFF = ", 5);
				TargetHud.Visible = false;
				UseTargetHUD = false;
				Form.TargetHUD.Checked = false;
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/monarch"))
			{
				WorldObject val3 = Core.WorldFilter[Host.Actions.CurrentSelection];
				Host.Actions.RequestId(val3.Id);
				Host.Actions.AddChatText("MonarchName " + Core.WorldFilter[Core.CharacterFilter.Id].Values((StringValueKey)11), 5);
				Host.Actions.AddChatText("MonarchTitle " + Core.WorldFilter[Core.CharacterFilter.Id].Values((StringValueKey)47), 5);
				Host.Actions.AddChatText("SecondaryName " + Core.WorldFilter[Core.CharacterFilter.Id].Values((StringValueKey)184549376), 5);
				Host.Actions.AddChatText("Patron " + Core.WorldFilter[Core.CharacterFilter.Id].Values((StringValueKey)35), 5);
				Host.Actions.AddChatText("FullDescription " + Core.WorldFilter[Core.CharacterFilter.Id].Values((StringValueKey)16), 5);
				TargetHud.Visible = false;
				UseTargetHUD = false;
				Form.TargetHUD.Checked = false;
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/lb"))
			{
				Host.Actions.AddChatText("Target Landblock = 0x" + Core.WorldFilter[Host.Actions.CurrentSelection].Values((LongValueKey)218103811).ToString("X8"), 5);
				Host.Actions.AddChatText("My Landblock = 0x" + Core.WorldFilter[Core.CharacterFilter.Id].Values((LongValueKey)218103811).ToString("X8"), 5);
				Host.Actions.AddChatText("Same Landblock? " + SameLandBlockAsMe(Core.WorldFilter[Host.Actions.CurrentSelection]), 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/spells"))
			{
				foreach (int key in DebuffTracker.Keys)
				{
					DebuffedObject debuffedObject = DebuffTracker[key];
					DebugPrintString(debuffedObject.GetName() + " has debuffs: " + debuffedObject.GetActiveDebuffString(), 4, 4, 5);
					uint activeDebuffs = debuffedObject.GetActiveDebuffs();
					if ((activeDebuffs & 2) == 2)
					{
						DebugPrintString("AcidVuln has " + debuffedObject.DebuffTimeLeft(50) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 4) == 4)
					{
						DebugPrintString("BladeVuln has " + debuffedObject.DebuffTimeLeft(48) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 8) == 8)
					{
						DebugPrintString("Imp/BludgVuln has " + debuffedObject.DebuffTimeLeft(56) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x10) == 16)
					{
						DebugPrintString("ColdVuln has " + debuffedObject.DebuffTimeLeft(52) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x20) == 32)
					{
						DebugPrintString("FireVuln has " + debuffedObject.DebuffTimeLeft(44) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x40) == 64)
					{
						DebugPrintString("LightningVuln has " + debuffedObject.DebuffTimeLeft(54) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x80) == 128)
					{
						DebugPrintString("PierceVuln has " + debuffedObject.DebuffTimeLeft(46) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x100) == 256)
					{
						DebugPrintString("VULNERABILITY has " + debuffedObject.DebuffTimeLeft(23) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x200) == 512)
					{
						DebugPrintString("COORDINATION has " + debuffedObject.DebuffTimeLeft(9) + "sec left", 4, 4, 5);
					}
					if ((activeDebuffs & 0x400) == 1024)
					{
						DebugPrintString("QUICKNESS has " + debuffedObject.DebuffTimeLeft(13) + "sec left", 4, 4, 5);
					}
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/coords"))
			{
				CoordsObject myCoords = val.Coordinates();
				string coordsWithLocation = LocationManager.FormatCoordinatesWithLocation(myCoords.NorthSouth, myCoords.EastWest);
				Host.Actions.InvokeChatParser("/a My coords: " + coordsWithLocation);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/stop"))
			{
				gLoginComplete = true;
				Host.Actions.AddChatText("Staying logged in", 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/addpk") || e.Text.Contains("/pkadd"))
			{
				string text = e.Text.Remove(0, 6);
				Host.Actions.AddChatText("Enemy Added: " + text.ToString(), 5);
				AddEnemyToList(text);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/removepk") || e.Text.Contains("/pkremove"))
			{
				string text = e.Text.Remove(0, 9);
				Host.Actions.AddChatText("Removing ID: " + text.Trim(), 5);
				int id = int.Parse(text);
				RemoveEnemyFromList(id);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pklist", StringComparison.OrdinalIgnoreCase))
			{
				Host.Actions.AddChatText("Current Pk List (ID. Name)", 5);
				Entry[] array = gPks;
				foreach (Entry entry in array)
				{
					Host.Actions.AddChatText(entry.ID + ". " + entry.Name, 5);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/clearpks", StringComparison.OrdinalIgnoreCase))
			{
				Entry[] array2 = gPks;
				foreach (Entry entry2 in array2)
				{
					RemoveFriendFromList(entry2.ID);
					Host.Actions.AddChatText("Removing " + entry2.ID + ". " + entry2.Name, 5);
				}
			}
			if (e.Text.Contains("/friendremove") || e.Text.Contains("/removefriend"))
			{
				string text = e.Text.Remove(0, 13);
				Host.Actions.AddChatText("Removing Friend ID: " + text.Trim(), 5);
				int id2 = int.Parse(text);
				RemoveFriendFromList(id2);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Contains("/friendadd") || e.Text.Contains("/addfriend"))
			{
				string text = e.Text.Remove(0, 10);
				Host.Actions.AddChatText("Friend Added: " + text.ToString(), 5);
				AddFriendToList(text);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/friendlist", StringComparison.OrdinalIgnoreCase))
			{
				Host.Actions.AddChatText("Current Friend List (ID. Name)", 5);
				gFriends = DB.GetFriends();
				Entry[] array3 = gFriends;
				foreach (Entry entry3 in array3)
				{
					Host.Actions.AddChatText(entry3.ID + ". " + entry3.Name, 5);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/clearfriends", StringComparison.OrdinalIgnoreCase))
			{
				Entry[] array4 = gFriends;
				foreach (Entry entry4 in array4)
				{
					RemoveFriendFromList(entry4.ID);
					Host.Actions.AddChatText("Removing " + entry4.ID + ". " + entry4.Name, 5);
				}
			}
			if (e.Text.Contains("/setrange"))
			{
				string text = e.Text.Remove(0, 9);
				Host.Actions.AddChatText("MegaRadar Range set to: " + text.ToString(), 5);
				((EatableEventArgs)e).Eat = true;
				pkLogRange = int.Parse(text);
				Host.Actions.AddChatText("MegaRadar Range is now: " + pkLogRange, 5);
			}
			if (e.Text.Equals("/pklog on", StringComparison.OrdinalIgnoreCase))
			{
				PkLog = true;
				Host.Actions.AddChatText("MegaRadar range logger ON", 5);
				if (PlayerTextCurrent == FloatingText.CLEAR)
				{
					DrawFloatingString(FloatingText.PKLOG_ON);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pklog off", StringComparison.OrdinalIgnoreCase))
			{
				PkLog = false;
				Host.Actions.AddChatText("MegaRadar range logger OFF", 5);
				((EatableEventArgs)e).Eat = true;
				if (PlayerTextCurrent == FloatingText.PKLOG_ON)
				{
					RemoveFloatingString();
				}
			}
			if (e.Text.Equals("/relogging on", StringComparison.OrdinalIgnoreCase))
			{
				gLoginComplete = true;
				gLoginPortalSpace = true;
				Form.RelogEnableCb.Checked = true;
				Relog = true;
				PkLog = true;
				Host.Actions.AddChatText("MegaRadar relogging logging ON", 5);
				if (PlayerTextCurrent == FloatingText.CLEAR)
				{
					DrawFloatingString(FloatingText.RELOGGING_ON);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/relogging off", StringComparison.OrdinalIgnoreCase))
			{
				gLoginPortalSpace = false;
				Form.RelogEnableCb.Checked = false;
				Relog = false;
				PkLog = false;
				Host.Actions.AddChatText("MegaRadar relogging logging OFF", 5);
				if (PlayerTextCurrent == FloatingText.RELOGGING_ON)
				{
					RemoveFloatingString();
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pkRadar Refresh", StringComparison.OrdinalIgnoreCase))
			{
				Refresh();
				Host.Actions.AddChatText("MegaRadar Refreshed", 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pkRadar Rescan", StringComparison.OrdinalIgnoreCase))
			{
				Rescan();
				Host.Actions.AddChatText("MegaRadar Rescanned", 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pkRadar Reload", StringComparison.OrdinalIgnoreCase))
			{
				ReloadSetting();
				Rescan();
				Host.Actions.AddChatText("MegaRadar Reloaded", 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pkRadar Dump", StringComparison.OrdinalIgnoreCase))
			{
				int currentSelection = CoreManager.Current.Actions.CurrentSelection;
				if (currentSelection != 0)
				{
					DB.DumpWorldObject(Core.WorldFilter[currentSelection]);
				}
				else
				{
					Host.Actions.AddChatText("Radar Error: No object selected", 5);
				}
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.Equals("/pkRadar Help", StringComparison.OrdinalIgnoreCase) || e.Text.Equals("/pkRadar Commands", StringComparison.OrdinalIgnoreCase))
			{
				Host.Actions.AddChatText("===== pkRadar Help : Commands =====", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Core Commands ===", 5);
				Host.Actions.AddChatText("/pkRadar Help or /pkRadar Commands - Display this help menu", 5);
				Host.Actions.AddChatText("/pkRadar Refresh - Refresh currently detected list items", 5);
				Host.Actions.AddChatText("/pkRadar Rescan - Rescan all world objects", 5);
				Host.Actions.AddChatText("/pkRadar Reload - Reload defined lists and rescan world objects", 5);
				Host.Actions.AddChatText("/pkRadar Dump - Dump selected object info to chat and XML file", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== PK List Management ===", 5);
				Host.Actions.AddChatText("/addpk or /pkadd <name> - Add player to PK logout list", 5);
				Host.Actions.AddChatText("/removepk or /pkremove <ID> - Remove player from PK list", 5);
				Host.Actions.AddChatText("/pklist - Display current PK list with IDs", 5);
				Host.Actions.AddChatText("/clearpks - Clear entire PK list", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Friend List Management ===", 5);
				Host.Actions.AddChatText("/addfriend or /friendadd <name> - Add player to friends list", 5);
				Host.Actions.AddChatText("/removefriend or /friendremove <ID> - Remove player from friends list", 5);
				Host.Actions.AddChatText("/friendlist - Display current friends list with IDs", 5);
				Host.Actions.AddChatText("/clearfriends - Clear entire friends list", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Logging & Detection ===", 5);
				Host.Actions.AddChatText("/pklog on|off - Toggle PK range logging", 5);
				Host.Actions.AddChatText("/relogging on|off - Toggle portal space PK logging", 5);
				Host.Actions.AddChatText("/setrange <distance> - Set PK logout detection range", 5);
				Host.Actions.AddChatText("/stop - Stay logged in (disable auto-logout)", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Override/Trust System ===", 5);
				Host.Actions.AddChatText("/override add <name> - Add trusted player for remote logout", 5);
				Host.Actions.AddChatText("/override remove <name> - Remove trusted player from list", 5);
				Host.Actions.AddChatText("/override list - Display all trusted players", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Utility Commands ===", 5);
				Host.Actions.AddChatText("/coords - Announce your current coordinates with location", 5);
				Host.Actions.AddChatText("/hud on|off - Toggle Target HUD visibility", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("=== Features (Enable in UI) ===", 5);
				Host.Actions.AddChatText("- War Spell Detection: Alerts when hostile spells are cast at you", 5);
				Host.Actions.AddChatText("- Tugak Detection: Alerts when high-level players approach", 5);
				Host.Actions.AddChatText("- PK Tag Notification: Purple countdown timers with D3D text when PK-tagged", 5);
				Host.Actions.AddChatText("- Death Timer: Customizable timer (default 5 min) with D3D text display", 5);
				Host.Actions.AddChatText("- Debuff Logging: Writes all debuffs to C:\\Games\\pkRadar_debuffs.txt", 5);
				Host.Actions.AddChatText("- Mini Hud: 27 spell-casting buttons with debuff icons", 5);
				Host.Actions.AddChatText("- Sound Alerts: Tugak alert, Target locked, War detect sounds", 5);
				Host.Actions.AddChatText("", 5);
				Host.Actions.AddChatText("For more info, see ReadMe.txt in plugin directory", 5);
				((EatableEventArgs)e).Eat = true;
			}
			if (e.Text.StartsWith("/override ", StringComparison.OrdinalIgnoreCase))
			{
				string[] parts = e.Text.Split(new char[] { ' ' }, 3);
				if (parts.Length >= 2)
				{
					string subCommand = parts[1].ToLower();
					if (subCommand == "add" && parts.Length >= 3)
					{
						string playerName = parts[2].Trim();
						AddTrustedPlayerToOverrideList(playerName);
						Host.Actions.AddChatText("Radar: Added trusted player '" + playerName + "' to Override list", 5);
					}
					else if (subCommand == "remove" && parts.Length >= 3)
					{
						string playerName = parts[2].Trim();
						RemoveTrustedPlayerFromOverrideList(playerName);
						Host.Actions.AddChatText("Radar: Removed trusted player '" + playerName + "' from Override list", 5);
					}
					else if (subCommand == "list")
					{
						Host.Actions.AddChatText("Radar: Trusted Players (Override List):", 5);
						Entry[] trustedPlayers = DB.GetTrustedPlayers();
						if (trustedPlayers.Length == 0)
						{
							Host.Actions.AddChatText("  No trusted players configured", 5);
						}
						else
						{
							foreach (Entry player in trustedPlayers)
							{
								Host.Actions.AddChatText("  " + player.Name + " (added: " + player.DateAdded + ")", 5);
							}
						}
					}
					else
					{
						Host.Actions.AddChatText("Radar: Invalid override command. Use: /override add <name>, /override remove <name>, or /override list", 5);
					}
				}
				((EatableEventArgs)e).Eat = true;
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	protected void Core_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e)
	{
		try
		{
			if (e == null || string.IsNullOrEmpty(e.Text))
			{
				return;
			}

			string message = e.Text;

			// ===== PK TAG DETECTION (ALWAYS ACTIVE) =====

			// Defensive PK Tag: Check for damage messages where someone hit me
			// Check for any damage-dealing message (covers "you" and body parts: head, chest, abdomen, arm, hand, leg, foot)
			bool isDamageMessage = (message.Contains(" you ") || message.Contains(" your ") ||
			                        message.Contains(" head ") || message.Contains(" chest ") || message.Contains(" abdomen ") ||
			                        message.Contains(" arm ") || message.Contains(" hand ") || message.Contains(" leg ") || message.Contains(" foot ")) &&
			                       (message.Contains(" hits ") || message.Contains(" grazes ") ||
			                        message.Contains(" strikes ") || message.Contains(" mangles ") ||
			                        message.Contains(" slashes ") || message.Contains(" cuts ") ||
			                        message.Contains(" scratches ") || message.Contains(" gores ") ||
			                        message.Contains(" impales ") || message.Contains(" stabs ") ||
			                        message.Contains(" nicks ") || message.Contains(" crushes ") ||
			                        message.Contains(" smashes ") || message.Contains(" bashes ") ||
			                        message.Contains(" incinerates ") || message.Contains(" burns ") ||
			                        message.Contains(" scorches ") || message.Contains(" singes ") ||
			                        message.Contains(" freezes ") || message.Contains(" frosts ") ||
			                        message.Contains(" chills ") || message.Contains(" numbs ") ||
			                        message.Contains(" dissolves ") || message.Contains(" corrodes ") ||
			                        message.Contains(" sears ") || message.Contains(" blisters ") ||
			                        message.Contains(" blasts ") || message.Contains(" jolts ") ||
			                        message.Contains(" shocks ") || message.Contains(" sparks ") ||
			                        message.Contains(" eradicates ") || message.Contains(" withers ") ||
			                        message.Contains(" twists ") || message.Contains(" scars ") ||
			                        message.Contains(" depletes ") || message.Contains(" siphons ") ||
			                        message.Contains(" exhausts ") || message.Contains(" drains "));
		DebugLog($"[DEF TAG Debug-Check] Checking message: {message}");
			DebugLog($"[DEF TAG Debug-Check] isDamageMessage: {isDamageMessage}");

			if (isDamageMessage)
			{
		DebugLog("[DEF TAG Debug-ENTERED] Entered isDamageMessage block!");
				// Extract player name - first word before space
				string playerName = null;
				string messageToParse = message;

				// Handle combat mode prefixes: "Critical hit!", "Reckless!", "Sneaking!", etc.
				if (message.Contains("!"))
				{
					int exclamationIndex = message.IndexOf('!');
					if (exclamationIndex > 0 && exclamationIndex < 30)
					{
						messageToParse = message.Substring(exclamationIndex + 1).TrimStart();
					}
				}
				DebugLog($"[DEF TAG Debug-AfterExclam] messageToParse after ! handling: '{messageToParse}'");

				int firstSpace = messageToParse.IndexOf(' ');
				DebugLog($"[DEF TAG Debug-FirstSpace] firstSpace: {firstSpace}");
				if (firstSpace > 0)
				{
					playerName = messageToParse.Substring(0, firstSpace).Trim();
					DebugLog($"[DEF TAG Debug-PlayerName] Extracted playerName: '{playerName}'");
					if (!string.IsNullOrEmpty(playerName))
				DebugLog($"[DEF TAG Debug-EmptyCheck] !string.IsNullOrEmpty(playerName): {!string.IsNullOrEmpty(playerName)}");
					{
						// Defensive PK Tag: Someone damaged me
						DebugLog($"[DEF TAG Debug-Damage] Message: {message}");
						DebugLog($"[DEF TAG Debug-Damage] PlayerName: {playerName}");
						WorldObjectCollection casterCol = Core.WorldFilter.GetByName(playerName);
						DebugLog($"[DEF TAG Debug-Damage] Caster collection count: {casterCol?.Count ?? 0}");
						if (casterCol != null && casterCol.Count > 0)
						{
							WorldObject caster = casterCol.First;
							DebugLog($"[DEF TAG Debug-Damage] Caster found: {caster != null}, IsPlayer: {caster?.ObjectClass == ObjectClass.Player}");
							if (caster != null && caster.ObjectClass == ObjectClass.Player)
							{
								if (DefensiveTagTimer != null)
								{
									DebugLog($"[DEF TAG Debug-Damage] RESET timer for {playerName}");
									DefensiveTagTimer.Reset();
								}
								else
								{
									DebugLog($"[DEF TAG Debug-Damage] CREATE NEW timer for {playerName}");
									DefensiveTagTimer = new DefensivePKTagTimer(this, caster.Id, playerName);
								}
							}
						}
					}
				}
			}

			// Defensive PK Tag: Check for spell casts on me
			if (message.Contains(" on you") || message.Contains("You resist"))
			{
				string playerName = null;

				if (message.Contains(" cast ") && message.Contains(" on you"))
				{
					// Format: "PlayerName cast SpellName on you..." - extract first word
					int firstSpace = message.IndexOf(' ');
					if (firstSpace > 0)
					{
						playerName = message.Substring(0, firstSpace).Trim();
					}
				}
				else if (message.Contains("You resist the spell cast by "))
				{
					// Format: "You resist the spell cast by PlayerName"
					int byIndex = message.IndexOf("cast by ");
					if (byIndex >= 0)
					{
						playerName = message.Substring(byIndex + 8).Trim();
					}
				}

				if (!string.IsNullOrEmpty(playerName))
				{
					// Defensive PK Tag: Someone cast a spell on me
					// Only create/reset if not resisted
					DebugLog($"[DEF TAG Debug-Cast] Message: {message}");
					DebugLog($"[DEF TAG Debug-Cast] PlayerName: {playerName}, Resisted: {message.Contains("You resist")}");
					if (!message.Contains("You resist"))
					{
						WorldObjectCollection casterCol = Core.WorldFilter.GetByName(playerName);
						DebugLog($"[DEF TAG Debug-Cast] Caster collection count: {casterCol?.Count ?? 0}");
						if (casterCol != null && casterCol.Count > 0)
						{
							WorldObject caster = casterCol.First;
							DebugLog($"[DEF TAG Debug-Cast] Caster found: {caster != null}, IsPlayer: {caster?.ObjectClass == ObjectClass.Player}");
							if (caster != null && caster.ObjectClass == ObjectClass.Player)
							{
								if (DefensiveTagTimer != null)
								{
									DebugLog($"[DEF TAG Debug-Cast] RESET timer for {playerName}");
									DefensiveTagTimer.Reset();
								}
								else
								{
									DebugLog($"[DEF TAG Debug-Cast] CREATE NEW timer for {playerName}");
									DefensiveTagTimer = new DefensivePKTagTimer(this, caster.Id, playerName);
								}
							}
						}
					}
				}
			}

			// Offensive PK Tag: I successfully cast a spell on someone
			// Format: "You cast SpellName on TargetName" or "You cast SpellName on TargetName, refreshing SpellName"
			if (message.StartsWith("You cast ") && message.Contains(" on ") && !message.Contains("yourself"))
			{
				try
				{
					int onIndex = message.IndexOf(" on ");
					if (onIndex > 0)
					{
						string targetName = message.Substring(onIndex + 4).Trim();

						// Handle "refreshing" case - extract name before comma
						if (targetName.Contains(","))
						{
							targetName = targetName.Split(',')[0].Trim();
						}

						WorldObjectCollection targetCol = Core.WorldFilter.GetByName(targetName);
						if (targetCol != null && targetCol.Count > 0)
						{
							WorldObject target = targetCol.First;
							if (target != null && target.ObjectClass == ObjectClass.Player)
							{
								if (OffensiveTagTimers.ContainsKey(target.Id))
								{
									OffensiveTagTimers[target.Id].Reset();
								}
								else
								{
									OffensiveTagTimers[target.Id] = new OffensivePKTagTimer(this, target.Id, targetName);
								}
							}
						}
					}
				}
				catch { }
			}

			// Offensive PK Tag: I hit someone with melee or missile attack
			// Format: "You hit PlayerName for X points with SpellName" or other variations
			if (message.StartsWith("You ") &&
			    (message.Contains(" hit ") || message.Contains(" strike ") || message.Contains(" slash ") ||
			     message.Contains(" crush ") || message.Contains(" smash ") || message.Contains(" bash ") ||
			     message.Contains(" gore ") || message.Contains(" impale ") || message.Contains(" stab ") ||
			     message.Contains(" nick ") || message.Contains(" graze ") || message.Contains(" mangle ")))
			{
				try
				{
					// Extract target name - it's the word after the damage verb
					string[] damageVerbs = { " hit ", " strike ", " slash ", " crush ", " smash ", " bash ",
					                        " gore ", " impale ", " stab ", " nick ", " graze ", " mangle " };

					foreach (string verb in damageVerbs)
					{
						if (message.Contains(verb))
						{
							int verbIndex = message.IndexOf(verb);
							if (verbIndex > 0)
							{
								string afterVerb = message.Substring(verbIndex + verb.Length).Trim();
								// Target name is first word after verb (before " for" or " with")
								string targetName = afterVerb.Split(new[] { " for", " with" }, StringSplitOptions.None)[0].Trim();

								if (!string.IsNullOrEmpty(targetName) && targetName != "yourself")
								{
									WorldObjectCollection targetCol = Core.WorldFilter.GetByName(targetName);
									if (targetCol != null && targetCol.Count > 0)
									{
										WorldObject target = targetCol.First;
										if (target != null && target.ObjectClass == ObjectClass.Player)
										{
											if (OffensiveTagTimers.ContainsKey(target.Id))
											{
												OffensiveTagTimers[target.Id].Reset();
											}
											else
											{
												OffensiveTagTimers[target.Id] = new OffensivePKTagTimer(this, target.Id, targetName);
											}
										}
									}
								}
								break;
							}
						}
					}
				}
				catch { }
			}

			// ===== WAR DETECTION (CONDITIONAL) =====
			if (WarDetectEnabled)
			{
				// Track players hitting you (for spell detection heuristics)
				if (isDamageMessage)
				{
					// Extract player name - first word before space
					string playerName = null;
					string messageToParse = message;

					// Handle combat mode prefixes: "Critical hit!", "Reckless!", "Sneaking!", etc.
					if (message.Contains("!"))
					{
						int exclamationIndex = message.IndexOf('!');
						if (exclamationIndex > 0 && exclamationIndex < message.Length - 1)
						{
							messageToParse = message.Substring(exclamationIndex + 1).TrimStart();
						}
					}

					int firstSpace = messageToParse.IndexOf(' ');
					if (firstSpace > 0)
					{
						playerName = messageToParse.Substring(0, firstSpace).Trim();

						if (!string.IsNullOrEmpty(playerName))
						{
							// Track as targeting you (for spell detection heuristics)
							if (playersTargetingMe.ContainsKey(playerName))
							{
								playersTargetingMe[playerName] = DateTime.Now;
							}
							else
							{
								playersTargetingMe.Add(playerName, DateTime.Now);
							}
						}
					}
				}

				// Spell tracking - for actual spell casts
				if (message.Contains(" you ") || message.Contains("You resist"))
				{
					string playerName = null;

					if (message.Contains(" cast ") && message.Contains(" on you"))
					{
						// Format: "PlayerName cast SpellName on you..." - extract first word
						int firstSpace = message.IndexOf(' ');
						if (firstSpace > 0)
						{
							playerName = message.Substring(0, firstSpace).Trim();
						}
					}
					else if (message.Contains("You resist the spell cast by "))
					{
						// Format: "You resist the spell cast by PlayerName"
						int byIndex = message.IndexOf("cast by ");
						if (byIndex >= 0)
						{
							playerName = message.Substring(byIndex + 8).Trim();
						}
					}

					// Track this player as targeting you with spells
					if (!string.IsNullOrEmpty(playerName))
					{
						if (playersTargetingMe.ContainsKey(playerName))
						{
							playersTargetingMe[playerName] = DateTime.Now;
						}
						else
						{
							playersTargetingMe.Add(playerName, DateTime.Now);
						}
					}
				}

				// Clean up old entries (older than 60 seconds)
				var oldTargeters = playersTargetingMe.Where(kvp => (DateTime.Now - kvp.Value).TotalSeconds > 60).Select(kvp => kvp.Key).ToList();
				foreach (var key in oldTargeters)
				{
					playersTargetingMe.Remove(key);
				}

				// Clean up old spell alerts (older than 10 seconds)
				var oldSpellAlerts = recentSpellAlerts.Where(kvp => (DateTime.Now - kvp.Value).TotalSeconds > 10).Select(kvp => kvp.Key).ToList();
				foreach (var key in oldSpellAlerts)
				{
					recentSpellAlerts.Remove(key);
				}
			}

			// Check if this is a tell message containing the override logout command
			if (message.Contains("tells you,") && message.Contains("/pkradar override logout"))
			{
				//Host.Actions.AddChatText("Radar Debug: Raw message: '" + message + "'", 5);
				//Host.Actions.AddChatText("Radar Debug: Message length: " + message.Length, 5);

				// Extract sender name - format is typically: "[formatting]SenderName tells you, /pkradar override logout"
				// AC chat messages include invisible formatting codes
				// Strategy: Extract all letter-based words before "tells you," and take the last one (the sender name)
				int tellsIndex = message.IndexOf(" tells you,");
				//Host.Actions.AddChatText("Radar Debug: tellsIndex = " + tellsIndex, 5);

				if (tellsIndex > 0)
				{
					// Get everything before " tells you,"
					string beforeTells = message.Substring(0, tellsIndex);
					//Host.Actions.AddChatText("Radar Debug: beforeTells substring length: " + beforeTells.Length, 5);

					// Extract all words (contiguous letter/digit sequences)
					List<string> words = new List<string>();
					string currentWord = "";
					for (int i = 0; i < beforeTells.Length; i++)
					{
						char c = beforeTells[i];
						if (char.IsLetterOrDigit(c) || c == '\'' || c == '-')
						{
							currentWord += c;
						}
						else if (currentWord.Length > 0)
						{
							words.Add(currentWord);
							currentWord = "";
						}
					}
					// Don't forget the last word
					if (currentWord.Length > 0)
					{
						words.Add(currentWord);
					}

					//Host.Actions.AddChatText("Radar Debug: Found " + words.Count + " words before 'tells you,'", 5);
					foreach (string word in words)
					{
						//Host.Actions.AddChatText("Radar Debug: Word: '" + word + "'", 5);
					}

					// Extract sender name using multiple strategies
					string senderName = "";

					// Strategy 0: Try to match the full combined name (for multi-word names like "Soul Ravener")
					// Filter out formatting junk and look for duplicated name pattern
					List<string> nameWords = new List<string>();
					foreach (string word in words)
					{
						// Skip "Tell" variations, "IIDString", and pure numbers
						if (word.Equals("Tell", StringComparison.OrdinalIgnoreCase) ||
						    word.Equals("tells", StringComparison.OrdinalIgnoreCase) ||
						    word.Equals("IIDString", StringComparison.OrdinalIgnoreCase) ||
						    int.TryParse(word, out _))
						{
							continue;
						}
						nameWords.Add(word);
					}

					// AC duplicates player names, so look for duplicated sequence
					// If we have 4+ words and first half matches second half, that's the name
					if (nameWords.Count >= 2 && nameWords.Count % 2 == 0)
					{
						int halfCount = nameWords.Count / 2;
						bool isDuplicate = true;
						for (int i = 0; i < halfCount; i++)
						{
							if (!nameWords[i].Equals(nameWords[i + halfCount], StringComparison.OrdinalIgnoreCase))
							{
								isDuplicate = false;
								break;
							}
						}

						if (isDuplicate)
						{
							// Take first half as the name
							senderName = string.Join(" ", nameWords.Take(halfCount));
							//Host.Actions.AddChatText("Radar Debug: Strategy 0 - Found duplicated name: '" + senderName + "'", 5);
						}
					}

					// If no duplicate pattern found and we have words, try joining them all
					if (string.IsNullOrEmpty(senderName) && nameWords.Count > 0)
					{
						senderName = string.Join(" ", nameWords);
						//Host.Actions.AddChatText("Radar Debug: Strategy 0 - Joined all words: '" + senderName + "'", 5);
					}

					// Strategy 1: Look for a word that appears twice consecutively (AC duplicates the player name in formatting)
					// Only use if Strategy 0 didn't find a multi-word name
					if (string.IsNullOrEmpty(senderName))
					{
						for (int i = 0; i < words.Count - 1; i++)
						{
							if (words[i].Equals(words[i + 1], StringComparison.OrdinalIgnoreCase) && words[i].Length > 2)
							{
								senderName = words[i];
								//Host.Actions.AddChatText("Radar Debug: Found duplicate word (player name): '" + senderName + "'", 5);
								break;
							}
						}
					}

					// Strategy 2: If no duplicate found, filter out "Tell" and take the last remaining word
					if (string.IsNullOrEmpty(senderName))
					{
						for (int i = words.Count - 1; i >= 0; i--)
						{
							if (!words[i].Equals("Tell", StringComparison.OrdinalIgnoreCase) &&
							    !words[i].Equals("tells", StringComparison.OrdinalIgnoreCase) &&
							    words[i].Length > 2)
							{
								senderName = words[i];
								//Host.Actions.AddChatText("Radar Debug: Using last non-'Tell' word: '" + senderName + "'", 5);
								break;
							}
						}
					}

					// Strategy 3: Fallback to last word
					if (string.IsNullOrEmpty(senderName) && words.Count > 0)
					{
						senderName = words[words.Count - 1];
						//Host.Actions.AddChatText("Radar Debug: Fallback to last word: '" + senderName + "'", 5);
					}

					//Host.Actions.AddChatText("Radar Debug: Extracted sender name: '" + senderName + "' (length: " + senderName.Length + ")", 5);

					// Show byte values to detect invisible characters
					string byteString = "";
					foreach (char c in senderName)
					{
						byteString += ((int)c).ToString() + " ";
					}
					//Host.Actions.AddChatText("Radar Debug: Sender name bytes: " + byteString, 5);

					// Check if sender is in trusted players list
					Entry[] trustedPlayers = DB.GetTrustedPlayers();
					//Host.Actions.AddChatText("Radar Debug: Found " + trustedPlayers.Length + " trusted players in database", 5);

					bool isTrusted = false;
					int checkCount = 0;
					foreach (Entry player in trustedPlayers)
					{
						checkCount++;
						//Host.Actions.AddChatText("Radar Debug: [" + checkCount + "] Checking against: '" + player.Name + "' (length: " + player.Name.Length + ")", 5);

						// Show byte values for stored name
						string storedByteString = "";
						foreach (char c in player.Name)
						{
							storedByteString += ((int)c).ToString() + " ";
						}
						//Host.Actions.AddChatText("Radar Debug: [" + checkCount + "] Stored name bytes: " + storedByteString, 5);

						bool matches = player.Name.Equals(senderName, StringComparison.OrdinalIgnoreCase);
						//Host.Actions.AddChatText("Radar Debug: [" + checkCount + "] Equals result: " + matches, 5);

						if (matches)
						{
							isTrusted = true;
							//Host.Actions.AddChatText("Radar Debug: MATCH FOUND!", 5);
							break;
						}
					}

					if (isTrusted)
					{
						Host.Actions.AddChatText("Radar: Received remote logout command from trusted player " + senderName, 5);
						Host.Actions.InvokeChatParser("/t " + senderName + ", Confirmed. Logging out now.");

						// Update window title with logout reason
						UpdateWindowTitle("Logged by trusted player " + senderName + " at " + DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US")));

						// Give a brief delay for the confirmation message to send
						System.Threading.Thread.Sleep(1000);

						// Execute logout using Decal API (same method Defiance uses)
						Host.Actions.AddChatText("Radar: Initiating logout...", 5);
						Core.Actions.Logout();
					}
					else
					{
						Host.Actions.AddChatText("Radar: Received remote logout command from UNTRUSTED player '" + senderName + "' - Ignoring", 5);
					}
				}
			}

			// Check if this is an item debuff message: "{Caster} cast {Spell} on your {Item}"
			if (message.Contains(" cast ") && message.Contains(" on your "))
			{
				int castIndex = message.IndexOf(" cast ");
				int onYourIndex = message.IndexOf(" on your ");

				if (castIndex > 0 && onYourIndex > castIndex)
				{
					// Extract caster name (last word before " cast ")
					string casterPart = message.Substring(0, castIndex);
					string[] casterWords = casterPart.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					string casterName = casterWords.Length > 0 ? casterWords[casterWords.Length - 1] : "Unknown";

					// Extract spell name and item name
					string spellName = message.Substring(castIndex + 6, onYourIndex - castIndex - 6).Trim();
					string itemName = message.Substring(onYourIndex + 9).Trim();

					// Check if this is a tracked item debuff
					string trackedDebuff = GetTrackedDebuffFromFullName(spellName);
					if (!string.IsNullOrEmpty(trackedDebuff) && DebuffLoggingEnabled)
					{
						string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
						string logEntry = $"[{timestamp}] {trackedDebuff} cast on your {itemName} by {casterName}";

						try
						{
							string logPath = @"C:\Games\pkRadar_debuffs.txt";
							File.AppendAllText(logPath, logEntry + Environment.NewLine);
							}
						catch (Exception logEx)
						{
							Host.Actions.AddChatText($"LogDebuff file write error: {logEx.Message}", 5);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
			Host.Actions.AddChatText("Radar Exception in Core_ChatBoxMessage: " + ex.Message, 5);
			Host.Actions.AddChatText("Radar Exception StackTrace: " + ex.StackTrace, 5);
		}
	}

	protected void WorldFilter_CreateObject(object sender, CreateObjectEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Invalid comparison between Unknown and I4
		try
		{
			WorldObject val = e.New;


			if (IsUserDefined(val))
			{
				AddWorldObject(val, Form.DefinedList, 1);
			}
			if ((int)val.ObjectClass == 5 && val.Behavior != 67108884)
			{
				AddWorldObject(val, Form.MonsterList, 1);
			}
			if ((int)val.ObjectClass == 27)
			{
				AddWorldObject(val, Form.CorpseList, 4);
			}
			if ((int)val.ObjectClass == 14)
			{
				AddWorldObject(val, Form.PortalList, 1);
			}
			if ((int)val.ObjectClass == 37)
			{
				AddWorldObject(val, Form.NPCList, 1);
			}
			// Detect off-hand weapons (melee weapons equipped in off-hand by PLAYERS only)
			if ((int)val.ObjectClass == 1 && val.Container != 0)
			{
				// First check if the wielder is a player (ObjectClass 24)
				WorldObject wielder = Core.WorldFilter[val.Container];
				if (wielder != null && (int)wielder.ObjectClass == 24)
				{
					// Check CurrentWieldedLocation (property key 10)
					// Value 2097152 (0x200000) = SecondaryWeapon (off-hand)
					int wieldedLocation = val.Values((LongValueKey)10, 0);
					if (wieldedLocation == 2097152)
					{
						AddWorldObjectMelee(val, Form.MeleeList);
					}
				}
			}
			if (!whiteworld)
			{
				if ((int)val.ObjectClass == 24 && ((val.Values((LongValueKey)218103820) != 1342177758 && val.Values((LongValueKey)218103820) != 1342177426 && val.Values((LongValueKey)218103820) != gMonarchId) || IsOnPkList(val)))
				{
					AddWorldObject(val, Form.PkList, 2);
					AddWorldObject(val, Form.TestList0, 2);
					Host.Actions.RequestId(val.Id);
					string text;
					try
					{
						text = Core.WorldFilter[val.Values((LongValueKey)218103820)].Name;
					}
					catch (Exception ex)
					{
						text = "";
						DB.RecordException(ex);
					}
					if (text == "")
					{
						text = "unknown";
					}
					Host.Actions.AddChatText(val.Name + " is at : " + ((object)val.Coordinates()).ToString() + " -- Distance(2d) = " + GetDistanceFromMe(val).ToString("F") + " -- Same Landblock? " + SameLandBlockAsMe(val), 5);
					if (UsePkAlerts && !gSquelchAlert.Contains(val.Name.ToLower()))
					{
						PlayEnemySound();
					}
				}
				if ((int)val.ObjectClass == 24 && val.Id != Core.CharacterFilter.Id && (val.Values((LongValueKey)218103820) == 1342177758 || val.Values((LongValueKey)218103820) == 1342177426 || val.Values((LongValueKey)218103820) == gMonarchId))
				{
					AddWorldObject(val, Form.FriendList, 3);
					AddWorldObject(val, Form.TestList1, 3);
				}
			}
			else if ((int)val.ObjectClass == 24 && (val.Behavior == 60 || (val.LongKeys.Contains(134) && val.Values((LongValueKey)134) == 4)))
			{
				AddWorldObject(val, Form.PkList, 2);
				AddWorldObject(val, Form.TestList0, 2);
				Host.Actions.AddChatText(val.Name + " is at : " + ((object)val.Coordinates()).ToString() + " -- Distance(2d) = " + GetDistanceFromMe(val).ToString("F") + " -- Same Landblock? " + SameLandBlockAsMe(val), 5);
			}
			else if ((int)val.ObjectClass == 24)
			{
				AddWorldObject(val, Form.FriendList, 3);
				AddWorldObject(val, Form.TestList1, 3);
			}
			if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
			{
				Beeper.Start();
				PlayDefinedSound();
			}
			// War Spell Detection - Check for spell projectiles
			if (WarDetectEnabled)
			{
				// Debug: Log ALL objects created to see what we're missing
				if ((int)val.ObjectClass == 4)
				{
					// ObjectClass 4 = MissileWeapon/Projectile (includes spell projectiles)
					//Host.Actions.AddChatText($"[DEBUG] Projectile: {val.Name} | Class:{val.ObjectClass} | ID:{val.Id}", 3);

					// Try to get spell-related info from the object
					if (val.LongKeys != null)
					{
						//Host.Actions.AddChatText($"[DEBUG] LongKeys count: {val.LongKeys.Count}", 3);
						// List some keys to see what's available
						int keyCount = 0;
						foreach (int key in val.LongKeys)
						{
							if (keyCount < 10) // Limit to first 10 keys
							{
								try
								{
									int value = val.Values((LongValueKey)key);
									//Host.Actions.AddChatText($"[DEBUG] Key {key} = {value}", 3);
								}
								catch { }
							}
							keyCount++;
						}
					}
				}

				// Also check other object classes that might be spell-related
				if ((int)val.ObjectClass == 34 || (int)val.ObjectClass == 35)
				{
					//Host.Actions.AddChatText($"[DEBUG] Other spell object? {val.Name} | Class:{val.ObjectClass}", 3);
				}
			}
		}
		catch (Exception ex2)
		{
			Host.Actions.AddChatText("Radar ExceptionX: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}


	protected void WorldFilter_MoveObject(object sender, MoveObjectEventArgs e)
	{
		try
		{
			// Portal tracking using MoveObject - fires when player teleports with destination coords
			if (PortalTrackEnabled && e.Moved.ObjectClass == ObjectClass.Player && e.Moved.Id != Core.CharacterFilter.Id)
			{
				try
				{
					// Update or create tracked player with NEW coordinates
					if (!TrackedPlayers.ContainsKey(e.Moved.Id))
					{
						TrackedPlayers[e.Moved.Id] = new TrackedPlayer();
					}

					TrackedPlayer player = TrackedPlayers[e.Moved.Id];
					string oldName = player.Name ?? e.Moved.Name;
					
					// Store OLD coords before updating
					CoordsObject oldCoords = player.LastCoords;
					int oldLandblock = player.LastLandblock;
					
					// Update to NEW coords
					player.Name = e.Moved.Name;
					player.LastCoords = e.Moved.Coordinates();
					player.LastLandblock = e.Moved.Values((LongValueKey)218103811, 0);  // Landblock key
					player.MonarchId = e.Moved.Values((LongValueKey)218103820, 0);
					player.AllegianceId = e.Moved.Values((LongValueKey)218103820, 0);
					// Try to read vitae (DoubleValueKey 25)
					try
					{
						double vitaeValue = e.Moved.Values((DoubleValueKey)25, 0.0);
						player.Vitae = (int)(vitaeValue * 100); // Convert to percentage
					}
					catch
					{
						player.Vitae = 0;
					}

					// Calculate distance from player's current position
					WorldObject myPlayer = Core.WorldFilter[Core.CharacterFilter.Id];
					double distance = (myPlayer != null) ? player.LastCoords.DistanceToCoords(myPlayer.Coordinates()) * 240.0 : 0.0;

					// If player teleported far away (> 500 meters) and we have old coords, announce
					if (distance > 500.0 && oldCoords != null)
					{
						int myMonarchId = Core.CharacterFilter.Monarch.Id;
						
						// Check if we should track this player
						bool trackToSelf = PortalTrackToSelf;
						bool trackToAlleg = PortalTrackToAlleg && (player.MonarchId == myMonarchId);
						bool trackToFellow = PortalTrackToFellow;

						if (trackToSelf || trackToAlleg || trackToFellow)
						{
							// Get DESTINATION location (NEW coords)
							string locationStr = LocationManager.FormatCoordinatesWithLocation(
								player.LastCoords.NorthSouth,
								player.LastCoords.EastWest,
								player.LastLandblock
							);

							string message = $"{oldName} disappeared to {locationStr}";

							// Send to all enabled channels
							if (trackToAlleg)
							{
								Host.Actions.InvokeChatParser($"/a {message}");
							}
							if (trackToFellow)
							{
								Host.Actions.InvokeChatParser($"/f {message}");
							}
							if (trackToSelf)
							{
								Host.Actions.AddChatText($"[Portal Track] {message}", 5);
							}
						}
					}
				}
				catch (Exception portalEx)
				{
					DB.RecordException(portalEx);
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	protected void WorldFilter_ReleaseObject(object sender, ReleaseObjectEventArgs e)
	{
		try
		{
			// Remove from tracking when player leaves
			if (e.Released.ObjectClass == ObjectClass.Player && TrackedPlayers.ContainsKey(e.Released.Id))
			{
				TrackedPlayer player = TrackedPlayers[e.Released.Id];
				// Check if player had vitae when they logged off
				if (player.Vitae > 0)
				{
					Host.Actions.AddChatText($"[pkRadar] {player.Name} logged off with {player.Vitae}% Vitae", 5);
				}
				TrackedPlayers.Remove(e.Released.Id);
			}

			// Remove from appropriate lists based on object class
			RemoveWorldObject(e.Released.Id, Form.DefinedList, 1);
			RemoveWorldObject(e.Released.Id, Form.MonsterList, 1);
			RemoveWorldObject(e.Released.Id, Form.CorpseList, 1);
			RemoveWorldObject(e.Released.Id, Form.MeleeList, 3); // Format 3 for Melee (column 9)
			RemoveWorldObject(e.Released.Id, Form.NPCList, 1);

			// Only remove from player-specific lists if this is actually a player
			if ((int)e.Released.ObjectClass == 24)  // ObjectClass.Player
			{
				RemoveWorldObject(e.Released.Id, Form.PkList, 2);
				RemoveWorldObject(e.Released.Id, Form.FriendList, 3);
				RemoveWorldObject(e.Released.Id, Form.TestList0, 2);
				RemoveWorldObject(e.Released.Id, Form.TestList1, 3);
			}
			if (Shapes.ContainsKey(e.Released.Id))
			{
				Shapes.Remove(e.Released.Id);
			}
			if (e.Released.Id == LastSelected && PointArrow != null)
			{
				((DisposableByRefObject)PointArrow).Dispose();
				PointArrow = null;
				LastSelected = 0;
			}
			if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
			{
				Beeper.Stop();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception20: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void Core_ItemDestroyed(object sender, ItemDestroyedEventArgs e)
	{
		try
		{
			RemoveWorldObject(e.ItemGuid, Form.DefinedList, 1);
			RemoveWorldObject(e.ItemGuid, Form.MonsterList, 1);
			RemoveWorldObject(e.ItemGuid, Form.CorpseList, 1);
            RemoveWorldObject(e.ItemGuid, Form.MeleeList, 1);
            RemoveWorldObject(e.ItemGuid, Form.NPCList, 1);
			RemoveWorldObject(e.ItemGuid, Form.PkList, 2);
			RemoveWorldObject(e.ItemGuid, Form.FriendList, 3);
			RemoveWorldObject(e.ItemGuid, Form.TestList0, 2);
			RemoveWorldObject(e.ItemGuid, Form.TestList1, 3);
			for (int i = 0; i < gMovement.Count; i++)
			{
				WorldObject obj = Core.WorldFilter[e.ItemGuid];
				if (gMovement[i].isObject(obj))
				{
					gMovement.Remove(gMovement[i]);
				}
			}
			if (Shapes.ContainsKey(e.ItemGuid))
			{
				Shapes.Remove(e.ItemGuid);
			}
			if (e.ItemGuid == LastSelected && PointArrow != null)
			{
				((DisposableByRefObject)PointArrow).Dispose();
				PointArrow = null;
				LastSelected = 0;
			}
			if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
			{
				Beeper.Start();
				PlayDefinedSound();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception21: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void CharacterFilter_DeathEvent(object sender, DeathEventArgs e)
	{
		string text = "";
		DebugPrintString("CharacterFilter_DeathEvent: " + e.Text, 128, 1, 5);
		try
		{
			if (AnnounceDeath)
			{
				var coords = CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id].Coordinates();
			string locationStr = LocationManager.FormatCoordinatesWithLocation(coords.NorthSouth, coords.EastWest);
			string text2 = "/a " + e.Text + " Location : " + locationStr;
				Host.Actions.InvokeChatParser(text2);
				if (NumberOfEnemies > 0)
				{
					text2 = "/a " + (NumberOfFriends + 1) + " Friends vs. " + NumberOfEnemies + " Enemies";
					Host.Actions.InvokeChatParser(text2);
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("CharacterFilter_DeathEvent Exception 1: " + ex.Message, 5);
			DB.RecordException(ex);
		}
		try
		{
			if (LogOnDeath || Relog)
			{
				text = "Logged off due to death. Killed by : " + e.Text;
				text += DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US"));
				DisableRelogger();
				UpdateWindowTitle(text);
				Logout();
			}
		}
		catch (Exception ex2)
		{
			Host.Actions.AddChatText("CharacterFilter_DeathEvent Exception 2: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}

	protected void CharacterFilter_LoginComplete(object sender, EventArgs e)
	{
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected O, but got Unknown
		try
		{
			if (ANY_GUILD)
			{
				try
				{
					gCharacterId = Core.CharacterFilter.Id;
					gMonarchName = Core.CharacterFilter.Monarch.Name;
					gMonarchId = Core.CharacterFilter.Monarch.Id;
					Rescan();
				}
				catch (Exception ex)
				{
					DB.RecordException(ex);
				}
				Host.Actions.AddChatText("Your Monarch is: " + gMonarchName, 5);
				Host.Actions.AddChatText("Your Monarch's ID is: " + gMonarchId, 5);
			}
			CreateTargetHudView();
			TargetHud.Visible = false;
			Init = true;
			UI uI = DB.GetUI(Core.CharacterFilter.Server, Core.CharacterFilter.Name);

			// Temporarily unregister Change handlers to prevent SaveUI() from being called during initialization
			Form.Mark.Change -= Mark_Change;
			Form.Pointer.Change -= Pointer_Change;
			Form.Beeper.Change -= Beeper_Change;
			Form.PkAlert.Change -= PkAlert_Change;
			Form.TargetHUD.Change -= TargetHUD_Change;
			Form.DebuffIcons.Change -= DebuffIcons_Change;
			Form.WarDetect.Change -= WarDetect_Change;
			Form.DebuffLogging.Change -= DebuffLogging_Change;
			Form.TugakDetect.Change -= TugakDetect_Change;

			Form.Mark.Checked = uI.UseMarkers;
			Form.Pointer.Checked = uI.UsePointer;
			Form.Beeper.Checked = uI.UseAlerts;
			Form.PkAlert.Checked = uI.UsePkAlerts;
			Form.TargetHUD.Checked = uI.UseTargetHUD;
			Form.DebuffIcons.Checked = uI.UseDebuffIcons;
			Form.TargetHUD.Checked = uI.UseTargetHUD;
			Form.WarDetect.Checked = uI.WarDetectEnabled;
			Form.DebuffLogging.Checked = uI.DebuffLoggingEnabled;
			Form.TugakDetect.Checked = uI.TugakDetectEnabled;
		Form.PkTagNotify.Checked = uI.PkTagNotifyEnabled;

			// Re-register Change handlers
			Form.Mark.Change += Mark_Change;
			Form.Pointer.Change += Pointer_Change;
			Form.Beeper.Change += Beeper_Change;
			Form.PkAlert.Change += PkAlert_Change;
			Form.TargetHUD.Change += TargetHUD_Change;
			Form.DebuffIcons.Change += DebuffIcons_Change;
			Form.WarDetect.Change += WarDetect_Change;
			Form.DebuffLogging.Change += DebuffLogging_Change;
			Form.TugakDetect.Change += TugakDetect_Change;
			Form.PkTagNotify.Change += PkTagNotify_Change;
			// Safely set sound checkbox states (may not exist in older compiled views)
			// Temporarily unregister Change handlers to prevent them from firing during initialization
			DebugLog($"[LOAD] uI.TugakSoundEnabled = {uI.TugakSoundEnabled}, uI.TargetLockedSoundEnabled = {uI.TargetLockedSoundEnabled}, uI.WarDetectSoundEnabled = {uI.WarDetectSoundEnabled}");
			try
			{
				if (Form.TugakSoundEnabled != null)
				{
					Form.TugakSoundEnabled.Change -= TugakSoundEnabled_Change;
					Form.TugakSoundEnabled.Checked = uI.TugakSoundEnabled;
					Form.TugakSoundEnabled.Change += TugakSoundEnabled_Change;
					DebugLog($"[LOAD] Set Form.TugakSoundEnabled.Checked = {uI.TugakSoundEnabled} (without firing Change event)");
				}
			}
			catch { }

			try
			{
				if (Form.TargetLockedSoundEnabled != null)
				{
					Form.TargetLockedSoundEnabled.Change -= TargetLockedSoundEnabled_Change;
					Form.TargetLockedSoundEnabled.Checked = uI.TargetLockedSoundEnabled;
					Form.TargetLockedSoundEnabled.Change += TargetLockedSoundEnabled_Change;
					DebugLog($"[LOAD] Set Form.TargetLockedSoundEnabled.Checked = {uI.TargetLockedSoundEnabled} (without firing Change event)");
				}
			}
			catch { }

		try
		{
			if (Form.WarDetectSoundEnabled != null)
			{
				Form.WarDetectSoundEnabled.Change -= WarDetectSoundEnabled_Change;
				Form.WarDetectSoundEnabled.Checked = uI.WarDetectSoundEnabled;
				Form.WarDetectSoundEnabled.Change += WarDetectSoundEnabled_Change;
				DebugLog($"[LOAD] Set Form.WarDetectSoundEnabled.Checked = {uI.WarDetectSoundEnabled} (without firing Change event)");
			}
		}
		catch { }

			try
			{
				if (Form.YieldSpellIDTextBox != null)
				{
					Form.YieldSpellIDTextBox.Change -= YieldSpellIDTextBox_Change;
					Form.YieldSpellIDTextBox.Text = uI.YieldSpellID.ToString();
					Form.YieldSpellIDTextBox.Change += YieldSpellIDTextBox_Change;
				}
			}
			catch { }

		try
		{
			if (Form.DeathTimerTextBox != null)
			{
				Form.DeathTimerTextBox.Change -= DeathTimerTextBox_Change;
				Form.DeathTimerTextBox.Text = uI.DeathTimerMinutes.ToString();
				Form.DeathTimerTextBox.Change += DeathTimerTextBox_Change;
			}
		}
		catch { }


		try
		{
			if (Form.PortalTrackEnabled != null)
			{
				Form.PortalTrackEnabled.Change -= PortalTrackEnabled_Change;
				Form.PortalTrackEnabled.Checked = uI.PortalTrackEnabled;
				Form.PortalTrackEnabled.Change += PortalTrackEnabled_Change;
			}
			if (Form.PortalTrackToSelf != null)
			{
				Form.PortalTrackToSelf.Change -= PortalTrackToSelf_Change;
				Form.PortalTrackToSelf.Checked = uI.PortalTrackToSelf;
				Form.PortalTrackToSelf.Change += PortalTrackToSelf_Change;
			}
			if (Form.PortalTrackToAlleg != null)
			{
				Form.PortalTrackToAlleg.Change -= PortalTrackToAlleg_Change;
				Form.PortalTrackToAlleg.Checked = uI.PortalTrackToAlleg;
				Form.PortalTrackToAlleg.Change += PortalTrackToAlleg_Change;
			}
			if (Form.PortalTrackToFellow != null)
			{
				Form.PortalTrackToFellow.Change -= PortalTrackToFellow_Change;
				Form.PortalTrackToFellow.Checked = uI.PortalTrackToFellow;
				Form.PortalTrackToFellow.Change += PortalTrackToFellow_Change;
			}
		}
		catch { }
			UseMarkers = uI.UseMarkers;
			UsePointer = uI.UsePointer;
			UseAlerts = uI.UseAlerts;
			UsePkAlerts = uI.UsePkAlerts;
			UseDebuffIcons = uI.UseDebuffIcons;
			UseTargetHUD = uI.UseTargetHUD;
			AutoLockEnabled = uI.AutoLockEnabled;
			WarDetectEnabled = uI.WarDetectEnabled;
			DebuffLoggingEnabled = uI.DebuffLoggingEnabled;
			TugakDetectEnabled = uI.TugakDetectEnabled;
			TugakSoundEnabled = uI.TugakSoundEnabled;
			TargetLockedSoundEnabled = uI.TargetLockedSoundEnabled;
			WarDetectSoundEnabled = uI.WarDetectSoundEnabled;
			PkTagNotifyEnabled = uI.PkTagNotifyEnabled;

			// Clean up old debuff logs if logging is enabled
			if (DebuffLoggingEnabled)
			{
				CleanupOldDebuffLogs();
			}

			// Clear PK lists to ensure rows are recreated with new 19-column structure
			try
			{
				Form.PkList.ClearRows();
				Form.TestList0.ClearRows();
				Form.FriendList.ClearRows();
				Form.TestList1.ClearRows();

				// Force rescan to rebuild lists with new column structure
				Rescan();
			}
			catch (Exception clearEx)
			{
				DB.RecordException(clearEx);
			}

			// Temporarily unregister Change handlers to prevent SaveUI() from being called during initialization
			Form.RelogVitaeCb.Change -= RelogVitaeCb_Change;
			Form.RelogRemoteLogCb.Change -= RelogRemoteLogCb_Change;
			Form.RelogLowCompCb.Change -= RelogLowCompCb_Change;
			Form.RelogDeathCb.Change -= RelogDeathCb_Change;
			Form.RelogDeathAnnounceCb.Change -= RelogDeathAnnounceCb_Change;
			Form.RelogTier3RareCb.Change -= RelogTier3RareCb_Change;
			Form.RelogFixBusy.Change -= RelogFixBusy_Change;
			Form.RelogMove.Change -= RelogMove_Change;
			Form.RelogSpin.Change -= RelogSpin_Change;
			Form.RelogMeleeToSpeed.Change -= RelogDualWield_Change;

			Form.RelogEnableCb.Checked = Relog;
			Form.RelogVitaeCb.Checked = uI.LogOnVitae;
			Form.RelogRemoteLogCb.Checked = uI.LogOnRemotePw;
			Form.RelogLowCompCb.Checked = uI.LogOnLowComps;
			Form.RelogDeathCb.Checked = uI.LogOnDeath;
			Form.RelogDeathAnnounceCb.Checked = uI.AnnounceDeath;
			Form.RelogTier3RareCb.Checked = uI.LogOnTier3Rare;
			Form.RelogFixBusy.Checked = uI.PeriodicFixBusy;
			Form.RelogMove.Checked = uI.PeriodicMove;
			Form.RelogSpin.Checked = uI.PeriodicSpin;
			Form.RelogMeleeToSpeed.Checked = uI.MeleeToSpeed;

			// Re-register Change handlers
			Form.RelogVitaeCb.Change += RelogVitaeCb_Change;
			Form.RelogRemoteLogCb.Change += RelogRemoteLogCb_Change;
			Form.RelogLowCompCb.Change += RelogLowCompCb_Change;
			Form.RelogDeathCb.Change += RelogDeathCb_Change;
			Form.RelogDeathAnnounceCb.Change += RelogDeathAnnounceCb_Change;
			Form.RelogTier3RareCb.Change += RelogTier3RareCb_Change;
			Form.RelogFixBusy.Change += RelogFixBusy_Change;
			Form.RelogMove.Change += RelogMove_Change;
			Form.RelogSpin.Change += RelogSpin_Change;
			Form.RelogMeleeToSpeed.Change += RelogDualWield_Change;
			Form.RelogRangeValue.Text = uI.RelogRange;
			Form.RelogIntervalValue.Text = uI.RelogInterval;
			LogOnVitae = uI.LogOnVitae;
			LogOnLowComps = uI.LogOnLowComps;
			LogOnRemotePw = uI.LogOnRemotePw;
			LogOnDeath = uI.LogOnDeath;
			AnnounceDeath = uI.AnnounceDeath;
			LogOnTier3Rare = uI.LogOnTier3Rare;

			// If tier 3+ rare detection is enabled, populate SeenTier3Rares with existing inventory
			// to avoid logging out for existing rares (armor/jewelry already equipped)
			if (LogOnTier3Rare)
			{
				PopulateSeenTier3Rares();
			}

			PeriodicFixBusy = uI.PeriodicFixBusy;
			PeriodicMove = uI.PeriodicMove;
			PeriodicSpin = uI.PeriodicSpin;
			MeleeToSpeed = uI.MeleeToSpeed;
			RelogRange = uI.RelogRange;
			RelogInterval = uI.RelogInterval;
			YieldSpellID = uI.YieldSpellID;
			DeathTimerMinutes = uI.DeathTimerMinutes;
			PortalTrackEnabled = uI.PortalTrackEnabled;
			PortalTrackToSelf = uI.PortalTrackToSelf;
			PortalTrackToAlleg = uI.PortalTrackToAlleg;
			PortalTrackToFellow = uI.PortalTrackToFellow;
			SetRandomRelogInterval();
			SetRandomRelogRange();
			DrawFloatingString(FloatingText.CLEAR);
			RemoveFloatingString();
			Host.Actions.AddChatText("MegaRadar: Plugin Initialized", 5);

			// Temporarily unregister View events to prevent SaveUI() from being called during initialization
			Form.View.Resize -= View_Resize;
			Form.View.Moved -= View_Moved;

			if (uI.Width > 0)
			{
				((ViewProperties)Form.View).Width = uI.Width;
			}
			if (uI.Height > 0)
			{
				((ViewProperties)Form.View).Height = uI.Height;
			}
			if (uI.X >= 0 && uI.Y >= 0)
			{
				Form.View.Location = new Point(uI.X, uI.Y);
			}

			// Re-register View events
			Form.View.Resize += View_Resize;
			Form.View.Moved += View_Moved;
			if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
			{
				Beeper.Start();
				PlayDefinedSound();
			}
			ReloadSetting();
			if (Relog)
			{
				DB.ClearLoggingInFlag();
				VTankStartTimer.Start();
				DrawFloatingString(FloatingText.RELOGGING_ON);
			}
			if (gSquelchAlert == null)
			{
				gSquelchAlert = new List<string>();
			}
			ACImage val = null;
			try
			{
				Assembly assembly = typeof(PluginCore).Assembly;
				using Stream stream = assembly.GetManifestResourceStream("MegaRadar.Images.RedIcon.png");
				if (stream != null)
				{
					using Bitmap bitmap = new Bitmap(stream);
					val = new ACImage(bitmap);
				}
			}
			catch (Exception ex2)
			{
				new XMLRepository().RecordException(ex2);
			}
			PreFound = null;
			gLoginComplete = true;
			StartupTimer.Stop();
			ChatInterface.InvokeChatParser("/vt opt set enablecombat true");
			ChatInterface.InvokeChatParser("/vt opt set enablelooting true");
			try
			{
				DeathInfo deathInfo = new DeathInfo();
				foreach (int key in DeathTimers.Keys)
				{
					deathInfo = DeathTimers[key];
					DebugPrintString("Readding to death timers DI.Name: " + deathInfo.Name, 1, 8, 5);
					AddDeathTimer(deathInfo);
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception ex4)
		{
			Host.Actions.AddChatText("CharacterFilter_LoginComplete Exception1: " + ex4.Message, 5);
			DB.RecordException(ex4);
		}
	}

	protected void Core_ItemSelected(object sender, ItemSelectedEventArgs e)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		try
		{
			if (PointArrow != null && e.ItemGuid != 0)
			{
				((DisposableByRefObject)PointArrow).Dispose();
				PointArrow = null;
				LastSelected = 0;
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception23: " + ex.Message, 5);
			DB.RecordException(ex);
		}
		try
		{
			if (!UseTargetHUD)
			{
				return;
			}
			WorldObject val = Core.WorldFilter[e.ItemGuid];
			if (val == null || (int)val.ObjectClass != 24 || val.Id == Core.CharacterFilter.Id)
			{
				TargetHud.Visible = false;
				return;
			}
			target.Id = val.Id;
			target.Name = val.Name;
			InvalidateTargetVitals();
			if (DebuffTracker.ContainsKey(target.Id))
			{
				target.DebuffInfo = DebuffTracker[target.Id];
				DebugPrintString("Setting target Dbo - Name : Dbo.Name" + target.Name + " : " + DebuffTracker[target.Id].GetName(), 32, 0, 5);
			}
			else
			{
				target.DebuffInfo = null;
			}
			if (TargetHud != null)
			{
				TargetHud.Visible = true;
				if (TargetSurface != null)
				{
					RefreshVitalsOfCurrentTarget();
				}
			}
		}
		catch (Exception ex2)
		{
			DB.RecordException(ex2);
		}
	}

	protected void TrackerList_Click(object sender, int row, int col)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ResetAfkTimer();
			HudList val = (HudList)sender;
			if (col == 4)
			{
				val.RemoveRow(row);
				return;
			}
			int num = int.Parse(((HudStaticText)val[row][5]).Text);
			if (Core.Actions.IsValidObject(num))
			{
				CoreManager.Current.Actions.SelectItem(num);
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
				}
				if (UsePointer)
				{
					PointArrow = Core.D3DService.PointToObject(num, Color.Red.ToArgb());
					LastSelected = num;
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
			CoreManager.Current.Actions.AddChatText("TrackerList_Click Exception: " + ex.Message, 5);
		}
	}


	protected void MeleeList_Click(object sender, int row, int col)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		try
		{
			ResetAfkTimer();
			HudList val = (HudList)sender;

			// Get weapon ID from column 9 (hidden)
			int weaponId = int.Parse(((HudStaticText)val[row][9]).Text);

			// Column 3: BL (Blood Loather) button - Spell ID 4396
			if (col == 3)
			{
				if (Core.Actions.IsValidObject(weaponId))
				{
					Host.Actions.CastSpell(4396, weaponId);
				}
				return;
			}

			// Column 4: LB (Lure Blade) button - Spell ID 4411
			if (col == 4)
			{
				if (Core.Actions.IsValidObject(weaponId))
				{
					Host.Actions.CastSpell(4411, weaponId);
				}
				return;
			}

			// Column 8: Delete button
			if (col == 8)
			{
				val.RemoveRow(row);
				return;
			}

			// Any other column: Select the weapon
			if (Core.Actions.IsValidObject(weaponId))
			{
				CoreManager.Current.Actions.SelectItem(weaponId);
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
				}
				if (UsePointer)
				{
					PointArrow = Core.D3DService.PointToObject(weaponId, Color.Red.ToArgb());
					LastSelected = weaponId;
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
			CoreManager.Current.Actions.AddChatText("MeleeList_Click Exception: " + ex.Message, 5);
		}
	}

	protected void PkList_Click(object sender, int row, int col)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DebugLog($"PkList_Click called: row={row} col={col}");
			HudList val = (HudList)sender;
			DebugLog($"HudList sender is {(val != null ? "NOT NULL" : "NULL")}, RowCount={val?.RowCount ?? -1}");
			if (col == 3)
			{
				int num2 = int.Parse(((HudStaticText)val[row][18]).Text);
				if (Core.Actions.IsValidObject(num2))
				{
					WorldObject obj = Core.WorldFilter[num2];
					string name = obj.Name;

					// Get coordinates with location name
					CoordsObject coords = obj.Coordinates();
					string coordsWithLocation = LocationManager.FormatCoordinatesWithLocation(coords.NorthSouth, coords.EastWest);

					Host.Actions.InvokeChatParser("/a Focus Target " + name + " @ " + coordsWithLocation);
					Host.Actions.InvokeChatParser("/f Focus Target " + name + " @ " + coordsWithLocation);
				}
				return;
			}
			if (col == 4)
			{
				int num3 = int.Parse(((HudStaticText)val[row][18]).Text);
				if (Core.Actions.IsValidObject(num3))
				{
					int yieldSpellID = (YieldSpellID > 0) ? YieldSpellID : 280;
					Host.Actions.CastSpell(yieldSpellID, num3);
				}
				return;
			}
			if (col == 5)
			{
				// Lock button clicked
				DebugLog($"[Target Lock] Column 5 clicked, row={row}");
				int targetId = int.Parse(((HudStaticText)val[row][18]).Text);
				DebugLog($"[Target Lock] targetId={targetId}");
				if (Core.Actions.IsValidObject(targetId))
				{
					DebugLog($"[Target Lock] Valid object, AutoLockEnabled={AutoLockEnabled}, LockedTargetId={LockedTargetId}");
					if (AutoLockEnabled && LockedTargetId == targetId)
					{
						// Disable lock if clicking the same target
						AutoLockEnabled = false;
						LockedTargetId = 0;
						Host.Actions.AddChatText("[Auto-Lock] Lock released.", 5);
						DebugLog("[Target Lock] Lock released");
					}
					else
					{
						// Enable lock on this target
						AutoLockEnabled = true;
						LockedTargetId = targetId;
						LastSelected = targetId;
						Core.Actions.SelectItem(targetId);
						Host.Actions.AddChatText($"[Auto-Lock] Locked onto target ID: {targetId}", 5);
						DebugLog($"[Target Lock] Lock enabled, TargetLockedSoundEnabled={TargetLockedSoundEnabled}");

						// Play TargetLocked sound
						if (TargetLockedSoundEnabled)
						{
							DebugLog("[Target Lock] About to call PlayTargetLockSound()");
							PlayTargetLockSound();
						}
					}
					SaveUI();
				}
				else
				{
					DebugLog($"[Target Lock] Invalid object: {targetId}");
				}
				return;
			}
			if (col == 17)
			{
				val.RemoveRow(row);
				return;
			}
			int num = int.Parse(((HudStaticText)val[row][18]).Text);
			if (Core.Actions.IsValidObject(num))
			{
				CoreManager.Current.Actions.SelectItem(num);
				LastSelected = num;
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
				}
				if (UsePointer)
				{
					PointArrow = Core.D3DService.PointToObject(num, Color.Red.ToArgb());
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
			CoreManager.Current.Actions.AddChatText("PkList_Click Exception: " + ex.Message, 5);
		}
	}

	protected void DeathTimersList_Click(object sender, int row, int col)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HudList val = (HudList)sender;
		int key = int.Parse(((HudStaticText)val[row][5]).Text);
		DeathInfo deathInfo = DeathTimers[key];
		Host.Actions.AddChatText(deathInfo.DeathMessage, 5);
	}

	protected void GuildList_Click(object sender, int row, int col)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			HudList val = (HudList)sender;
			int num = int.Parse(((HudStaticText)val[row][7]).Text);
			switch (col)
			{
			case 6:
				val.RemoveRow(row);
				return;
			case 3:
				if (Core.CharacterFilter.IsSpellKnown(4310))
				{
					Host.Actions.CastSpell(4310, num);
				}
				else
				{
					Host.Actions.CastSpell(2072, num);
				}
				return;
			case 4:
				if (Core.CharacterFilter.IsSpellKnown(4320))
				{
					Host.Actions.CastSpell(4320, num);
				}
				else
				{
					Host.Actions.CastSpell(2082, num);
				}
				return;
			}
			if (Core.Actions.IsValidObject(num))
			{
				CoreManager.Current.Actions.SelectItem(num);
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
				}
				if (UsePointer)
				{
					PointArrow = Core.D3DService.PointToObject(num, Color.Red.ToArgb());
					LastSelected = num;
				}
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
			CoreManager.Current.Actions.AddChatText("GuildList_Click Exception: " + ex.Message, 5);
		}
	}

	protected void SettingList_Click(object sender, int row, int col)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (col == 3)
			{
				HudList val = (HudList)sender;
				int id = int.Parse(((HudStaticText)Form.SettingList[row][4]).Text);
				val.RemoveRow(row);
				DB.DeleteEntry(id);
				Refresh();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception25: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void OverrideTrustedList_Click(object sender, int row, int col)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		try
		{
			HudList val = (HudList)sender;
			if (col == 2)
			{
				string playerName = ((HudStaticText)val[row][0]).Text;
				val.RemoveRow(row);
				DB.DeleteTrustedPlayer(playerName);
				Host.Actions.AddChatText("Radar: Removed trusted player '" + playerName + "' from Override list", 5);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void OverrideLogBtn_Hit(object sender, EventArgs e)
	{
		try
		{
			string targetPlayer = Form.OverridePlayerTxt.Text.Trim();
			if (!string.IsNullOrEmpty(targetPlayer))
			{
				Host.Actions.InvokeChatParser("/t " + targetPlayer + ", /pkradar override logout");
				Host.Actions.AddChatText("Radar: Sent remote logout request to " + targetPlayer, 5);
				Form.OverridePlayerTxt.Text = "";
			}
			else
			{
				Host.Actions.AddChatText("Radar: Please enter a player name", 5);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void AddCustom_Hit(object sender, EventArgs e)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Entry entry = new Entry();
			string text = Form.CustomNameTxt.Text;
			string text2 = ((HudStaticText)Form.ObjClass[Form.ObjClass.Current]).Text;
			if (!string.IsNullOrEmpty(text) || !text2.Equals("Any", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.IsNullOrEmpty(text))
				{
					entry.Name = text;
				}
				else
				{
					entry.Name = string.Empty;
				}
				entry.ObjectClass = text2;
				entry.ExactMatch = Form.ExactChk.Checked;
				DB.AddEntry(entry);
				Host.Actions.AddChatText("MegaRadar Added: " + entry.Name + " " + entry.ObjectClass, 5);
				ReloadSetting();
				Rescan();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception26: " + ex.Message, 5);
			DB.RecordException(ex);
		}
		Form.CustomNameTxt.Text = string.Empty;
		Form.ObjClass.Current = 0;
		Form.ExactChk.Checked = false;
	}

	protected void AddSelected_Hit(object sender, EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int currentSelection = CoreManager.Current.Actions.CurrentSelection;
			if (currentSelection != 0)
			{
				WorldObject val = CoreManager.Current.WorldFilter[currentSelection];
				Entry obj = new Entry
				{
					Name = val.Name,
					ObjectClass = ((object)val.ObjectClass/*cast due to .constrained prefix*/).ToString(),
					ExactMatch = true
				};
				if (DB.AddEntry(obj) > 0)
				{
					Host.Actions.AddChatText("MegaRadar Added: " + val.Name, 5);
				}
				ReloadSetting();
				Rescan();
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception27: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void Rescan_Hit(object sender, EventArgs e)
	{
		Rescan();
		Host.Actions.AddChatText("MegaRadar Rescanned", 5);
	}

	private void Reload_Hit(object sender, EventArgs e)
	{
		ReloadSetting();
		Rescan();
		Host.Actions.AddChatText("MegaRadar Reloaded Setting", 5);
	}

	protected void VitalsTimer_Tick(object sender, EventArgs e)
	{
		if (UseTargetHUD)
		{
			RefreshVitalsOfCurrentTarget();
		}

		// Auto-lock target functionality
		if (AutoLockEnabled && LockedTargetId > 0)
		{
			try
			{
				// Check if locked target still exists and is valid
				if (Core.Actions.IsValidObject(LockedTargetId))
				{
					// Re-select the locked target to maintain lock
					Core.Actions.SelectItem(LockedTargetId);
				}
				else
				{
					// Target no longer valid, disable lock
					LockedTargetId = 0;
					AutoLockEnabled = false;
				}
			}
			catch
			{
				// If any error occurs, disable lock
				LockedTargetId = 0;
				AutoLockEnabled = false;
			}
		}
	}

	protected void Refresher_Tick(object sender, EventArgs e)
	{
		Refresh();
		PeriodicCheckTick++;

		// Update tracked player positions for portal tracking
		if (PortalTrackEnabled)
		{
			try
			{
				int playerCount = 0;
				foreach (WorldObject wo in Core.WorldFilter.GetByObjectClass(ObjectClass.Player))
				{
					if (wo.Id == Core.CharacterFilter.Id) continue; // Skip self

					if (!TrackedPlayers.ContainsKey(wo.Id))
					{
						TrackedPlayers[wo.Id] = new TrackedPlayer();
						DebugLog($"[Portal Track] Started tracking new player: {wo.Name} (ID:{wo.Id})");
					}

					TrackedPlayers[wo.Id].Name = wo.Name;
					TrackedPlayers[wo.Id].LastCoords = wo.Coordinates();
					TrackedPlayers[wo.Id].LastLandblock = wo.Values((LongValueKey)218103811, 0);  // Landblock key
					TrackedPlayers[wo.Id].MonarchId = wo.Values((LongValueKey)218103820, 0);
					TrackedPlayers[wo.Id].AllegianceId = wo.Values((LongValueKey)218103820, 0); // Using monarch as allegiance identifier
					// Try to read vitae (DoubleValueKey 25) - may not be visible for other players
					try
					{
						double vitaeValue = wo.Values((DoubleValueKey)25, 0.0);
						TrackedPlayers[wo.Id].Vitae = (int)(vitaeValue * 100); // Convert to percentage
					}
					catch
					{
						TrackedPlayers[wo.Id].Vitae = 0;
					}
					playerCount++;
				}
				if (PeriodicCheckTick % 10 == 0) // Log every 10 seconds
				{
					DebugLog($"[Portal Track] Tracking {playerCount} players");
				}
			}
			catch (Exception ex)
			{
				DebugLog($"[Portal Track] Exception in Refresher_Tick: {ex.Message}");
				DB.RecordException(ex);
			}
		}

		// Check for tier 3+ rares in inventory every tick (1 second)
		if (LogOnTier3Rare)
		{
			try
			{
				foreach (WorldObject item in Core.WorldFilter.GetInventory())
				{
					// Check if this is a tier 3+ rare we haven't seen before
					if (Tier3PlusRares.Contains(item.Type) && !SeenTier3Rares.Contains(item.Id))
					{
						SeenTier3Rares.Add(item.Id);
						Host.Actions.AddChatText("TIER 3+ RARE LOOTED: " + item.Name + " - Auto-logout initiated!", 5);
						UpdateWindowTitle("Logged due to tier 3+ rare (" + item.Name + ") at " + DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US")));
						DisableRelogger();
						Logout();
						return; // Exit immediately after logout
					}
				}
			}
			catch (Exception ex)
			{
				Host.Actions.AddChatText("Radar Exception in tier 3+ rare check: " + ex.Message, 5);
				DB.RecordException(ex);
			}
		}
		if (PeriodicCheckTick % 30 == 0)
		{
			if (LogOnVitae && Core.CharacterFilter.Vitae >= 15)
			{
				if (LogoutFlag)
				{
					UpdateWindowTitle($"Logged due to Vitae ({Core.CharacterFilter.Vitae}%) at {DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US"))}");
					DisableRelogger();
					Logout();
				}
				LogoutFlag = true;
			}
			int num = 0;
			if (LogOnLowComps && Relog)
			{
				foreach (WorldObject item in Core.WorldFilter.GetInventory())
				{
					if (item.Name == "Prismatic Taper")
					{
						num += item.Values((LongValueKey)218103814);
					}
				}
				DebugPrintString("Tapers : " + num, 128, 0, 5);
				if (num <= 50)
				{
					UpdateWindowTitle("Logged due to low comps at " + DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US")));
					DisableRelogger();
					Logout();
				}
			}
		}
		if (PeriodicCheckTick % 60 == 0 && Relog)
		{
			if (PeriodicMove)
			{
				ChatInterface.InvokeChatParser("/mt send msg a");
				ChatInterface.InvokeChatParser("/mt send msg d");
				ChatInterface.InvokeChatParser("/mt send msg x");
			}
			if (PeriodicFixBusy && PeriodicCheckTick % 180 == 0)
			{
				ChatInterface.InvokeChatParser("/fixbusy");
			}
			if (PeriodicSpin)
			{
				ChatInterface.InvokeChatParser("/mt send msg a");
				ChatInterface.InvokeChatParser("/mt send msg a");
				ChatInterface.InvokeChatParser("/mt send msg a");
				ChatInterface.InvokeChatParser("/mt send msg a");
			}
		}
		if (PeriodicCheckTick >= 180)
		{
			PeriodicCheckTick = 0;
		}
	}

	private void AddDeathTimer(DeathInfo DI)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		try
		{
			HudList deathTimersList = Form.DeathTimersList;
			bool flag = false;
			HudList.HudListRowAccessor val = null;
			Color white = Color.White;
			for (int i = 0; i < deathTimersList.RowCount; i++)
			{
				val = deathTimersList[i];
				HudStaticText val2 = (HudStaticText)val[5];
				if (Convert.ToInt32(val2.Text) == DI.ID)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			int num = 0;
			if (deathTimersList.RowCount > 0)
			{
				num = deathTimersList.RowCount;
				for (int j = 0; j < deathTimersList.RowCount; j++)
				{
					val = deathTimersList[j];
					HudStaticText val3 = (HudStaticText)val[1];
					if (val3.Text.Trim().CompareTo(DI.Name.Trim()) > 0)
					{
						num = j;
						break;
					}
				}
			}
			val = deathTimersList.InsertRow(num);
			double totalMinutes = (DateTime.Now - DI.DeathTime).TotalMinutes;
			double totalSeconds = (DateTime.Now - DI.DeathTime).TotalSeconds;
			int num2 = DeathTimerMinutes - (int)totalMinutes;
			int num3 = (DeathTimerMinutes * 60) - (int)totalSeconds;
			DebugPrintString("Adding DeathTimerList: " + DI.Name, 1, 0, 5);
			DebugPrintString("Adding DeathTimerList: " + num2.ToString("0") + ":" + (num3 % 60).ToString("00"), 1, 0, 5);
			((HudPictureBox)val[0]).Image = 4208;
			((HudStaticText)val[1]).Text = DI.Name;
			((HudStaticText)val[1]).TextColor = white;
			((HudStaticText)val[2]).Text = num2.ToString("0") + ":" + (num3 % 60).ToString("00");
			((HudStaticText)val[2]).TextColor = white;
			((HudStaticText)val[3]).Text = DI.killerName;
			((HudStaticText)val[3]).TextColor = white;
			((HudPictureBox)val[4]).Image = 100667896;
			((HudStaticText)val[5]).Text = DI.ID.ToString();
			((HudControl)(HudStaticText)val[5]).Visible = false;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("AddWorldObjectDefault Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void AddDeathTimerList(DeathInfo DI)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		try
		{
			HudList deathTimersList = Form.DeathTimersList;
			HudList.HudListRowAccessor val = null;
			Color white = Color.White;
			DebugPrintString("AddDeathTimerList: 3 ", 1, 0, 5);
			int num = 0;
			if (deathTimersList.RowCount > 0)
			{
				num = deathTimersList.RowCount;
				for (int i = 0; i < deathTimersList.RowCount; i++)
				{
					val = deathTimersList[i];
					HudStaticText val2 = (HudStaticText)val[1];
					if (val2.Text.Trim().CompareTo(DI.Name.Trim()) > 0)
					{
						num = i;
						break;
					}
				}
			}
			DebugPrintString("AddDeathTimerList: 4 ", 1, 0, 5);
			double totalMinutes = (DateTime.Now - DI.DeathTime).TotalMinutes;
			double totalSeconds = (DateTime.Now - DI.DeathTime).TotalSeconds;
			int num2 = ((DeathTimerMinutes * 60) - (int)totalSeconds) / 60;
			int num3 = ((DeathTimerMinutes * 60) - (int)totalSeconds) % 60;
			DebugPrintString("Adding DeathTimerList: " + DI.Name, 1, 0, 5);
			DebugPrintString("Adding DeathTimerList: " + num2.ToString("0") + ":" + num3.ToString("00"), 1, 0, 5);
			val = deathTimersList.InsertRow(num);
			((HudPictureBox)val[0]).Image = 4208;
			((HudStaticText)val[1]).Text = DI.Name;
			((HudStaticText)val[1]).TextColor = white;
			((HudStaticText)val[2]).Text = num2.ToString("0") + ":" + (num3 % 60).ToString("00");
			((HudStaticText)val[2]).TextColor = white;
			((HudStaticText)val[3]).Text = DI.killerName;
			((HudStaticText)val[3]).TextColor = white;
			((HudPictureBox)val[4]).Image = 4208;
			((HudStaticText)val[5]).Text = DI.ID.ToString();
			((HudControl)(HudStaticText)val[5]).Visible = false;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("AddWorldObjectDefault Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void UpdateDeathTimerRow(DeathInfo DI, HudList.HudListRowAccessor row, out bool delete)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			delete = false;
			HudList deathTimersList = Form.DeathTimersList;
			HudStaticText val = (HudStaticText)row[5];
			if (Convert.ToInt32(val.Text) == DI.ID)
			{
				double totalMinutes = (DateTime.Now - DI.DeathTime).TotalMinutes;
				double totalSeconds = (DateTime.Now - DI.DeathTime).TotalSeconds;
				int num = ((DeathTimerMinutes * 60) - (int)totalSeconds) / 60;
				int num2 = ((DeathTimerMinutes * 60) - (int)totalSeconds) % 60;
				int secondsRemaining = (DeathTimerMinutes * 60) - (int)totalSeconds;

				DebugLog($"[DeathTimer] Update DeathTimerList: {DI.Name}");
				DebugLog($"[DeathTimer] Time remaining: {num:0}:{num2:00}");

				// NPK Timer D3D Text Alerts
				try
				{
					DebugLog($"[NPK Alert] Checking alerts for {DI.Name} (ID: {DI.ID}), SecondsRemaining: {secondsRemaining}");

					// Alert at 10 seconds remaining
					if (secondsRemaining <= 10 && secondsRemaining > 0 && !NPKAlerted10Sec.Contains(DI.ID))
					{
						DebugLog($"[NPK Alert] Triggering 10-sec alert for {DI.Name}");
						NPKAlerted10Sec.Add(DI.ID);
					// Determine personalized message based on whether victim is current player
					int myCharId = Core.CharacterFilter.Id;
					bool isMe = (DI.ID == myCharId);
					string victimName = isMe ? "You" : DI.Name;
					string verb10 = isMe ? "will turn" : "turning";
					// Show D3D text using persistent field
						ShowNPKAlert10Sec(DI.ID, victimName, verb10, secondsRemaining);
			Host.Actions.AddChatText($"[NPK] {victimName} {verb10} RED in {secondsRemaining} seconds!", 6);
					}
					// Alert when timer expires (player is now PK again)
					else if (secondsRemaining <= 0 && !NPKAlerted0Sec.Contains(DI.ID))
					{
						DebugLog($"[NPK Alert] Triggering 0-sec alert for {DI.Name}");
						NPKAlerted0Sec.Add(DI.ID);
					// Determine personalized message for 0-sec alert
					int myCharId0 = Core.CharacterFilter.Id;
					bool isMe0 = (DI.ID == myCharId0);
					string victimName0 = isMe0 ? "You" : DI.Name;
					string verb0 = isMe0 ? "are" : "is";
					// Show D3D text above the player who is turning red
						ShowNPKAlert0Sec(DI.ID, victimName0, verb0);
			Host.Actions.AddChatText($"[NPK] {victimName0} {verb0} RED NOW!", 6);
					}
				}
				catch (Exception ex)
				{
					DebugLog($"[NPK Alert Error] {ex.Message}");
				}

				if (300.0 - totalSeconds <= 0.0)
				{
					DebugPrintString("RemoveDeathTimerRow for: " + DI.Name, 1, 0, 5);
					delete = true;
					// Clean up alert tracking when timer expires
					NPKAlerted10Sec.Remove(DI.ID);
					NPKAlerted0Sec.Remove(DI.ID);
				}
				((HudPictureBox)row[0]).Image = 4208;
                ((HudStaticText)row[1]).Text = DI.Name;
				((HudStaticText)row[2]).Text = num.ToString("0") + ":" + (num2 % 60).ToString("00");
				((HudStaticText)row[3]).Text = DI.killerName;
				((HudPictureBox)row[4]).Image = 4208;
                ((HudStaticText)row[5]).Text = DI.ID.ToString();
				((HudControl)(HudStaticText)row[5]).Visible = false;
			}
		}
		catch (Exception)
		{
			delete = false;
		}
	}

	private void RemoveDeathTimerRow(DeathInfo DI)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		try
		{
			HudList deathTimersList = Form.DeathTimersList;
			for (int i = 0; i < deathTimersList.RowCount; i++)
			{
				HudList.HudListRowAccessor val = deathTimersList[i];
				HudStaticText val2 = (HudStaticText)val[1];
				DebugPrintString("cell.Text: " + val2.Text, 1, 16, 5);
				if (val2.Text == DI.Name)
				{
					Form.DeathTimersList.RemoveRow(i);
					DeathTimers.Remove(DI.ID);
					DebugPrintString("3 Removing Death Timer for: " + DI.Name, 1, 16, 5);
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: RemoveDeathTimerRow: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void AddWorldObject(WorldObject obj, HudList hl, int format)
	{
		switch (format)
		{
		case 1:
			AddWorldObjectDefault(obj, hl);
			break;
		case 4:
			AddWorldObjectCorpseFormat(obj, hl);
			break;
		case 2:
			AddWorldObjectPkFormat(obj, hl);
			break;
		case 3:
			AddWorldObjectGuildFormat(obj, hl);
			break;
		}
	}

	private void AddWorldObjectDefault(WorldObject obj, HudList hl)
	{
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		try
		{
			bool flag = false;
			HudList.HudListRowAccessor val = null;
			Color textColor = Color.White;
			for (int i = 0; i < hl.RowCount; i++)
			{
				val = hl[i];
				HudStaticText val2 = (HudStaticText)val[5];
				if (Convert.ToInt32(val2.Text) == obj.Id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				UpdateWorldObject(obj, hl, 1);
				return;
			}
			CoordsObject val3 = obj.Coordinates();
			string text = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
			text = ((!(val3.EastWest >= 0.0)) ? (text + $"{val3.EastWest * -1.0:N1}" + "W") : (text + $"{val3.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
			int num = 0;
			if (hl.RowCount > 0)
			{
				num = hl.RowCount;
				for (int j = 0; j < hl.RowCount; j++)
				{
					val = hl[j];
					HudStaticText val4 = (HudStaticText)val[1];
					if (val4.Text.Trim().CompareTo(obj.Name.Trim()) > 0)
					{
						num = j;
						break;
					}
				}
			}
			try
			{
				if (((object)hl).Equals((object)Form.CorpseList))
				{
					textColor = ((!obj.Values((StringValueKey)16).Contains(Core.WorldFilter[Core.CharacterFilter.Id].Name)) ? Color.White : Color.Green);
				}
			}
			catch (Exception)
			{
			}
			val = hl.InsertRow(num);
			((HudPictureBox)val[0]).Image = obj.Icon;
			((HudStaticText)val[1]).Text = obj.Name;
			((HudStaticText)val[1]).TextColor = textColor;
			((HudStaticText)val[2]).Text = text;
			((HudStaticText)val[2]).TextColor = textColor;
			((HudStaticText)val[3]).Text = GetDistanceString(dist);
			((HudStaticText)val[3]).TextColor = textColor;
			((HudPictureBox)val[4]).Image = 100667896;
			((HudStaticText)val[5]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)val[5]).Visible = false;
			if (((object)hl).Equals((object)Form.DefinedList))
			{
				if (Init)
				{
					CoreManager.Current.Actions.AddChatText("Radar Detected: " + obj.Name, 5);
				}
				else
				{
					PreFound.Add("Radar Detected: " + obj.Name);
				}
				if (UseMarkers && !Shapes.ContainsKey(obj.Id))
				{
					D3DObj val5 = Core.D3DService.MarkObjectWithShape(obj.Id, (D3DShape)1, Color.LightGreen.ToArgb());
					val5.Scale(2f);
					val5.PBounce = 1f;
					val5.Autoscale = false;
					val5.HBounce = 1f;
					val5.Visible = true;
					Shapes.Add(obj.Id, val5);
				}
				if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
				{
					Beeper.Start();
					PlayDefinedSound();
				}
				if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
				{
					Beeper.Stop();
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("AddWorldObjectDefault Exception: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}

	private void AddWorldObjectCorpseFormat(WorldObject obj, HudList hl)
	{
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		try
		{
			bool flag = false;
			HudList.HudListRowAccessor val = null;
			Color textColor = Color.White;
			for (int i = 0; i < hl.RowCount; i++)
			{
				val = hl[i];
				HudStaticText val2 = (HudStaticText)val[5];
				if (Convert.ToInt32(val2.Text) == obj.Id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				UpdateWorldObject(obj, hl, 4);
				return;
			}
			CoordsObject val3 = obj.Coordinates();
			string text = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
			text = ((!(val3.EastWest >= 0.0)) ? (text + $"{val3.EastWest * -1.0:N1}" + "W") : (text + $"{val3.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
			int num = 0;
			if (hl.RowCount > 0)
			{
				num = hl.RowCount;
				for (int j = 0; j < hl.RowCount; j++)
				{
					val = hl[j];
					HudStaticText val4 = (HudStaticText)val[1];
					if (val4.Text.Trim().CompareTo(obj.Name.Trim()) > 0)
					{
						num = j;
						break;
					}
				}
			}
			try
			{
				textColor = ((!obj.Values((StringValueKey)16).Contains(Core.WorldFilter[Core.CharacterFilter.Id].Name)) ? Color.White : Color.Green);
			}
			catch (Exception)
			{
			}
			val = hl.InsertRow(num);
			((HudPictureBox)val[0]).Image = obj.Icon;
			((HudStaticText)val[1]).Text = obj.Name;
			((HudStaticText)val[1]).TextColor = textColor;
			((HudStaticText)val[2]).Text = text;
			((HudStaticText)val[2]).TextColor = textColor;
			((HudStaticText)val[3]).Text = GetDistanceString(dist);
			((HudStaticText)val[3]).TextColor = textColor;
			((HudPictureBox)val[4]).Image = 100667896;
			((HudStaticText)val[5]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)val[5]).Visible = false;
			if (((object)hl).Equals((object)Form.DefinedList))
			{
				if (Init)
				{
					CoreManager.Current.Actions.AddChatText("Radar Detected: " + obj.Name, 5);
				}
				else
				{
					PreFound.Add("Radar Detected: " + obj.Name);
				}
				if (UseMarkers && !Shapes.ContainsKey(obj.Id))
				{
					D3DObj val5 = Core.D3DService.MarkObjectWithShape(obj.Id, (D3DShape)1, Color.LightGreen.ToArgb());
					val5.Scale(2f);
					val5.PBounce = 1f;
					val5.Autoscale = false;
					val5.HBounce = 1f;
					val5.Visible = true;
					Shapes.Add(obj.Id, val5);
				}
				if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
				{
					Beeper.Start();
					PlayDefinedSound();
				}
				if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
				{
					Beeper.Stop();
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("AddWorldObjectDefault Exception: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}

	private void AddWorldObjectPkFormat(WorldObject obj, HudList hl)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		try
		{
			// Don't add the player to their own PK list
			if (obj.Id == Core.CharacterFilter.Id)
			{
				return;
			}
			bool flag = false;
			HudList.HudListRowAccessor val = null;
			for (int i = 0; i < hl.RowCount; i++)
			{
				val = hl[i];
				HudStaticText val2 = (HudStaticText)val[18];
				if (Convert.ToInt32(val2.Text) == obj.Id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				UpdateWorldObject(obj, hl, 2);
				return;
			}
			CoordsObject val3 = obj.Coordinates();
			string text = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
			text = ((!(val3.EastWest >= 0.0)) ? (text + $"{val3.EastWest * -1.0:N1}" + "W") : (text + $"{val3.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;

			int num = 0;
			if (hl.RowCount > 0)
			{
				num = hl.RowCount;
				for (int j = 0; j < hl.RowCount; j++)
				{
					val = hl[j];
					HudStaticText val4 = (HudStaticText)val[0];
					if (val4.Text.Trim().CompareTo(obj.Name.Trim()) > 0)
					{
						num = j;
						break;
					}
				}
			}
			val = hl.InsertRow(num);

			// Color code player names by distance
			// Red: closest (< 20), Orange: medium (20-50), Yellow: farther (> 50)
			Color textColor;
			if (dist < 20.0)
			{
				textColor = Color.Red;
			}
			else if (dist < 50.0)
			{
				textColor = Color.Orange;
			}
			else
			{
				textColor = Color.Yellow;
			}

			// PKLite behavior override removed to allow distance-based coloring
			// if (obj.Behavior == 60)
			// {
			// 	textColor = Color.Red;
			// }

			((HudStaticText)val[0]).Text = obj.Name;
			((HudStaticText)val[0]).TextColor = textColor;
			((HudStaticText)val[1]).Text = text;
			((HudStaticText)val[1]).TextColor = textColor;
			((HudStaticText)val[2]).Text = GetDistanceString(dist);
			((HudStaticText)val[2]).TextAlignment = (VVSWrite)4;
			((HudStaticText)val[2]).TextColor = textColor;
			((HudPictureBox)val[3]).Image = 100690426;
			((HudPictureBox)val[4]).Image = 100686671;
			((HudPictureBox)val[5]).Image = 100668284;
			SetDebuffIcons(obj, val);
			((HudPictureBox)val[17]).Image = 100667896;
			((HudStaticText)val[18]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)val[18]).Visible = false;
			if (gLoginPortalSpace && !gLoginComplete && (double)pkLogRange > GetDistanceFromMe(obj) && SameLandBlockAsMe(obj))
			{
				Logout(obj);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText($"AddWorldObjectPkFormat Exception: {ex.Message} | StackTrace: {ex.StackTrace}", 5);
			DB.RecordException(ex);
		}
	}

	private void AddWorldObjectGuildFormat(WorldObject obj, HudList hl)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = false;
			HudList.HudListRowAccessor val = null;
			for (int i = 0; i < hl.RowCount; i++)
			{
				val = hl[i];
				HudStaticText val2 = (HudStaticText)val[7];
				if (Convert.ToInt32(val2.Text) == obj.Id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				UpdateWorldObject(obj, hl, 3);
				return;
			}
			CoordsObject val3 = obj.Coordinates();
			string text = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
			text = ((!(val3.EastWest >= 0.0)) ? (text + $"{val3.EastWest * -1.0:N1}" + "W") : (text + $"{val3.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;

			int num = 0;
			if (hl.RowCount > 0)
			{
				num = hl.RowCount;
				for (int j = 0; j < hl.RowCount; j++)
				{
					val = hl[j];
					HudStaticText val4 = (HudStaticText)val[0];
					if (val4.Text.Trim().CompareTo(obj.Name.Trim()) > 0)
					{
						num = j;
						break;
					}
				}
			}
			val = hl.InsertRow(num);
			string text2 = obj.Name;
			if (text2 == "Plus Ev")
			{
				text2 = "<3<3 +Ev <3<3";
			}
			else if (text2 == "Minus Ev")
			{
				text2 = "<3<3 -Ev <3<3";
			}
			Color textColor = ((obj.Behavior == 60) ? Color.Green : ((!obj.LongKeys.Contains(134) || obj.Values((LongValueKey)134) != 4) ? Color.White : Color.Green));
			((HudStaticText)val[0]).Text = text2;
			((HudStaticText)val[0]).TextColor = textColor;
			((HudStaticText)val[1]).Text = text;
			((HudStaticText)val[1]).TextColor = textColor;
			((HudStaticText)val[2]).Text = GetDistanceString(dist);
			((HudStaticText)val[2]).TextAlignment = (VVSWrite)4;
			((HudStaticText)val[2]).TextColor = textColor;
			((HudPictureBox)val[3]).Image = 100670841;
			((HudPictureBox)val[4]).Image = 100670842;
			((HudPictureBox)val[6]).Image = 100667896;
			((HudStaticText)val[7]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)val[7]).Visible = false;
			if (((object)hl).Equals((object)Form.DefinedList))
			{
				if (Init)
				{
					CoreManager.Current.Actions.AddChatText("Radar Detected: " + obj.Name, 5);
				}
				else
				{
					PreFound.Add("Radar Detected: " + obj.Name);
				}
				if (UseMarkers && !Shapes.ContainsKey(obj.Id))
				{
					D3DObj val5 = Core.D3DService.MarkObjectWithShape(obj.Id, (D3DShape)1, Color.LightGreen.ToArgb());
					val5.Scale(2f);
					val5.PBounce = 1f;
					val5.Autoscale = false;
					val5.HBounce = 1f;
					val5.Visible = true;
					Shapes.Add(obj.Id, val5);
				}
				if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
				{
					Beeper.Start();
					PlayDefinedSound();
				}
				if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
				{
					Beeper.Stop();
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("AddWorldObjectGuildFormat Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

    private void AddWorldObjectMelee(WorldObject obj, HudList hl)
    {
        //IL_001a: Unknown result type (might be due to invalid IL or missing references)
        //IL_0021: Expected O, but got Unknown
        try
        {
            bool flag = false;
            HudList.HudListRowAccessor val = null;
            // Check if weapon is already in list
            for (int i = 0; i < hl.RowCount; i++)
            {
                val = hl[i];
                try
                {
                    HudStaticText val2 = (HudStaticText)val[9]; // ID is now column 9
                    if (Convert.ToInt32(val2.Text) == obj.Id)
                    {
                        flag = true;
                        break;
                    }
                }
                catch
                {
                    // Old row format or invalid column, skip it
                    continue;
                }
            }
            if (flag)
            {
                UpdateWorldObjectMelee(obj, hl);
                return;
            }

            // Get wielder name from Container property
            // Only add weapons wielded by players (ObjectClass 24)
            string wielderName = "Unknown";
            WorldObject wielderObj = null;
            try
            {
                if (obj.Container != 0)
                {
                    wielderObj = Core.WorldFilter[obj.Container];
                    if (wielderObj != null)
                    {
                        // Filter: Only track weapons wielded by players
                        if ((int)wielderObj.ObjectClass != 24)
                        {
                            return; // Not a player, don't add to list
                        }
                        wielderName = wielderObj.Name;
                    }
                }
            }
            catch { }

            // Get weapon coordinates
            CoordsObject val3 = obj.Coordinates();
            string coords = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
            coords = ((!(val3.EastWest >= 0.0)) ? (coords + $"{val3.EastWest * -1.0:N1}" + "W") : (coords + $"{val3.EastWest:N1}" + "E"));
            double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;

            // Insert row sorted by wielder name
            int num = 0;
            if (hl.RowCount > 0)
            {
                num = hl.RowCount;
                for (int j = 0; j < hl.RowCount; j++)
                {
                    val = hl[j];
                    HudStaticText val4 = (HudStaticText)val[0];
                    if (val4.Text.Trim().CompareTo(wielderName.Trim()) > 0)
                    {
                        num = j;
                        break;
                    }
                }
            }
            val = hl.InsertRow(num);

            // Column 0: Wielder Name
            ((HudStaticText)val[0]).Text = wielderName;
            ((HudStaticText)val[0]).TextColor = Color.White;

            // Column 1: Weapon Name
            ((HudStaticText)val[1]).Text = obj.Name;
            ((HudStaticText)val[1]).TextColor = Color.White;

            // Column 2: Spacer1 (empty)
            ((HudStaticText)val[2]).Text = "";

            // Column 3: BL (Blood Loather) button
            ((HudPictureBox)val[3]).Image = 100673987;

            // Column 4: LB (Lure Blade) button
            ((HudPictureBox)val[4]).Image = 100673985;

            // Column 5: Spacer2 (empty)
            ((HudStaticText)val[5]).Text = "";

            // Column 6: Coordinates
            ((HudStaticText)val[6]).Text = coords;
            ((HudStaticText)val[6]).TextColor = Color.White;

            // Column 7: Distance
            ((HudStaticText)val[7]).Text = GetDistanceString(dist);
            ((HudStaticText)val[7]).TextColor = Color.White;

            // Column 8: Delete button
            ((HudPictureBox)val[8]).Image = 100667896;

            // Column 9: Weapon ID (hidden)
            ((HudStaticText)val[9]).Text = obj.Id.ToString();
            ((HudControl)(HudStaticText)val[9]).Visible = false;
        }
        catch (Exception ex)
        {
            CoreManager.Current.Actions.AddChatText("AddWorldObjectMelee Exception: " + ex.Message, 5);
            DB.RecordException(ex);
        }
    }

    private void UpdateWorldObjectMelee(WorldObject obj, HudList hl)
    {
        try
        {
            for (int i = 0; i < hl.RowCount; i++)
            {
                HudList.HudListRowAccessor val = hl[i];
                try
                {
                    HudStaticText val2 = (HudStaticText)val[9]; // ID is now column 9
                    if (Convert.ToInt32(val2.Text) != obj.Id)
                    {
                        continue;
                    }
                }
                catch
                {
                    // Old row format or invalid column, skip it
                    continue;
                }

                {
                    // Check if weapon is still wielded by a player
                    // If not (dropped, picked up by NPC, etc.), remove from list
                    string wielderName = "Unknown";
                    bool isPlayerWielded = false;
                    try
                    {
                        if (obj.Container != 0)
                        {
                            WorldObject wielder = Core.WorldFilter[obj.Container];
                            if (wielder != null)
                            {
                                // Check if wielder is still a player
                                if ((int)wielder.ObjectClass == 24)
                                {
                                    wielderName = wielder.Name;
                                    isPlayerWielded = true;
                                }
                            }
                        }
                    }
                    catch { }

                    // If no longer wielded by a player, remove from list
                    if (!isPlayerWielded)
                    {
                        hl.RemoveRow(i);
                        break;
                    }

                    // Update coordinates and distance
                    CoordsObject val3 = obj.Coordinates();
                    string coords = ((!(val3.NorthSouth >= 0.0)) ? ($"{val3.NorthSouth * -1.0:N1}" + "S, ") : ($"{val3.NorthSouth:N1}" + "N, "));
                    coords = ((!(val3.EastWest >= 0.0)) ? (coords + $"{val3.EastWest * -1.0:N1}" + "W") : (coords + $"{val3.EastWest:N1}" + "E"));
                    double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;

                    ((HudStaticText)val[0]).Text = wielderName;
                    ((HudStaticText)val[1]).Text = obj.Name;
                    ((HudStaticText)val[6]).Text = coords; // Coords is now column 6
                    ((HudStaticText)val[7]).Text = GetDistanceString(dist); // Dist is now column 7
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            CoreManager.Current.Actions.AddChatText("UpdateWorldObjectMelee Exception: " + ex.Message, 5);
            DB.RecordException(ex);
        }
    }


    private void UpdateWorldObject(WorldObject obj, HudList hl, int format)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Invalid comparison between Unknown and I4
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Invalid comparison between Unknown and I4
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Invalid comparison between Unknown and I4
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Invalid comparison between Unknown and I4
		int num = format switch
		{
			1 => 5,
			2 => 18,
			3 => 9, // Melee format now uses column 9 for ID (was 7)
			_ => 5,
		};
		try
		{
			if (obj.Container != 0)
			{
				RemoveWorldObject(obj.Id, hl, format);
			}
			else
			{
				HudList.HudListRowAccessor val = null;
				for (int i = 0; i < hl.RowCount; i++)
				{
					val = hl[i];
					HudStaticText val2 = (HudStaticText)val[num];
					if (Convert.ToInt32(val2.Text) == obj.Id)
					{
						bool flag = false;
						if (!flag && ((object)hl).Equals((object)Form.DefinedList) && IsUserDefined(obj))
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.MonsterList) && (int)obj.ObjectClass == 5 && obj.Behavior != 67108884)
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.CorpseList) && (int)obj.ObjectClass == 27)
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.PortalList) && (int)obj.ObjectClass == 14)
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.NPCList) && (int)obj.ObjectClass == 37)
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.PkList) && (int)obj.ObjectClass == 24 && obj.Values((LongValueKey)218103820) != 1342177758 && obj.Values((LongValueKey)218103820) != 1342177426 && obj.Values((LongValueKey)218103820) != gMonarchId)
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.FriendList) && (int)obj.ObjectClass == 24 && obj.Id != Core.CharacterFilter.Id && (obj.Values((LongValueKey)218103820) == 1342177758 || obj.Values((LongValueKey)218103820) == 1342177426 || obj.Values((LongValueKey)218103820) == gMonarchId))
						{
							flag = true;
						}
						if (!flag && ((object)hl).Equals((object)Form.TestList0) && (int)obj.ObjectClass == 24 && obj.Values((LongValueKey)218103820) != 1342177758 && obj.Values((LongValueKey)218103820) != 1342177426 && obj.Values((LongValueKey)218103820) != gMonarchId)
						{
							flag = true;
						}
						if ((!flag && ((object)hl).Equals((object)Form.TestList1) && (int)obj.ObjectClass == 24 && obj.Id != Core.CharacterFilter.Id && obj.Values((LongValueKey)218103820) == 1342177758) || obj.Values((LongValueKey)218103820) == 1342177426 || obj.Values((LongValueKey)218103820) == gMonarchId)
						{
							flag = true;
						}
						if (flag)
						{
							UpdateRow(obj, val, format);
						}
						else
						{
							RemoveWorldObject(obj.Id, hl, format);
						}
					}
				}
			}
			if (Form != null && Form.DefinedList != null && Beeper != null)
			{
				if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
				{
					Beeper.Start();
					PlayDefinedSound();
				}
				if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
				{
					Beeper.Stop();
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText($"Radar Exception29: {ex.Message} | StackTrace: {ex.StackTrace}", 5);
			DB.RecordException(ex);
		}
	}

	private void RemoveWorldObject(int id, HudList hl, int format)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		int num = format switch
		{
			1 => 5,
			2 => 18,
			3 => 9, // Melee format now uses column 9 for ID (was 7)
			_ => 5,
		};
		try
		{
			HudList.HudListRowAccessor val = null;
			for (int num2 = hl.RowCount - 1; num2 >= 0; num2--)
			{
				val = hl[num2];
				try
				{
					HudStaticText val2 = (HudStaticText)val[num];
					// Safety check: ensure text is valid before parsing
					if (!string.IsNullOrEmpty(val2.Text) && int.TryParse(val2.Text, out int rowId) && rowId == id)
					{
						hl.RemoveRow(num2);
					}
				}
				catch
				{
					// Skip rows with invalid format instead of removing them
					// Only remove if it's the correct ID and correct column exists
					continue;
				}
			}
			if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
			{
				Beeper.Stop();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception30: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void UpdateRow(WorldObject obj, HudList.HudListRowAccessor row, int format)
	{
		switch (format)
		{
		case 1:
			UpdateRowDefault(obj, row);
			break;
		case 4:
			UpdateRowCorpseFormat(obj, row);
			break;
		case 2:
			UpdateRowPkFormat(obj, row);
			break;
		case 3:
			UpdateRowGuildFormat(obj, row);
			break;
		}
	}

	private void UpdateRowDefault(WorldObject obj, HudList.HudListRowAccessor row)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CoordsObject val = obj.Coordinates();
			string text = ((!(val.NorthSouth >= 0.0)) ? ($"{val.NorthSouth * -1.0:N1}" + "S, ") : ($"{val.NorthSouth:N1}" + "N, "));
			text = ((!(val.EastWest >= 0.0)) ? (text + $"{val.EastWest * -1.0:N1}" + "W") : (text + $"{val.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
			((HudPictureBox)row[0]).Image = obj.Icon;
			((HudStaticText)row[1]).Text = obj.Name;
			((HudStaticText)row[2]).Text = text;
			((HudStaticText)row[3]).Text = GetDistanceString(dist);
			((HudPictureBox)row[4]).Image = 100667896;
			((HudStaticText)row[5]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)row[5]).Visible = true;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception31: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void UpdateRowCorpseFormat(WorldObject obj, HudList.HudListRowAccessor row)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CoordsObject val = obj.Coordinates();
			Color color = ((HudStaticText)row[1]).TextColor;
			string text = ((!(val.NorthSouth >= 0.0)) ? ($"{val.NorthSouth * -1.0:N1}" + "S, ") : ($"{val.NorthSouth:N1}" + "N, "));
			text = ((!(val.EastWest >= 0.0)) ? (text + $"{val.EastWest * -1.0:N1}" + "W") : (text + $"{val.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
			try
			{
				if (color != Color.Red)
				{
					color = ((!obj.Values((StringValueKey)16).Contains(Core.WorldFilter[Core.CharacterFilter.Id].Name)) ? Color.White : Color.Green);
				}
			}
			catch (Exception)
			{
			}
			((HudPictureBox)row[0]).Image = obj.Icon;
			((HudStaticText)row[1]).Text = obj.Name;
			((HudStaticText)row[1]).TextColor = color;
			((HudStaticText)row[2]).Text = text;
			((HudStaticText)row[2]).TextColor = color;
			((HudStaticText)row[3]).Text = GetDistanceString(dist);
			((HudStaticText)row[3]).TextColor = color;
			((HudPictureBox)row[4]).Image = 100667896;
			((HudStaticText)row[5]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)row[5]).Visible = false;
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception31: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}

	private void UpdateRowPkFormat(WorldObject obj, HudList.HudListRowAccessor row)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CoordsObject val = obj.Coordinates();
			string text = ((!(val.NorthSouth >= 0.0)) ? ($"{val.NorthSouth * -1.0:N1}" + "S, ") : ($"{val.NorthSouth:N1}" + "N, "));
			text = ((!(val.EastWest >= 0.0)) ? (text + $"{val.EastWest * -1.0:N1}" + "W") : (text + $"{val.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;

			// Color code player names by distance
			// Red: closest (< 20), Orange: medium (20-50), Yellow: farther (> 50)
			Color textColor;
			if (dist < 20.0)
			{
				textColor = Color.Red;
			}
			else if (dist < 50.0)
			{
				textColor = Color.Orange;
			}
			else
			{
				textColor = Color.Yellow;
			}

			// PKLite behavior override removed to allow distance-based coloring
			// if (obj.Behavior == 60)
			// {
			// 	textColor = Color.Red;
			// }

			((HudStaticText)row[0]).Text = obj.Name;
			((HudStaticText)row[0]).TextColor = textColor;
			((HudStaticText)row[1]).Text = text;
			((HudStaticText)row[1]).TextColor = textColor;
			((HudStaticText)row[2]).Text = GetDistanceString(dist);
			((HudStaticText)row[2]).TextAlignment = (VVSWrite)4;
			((HudStaticText)row[2]).TextColor = textColor;
			((HudPictureBox)row[3]).Image = 100690426;
			((HudPictureBox)row[4]).Image = 100686671;
			((HudPictureBox)row[5]).Image = 100668284;
			SetDebuffIcons(obj, row);
			((HudPictureBox)row[17]).Image = 100667896;
			((HudControl)(HudPictureBox)row[17]).Visible = true;
			((HudStaticText)row[18]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)row[18]).Visible = false;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("UpdateRowPkFormat Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void UpdateRowGuildFormat(WorldObject obj, HudList.HudListRowAccessor row)
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CoordsObject val = obj.Coordinates();
			string text = ((!(val.NorthSouth >= 0.0)) ? ($"{val.NorthSouth * -1.0:N1}" + "S, ") : ($"{val.NorthSouth:N1}" + "N, "));
			text = ((!(val.EastWest >= 0.0)) ? (text + $"{val.EastWest * -1.0:N1}" + "W") : (text + $"{val.EastWest:N1}" + "E"));
			double dist = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
			string text2 = obj.Name;
			if (text2 == "Plus Ev")
			{
				text2 = "<3<3 +Ev <3<3";
			}
			else if (text2 == "Minus Ev")
			{
				text2 = "<3<3 -Ev <3<3";
			}
			Color textColor = ((obj.Behavior == 60) ? Color.Green : ((!obj.LongKeys.Contains(134) || obj.Values((LongValueKey)134) != 4) ? Color.White : Color.Green));
			((HudStaticText)row[0]).Text = text2;
			((HudStaticText)row[0]).TextColor = textColor;
			((HudStaticText)row[1]).Text = text;
			((HudStaticText)row[1]).TextColor = textColor;
			((HudStaticText)row[2]).Text = GetDistanceString(dist);
			((HudStaticText)row[2]).TextAlignment = (VVSWrite)4;
			((HudStaticText)row[2]).TextColor = textColor;
			((HudPictureBox)row[3]).Image = 100670841;
			((HudPictureBox)row[4]).Image = 100670842;
			// row[5] is TextColumn (Filler), not IconColumn - don't set Image
			((HudPictureBox)row[6]).Image = 100667896;
			((HudStaticText)row[7]).Text = obj.Id.ToString();
			((HudControl)(HudStaticText)row[7]).Visible = false;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("UpdateRowGuildFormat: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private bool IsUserDefined(WorldObject obj)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (obj.Container != 0)
		{
			return false;
		}
		try
		{
			Entry[] entries = Entries;
			foreach (Entry entry in entries)
			{
				if (!string.IsNullOrEmpty(entry.Name))
				{
					flag = (entry.ExactMatch ? ((!string.IsNullOrEmpty(entry.ObjectClass) && !entry.ObjectClass.Equals("Any", StringComparison.OrdinalIgnoreCase)) ? (obj.Name.Equals(entry.Name) && ((object)obj.ObjectClass/*cast due to .constrained prefix*/).ToString() == entry.ObjectClass) : obj.Name.Equals(entry.Name)) : ((!string.IsNullOrEmpty(entry.ObjectClass) && !entry.ObjectClass.Equals("Any", StringComparison.OrdinalIgnoreCase)) ? (obj.Name.ToLower().Contains(entry.Name.ToLower()) && ((object)obj.ObjectClass/*cast due to .constrained prefix*/).ToString() == entry.ObjectClass) : obj.Name.ToLower().Contains(entry.Name.ToLower())));
				}
				else if (!string.IsNullOrEmpty(entry.ObjectClass) && !entry.ObjectClass.Equals("Any", StringComparison.OrdinalIgnoreCase))
				{
					flag = ((object)obj.ObjectClass/*cast due to .constrained prefix*/).ToString() == entry.ObjectClass;
				}
				if (flag)
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception32: " + ex.Message, 5);
			DB.RecordException(ex);
		}
		return flag;
	}

	private void ReloadSetting()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Form.SettingList.ClearRows();
			Entries = DB.GetEntries();
			Entry[] entries = Entries;
			foreach (Entry entry in entries)
			{
				HudList.HudListRowAccessor val = Form.SettingList.AddRow();
				((HudStaticText)val[0]).Text = (string.IsNullOrEmpty(entry.Name) ? "Any" : entry.Name);
				((HudStaticText)val[1]).Text = (string.IsNullOrEmpty(entry.ObjectClass) ? "Any" : entry.ObjectClass);
				((HudStaticText)val[2]).Text = (entry.ExactMatch ? "E" : string.Empty);
				((HudPictureBox)val[3]).Image = 100667896;
				((HudStaticText)val[4]).Text = entry.ID.ToString();
				((HudControl)(HudStaticText)val[4]).Visible = false;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception33: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void Refresh()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Invalid comparison between Unknown and I4
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Invalid comparison between Unknown and I4
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected O, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Invalid comparison between Unknown and I4
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected O, but got Unknown
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Invalid comparison between Unknown and I4
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Expected O, but got Unknown
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Invalid comparison between Unknown and I4
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Expected O, but got Unknown
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Invalid comparison between Unknown and I4
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Expected O, but got Unknown
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Expected O, but got Unknown
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Invalid comparison between Unknown and I4
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Invalid comparison between Unknown and I4
		try
		{
			try
			{
				Form.SetCoordinates(CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id].Coordinates().ToString("F"));
			}
			catch (Exception)
			{
			}
			HudList.HudListRowAccessor val = null;
			try
			{
				for (int i = 0; i < Form.DeathTimersList.RowCount; i++)
				{
					bool delete = true;
					val = Form.DeathTimersList[i];
					HudStaticText val2 = (HudStaticText)val[5];
					int key = Convert.ToInt32(val2.Text);
					DeathInfo deathInfo = new DeathInfo();
					if (DeathTimers.ContainsKey(key))
					{
						deathInfo = DeathTimers[key];
						DebugPrintString("Update DeathTimerList for: " + deathInfo.Name, 1, 0, 5);
						UpdateDeathTimerRow(deathInfo, val, out delete);
					}
					if (delete)
					{
						Form.DeathTimersList.RemoveRow(i);
						DeathTimers.Remove(deathInfo.ID);
					}
				}
			}
			catch (Exception ex2)
			{
				CoreManager.Current.Actions.AddChatText("Radar Exception: Refreshing Death Timer List: " + ex2.Message, 5);
			}
			for (int j = 0; j < Form.DefinedList.RowCount; j++)
			{
				bool flag = true;
				val = Form.DefinedList[j];
				HudStaticText val3 = (HudStaticText)val[5];
				int num = Convert.ToInt32(val3.Text);
				if (Core.Actions.IsValidObject(num))
				{
					WorldObject obj = Core.WorldFilter[num];
					if (IsUserDefined(obj))
					{
						UpdateRow(obj, val, 1);
						flag = false;
					}
				}
				if (flag)
				{
					Form.DefinedList.RemoveRow(j);
					if (Shapes.ContainsKey(num))
					{
						((DisposableByRefObject)Shapes[num]).Dispose();
						Shapes.Remove(num);
					}
				}
			}
			for (int k = 0; k < Form.MonsterList.RowCount; k++)
			{
				bool flag2 = true;
				val = Form.MonsterList[k];
				HudStaticText val4 = (HudStaticText)val[5];
				int num2 = Convert.ToInt32(val4.Text);
				if (Core.Actions.IsValidObject(num2))
				{
					WorldObject val5 = Core.WorldFilter[num2];
					if ((int)val5.ObjectClass == 5 && val5.Behavior != 67108884)
					{
						UpdateRow(val5, val, 1);
						flag2 = false;
					}
				}
				if (flag2)
				{
					Form.MonsterList.RemoveRow(k);
				}
			}
			for (int l = 0; l < Form.CorpseList.RowCount; l++)
			{
				bool flag3 = true;
				val = Form.CorpseList[l];
				HudStaticText val6 = (HudStaticText)val[5];
				int num3 = Convert.ToInt32(val6.Text);
				if (Core.Actions.IsValidObject(num3))
				{
					WorldObject val7 = Core.WorldFilter[num3];
					if ((int)val7.ObjectClass == 27)
					{
						UpdateRow(val7, val, 4);
						flag3 = false;
					}
				}
				if (flag3)
				{
					Form.CorpseList.RemoveRow(l);
				}
			}
			for (int m = 0; m < Form.PortalList.RowCount; m++)
			{
				bool flag4 = true;
				val = Form.PortalList[m];
				HudStaticText val8 = (HudStaticText)val[5];
				int num4 = Convert.ToInt32(val8.Text);
				if (Core.Actions.IsValidObject(num4))
				{
					WorldObject val9 = Core.WorldFilter[num4];
					if ((int)val9.ObjectClass == 14)
					{
						UpdateRow(val9, val, 1);
						flag4 = false;
					}
				}
				if (flag4)
				{
					Form.PortalList.RemoveRow(m);
				}
			}
			for (int n = 0; n < Form.NPCList.RowCount; n++)
			{
				bool flag5 = true;
				val = Form.NPCList[n];
				HudStaticText val10 = (HudStaticText)val[5];
				int num5 = Convert.ToInt32(val10.Text);
				if (Core.Actions.IsValidObject(num5))
				{
					WorldObject val11 = Core.WorldFilter[num5];
					if ((int)val11.ObjectClass == 37)
					{
						UpdateRow(val11, val, 1);
						flag5 = false;
					}
				}
				if (flag5)
				{
					Form.NPCList.RemoveRow(n);
				}
			}
			for (int num6 = 0; num6 < Form.PkList.RowCount; num6++)
			{
				bool flag6 = true;
				val = Form.PkList[num6];
				HudStaticText val12 = (HudStaticText)val[18];
				int num7 = Convert.ToInt32(val12.Text);
				if (Core.Actions.IsValidObject(num7))
				{
					WorldObject val13 = Core.WorldFilter[num7];
					CharacterFilter characterFilter = Core.CharacterFilter;
					if ((int)val13.ObjectClass == 24)
					{
						UpdateRow(val13, val, 2);
						flag6 = false;
					}
				}
				if (flag6)
				{
					Form.PkList.RemoveRow(num6);
				}
			}
			for (int num8 = 0; num8 < Form.FriendList.RowCount; num8++)
			{
				bool flag7 = true;
				val = Form.FriendList[num8];
				HudStaticText val14 = (HudStaticText)val[7];
				int num9 = Convert.ToInt32(val14.Text);
				if (Core.Actions.IsValidObject(num9))
				{
					WorldObject val15 = Core.WorldFilter[num9];
					CharacterFilter characterFilter2 = Core.CharacterFilter;
					if ((int)val15.ObjectClass == 24)
					{
						UpdateRow(val15, val, 3);
						flag7 = false;
					}
				}
				if (flag7)
				{
					Form.FriendList.RemoveRow(num8);
				}
			}
			for (int num10 = 0; num10 < Form.TestList0.RowCount; num10++)
			{
				bool flag8 = true;
				val = Form.TestList0[num10];
				HudStaticText val16 = (HudStaticText)val[18];
				int num11 = Convert.ToInt32(val16.Text);
				if (Core.Actions.IsValidObject(num11))
				{
					WorldObject val17 = Core.WorldFilter[num11];
					CharacterFilter characterFilter3 = Core.CharacterFilter;
					if (gLoginPortalSpace && !gLoginComplete && (double)pkLogRange > GetDistanceFromMe(val17, use3d: true) && SameLandBlockAsMe(val17))
					{
						Logout(val17);
					}
					double distanceFromMe = GetDistanceFromMe(val17, use3d: true);
					if (distanceFromMe < (double)pkLogRange && (Relog || PkLog) && SameLandBlockAsMe(val17))
					{
						Logout(val17);
					}
					if ((int)val17.ObjectClass == 24)
					{
						UpdateRow(val17, val, 2);
						flag8 = false;
					}
				}
				if (flag8)
				{
					Form.TestList0.RemoveRow(num10);
				}
			}
			for (int num12 = 0; num12 < Form.TestList1.RowCount; num12++)
			{
				bool flag9 = true;
				val = Form.TestList1[num12];
				HudStaticText val18 = (HudStaticText)val[7];
				int num13 = Convert.ToInt32(val18.Text);
				if (Core.Actions.IsValidObject(num13))
				{
					WorldObject val19 = Core.WorldFilter[num13];
					CharacterFilter characterFilter4 = Core.CharacterFilter;
					if ((int)val19.ObjectClass == 24)
					{
						UpdateRow(val19, val, 3);
						flag9 = false;
					}
				}
				if (flag9)
				{
					Form.TestList1.RemoveRow(num12);
				}
			}
			Form.SetNumberOfEnemies(Form.TestList0.RowCount);
			Form.SetNumberOfFriends(Form.TestList1.RowCount + 1);
			NumberOfEnemies = Form.TestList0.RowCount;
			NumberOfFriends = Form.TestList1.RowCount;
			try
			{
				foreach (int key2 in DebuffTracker.Keys)
				{
					DebuffedObject debuffedObject = DebuffTracker[key2];
					debuffedObject.RefreshDebuffTimers();
					if (debuffedObject.NumberOfDebuffsChanged())
					{
						DebugPrintString("NumberOfDebuffsChanged True", 4, 2, 5);
						DeleteFloatingIcon(debuffedObject, deleteAll: true);
						DrawFloatingIcons(debuffedObject);
					}
					if (!debuffedObject.AnyDebuffActive())
					{
						DebugPrintString("DebuffTracker removing" + debuffedObject.GetId(), 4, 2, 5);
						DebuffTracker.Remove(key2);
					}
				}
			}
			catch (Exception ex3)
			{
				DebugPrintString("DbufTracker " + ex3.Message, 4, 0, 5);
			}
			List<int> list = new List<int>();
			foreach (int key3 in Shapes.Keys)
			{
				list.Add(key3);
			}
			foreach (int item in list)
			{
				if (!Core.Actions.IsValidObject(item) || !IsUserDefined(Core.WorldFilter[item]))
				{
					Shapes.Remove(item);
				}
			}
			if (LastSelected != 0 && !Core.Actions.IsValidObject(LastSelected))
			{
				if (PointArrow != null)
				{
					((DisposableByRefObject)PointArrow).Dispose();
					PointArrow = null;
				}
				LastSelected = 0;
			}
			if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
			{
				Beeper.Start();
				PlayDefinedSound();
			}
			if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
			{
				Beeper.Stop();
			}
		}
		catch (Exception ex4)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception34: " + ex4.Message, 5);
			DB.RecordException(ex4);
		}
	}

	private void ClearPkLists()
	{
		try
		{
			Form.TestList0.ClearRows();
			Form.TestList1.ClearRows();
			Form.PkList.ClearRows();
			Form.FriendList.ClearRows();
		}
		catch (Exception)
		{
		}
	}

	private void Rescan()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Invalid comparison between Unknown and I4
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Invalid comparison between Unknown and I4
		try
		{
			ClearPkLists();
			foreach (WorldObject item in Core.WorldFilter.GetAll())
			{
				if (IsUserDefined(item))
				{
					AddWorldObject(item, Form.DefinedList, 1);
				}
				if ((int)item.ObjectClass == 5 && item.Behavior != 67108884)
				{
					AddWorldObject(item, Form.MonsterList, 1);
				}
				if ((int)item.ObjectClass == 27)
				{
					AddWorldObject(item, Form.CorpseList, 4);
				}
				if ((int)item.ObjectClass == 14)
				{
					AddWorldObject(item, Form.PortalList, 1);
				}
				if ((int)item.ObjectClass == 37)
				{
					AddWorldObject(item, Form.NPCList, 1);
				}
				if ((int)item.ObjectClass == 24 && item.Values((LongValueKey)218103820) != 1342177758 && item.Values((LongValueKey)218103820) != 1342177426 && item.Values((LongValueKey)218103820) != gMonarchId)
				{
					AddWorldObject(item, Form.PkList, 2);
				}
				if ((int)item.ObjectClass == 24 && item.Id != Core.CharacterFilter.Id && (item.Values((LongValueKey)218103820) == 1342177758 || item.Values((LongValueKey)218103820) == 1342177426 || item.Values((LongValueKey)218103820) == gMonarchId))
				{
					AddWorldObject(item, Form.FriendList, 3);
				}
				if ((int)item.ObjectClass == 24 && item.Values((LongValueKey)218103820) != 1342177758 && item.Values((LongValueKey)218103820) != 1342177426 && item.Values((LongValueKey)218103820) != gMonarchId)
				{
					AddWorldObject(item, Form.TestList0, 2);
				}
				if ((int)item.ObjectClass == 24 && item.Id != Core.CharacterFilter.Id && (item.Values((LongValueKey)218103820) == 1342177758 || item.Values((LongValueKey)218103820) == 1342177426 || item.Values((LongValueKey)218103820) == gMonarchId))
				{
					AddWorldObject(item, Form.TestList1, 3);
				}
			}
			if (Form.DefinedList.RowCount > 0 && UseAlerts && !Beeper.Enabled)
			{
				Beeper.Start();
				PlayDefinedSound();
			}
			if (Form.DefinedList.RowCount == 0 && Beeper.Enabled)
			{
				Beeper.Stop();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception35: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private bool IsOnPkList(WorldObject obj)
	{
		bool result = false;
		Entry[] array = gPks;
		foreach (Entry entry in array)
		{
			if (entry.Name.Trim() == obj.Name.Trim())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool IsOnFriendList(WorldObject obj)
	{
		bool result = false;
		Entry[] array = gFriends;
		foreach (Entry entry in array)
		{
			if (entry.Name.Trim() == obj.Name.Trim())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void Logout(WorldObject obj)
	{
		if (!IsOnFriendList(obj) && (obj.Values((LongValueKey)218103820) != 1342177758 || obj.Values((LongValueKey)218103820) != 1342177426 || obj.Values((LongValueKey)218103820) != gMonarchId || obj.Values((StringValueKey)1) != "Winguyen"))
		{
			LastLoggedByPlayerName = obj.Name;
			Host.Actions.AddChatText("MegaRadar Logging you out from : " + obj.Name + GetDistanceFromMe(obj), 5);
			Logout();
			if ((!gLoginComplete && !holdingWindow) || (obj.Id == Core.CharacterFilter.Id && !holdingWindow))
			{
				StayInPortalSpace();
			}
		}
	}

	private void StayInPortalSpace()
	{
		holdingWindow = true;
		GeneralTimer.Interval = 3000;
		GeneralTimer.Start();
	}

	private void Logout()
	{
		if (!LoggingOut)
		{
			Host.Actions.Logout();
			LoggingOut = true;
		}
		if (!LogoutTimer.Enabled)
		{
			LogoutTimer.Start();
		}
	}

	private void DelayedLogout(int sec)
	{
		Host.Actions.Logout();
		if (!LogoutTimer.Enabled)
		{
			LogoutTimer.Start();
		}
	}

	private bool SameLandBlockAsMe(WorldObject obj)
	{
		bool flag = true;
		string text = obj.Values((LongValueKey)218103811).ToString("X8");
		string text2 = Core.WorldFilter[Core.CharacterFilter.Id].Values((LongValueKey)218103811).ToString("X8");
		text = text.Substring(0, 4);
		text2 = text2.Substring(0, 4);
		flag = text.Equals(text2);
		if (gOutside)
		{
			flag = true;
		}
		return flag;
	}

	private double GetDistanceFromMe(WorldObject obj)
	{
		double num = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id) * 240.0;
		if (num == 0.0)
		{
			num = pkLogRange + 1;
		}
		return num;
	}

	private double GetDistanceFromMe(WorldObject obj, bool use3d)
	{
		double num = CoreManager.Current.WorldFilter.Distance(obj.Id, CoreManager.Current.CharacterFilter.Id, use3d) * 240.0;
		if (num == 0.0)
		{
			num = pkLogRange + 1;
		}
		return num;
	}

	private string GetPlayerName(WorldObject obj)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		string result = "";
		if ((int)obj.ObjectClass == 24)
		{
			result = Core.WorldFilter[obj.Id].Name;
		}
		return result;
	}

	private void PlayEnemySound()
	{
		EnemySound.Play();
	}

	private void PlayDefinedSound()
	{
		DefinedSound.Play();
	}

    private void PlayTugakSound()
    {
        try
        {
            DebugLog("PlayTugakSound() called");
            if (TugakSound != null)
            {
                TugakSound.Play();
                DebugLog("TugakSound.Play() completed");
            }
            else
            {
                DebugLog("TugakSound is NULL!");
            }
        }
        catch (Exception ex)
        {
            DebugLog($"PlayTugakSound() ERROR: {ex.Message}");
        }
    }

    private void PlayTargetLockSound()
    {
        try
        {
            DebugLog("PlayTargetLockSound() called");
            if (TargetLockedSound != null)
            {
                TargetLockedSound.Play();
                DebugLog("TargetLockedSound.Play() completed");
            }
            else
            {
                DebugLog("TargetLockedSound is NULL!");
            }
        }
        catch (Exception ex)
        {
            DebugLog($"PlayTargetLockSound() ERROR: {ex.Message}");
        }
    }

    private void PlayWarSound()
    {
        try
        {
            DebugLog("PlayWarSound() called");
            if (WarDetectSound != null)
            {
                WarDetectSound.Play();
                DebugLog("WarDetectSound.Play() completed");
            }
            else
            {
                DebugLog("WarDetectSound is NULL!");
            }
        }
        catch (Exception ex)
        {
            DebugLog($"PlayWarSound() ERROR: {ex.Message}");
        }
    }

    // ===== CHEATCENTRAL ACHIEVEMENT SYSTEM =====

    private void TriggerAchievement(int optionNumber, string achievementName, string description)
    {
        try
        {
            // Only trigger when checkbox is being CHECKED (not unchecked)
            HudCheckBox checkbox = GetCheckboxByNumber(optionNumber);
            if (checkbox == null || !checkbox.Checked)
                return;

            // Play achievement sound
            if (AchievementSound != null)
            {
                AchievementSound.Play();
            }

            // Show D3D text above player's head
            ShowAchievementD3DText($"Achievement Unlocked: {achievementName}");

            // Show purple chat message with description
            Host.Actions.AddChatText($"[Achievement Unlocked] {achievementName}", 13); // Purple color code
            Host.Actions.AddChatText($"   {description}", 13);

            // Schedule auto-uncheck after 2 seconds
            ScheduleCheckboxUncheck(optionNumber, checkbox);
        }
        catch (Exception ex)
        {
            DebugLog($"Error triggering achievement {optionNumber}: {ex.Message}");
        }
    }

    private HudCheckBox GetCheckboxByNumber(int optionNumber)
    {
        return optionNumber switch
        {
            1 => Form.Option1,
            2 => Form.Option2,
            3 => Form.Option3,
            4 => Form.Option4,
            5 => Form.Option5,
            6 => Form.Option6,
            7 => Form.Option7,
            8 => Form.Option8,
            9 => Form.Option9,
            10 => Form.Option10,
            11 => Form.Option11,
            12 => Form.Option12,
            13 => Form.Option13,
            14 => Form.Option14,
            15 => Form.Option15,
            16 => Form.Option16,
            17 => Form.Option17,
            18 => Form.Option18,
            19 => Form.Option19,
            20 => Form.Option20,
            21 => Form.Option21,
            _ => null
        };
    }

    private void ShowAchievementD3DText(string message)
    {
        try
        {
            // Remove any existing achievement text
            RemoveAchievementText();

            // Create new D3D text above player's head (gold/yellow color)
            int playerId = Core.CharacterFilter.Id;
            AchievementText = Core.D3DService.MarkObjectWith3DText(playerId, message, "Times New Roman", Color.Gold.ToArgb());
            AchievementText.Scale(0.5f);  // Large and noticeable
            AchievementText.Anchor(playerId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(playerId) + 0.3f);
            AchievementText.ScaleZ = 0.5f;
            AchievementText.OrientToCamera(true);

            // Schedule removal after 3 seconds
            if (AchievementRemoveTimer != null)
            {
                AchievementRemoveTimer.Dispose();
            }

            AchievementRemoveTimer = new System.Threading.Timer((state) =>
            {
                try
                {
                    RemoveAchievementText();
                }
                catch { }
            }, null, 3000, System.Threading.Timeout.Infinite);
        }
        catch (Exception ex)
        {
            DebugLog($"Error showing achievement D3D text: {ex.Message}");
        }
    }

    private void RemoveAchievementText()
    {
        try
        {
            if (AchievementText != null)
            {
                ((DisposableByRefObject)AchievementText).Dispose();
                AchievementText = null;
            }

            if (AchievementRemoveTimer != null)
            {
                AchievementRemoveTimer.Dispose();
                AchievementRemoveTimer = null;
            }
        }
        catch (Exception ex)
        {
            DebugLog($"Error removing achievement text: {ex.Message}");
        }
    }

    private void ScheduleCheckboxUncheck(int optionNumber, HudCheckBox checkbox)
    {
        try
        {
            // Cancel existing timer for this checkbox if any
            if (CheatCheckboxTimers.ContainsKey(optionNumber))
            {
                CheatCheckboxTimers[optionNumber].Dispose();
                CheatCheckboxTimers.Remove(optionNumber);
            }

            // Schedule uncheck after 2 seconds
            System.Threading.Timer timer = new System.Threading.Timer((state) =>
            {
                try
                {
                    // Uncheck the checkbox
                    checkbox.Checked = false;

                    // Clean up timer
                    if (CheatCheckboxTimers.ContainsKey(optionNumber))
                    {
                        CheatCheckboxTimers[optionNumber].Dispose();
                        CheatCheckboxTimers.Remove(optionNumber);
                    }
                }
                catch { }
            }, null, 2000, System.Threading.Timeout.Infinite);

            CheatCheckboxTimers[optionNumber] = timer;
        }
        catch (Exception ex)
        {
            DebugLog($"Error scheduling checkbox uncheck: {ex.Message}");
        }
    }

    protected void AddEnemyToList(string name)
	{
		try
		{
			Entry entry = new Entry();
			entry.Name = name;
			entry.ObjectClass = "Player";
			entry.ExactMatch = Form.ExactChk.Checked;
			DB.AddEnemy(entry);
			Host.Actions.AddChatText("MegaRadar Enemy Added: " + entry.Name + " " + entry.ObjectClass, 5);
			gPks = DB.GetEnemies();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception26: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void RemoveEnemyFromList(int id)
	{
		DB.DeleteEnemy(id);
		gPks = DB.GetEnemies();
	}

	protected void AddFriendToList(string name)
	{
		try
		{
			Entry entry = new Entry();
			entry.Name = name;
			entry.ObjectClass = "Player";
			entry.ExactMatch = Form.ExactChk.Checked;
			DB.AddFriend(entry);
			Host.Actions.AddChatText("MegaRadar Friend Added: " + entry.Name + " " + entry.ObjectClass, 5);
			gFriends = DB.GetFriends();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception26: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void RemoveFriendFromList(int id)
	{
		DB.DeleteFriend(id);
		gFriends = DB.GetFriends();
	}

	protected void AddTrustedPlayerToOverrideList(string name)
	{
		try
		{
			//Host.Actions.AddChatText("Radar Debug: AddTrustedPlayerToOverrideList called with name: '" + name + "'", 5);
			Entry entry = new Entry();
			entry.Name = name;
			entry.DateAdded = DateTime.Now.ToString("MM/dd/yyyy");
			int result = DB.AddTrustedPlayer(entry);
			//Host.Actions.AddChatText("Radar Debug: DB.AddTrustedPlayer returned: " + result, 5);
			UpdateOverrideTrustedListUI();
			//Host.Actions.AddChatText("Radar Debug: UpdateOverrideTrustedListUI completed", 5);
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception in AddTrustedPlayerToOverrideList: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void RemoveTrustedPlayerFromOverrideList(string name)
	{
		try
		{
			DB.DeleteTrustedPlayer(name);
			UpdateOverrideTrustedListUI();
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	protected void UpdateOverrideTrustedListUI()
	{
		try
		{
			//Host.Actions.AddChatText("Radar Debug: UpdateOverrideTrustedListUI starting", 5);
			if (Form == null)
			{
				//Host.Actions.AddChatText("Radar Debug: Form is NULL!", 5);
				return;
			}
			if (Form.OverrideTrustedList == null)
			{
				//Host.Actions.AddChatText("Radar Debug: Form.OverrideTrustedList is NULL!", 5);
				return;
			}
			Form.OverrideTrustedList.ClearRows();
			//Host.Actions.AddChatText("Radar Debug: Cleared rows", 5);
			Entry[] trustedPlayers = DB.GetTrustedPlayers();
			//Host.Actions.AddChatText("Radar Debug: Got " + trustedPlayers.Length + " trusted players from DB", 5);
			foreach (Entry player in trustedPlayers)
			{
				//Host.Actions.AddChatText("Radar Debug: Adding row for player: '" + player.Name + "'", 5);
				HudList.HudListRowAccessor row = Form.OverrideTrustedList.AddRow();
				((HudStaticText)row[0]).Text = player.Name;
				((HudStaticText)row[1]).Text = player.DateAdded;
				((HudPictureBox)row[2]).Image = 100667896;
				//Host.Actions.AddChatText("Radar Debug: Row added successfully", 5);
			}
			//Host.Actions.AddChatText("Radar Debug: UpdateOverrideTrustedListUI finished", 5);
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception in UpdateOverrideTrustedListUI: " + ex.Message, 5);
			Host.Actions.AddChatText("Radar Exception StackTrace: " + ex.StackTrace, 5);
			DB.RecordException(ex);
		}
	}

	private string GetDistanceString(double dist)
	{
		string result = $"{dist:N1}";
		if (dist > 1000.0)
		{
			result = "FAR";
		}
		return result;
	}

	private void SpellCast(object sender, SpellCastEventArgs e)
	{
		DebugPrintString("SpellCast Event!", 1, 0, 5);
	}

	private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e)
	{
		try
		{
			if (e == null || e.Message == null)
			{
				return;
			}
			switch (e.Message.Type)
			{
			case 414:
			{
				int num = ((MessageStruct)e.Message).Value<int>("killed");
				int num2 = ((MessageStruct)e.Message).Value<int>("killer");
				string text = ((MessageStruct)e.Message).Value<string>("text");
				DebugPrintString("Player Kill Detected! ", 1, 0, 5);
				DebugPrintString("Killer = " + num2, 1, 0, 5);
				DebugPrintString("Killed = " + num, 1, 0, 5);
				DebugPrintString("Kill Message = " + text, 1, 0, 5);

				// Cancel PK Tag timers when someone dies
				// Cancel Offensive timer if you killed someone (they're now NPK, recall status irrelevant)
				if (OffensiveTagTimers.ContainsKey(num))
				{
					OffensiveTagTimers[num].Dispose();
					OffensiveTagTimers.Remove(num);
					DebugLog($"[PK Tag] Cancelled offensive timer for killed player (ID: {num})");
				}

				// Cancel Defensive timer if YOU died (you're now NPK, recall status irrelevant)
				if (num == Core.CharacterFilter.Id && DefensiveTagTimer != null)
				{
					DefensiveTagTimer.Dispose();
					DefensiveTagTimer = null;
					DebugLog("[PK Tag] Cancelled defensive timer because you died");
				}
				if (DeathTimers.Keys.Contains(num))
				{
					DeathTimers[num].DeathTime = DateTime.Now;
				}
				else
				{
					DeathInfo deathInfo = new DeathInfo();
					deathInfo.DeathTime = DateTime.Now;
					deathInfo.ID = num;

					// Try to get name from WorldFilter first
					try
					{
						WorldObject victim = Core.WorldFilter[num];
						if (victim != null && !string.IsNullOrEmpty(victim.Name))
						{
							deathInfo.Name = victim.Name;
						}
						else
						{
							deathInfo.Name = "unknown";
						}
					}
					catch
					{
						deathInfo.Name = "unknown";
					}

					deathInfo.DeathMessage = text;
					deathInfo.killerID = num2;
					parseDeathMessage(deathInfo);
					DebugPrintString("DI.ID" + deathInfo.ID, 1, 0, 5);
					DebugPrintString("DI.Name" + deathInfo.Name.ToString(), 1, 0, 5);
					DebugPrintString("Adding Death to Death Timers." + deathInfo.DeathTime.ToString(), 1, 0, 5);
					DebugPrintString("Adding Death to Death Timers." + text, 1, 0, 5);
					DeathTimers.Add(num, deathInfo);
					AddDeathTimer(deathInfo);
				}
				if (num == Core.CharacterFilter.Id)
				{
					DebugPrintString("You were Killed by " + Core.WorldFilter[num2].Name, 1, 2, 5);
					DeathAnnoucement(num2);
				}
				break;
			}
			case 63308:
				AnimationDetection(e);
				break;
			case 699:
				SpellCasting(e);
				break;
			case 63317:
				ApplyEffect(e);
				break;
			case 63408:
				if (((MessageStruct)e.Message).Value<int>("event") == 201)
				{
					DebugPrintString("GameEventMessage: IdentifyObject", 64, 0, 5);
					UpdateTargetVitals(e);
				}
			else if (((MessageStruct)e.Message).Value<int>("event") == 706) // MagicUpdateEnchantment
				{
					HandleEnchantmentUpdate(e);
				}
				break;
			case 63301: // 0xF745 - ObjectCreate (spell projectiles)
				HandleObjectCreate(e);
				break;
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Exception Message 1 " + ex.Message, 5);
		}
	}

	private void HandleObjectCreate(NetworkMessageEventArgs e)
	{
		// Message 63301 (ObjectCreate) fires when spell projectiles are created
		// This happens 1-2 seconds after spell cast begins, so too late for early warning
		// Keeping method for future use (could identify exact spell ID from projectile)
	}

	private void SpellCasting(NetworkMessageEventArgs e)
	{
		try
		{
			if (((MessageStruct)e.Message).Value<int>("type") == 17)
			{
				string spellWords = ((MessageStruct)e.Message).Value<string>("text");
				string casterName = ((MessageStruct)e.Message).Value<string>("SenderName");
				int targetId = ((MessageStruct)e.Message).Value<int>("target");

				DebugPrintString(spellWords, 4, 2, 5);
				DebugPrintString("SenderName " + casterName, 4, 2, 5);
				DebugPrintString("target " + targetId, 4, 2, 5);

				// War detection - track spell words cast by other players
				if (WarDetectEnabled)
				{
					if (casterName != Core.CharacterFilter.Name && !string.IsNullOrEmpty(spellWords))
					{
						bool wasAlreadyAlerted = false;

						// Track this spell cast for animation correlation
						if (recentSpellCasts.ContainsKey(casterName))
						{
							// Check if animation detection already alerted for THIS spell (within 1 second)
							double timeSinceLastCast = (DateTime.Now - recentSpellCasts[casterName].CastTime).TotalSeconds;
							if (timeSinceLastCast <= 1.0 && recentSpellCasts[casterName].AlertedAlready)
							{
								wasAlreadyAlerted = true;
							}

							recentSpellCasts[casterName] = new SpellCastInfo
							{
								SpellWords = spellWords,
								CastTime = DateTime.Now,
								AlertedAlready = wasAlreadyAlerted  // Only preserve if it's the same spell
							};
						}
						else
						{
							recentSpellCasts.Add(casterName, new SpellCastInfo
							{
								SpellWords = spellWords,
								CastTime = DateTime.Now,
								AlertedAlready = false
							});
						}

						// If animation already detected this cast, show spell name and trigger visuals
						if (wasAlreadyAlerted)
						{
							// Get spell name from spell words
							string spellName = WarSpellDetector.GetSpellNameFromWords(spellWords);

							if (!string.IsNullOrEmpty(spellName))
							{
								// Filter out Blade Blast/Raven's Fury from chat alerts (Tugak detection handles it)
								if (!spellName.Contains("Blade Blast") && !spellName.Contains("Raven"))
								{
									Host.Actions.AddChatText($"[SPELL DETECTED] {casterName} is casting {spellName} at you!", 5);
									}
							}
						}

						// Trigger Tugak visual if it's Tugak Quati (works for both targeted and ring spells)
						if (TugakDetectEnabled && spellWords == "Tugak Quati")
						{
							WorldObjectCollection casterCol = Core.WorldFilter.GetByName(casterName);
							if (casterCol != null && casterCol.Count > 0)
							{
								WorldObject caster = casterCol.First;
								if (caster != null && (int)caster.ObjectClass == 24)
								{
									DisplayTugakVisual(caster, spellWords);
								}
							}
						}

						// Clean up old entries (older than 5 seconds)
						var oldEntries = recentSpellCasts.Where(kvp => (DateTime.Now - kvp.Value.CastTime).TotalSeconds > 5).Select(kvp => kvp.Key).ToList();
						foreach (var key in oldEntries)
						{
							recentSpellCasts.Remove(key);
						}
					}
				}

				InterpretSpellWords(spellWords);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Exception Message 2 " + ex.Message, 5);
		}
	}

	private void AnimationDetection(NetworkMessageEventArgs e)
	{
		try
		{
			if (!WarDetectEnabled) return;

			// Use Defiance's approach: Access message fields directly instead of parsing raw bytes
			int characterGuid = e.Message.Value<int>("object");
			int targetGuid = e.Message.Value<int>("target");
			short targetStance = e.Message.Value<short>("stance");
			byte animationType = e.Message.Value<byte>("animation_type");

			// Spell detection: 100% accurate target-based detection (like Defiance)
			// Only alerts when: targetGuid == MyID && stance == 73 (magic) && animationType == 8 (turning to target)
			// This detects when players turn to cast at you (zero false positives)
			if (targetGuid == Core.CharacterFilter.Id && targetStance == 73 && animationType == 8)
			{
				if (Core.Actions.IsValidObject(characterGuid))
				{
					WorldObject caster = Core.WorldFilter[characterGuid];
					if (caster != null && caster.ObjectClass == ObjectClass.Player && caster.Name != Core.CharacterFilter.Name)
					{
						string casterName = caster.Name;

						// Display D3D popup text above player's own head (bright red, fully opaque)
						// Spell words arrive in chat AFTER the animation message
						DrawFloatingStringOnObject(Core.CharacterFilter.Id, $"Incoming Attack from {casterName}", Color.Red.ToArgb());

						// Track spell alert to suppress physical attack alerts (spell hits use same verbs)
						if (recentSpellAlerts.ContainsKey(casterName))
							recentSpellAlerts[casterName] = DateTime.Now;
						else
							recentSpellAlerts.Add(casterName, DateTime.Now);

						// Store this detection to correlate with spell words later (for spell name alert + Tugak visual)
						if (!recentSpellCasts.ContainsKey(casterName))
						{
							recentSpellCasts[casterName] = new SpellCastInfo { CastTime = DateTime.Now, SpellWords = "", AlertedAlready = true };
						}
						else
						{
							recentSpellCasts[casterName].CastTime = DateTime.Now;  // Update cast time for new spell
						recentSpellCasts[casterName].AlertedAlready = true;
						}
					}
				}
			}

			// Physical attack detection via animations doesn't work - CommandCount is always 0
			// The server doesn't broadcast attack commands to other clients, only stances
			// We'll rely on reactive combat log detection instead
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("AnimationDetection Exception: " + ex.Message, 5);
		}
	}

	private void ApplyEffect(NetworkMessageEventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		try
		{
			int effect = ((MessageStruct)e.Message).Value<int>("effect");
			int num = ((MessageStruct)e.Message).Value<int>("object");
			if ((int)Core.WorldFilter[num].ObjectClass == 24 && num != Core.CharacterFilter.Id && (Core.WorldFilter[num].Values((LongValueKey)218103820) != 1342177758 || Core.WorldFilter[num].Values((LongValueKey)218103820) != 1342177426 || Core.WorldFilter[num].Values((LongValueKey)218103820) != gMonarchId))
			{
				InterpretEffects(effect, Core.WorldFilter[num]);
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("Exception Message 3 " + ex.Message, 4, 0, 5);
		}
	}

	private int InterpretSpellWords(string spellwords)
	{
		int result = 0;
		switch (spellwords)
		{
		case "Cruath Qualoi":
			result = 50;
			DebugPrintString("Acid Vuln", 4, 2, 5);
			break;
		case "Cruath Quaguz":
			result = 48;
			DebugPrintString("Blade Vuln", 4, 2, 5);
			break;
		case "Cruath Quareth":
			result = 56;
			DebugPrintString("Bludg Vuln", 4, 2, 5);
			break;
		case "Cruath Quavik":
			result = 52;
			DebugPrintString("Frost Vuln", 4, 2, 5);
			break;
		case "Cruath Quatak":
			result = 44;
			DebugPrintString("Fire Vuln", 4, 2, 5);
			break;
		case "Cruath Quafeth":
			result = 54;
			DebugPrintString("Lightning Vuln", 4, 2, 5);
			break;
		case "Cruath Quaril":
			result = 46;
			DebugPrintString("Pierce Vuln", 4, 2, 5);
			break;
		case "Cruath Quasith":
			result = 56;
			DebugPrintString("Imperil", 4, 2, 5);
			break;
		case "Equin Ozael":
			result = 23;
			DebugPrintString("Vulnerability", 4, 2, 5);
			break;
		case "Equin Cavik":
			result = 9;
			DebugPrintString("Coordination Debuff", 4, 2, 5);
			break;
		case "Equin Caja":
			result = 13;
			DebugPrintString("Quickness Debuff", 4, 2, 5);
			break;
		}
		return result;
	}

	private int InterpretEffects(int effect, WorldObject obj)
	{
		if (DefinedDebuff(effect))
		{
			CreateDebuffedObject(obj.Id, effect);
		}
		switch (effect)
		{
		case 50:
			DebugPrintString("Acid Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 48:
			DebugPrintString("Blade Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 56:
			DebugPrintString("Imp or Bludg Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 52:
			DebugPrintString("Frost Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 44:
			DebugPrintString("Fire Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 54:
			DebugPrintString("Lightning Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 46:
			DebugPrintString("Pierce Vuln cast on " + obj.Name, 4, 2, 5);
			break;
		case 23:
			DebugPrintString("Vulnerability cast on " + obj.Name, 4, 2, 5);
			break;
		case 9:
			DebugPrintString("Coordination Debuff cast on " + obj.Name, 4, 2, 5);
			break;
		case 13:
			DebugPrintString("Quickness Debuff cast on " + obj.Name, 4, 2, 5);
			break;
		}
		return effect;
	}

	private void CreateDebuffedObject(int obj_id, int effect)
	{
		bool flag = false;
		DebuffedObject debuffedObject = null;
		foreach (int key in DebuffTracker.Keys)
		{
			DebuffedObject debuffedObject2 = DebuffTracker[key];
			if (debuffedObject2.GetId() == obj_id)
			{
				flag = true;
				debuffedObject = debuffedObject2;
				break;
			}
		}
		if (!flag)
		{
			DebugPrintString("Creating new DebuffedObject", 4, 2, 5);
			debuffedObject = new DebuffedObject(obj_id, Core.WorldFilter[obj_id].Name, effect);
			DebuffTracker.Add(obj_id, debuffedObject);
		}
		else
		{
			DebugPrintString("Editing DebuffedObject" + debuffedObject.GetId(), 4, 2, 5);
			debuffedObject.DebuffLanded(effect);
		}
	}

	private bool DefinedDebuff(int effect)
	{
		bool flag = false;
		return effect switch
		{
			50 => true, 
			48 => true, 
			56 => true, 
			52 => true, 
			44 => true, 
			54 => true, 
			46 => true, 
			23 => true, 
			9 => true, 
			13 => true, 
			_ => false, 
		};
	}

	private void SetDebuffIcons(WorldObject obj, HudList.HudListRowAccessor row)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		uint num = 0u;
		DebuffedObject debuffedObject = null;
		if (DebuffTracker.ContainsKey(obj.Id))
		{
			DebuffedObject debuffedObject2 = DebuffTracker[obj.Id];
			num = debuffedObject2.GetActiveDebuffs();
			debuffedObject = debuffedObject2;
			if (UseDebuffIcons && debuffedObject != null && debuffedObject.NumberOfDebuffsChanged())
			{
				DebugPrintString("dbo.NumberOfDebuffsChanged() true", 4, 2, 5);
				DeleteFloatingIcon(debuffedObject, deleteAll: true);
				DebugPrintString("Old Icons Cleared ", 4, 0, 5);
				DrawFloatingIcons(debuffedObject);
				DebugPrintString("New Icons Set ", 4, 0, 5);
				DebugPrintString(debuffedObject.GetNumberActiveDebuff() + " expected debuffs", 4, 2, 5);
			}
			if ((num & 1) == 1)
			{
				((HudPictureBox)row[6]).Image = 100686629;
			}
			else
			{
				((HudPictureBox)row[6]).Image = 100692970;
			}
			if ((num & 2) == 2)
			{
				((HudPictureBox)row[7]).Image = 100686625;
			}
			else
			{
				((HudPictureBox)row[7]).Image = 100692970;
			}
			if ((num & 4) == 4)
			{
				((HudPictureBox)row[8]).Image = 100686683;
			}
			else
			{
				((HudPictureBox)row[8]).Image = 100692970;
			}
			if ((num & 8) == 8)
			{
				((HudPictureBox)row[9]).Image = 100686637;
			}
			else
			{
				((HudPictureBox)row[9]).Image = 100692970;
			}
			if ((num & 0x10) == 16)
			{
				((HudPictureBox)row[10]).Image = 100686654;
			}
			else
			{
				((HudPictureBox)row[10]).Image = 100692970;
			}
			if ((num & 0x20) == 32)
			{
				((HudPictureBox)row[11]).Image = 100686649;
			}
			else
			{
				((HudPictureBox)row[11]).Image = 100692970;
			}
			if ((num & 0x40) == 64)
			{
				((HudPictureBox)row[12]).Image = 100686667;
			}
			else
			{
				((HudPictureBox)row[12]).Image = 100692970;
			}
			if ((num & 0x80) == 128)
			{
				((HudPictureBox)row[13]).Image = 100686678;
			}
			else
			{
				((HudPictureBox)row[13]).Image = 100692970;
			}
			if ((num & 0x100) == 256)
			{
				((HudPictureBox)row[14]).Image = 100686675;
			}
			else
			{
				((HudPictureBox)row[14]).Image = 100692970;
			}
			if ((num & 0x200) == 512)
			{
				((HudPictureBox)row[15]).Image = 100686641;
			}
			else
			{
				((HudPictureBox)row[15]).Image = 100692970;
			}
			if ((num & 0x400) == 1024)
			{
				((HudPictureBox)row[16]).Image = 100686680;
			}
			else
			{
				((HudPictureBox)row[16]).Image = 100692970;
			}
		}
	}

	private void DrawFloatingIcon(WorldObject obj, int orbit_position, int row, int icon, int drawing_debuff)
	{
		try
		{
			DebugPrintString(GetPlayerName(obj) + " drawing - " + orbit_position + " " + row, 32, 0, 5);
			if (orbit_position > 7)
			{
				orbit_position = 7;
			}
			float[] array = new float[8]
			{
				Drawing.ORBIT0,
				Drawing.ORBIT1,
				Drawing.ORBIT2,
				Drawing.ORBIT3,
				Drawing.ORBIT4,
				Drawing.ORBIT5,
				Drawing.ORBIT6,
				Drawing.ORBIT7
			};
			if (Core.Actions.IsValidObject(obj.Id))
			{
				float num = Host.Actions.Underlying.ObjectHeight(obj.Id) + (float)row * Drawing.ROW_OFFSET;
				D3DObj val = Core.D3DService.MarkObjectWithIcon(obj.Id, icon);
				val.Scale(Drawing.ICON_SIZE);
				val.Anchor(obj.Id, 0.2f, 0f, 0f, num);
				val.PBounce = 0f;
				val.Autoscale = false;
				val.HBounce = 0f;
				val.OrientToCamera(true);
				val.POrbit = Drawing.ORBIT_SPEED;
				val.ROrbit = Drawing.ORBIT_RADIUS;
				val.AnimationPhaseOffset = array[orbit_position];
				val.Visible = true;
				if (!Debuffs[drawing_debuff].ContainsKey(obj.Id))
				{
					DebugPrintString("Adding Key : DebuffCode " + obj.Id + ":" + drawing_debuff, 32, 0, 5);
					Debuffs[drawing_debuff].Add(obj.Id, val);
				}
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("DrawFloatingIcon exception " + ex.Message, 32, 2, 5);
		}
	}

	private void DeleteFloatingIcon(DebuffedObject dbo, bool deleteAll)
	{
		try
		{
			uint activeDebuffs = dbo.GetActiveDebuffs();
			if (!UseDebuffIcons || deleteAll)
			{
				activeDebuffs = ~activeDebuffs;
			}
			if (!deleteAll)
			{
				return;
			}
			if (Debuffs[Drawing.IMPERIL].Count > 0)
			{
				foreach (int item in Debuffs[Drawing.IMPERIL].Keys.ToList())
				{
					if (item == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id IMPERIL : " + item, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.IMPERIL][item]).Dispose();
						Debuffs[Drawing.IMPERIL].Remove(item);
					}
				}
			}
			if (Debuffs[Drawing.ACID].Count > 0)
			{
				foreach (int item2 in Debuffs[Drawing.ACID].Keys.ToList())
				{
					if (item2 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id ACID : " + item2, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.ACID][item2]).Dispose();
						Debuffs[Drawing.ACID].Remove(item2);
					}
				}
			}
			if (Debuffs[Drawing.BLADE].Count > 0)
			{
				foreach (int item3 in Debuffs[Drawing.BLADE].Keys.ToList())
				{
					if (item3 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id BLADE : " + item3, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.BLADE][item3]).Dispose();
						Debuffs[Drawing.BLADE].Remove(item3);
					}
				}
			}
			if (Debuffs[Drawing.BLUDGEON].Count > 0)
			{
				foreach (int item4 in Debuffs[Drawing.BLUDGEON].Keys.ToList())
				{
					if (item4 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id BLUDGEON : " + item4, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.BLUDGEON][item4]).Dispose();
						Debuffs[Drawing.BLUDGEON].Remove(item4);
					}
				}
			}
			if (Debuffs[Drawing.COLD].Count > 0)
			{
				foreach (int item5 in Debuffs[Drawing.COLD].Keys.ToList())
				{
					if (item5 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id COLD : " + item5, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.COLD][item5]).Dispose();
						Debuffs[Drawing.COLD].Remove(item5);
					}
				}
			}
			if (Debuffs[Drawing.FIRE].Count > 0)
			{
				foreach (int item6 in Debuffs[Drawing.FIRE].Keys.ToList())
				{
					if (item6 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id FIRE : " + item6, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.FIRE][item6]).Dispose();
						Debuffs[Drawing.FIRE].Remove(item6);
					}
				}
			}
			if (Debuffs[Drawing.LIGHTNING].Count > 0)
			{
				foreach (int item7 in Debuffs[Drawing.LIGHTNING].Keys.ToList())
				{
					if (item7 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id LIGHTNING : " + item7, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.LIGHTNING][item7]).Dispose();
						Debuffs[Drawing.LIGHTNING].Remove(item7);
					}
				}
			}
			if (Debuffs[Drawing.PIERCE].Count > 0)
			{
				foreach (int item8 in Debuffs[Drawing.PIERCE].Keys.ToList())
				{
					if (item8 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id PIERCE : " + item8, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.PIERCE][item8]).Dispose();
						Debuffs[Drawing.PIERCE].Remove(item8);
					}
				}
			}
			if (Debuffs[Drawing.VULNERABILITY].Count > 0)
			{
				foreach (int item9 in Debuffs[Drawing.VULNERABILITY].Keys.ToList())
				{
					if (item9 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id VULNERABILITY : " + item9, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.VULNERABILITY][item9]).Dispose();
						Debuffs[Drawing.VULNERABILITY].Remove(item9);
					}
				}
			}
			if (Debuffs[Drawing.COORDINATION].Count > 0)
			{
				foreach (int item10 in Debuffs[Drawing.COORDINATION].Keys.ToList())
				{
					if (item10 == dbo.GetId())
					{
						DebugPrintString("deleting -  debuff : id COORDINATION : " + item10, 32, 0, 5);
						((DisposableByRefObject)Debuffs[Drawing.COORDINATION][item10]).Dispose();
						Debuffs[Drawing.COORDINATION].Remove(item10);
					}
				}
			}
			if (Debuffs[Drawing.QUICKNESS].Count <= 0)
			{
				return;
			}
			foreach (int item11 in Debuffs[Drawing.QUICKNESS].Keys.ToList())
			{
				if (item11 == dbo.GetId())
				{
					DebugPrintString("deleting -  debuff : id QUICKNESS : " + item11, 32, 0, 5);
					((DisposableByRefObject)Debuffs[Drawing.QUICKNESS][item11]).Dispose();
					Debuffs[Drawing.QUICKNESS].Remove(item11);
				}
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("DeleteFloatingIcon exception " + ex.Message, 32, 0, 5);
		}
	}

	private void DeleteAllFloatingIcons()
	{
		int num = 0;
		if (((ulong)num & 1uL) != 1)
		{
			List<int> list = new List<int>();
			foreach (int key in Debuffs[Drawing.IMPERIL].Keys)
			{
				list.Add(key);
			}
			foreach (int item in list)
			{
				DebugPrintString("deleting ALL -  debuff : id IMPERIL : " + item, 32, 0, 5);
				((DisposableByRefObject)Debuffs[Drawing.IMPERIL][item]).Dispose();
				Debuffs[Drawing.IMPERIL].Remove(item);
			}
		}
		if (((ulong)num & 2uL) != 2)
		{
			List<int> list2 = new List<int>();
			foreach (int key2 in Debuffs[Drawing.ACID].Keys)
			{
				list2.Add(key2);
			}
			foreach (int item2 in list2)
			{
				((DisposableByRefObject)Debuffs[Drawing.ACID][item2]).Dispose();
				Debuffs[Drawing.ACID].Remove(item2);
			}
		}
		if (((ulong)num & 4uL) != 4)
		{
			List<int> list3 = new List<int>();
			foreach (int key3 in Debuffs[Drawing.BLADE].Keys)
			{
				list3.Add(key3);
			}
			foreach (int item3 in list3)
			{
				((DisposableByRefObject)Debuffs[Drawing.BLADE][item3]).Dispose();
				Debuffs[Drawing.BLADE].Remove(item3);
			}
		}
		if (((ulong)num & 8uL) != 8)
		{
			List<int> list4 = new List<int>();
			foreach (int key4 in Debuffs[Drawing.BLUDGEON].Keys)
			{
				list4.Add(key4);
			}
			foreach (int item4 in list4)
			{
				((DisposableByRefObject)Debuffs[Drawing.BLUDGEON][item4]).Dispose();
				Debuffs[Drawing.BLUDGEON].Remove(item4);
			}
		}
		if (((ulong)num & 0x10uL) != 16)
		{
			List<int> list5 = new List<int>();
			foreach (int key5 in Debuffs[Drawing.COLD].Keys)
			{
				list5.Add(key5);
			}
			foreach (int item5 in list5)
			{
				((DisposableByRefObject)Debuffs[Drawing.COLD][item5]).Dispose();
				Debuffs[Drawing.COLD].Remove(item5);
			}
		}
		if (((ulong)num & 0x20uL) != 32)
		{
			List<int> list6 = new List<int>();
			foreach (int key6 in Debuffs[Drawing.FIRE].Keys)
			{
				list6.Add(key6);
			}
			foreach (int item6 in list6)
			{
				((DisposableByRefObject)Debuffs[Drawing.FIRE][item6]).Dispose();
				Debuffs[Drawing.FIRE].Remove(item6);
			}
		}
		if (((ulong)num & 0x40uL) != 64)
		{
			List<int> list7 = new List<int>();
			foreach (int key7 in Debuffs[Drawing.LIGHTNING].Keys)
			{
				list7.Add(key7);
			}
			foreach (int item7 in list7)
			{
				((DisposableByRefObject)Debuffs[Drawing.LIGHTNING][item7]).Dispose();
				Debuffs[Drawing.LIGHTNING].Remove(item7);
			}
		}
		if (((ulong)num & 0x80uL) != 128)
		{
			List<int> list8 = new List<int>();
			foreach (int key8 in Debuffs[Drawing.PIERCE].Keys)
			{
				list8.Add(key8);
			}
			foreach (int item8 in list8)
			{
				((DisposableByRefObject)Debuffs[Drawing.PIERCE][item8]).Dispose();
				Debuffs[Drawing.PIERCE].Remove(item8);
			}
		}
		if (((ulong)num & 0x100uL) != 256)
		{
			List<int> list9 = new List<int>();
			foreach (int key9 in Debuffs[Drawing.VULNERABILITY].Keys)
			{
				list9.Add(key9);
			}
			foreach (int item9 in list9)
			{
				((DisposableByRefObject)Debuffs[Drawing.VULNERABILITY][item9]).Dispose();
				Debuffs[Drawing.VULNERABILITY].Remove(item9);
			}
		}
		if (((ulong)num & 0x200uL) != 512)
		{
			List<int> list10 = new List<int>();
			foreach (int key10 in Debuffs[Drawing.COORDINATION].Keys)
			{
				list10.Add(key10);
			}
			foreach (int item10 in list10)
			{
				((DisposableByRefObject)Debuffs[Drawing.COORDINATION][item10]).Dispose();
				Debuffs[Drawing.COORDINATION].Remove(item10);
			}
		}
		if (((ulong)num & 0x400uL) == 1024)
		{
			return;
		}
		List<int> list11 = new List<int>();
		foreach (int key11 in Debuffs[Drawing.QUICKNESS].Keys)
		{
			list11.Add(key11);
		}
		foreach (int item11 in list11)
		{
			((DisposableByRefObject)Debuffs[Drawing.QUICKNESS][item11]).Dispose();
			Debuffs[Drawing.QUICKNESS].Remove(item11);
		}
	}

	private void DrawFloatingIcons(DebuffedObject dbo)
	{
		try
		{
			int[] array = new int[11];
			int[] array2 = new int[2];
			uint num = 0u;
			int num2 = 0;
			int num3 = 0;
			WorldObject obj = Core.WorldFilter[dbo.GetId()];
			int num4 = 0;
			array2[0] = 0;
			array2[1] = 1;
			try
			{
				num2 = dbo.GetNumberActiveDebuff();
				num = dbo.GetActiveDebuffs();
				DebugPrintString("number_of_debuffs " + dbo.GetNumberActiveDebuff(), 32, 0, 5);
				DebugPrintString("GetActiveDebuffs " + num, 32, 0, 5);
			}
			catch (Exception ex)
			{
				DebugPrintString("dbo not set " + ex.Message, 32, 2, 5);
				num2 = 11;
			}
			if ((num & 8) == 8)
			{
				num2--;
			}
			switch (num2)
			{
			case 1:
				array[0] = 0;
				break;
			case 2:
				array[0] = 0;
				array[1] = 4;
				break;
			case 3:
				array[0] = 0;
				array[1] = 3;
				array[2] = 6;
				break;
			case 4:
				array[0] = 0;
				array[1] = 2;
				array[2] = 4;
				array[3] = 6;
				break;
			case 5:
				array[0] = 0;
				array[1] = 2;
				array[2] = 4;
				array[3] = 5;
				array[4] = 7;
				break;
			case 6:
				array[0] = 0;
				array[1] = 1;
				array[2] = 3;
				array[3] = 4;
				array[4] = 6;
				array[5] = 7;
				break;
			case 7:
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 3;
				array[4] = 5;
				array[5] = 6;
				array[6] = 7;
				break;
			case 8:
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 3;
				array[4] = 4;
				array[5] = 5;
				array[6] = 6;
				array[7] = 7;
				break;
			case 9:
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 3;
				array[4] = 4;
				array[5] = 5;
				array[6] = 6;
				array[7] = 7;
				array[8] = 8;
				break;
			case 10:
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 3;
				array[4] = 4;
				array[5] = 5;
				array[6] = 6;
				array[7] = 7;
				array[8] = 0;
				array[9] = 4;
				break;
			case 11:
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 3;
				array[4] = 4;
				array[5] = 5;
				array[6] = 6;
				array[7] = 7;
				array[8] = 0;
				array[9] = 3;
				array[10] = 6;
				break;
			}
			int num5 = 0;
			try
			{
				if ((num & 1) == 1)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : IMPERIL", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686629, Drawing.IMPERIL);
					num3++;
				}
				if ((num & 2) == 2)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : ACID", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686625, Drawing.ACID);
					num3++;
				}
				if ((num & 4) == 4)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : BLADE", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686683, Drawing.BLADE);
					num3++;
				}
				if ((num & 8) == 8)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : BLUDGEON", 32, 0, 5);
				}
				if ((num & 0x10) == 16)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : COLD", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686654, Drawing.COLD);
					num3++;
				}
				if ((num & 0x20) == 32)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : FIRE", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686649, Drawing.FIRE);
					num3++;
				}
				if ((num & 0x40) == 64)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : LIGHTNING", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686667, Drawing.LIGHTNING);
					num3++;
				}
				if ((num & 0x80) == 128)
				{
					DebugPrintString("orbit_position : i " + array[num5] + " : PIERCE", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686678, Drawing.PIERCE);
					num3++;
				}
				if ((num & 0x100) == 256)
				{
					if (num3 >= 8)
					{
						num4 = 1;
					}
					DebugPrintString("orbit_position : i " + array[num5] + " : VULNERABILITY", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686675, Drawing.VULNERABILITY);
					num3++;
				}
				if ((num & 0x200) == 512)
				{
					if (num3 >= 8)
					{
						num4 = 1;
					}
					DebugPrintString("orbit_position : i " + array[num5] + " : COORDINATION", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686641, Drawing.COORDINATION);
					num3++;
				}
				if ((num & 0x400) == 1024)
				{
					if (num3 >= 8)
					{
						num4 = 1;
					}
					DebugPrintString("orbit_position : i " + array[num5] + " : QUICKNESS", 32, 0, 5);
					DrawFloatingIcon(obj, array[num5++], array2[num4], 100686680, Drawing.QUICKNESS);
					num3++;
				}
			}
			catch (Exception ex2)
			{
				DebugPrintString("draw exception1 " + ex2.Message, 32, 2, 5);
			}
		}
		catch (Exception ex3)
		{
			DebugPrintString("DrawFloatingIcons exception " + ex3.Message, 32, 2, 5);
		}
	}

	private void DrawFloatingStringOnObject(int objId, string text)
	{
		DrawFloatingStringOnObject(objId, text, Color.AliceBlue.ToArgb());
	}

	private void DrawFloatingStringOnObject(int objId, string text, int color)
	{
		try
		{
			if (Core.Actions.IsValidObject(Core.CharacterFilter.Id))
			{
				D3DObj val = Core.D3DService.MarkObjectWith3DText(objId, text, "Times New Roman", color);
				val.Scale(0.3f);  // Slightly larger for better visibility
				val.Anchor(objId, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(objId));
				val.ScaleZ = 0.3f;
				val.PBounce = 1f;
				val.Autoscale = true;
				val.HBounce = 0f;
				val.OrientToCamera(true);
				val.Visible = true;
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("DrawFloatingString exception " + ex.Message, 32, 0, 5);
		}
	}

	private void DrawFloatingString(string text)
	{
		try
		{
			DebugPrintString("Drawing String :" + text, 32, 2, 5);
			if (Core.Actions.IsValidObject(Core.CharacterFilter.Id))
			{
				PlayerText = Core.D3DService.MarkObjectWith3DText(Core.CharacterFilter.Id, text, "Times New Roman", Color.AliceBlue.ToArgb());
				PlayerText.Scale(0.25f);
				PlayerText.Anchor(Core.CharacterFilter.Id, 0.2f, 0f, 0f, Host.Actions.Underlying.ObjectHeight(Core.CharacterFilter.Id));
				PlayerText.ScaleZ = 0.25f;
				PlayerText.PBounce = 1f;
				PlayerText.Autoscale = true;
				PlayerText.HBounce = 0f;
				PlayerText.OrientToCamera(true);
				PlayerText.Visible = true;
				PlayerTextCurrent = text;
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("DrawFloatingString exception " + ex.Message, 32, 2, 5);
		}
	}

	private void RemoveFloatingString()
	{
		try
		{
			DebugPrintString("Removing String : " + PlayerTextCurrent, 32, 2, 5);
			PlayerTextCurrent = FloatingText.CLEAR;
			PlayerText.Visible = false;
		}
		catch (Exception ex)
		{
			DebugPrintString("RemoveFloatingString exception " + ex.Message, 32, 2, 5);
		}
	}

	private void UpdateTargetVitals(NetworkMessageEventArgs e)
	{
		int num = ((MessageStruct)e.Message).Value<int>("object");
		WorldObject val = Core.WorldFilter[num];
		if (val == null)
		{
			return;
		}
		try
		{
			if (num.Equals(Host.Actions.CurrentSelection) && (((MessageStruct)e.Message).Value<int>("flags") & 0x100) > 0)
			{
				DebugPrintString("UpdateTargetVitals for : " + val.Name, 64, 0, 5);
				int currentHealth = ((MessageStruct)e.Message).Value<int>("health");
				int maxHealth = ((MessageStruct)e.Message).Value<int>("healthMax");
				DebugPrintString("UpdateTargetVitals currentHealth: " + currentHealth.ToString("F"), 64, 0, 5);
				DebugPrintString("UpdateTargetVitals maxHealth: " + maxHealth, 64, 0, 5);
				int currentStamina = ((MessageStruct)e.Message).Value<int>("stamina");
				int maxStamina = ((MessageStruct)e.Message).Value<int>("staminaMax");
				int currentMana = ((MessageStruct)e.Message).Value<int>("mana");
				int maxMana = ((MessageStruct)e.Message).Value<int>("manaMax");
				DebugPrintString("UpdateTargetVitals currentStamina: " + currentStamina, 64, 0, 5);
				DebugPrintString("UpdateTargetVitals maxStamina: " + maxStamina, 64, 0, 5);
				DebugPrintString("UpdateTargetVitals currentMana: " + currentMana, 64, 0, 5);
				DebugPrintString("UpdateTargetVitals maxMana: " + maxMana, 64, 0, 5);
				target.MaxHealth = maxHealth;
				target.CurrentHealth = currentHealth;
				target.MaxStamina = maxStamina;
				target.CurrentStamina = currentStamina;
				target.MaxMana = maxMana;
				target.CurrentMana = currentMana;
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("UpdateTargetVitals exception " + ex.Message, 1, 2, 5);
			DB.RecordException(ex);
		}
	}

	private void UpdateTargetHealth(NetworkMessageEventArgs e)
	{
		int num = ((MessageStruct)e.Message).Value<int>("object");
		WorldObject val = Core.WorldFilter[num];
		if (val == null)
		{
			return;
		}
		try
		{
			if (num.Equals(Host.Actions.CurrentSelection))
			{
				DebugPrintString("UpdateTargetHealth currentHealth: " + ((MessageStruct)e.Message).Value<float>("health").ToString("F"), 64, 2, 5);
			}
		}
		catch (Exception ex)
		{
			DebugPrintString("UpdateTargetHealth exception " + ex.Message, 64, 2, 5);
			DB.RecordException(ex);
		}
	}

	private void RefreshVitalsOfCurrentTarget()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		try
		{
			if (Core.Actions.IsValidObject(Host.Actions.CurrentSelection) && (int)Core.WorldFilter[Host.Actions.CurrentSelection].ObjectClass == 24 && Core.WorldFilter[Host.Actions.CurrentSelection].Id != Core.CharacterFilter.Id)
			{
				DebugPrintString("ID Request added to queue", 64, 0, 5);
				Host.Actions.RequestId(Host.Actions.CurrentSelection);
				RefreshHud();
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void InvalidateTargetVitals()
	{
		target.CurrentHealth = -1;
		target.CurrentStamina = -1;
		target.CurrentMana = -1;
		target.MaxHealth = -1;
		target.MaxStamina = -1;
		target.MaxMana = -1;
		target.CurrentHealthF = 1f;
	}

	private void RefreshHud()
	{
		try
		{
			if (UseTargetHUD && TargetSurface != null)
			{
				((HudControl)TargetSurface).Invalidate();
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void CreateTargetHudView()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		try
		{
			TargetHud = new HudView("Target", 100, 50, new ACImage(Color.Coral));
			TargetHud.UserAlphaChangeable = true;
			((ViewProperties)TargetHud).ShowInBar = false;
			TargetHud.UserMinimizable = false;
			TargetHud.Ghosted = true;
			TargetHud.ClickThrough = true;
			TargetHud.Location = new Point(50, 100);
			TargetHud.UserResizeable = true;
			TargetHud.MinimumClientArea = new Size(100, 10);
			TargetHud.MaximumClientArea = new Size(9999, 50);
			TargetHud.Alpha = 255;
			TargetHud.LoadUserSettings();
			TargetHud.Visible = true;
			TargetSurface = new HudEmulator();
			TargetHud.Controls.HeadControl = (HudControl)(object)TargetSurface;
			TargetSurface.LeaveSurfaceInBeginRender = true;
			TargetSurface.Draw += TargetSurface_Draw;
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void DestroyTargetHudView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		try
		{
			if (TargetSurface != null)
			{
				TargetSurface.Draw -= TargetSurface_Draw;
			}
			TargetSurface = null;
			TargetHud = null;
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void TargetSurface_Draw(HudEmulator Caller, DxTexture Target, Rectangle TargetRegion, HudEmulator.delClearRegion dClearOp)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		try
		{
			if (!UseTargetHUD)
			{
				return;
			}
			DebugPrintString("TargetSurface_Draw Called!", 32, 0, 5);
			if (TargetHud == null || Host.Actions.CurrentSelection == 0)
			{
				return;
			}
			WorldObject val = Core.WorldFilter[Host.Actions.CurrentSelection];
			if (val == null || (int)val.ObjectClass != 24)
			{
				return;
			}
			DebugPrintString("Draw HUD!", 32, 0, 5);
			Target.Fill(TargetRegion, Color.Transparent);
			int targetHudDrawingXOffset = TargetHudDrawingXOffset;
			int targetHudDrawingYOffset = TargetHudDrawingYOffset;
			int num = 200;
			int num2 = TargetHudDrawingYOffset + YMarginOffset;
			Pen pen = new Pen(Color.DarkRed, 8f);
			Pen pen2 = new Pen(Color.Azure, 8f);
			Pen pen3 = new Pen(Color.Azure, 8f);
			Pen pen4 = new Pen(Color.Green, 8f);
			Pen pen5 = new Pen(Color.Purple, 8f);
			Pen pen6 = new Pen(Color.MediumBlue, 8f);
			Pen pen7 = new Pen(Color.DarkGoldenrod, 8f);
			Pen pen8 = new Pen(Color.Orange, 8f);
			Font font = new Font("Arial", 12f, FontStyle.Bold);
			Bitmap result;
			Rectangle rectangle = Drawing.DrawText(target.FullName, font, pen2, out result);
			rectangle.Y = targetHudDrawingYOffset;
			rectangle.X = targetHudDrawingXOffset;
			int num3 = rectangle.X;
			int num4 = targetHudDrawingYOffset + rectangle.Height;
			if (rectangle.Width > num)
			{
				num = rectangle.Width;
			}
			int num5 = num2 + rectangle.Height;
			Target.DrawImage(result, rectangle, Color.Transparent);
			int num6 = num4 + YMarginOffset;
			Rectangle rectangle2 = new Rectangle(0, 0, 200, 15);
			DebugPrintString("Draw Health Bar!", 32, 0, 5);
			Rectangle rectangle3 = Drawing.DrawRectangle(rectangle2, pen, out var result2, fill: false, 100, 2);
			rectangle3.Y = num6;
			rectangle3.X = num3;
			int x = num3;
			int num7 = num6;
			int width = rectangle3.Width;
			int num8 = num6 + rectangle3.Height;
			int currentHealthPercentage = target.CurrentHealthPercentage;
			if (rectangle3.Width > num)
			{
				num = rectangle3.Width;
			}
			int num9 = num5 + rectangle3.Height;
			Target.DrawImage(result2, rectangle3, Color.Transparent);
			rectangle3 = Drawing.DrawRectangle(rectangle2, pen, out var result3, fill: true, currentHealthPercentage, 2);
			rectangle3.X = TargetHudDrawingXOffset;
			rectangle3.Y = num7;
			Target.DrawImage(result3, rectangle3, Color.Transparent);
			if (target.MaxHealth > 0)
			{
				string text = ((!target.HealthInFormat.Contains("-1")) ? target.HealthInFormat : (target.MaxHealth * currentHealthPercentage / 100 + "/" + target.MaxHealth));
				Bitmap result4 = null;
				Font font2 = new Font("Arial", 10f, FontStyle.Bold);
				rectangle3 = Drawing.DrawText(text, font2, pen3, out result4);
				rectangle3.X = x;
				rectangle3.Y = num7 + 1;
				rectangle3.X = Convert.ToInt32((double)(200 - rectangle3.Width) / 2.0) + 5;
				Target.DrawImage(result4, rectangle3, Color.Transparent);
			}
			DebugPrintString("Draw Stam Bar!", 32, 0, 5);
			rectangle3 = default(Rectangle);
			int num10 = num8 + YMarginOffset;
			rectangle2 = new Rectangle(0, 0, 200, 15);
			rectangle3 = Drawing.DrawRectangle(rectangle2, pen7, out var result5, fill: false, 100, 2);
			rectangle3.Y = num10;
			rectangle3.X = num3;
			x = num3;
			num7 = num10;
			int width2 = rectangle3.Width;
			num8 = num10 + rectangle3.Height;
			if (rectangle3.Width > num)
			{
				num = rectangle3.Width;
			}
			num9 += rectangle3.Height;
			Target.DrawImage(result5, rectangle3, Color.Transparent);
			rectangle3 = Drawing.DrawRectangle(rectangle2, pen7, out result5, fill: true, target.CurrentStaminaPercentage, 2);
			rectangle3.X = x;
			rectangle3.Y = num7;
			Target.DrawImage(result5, rectangle3, Color.Transparent);
			if (!target.StaminaInFormat.Contains("-1"))
			{
				Bitmap result6 = null;
				Font font3 = new Font("Arial", 10f, FontStyle.Bold);
				rectangle3 = Drawing.DrawText(target.StaminaInFormat, font3, pen3, out result6);
				rectangle3.X = x;
				rectangle3.Y = num7 + 1;
				rectangle3.X = Convert.ToInt32((double)(200 - rectangle3.Width) / 2.0) + 5;
				Target.DrawImage(result6, rectangle3, Color.Transparent);
			}
			DebugPrintString("Draw Mana Bar!", 32, 0, 5);
			rectangle3 = default(Rectangle);
			int num11 = num8 + YMarginOffset;
			rectangle2 = new Rectangle(0, 0, 200, 15);
			rectangle3 = Drawing.DrawRectangle(rectangle2, pen6, out var result7, fill: false, 100, 2);
			rectangle3.Y = num11;
			rectangle3.X = num3;
			x = num3;
			num7 = num11;
			int width3 = rectangle3.Width;
			num8 = num11 + rectangle3.Height;
			if (rectangle3.Width > num)
			{
				num = rectangle3.Width;
			}
			num9 += rectangle3.Height;
			Target.DrawImage(result7, rectangle3, Color.Transparent);
			rectangle3 = Drawing.DrawRectangle(rectangle2, pen6, out result7, fill: true, target.CurrentManaPercentage, 2);
			rectangle3.X = x;
			rectangle3.Y = num7;
			Target.DrawImage(result7, rectangle3, Color.Transparent);
			if (!target.ManaInFormat.Contains("-1"))
			{
				Bitmap result8 = null;
				Font font4 = new Font("Arial", 10f, FontStyle.Bold);
				rectangle3 = Drawing.DrawText(target.ManaInFormat, font4, pen3, out result8);
				rectangle3.X = x;
				rectangle3.Y = num7 + 1;
				rectangle3.X = Convert.ToInt32((double)(200 - rectangle3.Width) / 2.0) + 5;
				Target.DrawImage(result8, rectangle3, Color.Transparent);
			}
			DebugPrintString("Draw Icons!", 32, 0, 5);
			int num12 = 0;
			int num13 = 0;
			num8 += YMarginOffset;
			if (target.DebuffInfo == null)
			{
				if (DebuffTracker.ContainsKey(target.Id))
				{
					DebugPrintString("Setting target Dbo - Name : Dbo.Name" + target.Name + " : " + DebuffTracker[target.Id].GetName(), 32, 0, 5);
					target.DebuffInfo = DebuffTracker[target.Id];
				}
				else
				{
					target.DebuffInfo = null;
				}
			}
			DebuffedObject debuffInfo = target.DebuffInfo;
			if (debuffInfo != null)
			{
				uint dbuf_bitmap = debuffInfo.GetActiveDebuffs();
				int numberActiveDebuff = debuffInfo.GetNumberActiveDebuff();
				for (int i = 0; i < numberActiveDebuff; i++)
				{
					debuffInfo.GetNextActiveDebuff(dbuf_bitmap, out dbuf_bitmap, out var dbuf_icon);
					rectangle3 = new Rectangle(0, 0, 20, 20);
					if (num12 == 0)
					{
						rectangle3.Y = num8;
						rectangle3.X = num3;
						num3 += rectangle3.X;
						num8 += rectangle3.Height;
						x = rectangle3.X;
						num7 = rectangle3.Y;
						num13 = rectangle3.Width + 5;
						num9 += rectangle3.Height;
					}
					else
					{
						rectangle3.Y = num7;
						rectangle3.X = x + num13;
						num13 += rectangle3.Width + 5;
					}
					Target.DrawPortalImage(dbuf_icon, rectangle3);
					num12++;
				}
				if (num13 > num)
				{
					num = num13;
				}
			}
			else
			{
				DebugPrintString("dbo is null", 32, 0, 5);
			}
			((ViewProperties)TargetHud).Width = num + (int)((double)TargetHudDrawingXOffset * 1.5);
			((ViewProperties)TargetHud).Height = num9;
			TargetHud.Visible = true;
		}
		catch (Exception ex)
		{
			DebugPrintString("TargetSurface_Draw Exception 1", 2, 2, 5);
			DB.RecordException(ex);
		}
	}

	private string GET(string url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		try
		{
			WebResponse response = httpWebRequest.GetResponse();
			using Stream stream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			return streamReader.ReadToEnd();
		}
		catch (WebException ex)
		{
			WebResponse response2 = ex.Response;
			using (Stream stream2 = response2.GetResponseStream())
			{
				StreamReader streamReader2 = new StreamReader(stream2, Encoding.GetEncoding("utf-8"));
				string text = streamReader2.ReadToEnd();
			}
			throw;
		}
	}

	private void RelogTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			TimeSpan timeSpan = DateTime.Now - RelogTime;
			TimeSpan timeSpan2 = TimeSpan.FromSeconds((double)RelogTimeSec - timeSpan.TotalSeconds);
			RelogTicks++;
			text = "Logged from : " + LastLoggedByPlayerName + ". Relogging in : ";
			text = text + timeSpan2.Hours.ToString("00") + ":" + timeSpan2.Minutes.ToString("00") + ":" + timeSpan2.Seconds.ToString("00");
			UpdateWindowTitle(text);
			ChatInterface.InvokeChatParser("/powersaver 5");
			if (timeSpan2.TotalSeconds <= 0.0)
			{
				if (DB.GetLoggingInFlag())
				{
					RelogTimeSec += 45;
					return;
				}
				RelogTimer.Stop();
				LogIn();
				UpdateWindowTitle("Asheron's Call");
				RelogTicks = 0;
			}
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private void DisableRelogger()
	{
		try
		{
			gLoginPortalSpace = false;
			Relog = false;
			PkLog = false;
			RelogTimer.Stop();
			RelogTicks = 0;
			DB.ClearLoggingInFlag();
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
	}

	private int ItemsDroppedOnDeath()
	{
		int result = 15;
		try
		{
			result = Core.CharacterFilter.Level / 20 + 2;
			if (Core.CharacterFilter.Level < 100)
			{
				result = 0;
			}
			DebugPrintString("You drop " + result + " items on death", 128, 1, 5);
		}
		catch (Exception ex)
		{
			DB.RecordException(ex);
		}
		return result;
	}

	private void ResetAfkTimer()
	{
		LastAction = DateTime.Now;
	}

	private void Fixbusy()
	{
		ChatInterface.InvokeChatParser("/fixbusy");
	}

	private void DeathAnnoucement(int killer_id)
	{
		string text = "";
		try
		{
			if (AnnounceDeath)
			{
				var coords = CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id].Coordinates();
				DebugLog($"DeathAnnouncement coords: NS={coords.NorthSouth}, EW={coords.EastWest}");
				string locationStr = LocationManager.FormatCoordinatesWithLocation(coords.NorthSouth, coords.EastWest);
				DebugLog($"DeathAnnouncement locationStr: {locationStr}");
				string text2 = "/a Killed by : " + Core.WorldFilter[killer_id].Name + " Location : " + locationStr;
				Host.Actions.InvokeChatParser(text2);
				if (NumberOfEnemies > 0)
				{
					text2 = "/a " + (NumberOfFriends + 1) + " Friends vs. " + NumberOfEnemies + " Enemies";
					Host.Actions.InvokeChatParser(text2);
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("DeathAnnoucement Exception 1: " + ex.Message, 5);
			DB.RecordException(ex);
		}
		try
		{
			if (LogOnDeath || Relog)
			{
				text = "Logged off due to death. Killed by : " + Core.WorldFilter[killer_id].Name;
				text += DateTime.Now.ToString(CultureInfo.CreateSpecificCulture("en-US"));
				DisableRelogger();
				UpdateWindowTitle(text);
				Logout(Core.WorldFilter[Core.CharacterFilter.Id]);
			}
		}
		catch (Exception ex2)
		{
			Host.Actions.AddChatText("DeathAnnoucement Exception 2: " + ex2.Message, 5);
			DB.RecordException(ex2);
		}
	}

	private void parseDeathMessage(DeathInfo DI)
	{
		if (DI.DeathMessage.Contains("Your assault sends ") && DI.DeathMessage.Contains(" to an icy death!"))
		{
			string text = DI.DeathMessage.Split(new string[1] { "Your assault sends " }, StringSplitOptions.None)[1];
			string name = text.Split(new string[1] { " to an icy death!" }, StringSplitOptions.None)[0];
			DI.Name = name;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains(" suffers a frozen fate!"))
		{
			string name2 = DI.DeathMessage.Split(new string[1] { " suffers a frozen fate!" }, StringSplitOptions.None)[0];
			DI.Name = name2;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("Your attack stops ") && DI.DeathMessage.Contains(" cold!"))
		{
			string text2 = DI.DeathMessage.Split(new string[1] { "Your attack stops " }, StringSplitOptions.None)[1];
			string name3 = text2.Split(new string[1] { " cold!" }, StringSplitOptions.None)[0];
			DI.Name = name3;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You reduced ") && DI.DeathMessage.Contains(" to cinders!"))
		{
			string text3 = DI.DeathMessage.Split(new string[1] { "You reduced " }, StringSplitOptions.None)[1];
			string name4 = text3.Split(new string[1] { " to cinders!" }, StringSplitOptions.None)[0];
			DI.Name = name4;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains(" is incinerated by your assault!"))
		{
			string name5 = DI.DeathMessage.Split(new string[1] { " is incinerated by your assault!" }, StringSplitOptions.None)[0];
			DI.Name = name5;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("'s seared corpse smolders before you!"))
		{
			string name6 = DI.DeathMessage.Split(new string[1] { "'s seared corpse smolders before you!" }, StringSplitOptions.None)[0];
			DI.Name = name6;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You bring ") && DI.DeathMessage.Contains(" to a fiery end!"))
		{
			string text4 = DI.DeathMessage.Split(new string[1] { "You bring " }, StringSplitOptions.None)[1];
			string name7 = text4.Split(new string[1] { " to a fiery end!" }, StringSplitOptions.None)[0];
			DI.Name = name7;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("Your lightning coruscates over ") && DI.DeathMessage.Contains("'s mortal remains!"))
		{
			string text5 = DI.DeathMessage.Split(new string[1] { "Your lightning coruscates over " }, StringSplitOptions.None)[1];
			string name8 = text5.Split(new string[1] { "'s mortal remains!" }, StringSplitOptions.None)[0];
			DI.Name = name8;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("Electricity tears ") && DI.DeathMessage.Contains(" apart!"))
		{
			string text6 = DI.DeathMessage.Split(new string[1] { "Electricity tears " }, StringSplitOptions.None)[1];
			string name9 = text6.Split(new string[1] { " apart!" }, StringSplitOptions.None)[0];
			DI.Name = name9;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You reduce ") && DI.DeathMessage.Contains(" to a sizzling, oozing mass!"))
		{
			string text7 = DI.DeathMessage.Split(new string[1] { "You reduce " }, StringSplitOptions.None)[1];
			string name10 = text7.Split(new string[1] { " to a sizzling, oozing mass!" }, StringSplitOptions.None)[0];
			DI.Name = name10;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("'s last strength dissolves before you!"))
		{
			string name11 = DI.DeathMessage.Split(new string[1] { "'s last strength dissolves before you!" }, StringSplitOptions.None)[0];
			DI.Name = name11;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains(" is liquified by your attack!"))
		{
			string name12 = DI.DeathMessage.Split(new string[1] { " is liquified by your attack!" }, StringSplitOptions.None)[0];
			DI.Name = name12;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You knock ") && DI.DeathMessage.Contains(" into next Morningthaw"))
		{
			string text8 = DI.DeathMessage.Split(new string[1] { "You knock " }, StringSplitOptions.None)[1];
			string name13 = text8.Split(new string[1] { " into next Morningthaw" }, StringSplitOptions.None)[0];
			DI.Name = name13;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains(" is utterly destroyed by your attack!"))
		{
			string name14 = DI.DeathMessage.Split(new string[1] { " is utterly destroyed by your attack!" }, StringSplitOptions.None)[0];
			DI.Name = name14;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You beat ") && DI.DeathMessage.Contains(" to a lifeless pulp!"))
		{
			string text9 = DI.DeathMessage.Split(new string[1] { "You beat " }, StringSplitOptions.None)[1];
			string name15 = text9.Split(new string[1] { " to a lifeless pulp!" }, StringSplitOptions.None)[0];
			DI.Name = name15;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You flatten ") && DI.DeathMessage.Contains("'s body with the force of your assault!"))
		{
			string text10 = DI.DeathMessage.Split(new string[1] { "You flatten " }, StringSplitOptions.None)[1];
			string name16 = text10.Split(new string[1] { "'s body with the force of your assault!" }, StringSplitOptions.None)[0];
			DI.Name = name16;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("The thunder of crushing ") && DI.DeathMessage.Contains(" is followed by the deafening silence of death!"))
		{
			string text11 = DI.DeathMessage.Split(new string[1] { "The thunder of crushing " }, StringSplitOptions.None)[1];
			string name17 = text11.Split(new string[1] { " is followed by the deafening silence of death!" }, StringSplitOptions.None)[0];
			DI.Name = name17;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("'s perforated corpse falls before you!"))
		{
			string name18 = DI.DeathMessage.Split(new string[1] { "'s perforated corpse falls before you!" }, StringSplitOptions.None)[0];
			DI.Name = name18;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You killed "))
		{
			string text12 = DI.DeathMessage.Split(new string[1] { "You killed " }, StringSplitOptions.None)[1];
			string name19 = text12.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name19;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You run ") && DI.DeathMessage.Contains("through!"))
		{
			string text13 = DI.DeathMessage.Split(new string[1] { "You run " }, StringSplitOptions.None)[1];
			string name20 = text13.Split(new string[1] { " through" }, StringSplitOptions.None)[0];
			DI.Name = name20;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains(" is fatally punctured!"))
		{
			string name21 = DI.DeathMessage.Split(new string[1] { " is fatally punctured!" }, StringSplitOptions.None)[0];
			DI.Name = name21;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("'s death is preceded by a sharp, stabbing pain!"))
		{
			string name22 = DI.DeathMessage.Split(new string[1] { "'s death is preceded by a sharp, stabbing pain!" }, StringSplitOptions.None)[0];
			DI.Name = name22;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You split ") && DI.DeathMessage.Contains(" apart!"))
		{
			string text14 = DI.DeathMessage.Split(new string[1] { "You split " }, StringSplitOptions.None)[1];
			string name23 = text14.Split(new string[1] { " apart!" }, StringSplitOptions.None)[0];
			DI.Name = name23;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You slay ") && DI.DeathMessage.Contains(" viciously enough to impart death several times over!"))
		{
			string text15 = DI.DeathMessage.Split(new string[1] { "You slay " }, StringSplitOptions.None)[1];
			string name24 = text15.Split(new string[1] { " viciously enough to impart death several times over!" }, StringSplitOptions.None)[0];
			DI.Name = name24;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("You cleave ") && DI.DeathMessage.Contains(" in twain!"))
		{
			string text16 = DI.DeathMessage.Split(new string[1] { "You cleave " }, StringSplitOptions.None)[1];
			string name25 = text16.Split(new string[1] { " in twain!" }, StringSplitOptions.None)[0];
			DI.Name = name25;
			DI.killerName = Core.CharacterFilter.Name;
			DI.killerID = Core.CharacterFilter.Id;
		}
		if (DI.DeathMessage.Contains("'s electricity tears") && DI.DeathMessage.Contains(" apart!"))
		{
			string text17 = DI.DeathMessage.Split(new string[1] { "'s electricity tears " }, StringSplitOptions.None)[1];
			string killerName = DI.DeathMessage.Split(new string[1] { "'s electricity tears " }, StringSplitOptions.None)[0];
			string name26 = text17.Split(new string[1] { " apart!" }, StringSplitOptions.None)[0];
			DI.Name = name26;
			DI.killerName = killerName;
		}
		if (DI.DeathMessage.Contains("'s lightning coruscates over ") && DI.DeathMessage.Contains("'s mortal remains"))
		{
			string text18 = DI.DeathMessage.Split(new string[1] { "'s lightning coruscates over " }, StringSplitOptions.None)[1];
			string killerName2 = DI.DeathMessage.Split(new string[1] { "'s lightning coruscates over " }, StringSplitOptions.None)[0];
			string name27 = text18.Split(new string[1] { "'s mortal remains" }, StringSplitOptions.None)[0];
			DI.Name = name27;
			DI.killerName = killerName2;
		}
		if (DI.DeathMessage.Contains(" knocks ") && DI.DeathMessage.Contains(" into next Morningthaw"))
		{
			string text19 = DI.DeathMessage.Split(new string[1] { " knocks " }, StringSplitOptions.None)[1];
			string killerName3 = DI.DeathMessage.Split(new string[1] { " knocks " }, StringSplitOptions.None)[0];
			string name28 = text19.Split(new string[1] { " into" }, StringSplitOptions.None)[0];
			DI.Name = name28;
			DI.killerName = killerName3;
		}
		if (DI.DeathMessage.Contains(" is incinerated by ") && DI.DeathMessage.Contains("'s assault!"))
		{
			string name29 = DI.DeathMessage.Split(new string[1] { " is incinerated by " }, StringSplitOptions.None)[0];
			string text20 = DI.DeathMessage.Split(new string[1] { " is incinerated by " }, StringSplitOptions.None)[1];
			string killerName4 = text20.Split(new string[1] { "'s assault!" }, StringSplitOptions.None)[0];
			DI.Name = name29;
			DI.killerName = killerName4;
		}
		if (DI.DeathMessage.Contains(" slays ") && DI.DeathMessage.Contains(" viciously enough to impart death several times over!"))
		{
			string text21 = DI.DeathMessage.Split(new string[1] { " slays " }, StringSplitOptions.None)[1];
			string killerName5 = DI.DeathMessage.Split(new string[1] { " slays " }, StringSplitOptions.None)[0];
			string name30 = text21.Split(new string[1] { " viciously enough" }, StringSplitOptions.None)[0];
			DI.Name = name30;
			DI.killerName = killerName5;
		}
		if (DI.DeathMessage.Contains(" is utterly destroyed by ") && !DI.DeathMessage.Contains("your attack!"))
		{
			string name31 = DI.DeathMessage.Split(new string[1] { " is utterly destroyed by " }, StringSplitOptions.None)[0];
			string text22 = DI.DeathMessage.Split(new string[1] { " is utterly destroyed by " }, StringSplitOptions.None)[1];
			string killerName6 = text22.Split(new string[1] { "'s attack!" }, StringSplitOptions.None)[0];
			DI.Name = name31;
			DI.killerName = killerName6;
		}
		if (DI.DeathMessage.Contains(" reduced ") && DI.DeathMessage.Contains(" to cinders!") && !DI.DeathMessage.Contains("You reduced"))
		{
			string text23 = DI.DeathMessage.Split(new string[1] { " reduced " }, StringSplitOptions.None)[1];
			string killerName7 = DI.DeathMessage.Split(new string[1] { " reduced " }, StringSplitOptions.None)[0];
			string name32 = text23.Split(new string[1] { " to cinders!" }, StringSplitOptions.None)[0];
			DI.Name = name32;
			DI.killerName = killerName7;
		}
		if (DI.DeathMessage.Contains(" brings ") && DI.DeathMessage.Contains(" to a fiery end!"))
		{
			string text24 = DI.DeathMessage.Split(new string[1] { " brings " }, StringSplitOptions.None)[1];
			string killerName8 = DI.DeathMessage.Split(new string[1] { " brings " }, StringSplitOptions.None)[0];
			string name33 = text24.Split(new string[1] { " to a fiery end!" }, StringSplitOptions.None)[0];
			DI.Name = name33;
			DI.killerName = killerName8;
		}
		if (DI.DeathMessage.Contains("'s seared corpse smolders before ") && !DI.DeathMessage.Contains("'s seared corpse smolders before you!"))
		{
			string name34 = DI.DeathMessage.Split(new string[1] { "'s seared corpse smolders before " }, StringSplitOptions.None)[0];
			string text25 = DI.DeathMessage.Split(new string[1] { "'s seared corpse smolders before " }, StringSplitOptions.None)[1];
			string killerName9 = text25.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name34;
			DI.killerName = killerName9;
		}
		if (DI.DeathMessage.Contains(" runs ") && DI.DeathMessage.Contains(" through!"))
		{
			string text26 = DI.DeathMessage.Split(new string[1] { " runs " }, StringSplitOptions.None)[1];
			string killerName10 = DI.DeathMessage.Split(new string[1] { " runs " }, StringSplitOptions.None)[0];
			string name35 = text26.Split(new string[1] { " through!" }, StringSplitOptions.None)[0];
			DI.Name = name35;
			DI.killerName = killerName10;
		}
		if (DI.DeathMessage.Contains(" is liquified by ") && !DI.DeathMessage.Contains(" is liquified by your attack!"))
		{
			string name36 = DI.DeathMessage.Split(new string[1] { " is liquified by " }, StringSplitOptions.None)[0];
			string text27 = DI.DeathMessage.Split(new string[1] { " is liquified by " }, StringSplitOptions.None)[1];
			string killerName11 = text27.Split(new string[1] { "'s attack!" }, StringSplitOptions.None)[0];
			DI.Name = name36;
			DI.killerName = killerName11;
		}
		if (DI.DeathMessage.Contains(" died!"))
		{
			string name37 = DI.DeathMessage.Split(new string[1] { " died!" }, StringSplitOptions.None)[0];
			string killerName12 = "Unknown";
			DI.Name = name37;
			DI.killerName = killerName12;
		}
		if (DI.DeathMessage.Contains(" splits ") && DI.DeathMessage.Contains(" apart!"))
		{
			string text28 = DI.DeathMessage.Split(new string[1] { " splits " }, StringSplitOptions.None)[1];
			string killerName13 = DI.DeathMessage.Split(new string[1] { " splits " }, StringSplitOptions.None)[0];
			string name38 = text28.Split(new string[1] { " apart!" }, StringSplitOptions.None)[0];
			DI.Name = name38;
			DI.killerName = killerName13;
		}
		if (DI.DeathMessage.Contains("'s last strength dissolves before ") && !DI.DeathMessage.Contains("'s last strength dissolves before you!"))
		{
			string name39 = DI.DeathMessage.Split(new string[1] { "'s last strength dissolves before " }, StringSplitOptions.None)[0];
			string text29 = DI.DeathMessage.Split(new string[1] { "'s last strength dissolves before " }, StringSplitOptions.None)[1];
			string killerName14 = text29.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name39;
			DI.killerName = killerName14;
		}
		if (DI.DeathMessage.Contains(" suffers a frozen fate at the hands of "))
		{
			string name40 = DI.DeathMessage.Split(new string[1] { " suffers a frozen fate at the hands of " }, StringSplitOptions.None)[0];
			string text30 = DI.DeathMessage.Split(new string[1] { " suffers a frozen fate at the hands of " }, StringSplitOptions.None)[1];
			string killerName15 = text30.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name40;
			DI.killerName = killerName15;
		}
		if (DI.DeathMessage.Contains(" beats ") && DI.DeathMessage.Contains(" to a lifeless pulp!"))
		{
			string text31 = DI.DeathMessage.Split(new string[1] { " beats " }, StringSplitOptions.None)[1];
			string killerName16 = DI.DeathMessage.Split(new string[1] { " beats " }, StringSplitOptions.None)[0];
			string name41 = text31.Split(new string[1] { " to a lifeless pulp" }, StringSplitOptions.None)[0];
			DI.Name = name41;
			DI.killerName = killerName16;
		}
		if (DI.DeathMessage.Contains(" reduces ") && DI.DeathMessage.Contains(" to a sizzling, oozing mass!"))
		{
			string text32 = DI.DeathMessage.Split(new string[1] { " reduces " }, StringSplitOptions.None)[1];
			string killerName17 = DI.DeathMessage.Split(new string[1] { " reduces " }, StringSplitOptions.None)[0];
			string name42 = text32.Split(new string[1] { " to a sizzling, oozing mass!" }, StringSplitOptions.None)[0];
			DI.Name = name42;
			DI.killerName = killerName17;
		}
		if (DI.DeathMessage.Contains(" slayed "))
		{
			string text33 = DI.DeathMessage.Split(new string[1] { " slayed " }, StringSplitOptions.None)[1];
			string killerName18 = DI.DeathMessage.Split(new string[1] { " slayed " }, StringSplitOptions.None)[0];
			string name43 = text33.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name43;
			DI.killerName = killerName18;
		}
		if (DI.DeathMessage.Contains(" is fatally punctured by "))
		{
			string name44 = DI.DeathMessage.Split(new string[1] { " is fatally punctured by " }, StringSplitOptions.None)[0];
			string text34 = DI.DeathMessage.Split(new string[1] { " is fatally punctured by " }, StringSplitOptions.None)[1];
			string killerName19 = text34.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name44;
			DI.killerName = killerName19;
		}
		if (DI.DeathMessage.Contains(" stops ") && DI.DeathMessage.Contains(" cold!") && !DI.DeathMessage.Contains("Your attack "))
		{
			string text35 = DI.DeathMessage.Split(new string[1] { " stops " }, StringSplitOptions.None)[1];
			string killerName20 = DI.DeathMessage.Split(new string[1] { " stops " }, StringSplitOptions.None)[0];
			string name45 = text35.Split(new string[1] { " cold!" }, StringSplitOptions.None)[0];
			DI.Name = name45;
			DI.killerName = killerName20;
		}
		if (DI.DeathMessage.Contains("'s death is preceded by a sharp, stabbing pain courtesy of "))
		{
			string name46 = DI.DeathMessage.Split(new string[1] { "'s death is preceded by a sharp, stabbing pain courtesy of " }, StringSplitOptions.None)[0];
			string text36 = DI.DeathMessage.Split(new string[1] { "'s death is preceded by a sharp, stabbing pain courtesy of " }, StringSplitOptions.None)[1];
			string killerName21 = text36.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name46;
			DI.killerName = killerName21;
		}
		if (DI.DeathMessage.Contains(" cleaves ") && DI.DeathMessage.Contains(" in twain!"))
		{
			string text37 = DI.DeathMessage.Split(new string[1] { " cleaves " }, StringSplitOptions.None)[1];
			string killerName22 = DI.DeathMessage.Split(new string[1] { " cleaves " }, StringSplitOptions.None)[0];
			string name47 = text37.Split(new string[1] { " in twain!" }, StringSplitOptions.None)[0];
			DI.Name = name47;
			DI.killerName = killerName22;
		}
		if (DI.DeathMessage.Contains("'s thunder of crushing ") && DI.DeathMessage.Contains(" is followed by the deafening silence of death!"))
		{
			string text38 = DI.DeathMessage.Split(new string[1] { "'s thunder of crushing " }, StringSplitOptions.None)[1];
			string killerName23 = DI.DeathMessage.Split(new string[1] { "'s thunder of crushing " }, StringSplitOptions.None)[0];
			string name48 = text38.Split(new string[1] { " is followed by the deafening silence of death!" }, StringSplitOptions.None)[0];
			DI.Name = name48;
			DI.killerName = killerName23;
		}
		if (DI.DeathMessage.Contains("'s assault sends ") && DI.DeathMessage.Contains(" to an icy death!"))
		{
			string text39 = DI.DeathMessage.Split(new string[1] { "'s assault sends " }, StringSplitOptions.None)[1];
			string killerName24 = DI.DeathMessage.Split(new string[1] { "'s assault sends " }, StringSplitOptions.None)[0];
			string name49 = text39.Split(new string[1] { " to an icy death!" }, StringSplitOptions.None)[0];
			DI.Name = name49;
			DI.killerName = killerName24;
		}
		if (DI.DeathMessage.Contains("'s perforated corpse falls before ") && !DI.DeathMessage.Contains("'s perforated corpse falls before you!"))
		{
			string name50 = DI.DeathMessage.Split(new string[1] { "'s perforated corpse falls before " }, StringSplitOptions.None)[0];
			string text40 = DI.DeathMessage.Split(new string[1] { "'s perforated corpse falls before " }, StringSplitOptions.None)[1];
			string killerName25 = text40.Split(new string[1] { "!" }, StringSplitOptions.None)[0];
			DI.Name = name50;
			DI.killerName = killerName25;
		}
	}

	public void DebugPrintString(string str, int module, int level, int color)
	{
		bool flag = false;
		switch (module)
		{
		case 1:
			flag = true;
			break;
		case 2:
			flag = true;
			break;
		case 4:
			flag = false;
			break;
		case 8:
			flag = false;
			break;
		case 16:
			flag = false;
			break;
		case 32:
			flag = true;
			break;
		case 64:
			flag = true;
			break;
		case 128:
			flag = true;
			break;
		}
		if (debugging && flag && level >= debugging_level && debugging_level != 0)
		{
			Host.Actions.AddChatText(str, color);
		}
	}

	private void HandleEnchantmentUpdate(NetworkMessageEventArgs e)
	{
		try
		{
			byte[] rawData = ((MessageStruct)e.Message).RawData;

			// SpellID is at offset 16, CasterGuid is at offset 44
			if (rawData.Length >= 48)
			{
				ushort spellId = BitConverter.ToUInt16(rawData, 16);
				uint casterGuid = BitConverter.ToUInt32(rawData, 44);

				string spellName = GetTrackedDebuffName(spellId);
				bool isTrackedDebuff = !string.IsNullOrEmpty(spellName);

				// Get caster name
				string casterName = "Unknown";
				int casterObjectId = 0;
				try
				{
					casterObjectId = Convert.ToInt32(casterGuid);
					WorldObject casterObj = Core.WorldFilter[casterObjectId];
					if (casterObj != null)
					{
						casterName = casterObj.Name;
					}
				}
				catch { }

				// Log tracked debuffs (debuffs on player character, not items)
				if (isTrackedDebuff && DebuffLoggingEnabled)
				{
					string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
					string logEntry = $"[{timestamp}] {spellName} cast on you by {casterName}";

					try
					{
						string logPath = @"C:\Games\pkRadar_debuffs.txt";
						File.AppendAllText(logPath, logEntry + Environment.NewLine);
					}
					catch (Exception ex)
					{
						Host.Actions.AddChatText($"LogDebuff file write error: {ex.Message}", 5);
					}
				}

				// War Spell Detection - Check if this is a hostile spell being cast at player
				// Skip if caster is self, and only alert if war detection is enabled
				if (WarDetectEnabled && casterObjectId != Core.CharacterFilter.Id)
				{
					string warSpellName = WarSpellDetector.GetSpellName(spellId);

					if (!string.IsNullOrEmpty(warSpellName))
					{
						// Check if we already alerted for this spell via animation detection (within 5 seconds)
						bool alreadyAlerted = false;
						if (recentSpellAlerts.ContainsKey(casterName))
						{
							double secondsSinceAlert = (DateTime.Now - recentSpellAlerts[casterName]).TotalSeconds;
							if (secondsSinceAlert <= 5.0)
							{
								alreadyAlerted = true;
							}
						}

						// Only alert if we didn't already detect this via animation
						if (!alreadyAlerted)
						{
							// Known hostile spell (war spell or debuff) - detected via enchantment (spell landed)
							string alertMessage = $"{casterName} is casting {warSpellName} at you!";
							Host.Actions.AddChatText($"[SPELL DETECTED] {alertMessage}", 5);

							// Play war sound if enabled
							if (WarDetectSoundEnabled)
							{
								PlayWarSound();
							}
						}
					}
					else if (!isTrackedDebuff)
					{
						// Unknown spell being cast at player (not in our tracked lists)
						// Only alert if it's likely hostile (from another player)
						try
						{
							WorldObject casterObj = Core.WorldFilter[casterObjectId];
							if (casterObj != null && casterObj.ObjectClass == Decal.Adapter.Wrappers.ObjectClass.Player)
							{
								string genericAlert = $"{casterName} is casting a spell at you";
								Host.Actions.AddChatText($"[SPELL ALERT] {genericAlert}", 5);
							}
						}
						catch { }
					}
				}
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText($"HandleEnchantmentUpdate Exception: {ex.Message}", 5);
		}
	}

	private string GetTrackedDebuffName(ushort spellId)
	{
		// Map all tracked debuff spell IDs to their simplified names (from debuff spells.csv)
		return spellId switch
		{
			// Attribute debuffs
			4292 => "Bafflement",
			4294 => "Clumsiness",
			4300 => "Enfeeble",
			4302 => "Feeblemind",
			4306 => "Frailty",
			4322 => "Slowness",
			4323 => "Slowness",
			4326 => "Weakness",

			// Vital debuffs
			4487 => "Exhaustion",
			4489 => "Fester",
			4491 => "Mana Depletion",

			// Defense debuffs
			4543 => "Defenselessness",
			4544 => "Defenselessness",
			4597 => "Magic Yield",
			4633 => "Vulnerability",
			4573 => "Leaden Feet",

			// Weapon skill debuffs
			4621 => "Heavy Weapon Ineptitude",
			4515 or 4587 or 4611 or 4617 or 4629 => "Light Weapon Ineptitude",
			4535 => "Finesse Weapon Ineptitude",
			4519 or 4531 or 4625 => "Missile Weapon Ineptitude",
			5082 => "Two Handed Combat Ineptitude",

			// Magic skill debuffs
			4527 => "Creature Enchantment Ineptitude",
			4561 => "Item Enchantment Ineptitude",
			4579 => "Life Magic Ineptitude",
			4635 => "War Magic Ineptitude",
			5426 => "Void Magic Ineptitude",

			// Damage type vulnerabilities
			4475 => "Blade Vulnerability",
			4473 => "Acid Vulnerability",
			4477 => "Bludgeoning Vulnerability",
			4479 => "Cold Vulnerability",
			4481 => "Fire Vulnerability",
			4483 => "Lightning Vulnerability",
			4485 => "Piercing Vulnerability",
			4312 => "Imperil",

			// Skill ineptitudes
			4503 => "Alchemy Ineptitude",
			4523 => "Cooking Ineptitude",
			4545 => "Faithlessness",
			4549 => "Fletching Ineptitude",
			4553 => "Healing Ineptitude",
			4569 => "Jumping Ineptitude",
			4575 => "Leadership Ineptitude",
			4583 => "Lockpick Ineptitude",
			4542 => "Deception Mastery",
			4539 => "Deception Ineptitude",

			// Tinkering ignorances
			4513 => "Armor Tinkering Ignorance",
			4567 => "Item Tinkering Ignorance",
			4593 => "Magic Item Tinkering Ignorance",
			4641 => "Weapon Tinkering Ignorance",

			// Assess debuffs
			4605 => "Monster Unfamiliarity",
			4609 => "Person Unfamiliarity",

			// Arcane debuff
			4507 => "Arcane Benightedness",

			// Mana Conversion
			4599 => "Mana Conversion Ineptitude",

			// Item debuffs
			4392 => "Acid Lure",
			4394 => "Blade Lure",
			4396 => "Blood Loather",
			4398 => "Bludgeon Lure",
			4399 => "Brittlemail",
			4402 => "Flame Lure",
			4404 => "Frost Lure",
			4406 => "Hermetic Void",
			4408 => "Leaden Weapon",
			4410 => "Lightning Lure",
			4411 => "Lure Blade",
			4413 => "Piercing Lure",
			4415 => "Spirit Loather",
			4419 => "Turn Blade",

			// Later-game skills
			5770 => "Dirty Fighting Ineptitude",
			5794 => "Dual Wield Ineptitude",
			5818 => "Recklessness Ineptitude",
			5842 => "Shield Ineptitude",
			5866 => "Sneak Attack Ineptitude",
			6136 => "Summoning Ineptitude",

			_ => string.Empty
		};
	}

	private string GetTrackedDebuffFromFullName(string fullSpellName)
	{
		// Map full spell names from chat messages to tracked debuff names (for item debuffs)
		// Order matters - check "Lure Blade" before "Blade" to avoid false matches
		if (fullSpellName.Contains("Acid Lure")) return "Acid Lure";
		if (fullSpellName.Contains("Brittlemail")) return "Brittlemail";
		if (fullSpellName.Contains("Lure Blade")) return "Lure Blade";
		if (fullSpellName.Contains("Blade Lure")) return "Blade Lure";
		if (fullSpellName.Contains("Bludgeon Lure")) return "Bludgeon Lure";
		if (fullSpellName.Contains("Flame Lure")) return "Flame Lure";
		if (fullSpellName.Contains("Frost Lure")) return "Frost Lure";
		if (fullSpellName.Contains("Hermetic Void")) return "Hermetic Void";
		if (fullSpellName.Contains("Lightning Lure")) return "Lightning Lure";
		if (fullSpellName.Contains("Piercing Lure")) return "Piercing Lure";
		if (fullSpellName.Contains("Turn Blade")) return "Turn Blade";
		if (fullSpellName.Contains("Blood Loather")) return "Blood Loather";
		if (fullSpellName.Contains("Leaden Weapon")) return "Leaden Weapon";
		if (fullSpellName.Contains("Spirit Loather")) return "Spirit Loather";

		return string.Empty;
	}

	private void CleanupOldDebuffLogs()
	{
		try
		{
			string logPath = @"C:\Games\pkRadar_debuffs.txt";

			// Check if file exists
			if (!File.Exists(logPath))
			{
				return; // Nothing to clean up
			}

			// Read all lines
			string[] lines = File.ReadAllLines(logPath);
			List<string> validLines = new List<string>();
			DateTime cutoffTime = DateTime.Now.AddDays(-1);
			int removedCount = 0;

			// Parse and filter lines
			foreach (string line in lines)
			{
				if (string.IsNullOrWhiteSpace(line))
				{
					continue; // Skip empty lines
				}

				// Extract timestamp from format: [yyyy-MM-dd HH:mm:ss] message
				if (line.StartsWith("[") && line.Length > 21)
				{
					string timestampStr = line.Substring(1, 19); // Extract "yyyy-MM-dd HH:mm:ss"

					if (DateTime.TryParseExact(timestampStr, "yyyy-MM-dd HH:mm:ss",
						System.Globalization.CultureInfo.InvariantCulture,
						System.Globalization.DateTimeStyles.None, out DateTime timestamp))
					{
						// Keep entries that are newer than 1 day
						if (timestamp >= cutoffTime)
						{
							validLines.Add(line);
						}
						else
						{
							removedCount++;
						}
					}
					else
					{
						// Keep lines with invalid timestamps (don't delete them)
						validLines.Add(line);
					}
				}
				else
				{
					// Keep lines that don't match expected format
					validLines.Add(line);
				}
			}

			// Write back only valid lines
			if (removedCount > 0)
			{
				File.WriteAllLines(logPath, validLines);
				Host.Actions.AddChatText($"[pkRadar] Cleaned up {removedCount} old debuff log entries (older than 1 day)", 5);
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText($"[pkRadar] Error cleaning debuff logs: {ex.Message}", 5);
		}
	}
}
