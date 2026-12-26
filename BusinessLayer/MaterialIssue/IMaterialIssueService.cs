using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;

namespace BusinessLayer.MaterialIssue;

public interface IMaterialIssueService
{
    IsSuccessAddResponse Add(AddMaterialsIssueRequest request);
}
