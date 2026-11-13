using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.DocumentSequences
{
    public class DocumentSequenceRepository : Repository<DocumentSequence>, IDocumentSequenceRepository
    {
        public DocumentSequenceRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
