using RepositoryLayer.Repositories.DocumentSequences;

namespace BusinessLayer.DocumentSequences;

public class DocumentSequenceService : IDocumentSequenceService
{
    private readonly IDocumentSequenceRepository _repo;

    public DocumentSequenceService(IDocumentSequenceRepository repo)
    {
        _repo = repo;
    }
}
