using System.Collections.Generic;
using UnityEngine;

public class SpiritRepository
{
    private long nextUniqueId = 1;
    //建立仓库列表
    private readonly Dictionary<long, SpiritInstance> repository = new Dictionary<long, SpiritInstance>();

    //新获得精灵到仓库
    public SpiritInstance AddNewSpiritToRepository(long speciesId)
    {
        Spirit template = SpiritDatabase.GetSpirit(speciesId);

        if (template == null)
        {
            Debug.LogError("无法找到该精灵");
            return null;
        }
        //实例化一个新的精灵
        SpiritInstance instance = new SpiritInstance(template, nextUniqueId);
        repository.Add(instance.uniqueId, instance);
        nextUniqueId++;

        return instance;
    }

    //从仓库中移除精灵
    public bool RemoveSpirit(long uniqueId)
    {
        return repository.Remove(uniqueId);
    }

    //获取仓库中所有精灵的列表
    public List<SpiritInstance> GetAllSpirits()
    {
        return new List<SpiritInstance>(repository.Values);
    }

    //存储数据
    public SpiritRepositorySaveData ToSaveData()
    {
        SpiritRepositorySaveData saveData = new SpiritRepositorySaveData();

        saveData.nextUniqueId = nextUniqueId;

        foreach (SpiritInstance spirit in repository.Values)
        {
            saveData.spirits.Add(spirit.ToSaveData());
        }

        return saveData;
    }
    //加载数据
    public void LoadFromSaveData(SpiritRepositorySaveData saveData)
    {
        repository.Clear();
        nextUniqueId = saveData.nextUniqueId;

        foreach (SpiritSaveData spiritSaveData in saveData.spirits)
        {
            SpiritInstance spirit = new SpiritInstance(spiritSaveData);

            if (spirit.template == null)
            {
                continue;
            }

            repository.Add(spirit.uniqueId, spirit);
        }
    }
}
