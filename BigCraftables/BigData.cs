using StardewValley.GameData.Machines;

namespace BigCraftables
{
    internal class BigData
    {
        public string TexturePath { get; set; }
        public MachineData Data { get; set; }

        public BigData(string path)
        {
            TexturePath = path;
        }
    }
}