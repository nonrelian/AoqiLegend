public class SpiritInstance
{
    public long uniqueId;
    public long speciesId;

    public int level;
    public int exp;
    public int currentHP;

    public Spirit template;

    public SpiritInstance(Spirit template, long uniqueId)
    {
        this.template = template;
        this.speciesId = template.SpeciesId;
        this.uniqueId = uniqueId;

        level = 1;
        exp = 0;
        currentHP = template.BaseMaxHP;
    }

    public SpiritInstance(SpiritSaveData saveData)
    {
        template = SpiritDatabase.GetSpirit(saveData.speciesId);
        speciesId = saveData.speciesId;
        uniqueId = saveData.uniqueId;

        level = saveData.level;
        exp = saveData.exp;
        currentHP = saveData.currentHP;
    }

    public SpiritSaveData ToSaveData()
    {
        SpiritSaveData saveData = new SpiritSaveData();

        saveData.uniqueId = uniqueId;
        saveData.speciesId = speciesId;
        saveData.level = level;
        saveData.exp = exp;
        saveData.currentHP = currentHP;

        return saveData;
    }
}
