using System;
using System.Collections.Generic;

namespace Practise_for_Endterm.ChinookModels;

public partial class Playlist
{
    public int PlaylistId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Track> Tracks { get; set; } = new List<Track>();
}
