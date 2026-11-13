using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class DocumentSequence
{
    public int DocumentSequenceId { get; set; }

    public string DocumentType { get; set; } = null!;

    public short SequenceYear { get; set; }

    public int LastNumber { get; set; }

    public DateTime ModifiedAt { get; set; }
}
