using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace WangshuApiPierce4;

internal static class BackgroundSettings
{
	private static readonly Color Tint = Color.FromArgb(136, 11, 17, 22);

	public static string ImagePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WangshuApiPierce", "background.png");

	public static Image Load()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		try
		{
			if (!File.Exists(ImagePath))
			{
				return null;
			}
			using FileStream fileStream = File.OpenRead(ImagePath);
			Image val = Image.FromStream((Stream)fileStream, false, true);
			try
			{
				return (Image)new Bitmap(val);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
			return null;
		}
	}

	public static void Set(string source)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		if (new FileInfo(source).Length > 31457280)
		{
			throw new InvalidDataException("图片文件不能超过 30 MB。");
		}
		string imagePath = ImagePath;
		Directory.CreateDirectory(Path.GetDirectoryName(imagePath));
		string text = imagePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			Image val = Image.FromFile(source);
			try
			{
				if (val.Width < 1 || val.Height < 1 || val.Width > 16000 || val.Height > 16000 || (long)val.Width * (long)val.Height > 100000000)
				{
					throw new InvalidDataException("图片尺寸过大或无效。");
				}
				double num = Math.Min(1.0, 3840.0 / (double)Math.Max(val.Width, val.Height));
				int num2 = Math.Max(1, (int)Math.Round((double)val.Width * num));
				int num3 = Math.Max(1, (int)Math.Round((double)val.Height * num));
				Bitmap val2 = new Bitmap(num2, num3, (PixelFormat)2498570);
				try
				{
					Graphics val3 = Graphics.FromImage((Image)(object)val2);
					try
					{
						val3.InterpolationMode = (InterpolationMode)7;
						val3.CompositingQuality = (CompositingQuality)2;
						val3.SmoothingMode = (SmoothingMode)2;
						val3.DrawImage(val, new Rectangle(0, 0, num2, num3));
						((Image)val2).Save(text, ImageFormat.Png);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			File.Copy(text, imagePath, overwrite: true);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public static void Reset()
	{
		if (File.Exists(ImagePath))
		{
			File.Delete(ImagePath);
		}
	}

	public static void Draw(Graphics graphics, Rectangle bounds, Image image)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (image == null)
		{
			return;
		}
		SolidBrush val = new SolidBrush(Color.FromArgb(11, 17, 22));
		try
		{
			graphics.FillRectangle((Brush)(object)val, bounds);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		double num = Math.Max((double)bounds.Width / (double)image.Width, (double)bounds.Height / (double)image.Height);
		int num2 = (int)Math.Ceiling((double)image.Width * num);
		int num3 = (int)Math.Ceiling((double)image.Height * num);
		Rectangle rectangle = new Rectangle(bounds.X + (bounds.Width - num2) / 2, bounds.Y + (bounds.Height - num3) / 2, num2, num3);
		graphics.InterpolationMode = (InterpolationMode)7;
		graphics.DrawImage(image, rectangle);
		SolidBrush val2 = new SolidBrush(Tint);
		try
		{
			graphics.FillRectangle((Brush)(object)val2, bounds);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
