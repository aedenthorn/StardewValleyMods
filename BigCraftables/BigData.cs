using StardewValley.GameData.Machines;

namespace BigCraftables
{
    public class BigData
    {
        public string TexturePath { get; set; }
        public MachineData Data { get; set; }
        public float BigMult { get; set; }

        public BigData(string path = null)
        {
            TexturePath = path;
        }
    }
}