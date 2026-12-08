using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using FitTrackTPS.Properties;

namespace FitTrackTPS
{
    /// <summary>Returns embedded gym images sized for UI cards and hero banners.</summary>
    static class FitTrackImages
    {
        static Image premiumLandscapeCache;
        static Image basicLandscapeCache;
        static Image eliteLandscapeCache;

        public static Image HeroBanner()
        {
            return FirstValid(
                Resources.Moody_Green_Gym_Training_Banner,
                Resources.fit2,
                Resources.fit,
                Resources.fitness,
                Resources.Neon_Green_Fitness_Banner);
        }

        /// <summary>Hero height so the full banner width fits without cropping (letterbox only if clamped).</summary>
        public static int BannerHeightForWidth(int width)
        {
            if (width <= 0)
                return 192;
            Image img = HeroBanner();
            if (img == null || img.Width <= 0)
                return 192;
            int h = (int)Math.Round(width * (img.Height / (double)img.Width));
            if (h < 160)
                return 160;
            if (h > 340)
                return 340;
            return h;
        }

        public static Image ForPlan(string planName, int index)
        {
            return PlanCardLandscape(planName, index);
        }

        /// <summary>16:9 image for membership plan cards.</summary>
        public static Image PlanCardLandscape(string planName, int index)
        {
            Image img = null;
            if (IsBasicPlan(planName))
                img = BasicPlanLandscape();
            else if (IsPremiumPlan(planName))
                img = PremiumPlanLandscape();
            else if (IsElitePlan(planName))
                img = ElitePlanLandscape();
            else
                img = ForPlanIndex(index);
            return EnsureLandscape16x9(img);
        }

        static Image EnsureLandscape16x9(Image img)
        {
            if (img == null)
                return Placeholder();
            if (img.Width >= img.Height * 1.25f)
                return img;
            Bitmap cropped = ToLandscapeCrop(img, 16, 9);
            return cropped != null ? cropped : img;
        }

        public static Image BasicPlanLandscape()
        {
            if (basicLandscapeCache != null)
                return basicLandscapeCache;
            if (Resources.BasicPlanHamster != null)
                basicLandscapeCache = ToLandscapeCrop(Resources.BasicPlanHamster, 16, 9);
            return basicLandscapeCache != null ? basicLandscapeCache : ForPlanIndex(0);
        }

        public static bool IsBasicPlan(string planName)
        {
            if (string.IsNullOrEmpty(planName))
                return false;
            return planName.IndexOf("basic", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static Image PremiumPlanLandscape()
        {
            if (premiumLandscapeCache != null)
                return premiumLandscapeCache;
            if (Resources.PremiumPlanDuck != null)
                premiumLandscapeCache = ToLandscapeCrop(Resources.PremiumPlanDuck, 16, 9);
            return premiumLandscapeCache != null ? premiumLandscapeCache : ForPlanIndex(1);
        }

        public static bool IsPremiumPlan(string planName)
        {
            if (string.IsNullOrEmpty(planName))
                return false;
            return planName.IndexOf("premium", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static Image ElitePlanLandscape()
        {
            if (eliteLandscapeCache != null)
                return eliteLandscapeCache;
            if (Resources.ElitePlanHamster != null)
                eliteLandscapeCache = ToLandscapeCrop(Resources.ElitePlanHamster, 16, 9);
            return eliteLandscapeCache != null ? eliteLandscapeCache : ForPlanIndex(2);
        }

        public static bool IsElitePlan(string planName)
        {
            if (string.IsNullOrEmpty(planName))
                return false;
            return planName.IndexOf("elite", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static Image ForPlanIndex(int index)
        {
            Image[] pool = new Image[]
            {
                Resources.BasicPlanHamster,
                Resources.PremiumPlanDuck,
                Resources.ElitePlanHamster,
                Resources.fit2,
                Resources.fitness,
                Resources.Moody_Green_Gym_Training_Banner
            };
            if (index < 0)
                index = 0;
            for (int i = 0; i < pool.Length; i++)
            {
                Image img = pool[(index + i) % pool.Length];
                if (img != null)
                    return EnsureLandscape16x9(img);
            }
            return Placeholder();
        }

        /// <summary>Center-crops to 16:9 (or custom) landscape, then scales to a wide card-friendly size.</summary>
        public static Bitmap ToLandscapeCrop(Image source, int aspectW, int aspectH)
        {
            if (source == null)
                return null;
            float target = aspectW / (float)aspectH;
            int srcW = source.Width;
            int srcH = source.Height;
            int cropW;
            int cropH;
            int cropX;
            int cropY;

            if (srcW / (float)srcH >= target)
            {
                cropH = srcH;
                cropW = (int)Math.Round(srcH * target);
                cropX = (srcW - cropW) / 2;
                cropY = 0;
            }
            else
            {
                cropW = srcW;
                cropH = (int)Math.Round(srcW / target);
                if (cropH > srcH)
                    cropH = srcH;
                cropX = 0;
                cropY = (srcH - cropH) / 2;
            }

            const int outW = 960;
            int outH = (int)Math.Round(outW / target);
            Bitmap result = new Bitmap(outW, outH);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.Clear(Color.FromArgb(30, 41, 59));
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(source,
                    new Rectangle(0, 0, outW, outH),
                    new Rectangle(cropX, cropY, cropW, cropH),
                    GraphicsUnit.Pixel);
            }
            return result;
        }

        static Image FirstValid(params Image[] candidates)
        {
            for (int i = 0; i < candidates.Length; i++)
            {
                if (candidates[i] != null && candidates[i].Width > 4 && candidates[i].Height > 4)
                    return candidates[i];
            }
            return Placeholder();
        }

        static Image Placeholder()
        {
            Bitmap bmp = new Bitmap(400, 260);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 41, 59));
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(234, 179, 8)))
                    g.FillRectangle(accent, 0, 120, bmp.Width, 4);
            }
            return bmp;
        }
    }
}