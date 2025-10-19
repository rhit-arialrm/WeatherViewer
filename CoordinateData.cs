
public class CoordData
{
    public CoordinateData[] Property1 { get; set; }
}

public class CoordinateData
{
    public string name { get; set; }
    public Local_Names local_names { get; set; }
    public float lat { get; set; }
    public float lon { get; set; }
    public string country { get; set; }
    public string state { get; set; }
}

public class Local_Names
{
    public string en { get; set; }
}
