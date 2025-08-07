namespace Ex7.Contracts;

    public interface IClientService
    {
        Task<string> DeleteClientAsync(int idClient);
    }
