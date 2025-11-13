using System;

namespace MegaRadar;

public class TargetInfo
{
	public int Id { get; set; }

	public string Name { get; set; }

	public DebuffedObject DebuffInfo { get; set; }

	public string Species { get; set; }

	public int Level { get; set; }

	public int CurrentHealth { get; set; }

	public int MaxHealth { get; set; }

	public int CurrentStamina { get; set; }

	public int MaxStamina { get; set; }

	public int CurrentMana { get; set; }

	public int MaxMana { get; set; }

	public float CurrentHealthF { get; set; }

	public bool ShowHealth => CurrentHealth > -1;

	public bool ShowStamina => CurrentStamina > -1;

	public bool ShowMana => CurrentMana > -1;

	public string HealthInFormat => CurrentHealth + "/" + MaxHealth;

	public string StaminaInFormat => CurrentStamina + "/" + MaxStamina;

	public string ManaInFormat => CurrentMana + "/" + MaxMana;

	public int CurrentHealthFPercentage => Convert.ToInt32(CurrentHealthF * 100f);

	public int CurrentHealthPercentage
	{
		get
		{
			if (!ShowHealth || CurrentHealth.Equals(MaxHealth))
			{
				return 100;
			}
			return Convert.ToInt32((double)CurrentHealth * 100.0 / (double)MaxHealth);
		}
	}

	public int CurrentStaminaPercentage
	{
		get
		{
			if (!ShowStamina || CurrentStamina.Equals(MaxStamina))
			{
				return 100;
			}
			return Convert.ToInt32((double)CurrentStamina * 100.0 / (double)MaxStamina);
		}
	}

	public int CurrentManaPercentage
	{
		get
		{
			if (!ShowMana || CurrentMana.Equals(MaxMana))
			{
				return 100;
			}
			return Convert.ToInt32((double)CurrentMana * 100.0 / (double)MaxMana);
		}
	}

	public string FullName => Name;

	public TargetInfo()
	{
		Id = 0;
		Name = string.Empty;
		Species = string.Empty;
		Level = 0;
		DebuffInfo = null;
		CurrentHealth = -1;
		CurrentStamina = -1;
		CurrentMana = -1;
		MaxHealth = -1;
		MaxStamina = -1;
		MaxMana = -1;
		CurrentHealthF = 1f;
	}
}
