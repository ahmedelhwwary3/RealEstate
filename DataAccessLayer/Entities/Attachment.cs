using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Attachment
{
    public long AttachmentId { get; set; }

    public byte EntityType { get; set; }

    public long EntityId { get; set; }

    public string FileName { get; set; } = null!;

    public string StoredFileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string? FileExtension { get; set; }

    public long FileSizeBytes { get; set; }

    public string? Description { get; set; }

    public DateTime UploadedAt { get; set; }

    public long UploadedBy { get; set; }
    public enRecordStatus Status { get; set; }

    public virtual User UploadedByNavigation { get; set; } = null!;
}
