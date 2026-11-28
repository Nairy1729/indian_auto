namespace AutoSim.Core.Save
{
    public interface ISaveService
    {
        bool HasSave { get; }
        GameSaveData Data { get; }
        void LoadOrCreate(GameSaveData defaultData);
        void Save();
        void DeleteSave();
    }
}
