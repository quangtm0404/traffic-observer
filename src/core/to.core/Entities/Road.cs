using NetTopologySuite.Geometries;

public class Road
{
    public Guid Id { get; set; }
    public string Source { get; set; } = "OSM";
    public string? Ref { get; set; }
    public string? Name { get; set; }
    public string? RoadClass { get; set; }
    public int? SpeedLimitKph { get; set; }
    public string? SpeedLimitSource { get; set; }
    public MultiLineString Geom { get; set; } = default!;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<TrafficSegment> Segments { get; set; } = new List<TrafficSegment>();
}

public class TrafficSegment
{
    public Guid Id { get; set; }
    public Guid RoadId { get; set; }
    public Road Road { get; set; } = default!;
    public LineString Geom { get; set; } = default!;

    public ICollection<TrafficObservation> Observations { get; set; } = new List<TrafficObservation>();
}

public class TrafficObservation
{
    public long Id { get; set; }
    public string Provider { get; set; } = default!;
    public Guid? SegmentId { get; set; }
    public TrafficSegment? Segment { get; set; }
    public DateTime Ts { get; set; } = DateTime.UtcNow;
    public float SpeedKph { get; set; }
    public float? FreeflowKph { get; set; }
    public float? Confidence { get; set; }
    public string? Raw { get; set; }   // JSON string
}
