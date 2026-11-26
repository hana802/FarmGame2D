using System;
using UnityEngine;

namespace FarmGame2D.Art
{
    internal static partial class FarmBuildingArt
    {
        private const int HouseWidth = 80;
        private const int HouseGroundHeight = 36;
        private const int HouseRoofHeight = 46;
        private const float HousePixelsPerUnit = 16f;
        private const float HouseBasePivotPixels = 4f;
        public const float UpperStoryHeight = 1.25f;
        public const float UpperWallOffset = (HouseGroundHeight - HouseBasePivotPixels) / HousePixelsPerUnit;

        private static Sprite house, lowerFloor, upperRoof, upperWall, upstairsWindow, porch, chimney, kitchenWindow;
        private static Sprite greenhouse, glassWing, roofVent;

        public static Sprite House => house ??= Paint("Coastal farmhouse", HouseWidth, HouseGroundHeight + HouseRoofHeight,
            HousePixelsPerUnit, HouseBasePivotPixels / (HouseGroundHeight + HouseRoofHeight),
            (x, y) => y < HouseGroundHeight ? GroundFloorPixel(x, y) : RoofPixel(x, y - HouseGroundHeight));
        public static Sprite LowerFloor => lowerFloor ??= Paint("Coastal farmhouse ground floor", HouseWidth, HouseGroundHeight,
            HousePixelsPerUnit, HouseBasePivotPixels / HouseGroundHeight, GroundFloorPixel);
        public static Sprite UpperRoof => upperRoof ??= Paint("Coastal farmhouse roof", HouseWidth, HouseRoofHeight,
            HousePixelsPerUnit, 0f, RoofPixel);
        public static Sprite UpperWall => upperWall ??= Paint("Coastal farmhouse upper wall", HouseWidth, 20,
            HousePixelsPerUnit, 0f, (x, y) => SidingPixel(x, y, 20));
        public static Sprite UpstairsWindow => upstairsWindow ??= Paint("Blue shuttered upstairs window", 16, 16,
            HousePixelsPerUnit, 0f, (x, y) => HouseWindowPixel(x, y, 16, 16));
        public static Sprite KitchenWindow => kitchenWindow ??= Paint("Coastal kitchen casement", 18, 17,
            HousePixelsPerUnit, 0f, (x, y) => HouseWindowPixel(x, y, 18, 17));

        public static Sprite Porch => porch ??= Make("Coastal stone landing", 16f, new[]
        {
            "..ZZZZZZZZZZZZZZZZZZZZZZ..", ".ZCCCCCCCCCCCCCCCCCCCCCCZ.",
            ".CFFFCCFFFFCCFFFFCCFFFFFC.", "ZCCCCCCCCCCCCCCCCCCCCCCCCZ",
            "ZCZZZZZCZZZZZCZZZZZCZZZZZC", ".ZZZZZZZZZZZZZZZZZZZZZZZZ."
        }, 0f);

        public static Sprite Chimney => chimney ??= Make("Whitewashed kitchen chimney", 16f, new[]
        {
            ".ZZZZZZZZZZ.", "ZFFFFFFFFFCZ", "ZCCCCCCCCCCZ", ".ZFFFCCFCZ.",
            ".ZFFCCFFCZ.", ".ZCCCCCCCZ.", ".ZFFFFFCCZ.", ".ZFFFCCFCZ.",
            ".ZCCCCCCCZ.", ".ZFFFCFCCZ.", ".ZFFFFFCCZ.", ".ZZZZZZZZZ."
        }, 0f);

        public static Sprite Greenhouse => greenhouse ??= Paint("White-frame coastal greenhouse", 120, 94,
            25f, 0.1f, GreenhousePixel);

        public static Sprite GlassWing => glassWing ??= Make("White greenhouse glass wing", 10f, new[]
        {
            ".......FFFF.....", ".....FFaaAFaaF..", "...FFaaFaAFaaaF.", ".FFaaaaFaAFaaaaF",
            "FFFFFFFFFFFFFFFF", "FaaAFaaAFaaAFaaF", "FaAaFaAaFaAaFaAF", "FAaqFAaqFAaqFAqF",
            "FaaqFaaqFaaqFaqF", "FFFFFFFFFFFFFFFF", "ZCCCFCCCFCCCFCCZ", "ZZZZZZZZZZZZZZZZ"
        });

        public static Sprite RoofVent => roofVent ??= Make("White greenhouse roof vent", 12f, new[]
        {
            "..FFFFFFFFFFFF..", ".FaaAaFaaAaaFaF.", "FaaAaaFaAaaaFaaF", "FFFFFFFFFFFFFFFF",
            "FZCCCCCCCCCCCCZF", "ZZZZZZZZZZZZZZZZ"
        });

        private static char GroundFloorPixel(int x, int y)
        {
            if (x < 6 || x >= 74 || y == 0) return '.';
            if (x is >= 32 and <= 47 && y is >= 3 and <= 25)
            {
                if (y == 3 || x is 32 or 47 || y == 25) return 'Z';
                if (x is 33 or 46 || y == 24) return 'F';
                if (x is 43 or 44 && y is 12 or 13) return 'K';
                if (y is >= 17 and <= 21 && x is >= 37 and <= 42) return x == 37 || y == 21 ? 'A' : 'a';
                return x >= 44 || (x - 35) % 4 == 0 ? 'N' : 'B';
            }

            if (y is >= 15 and < 30)
            {
                if (x is >= 10 and < 26) return HouseWindowPixel(x - 10, y - 15, 16, 15);
                if (x is >= 54 and < 70) return HouseWindowPixel(x - 54, y - 15, 16, 15);
            }

            if (y <= 5) return y == 1 || x is 6 or 73 ? 'Z' : y == 5 || (x + y / 2 * 4) % 12 == 0 ? 'C' : 'I';
            return SidingPixel(x, y, HouseGroundHeight);
        }

        private static char SidingPixel(int x, int y, int height)
        {
            if (x < 6 || x >= 74) return '.';
            if (x is 6 or 73 || y == height - 1) return 'Z';
            if (x is 7 or 8 or 71 or 72 || y % 5 == 0) return 'C';
            return x >= 66 || y >= height - 3 ? 'I' : 'F';
        }

        private static char HouseWindowPixel(int x, int y, int width, int height)
        {
            if (y == 0 || x == 0 || x == width - 1 || y == height - 1) return 'Z';
            if (y == 1 || y == height - 2 || x == 4 || x == width - 5 || y == height / 2) return 'F';
            if (x < 4 || x >= width - 4) return y % 3 == 0 ? 'N' : 'B';
            return x == width / 2 || (x + y) % 9 == 0 ? 'A' : 'a';
        }

        private static char RoofPixel(int x, int y)
        {
            var inset = Mathf.Max(0, (y - 3) * 23 / (HouseRoofHeight - 4));
            if (x < inset || x >= HouseWidth - inset) return '.';
            if (y == 0 || x == inset || x == HouseWidth - inset - 1) return 'Z';
            if (y <= 2 || y >= HouseRoofHeight - 2) return 'H';

            var distanceFromGableEdge = 17 - y * 3 / 4 - Mathf.Abs(x - 40);
            if (distanceFromGableEdge >= 0)
            {
                if (distanceFromGableEdge <= 1) return 'F';
                if (distanceFromGableEdge == 2) return 'H';
                if (y is >= 6 and <= 13 && x is >= 36 and <= 44)
                    return x is 36 or 44 || y is 6 or 13 ? 'C' : 'N';
                return y % 4 == 0 ? 'C' : 'I';
            }

            var shingleRow = y / 5;
            if (y % 5 == 0 || (x + shingleRow % 2 * 5) % 10 == 0) return 'N';
            return x > 52 ? 'B' : y % 5 == 4 ? 'H' : 'D';
        }

        private static char GreenhousePixel(int x, int y)
        {
            if (y < 2 || y > 90) return '.';
            var inset = 3 + Mathf.Max(0, y - 52) * 53 / 39;
            if (x < inset || x >= 120 - inset) return '.';
            if (x == inset || x == 119 - inset || y == 2) return 'Z';
            if (y < 11) return y == 10 || (x + y / 4 * 7) % 15 == 0 ? 'C' : 'I';
            if (y < 48 && x is >= 46 and <= 73)
            {
                if (x is <= 48 or >= 71 || y == 47 || y is 11 or 26 || x == 60) return 'F';
                if (x is 62 or 63 && y is 22 or 23) return 'K';
                return (x + 2 * y) % 34 < 3 ? 'A' : 'q';
            }

            if (x <= inset + 2 || x >= 117 - inset || y is 11 or 12 or 29 or 30 or 50 or 51 or 52
                || x % 19 is 2 or 3 || x is 59 or 60) return 'F';
            if (y < 25 && (x * 7 + y) % 23 < 8) return 'V';
            if ((x + 2 * y) % 34 < 3) return 'A';
            return y > 52 ? 'a' : 'q';
        }

        private static Sprite Paint(string name, int width, int height, float pixelsPerUnit, float pivot,
            Func<int, int, char> pixel)
        {
            var rows = new string[height];
            var row = new char[width];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++) row[x] = pixel(x, y);
                rows[height - 1 - y] = new string(row);
            }
            return Make(name, pixelsPerUnit, rows, pivot);
        }
    }
}
