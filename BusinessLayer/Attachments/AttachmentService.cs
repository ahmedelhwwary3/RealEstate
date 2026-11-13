using RepositoryLayer.Repositories.Attachments;

namespace BusinessLayer.Attachments;

public class AttachmentService : IAttachmentService
{
    private readonly IAttachmentRepository _repo;

    public AttachmentService(IAttachmentRepository repo)
    {
        _repo = repo;
    }
}
