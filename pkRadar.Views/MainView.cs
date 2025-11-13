using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using Decal.Adapter.Wrappers;
using VirindiViewService;
using VirindiViewService.Controls;
using VirindiViewService.XMLParsers;
using MegaRadar.Data;

namespace MegaRadar.Views;

public class MainView : IDisposable
{
	private ViewProperties properties;

	private ControlGroup controls;

	public HudView View;

	private HudFixedLayout Wrapper;

	public HudTabView Tabs;

	private HudFixedLayout DefinedLayout;

	private HudFixedLayout MonsterLayout;

	private HudFixedLayout CorpseLayout;

	private HudFixedLayout MeleeLayout;

	private HudFixedLayout PortalLayout;

	private HudFixedLayout NPCLayout;

	private HudFixedLayout PkLayout;

	private HudFixedLayout FriendLayout;

	private HudFixedLayout TestLayout;

	private HudFixedLayout SettingLayout;

	private HudFixedLayout RelogLayout;

	private HudFixedLayout DeathTimersLayout;

	private HudFixedLayout CheatCentral;

	private HudFixedLayout OverrideLayout;

	public HudList DefinedList;

	public HudList MonsterList;

	public HudList CorpseList;

	public HudList MeleeList;

	public HudList PortalList;

	public HudList NPCList;

	public HudList PkList;

	public HudList FriendList;

	public HudList TestList0;

	public HudList TestList1;

	public HudList DeathTimersList;

	public HudList SettingList;

	public HudStaticText EnemiesLabel;

	public HudStaticText EnemiesNum;

	public HudStaticText FriendsLabel;

	public HudStaticText FriendsNum;

	public HudStaticText CoordsLabel;

	public HudStaticText PkLabel;

	public HudStaticText PkNum;

	public HudStaticText GuildLabel;

	public HudStaticText GuildNum;

	// PK List Headers
	public HudStaticText PkHeaderName;
	public HudStaticText PkHeaderCoords;
	public HudStaticText PkHeaderDist;
	public HudStaticText PkHeaderTarget;
	public HudStaticText PkHeaderYield;
	public HudStaticText PkHeaderLock;
	public HudStaticText PkHeaderDebuffs;
	public HudStaticText PkHeaderDel;

	public HudStaticText MeleeHeaderWielder;
	public HudStaticText MeleeHeaderWeapon;
	public HudStaticText MeleeHeaderBL;
	public HudStaticText MeleeHeaderLB;
	public HudStaticText MeleeHeaderCoords;
	public HudStaticText MeleeHeaderDist;
	public HudStaticText MeleeHeaderDel;

	// TestList0 (Enemies) Headers
	public HudStaticText Test0HeaderName;
	public HudStaticText Test0HeaderCoords;
	public HudStaticText Test0HeaderDist;
	public HudStaticText Test0HeaderTarget;
	public HudStaticText Test0HeaderYield;
    public HudStaticText Test0HeaderLock;
    public HudStaticText Test0HeaderDebuffs;
	public HudStaticText Test0HeaderDel;

	// TestList1 (Friends) Headers
	public HudStaticText Test1HeaderName;
	public HudStaticText Test1HeaderCoords;
	public HudStaticText Test1HeaderDist;
	public HudStaticText Test1HeaderHeal;
	public HudStaticText Test1HeaderStam;
	public HudStaticText Test1HeaderDel;

	// Guild List Headers
	public HudStaticText GuildHeaderName;
	public HudStaticText GuildHeaderCoords;
	public HudStaticText GuildHeaderDist;
	public HudStaticText GuildHeaderHeal;
	public HudStaticText GuildHeaderStam;
	public HudStaticText GuildHeaderDel;

	public HudStaticText ObjClassLbl;

	public HudCombo ObjClass;

	public HudStaticText CustomNameTxtLbl;

	public HudTextBox CustomNameTxt;

	public HudCheckBox ExactChk;

	public HudButton AddSelected;

	public HudButton AddCustom;

	public HudButton Rescan;

	public HudButton Reload;

	public HudCheckBox Mark;

	public HudCheckBox Beeper;

	public HudCheckBox Pointer;

	public HudCheckBox PkAlert;

	public HudCheckBox DebuffIcons;

	public HudCheckBox TargetHUD;

	public HudCheckBox WarDetect;

	public HudCheckBox DebuffLogging;

	public HudCheckBox TugakDetect;
	public HudCheckBox PkTagNotify;

	public HudCheckBox PortalTrackEnabled;
	public HudCheckBox PortalTrackToSelf;
	public HudCheckBox PortalTrackToAlleg;
	public HudCheckBox PortalTrackToFellow;

	public HudCheckBox TugakSoundEnabled;

	public HudCheckBox TargetLockedSoundEnabled;
	public HudCheckBox WarDetectSoundEnabled;

	public HudTextBox YieldSpellIDTextBox;
	public HudTextBox DeathTimerTextBox;

	public HudStaticText RelogRangeLabel;

	public HudStaticText RelogIntervalLabel;

	public HudStaticText RelogMeleeMacroLabel;

	public HudCheckBox RelogEnableCb;

	public HudCheckBox RelogRemoteLogCb;

	public HudCheckBox RelogHoldWindowCb;

	public HudCheckBox RelogLowCompCb;

	public HudCheckBox RelogVitaeCb;

	public HudCheckBox RelogDeathCb;

	public HudCheckBox RelogDeathAnnounceCb;

	public HudCheckBox RelogTier3RareCb;

	public HudCheckBox RelogFixBusy;

	public HudCheckBox RelogMove;

	public HudCheckBox RelogSpin;

	public HudCheckBox RelogMeleeToSpeed;

	public HudCheckBox Option1;

	public HudCheckBox Option2;

	public HudCheckBox Option3;

	public HudCheckBox Option4;

	public HudCheckBox Option5;

	public HudCheckBox Option6;

	public HudCheckBox Option7;

	public HudCheckBox Option8;

	public HudCheckBox Option9;

	public HudCheckBox Option10;

	public HudCheckBox Option11;

	public HudCheckBox Option12;

	public HudCheckBox Option13;

	public HudCheckBox Option14;

	public HudCheckBox Option15;

	public HudCheckBox Option16;

	public HudCheckBox Option17;

	public HudCheckBox Option18;

	public HudCheckBox Option19;

	public HudCheckBox Option20;

	public HudCheckBox Option21;

	public HudTextBox RelogRangeValue;

	public HudTextBox RelogIntervalValue;

	public HudList OverrideTrustedList;

	public HudTextBox OverridePlayerTxt;

	public HudButton OverrideLogBtn;

	private PluginHost Host;

	private XMLRepository DB;

	private bool Disposed = false;

	public MainView(PluginHost h, XMLRepository r, UI u)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		try
		{
			Host = h;
			DB = r;
			Decal3XMLParser val = new Decal3XMLParser();
			val.ParseFromResource("MegaRadar.Views.MainView.xml", out properties, out controls);
			Assembly assembly = GetType().Assembly;
			properties.Title = GetPluginName();
			properties.Icon = GetIcon();
			View = new HudView(properties, controls);
			ref HudFixedLayout wrapper = ref Wrapper;
			HudControl obj = View.Controls["Wrapper"];
			wrapper = (HudFixedLayout)(object)((obj is HudFixedLayout) ? obj : null);
			ref HudTabView tabs = ref Tabs;
			HudControl obj2 = View.Controls["Tabs"];
			tabs = (HudTabView)(object)((obj2 is HudTabView) ? obj2 : null);
			ref HudList definedList = ref DefinedList;
			HudControl obj3 = View.Controls["DefinedList"];
			definedList = (HudList)(object)((obj3 is HudList) ? obj3 : null);
			ref HudFixedLayout definedLayout = ref DefinedLayout;
			HudControl obj4 = View.Controls["DefinedLayout"];
			definedLayout = (HudFixedLayout)(object)((obj4 is HudFixedLayout) ? obj4 : null);
			ref HudList monsterList = ref MonsterList;
			HudControl obj5 = View.Controls["MonsterList"];
			monsterList = (HudList)(object)((obj5 is HudList) ? obj5 : null);
			ref HudFixedLayout monsterLayout = ref MonsterLayout;
			HudControl obj6 = View.Controls["MonsterLayout"];
			monsterLayout = (HudFixedLayout)(object)((obj6 is HudFixedLayout) ? obj6 : null);
			ref HudList corpseList = ref CorpseList;
			HudControl obj7 = View.Controls["CorpseList"];
			corpseList = (HudList)(object)((obj7 is HudList) ? obj7 : null);
			ref HudFixedLayout corpseLayout = ref CorpseLayout;
			HudControl obj8 = View.Controls["CorpseLayout"];
			corpseLayout = (HudFixedLayout)(object)((obj8 is HudFixedLayout) ? obj8 : null);
			ref HudList meleeList = ref MeleeList;
			HudControl obj8a = View.Controls["MeleeList"];
			meleeList = (HudList)(object)((obj8a is HudList) ? obj8a : null);
			ref HudFixedLayout meleeLayout = ref MeleeLayout;
			HudControl obj8b = View.Controls["MeleeLayout"];
			meleeLayout = (HudFixedLayout)(object)((obj8b is HudFixedLayout) ? obj8b : null);
			ref HudList portalList = ref PortalList;
			HudControl obj9 = View.Controls["PortalList"];
			portalList = (HudList)(object)((obj9 is HudList) ? obj9 : null);
			ref HudFixedLayout portalLayout = ref PortalLayout;
			HudControl obj10 = View.Controls["PortalLayout"];
			portalLayout = (HudFixedLayout)(object)((obj10 is HudFixedLayout) ? obj10 : null);
			ref HudList nPCList = ref NPCList;
			HudControl obj11 = View.Controls["NPCList"];
			nPCList = (HudList)(object)((obj11 is HudList) ? obj11 : null);
			ref HudFixedLayout nPCLayout = ref NPCLayout;
			HudControl obj12 = View.Controls["NPCLayout"];
			nPCLayout = (HudFixedLayout)(object)((obj12 is HudFixedLayout) ? obj12 : null);
			ref HudList pkList = ref PkList;
			HudControl obj13 = View.Controls["PkList"];
			pkList = (HudList)(object)((obj13 is HudList) ? obj13 : null);
			ref HudFixedLayout pkLayout = ref PkLayout;
			HudControl obj14 = View.Controls["PkLayout"];
			pkLayout = (HudFixedLayout)(object)((obj14 is HudFixedLayout) ? obj14 : null);
			ref HudStaticText pkLabel = ref PkLabel;
			HudControl obj15 = View.Controls["PkLabel"];
			pkLabel = (HudStaticText)(object)((obj15 is HudStaticText) ? obj15 : null);
			ref HudStaticText pkNum = ref PkNum;
			HudControl obj16 = View.Controls["PkNum"];
			pkNum = (HudStaticText)(object)((obj16 is HudStaticText) ? obj16 : null);
			ref HudList friendList = ref FriendList;
			HudControl obj17 = View.Controls["GuildList"];
			friendList = (HudList)(object)((obj17 is HudList) ? obj17 : null);
			ref HudFixedLayout friendLayout = ref FriendLayout;
			HudControl obj18 = View.Controls["GuildLayout"];
			friendLayout = (HudFixedLayout)(object)((obj18 is HudFixedLayout) ? obj18 : null);
			ref HudStaticText guildLabel = ref GuildLabel;
			HudControl obj19 = View.Controls["GuildLabel"];
			guildLabel = (HudStaticText)(object)((obj19 is HudStaticText) ? obj19 : null);
			ref HudStaticText guildNum = ref GuildNum;
			HudControl obj20 = View.Controls["GuildNum"];
			guildNum = (HudStaticText)(object)((obj20 is HudStaticText) ? obj20 : null);
			ref HudList testList = ref TestList0;
			HudControl obj21 = View.Controls["TestList0"];
			testList = (HudList)(object)((obj21 is HudList) ? obj21 : null);
			ref HudList testList2 = ref TestList1;
			HudControl obj22 = View.Controls["TestList1"];
			testList2 = (HudList)(object)((obj22 is HudList) ? obj22 : null);
			ref HudFixedLayout testLayout = ref TestLayout;
			HudControl obj23 = View.Controls["TestLayout"];
			testLayout = (HudFixedLayout)(object)((obj23 is HudFixedLayout) ? obj23 : null);
			ref HudStaticText enemiesLabel = ref EnemiesLabel;
			HudControl obj24 = View.Controls["EnemiesLabel"];
			enemiesLabel = (HudStaticText)(object)((obj24 is HudStaticText) ? obj24 : null);
			ref HudStaticText enemiesNum = ref EnemiesNum;
			HudControl obj25 = View.Controls["EnemiesNum"];
			enemiesNum = (HudStaticText)(object)((obj25 is HudStaticText) ? obj25 : null);
			ref HudStaticText friendsLabel = ref FriendsLabel;
			HudControl obj26 = View.Controls["FriendsLabel"];
			friendsLabel = (HudStaticText)(object)((obj26 is HudStaticText) ? obj26 : null);
			ref HudStaticText friendsNum = ref FriendsNum;
			HudControl obj27 = View.Controls["FriendsNum"];
			friendsNum = (HudStaticText)(object)((obj27 is HudStaticText) ? obj27 : null);
			ref HudStaticText coordsLabel = ref CoordsLabel;
			HudControl obj28 = View.Controls["CoordsLabel"];
			coordsLabel = (HudStaticText)(object)((obj28 is HudStaticText) ? obj28 : null);

			// Initialize PK List Headers
			ref HudStaticText pkHeaderName = ref PkHeaderName;
			HudControl pkh1 = View.Controls["PkHeaderName"];
			pkHeaderName = (HudStaticText)(object)((pkh1 is HudStaticText) ? pkh1 : null);
			ref HudStaticText pkHeaderCoords = ref PkHeaderCoords;
			HudControl pkh2 = View.Controls["PkHeaderCoords"];
			pkHeaderCoords = (HudStaticText)(object)((pkh2 is HudStaticText) ? pkh2 : null);
			ref HudStaticText pkHeaderDist = ref PkHeaderDist;
			HudControl pkh3 = View.Controls["PkHeaderDist"];
			pkHeaderDist = (HudStaticText)(object)((pkh3 is HudStaticText) ? pkh3 : null);
			ref HudStaticText pkHeaderTarget = ref PkHeaderTarget;
			HudControl pkh4 = View.Controls["PkHeaderTarget"];
			pkHeaderTarget = (HudStaticText)(object)((pkh4 is HudStaticText) ? pkh4 : null);
			ref HudStaticText pkHeaderYield = ref PkHeaderYield;
			HudControl pkh4a = View.Controls["PkHeaderYield"];
			pkHeaderYield = (HudStaticText)(object)((pkh4a is HudStaticText) ? pkh4a : null);
			ref HudStaticText pkHeaderLock = ref PkHeaderLock;
			HudControl pkh4b = View.Controls["PkHeaderLock"];
			pkHeaderLock = (HudStaticText)(object)((pkh4b is HudStaticText) ? pkh4b : null);
			ref HudStaticText pkHeaderDebuffs = ref PkHeaderDebuffs;
			HudControl pkh5 = View.Controls["PkHeaderDebuffs"];
			pkHeaderDebuffs = (HudStaticText)(object)((pkh5 is HudStaticText) ? pkh5 : null);
			ref HudStaticText pkHeaderDel = ref PkHeaderDel;
			HudControl pkh6 = View.Controls["PkHeaderDel"];
			pkHeaderDel = (HudStaticText)(object)((pkh6 is HudStaticText) ? pkh6 : null);

			// Initialize Melee List Headers
			ref HudStaticText meleeHeaderWielder = ref MeleeHeaderWielder;
			HudControl mh1 = View.Controls["MeleeHeaderWielder"];
			meleeHeaderWielder = (HudStaticText)(object)((mh1 is HudStaticText) ? mh1 : null);
			ref HudStaticText meleeHeaderWeapon = ref MeleeHeaderWeapon;
			HudControl mh2 = View.Controls["MeleeHeaderWeapon"];
			meleeHeaderWeapon = (HudStaticText)(object)((mh2 is HudStaticText) ? mh2 : null);
			ref HudStaticText meleeHeaderBL = ref MeleeHeaderBL;
			HudControl mh3 = View.Controls["MeleeHeaderBL"];
			meleeHeaderBL = (HudStaticText)(object)((mh3 is HudStaticText) ? mh3 : null);
			ref HudStaticText meleeHeaderLB = ref MeleeHeaderLB;
			HudControl mh4 = View.Controls["MeleeHeaderLB"];
			meleeHeaderLB = (HudStaticText)(object)((mh4 is HudStaticText) ? mh4 : null);
			ref HudStaticText meleeHeaderCoords = ref MeleeHeaderCoords;
			HudControl mh5 = View.Controls["MeleeHeaderCoords"];
			meleeHeaderCoords = (HudStaticText)(object)((mh5 is HudStaticText) ? mh5 : null);
			ref HudStaticText meleeHeaderDist = ref MeleeHeaderDist;
			HudControl mh6 = View.Controls["MeleeHeaderDist"];
			meleeHeaderDist = (HudStaticText)(object)((mh6 is HudStaticText) ? mh6 : null);
			ref HudStaticText meleeHeaderDel = ref MeleeHeaderDel;
			HudControl mh7 = View.Controls["MeleeHeaderDel"];
			meleeHeaderDel = (HudStaticText)(object)((mh7 is HudStaticText) ? mh7 : null);

			// Initialize TestList0 Headers
			ref HudStaticText test0HeaderName = ref Test0HeaderName;
			HudControl t0h1 = View.Controls["Test0HeaderName"];
			test0HeaderName = (HudStaticText)(object)((t0h1 is HudStaticText) ? t0h1 : null);
			ref HudStaticText test0HeaderCoords = ref Test0HeaderCoords;
			HudControl t0h2 = View.Controls["Test0HeaderCoords"];
			test0HeaderCoords = (HudStaticText)(object)((t0h2 is HudStaticText) ? t0h2 : null);
			ref HudStaticText test0HeaderDist = ref Test0HeaderDist;
			HudControl t0h3 = View.Controls["Test0HeaderDist"];
			test0HeaderDist = (HudStaticText)(object)((t0h3 is HudStaticText) ? t0h3 : null);
			ref HudStaticText test0HeaderTarget = ref Test0HeaderTarget;
			HudControl t0h4 = View.Controls["Test0HeaderTarget"];
			test0HeaderTarget = (HudStaticText)(object)((t0h4 is HudStaticText) ? t0h4 : null);
			ref HudStaticText test0HeaderYield = ref Test0HeaderYield;
			HudControl t0h4a = View.Controls["Test0HeaderYield"];
			test0HeaderYield = (HudStaticText)(object)((t0h4a is HudStaticText) ? t0h4a : null);
			ref HudStaticText test0HeaderLock = ref Test0HeaderLock;
            HudControl t0h4b = View.Controls["Test0HeaderLock"];
            test0HeaderLock = (HudStaticText)(object)((t0h4b is HudStaticText) ? t0h4b : null);
            ref HudStaticText test0HeaderDebuffs = ref Test0HeaderDebuffs;
			HudControl t0h5 = View.Controls["Test0HeaderDebuffs"];
			test0HeaderDebuffs = (HudStaticText)(object)((t0h5 is HudStaticText) ? t0h5 : null);
			ref HudStaticText test0HeaderDel = ref Test0HeaderDel;
			HudControl t0h6 = View.Controls["Test0HeaderDel"];
			test0HeaderDel = (HudStaticText)(object)((t0h6 is HudStaticText) ? t0h6 : null);

			// Initialize TestList1 Headers
			ref HudStaticText test1HeaderName = ref Test1HeaderName;
			HudControl t1h1 = View.Controls["Test1HeaderName"];
			test1HeaderName = (HudStaticText)(object)((t1h1 is HudStaticText) ? t1h1 : null);
			ref HudStaticText test1HeaderCoords = ref Test1HeaderCoords;
			HudControl t1h2 = View.Controls["Test1HeaderCoords"];
			test1HeaderCoords = (HudStaticText)(object)((t1h2 is HudStaticText) ? t1h2 : null);
			ref HudStaticText test1HeaderDist = ref Test1HeaderDist;
			HudControl t1h3 = View.Controls["Test1HeaderDist"];
			test1HeaderDist = (HudStaticText)(object)((t1h3 is HudStaticText) ? t1h3 : null);
			ref HudStaticText test1HeaderHeal = ref Test1HeaderHeal;
			HudControl t1h4 = View.Controls["Test1HeaderHeal"];
			test1HeaderHeal = (HudStaticText)(object)((t1h4 is HudStaticText) ? t1h4 : null);
			ref HudStaticText test1HeaderStam = ref Test1HeaderStam;
			HudControl t1h5 = View.Controls["Test1HeaderStam"];
			test1HeaderStam = (HudStaticText)(object)((t1h5 is HudStaticText) ? t1h5 : null);
			ref HudStaticText test1HeaderDel = ref Test1HeaderDel;
			HudControl t1h6 = View.Controls["Test1HeaderDel"];
			test1HeaderDel = (HudStaticText)(object)((t1h6 is HudStaticText) ? t1h6 : null);

			// Initialize Guild List Headers
			ref HudStaticText guildHeaderName = ref GuildHeaderName;
			HudControl gh1 = View.Controls["GuildHeaderName"];
			guildHeaderName = (HudStaticText)(object)((gh1 is HudStaticText) ? gh1 : null);
			ref HudStaticText guildHeaderCoords = ref GuildHeaderCoords;
			HudControl gh2 = View.Controls["GuildHeaderCoords"];
			guildHeaderCoords = (HudStaticText)(object)((gh2 is HudStaticText) ? gh2 : null);
			ref HudStaticText guildHeaderDist = ref GuildHeaderDist;
			HudControl gh3 = View.Controls["GuildHeaderDist"];
			guildHeaderDist = (HudStaticText)(object)((gh3 is HudStaticText) ? gh3 : null);
			ref HudStaticText guildHeaderHeal = ref GuildHeaderHeal;
			HudControl gh4 = View.Controls["GuildHeaderHeal"];
			guildHeaderHeal = (HudStaticText)(object)((gh4 is HudStaticText) ? gh4 : null);
			ref HudStaticText guildHeaderStam = ref GuildHeaderStam;
			HudControl gh5 = View.Controls["GuildHeaderStam"];
			guildHeaderStam = (HudStaticText)(object)((gh5 is HudStaticText) ? gh5 : null);
			ref HudStaticText guildHeaderDel = ref GuildHeaderDel;
			HudControl gh6 = View.Controls["GuildHeaderDel"];
			guildHeaderDel = (HudStaticText)(object)((gh6 is HudStaticText) ? gh6 : null);

			// Headers will use default UI color scheme (no explicit color set)

			ref HudList settingList = ref SettingList;
			HudControl obj29 = View.Controls["SettingList"];
			settingList = (HudList)(object)((obj29 is HudList) ? obj29 : null);
			ref HudFixedLayout settingLayout = ref SettingLayout;
			HudControl obj30 = View.Controls["SettingLayout"];
			settingLayout = (HudFixedLayout)(object)((obj30 is HudFixedLayout) ? obj30 : null);
			ref HudList deathTimersList = ref DeathTimersList;
			HudControl obj31 = View.Controls["DeathTimersList"];
			deathTimersList = (HudList)(object)((obj31 is HudList) ? obj31 : null);
						ref HudFixedLayout deathTimersLayout = ref DeathTimersLayout;
			HudControl obj32 = View.Controls["DeathTimersLayout"];
			deathTimersLayout = (HudFixedLayout)(object)((obj32 is HudFixedLayout) ? obj32 : null);
						ref HudStaticText objClassLbl = ref ObjClassLbl;
			HudControl obj33 = View.Controls["ObjClassLbl"];
			objClassLbl = (HudStaticText)(object)((obj33 is HudStaticText) ? obj33 : null);
			ref HudCombo objClass = ref ObjClass;
			HudControl obj34 = View.Controls["ObjClass"];
			objClass = (HudCombo)(object)((obj34 is HudCombo) ? obj34 : null);
			ref HudStaticText customNameTxtLbl = ref CustomNameTxtLbl;
			HudControl obj35 = View.Controls["CustomNameTxtLbl"];
			customNameTxtLbl = (HudStaticText)(object)((obj35 is HudStaticText) ? obj35 : null);
			ref HudTextBox customNameTxt = ref CustomNameTxt;
			HudControl obj36 = View.Controls["CustomNameTxt"];
			customNameTxt = (HudTextBox)(object)((obj36 is HudTextBox) ? obj36 : null);
			ref HudCheckBox exactChk = ref ExactChk;
			HudControl obj37 = View.Controls["ExactChk"];
			exactChk = (HudCheckBox)(object)((obj37 is HudCheckBox) ? obj37 : null);
			ref HudButton addSelected = ref AddSelected;
			HudControl obj38 = View.Controls["AddSelected"];
			addSelected = (HudButton)(object)((obj38 is HudButton) ? obj38 : null);
			ref HudButton addCustom = ref AddCustom;
			HudControl obj39 = View.Controls["AddCustom"];
			addCustom = (HudButton)(object)((obj39 is HudButton) ? obj39 : null);
			ref HudButton rescan = ref Rescan;
			HudControl obj40 = View.Controls["Rescan"];
			rescan = (HudButton)(object)((obj40 is HudButton) ? obj40 : null);
			ref HudButton reload = ref Reload;
			HudControl obj41 = View.Controls["Reload"];
			reload = (HudButton)(object)((obj41 is HudButton) ? obj41 : null);
			ref HudCheckBox beeper = ref Beeper;
			HudControl obj42 = View.Controls["Beeper"];
			beeper = (HudCheckBox)(object)((obj42 is HudCheckBox) ? obj42 : null);
			ref HudCheckBox mark = ref Mark;
			HudControl obj43 = View.Controls["Mark"];
			mark = (HudCheckBox)(object)((obj43 is HudCheckBox) ? obj43 : null);
			ref HudCheckBox pointer = ref Pointer;
			HudControl obj44 = View.Controls["Pointer"];
			pointer = (HudCheckBox)(object)((obj44 is HudCheckBox) ? obj44 : null);
			ref HudCheckBox pkAlert = ref PkAlert;
			HudControl obj45 = View.Controls["PkAlert"];
			pkAlert = (HudCheckBox)(object)((obj45 is HudCheckBox) ? obj45 : null);
			ref HudCheckBox debuffIcons = ref DebuffIcons;
			HudControl obj46 = View.Controls["DebuffIcons"];
			debuffIcons = (HudCheckBox)(object)((obj46 is HudCheckBox) ? obj46 : null);
			ref HudCheckBox targetHUD = ref TargetHUD;
			HudControl obj47 = View.Controls["TargetHUD"];
			targetHUD = (HudCheckBox)(object)((obj47 is HudCheckBox) ? obj47 : null);
			ref HudCheckBox warDetect = ref WarDetect;
			HudControl obj48 = View.Controls["WarDetect"];
			warDetect = (HudCheckBox)(object)((obj48 is HudCheckBox) ? obj48 : null);
			ref HudCheckBox debuffLogging = ref DebuffLogging;
			HudControl obj48a = View.Controls["DebuffLogging"];
			debuffLogging = (HudCheckBox)(object)((obj48a is HudCheckBox) ? obj48a : null);
			ref HudCheckBox tugakDetect = ref TugakDetect;
			HudControl obj48b = View.Controls["TugakDetect"];
			tugakDetect = (HudCheckBox)(object)((obj48b is HudCheckBox) ? obj48b : null);
		ref HudCheckBox pkTagNotify = ref PkTagNotify;
		HudControl obj48g = View.Controls["PkTagNotify"];
		pkTagNotify = (HudCheckBox)(object)((obj48g is HudCheckBox) ? obj48g : null);

			ref HudCheckBox portalTrackEnabled = ref PortalTrackEnabled;
			HudControl obj49a = View.Controls["PortalTrackEnabled"];
			portalTrackEnabled = (HudCheckBox)(object)((obj49a is HudCheckBox) ? obj49a : null);
			ref HudCheckBox portalTrackToSelf = ref PortalTrackToSelf;
			HudControl obj49b = View.Controls["PortalTrackToSelf"];
			portalTrackToSelf = (HudCheckBox)(object)((obj49b is HudCheckBox) ? obj49b : null);
			ref HudCheckBox portalTrackToAlleg = ref PortalTrackToAlleg;
			HudControl obj49c = View.Controls["PortalTrackToAlleg"];
			portalTrackToAlleg = (HudCheckBox)(object)((obj49c is HudCheckBox) ? obj49c : null);
			ref HudCheckBox portalTrackToFellow = ref PortalTrackToFellow;
			HudControl obj49d = View.Controls["PortalTrackToFellow"];
			portalTrackToFellow = (HudCheckBox)(object)((obj49d is HudCheckBox) ? obj49d : null);

			ref HudCheckBox tugakSoundEnabled = ref TugakSoundEnabled;
			HudControl obj48c = View.Controls["TugakSoundEnabled"];
			tugakSoundEnabled = (HudCheckBox)(object)((obj48c is HudCheckBox) ? obj48c : null);
			ref HudCheckBox targetLockedSoundEnabled = ref TargetLockedSoundEnabled;
			HudControl obj48d = View.Controls["TargetLockedSoundEnabled"];
			targetLockedSoundEnabled = (HudCheckBox)(object)((obj48d is HudCheckBox) ? obj48d : null);
		ref HudCheckBox warDetectSoundEnabled = ref WarDetectSoundEnabled;
		HudControl obj48f = View.Controls["WarDetectSoundEnabled"];
		warDetectSoundEnabled = (HudCheckBox)(object)((obj48f is HudCheckBox) ? obj48f : null);
			ref HudTextBox yieldSpellIDTextBox = ref YieldSpellIDTextBox;
			HudControl obj48e = View.Controls["YieldSpellIDTextBox"];
			yieldSpellIDTextBox = (HudTextBox)(object)((obj48e is HudTextBox) ? obj48e : null);
		ref HudTextBox deathTimerTextBox = ref DeathTimerTextBox;
		HudControl obj48h = View.Controls["DeathTimerTextBox"];
		deathTimerTextBox = (HudTextBox)(object)((obj48h is HudTextBox) ? obj48h : null);
			ref HudFixedLayout relogLayout = ref RelogLayout;
			HudControl obj49 = View.Controls["RelogLayout"];
			relogLayout = (HudFixedLayout)(object)((obj49 is HudFixedLayout) ? obj49 : null);
			ref HudCheckBox relogEnableCb = ref RelogEnableCb;
			HudControl obj50 = View.Controls["RelogEnableCb"];
			relogEnableCb = (HudCheckBox)(object)((obj50 is HudCheckBox) ? obj50 : null);
			ref HudStaticText relogRangeLabel = ref RelogRangeLabel;
			HudControl obj51 = View.Controls["RelogRange"];
			relogRangeLabel = (HudStaticText)(object)((obj51 is HudStaticText) ? obj51 : null);
			ref HudTextBox relogRangeValue = ref RelogRangeValue;
			HudControl obj52 = View.Controls["RelogRangeValue"];
			relogRangeValue = (HudTextBox)(object)((obj52 is HudTextBox) ? obj52 : null);
			ref HudStaticText relogIntervalLabel = ref RelogIntervalLabel;
			HudControl obj53 = View.Controls["RelogInterval"];
			relogIntervalLabel = (HudStaticText)(object)((obj53 is HudStaticText) ? obj53 : null);
			ref HudTextBox relogIntervalValue = ref RelogIntervalValue;
			HudControl obj54 = View.Controls["RelogIntervalValue"];
			relogIntervalValue = (HudTextBox)(object)((obj54 is HudTextBox) ? obj54 : null);
			ref HudCheckBox relogRemoteLogCb = ref RelogRemoteLogCb;
			HudControl obj55 = View.Controls["RelogRemoteLogCb"];
			relogRemoteLogCb = (HudCheckBox)(object)((obj55 is HudCheckBox) ? obj55 : null);
			ref HudCheckBox relogLowCompCb = ref RelogLowCompCb;
			HudControl obj56 = View.Controls["RelogLowCompCb"];
			relogLowCompCb = (HudCheckBox)(object)((obj56 is HudCheckBox) ? obj56 : null);
			ref HudCheckBox relogVitaeCb = ref RelogVitaeCb;
			HudControl obj57 = View.Controls["RelogVitaeCb"];
			relogVitaeCb = (HudCheckBox)(object)((obj57 is HudCheckBox) ? obj57 : null);
			ref HudCheckBox relogDeathCb = ref RelogDeathCb;
			HudControl obj58 = View.Controls["RelogDeathCb"];
			relogDeathCb = (HudCheckBox)(object)((obj58 is HudCheckBox) ? obj58 : null);
			ref HudCheckBox relogDeathAnnounceCb = ref RelogDeathAnnounceCb;
			HudControl obj59 = View.Controls["RelogDeathAnnounceCb"];
			relogDeathAnnounceCb = (HudCheckBox)(object)((obj59 is HudCheckBox) ? obj59 : null);
			ref HudCheckBox relogTier3RareCb = ref RelogTier3RareCb;
			HudControl obj58a = View.Controls["RelogTier3RareCb"];
			relogTier3RareCb = (HudCheckBox)(object)((obj58a is HudCheckBox) ? obj58a : null);
			ref HudStaticText relogMeleeMacroLabel = ref RelogMeleeMacroLabel;
			HudControl obj59a = View.Controls["RelogMeleeMacro"];
			relogMeleeMacroLabel = (HudStaticText)(object)((obj59a is HudStaticText) ? obj59a : null);
			ref HudCheckBox relogFixBusy = ref RelogFixBusy;
			HudControl obj60 = View.Controls["RelogFixBusyCb"];
			relogFixBusy = (HudCheckBox)(object)((obj60 is HudCheckBox) ? obj60 : null);
			ref HudCheckBox relogMove = ref RelogMove;
			HudControl obj61 = View.Controls["RelogMoveCb"];
			relogMove = (HudCheckBox)(object)((obj61 is HudCheckBox) ? obj61 : null);
			ref HudCheckBox relogSpin = ref RelogSpin;
			HudControl obj62 = View.Controls["RelogSpinCb"];
			relogSpin = (HudCheckBox)(object)((obj62 is HudCheckBox) ? obj62 : null);
			ref HudCheckBox relogMeleeToSpeed = ref RelogMeleeToSpeed;
			HudControl obj63 = View.Controls["RelogMeleeToSpeedCb"];
			relogMeleeToSpeed = (HudCheckBox)(object)((obj63 is HudCheckBox) ? obj63 : null);
			ref HudFixedLayout cheatCentral = ref CheatCentral;
			HudControl obj64 = View.Controls["CheatCentral"];
			CheatCentral = (HudFixedLayout)(object)((obj64 is HudFixedLayout) ? obj64 : null);
			ref HudCheckBox option = ref Option1;
			HudControl obj65 = View.Controls["Option1"];
			option = (HudCheckBox)(object)((obj65 is HudCheckBox) ? obj65 : null);
			ref HudCheckBox option2 = ref Option2;
			HudControl obj66 = View.Controls["Option2"];
			option2 = (HudCheckBox)(object)((obj66 is HudCheckBox) ? obj66 : null);
			ref HudCheckBox option3 = ref Option3;
			HudControl obj67 = View.Controls["Option3"];
			option3 = (HudCheckBox)(object)((obj67 is HudCheckBox) ? obj67 : null);
			ref HudCheckBox option4 = ref Option4;
			HudControl obj68 = View.Controls["Option4"];
			option4 = (HudCheckBox)(object)((obj68 is HudCheckBox) ? obj68 : null);
			ref HudCheckBox option5 = ref Option5;
			HudControl obj69 = View.Controls["Option5"];
			option5 = (HudCheckBox)(object)((obj69 is HudCheckBox) ? obj69 : null);
			ref HudCheckBox option6 = ref Option6;
			HudControl obj70 = View.Controls["Option6"];
			option6 = (HudCheckBox)(object)((obj70 is HudCheckBox) ? obj70 : null);
			ref HudCheckBox option7 = ref Option7;
			HudControl obj71 = View.Controls["Option7"];
			option7 = (HudCheckBox)(object)((obj71 is HudCheckBox) ? obj71 : null);
			ref HudCheckBox option8 = ref Option8;
			HudControl obj72 = View.Controls["Option8"];
			option8 = (HudCheckBox)(object)((obj72 is HudCheckBox) ? obj72 : null);
			ref HudCheckBox option9 = ref Option9;
			HudControl obj73 = View.Controls["Option9"];
			option9 = (HudCheckBox)(object)((obj73 is HudCheckBox) ? obj73 : null);
			ref HudCheckBox option10 = ref Option10;
			HudControl obj74 = View.Controls["Option10"];
			option10 = (HudCheckBox)(object)((obj74 is HudCheckBox) ? obj74 : null);
			ref HudCheckBox option11 = ref Option11;
			HudControl obj75 = View.Controls["Option11"];
			option11 = (HudCheckBox)(object)((obj75 is HudCheckBox) ? obj75 : null);
			ref HudCheckBox option12 = ref Option12;
			HudControl obj76 = View.Controls["Option12"];
			option12 = (HudCheckBox)(object)((obj76 is HudCheckBox) ? obj76 : null);
			ref HudCheckBox option13 = ref Option13;
			HudControl obj77 = View.Controls["Option13"];
			option13 = (HudCheckBox)(object)((obj77 is HudCheckBox) ? obj77 : null);
			ref HudCheckBox option14 = ref Option14;
			HudControl obj78 = View.Controls["Option14"];
			option14 = (HudCheckBox)(object)((obj78 is HudCheckBox) ? obj78 : null);
			ref HudCheckBox option15 = ref Option15;
			HudControl obj79 = View.Controls["Option15"];
			option15 = (HudCheckBox)(object)((obj79 is HudCheckBox) ? obj79 : null);
			ref HudCheckBox option16 = ref Option16;
			HudControl obj80 = View.Controls["Option16"];
			option16 = (HudCheckBox)(object)((obj80 is HudCheckBox) ? obj80 : null);
			ref HudCheckBox option17 = ref Option17;
			HudControl obj81 = View.Controls["Option17"];
			option17 = (HudCheckBox)(object)((obj81 is HudCheckBox) ? obj81 : null);
			ref HudCheckBox option18 = ref Option18;
			HudControl obj82 = View.Controls["Option18"];
			option18 = (HudCheckBox)(object)((obj82 is HudCheckBox) ? obj82 : null);
			ref HudCheckBox option19 = ref Option19;
			HudControl obj83 = View.Controls["Option19"];
			option19 = (HudCheckBox)(object)((obj83 is HudCheckBox) ? obj83 : null);
			ref HudCheckBox option20 = ref Option20;
			HudControl obj84 = View.Controls["Option20"];
			option20 = (HudCheckBox)(object)((obj84 is HudCheckBox) ? obj84 : null);
			ref HudCheckBox option21 = ref Option21;
			HudControl obj85 = View.Controls["Option21"];
			option21 = (HudCheckBox)(object)((obj85 is HudCheckBox) ? obj85 : null);
			ref HudFixedLayout overrideLayout = ref OverrideLayout;
			HudControl obj86 = View.Controls["OverrideLayout"];
			overrideLayout = (HudFixedLayout)(object)((obj86 is HudFixedLayout) ? obj86 : null);
			ref HudList overrideTrustedList = ref OverrideTrustedList;
			HudControl obj87 = View.Controls["OverrideTrustedList"];
			overrideTrustedList = (HudList)(object)((obj87 is HudList) ? obj87 : null);
			ref HudTextBox overridePlayerTxt = ref OverridePlayerTxt;
			HudControl obj88 = View.Controls["OverridePlayerTxt"];
			overridePlayerTxt = (HudTextBox)(object)((obj88 is HudTextBox) ? obj88 : null);
			ref HudButton overrideLogBtn = ref OverrideLogBtn;
			HudControl obj89 = View.Controls["OverrideLogBtn"];
			overrideLogBtn = (HudButton)(object)((obj89 is HudButton) ? obj89 : null);
			View.UserResizeable = true;
			View.MinimumClientArea = new Size(325, 225);
			Mark.Checked = u.UseMarkers;
			Pointer.Checked = u.UsePointer;
			Beeper.Checked = u.UseAlerts;
			PkAlert.Checked = u.UsePkAlerts;
			DebuffIcons.Checked = u.UseDebuffIcons;
			TargetHUD.Checked = u.UseTargetHUD;
			RelogVitaeCb.Checked = u.LogOnVitae;
			RelogRemoteLogCb.Checked = u.LogOnRemotePw;
			RelogLowCompCb.Checked = u.LogOnLowComps;
			RelogDeathCb.Checked = u.LogOnDeath;
			RelogDeathAnnounceCb.Checked = u.AnnounceDeath;
			RelogTier3RareCb.Checked = u.LogOnTier3Rare;
			RelogFixBusy.Checked = u.PeriodicFixBusy;
			RelogMove.Checked = u.PeriodicMove;
			RelogSpin.Checked = u.PeriodicSpin;
			RelogMeleeToSpeed.Checked = u.MeleeToSpeed;
			if (u.Width > 0)
			{
				((ViewProperties)View).Width = u.Width;
			}
			if (u.Height > 0)
			{
				((ViewProperties)View).Height = u.Height;
			}
			if (u.X >= 0 && u.Y >= 0)
			{
				View.Location = new Point(u.X, u.Y);
			}
			View.Resize += View_Resize;
			((HudControl)RelogRemoteLogCb).Visible = false;
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception36: " + ex.Message, 5);
			DB.RecordException(ex);
		}
	}

	private void View_Resize(object sender, EventArgs e)
	{
		try
		{
			int width = ((ViewProperties)View).Width;
			int height = ((ViewProperties)View).Height;
			int width2 = ((ViewProperties)View).Width;
			int num = ((ViewProperties)View).Height - 30;
			int num2 = 180;
			int num3 = 25;
			int num4 = 20;
			Wrapper.SetControlRect((HudControl)(object)Tabs, new Rectangle(0, 0, width, height));
			DefinedLayout.SetControlRect((HudControl)(object)DefinedList, new Rectangle(0, 0, width, height));
			MonsterLayout.SetControlRect((HudControl)(object)MonsterList, new Rectangle(0, 0, width, height));
			CorpseLayout.SetControlRect((HudControl)(object)CorpseList, new Rectangle(0, 0, width, height));
			MeleeLayout.SetControlRect((HudControl)(object)MeleeList, new Rectangle(0, 20, width, height - 20));
			PortalLayout.SetControlRect((HudControl)(object)PortalList, new Rectangle(0, 0, width, height));
			NPCLayout.SetControlRect((HudControl)(object)NPCList, new Rectangle(0, 0, width, height));
			TestLayout.SetControlRect((HudControl)(object)TestList0, new Rectangle(0, 15, width, num / 2 - 15));
			TestLayout.SetControlRect((HudControl)(object)TestList1, new Rectangle(0, num / 2 + 15, width, num / 2 - 30));
			TestLayout.SetControlRect((HudControl)(object)EnemiesLabel, new Rectangle(5, num - 15, 80, 25));
			TestLayout.SetControlRect((HudControl)(object)EnemiesNum, new Rectangle(85, num - 15, 30, 25));
			TestLayout.SetControlRect((HudControl)(object)FriendsLabel, new Rectangle(115, num - 15, 80, 25));
			TestLayout.SetControlRect((HudControl)(object)FriendsNum, new Rectangle(195, num - 15, 30, 25));
			TestLayout.SetControlRect((HudControl)(object)CoordsLabel, new Rectangle(225, num - 15, 110, 25));
			PkLayout.SetControlRect((HudControl)(object)PkList, new Rectangle(0, 15, width, num - 30));
			PkLayout.SetControlRect((HudControl)(object)PkLabel, new Rectangle(5, num - 15, 80, 25));
			PkLayout.SetControlRect((HudControl)(object)PkNum, new Rectangle(85, num - 15, 30, 25));
			FriendLayout.SetControlRect((HudControl)(object)FriendList, new Rectangle(0, 15, width, num - 30));
			FriendLayout.SetControlRect((HudControl)(object)GuildLabel, new Rectangle(5, num - 15, 80, 25));
			FriendLayout.SetControlRect((HudControl)(object)GuildNum, new Rectangle(85, num - 15, 30, 25));
			SettingLayout.SetControlRect((HudControl)(object)SettingList, new Rectangle(0, 0, width, height - num2));
			DeathTimersLayout.SetControlRect((HudControl)(object)DeathTimersList, new Rectangle(0, 0, width, height));
			CheatCentral.SetControlRect((HudControl)(object)CheatCentral, new Rectangle(0, 0, width, height));
			DefinedList.SetColumnWidth(1, width - 190);
			MonsterList.SetColumnWidth(1, width - 190);
			CorpseList.SetColumnWidth(1, width - 190);
			DeathTimersList.SetColumnWidth(1, width - 230);
			DeathTimersList.SetColumnWidth(3, 150);
			PortalList.SetColumnWidth(1, width - 190);
			NPCList.SetColumnWidth(1, width - 190);
			SettingList.SetColumnWidth(0, width - 300);
			// Reduce Name column to fit all columns: 95+40+16+16+16+110+16 = 309 fixed pixels
			// Use width - 313 to leave 4px margin for safety
			PkList.SetColumnWidth(0, width - 313);
			PkList.WPadding = 0;
			PkList.Padding = 0;
			PkList.WPaddingOuter = 0;
			// MeleeList - Wielder column is dynamic, others are fixed
			// Fixed columns: Weapon(110) + Spacer1(15) + BL(25) + LB(25) + Spacer2(15) + Coords(90) + Dist(50) + Del(30) = 360
			MeleeList.SetColumnWidth(0, width - 360);
			MeleeList.WPadding = 0;
			MeleeList.Padding = 0;
			MeleeList.WPaddingOuter = 0;
			TestList0.SetColumnWidth(0, width - 313);
			TestList0.WPadding = 0;
			TestList0.Padding = 0;
			TestList0.WPaddingOuter = 0;
			FriendList.SetColumnWidth(0, width - 295);
			FriendList.WPadding = 0;
			FriendList.Padding = 0;
			FriendList.WPaddingOuter = 0;
			TestList1.SetColumnWidth(0, width - 295);
			TestList1.WPadding = 0;
			TestList1.Padding = 0;
			TestList1.WPaddingOuter = 0;

			// Position headers dynamically based on actual column widths
			// Add 2px offset to account for list border
			int nameWidth = width - 313;
			int coordsStart = nameWidth + 2;
			int distStart = coordsStart + 95;
			int targetStart = distStart + 40;
			int yieldStart = targetStart + 16;
			int lockStart = yieldStart + 16;
			int debuffsStart = lockStart + 16;
			// Del must fit within width, so calculate from the right edge
			// Leave 2px margin from right edge
			int delWidth = 16;
			int delStart = width - delWidth - 14;
			// Adjust debuffs width to fit between debuffsStart and delStart
			int debuffsWidth = delStart - debuffsStart;

			// Position PkList headers
			if (PkHeaderName != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderName, new Rectangle(2, 0, nameWidth, 15));
			if (PkHeaderCoords != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderCoords, new Rectangle(coordsStart, 0, 95, 15));
			if (PkHeaderDist != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderDist, new Rectangle(distStart, 0, 40, 15));
			if (PkHeaderTarget != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderTarget, new Rectangle(targetStart, 0, 16, 15));
			if (PkHeaderYield != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderYield, new Rectangle(yieldStart, 0, 16, 15));
			if (PkHeaderLock != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderLock, new Rectangle(lockStart, 0, 16, 15));
			if (PkHeaderDebuffs != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderDebuffs, new Rectangle(debuffsStart, 0, debuffsWidth, 15));
			if (PkHeaderDel != null) PkLayout.SetControlRect((HudControl)(object)PkHeaderDel, new Rectangle(delStart, 0, delWidth, 15));

			// Position MeleeList headers with 5px offset for list border + internal spacing
			// Wielder is dynamic, other columns are fixed with spacers around BL/LB to center them
			int meleeWielderWidth = width - 360;
			int meleeWielderStart = 5;
			int meleeWeaponStart = meleeWielderStart + meleeWielderWidth;
			int meleeBLStart = meleeWeaponStart + 110 + 15; // After Weapon + Spacer1
			int meleeLBStart = meleeBLStart + 25;
			int meleeCoordsStart = meleeLBStart + 25 + 15; // After LB + Spacer2
			int meleeDistStart = meleeCoordsStart + 90;
			int meleeDelStart = meleeDistStart + 50;
			if (MeleeHeaderWielder != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderWielder, new Rectangle(meleeWielderStart, 0, meleeWielderWidth, 15));
			if (MeleeHeaderWeapon != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderWeapon, new Rectangle(meleeWeaponStart, 0, 110, 15));
			if (MeleeHeaderBL != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderBL, new Rectangle(meleeBLStart, 0, 25, 15));
			if (MeleeHeaderLB != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderLB, new Rectangle(meleeLBStart, 0, 25, 15));
			if (MeleeHeaderCoords != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderCoords, new Rectangle(meleeCoordsStart, 0, 90, 15));
			if (MeleeHeaderDist != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderDist, new Rectangle(meleeDistStart, 0, 50, 15));
			if (MeleeHeaderDel != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderDel, new Rectangle(meleeDelStart, 0, 30, 15));

			// Position TestList0 headers
			if (Test0HeaderName != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderName, new Rectangle(2, 0, nameWidth, 15));
			if (Test0HeaderCoords != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderCoords, new Rectangle(coordsStart, 0, 95, 15));
			if (Test0HeaderDist != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderDist, new Rectangle(distStart, 0, 40, 15));
			if (Test0HeaderTarget != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderTarget, new Rectangle(targetStart, 0, 16, 15));
			if (Test0HeaderYield != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderYield, new Rectangle(yieldStart, 0, 16, 15));
			if (Test0HeaderLock != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderLock, new Rectangle(lockStart, 0, 16, 15));
			if (Test0HeaderDebuffs != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderDebuffs, new Rectangle(debuffsStart, 0, debuffsWidth, 15));
			if (Test0HeaderDel != null) TestLayout.SetControlRect((HudControl)(object)Test0HeaderDel, new Rectangle(delStart, 0, delWidth, 15));

			// Position GuildList headers
			int healStart = targetStart;  // Guild/TestList1 don't have call target, just heal
			int stamStart = healStart + 16;
			int delStartGuild = stamStart + 16 + 78;  // 16 (stam) + 78 (filler) = 94

			// TestList1-specific offsets with extra padding for proper alignment
			int test1CoordsStart = coordsStart + 18;
			int test1DistStart = test1CoordsStart + 95;
			int test1HealStart = test1DistStart + 40;
			int test1StamStart = test1HealStart + 17;
			int test1DelStart = test1StamStart + 14 + 78;

			// Guild-specific offsets with extra padding for proper alignment (matching TestList1)
			int guildCoordsStart = coordsStart + 18;
			int guildDistStart = guildCoordsStart + 95;
			int guildHealStart = guildDistStart + 40;
			int guildStamStart = guildHealStart + 17;
			int guildDelStart = guildStamStart + 14 + 78;

			if (GuildHeaderName != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderName, new Rectangle(10, 0, nameWidth, 15));
			if (GuildHeaderCoords != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderCoords, new Rectangle(guildCoordsStart, 0, 95, 15));
			if (GuildHeaderDist != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderDist, new Rectangle(guildDistStart, 0, 40, 15));
			if (GuildHeaderHeal != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderHeal, new Rectangle(guildHealStart, 0, 16, 15));
			if (GuildHeaderStam != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderStam, new Rectangle(guildStamStart, 0, 16, 15));
			if (GuildHeaderDel != null) FriendLayout.SetControlRect((HudControl)(object)GuildHeaderDel, new Rectangle(guildDelStart, 0, 16, 15));

			// Position TestList1 headers at Y = num/2 (between the two lists) with extra padding
			if (Test1HeaderName != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderName, new Rectangle(10, num / 2, nameWidth, 15));
			if (Test1HeaderCoords != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderCoords, new Rectangle(test1CoordsStart, num / 2, 95, 15));
			if (Test1HeaderDist != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderDist, new Rectangle(test1DistStart, num / 2, 40, 15));
			if (Test1HeaderHeal != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderHeal, new Rectangle(test1HealStart, num / 2, 16, 15));
			if (Test1HeaderStam != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderStam, new Rectangle(test1StamStart, num / 2, 16, 15));
			if (Test1HeaderDel != null) TestLayout.SetControlRect((HudControl)(object)Test1HeaderDel, new Rectangle(test1DelStart, num / 2, 16, 15));

			// Wrap all GetControlRect calls in try-catch to prevent "Invalid control" exceptions
			try
			{
				Rectangle controlRect;
				if (ObjClassLbl != null)
				{
					controlRect = SettingLayout.GetControlRect((HudControl)(object)ObjClassLbl);
					SettingLayout.SetControlRect((HudControl)(object)ObjClassLbl, new Rectangle(controlRect.X, height - num2, controlRect.Width, controlRect.Height));
				}
				if (ObjClass != null)
				{
					controlRect = SettingLayout.GetControlRect((HudControl)(object)ObjClass);
				SettingLayout.SetControlRect((HudControl)(object)ObjClass, new Rectangle(controlRect.X, height - num2 + 15, controlRect.Width, controlRect.Height));
			}
			if (CustomNameTxtLbl != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)CustomNameTxtLbl);
				SettingLayout.SetControlRect((HudControl)(object)CustomNameTxtLbl, new Rectangle(controlRect.X, height - num2 + 35, controlRect.Width, controlRect.Height));
			}
			if (CustomNameTxt != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)CustomNameTxt);
				SettingLayout.SetControlRect((HudControl)(object)CustomNameTxt, new Rectangle(controlRect.X, height - num2 + 50, controlRect.Width, controlRect.Height));
			}
			if (ExactChk != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)ExactChk);
				SettingLayout.SetControlRect((HudControl)(object)ExactChk, new Rectangle(controlRect.X, height - num2 + 52, controlRect.Width, controlRect.Height));
			}
			if (AddSelected != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)AddSelected);
				SettingLayout.SetControlRect((HudControl)(object)AddSelected, new Rectangle(controlRect.X, height - num2 + 75, controlRect.Width, controlRect.Height));
			}
			if (AddCustom != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)AddCustom);
				SettingLayout.SetControlRect((HudControl)(object)AddCustom, new Rectangle(controlRect.X, height - num2 + 75, controlRect.Width, controlRect.Height));
			}
			if (Rescan != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)Rescan);
				SettingLayout.SetControlRect((HudControl)(object)Rescan, new Rectangle(controlRect.X, height - num2 + 75, controlRect.Width, controlRect.Height));
			}
			if (Reload != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)Reload);
				SettingLayout.SetControlRect((HudControl)(object)Reload, new Rectangle(controlRect.X, height - num2 + 75, controlRect.Width, controlRect.Height));
			}
			if (Beeper != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)Beeper);
				SettingLayout.SetControlRect((HudControl)(object)Beeper, new Rectangle(controlRect.X, height - num2 + 100, controlRect.Width, controlRect.Height));
			}
			if (Mark != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)Mark);
				SettingLayout.SetControlRect((HudControl)(object)Mark, new Rectangle(controlRect.X, height - num2 + 100, controlRect.Width, controlRect.Height));
			}
			if (TargetHUD != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)TargetHUD);
				SettingLayout.SetControlRect((HudControl)(object)TargetHUD, new Rectangle(controlRect.X, height - num2 + 100, controlRect.Width, controlRect.Height));
			}
			if (Pointer != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)Pointer);
				SettingLayout.SetControlRect((HudControl)(object)Pointer, new Rectangle(controlRect.X, height - num2 + 118, controlRect.Width, controlRect.Height));
			}
			if (PkAlert != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)PkAlert);
				SettingLayout.SetControlRect((HudControl)(object)PkAlert, new Rectangle(controlRect.X, height - num2 + 118, controlRect.Width, controlRect.Height));
			}
			if (DebuffIcons != null)
			{
				controlRect = SettingLayout.GetControlRect((HudControl)(object)DebuffIcons);
				SettingLayout.SetControlRect((HudControl)(object)DebuffIcons, new Rectangle(controlRect.X, height - num2 + 118, controlRect.Width, controlRect.Height));
			}
			if (RelogEnableCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogEnableCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogEnableCb, new Rectangle(controlRect.X, 10, controlRect.Width, controlRect.Height));
			}
			if (RelogRangeLabel != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogRangeLabel);
				RelogLayout.SetControlRect((HudControl)(object)RelogRangeLabel, new Rectangle(controlRect.X, 10 + num3, controlRect.Width, controlRect.Height));
			}
			if (RelogRangeValue != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogRangeValue);
				RelogLayout.SetControlRect((HudControl)(object)RelogRangeValue, new Rectangle(controlRect.X, 10 + num3, controlRect.Width, controlRect.Height));
			}
			if (RelogIntervalLabel != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogIntervalLabel);
				RelogLayout.SetControlRect((HudControl)(object)RelogIntervalLabel, new Rectangle(controlRect.X, 10 + num3, controlRect.Width, controlRect.Height));
			}
			if (RelogIntervalValue != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogIntervalValue);
				RelogLayout.SetControlRect((HudControl)(object)RelogIntervalValue, new Rectangle(controlRect.X, 10 + num3, controlRect.Width, controlRect.Height));
			}
			if (RelogRemoteLogCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogRemoteLogCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogRemoteLogCb, new Rectangle(controlRect.X, 10 + num3 * 2, controlRect.Width, controlRect.Height));
			}
			if (RelogLowCompCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogLowCompCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogLowCompCb, new Rectangle(controlRect.X, 10 + num3 * 2, controlRect.Width, controlRect.Height));
			}
			if (RelogVitaeCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogVitaeCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogVitaeCb, new Rectangle(controlRect.X, 10 + num3 * 3, controlRect.Width, controlRect.Height));
			}
			if (RelogDeathCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogDeathCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogDeathCb, new Rectangle(controlRect.X, 10 + num3 * 3, controlRect.Width, controlRect.Height));
			}
			if (RelogDeathAnnounceCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogDeathAnnounceCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogDeathAnnounceCb, new Rectangle(controlRect.X, 10 + num3 * 4, controlRect.Width, controlRect.Height));
			}
			if (RelogTier3RareCb != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogTier3RareCb);
				RelogLayout.SetControlRect((HudControl)(object)RelogTier3RareCb, new Rectangle(controlRect.X, 10 + num3 * 4, controlRect.Width, controlRect.Height));
			}
			if (RelogMeleeMacroLabel != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogMeleeMacroLabel);
				RelogLayout.SetControlRect((HudControl)(object)RelogMeleeMacroLabel, new Rectangle(controlRect.X, 10 + num3 * 5, controlRect.Width, controlRect.Height));
			}
			if (RelogFixBusy != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogFixBusy);
				RelogLayout.SetControlRect((HudControl)(object)RelogFixBusy, new Rectangle(controlRect.X, 10 + num3 * 6, controlRect.Width, controlRect.Height));
			}
			if (RelogMove != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogMove);
				RelogLayout.SetControlRect((HudControl)(object)RelogMove, new Rectangle(controlRect.X, 10 + num3 * 6, controlRect.Width, controlRect.Height));
			}
			if (RelogSpin != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogSpin);
				RelogLayout.SetControlRect((HudControl)(object)RelogSpin, new Rectangle(controlRect.X, 10 + num3 * 7, controlRect.Width, controlRect.Height));
			}
			if (RelogMeleeToSpeed != null)
			{
				controlRect = RelogLayout.GetControlRect((HudControl)(object)RelogMeleeToSpeed);
				RelogLayout.SetControlRect((HudControl)(object)RelogMeleeToSpeed, new Rectangle(controlRect.X, 10 + num3 * 7, controlRect.Width, controlRect.Height));
			}
			((HudControl)CheatCentral).Visible = false;
			if (Option1 != null)
			{
				controlRect = CheatCentral.GetControlRect((HudControl)(object)Option1);
				CheatCentral.SetControlRect((HudControl)(object)Option1, new Rectangle(controlRect.X, 5, controlRect.Width, controlRect.Height));
			}
			if (Option2 != null)
			{
				controlRect = CheatCentral.GetControlRect((HudControl)(object)Option2);
				CheatCentral.SetControlRect((HudControl)(object)Option2, new Rectangle(controlRect.X, 5, controlRect.Width, controlRect.Height));
			}
			if (Option3 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option3); CheatCentral.SetControlRect((HudControl)(object)Option3, new Rectangle(controlRect.X, 5 + num4, controlRect.Width, controlRect.Height)); }
			if (Option4 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option4); CheatCentral.SetControlRect((HudControl)(object)Option4, new Rectangle(controlRect.X, 5 + num4, controlRect.Width, controlRect.Height)); }
			if (Option5 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option5); CheatCentral.SetControlRect((HudControl)(object)Option5, new Rectangle(controlRect.X, 5 + num4 * 2, controlRect.Width, controlRect.Height)); }
			if (Option6 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option6); CheatCentral.SetControlRect((HudControl)(object)Option6, new Rectangle(controlRect.X, 5 + num4 * 2, controlRect.Width, controlRect.Height)); }
			if (Option7 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option7); CheatCentral.SetControlRect((HudControl)(object)Option7, new Rectangle(controlRect.X, 5 + num4 * 3, controlRect.Width, controlRect.Height)); }
			if (Option8 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option8); CheatCentral.SetControlRect((HudControl)(object)Option8, new Rectangle(controlRect.X, 5 + num4 * 3, controlRect.Width, controlRect.Height)); }
			if (Option9 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option9); CheatCentral.SetControlRect((HudControl)(object)Option9, new Rectangle(controlRect.X, 5 + num4 * 4, controlRect.Width, controlRect.Height)); }
			if (Option10 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option10); CheatCentral.SetControlRect((HudControl)(object)Option10, new Rectangle(controlRect.X, 5 + num4 * 4, controlRect.Width, controlRect.Height)); }
			if (Option11 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option11); CheatCentral.SetControlRect((HudControl)(object)Option11, new Rectangle(controlRect.X, 5 + num4 * 5, controlRect.Width, controlRect.Height)); }
			if (Option12 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option12); CheatCentral.SetControlRect((HudControl)(object)Option12, new Rectangle(controlRect.X, 5 + num4 * 5, controlRect.Width, controlRect.Height)); }
			if (Option13 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option13); CheatCentral.SetControlRect((HudControl)(object)Option13, new Rectangle(controlRect.X, 5 + num4 * 6, controlRect.Width, controlRect.Height)); }
			if (Option14 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option14); CheatCentral.SetControlRect((HudControl)(object)Option14, new Rectangle(controlRect.X, 5 + num4 * 6, controlRect.Width, controlRect.Height)); }
			if (Option15 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option15); CheatCentral.SetControlRect((HudControl)(object)Option15, new Rectangle(controlRect.X, 5 + num4 * 7, controlRect.Width, controlRect.Height)); }
			if (Option16 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option16); CheatCentral.SetControlRect((HudControl)(object)Option16, new Rectangle(controlRect.X, 5 + num4 * 7, controlRect.Width, controlRect.Height)); }
			if (Option17 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option17); CheatCentral.SetControlRect((HudControl)(object)Option17, new Rectangle(controlRect.X, 5 + num4 * 8, controlRect.Width, controlRect.Height)); }
			if (Option18 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option18); CheatCentral.SetControlRect((HudControl)(object)Option18, new Rectangle(controlRect.X, 5 + num4 * 8, controlRect.Width, controlRect.Height)); }
			if (Option19 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option19); CheatCentral.SetControlRect((HudControl)(object)Option19, new Rectangle(controlRect.X, 5 + num4 * 9, controlRect.Width, controlRect.Height)); }
			if (Option20 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option20); CheatCentral.SetControlRect((HudControl)(object)Option20, new Rectangle(controlRect.X, 5 + num4 * 9, controlRect.Width, controlRect.Height)); }
			if (Option21 != null) { controlRect = CheatCentral.GetControlRect((HudControl)(object)Option21); CheatCentral.SetControlRect((HudControl)(object)Option21, new Rectangle(controlRect.X, 5 + num4 * 10, controlRect.Width, controlRect.Height)); }
			}
			catch (Exception innerEx)
			{
				// Silently ignore "Invalid control" errors from GetControlRect
			}
		}
		catch (Exception ex)
		{
			Host.Actions.AddChatText("Radar Exception37: " + ex.Message + " | " + ex.StackTrace, 5);
			DB.RecordException(ex);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!Disposed)
		{
			if (disposing && View != null)
			{
				((ViewProperties)View).Dispose();
			}
			Disposed = true;
		}
	}

	public ACImage GetIcon()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ACImage result = null;
		try
		{
			Assembly assembly = typeof(MainView).Assembly;
			using Stream stream = assembly.GetManifestResourceStream("MegaRadar.Images.icon.png");
			if (stream != null)
			{
				using Bitmap bitmap = new Bitmap(stream);
				result = new ACImage(bitmap);
			}
		}
		catch (Exception ex)
		{
			new XMLRepository().RecordException(ex);
		}
		return result;
	}

	public string GetPluginName()
	{
		string result = string.Empty;
		try
		{
			Assembly assembly = typeof(MainView).Assembly;
			result = $"{assembly.GetName().Name} v{assembly.GetName().Version.Major}.{assembly.GetName().Version.Minor}";
		}
		catch (Exception ex)
		{
			new XMLRepository().RecordException(ex);
		}
		return result;
	}

	public void SetNumberOfEnemies(int number)
	{
		EnemiesNum.Text = number.ToString("G");
		PkNum.Text = number.ToString("G");
	}

	public void SetNumberOfFriends(int number)
	{
		FriendsNum.Text = number.ToString("G");
		GuildNum.Text = number.ToString("G");
	}

	public void SetCoordinates(string coordinates)
	{
		CoordsLabel.Text = coordinates;
	}
}
