using System.Diagnostics;

namespace MegaRadar;

public class DebuffedObject
{
	private int obj_id;

	private string obj_name;

	private bool dbuffs_changed;

	private uint DEBUFFS;

	private Stopwatch ACID_VULN_TIMER;

	private Stopwatch BLADE_VULN_TIMER;

	private Stopwatch BLUDGEON_VULN_TIMER;

	private Stopwatch COLD_VULN_TIMER;

	private Stopwatch FIRE_VULN_TIMER;

	private Stopwatch LIGHTNING_VULN_TIMER;

	private Stopwatch PIERCE_VULN_TIMER;

	private Stopwatch VULNERABILITY_TIMER;

	private Stopwatch COORDINATION_TIMER;

	private Stopwatch QUICKNESS_TIMER;

	public DebuffedObject(int id, string name, int effect)
	{
		obj_id = id;
		obj_name = name;
		DebuffLanded(effect);
	}

	public int GetId()
	{
		return obj_id;
	}

	public string GetName()
	{
		return obj_name;
	}

	public bool NumberOfDebuffsChanged()
	{
		bool result = dbuffs_changed;
		dbuffs_changed = false;
		return result;
	}

	public int DebuffTimeLeft(int effect)
	{
		int result = 0;
		switch (effect)
		{
		case 50:
			result = GetTimeLeft(ACID_VULN_TIMER, 50);
			break;
		case 48:
			result = GetTimeLeft(BLADE_VULN_TIMER, 48);
			break;
		case 56:
			result = GetTimeLeft(BLUDGEON_VULN_TIMER, 56);
			break;
		case 52:
			result = GetTimeLeft(COLD_VULN_TIMER, 52);
			break;
		case 44:
			result = GetTimeLeft(FIRE_VULN_TIMER, 44);
			break;
		case 54:
			result = GetTimeLeft(LIGHTNING_VULN_TIMER, 54);
			break;
		case 46:
			result = GetTimeLeft(PIERCE_VULN_TIMER, 46);
			break;
		case 23:
			result = GetTimeLeft(VULNERABILITY_TIMER, 23);
			break;
		case 9:
			result = GetTimeLeft(COORDINATION_TIMER, 9);
			break;
		case 13:
			result = GetTimeLeft(QUICKNESS_TIMER, 13);
			break;
		}
		return result;
	}

	public int DebuffLanded(int effect)
	{
		dbuffs_changed = true;
		switch (effect)
		{
		case 50:
			DEBUFFS |= 2u;
			ACID_VULN_TIMER = new Stopwatch();
			ACID_VULN_TIMER.Start();
			break;
		case 48:
			DEBUFFS |= 4u;
			BLADE_VULN_TIMER = new Stopwatch();
			BLADE_VULN_TIMER.Start();
			break;
		case 56:
			DEBUFFS |= 8u;
			DEBUFFS |= 1u;
			BLUDGEON_VULN_TIMER = new Stopwatch();
			BLUDGEON_VULN_TIMER.Start();
			break;
		case 52:
			DEBUFFS |= 16u;
			COLD_VULN_TIMER = new Stopwatch();
			COLD_VULN_TIMER.Start();
			break;
		case 44:
			DEBUFFS |= 32u;
			FIRE_VULN_TIMER = new Stopwatch();
			FIRE_VULN_TIMER.Start();
			break;
		case 54:
			DEBUFFS |= 64u;
			LIGHTNING_VULN_TIMER = new Stopwatch();
			LIGHTNING_VULN_TIMER.Start();
			break;
		case 46:
			DEBUFFS |= 128u;
			PIERCE_VULN_TIMER = new Stopwatch();
			PIERCE_VULN_TIMER.Start();
			break;
		case 23:
			DEBUFFS |= 256u;
			VULNERABILITY_TIMER = new Stopwatch();
			VULNERABILITY_TIMER.Start();
			break;
		case 9:
			DEBUFFS |= 512u;
			COORDINATION_TIMER = new Stopwatch();
			COORDINATION_TIMER.Start();
			break;
		case 13:
			DEBUFFS |= 1024u;
			QUICKNESS_TIMER = new Stopwatch();
			QUICKNESS_TIMER.Start();
			break;
		default:
			effect = 0;
			break;
		}
		return effect;
	}

	public void DebuffExpired(int effect)
	{
		dbuffs_changed = true;
		switch (effect)
		{
		case 50:
			DEBUFFS &= 4294967293u;
			break;
		case 48:
			DEBUFFS &= 4294967291u;
			break;
		case 56:
			DEBUFFS &= 4294967287u;
			DEBUFFS &= 4294967294u;
			break;
		case 52:
			DEBUFFS &= 4294967279u;
			break;
		case 44:
			DEBUFFS &= 4294967263u;
			break;
		case 54:
			DEBUFFS &= 4294967231u;
			break;
		case 46:
			DEBUFFS &= 4294967167u;
			break;
		case 23:
			DEBUFFS &= 4294967039u;
			break;
		case 9:
			DEBUFFS &= 4294966783u;
			break;
		case 13:
			DEBUFFS &= 4294966271u;
			break;
		}
	}

	public bool DebuffActive(int effect)
	{
		bool result = false;
		switch (effect)
		{
		case 50:
			if ((DEBUFFS & 2) == 2)
			{
				result = true;
			}
			break;
		case 48:
			if ((DEBUFFS & 4) == 4)
			{
				result = true;
			}
			break;
		case 56:
			if ((DEBUFFS & 8) == 8)
			{
				result = true;
			}
			if ((DEBUFFS & 1) == 1)
			{
				result = true;
			}
			break;
		case 52:
			if ((DEBUFFS & 0x10) == 16)
			{
				result = true;
			}
			break;
		case 44:
			if ((DEBUFFS & 0x20) == 32)
			{
				result = true;
			}
			break;
		case 54:
			if ((DEBUFFS & 0x40) == 64)
			{
				result = true;
			}
			break;
		case 46:
			if ((DEBUFFS & 0x80) == 128)
			{
				result = true;
			}
			break;
		case 23:
			if ((DEBUFFS & 0x100) == 256)
			{
				result = true;
			}
			break;
		case 9:
			if ((DEBUFFS & 0x200) == 512)
			{
				result = true;
			}
			break;
		case 13:
			if ((DEBUFFS & 0x400) == 1024)
			{
				result = true;
			}
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	public bool AnyDebuffActive()
	{
		bool result = false;
		if (DEBUFFS != 0)
		{
			result = true;
		}
		return result;
	}

	public uint GetActiveDebuffs()
	{
		return DEBUFFS;
	}

	public string GetActiveDebuffString()
	{
		string text = "";
		if ((DEBUFFS & 1) == 1)
		{
			text += "I";
		}
		if ((DEBUFFS & 2) == 2)
		{
			text += "A";
		}
		if ((DEBUFFS & 4) == 4)
		{
			text += "S";
		}
		if ((DEBUFFS & 8) == 8)
		{
			text = text ?? "";
		}
		if ((DEBUFFS & 0x10) == 16)
		{
			text += "C";
		}
		if ((DEBUFFS & 0x20) == 32)
		{
			text += "F";
		}
		if ((DEBUFFS & 0x40) == 64)
		{
			text += "L";
		}
		if ((DEBUFFS & 0x80) == 128)
		{
			text += "P";
		}
		if ((DEBUFFS & 0x100) == 256)
		{
			text += "V";
		}
		if ((DEBUFFS & 0x200) == 512)
		{
			text += "C";
		}
		if ((DEBUFFS & 0x400) == 1024)
		{
			text += "Q";
		}
		return text;
	}

	public int GetNumberActiveDebuff()
	{
		int num = 0;
		if ((DEBUFFS & 1) == 1)
		{
			num++;
		}
		if ((DEBUFFS & 2) == 2)
		{
			num++;
		}
		if ((DEBUFFS & 4) == 4)
		{
			num++;
		}
		if ((DEBUFFS & 8) == 8)
		{
			num++;
		}
		if ((DEBUFFS & 0x10) == 16)
		{
			num++;
		}
		if ((DEBUFFS & 0x20) == 32)
		{
			num++;
		}
		if ((DEBUFFS & 0x40) == 64)
		{
			num++;
		}
		if ((DEBUFFS & 0x80) == 128)
		{
			num++;
		}
		if ((DEBUFFS & 0x100) == 256)
		{
			num++;
		}
		if ((DEBUFFS & 0x200) == 512)
		{
			num++;
		}
		if ((DEBUFFS & 0x400) == 1024)
		{
			num++;
		}
		return num;
	}

	public uint GetNextActiveDebuff(uint d_buffs, out uint dbuf_bitmap, out int dbuf_icon)
	{
		uint result = 0u;
		dbuf_icon = 0;
		dbuf_bitmap = d_buffs;
		if ((d_buffs & 1) == 1)
		{
			result = 1u;
			dbuf_bitmap &= 4294967294u;
			dbuf_icon = 100686629;
		}
		else if ((d_buffs & 2) == 2)
		{
			result = 2u;
			dbuf_bitmap &= 4294967293u;
			dbuf_icon = 100686625;
		}
		else if ((d_buffs & 4) == 4)
		{
			result = 4u;
			dbuf_bitmap &= 4294967291u;
			dbuf_icon = 100686683;
		}
		else if ((d_buffs & 0x10) == 16)
		{
			result = 16u;
			dbuf_bitmap &= 4294967279u;
			dbuf_icon = 100686654;
		}
		else if ((d_buffs & 0x20) == 32)
		{
			result = 32u;
			dbuf_bitmap &= 4294967263u;
			dbuf_icon = 100686649;
		}
		else if ((d_buffs & 0x40) == 64)
		{
			result = 64u;
			dbuf_bitmap &= 4294967231u;
			dbuf_icon = 100686667;
		}
		else if ((d_buffs & 0x80) == 128)
		{
			result = 128u;
			dbuf_bitmap &= 4294967167u;
			dbuf_icon = 100686678;
		}
		else if ((d_buffs & 0x100) == 256)
		{
			result = 256u;
			dbuf_bitmap &= 4294967039u;
			dbuf_icon = 100686675;
		}
		else if ((d_buffs & 0x200) == 512)
		{
			result = 512u;
			dbuf_bitmap &= 4294966783u;
			dbuf_icon = 100686641;
		}
		else if ((d_buffs & 0x400) == 1024)
		{
			result = 1024u;
			dbuf_bitmap &= 4294966271u;
			dbuf_icon = 100686680;
		}
		return result;
	}

	private int GetTimeLeft(Stopwatch timer, int effect)
	{
		int num = 300 - (int)timer.Elapsed.TotalSeconds;
		if (num <= 0)
		{
			num = 0;
			timer.Stop();
			DebuffExpired(effect);
		}
		return num;
	}

	public void RefreshDebuffTimers()
	{
		if ((DEBUFFS & 2) == 2)
		{
			GetTimeLeft(ACID_VULN_TIMER, 50);
		}
		if ((DEBUFFS & 4) == 4)
		{
			GetTimeLeft(BLADE_VULN_TIMER, 48);
		}
		if ((DEBUFFS & 8) == 8)
		{
			GetTimeLeft(BLUDGEON_VULN_TIMER, 56);
		}
		if ((DEBUFFS & 0x10) == 16)
		{
			GetTimeLeft(COLD_VULN_TIMER, 52);
		}
		if ((DEBUFFS & 0x20) == 32)
		{
			GetTimeLeft(FIRE_VULN_TIMER, 44);
		}
		if ((DEBUFFS & 0x40) == 64)
		{
			GetTimeLeft(LIGHTNING_VULN_TIMER, 54);
		}
		if ((DEBUFFS & 0x80) == 128)
		{
			GetTimeLeft(PIERCE_VULN_TIMER, 46);
		}
		if ((DEBUFFS & 0x100) == 256)
		{
			GetTimeLeft(VULNERABILITY_TIMER, 23);
		}
		if ((DEBUFFS & 0x200) == 512)
		{
			GetTimeLeft(COORDINATION_TIMER, 9);
		}
		if ((DEBUFFS & 0x400) == 1024)
		{
			GetTimeLeft(QUICKNESS_TIMER, 13);
		}
	}
}
