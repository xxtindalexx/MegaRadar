using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace MegaRadar;

public static class Drawing
{
	private static float TOTAL = 2f;

	private static float SPELLS_PER_ORBIT = 8f;

	public static float ORBIT_RADIUS = 0.5f;

	public static float ORBIT_SPEED = 2f;

	public static float ICON_SIZE = 0.5f;

	public static float ROW_OFFSET = 0.5f;

	public static float ORBIT0 = 0f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT1 = 1f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT2 = 2f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT3 = 3f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT4 = 4f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT5 = 5f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT6 = 6f * (TOTAL / SPELLS_PER_ORBIT);

	public static float ORBIT7 = 7f * (TOTAL / SPELLS_PER_ORBIT);

	public static int IMPERIL = 0;

	public static int ACID = 1;

	public static int BLADE = 2;

	public static int BLUDGEON = 3;

	public static int COLD = 4;

	public static int FIRE = 5;

	public static int LIGHTNING = 6;

	public static int PIERCE = 7;

	public static int VULNERABILITY = 8;

	public static int COORDINATION = 9;

	public static int QUICKNESS = 10;

	public static int MELEE_PREP = 11;

	public static Rectangle DrawText(string text, Font font, Pen pen, out Bitmap result)
	{
		result = null;
		try
		{
			using Bitmap image = new Bitmap(50, 50);
			using Graphics graphics = Graphics.FromImage(image);
			SizeF sizeF = graphics.MeasureString(text, font);
			if (sizeF.IsEmpty)
			{
				return default(Rectangle);
			}
			Rectangle result2 = new Rectangle(0, 0, sizeF.ToSize().Width, sizeF.ToSize().Height);
			result = new Bitmap(result2.Width, result2.Height);
			using Graphics graphics2 = Graphics.FromImage(result);
			graphics2.SmoothingMode = SmoothingMode.AntiAlias;
			graphics2.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			graphics2.PixelOffsetMode = PixelOffsetMode.HighQuality;
			graphics2.Clear(Color.Transparent);
			pen.Width = 0f;
			graphics2.DrawString(text, font, pen.Brush, new PointF(0f, 0f));
			graphics2.Flush();
			return result2;
		}
		catch (Exception)
		{
			return default(Rectangle);
		}
	}

	public static Rectangle DrawRectangle(Rectangle rectangle, Pen pen, out Bitmap result, bool fill = false, int percentageOfMaxSize = 100, int borderWidth = 8)
	{
		result = null;
		try
		{
			pen.Width = borderWidth;
			Rectangle rectangle2 = rectangle;
			if (percentageOfMaxSize < 100)
			{
				rectangle2.Width = percentageOfMaxSize * rectangle2.Width / 100;
			}
			using Bitmap image = new Bitmap(rectangle2.Width, rectangle2.Height);
			using (Graphics.FromImage(image))
			{
				result = new Bitmap(rectangle2.Width, rectangle2.Height);
				using Graphics graphics = Graphics.FromImage(result);
				graphics.SmoothingMode = SmoothingMode.None;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				if (fill)
				{
					graphics.FillRectangle(pen.Brush, rectangle2);
				}
				else
				{
					graphics.DrawRectangle(pen, rectangle2);
				}
				graphics.Flush();
				return rectangle2;
			}
		}
		catch (Exception)
		{
			return default(Rectangle);
		}
	}
}
