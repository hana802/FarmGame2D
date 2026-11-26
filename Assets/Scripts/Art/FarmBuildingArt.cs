using System.Linq;
using UnityEngine;

namespace FarmGame2D.Art
{
    internal static partial class FarmBuildingArt
    {
        private static Sprite stairs;
        private static Sprite kitchenCounter, kitchenStove, kitchenShelf;

        public static Sprite KitchenCounter => kitchenCounter ??= Make("Oak prep counter with a sage sink", 16f, new[]
        {
            "..oooooobbboooooooooo..", ".ollllllbbgblllllMMllo.",
            "olllmmmmmmmmmmmlllllllo", "olllmssshsssssmlllllllo",
            "olllmmmmmmmmmmmlllllllo", "olllllllllllllllllllllo",
            "owwwwwwwwwwwwwwwwwwwwwo", "oodddddddddddddddddddoo",
            "odwwwwwwwwodwwwwwwwwwdo", "odwdddMddwodwdddMdddwdo",
            "odwddddddwodwdddddddwdo", "odwwwwwwwwodwwwwwwwwwdo",
            "odddddddddodddddddddddo", "ooooooooooooooooooooooo",
            ".ooo...............ooo."
        }, 0f);

        public static Sprite KitchenStove => kitchenStove ??= Make("Iron range with a glowing firebox", 16f, new[]
        {
            "..mmmmmmmmmmmmmmmm..", ".mMMMMMMMMMMMMMMMMm.",
            "mMMmmmMMMMMmmmMMMMMm", "mMmmssmMMMmssmmMMMMm",
            "mMMmmmMMMMMmmmMMMMMm", "mssssssssssssssssssm",
            "mmMssMssMssMssMssMmm", "mssssssssssssssssssm",
            "msmMMMMMMMMMMMMmsMsm", "msmmoooooooooommsssm",
            "msmmmoooloooommmsssm", "msmmmoPlwlooommmsssm",
            "msmmollwlwlooommsssm", "msmmmmmmmmmmmmmmsssm",
            "mssssssssssssssssssm", "mmmmmmmmmmmmmmmmmmmm",
            ".mmm............mmm."
        }, 0f);

        public static Sprite KitchenShelf => kitchenShelf ??= Make("Oak shelf with crocks and dishes", 16f, new[]
        {
            ".....gggg.....mmm........ooo......",
            ".....gbbg....mhhhmm......olwo.....",
            "....gghhgg...mhbbbm.....olllwo....",
            "....gbbbbg...mbbbbm.....owwwwo....",
            "....gggggg...mmmmm....oooooooo....",
            ".oooooooooooooooooooooooooooooooo.",
            "ollllllllllllllllllllllllllllllllo",
            "owwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwo",
            ".oooooooooooooooooooooooooooooooo.",
            "..odd........................ddo..",
            "..oo..........................oo.."
        }, 0f);

        public static Sprite Stairs => stairs ??= Make("Oak staircase", 16f, new[]
        {
            "oooo................oooo", "owwoooooooooooooooooowwo", "olwllllllllllllllllllwlo",
            "olwwwwwwwwwwwwwwwwwwwwlo", "owoddddddddddddddddddowo", "owollllllllllllllllllowo",
            "owowwwwwwwwwwwwwwwwwwowo", "owoddddddddddddddddddowo", "owollllllllllllllllllowo",
            "owowwwwwwwwwwwwwwwwwwowo", "owoddddddddddddddddddowo", "owollllllllllllllllllowo",
            "owowwwwwwwwwwwwwwwwwwowo", "owoddddddddddddddddddowo", "owollllllllllllllllllowo",
            "owowwwwwwwwwwwwwwwwwwowo", "oloddddddddddddddddddolo",
            "ollllllllllllllllllllllo", "owwwwwwwwwwwwwwwwwwwwwwo", "oooooooooooooooooooooooo"
        }, 0f);

        private static Sprite Make(string name, float pixelsPerUnit, string[] rows, float pivotY = 0.08f)
        {
            var width = rows.Max(row => row.Length);
            var texture = new Texture2D(width, rows.Length, TextureFormat.RGBA32, false)
            {
                name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[width * rows.Length];
            for (var y = 0; y < rows.Length; y++)
            for (var x = 0; x < rows[y].Length; x++)
                pixels[(rows.Length - 1 - y) * width + x] = Pigment(rows[y][x]);
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, width, rows.Length), new Vector2(0.5f, pivotY),
                pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private static Color32 Pigment(char key) => key switch
        {
            'g' => new(49, 96, 72, 255), 'b' => new(147, 196, 185, 255), 'h' => new(222, 235, 201, 255),
            'm' => new(54, 54, 55, 255), 's' => new(112, 114, 103, 255),
            'M' => new(166, 156, 135, 255), 'o' => new(85, 46, 26, 255),
            'w' => new(174, 108, 55, 255), 'l' => new(224, 153, 87, 255), 'd' => new(129, 76, 42, 255),
            'P' => new(242, 207, 160, 255), 'Z' => new(48, 69, 79, 255), 'C' => new(172, 186, 185, 255),
            'I' => new(218, 225, 216, 255), 'F' => new(251, 248, 229, 255), 'B' => new(52, 104, 145, 255),
            'D' => new(67, 130, 171, 255), 'H' => new(119, 174, 202, 255), 'N' => new(36, 76, 111, 255),
            'K' => new(239, 185, 107, 255), 'a' => new(148, 210, 205, 255), 'A' => new(215, 242, 235, 255),
            'q' => new(106, 166, 167, 255), 'V' => new(91, 135, 114, 255), _ => new(0, 0, 0, 0)
        };
    }
}
