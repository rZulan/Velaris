namespace Application.Common.Interfaces
{
    public interface IRecordExporter<T>
    {
        byte[] Export(List<T> data);
    }
}
