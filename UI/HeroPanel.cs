using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RealEstateApp.UI;

public sealed class HeroPanel : Panel
{
    private const double SlideDurationSeconds = 6;
    private const double CrossfadeDurationSeconds = 1;
    private readonly List<Image> slides = new();
    private readonly System.Windows.Forms.Timer animationTimer = new() { Interval = 33 };
    private readonly Stopwatch slideClock = Stopwatch.StartNew();
    private readonly Stopwatch textClock = Stopwatch.StartNew();
    private readonly Rectangle[] slideDots = new Rectangle[3];
    private Form observedForm;
    private int currentSlide;

    public static bool EnableAnimations { get; set; } = true;

    public HeroPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        LoadSlides();
        animationTimer.Tick += AnimationTimerTick;
        VisibleChanged += (sender, args) => UpdateAnimationState();
    }

    private void LoadSlides()
    {
        string assetDirectory = Path.Combine(AppContext.BaseDirectory, "Assets");
        for (int index = 1; index <= 3; index++)
        {
            string path = new[] { ".jpg", ".png" }
                .Select(extension => Path.Combine(assetDirectory, $"login-{index}{extension}"))
                .FirstOrDefault(File.Exists);
            if (path == null) continue;

            using FileStream file = File.OpenRead(path);
            using MemoryStream copy = new();
            file.CopyTo(copy);
            copy.Position = 0;
            using Image source = Image.FromStream(copy);
            slides.Add(new Bitmap(source));
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        BindToParentForm();
        UpdateAnimationState();
    }

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        BindToParentForm();
    }

    private void BindToParentForm()
    {
        Form parentForm = FindForm();
        if (parentForm == null || parentForm == observedForm) return;
        if (observedForm != null) observedForm.FormClosing -= ParentFormClosing;
        observedForm = parentForm;
        observedForm.FormClosing += ParentFormClosing;
    }

    private void ParentFormClosing(object sender, FormClosingEventArgs e)
    {
        animationTimer.Stop();
    }

    private void UpdateAnimationState()
    {
        if (!EnableAnimations || IsDisposed || !IsHandleCreated || !Visible)
        {
            animationTimer.Stop();
            Invalidate();
            return;
        }
        if (!animationTimer.Enabled) animationTimer.Start();
    }

    private void AnimationTimerTick(object sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated || !Visible)
        {
            animationTimer.Stop();
            return;
        }

        if (EnableAnimations && slides.Count > 1 && slideClock.Elapsed.TotalSeconds >= SlideDurationSeconds)
        {
            int advances = (int)(slideClock.Elapsed.TotalSeconds / SlideDurationSeconds);
            currentSlide = (currentSlide + advances) % slides.Count;
            slideClock.Restart();
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width <= 1 || Height <= 1) return;

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        if (slides.Count == 0)
            DrawFallbackBackground(graphics);
        else
            DrawSlideshow(graphics);

        DrawOverlay(graphics);
        DrawHeroText(graphics);
        DrawSlideIndicators(graphics);
    }

    private void DrawSlideshow(Graphics graphics)
    {
        double elapsed = EnableAnimations ? slideClock.Elapsed.TotalSeconds : 0;
        float kenBurnsProgress = EnableAnimations
            ? Clamp01((float)(elapsed / 8d))
            : 0;
        DrawCover(graphics, slides[currentSlide], kenBurnsProgress, 1f);

        if (!EnableAnimations || slides.Count < 2 || elapsed < SlideDurationSeconds - CrossfadeDurationSeconds)
            return;

        float transition = Clamp01((float)((elapsed - (SlideDurationSeconds - CrossfadeDurationSeconds)) / CrossfadeDurationSeconds));
        int nextSlide = (currentSlide + 1) % slides.Count;
        DrawCover(graphics, slides[nextSlide], 0, transition);
    }

    private void DrawCover(Graphics graphics, Image image, float progress, float opacity)
    {
        float panelWidth = ClientSize.Width;
        float panelHeight = ClientSize.Height;
        float zoom = 1f + 0.08f * Clamp01(progress);
        float targetAspect = panelWidth / panelHeight;
        float sourceWidth = image.Width;
        float sourceHeight = image.Height;
        if (sourceWidth / sourceHeight > targetAspect)
            sourceWidth = sourceHeight * targetAspect;
        else
            sourceHeight = sourceWidth / targetAspect;

        sourceWidth /= zoom;
        sourceHeight /= zoom;
        float drift = (Clamp01(progress) - 0.5f) * 0.18f;
        float sourceX = (image.Width - sourceWidth) * (0.5f + drift);
        float sourceY = (image.Height - sourceHeight) * (0.5f - drift);
        RectangleF source = new(sourceX, sourceY, sourceWidth, sourceHeight);
        Rectangle destination = ClientRectangle;

        if (opacity >= 0.999f)
        {
            graphics.DrawImage(image, destination, source, GraphicsUnit.Pixel);
            return;
        }

        using ImageAttributes attributes = new();
        ColorMatrix matrix = new() { Matrix33 = Clamp01(opacity) };
        attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
        graphics.DrawImage(image, destination, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
    }

    private void DrawFallbackBackground(Graphics graphics)
    {
        using LinearGradientBrush gradient = new(
            ClientRectangle,
            Color.FromArgb(255, 24, 45, 80),
            Color.FromArgb(255, 55, 80, 132),
            LinearGradientMode.ForwardDiagonal);
        graphics.FillRectangle(gradient, ClientRectangle);

        int baseline = (int)(ClientSize.Height * 0.82f);
        using SolidBrush distantBuilding = new(Color.FromArgb(75, 182, 199, 224));
        using SolidBrush middleBuilding = new(Color.FromArgb(105, 117, 153, 191));
        using SolidBrush nearBuilding = new(Color.FromArgb(145, 62, 93, 143));
        graphics.FillRectangle(distantBuilding, ClientSize.Width * 0.64f, baseline - ClientSize.Height * 0.34f, ClientSize.Width * 0.17f, ClientSize.Height * 0.34f);
        graphics.FillRectangle(middleBuilding, ClientSize.Width * 0.78f, baseline - ClientSize.Height * 0.48f, ClientSize.Width * 0.16f, ClientSize.Height * 0.48f);
        graphics.FillRectangle(nearBuilding, ClientSize.Width * 0.9f, baseline - ClientSize.Height * 0.27f, ClientSize.Width * 0.13f, ClientSize.Height * 0.27f);
        using Pen windows = new(Color.FromArgb(95, 235, 242, 250), Math.Max(1f, DeviceDpi / 96f));
        for (int row = 0; row < 5; row++)
        {
            float y = baseline - ClientSize.Height * 0.43f + row * ClientSize.Height * 0.065f;
            graphics.DrawLine(windows, ClientSize.Width * 0.81f, y, ClientSize.Width * 0.92f, y);
        }
    }

    private void DrawOverlay(Graphics graphics)
    {
        Rectangle bounds = ClientRectangle;
        using LinearGradientBrush vertical = new(
            bounds,
            Color.FromArgb(72, AppTheme.Primary),
            Color.FromArgb(185, AppTheme.Primary),
            LinearGradientMode.Vertical);
        graphics.FillRectangle(vertical, bounds);

        using LinearGradientBrush horizontal = new(
            bounds,
            Color.FromArgb(132, AppTheme.Primary),
            Color.FromArgb(18, AppTheme.Primary),
            LinearGradientMode.Horizontal);
        graphics.FillRectangle(horizontal, bounds);
    }

    private void DrawHeroText(Graphics graphics)
    {
        float scale = Math.Max(1f, DeviceDpi / 96f);
        float padding = 48f * scale;
        float textWidth = Math.Max(1, ClientSize.Width - padding * 2);
        float top = padding;
        float headlineSize = Math.Clamp(ClientSize.Width / 22f, 22f, 38f);

        using Font brandFont = new("Segoe UI Semibold", 10f, FontStyle.Bold);
        using Font headlineFont = new("Segoe UI Semibold", headlineSize, FontStyle.Bold);
        using Font bodyFont = new("Segoe UI", 12f, FontStyle.Regular);
        using Font bulletFont = new("Segoe UI", 11.5f, FontStyle.Regular);
        using StringFormat wrapped = new() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.Word };
        using SolidBrush white = new(Color.White);
        using SolidBrush muted = new(Color.FromArgb(224, 232, 240));

        graphics.DrawString("REAL ESTATE MANAGEMENT SYSTEM", brandFont, white, new RectangleF(padding, top, textWidth, 24f * scale), wrapped);
        float accentY = top + 31f * scale;
        using Pen accentLine = new(AppTheme.Accent, 2f * scale);
        graphics.DrawLine(accentLine, padding, accentY, padding + 46f * scale, accentY);

        const string headline = "Manage every property, booking and payment in one place.";
        float headlineTop = Math.Max(top + 72f * scale, ClientSize.Height * 0.29f);
        float availableHeadlineHeight = Math.Max(headlineFont.GetHeight(graphics) * 2, ClientSize.Height * 0.35f);
        SizeF headlineSizeMeasured = graphics.MeasureString(headline, headlineFont, new SizeF(textWidth, availableHeadlineHeight), wrapped);
        float headlineProgress = EnableAnimations ? Clamp01((float)(textClock.Elapsed.TotalMilliseconds / 700d)) : 1f;
        float headlineY = headlineTop + (1f - headlineProgress) * 20f * scale;
        using SolidBrush headlineBrush = new(Color.FromArgb(Alpha(headlineProgress), Color.White));
        graphics.DrawString(headline, headlineFont, headlineBrush, new RectangleF(padding, headlineY, textWidth, Math.Min(availableHeadlineHeight, headlineSizeMeasured.Height + 4f * scale)), wrapped);

        float subtitleY = headlineTop + headlineSizeMeasured.Height + 22f * scale;
        graphics.DrawString("A smarter way to manage every property.", bodyFont, muted, new RectangleF(padding, subtitleY, textWidth, 32f * scale), wrapped);

        string[] benefits =
        {
            "Secure sign-in with email OTP",
            "Bookings, installments and receipts",
            "Reports and agent commissions"
        };
        float bulletY = subtitleY + 50f * scale;
        float lineHeight = 28f * scale;
        for (int index = 0; index < benefits.Length; index++)
        {
            float delay = 700f + index * 250f;
            float progress = EnableAnimations
                ? Clamp01((float)((textClock.Elapsed.TotalMilliseconds - delay) / 400d))
                : 1f;
            if (progress <= 0) continue;
            using SolidBrush bulletBrush = new(Color.FromArgb(Alpha(progress), Color.White));
            using SolidBrush checkBrush = new(Color.FromArgb(Alpha(progress), AppTheme.Accent));
            float y = bulletY + index * lineHeight;
            graphics.DrawString("✓", bulletFont, checkBrush, padding, y, wrapped);
            graphics.DrawString(benefits[index], bulletFont, bulletBrush, padding + 25f * scale, y, wrapped);
        }

    }

    private void DrawSlideIndicators(Graphics graphics)
    {
        Array.Clear(slideDots, 0, slideDots.Length);
        if (slides.Count < 2) return;

        float scale = Math.Max(1f, DeviceDpi / 96f);
        float dotHeight = 7f * scale;
        float activeWidth = 24f * scale;
        float regularWidth = 7f * scale;
        float gap = 10f * scale;
        float totalWidth = activeWidth + (slides.Count - 1) * regularWidth + (slides.Count - 1) * gap;
        float x = (ClientSize.Width - totalWidth) / 2f;
        float y = ClientSize.Height - 28f * scale;
        using SolidBrush active = new(Color.White);
        using SolidBrush inactive = new(Color.FromArgb(150, Color.White));

        for (int index = 0; index < slides.Count && index < slideDots.Length; index++)
        {
            float width = index == currentSlide ? activeWidth : regularWidth;
            Rectangle bounds = Rectangle.Round(new RectangleF(x, y, width, dotHeight));
            slideDots[index] = bounds;
            using GraphicsPath path = RoundedRectangle(bounds, dotHeight / 2f);
            graphics.FillPath(index == currentSlide ? active : inactive, path);
            x += width + gap;
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (!EnableAnimations) return;
        for (int index = 0; index < slides.Count && index < slideDots.Length; index++)
        {
            if (!slideDots[index].Contains(e.Location)) continue;
            currentSlide = index;
            slideClock.Restart();
            Invalidate();
            return;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            animationTimer.Stop();
            animationTimer.Dispose();
            if (observedForm != null) observedForm.FormClosing -= ParentFormClosing;
            foreach (Image image in slides) image.Dispose();
            slides.Clear();
        }
        base.Dispose(disposing);
    }

    private static GraphicsPath RoundedRectangle(Rectangle rectangle, float radius)
    {
        GraphicsPath path = new();
        float diameter = Math.Min(radius * 2, Math.Min(rectangle.Width, rectangle.Height));
        path.AddArc(rectangle.X, rectangle.Y, diameter, diameter, 180, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Y, diameter, diameter, 270, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rectangle.X, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);

    private static int Alpha(float progress) => Math.Clamp((int)Math.Round(255 * Clamp01(progress)), 0, 255);
}
