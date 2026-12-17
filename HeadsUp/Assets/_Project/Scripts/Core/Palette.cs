using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// The art bible's palette: the single source for every color in the project.
    /// Style: bright low-poly diorama; a cream bus on a sunny pastel city; phones are the only things that glow.
    /// </summary>
    public static class Palette
    {
        // Bus interior
        public static Color Interior => Hex("#F1E6CF");     // cream walls and ceiling
        public static Color Floor => Hex("#5E6B7A");        // slate rubber floor
        public static Color Trim => Hex("#D8C9A8");         // baseboards, window frames
        public static Color Pole => Hex("#E0A82E");         // mustard poles
        public static Color SeatBlue => Hex("#2F5D9E");     // MBT seat fabric
        public static Color SeatOrange => Hex("#E8803A");   // MBT seat fabric (priority + accent rows)
        public static Color SeatFrame => Hex("#3B4352");
        public static Color EyeWhite => Hex("#FBF8F1");
        public static Color MouthInner => Hex("#5A2430");
        public static Color SeatShell => Hex("#E4E6EA");   // moulded seat shells, light grey plastic
        public static Color Exterior => Hex("#FBF7EE");     // bus body
        public static Color Stripe => Hex("#2F5D9E");       // MBT livery stripe
        public static Color Glass => new Color(0.75f, 0.88f, 0.95f, 0.25f);
        public static Color Door => Hex("#C9D6DE");

        // City
        public static Color Sky => Hex("#BFE3F5");
        public static Color SkyHorizon => Hex("#EAF4F2");
        public static Color Road => Hex("#7D828E");
        public static Color Sidewalk => Hex("#D9D2C3");
        public static Color Lane => Hex("#F3EDE0");
        public static Color Coral => Hex("#F4B6A6");
        public static Color Mint => Hex("#A8D8C8");
        public static Color Butter => Hex("#F6E3A1");
        public static Color Lilac => Hex("#CDBFE6");
        public static Color Peach => Hex("#F7CBA0");
        public static Color Leaf => Hex("#7FB77E");
        public static Color Bark => Hex("#8A6A4F");

        // Light story
        public static Color Shadow => Hex("#4E5A6E");       // cool slate shadow / ambient ground
        public static Color SunKey => Hex("#FFF2DC");       // warm key light
        public static Color AmbientSky => Hex("#B9D4EA");
        public static Color AmbientEquator => Hex("#D9D4C8");
        public static Color AmbientGround => Hex("#6B5E50");
        public static Color Accent => Hex("#FFF6E0");       // phone glow white

        // People
        public static Color Skin1 => Hex("#8D5A3B");
        public static Color Skin2 => Hex("#C98E64");
        public static Color Skin3 => Hex("#E9B990");
        public static Color Skin4 => Hex("#6B4430");
        public static Color Hair => Hex("#2A2420");
        public static Color HairGrey => Hex("#9A9590");
        public static Color RiderCoat => Hex("#24345C");    // the navy coat
        public static Color Charcoal => Hex("#3A3D44");
        public static Color TommyShirt => Hex("#5B7BA8");
        public static Color AmaBlouse => Hex("#F2EDE4");
        public static Color AmaSkirt => Hex("#3D3A4B");
        public static Color PriyaCardigan => Hex("#C96F4A");
        public static Color PriyaBeret => Hex("#8E3B46");
        public static Color MarcusCoat => Hex("#6B6F5E");

        // App glow colors (spec §5.1)
        public static Color AppMessages => Hex("#3C8DF0");
        public static Color AppMail => Hex("#F4F6FA");
        public static Color AppMaps => Hex("#3DBE6A");
        public static Color AppFeed => Hex("#F0903C");
        public static Color AppVideo => Hex("#9A5CF0");
        public static Color AppSpark => Hex("#F04B5A");
        public static Color AppNotes => Hex("#F2D04B");
        public static Color AppLock => Hex("#7A86A8");

        // Battery bar
        public static Color BatteryGreen => Hex("#57C26B");
        public static Color BatteryYellow => Hex("#F2D04B");
        public static Color BatteryOrange => Hex("#F0903C");
        public static Color BatteryRed => Hex("#EC4F4F");
        public static Color BatteryBack => Hex("#2A2E38");

        // Attention overlay
        public static Color AttAbsorbed => Hex("#F0903C");
        public static Color AttGlancing => Hex("#F2D04B");
        public static Color AttPresent => Hex("#57C26B");
        public static Color AttAsleep => Hex("#9AA3B5");

        // UI
        public static Color Ink => Hex("#1F2633");
        public static Color Paper => Hex("#F7F1E3");
        public static Color Led => Hex("#FFB547");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        public static Color WithAlpha(this Color c, float a) { c.a = a; return c; }
    }
}
