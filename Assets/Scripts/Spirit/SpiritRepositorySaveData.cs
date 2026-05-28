using System.Collections.Generic;

[System.Serializable]
public class SpiritRepositorySaveData
{
    public long nextUniqueId = 1;
    public List<SpiritSaveData> spirits = new List<SpiritSaveData>();
}
