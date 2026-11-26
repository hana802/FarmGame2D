using UnityEngine;

namespace FarmGame2D.Art
{
    public static class FarmEquipmentArt
    {
        private static Sprite axe, sprinkler, stump, sign, feedSack;

        public static Sprite FeedSack => feedSack ??= PixelSprite("Animal Feed Sack", 32f, new[]
        {
            "......................",
            "......................",
            ".......#######........",
            "......#htthtwt#.......",
            ".......#hhttw#........",
            "........#tww#.........",
            ".......#ggggg#........",
            "......#httwgtw#.......",
            ".....#hhtttgttw#......",
            "....#hhttttttttw#.....",
            "...#hhtttgggttttw#....",
            "...#httgggggggttw#....",
            "..#hhttgggygggtttw#...",
            "..#httggyygygggttw#...",
            "..#httgggyyggggttw#...",
            "..#httggyygygggttw#...",
            "..#httgggyyggggttw#...",
            "..#htttgggygggttww#...",
            "..#thttttgggtttwww#...",
            "...#thttttttttwww#....",
            "....#wwttttwwwww#.....",
            ".....###########......",
            "......................",
            "......................",
        });

        public static Sprite Axe => axe ??= PixelSprite("Held Axe", 20f, new[]
        {
            "..............", ".....####.....", "....#ww#s###..", "....#ww#ssll#.",
            "....#ww#sssl#.", ".....###sssl#.", ".....#w#sss#..", ".....#w####...",
            ".....#w#......", ".....#w#......", ".....#w#......", ".....#w#......",
            ".....#w#......", ".....#w#......", ".....#w#......", ".....###......"
        });

        public static Sprite Sprinkler => sprinkler ??= PixelSprite("Four-Way Sprinkler", 27f, new[]
        {
            "..............", "....######....", "..##lblblb##..", ".#b########b#.",
            ".....#ll#.....", ".....#bs#.....", ".....#bs#.....", "....##ss##....",
            "...#wssssw#...", "...########..."
        });

        public static Sprite Stump => stump ??= PixelSprite("Tree Stump", 21f, new[]
        {
            "...########...", "..#wttttttw#..", ".#wttwwwtttw#.", ".#wttwtwtttw#.",
            "..#wwttttww#..", "..#w######w#..", "..#w#ww##ww#..", ".#ww#ww##www#.",
            "###ww####www##", "...########..."
        });

        public static Sprite Sign => sign ??= PixelSprite("Greenhouse Sign", 22f, new[]
        {
            "..########..", ".#tttttttt#.", "#ttggggggtt#", "#ttgbbbgttt#", "#ttggggggtt#",
            ".#tttttttt#.", "..########..", ".....#w#....", ".....#w#....", ".....###...."
        });

        public static Sprite Greenhouse => FarmBuildingArt.Greenhouse;

        private static Sprite PixelSprite(string name, float pixelsPerUnit, string[] rows)
        {
            var texture = CreateTexture(name, rows[0].Length, rows.Length);
            for (var y = 0; y < rows.Length; y++)
            for (var x = 0; x < rows[y].Length; x++)
                texture.SetPixel(x, rows.Length - 1 - y, Pixel(rows[y][x]));
            return Finish(texture, pixelsPerUnit);
        }

        private static Texture2D CreateTexture(string name, int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(new Color32[width * height]);
            return texture;
        }

        private static Sprite Finish(Texture2D texture, float pixelsPerUnit)
        {
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.1f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private static Color32 Pixel(char value) => value switch
        {
            '#' => new(50, 39, 35, 255), 'w' => new(147, 85, 49, 255), 't' => new(222, 168, 101, 255),
            's' => new(116, 162, 151, 255), 'l' => new(215, 227, 193, 255),
            'b' => new(156, 196, 190, 255), 'g' => new(54, 96, 72, 255),
            'h' => new(250, 207, 145, 255), 'y' => new(249, 218, 108, 255),
            _ => new(0, 0, 0, 0)
        };
    }
}
