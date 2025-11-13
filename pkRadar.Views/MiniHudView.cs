using Decal.Adapter;
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using VirindiViewService;
using VirindiViewService.Controls;
using VirindiViewService.XMLParsers;

namespace MegaRadar.Views;

public class MiniHudView : IDisposable
{
	public HudView View;
	public HudFixedLayout MiniHudWrapper;
	public HudStaticText MiniHudTitle;

	// 27 debuff buttons
	public HudButton Btn1, Btn2, Btn3, Btn4, Btn5, Btn6, Btn7, Btn8, Btn9, Btn10;
	public HudButton Btn11, Btn12, Btn13, Btn14, Btn15, Btn16, Btn17, Btn18, Btn19, Btn20;
	public HudButton Btn21, Btn22, Btn23, Btn24, Btn25, Btn26, Btn27;

	// 27 labels for buttons
	public HudStaticText Lbl1, Lbl2, Lbl3, Lbl4, Lbl5, Lbl6, Lbl7, Lbl8, Lbl9, Lbl10;
	public HudStaticText Lbl11, Lbl12, Lbl13, Lbl14, Lbl15, Lbl16, Lbl17, Lbl18, Lbl19, Lbl20;
	public HudStaticText Lbl21, Lbl22, Lbl23, Lbl24, Lbl25, Lbl26, Lbl27;

	// Default dimensions for scaling calculations
	private const int DefaultWidth = 250;
	private const int DefaultHeight = 260;

	// Base button and label dimensions
	private readonly int[] baseButtonX = { 10, 50, 90, 130, 170, 210, 10, 50, 90, 130, 170, 210, 10, 50, 90, 130, 170, 210, 10, 50, 90, 130, 170, 210, 10, 50, 90 };
	private readonly int[] baseButtonY = { 35, 35, 35, 35, 35, 35, 77, 77, 77, 77, 77, 77, 119, 119, 119, 119, 119, 119, 161, 161, 161, 161, 161, 161, 203, 203, 203 };
	private readonly int[] baseLabelX = { 10, 50, 86, 126, 166, 208, 6, 46, 86, 130, 164, 204, 8, 48, 88, 126, 170, 210, 8, 46, 84, 128, 166, 210, 6, 44, 86 };
	private readonly int[] baseLabelY = { 23, 23, 23, 23, 23, 23, 65, 65, 65, 65, 65, 65, 107, 107, 107, 107, 107, 107, 149, 149, 149, 149, 149, 149, 191, 191, 191 };
	private readonly int[] baseLabelWidth = { 24, 24, 32, 32, 32, 28, 32, 32, 32, 24, 36, 36, 28, 28, 28, 32, 24, 24, 28, 32, 36, 28, 32, 24, 32, 36, 32 };

	public MiniHudView()
	{
		try
		{
			Decal3XMLParser parser = new Decal3XMLParser();
			parser.ParseFromResource("MegaRadar.Views.MiniHudView.xml", out ViewProperties properties, out ControlGroup controls);
			properties.Title = "Mini Hud";
			properties.Icon = GetIcon();
			View = new HudView(properties, controls);
			View.UserResizeable = true;

			// Initialize wrapper
			MiniHudWrapper = View["MiniHudWrapper"] as HudFixedLayout;
			MiniHudTitle = View["MiniHudTitle"] as HudStaticText;

			// Initialize all 27 buttons
			Btn1 = View["Btn1"] as HudButton;
			Btn2 = View["Btn2"] as HudButton;
			Btn3 = View["Btn3"] as HudButton;
			Btn4 = View["Btn4"] as HudButton;
			Btn5 = View["Btn5"] as HudButton;
			Btn6 = View["Btn6"] as HudButton;
			Btn7 = View["Btn7"] as HudButton;
			Btn8 = View["Btn8"] as HudButton;
			Btn9 = View["Btn9"] as HudButton;
			Btn10 = View["Btn10"] as HudButton;
			Btn11 = View["Btn11"] as HudButton;
			Btn12 = View["Btn12"] as HudButton;
			Btn13 = View["Btn13"] as HudButton;
			Btn14 = View["Btn14"] as HudButton;
			Btn15 = View["Btn15"] as HudButton;
			Btn16 = View["Btn16"] as HudButton;
			Btn17 = View["Btn17"] as HudButton;
			Btn18 = View["Btn18"] as HudButton;
			Btn19 = View["Btn19"] as HudButton;
			Btn20 = View["Btn20"] as HudButton;
			Btn21 = View["Btn21"] as HudButton;
			Btn22 = View["Btn22"] as HudButton;
			Btn23 = View["Btn23"] as HudButton;
			Btn24 = View["Btn24"] as HudButton;
			Btn25 = View["Btn25"] as HudButton;
			Btn26 = View["Btn26"] as HudButton;
			Btn27 = View["Btn27"] as HudButton;

			// Initialize all 27 labels
			Lbl1 = View["Lbl1"] as HudStaticText;
			Lbl2 = View["Lbl2"] as HudStaticText;
			Lbl3 = View["Lbl3"] as HudStaticText;
			Lbl4 = View["Lbl4"] as HudStaticText;
			Lbl5 = View["Lbl5"] as HudStaticText;
			Lbl6 = View["Lbl6"] as HudStaticText;
			Lbl7 = View["Lbl7"] as HudStaticText;
			Lbl8 = View["Lbl8"] as HudStaticText;
			Lbl9 = View["Lbl9"] as HudStaticText;
			Lbl10 = View["Lbl10"] as HudStaticText;
			Lbl11 = View["Lbl11"] as HudStaticText;
			Lbl12 = View["Lbl12"] as HudStaticText;
			Lbl13 = View["Lbl13"] as HudStaticText;
			Lbl14 = View["Lbl14"] as HudStaticText;
			Lbl15 = View["Lbl15"] as HudStaticText;
			Lbl16 = View["Lbl16"] as HudStaticText;
			Lbl17 = View["Lbl17"] as HudStaticText;
			Lbl18 = View["Lbl18"] as HudStaticText;
			Lbl19 = View["Lbl19"] as HudStaticText;
			Lbl20 = View["Lbl20"] as HudStaticText;
			Lbl21 = View["Lbl21"] as HudStaticText;
			Lbl22 = View["Lbl22"] as HudStaticText;
			Lbl23 = View["Lbl23"] as HudStaticText;
			Lbl24 = View["Lbl24"] as HudStaticText;
			Lbl25 = View["Lbl25"] as HudStaticText;
			Lbl26 = View["Lbl26"] as HudStaticText;
			Lbl27 = View["Lbl27"] as HudStaticText;

			// Set button images based on button icons.txt
			if (Btn1 != null) ((HudPictureBox)(object)Btn1).Image = 100668300;
			if (Btn2 != null) ((HudPictureBox)(object)Btn2).Image = 100668273;
			if (Btn3 != null) ((HudPictureBox)(object)Btn3).Image = 100668268;
			if (Btn4 != null) ((HudPictureBox)(object)Btn4).Image = 100668294;
			if (Btn5 != null) ((HudPictureBox)(object)Btn5).Image = 100668277;
			if (Btn6 != null) ((HudPictureBox)(object)Btn6).Image = 100668296;
			if (Btn7 != null) ((HudPictureBox)(object)Btn7).Image = 100670841;
			if (Btn8 != null) ((HudPictureBox)(object)Btn8).Image = 100670842;
			if (Btn9 != null) ((HudPictureBox)(object)Btn9).Image = 100670843;
			if (Btn10 != null) ((HudPictureBox)(object)Btn10).Image = 100675640;
			if (Btn11 != null) ((HudPictureBox)(object)Btn11).Image = 100675642;
			if (Btn12 != null) ((HudPictureBox)(object)Btn12).Image = 100668295;
			if (Btn13 != null) ((HudPictureBox)(object)Btn13).Image = 100668330;
			if (Btn14 != null) ((HudPictureBox)(object)Btn14).Image = 100668331;
			if (Btn15 != null) ((HudPictureBox)(object)Btn15).Image = 100673779;
			if (Btn16 != null) ((HudPictureBox)(object)Btn16).Image = 100673761;
			if (Btn17 != null) ((HudPictureBox)(object)Btn17).Image = 100673771;
			if (Btn18 != null) ((HudPictureBox)(object)Btn18).Image = 100673786;
			if (Btn19 != null) ((HudPictureBox)(object)Btn19).Image = 100686625;
			if (Btn20 != null) ((HudPictureBox)(object)Btn20).Image = 100686683;
			if (Btn21 != null) ((HudPictureBox)(object)Btn21).Image = 100686637;
			if (Btn22 != null) ((HudPictureBox)(object)Btn22).Image = 100686649;
			if (Btn23 != null) ((HudPictureBox)(object)Btn23).Image = 100686654;
			if (Btn24 != null) ((HudPictureBox)(object)Btn24).Image = 100686629;
			if (Btn25 != null) ((HudPictureBox)(object)Btn25).Image = 100686667;
			if (Btn26 != null) ((HudPictureBox)(object)Btn26).Image = 100686678;
			if (Btn27 != null) ((HudPictureBox)(object)Btn27).Image = 100689116;

			// Register resize event handler
			View.Resize += View_Resize;
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("MiniHudView Constructor Exception: " + ex.Message, 5);
		}
	}

	private void View_Resize(object sender, EventArgs e)
	{
		try
		{
			if (View == null || MiniHudWrapper == null) return;

			// Calculate scale factors based on current view size vs default
			double scaleX = (double)((ViewProperties)View).Width / DefaultWidth;
			double scaleY = (double)((ViewProperties)View).Height / DefaultHeight;

			// Use the smaller scale to maintain aspect ratio
			double scale = Math.Min(scaleX, scaleY);

			// Arrays of all buttons and labels
			HudButton[] buttons = { Btn1, Btn2, Btn3, Btn4, Btn5, Btn6, Btn7, Btn8, Btn9, Btn10,
									Btn11, Btn12, Btn13, Btn14, Btn15, Btn16, Btn17, Btn18, Btn19, Btn20,
									Btn21, Btn22, Btn23, Btn24, Btn25, Btn26, Btn27 };

			HudStaticText[] labels = { Lbl1, Lbl2, Lbl3, Lbl4, Lbl5, Lbl6, Lbl7, Lbl8, Lbl9, Lbl10,
									   Lbl11, Lbl12, Lbl13, Lbl14, Lbl15, Lbl16, Lbl17, Lbl18, Lbl19, Lbl20,
									   Lbl21, Lbl22, Lbl23, Lbl24, Lbl25, Lbl26, Lbl27 };

			// Base button size
			int baseButtonSize = 24;
			int baseLabelHeight = 12;

			// Calculate scaled sizes
			int scaledButtonSize = (int)(baseButtonSize * scale);
			int scaledLabelHeight = (int)(baseLabelHeight * scale);

			// Resize and reposition all buttons and labels
			for (int i = 0; i < 27; i++)
			{
				if (buttons[i] != null)
				{
					int x = (int)(baseButtonX[i] * scale);
					int y = (int)(baseButtonY[i] * scale);
					MiniHudWrapper.SetControlRect((HudControl)(object)buttons[i],
						new System.Drawing.Rectangle(x, y, scaledButtonSize, scaledButtonSize));
				}

				if (labels[i] != null)
				{
					int x = (int)(baseLabelX[i] * scale);
					int y = (int)(baseLabelY[i] * scale);
					int scaledLabelWidth = (int)(baseLabelWidth[i] * scale);
					MiniHudWrapper.SetControlRect((HudControl)(object)labels[i],
						new System.Drawing.Rectangle(x, y, scaledLabelWidth, scaledLabelHeight));
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("MiniHudView Resize Exception: " + ex.Message, 5);
		}
	}

	private ACImage GetIcon()
	{
		ACImage result = null;
		try
		{
			Assembly assembly = typeof(MiniHudView).Assembly;
			using (Stream stream = assembly.GetManifestResourceStream("MegaRadar.Images.icon2.png"))
			{
				if (stream != null)
				{
					using (Bitmap bitmap = new Bitmap(stream))
					{
						result = new ACImage(bitmap);
					}
				}
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("MiniHudView GetIcon Exception: " + ex.Message, 5);
		}
		return result;
	}

	public void Dispose()
	{
		try
		{
			if (View != null)
			{
				View.Resize -= View_Resize;
				View.Dispose();
			}
		}
		catch (Exception ex)
		{
			CoreManager.Current.Actions.AddChatText("MiniHudView Dispose Exception: " + ex.Message, 5);
		}
	}
}
