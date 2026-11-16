using POS.Infrastructure.Dtos;

namespace POS.Infrastructure;

internal interface IDataStorage
{
    StorageDto Load();
    void Save(StorageDto database);
}
