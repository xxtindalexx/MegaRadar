using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Decal.Adapter;
using Decal.Adapter.Wrappers;

namespace MegaRadar.Data;

public class XMLRepository
{
	private string SettingFile;

	private string CharacterName;

	public XMLRepository()
	{
		SettingFile = GetSettingFolder() + "Setting.xml";
		CharacterName = "";
	}

	public void SetCharacterName(string lCharName)
	{
		CharacterName = lCharName;
	}

	public int AddEnemy(Entry Obj)
	{
		int result = -1;
		try
		{
			if (Obj != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				if (File.Exists(SettingFile))
				{
					xmlDocument.Load(SettingFile);
				}
				if (xmlDocument.DocumentElement == null)
				{
					XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
					XmlElement documentElement = xmlDocument.DocumentElement;
					xmlDocument.InsertBefore(newChild, documentElement);
					xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/Enemies");
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Enemies", string.Empty));
					xmlDocument.DocumentElement.AppendChild(xmlNode);
				}
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Enemy", string.Empty);
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ID", string.Empty);
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "Name", string.Empty);
				XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ExactMatch", string.Empty);
				XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "ObjectClass", string.Empty);
				result = GetNextEnemyID();
				xmlNode3.InnerText = result.ToString();
				xmlNode4.InnerText = ((Obj.Name != null) ? Obj.Name : string.Empty);
				xmlNode5.InnerText = Obj.ExactMatch.ToString();
				xmlNode6.InnerText = ((Obj.ObjectClass != null) ? Obj.ObjectClass : string.Empty);
				xmlNode.AppendChild(xmlNode2);
				xmlNode2.AppendChild(xmlNode3);
				xmlNode2.AppendChild(xmlNode4);
				xmlNode2.AppendChild(xmlNode5);
				xmlNode2.AppendChild(xmlNode6);
				xmlDocument.Save(SettingFile);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception1: " + ex.Message, 5);
			RecordException(ex);
			result = -1;
		}
		return result;
	}

	public bool DeleteEnemy(int Id)
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/Settings/Enemies", Id));
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode($"/Settings/Enemies/Enemy[ID={Id}]");
			if (xmlNode != null && xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				xmlDocument.Save(SettingFile);
				result = true;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception2: " + ex.Message, 5);
			RecordException(ex);
		}
		return result;
	}

	public Entry[] GetEnemies()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Settings/Enemies/Enemy");
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Enemies/Enemy"))
			{
				try
				{
					Entry entry = new Entry();
					entry.ID = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					entry.Name = ((item.SelectSingleNode("Name") != null) ? item.SelectSingleNode("Name").InnerText : string.Empty);
					entry.ObjectClass = ((item.SelectSingleNode("ObjectClass") != null) ? item.SelectSingleNode("ObjectClass").InnerText : string.Empty);
					entry.ExactMatch = item.SelectSingleNode("ExactMatch") != null && Convert.ToBoolean(item.SelectSingleNode("ExactMatch").InnerText);
					list.Add(entry);
				}
				catch (Exception ex)
				{
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception5: " + ex2.Message, 5);
			RecordException(ex2);
		}
		list.Sort((Entry x, Entry y) => x.Name.CompareTo(y.Name));
		return list.ToArray();
	}

	private int GetNextEnemyID()
	{
		int num = 0;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Enemies/Enemy"))
			{
				try
				{
					int num2 = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					num = ((num2 > num) ? num2 : num);
				}
				catch (Exception ex)
				{
					CoreManager.Current.Actions.AddChatText("Radar Exception7: " + ex.Message, 5);
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception8: " + ex2.Message, 5);
			RecordException(ex2);
		}
		return num + 1;
	}

	public int AddFriend(Entry Obj)
	{
		int result = -1;
		try
		{
			if (Obj != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				if (File.Exists(SettingFile))
				{
					xmlDocument.Load(SettingFile);
				}
				if (xmlDocument.DocumentElement == null)
				{
					XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
					XmlElement documentElement = xmlDocument.DocumentElement;
					xmlDocument.InsertBefore(newChild, documentElement);
					xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/Friends");
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Friends", string.Empty));
					xmlDocument.DocumentElement.AppendChild(xmlNode);
				}
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Friend", string.Empty);
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ID", string.Empty);
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "Name", string.Empty);
				XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ExactMatch", string.Empty);
				XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "ObjectClass", string.Empty);
				result = GetNextFriendID();
				xmlNode3.InnerText = result.ToString();
				xmlNode4.InnerText = ((Obj.Name != null) ? Obj.Name : string.Empty);
				xmlNode5.InnerText = Obj.ExactMatch.ToString();
				xmlNode6.InnerText = ((Obj.ObjectClass != null) ? Obj.ObjectClass : string.Empty);
				xmlNode.AppendChild(xmlNode2);
				xmlNode2.AppendChild(xmlNode3);
				xmlNode2.AppendChild(xmlNode4);
				xmlNode2.AppendChild(xmlNode5);
				xmlNode2.AppendChild(xmlNode6);
				xmlDocument.Save(SettingFile);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception1: " + ex.Message, 5);
			RecordException(ex);
			result = -1;
		}
		return result;
	}

	public bool DeleteFriend(int Id)
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/Settings/Friends", Id));
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode($"/Settings/Friends/Friend[ID={Id}]");
			if (xmlNode != null && xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				xmlDocument.Save(SettingFile);
				result = true;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception2: " + ex.Message, 5);
			RecordException(ex);
		}
		return result;
	}

	public Entry[] GetFriends()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Settings/Friends/Friend");
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Friends/Friend"))
			{
				try
				{
					Entry entry = new Entry();
					entry.ID = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					entry.Name = ((item.SelectSingleNode("Name") != null) ? item.SelectSingleNode("Name").InnerText : string.Empty);
					entry.ObjectClass = ((item.SelectSingleNode("ObjectClass") != null) ? item.SelectSingleNode("ObjectClass").InnerText : string.Empty);
					entry.ExactMatch = item.SelectSingleNode("ExactMatch") != null && Convert.ToBoolean(item.SelectSingleNode("ExactMatch").InnerText);
					list.Add(entry);
				}
				catch (Exception ex)
				{
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception5: " + ex2.Message, 5);
			RecordException(ex2);
		}
		list.Sort((Entry x, Entry y) => x.Name.CompareTo(y.Name));
		return list.ToArray();
	}

	private int GetNextFriendID()
	{
		int num = 0;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Friends/Friend"))
			{
				try
				{
					int num2 = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					num = ((num2 > num) ? num2 : num);
				}
				catch (Exception ex)
				{
					CoreManager.Current.Actions.AddChatText("Radar Exception7: " + ex.Message, 5);
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception8: " + ex2.Message, 5);
			RecordException(ex2);
		}
		return num + 1;
	}

	public void SetLoggingInFlag()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			if (xmlDocument.DocumentElement == null)
			{
				XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
				XmlElement documentElement = xmlDocument.DocumentElement;
				xmlDocument.InsertBefore(newChild, documentElement);
				xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/LoginState");
			if (xmlNode == null)
			{
				xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LoginState", string.Empty));
				xmlDocument.DocumentElement.AppendChild(xmlNode);
			}
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Status", "BUSY");
			xmlNode.InnerText = "BUSY";
			xmlDocument.Save(SettingFile);
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception1: " + ex.Message, 5);
			RecordException(ex);
		}
	}

	public void ClearLoggingInFlag()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			if (xmlDocument.DocumentElement == null)
			{
				XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
				XmlElement documentElement = xmlDocument.DocumentElement;
				xmlDocument.InsertBefore(newChild, documentElement);
				xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/LoginState");
			if (xmlNode == null)
			{
				xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LoginState", string.Empty));
				xmlDocument.DocumentElement.AppendChild(xmlNode);
			}
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Status", "IDLE");
			xmlNode.InnerText = "IDLE";
			xmlDocument.Save(SettingFile);
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception1: " + ex.Message, 5);
			RecordException(ex);
		}
	}

	public bool GetLoggingInFlag()
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Settings");
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings"))
			{
				try
				{
					string innerText = item.SelectSingleNode("LoginState").InnerText;
					if (innerText == "BUSY")
					{
						result = true;
					}
					CoreManager.Current.Actions.AddChatText("LoginState = : " + innerText, 5);
				}
				catch (Exception ex)
				{
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception5: " + ex2.Message, 5);
			RecordException(ex2);
		}
		return result;
	}

	public int AddEntry(Entry Obj)
	{
		int result = -1;
		try
		{
			if (Obj != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				if (File.Exists(SettingFile))
				{
					xmlDocument.Load(SettingFile);
				}
				if (xmlDocument.DocumentElement == null)
				{
					XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
					XmlElement documentElement = xmlDocument.DocumentElement;
					xmlDocument.InsertBefore(newChild, documentElement);
					xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/Entries");
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Entries", string.Empty));
					xmlDocument.DocumentElement.AppendChild(xmlNode);
				}
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Entry", string.Empty);
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ID", string.Empty);
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "Name", string.Empty);
				XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ExactMatch", string.Empty);
				XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "ObjectClass", string.Empty);
				result = GetNextID();
				xmlNode3.InnerText = result.ToString();
				xmlNode4.InnerText = ((Obj.Name != null) ? Obj.Name : string.Empty);
				xmlNode5.InnerText = Obj.ExactMatch.ToString();
				xmlNode6.InnerText = ((Obj.ObjectClass != null) ? Obj.ObjectClass : string.Empty);
				xmlNode.AppendChild(xmlNode2);
				xmlNode2.AppendChild(xmlNode3);
				xmlNode2.AppendChild(xmlNode4);
				xmlNode2.AppendChild(xmlNode5);
				xmlNode2.AppendChild(xmlNode6);
				xmlDocument.Save(SettingFile);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception1: " + ex.Message, 5);
			RecordException(ex);
			result = -1;
		}
		return result;
	}

	public bool DeleteEntry(int Id)
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/Settings/Entries", Id));
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode($"/Settings/Entries/Entry[ID={Id}]");
			if (xmlNode != null && xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				xmlDocument.Save(SettingFile);
				result = true;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception2: " + ex.Message, 5);
			RecordException(ex);
		}
		return result;
	}

	public bool SaveUI(UI Obj)
	{
		bool result = false;
		if (!Obj.PlayerName.Equals("LoginNotComplete", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				if (Obj != null && Obj.ServerName != null && Obj.PlayerName != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					if (File.Exists(SettingFile))
					{
						xmlDocument.Load(SettingFile);
					}
					if (xmlDocument.DocumentElement == null)
					{
						XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
						XmlElement documentElement = xmlDocument.DocumentElement;
						xmlDocument.InsertBefore(newChild, documentElement);
						xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
					}
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/Players");
					XmlNode xmlNode2 = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{Obj.ServerName}\" and @Name=\"{Obj.PlayerName}\"]");
					if (xmlNode == null)
					{
						xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Players", string.Empty));
						xmlDocument.DocumentElement.AppendChild(xmlNode);
					}
					if (xmlNode2 == null)
					{
						xmlNode2 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Player", string.Empty));
						XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
						xmlAttribute.Value = Obj.PlayerName;
						xmlNode2.Attributes.Append(xmlAttribute);
						xmlAttribute = xmlDocument.CreateAttribute("Server");
						xmlAttribute.Value = Obj.ServerName;
						xmlNode2.Attributes.Append(xmlAttribute);
						xmlNode.AppendChild(xmlNode2);
					}
					XmlNode xmlNode3 = xmlNode2.SelectSingleNode("Width");
					XmlNode xmlNode4 = xmlNode2.SelectSingleNode("Height");
					XmlNode xmlNode5 = xmlNode2.SelectSingleNode("X");
					XmlNode xmlNode6 = xmlNode2.SelectSingleNode("Y");
					XmlNode xmlNode7 = xmlNode2.SelectSingleNode("UsePointer");
					XmlNode xmlNode8 = xmlNode2.SelectSingleNode("UseMarkers");
					XmlNode xmlNode9 = xmlNode2.SelectSingleNode("UseAlerts");
					XmlNode xmlNode10 = xmlNode2.SelectSingleNode("UsePkAlerts");
					XmlNode xmlNode11 = xmlNode2.SelectSingleNode("UseDebuffIcons");
					XmlNode xmlNode12 = xmlNode2.SelectSingleNode("UseTargetHUD");
					XmlNode xmlNode13 = xmlNode2.SelectSingleNode("LogOnVitae");
					XmlNode xmlNode14 = xmlNode2.SelectSingleNode("LogOnLowComps");
					XmlNode xmlNode15 = xmlNode2.SelectSingleNode("LogOnRemotePw");
					XmlNode xmlNode16 = xmlNode2.SelectSingleNode("LogOnDeath");
					XmlNode xmlNode17 = xmlNode2.SelectSingleNode("AnnounceDeath");
					XmlNode xmlNode18 = xmlNode2.SelectSingleNode("PeriodicFixBusy");
					XmlNode xmlNode19 = xmlNode2.SelectSingleNode("PeriodicMove");
					XmlNode xmlNode20 = xmlNode2.SelectSingleNode("PeriodicSpin");
					XmlNode xmlNode21 = xmlNode2.SelectSingleNode("MeleeToSpeed");
					XmlNode xmlNode22 = xmlNode2.SelectSingleNode("RelogRange");
					XmlNode xmlNode23 = xmlNode2.SelectSingleNode("RelogInterval");
					XmlNode xmlNode24 = xmlNode2.SelectSingleNode("AutoLockEnabled");
					XmlNode xmlNode25 = xmlNode2.SelectSingleNode("WarDetectEnabled");
					XmlNode xmlNode26 = xmlNode2.SelectSingleNode("DebuffLoggingEnabled");
					XmlNode xmlNode27 = xmlNode2.SelectSingleNode("TugakDetectEnabled");
					XmlNode xmlNode28 = xmlNode2.SelectSingleNode("LogOnTier3Rare");
					XmlNode xmlNode29 = xmlNode2.SelectSingleNode("UseMiniHud");
					XmlNode xmlNode30 = xmlNode2.SelectSingleNode("TugakSoundEnabled");
					XmlNode xmlNode31 = xmlNode2.SelectSingleNode("TargetLockedSoundEnabled");
				XmlNode xmlNode32 = xmlNode2.SelectSingleNode("WarDetectSoundEnabled");
			XmlNode xmlNode34 = xmlNode2.SelectSingleNode("PkTagNotifyEnabled");
			XmlNode xmlNode35 = xmlNode2.SelectSingleNode("DeathTimerMinutes");
					XmlNode xmlNode33 = xmlNode2.SelectSingleNode("YieldSpellID");
					XmlNode xmlNode36 = xmlNode2.SelectSingleNode("PortalTrackEnabled");
					XmlNode xmlNode37 = xmlNode2.SelectSingleNode("PortalTrackToSelf");
					XmlNode xmlNode38 = xmlNode2.SelectSingleNode("PortalTrackToAlleg");
					XmlNode xmlNode39 = xmlNode2.SelectSingleNode("PortalTrackToFellow");
					if (xmlNode3 == null)
					{
						xmlNode3 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Width", string.Empty));
						xmlNode2.AppendChild(xmlNode3);
					}
					if (xmlNode4 == null)
					{
						xmlNode4 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Height", string.Empty));
						xmlNode2.AppendChild(xmlNode4);
					}
					if (xmlNode5 == null)
					{
						xmlNode5 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "X", string.Empty));
						xmlNode2.AppendChild(xmlNode5);
					}
					if (xmlNode6 == null)
					{
						xmlNode6 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Y", string.Empty));
						xmlNode2.AppendChild(xmlNode6);
					}
					if (xmlNode7 == null)
					{
						xmlNode7 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UsePointer", string.Empty));
						xmlNode2.AppendChild(xmlNode7);
					}
					if (xmlNode8 == null)
					{
						xmlNode8 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UseMarkers", string.Empty));
						xmlNode2.AppendChild(xmlNode8);
					}
					if (xmlNode9 == null)
					{
						xmlNode9 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UseAlerts", string.Empty));
						xmlNode2.AppendChild(xmlNode9);
					}
					if (xmlNode10 == null)
					{
						xmlNode10 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UsePkAlerts", string.Empty));
						xmlNode2.AppendChild(xmlNode10);
					}
					if (xmlNode11 == null)
					{
						xmlNode11 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UseDebuffIcons", string.Empty));
						xmlNode2.AppendChild(xmlNode11);
					}
					if (xmlNode12 == null)
					{
						xmlNode12 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UseTargetHUD", string.Empty));
						xmlNode2.AppendChild(xmlNode12);
					}
					if (xmlNode13 == null)
					{
						xmlNode13 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LogOnVitae", string.Empty));
						xmlNode2.AppendChild(xmlNode13);
					}
					if (xmlNode14 == null)
					{
						xmlNode14 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LogOnLowComps", string.Empty));
						xmlNode2.AppendChild(xmlNode14);
					}
					if (xmlNode15 == null)
					{
						xmlNode15 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LogOnRemotePw", string.Empty));
						xmlNode2.AppendChild(xmlNode15);
					}
					if (xmlNode16 == null)
					{
						xmlNode16 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LogOnDeath", string.Empty));
						xmlNode2.AppendChild(xmlNode16);
					}
					if (xmlNode17 == null)
					{
						xmlNode17 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "AnnounceDeath", string.Empty));
						xmlNode2.AppendChild(xmlNode17);
					}
					if (xmlNode18 == null)
					{
						xmlNode18 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PeriodicFixBusy", string.Empty));
						xmlNode2.AppendChild(xmlNode18);
					}
					if (xmlNode19 == null)
					{
						xmlNode19 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PeriodicMove", string.Empty));
						xmlNode2.AppendChild(xmlNode19);
					}
					if (xmlNode20 == null)
					{
						xmlNode20 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PeriodicSpin", string.Empty));
						xmlNode2.AppendChild(xmlNode20);
					}
					if (xmlNode21 == null)
					{
						xmlNode21 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "MeleeToSpeed", string.Empty));
						xmlNode2.AppendChild(xmlNode21);
					}
					if (xmlNode22 == null)
					{
						xmlNode22 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "RelogRange", string.Empty));
						xmlNode2.AppendChild(xmlNode22);
					}
					if (xmlNode23 == null)
					{
						xmlNode23 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "RelogInterval", string.Empty));
						xmlNode2.AppendChild(xmlNode23);
					}
					if (xmlNode24 == null)
					{
						xmlNode24 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "AutoLockEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode24);
					}
					if (xmlNode25 == null)
					{
						xmlNode25 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "WarDetectEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode25);
					}
					if (xmlNode26 == null)
					{
						xmlNode26 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "DebuffLoggingEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode26);
					}
					if (xmlNode27 == null)
					{
						xmlNode27 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "TugakDetectEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode27);
					}
					if (xmlNode28 == null)
					{
						xmlNode28 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "LogOnTier3Rare", string.Empty));
						xmlNode2.AppendChild(xmlNode28);
					}
					if (xmlNode29 == null)
					{
						xmlNode29 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "UseMiniHud", string.Empty));
						xmlNode2.AppendChild(xmlNode29);
					}
					if (xmlNode30 == null)
					{
						xmlNode30 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "TugakSoundEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode30);
					}
				if (xmlNode31 == null)
					{
						xmlNode31 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "TargetLockedSoundEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode31);
					}
					if (xmlNode32 == null)
					{
						xmlNode32 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "WarDetectSoundEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode32);
					}
					if (xmlNode33 == null)
					{
						xmlNode33 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "YieldSpellID", string.Empty));
						xmlNode2.AppendChild(xmlNode33);
					}
					if (xmlNode34 == null)
					{
						xmlNode34 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PkTagNotifyEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode34);
					}
					if (xmlNode35 == null)
					{
						xmlNode35 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "DeathTimerMinutes", string.Empty));
						xmlNode2.AppendChild(xmlNode35);
					}
					if (xmlNode36 == null)
					{
						xmlNode36 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PortalTrackEnabled", string.Empty));
						xmlNode2.AppendChild(xmlNode36);
					}
					if (xmlNode37 == null)
					{
						xmlNode37 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PortalTrackToSelf", string.Empty));
						xmlNode2.AppendChild(xmlNode37);
					}
					if (xmlNode38 == null)
					{
						xmlNode38 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PortalTrackToAlleg", string.Empty));
						xmlNode2.AppendChild(xmlNode38);
					}
					if (xmlNode39 == null)
					{
						xmlNode39 = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "PortalTrackToFellow", string.Empty));
						xmlNode2.AppendChild(xmlNode39);
					}
					xmlNode3.InnerText = Obj.Width.ToString();
					xmlNode4.InnerText = Obj.Height.ToString();
					xmlNode5.InnerText = Obj.X.ToString();
					xmlNode6.InnerText = Obj.Y.ToString();
					xmlNode7.InnerText = Obj.UsePointer.ToString();
					xmlNode8.InnerText = Obj.UseMarkers.ToString();
					xmlNode9.InnerText = Obj.UseAlerts.ToString();
					xmlNode10.InnerText = Obj.UsePkAlerts.ToString();
					xmlNode11.InnerText = Obj.UseDebuffIcons.ToString();
					xmlNode12.InnerText = Obj.UseTargetHUD.ToString();
					xmlNode13.InnerText = Obj.LogOnVitae.ToString();
					xmlNode14.InnerText = Obj.LogOnLowComps.ToString();
					xmlNode15.InnerText = Obj.LogOnRemotePw.ToString();
					xmlNode16.InnerText = Obj.LogOnDeath.ToString();
					xmlNode17.InnerText = Obj.AnnounceDeath.ToString();
					xmlNode18.InnerText = Obj.PeriodicFixBusy.ToString();
					xmlNode19.InnerText = Obj.PeriodicMove.ToString();
					xmlNode20.InnerText = Obj.PeriodicSpin.ToString();
					xmlNode21.InnerText = Obj.MeleeToSpeed.ToString();
					xmlNode22.InnerText = Obj.RelogRange;
					xmlNode23.InnerText = Obj.RelogInterval;
					xmlNode24.InnerText = Obj.AutoLockEnabled.ToString();
					xmlNode25.InnerText = Obj.WarDetectEnabled.ToString();
					xmlNode26.InnerText = Obj.DebuffLoggingEnabled.ToString();
					xmlNode27.InnerText = Obj.TugakDetectEnabled.ToString();
				    xmlNode32.InnerText = Obj.WarDetectSoundEnabled.ToString();
			        xmlNode34.InnerText = Obj.PkTagNotifyEnabled.ToString();
			        xmlNode35.InnerText = Obj.DeathTimerMinutes.ToString();
					xmlNode28.InnerText = Obj.LogOnTier3Rare.ToString();
					xmlNode29.InnerText = Obj.UseMiniHud.ToString();
					xmlNode30.InnerText = Obj.TugakSoundEnabled.ToString();
					xmlNode31.InnerText = Obj.TargetLockedSoundEnabled.ToString();
					xmlNode33.InnerText = Obj.YieldSpellID.ToString();
					xmlNode36.InnerText = Obj.PortalTrackEnabled.ToString();
					xmlNode37.InnerText = Obj.PortalTrackToSelf.ToString();
					xmlNode38.InnerText = Obj.PortalTrackToAlleg.ToString();
					xmlNode39.InnerText = Obj.PortalTrackToFellow.ToString();
					xmlDocument.Save(SettingFile);
					result = true;
				}
			}
			catch (Exception ex)
			{
				CoreManager.Current.Actions.AddChatText("Radar Exception3: " + ex.Message, 5);
				RecordException(ex);
				result = false;
			}
		}
		return result;
	}

	public UI GetUI(string ServerName, string PlayerName)
	{
		UI uI = new UI();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
				XmlNode xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/Width");
				uI.Width = ((xmlNode != null) ? Convert.ToInt32(xmlNode.InnerText) : 0);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/Height");
				uI.Height = ((xmlNode != null) ? Convert.ToInt32(xmlNode.InnerText) : 0);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/X");
				uI.X = ((xmlNode != null) ? Convert.ToInt32(xmlNode.InnerText) : 0);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/Y");
				uI.Y = ((xmlNode != null) ? Convert.ToInt32(xmlNode.InnerText) : 0);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UsePointer");
				uI.UsePointer = xmlNode == null || Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UseMarkers");
				uI.UseMarkers = xmlNode == null || Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UseAlerts");
				uI.UseAlerts = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UsePkAlerts");
				uI.UsePkAlerts = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UseDebuffIcons");
				uI.UseDebuffIcons = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/UseTargetHUD");
				uI.UseTargetHUD = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/LogOnVitae");
				uI.LogOnVitae = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/LogOnLowComps");
				uI.LogOnLowComps = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/LogOnRemotePw");
				uI.LogOnRemotePw = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/LogOnDeath");
				uI.LogOnDeath = xmlNode == null || Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/AnnounceDeath");
				uI.AnnounceDeath = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PeriodicFixBusy");
				uI.PeriodicFixBusy = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PeriodicMove");
				uI.PeriodicMove = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PeriodicSpin");
				uI.PeriodicSpin = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/MeleeToSpeed");
				uI.MeleeToSpeed = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/AutoLockEnabled");
				uI.AutoLockEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/WarDetectEnabled");
				uI.WarDetectEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/DebuffLoggingEnabled");
				uI.DebuffLoggingEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/TugakDetectEnabled");
				uI.TugakDetectEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/WarDetectSoundEnabled");
				uI.WarDetectSoundEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
			xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PkTagNotifyEnabled");
			uI.PkTagNotifyEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
			xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/DeathTimerMinutes");
			uI.DeathTimerMinutes = (xmlNode != null && int.TryParse(xmlNode.InnerText, out int deathMins)) ? deathMins : 5;
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/TugakSoundEnabled");
				uI.TugakSoundEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/TargetLockedSoundEnabled");
				uI.TargetLockedSoundEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/YieldSpellID");
				uI.YieldSpellID = (xmlNode != null && xmlNode.InnerText != "") ? Convert.ToInt32(xmlNode.InnerText) : 280;
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/LogOnTier3Rare");
				uI.LogOnTier3Rare = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/RelogRange");
				uI.RelogRange = ((xmlNode.InnerText != "") ? xmlNode.InnerText : "110-120");
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/RelogInterval");
				uI.RelogInterval = ((xmlNode.InnerText != "") ? xmlNode.InnerText : "1-3");
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PortalTrackEnabled");
				uI.PortalTrackEnabled = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PortalTrackToSelf");
				uI.PortalTrackToSelf = xmlNode == null || Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PortalTrackToAlleg");
				uI.PortalTrackToAlleg = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
				xmlNode = xmlDocument.SelectSingleNode($"/Settings/Players/Player[@Server=\"{ServerName}\" and @Name=\"{PlayerName}\"]/PortalTrackToFellow");
				uI.PortalTrackToFellow = xmlNode != null && Convert.ToBoolean(xmlNode.InnerText);
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception4: " + ex.Message, 5);
			RecordException(ex);
		}
		return uI;
	}

	public Entry[] GetEntries()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Settings/Entries/Entry");
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Entries/Entry"))
			{
				try
				{
					Entry entry = new Entry();
					entry.ID = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					entry.Name = ((item.SelectSingleNode("Name") != null) ? item.SelectSingleNode("Name").InnerText : string.Empty);
					entry.ObjectClass = ((item.SelectSingleNode("ObjectClass") != null) ? item.SelectSingleNode("ObjectClass").InnerText : string.Empty);
					entry.ExactMatch = item.SelectSingleNode("ExactMatch") != null && Convert.ToBoolean(item.SelectSingleNode("ExactMatch").InnerText);
					list.Add(entry);
				}
				catch (Exception ex)
				{
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception5: " + ex2.Message, 5);
			RecordException(ex2);
		}
		list.Sort((Entry x, Entry y) => x.Name.CompareTo(y.Name));
		return list.ToArray();
	}

	public void RecordException(Exception ex)
	{
		string path = GetExceptionFolder() + DateTime.Now.Ticks + ".xml";
		try
		{
			using FileStream output = File.Create(path);
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
			xmlWriterSettings.Indent = true;
			using XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("Exception");
			xmlWriter.WriteStartElement("EventTime");
			xmlWriter.WriteString(DateTime.Now.ToString("g"));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("HelpLink");
			xmlWriter.WriteString((ex.HelpLink == null) ? string.Empty : ex.HelpLink.Trim());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Message");
			xmlWriter.WriteString((ex.Message == null) ? string.Empty : ex.Message.Trim());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Source");
			xmlWriter.WriteString((ex.Source == null) ? string.Empty : ex.Source.Trim());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("StackTrace");
			xmlWriter.WriteString((ex.StackTrace == null) ? string.Empty : ex.StackTrace.Trim());
			xmlWriter.WriteEndElement();
			if (!ex.Equals(ex.GetBaseException()))
			{
				Exception baseException = ex.GetBaseException();
				xmlWriter.WriteStartElement("BaseException");
				xmlWriter.WriteStartElement("HelpLink");
				xmlWriter.WriteString((baseException.HelpLink == null) ? string.Empty : baseException.HelpLink.Trim());
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("Message");
				xmlWriter.WriteString((baseException.Message == null) ? string.Empty : baseException.Message.Trim());
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("Source");
				xmlWriter.WriteString((baseException.Source == null) ? string.Empty : baseException.Source.Trim());
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("StackTrace");
				xmlWriter.WriteString((baseException.StackTrace == null) ? string.Empty : baseException.StackTrace.Trim());
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		catch
		{
		}
	}

	public void DumpWorldObject(WorldObject obj)
	{
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			AddChatText("***Dump***");
			using FileStream output = File.Create(GetDumpFolder() + DateTime.Now.Ticks + ".xml");
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
			xmlWriterSettings.Indent = true;
			using XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("WorldObject");
			AddChatText($"ID: {obj.Id}");
			xmlWriter.WriteStartElement("ID");
			xmlWriter.WriteString(obj.Id.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"Name: {obj.Name}");
			xmlWriter.WriteStartElement("Name");
			xmlWriter.WriteString($"Name: {((obj.Name == null) ? string.Empty : obj.Name)}");
			xmlWriter.WriteEndElement();
			if (obj.ActiveSpellCount > 0)
			{
				xmlWriter.WriteStartElement("ActiveSpells");
				AddChatText("***ActiveSpells***");
				for (int i = 0; i < obj.ActiveSpellCount; i++)
				{
					AddChatText($"Spell: {obj.ActiveSpell(i)}");
					xmlWriter.WriteStartElement("Spell");
					xmlWriter.WriteString(obj.ActiveSpell(i).ToString());
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			AddChatText($"Behavior: {obj.Behavior}");
			xmlWriter.WriteStartElement("Behavior");
			xmlWriter.WriteString(obj.Behavior.ToString());
			xmlWriter.WriteEndElement();
			if (obj.BoolKeys.Count > 0)
			{
				xmlWriter.WriteStartElement("BoolKeys");
				AddChatText("***BoolKeys***");
				foreach (int boolKey in obj.BoolKeys)
				{
					AddChatText($"Key: {(object)(BoolValueKey)boolKey}, {obj.Values((BoolValueKey)boolKey, false)}");
					xmlWriter.WriteStartElement("Key");
					xmlWriter.WriteStartElement("Bool");
					xmlWriter.WriteString(((object)(BoolValueKey)boolKey/*cast due to .constrained prefix*/).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteString(obj.Values((BoolValueKey)boolKey, false).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			AddChatText($"Category: {obj.Category}");
			xmlWriter.WriteStartElement("Category");
			xmlWriter.WriteString(obj.Category.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"Container: {obj.Container}");
			xmlWriter.WriteStartElement("Container");
			xmlWriter.WriteString(obj.Container.ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Coordinates");
			AddChatText("***Coordinates***");
			AddChatText($"EastWest: {obj.Coordinates().EastWest}");
			xmlWriter.WriteStartElement("EastWest");
			xmlWriter.WriteString(obj.Coordinates().EastWest.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"NorthSouth: {obj.Coordinates().NorthSouth}");
			xmlWriter.WriteStartElement("NorthSouth");
			xmlWriter.WriteString(obj.Coordinates().NorthSouth.ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			if (obj.DoubleKeys.Count > 0)
			{
				xmlWriter.WriteStartElement("DoubleKeys");
				AddChatText("***DoubleKeys***");
				foreach (int doubleKey in obj.DoubleKeys)
				{
					AddChatText($"Key: {(object)(DoubleValueKey)doubleKey}, {obj.Values((DoubleValueKey)doubleKey, -1.0)}");
					xmlWriter.WriteStartElement("Key");
					xmlWriter.WriteStartElement("Double");
					xmlWriter.WriteString(((object)(DoubleValueKey)doubleKey/*cast due to .constrained prefix*/).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteString(obj.Values((DoubleValueKey)doubleKey, -1.0).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			AddChatText($"GameDataFlags1: {obj.GameDataFlags1}");
			xmlWriter.WriteStartElement("GameDataFlags1");
			xmlWriter.WriteString(obj.GameDataFlags1.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"HasIdData: {obj.HasIdData}");
			xmlWriter.WriteStartElement("HasIdData");
			xmlWriter.WriteString(obj.HasIdData.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"Icon: {obj.Icon}");
			xmlWriter.WriteStartElement("Icon");
			xmlWriter.WriteString(obj.Icon.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"LastIdTime: {obj.LastIdTime}");
			xmlWriter.WriteStartElement("LastIdTime");
			xmlWriter.WriteString(obj.LastIdTime.ToString());
			xmlWriter.WriteEndElement();
			if (obj.LongKeys.Count > 0)
			{
				xmlWriter.WriteStartElement("LongKeys");
				AddChatText("***LongKeys***");
				foreach (int longKey in obj.LongKeys)
				{
					AddChatText($"Key: {(object)(LongValueKey)longKey}, {obj.Values((LongValueKey)longKey, -1)}");
					xmlWriter.WriteStartElement("Key");
					xmlWriter.WriteStartElement("Long");
					xmlWriter.WriteString(((object)(LongValueKey)longKey/*cast due to .constrained prefix*/).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteString(obj.Values((LongValueKey)longKey, -1).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			AddChatText($"PhysicsDataFlags: {obj.PhysicsDataFlags}");
			xmlWriter.WriteStartElement("PhysicsDataFlags");
			xmlWriter.WriteString(obj.PhysicsDataFlags.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"ObjectClass: {obj.ObjectClass}");
			xmlWriter.WriteStartElement("ObjectClass");
			xmlWriter.WriteString(((object)obj.ObjectClass/*cast due to .constrained prefix*/).ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("RawCoordinates");
			AddChatText("***RawCoordinates***");
			AddChatText($"X: {obj.RawCoordinates().X}");
			xmlWriter.WriteStartElement("X");
			xmlWriter.WriteString(obj.RawCoordinates().X.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"Y: {obj.RawCoordinates().Y}");
			xmlWriter.WriteStartElement("Y");
			xmlWriter.WriteString(obj.RawCoordinates().Y.ToString());
			xmlWriter.WriteEndElement();
			AddChatText($"Z: {obj.RawCoordinates().Z}");
			xmlWriter.WriteStartElement("Z");
			xmlWriter.WriteString(obj.RawCoordinates().Z.ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			if (obj.StringKeys.Count > 0)
			{
				xmlWriter.WriteStartElement("StringKeys");
				AddChatText("***StringKeys***");
				foreach (int stringKey in obj.StringKeys)
				{
					AddChatText($"Key: {(object)(StringValueKey)stringKey}, {obj.Values((StringValueKey)stringKey, string.Empty)}");
					xmlWriter.WriteStartElement("Key");
					xmlWriter.WriteStartElement("String");
					xmlWriter.WriteString(((object)(StringValueKey)stringKey/*cast due to .constrained prefix*/).ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteString((obj.Values((StringValueKey)stringKey, string.Empty) == null) ? string.Empty : obj.Values((StringValueKey)stringKey, string.Empty));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			if (obj.SpellCount > 0)
			{
				xmlWriter.WriteStartElement("SpellCount");
				AddChatText("***SpellCount***");
				for (int j = 0; j < obj.SpellCount; j++)
				{
					AddChatText($"Spell: {obj.Spell(j)}");
					xmlWriter.WriteStartElement("Spell");
					xmlWriter.WriteString(obj.Spell(j).ToString());
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			AddChatText($"Type: {obj.Type}");
			xmlWriter.WriteStartElement("Type");
			xmlWriter.WriteString(obj.Type.ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception6: " + ex.Message, 5);
			RecordException(ex);
		}
	}

	private int GetNextID()
	{
		int num = 0;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/Entries/Entry"))
			{
				try
				{
					int num2 = ((item.SelectSingleNode("ID") != null) ? Convert.ToInt32(item.SelectSingleNode("ID").InnerText) : (-1));
					num = ((num2 > num) ? num2 : num);
				}
				catch (Exception ex)
				{
					CoreManager.Current.Actions.AddChatText("Radar Exception7: " + ex.Message, 5);
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception8: " + ex2.Message, 5);
			RecordException(ex2);
		}
		return num + 1;
	}

	private string GetSettingFolder()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Decal Plugins\\Commander\\pkRadar\\");
		try
		{
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception9: " + ex.Message, 5);
			RecordException(ex);
		}
		return directoryInfo.FullName;
	}

	private string GetExceptionFolder()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Decal Plugins\\Commander\\pkRadar\\Exception\\");
		try
		{
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception10: " + ex.Message, 5);
			RecordException(ex);
		}
		return directoryInfo.FullName;
	}

	private string GetDumpFolder()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Decal Plugins\\Commander\\pkRadar\\Dump\\");
		try
		{
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception11: " + ex.Message, 5);
			RecordException(ex);
		}
		return directoryInfo.FullName;
	}

	public void AddChatText(string Message)
	{
		try
		{
			CoreManager.Current.Actions.AddChatText($"Radar {Message}", 5);
		}
		catch (Exception ex)
		{
			new XMLRepository().RecordException(ex);
		}
	}

	public int AddTrustedPlayer(Entry Obj)
	{
		int result = -1;
		try
		{
			if (Obj != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				if (File.Exists(SettingFile))
				{
					xmlDocument.Load(SettingFile);
				}
				if (xmlDocument.DocumentElement == null)
				{
					XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
					XmlElement documentElement = xmlDocument.DocumentElement;
					xmlDocument.InsertBefore(newChild, documentElement);
					xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "Settings", string.Empty));
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/TrustedPlayers");
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.DocumentElement.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "TrustedPlayers", string.Empty));
					xmlDocument.DocumentElement.AppendChild(xmlNode);
				}
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "TrustedPlayer", string.Empty);
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "Name", string.Empty);
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "DateAdded", string.Empty);
				string trimmedName = ((Obj.Name != null) ? Obj.Name.Trim() : string.Empty);
			xmlNode3.InnerText = trimmedName;
				xmlNode4.InnerText = ((Obj.DateAdded != null) ? Obj.DateAdded : DateTime.Now.ToString("MM/dd/yyyy"));
				xmlNode.AppendChild(xmlNode2);
				xmlNode2.AppendChild(xmlNode3);
				xmlNode2.AppendChild(xmlNode4);
				xmlDocument.Save(SettingFile);
				result = 0;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: " + ex.Message, 5);
			RecordException(ex);
			result = -1;
		}
		return result;
	}

	public bool DeleteTrustedPlayer(string name)
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/TrustedPlayers");
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode($"/Settings/TrustedPlayers/TrustedPlayer[Name='{name}']");
			if (xmlNode != null && xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				xmlDocument.Save(SettingFile);
				result = true;
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: " + ex.Message, 5);
			RecordException(ex);
		}
		return result;
	}

	public Entry[] GetTrustedPlayers()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(SettingFile))
			{
				xmlDocument.Load(SettingFile);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Settings/TrustedPlayers/TrustedPlayer");
			foreach (XmlNode item in xmlDocument.SelectNodes("Settings/TrustedPlayers/TrustedPlayer"))
			{
				try
				{
					Entry entry = new Entry();
					entry.Name = ((item.SelectSingleNode("Name") != null) ? item.SelectSingleNode("Name").InnerText.Trim() : string.Empty);
					entry.DateAdded = ((item.SelectSingleNode("DateAdded") != null) ? item.SelectSingleNode("DateAdded").InnerText : string.Empty);
					list.Add(entry);
				}
				catch (Exception ex)
				{
					RecordException(ex);
				}
			}
		}
		catch (Exception ex2)
		{
			CoreManager.Current.Actions.AddChatText("Radar Exception: " + ex2.Message, 5);
			RecordException(ex2);
		}
		list.Sort((Entry x, Entry y) => x.Name.CompareTo(y.Name));
		return list.ToArray();
	}
}

