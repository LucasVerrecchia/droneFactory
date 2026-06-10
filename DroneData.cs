class DroneModel
{
    public string Name { get; }
    public string Hull { get; }
    public string Core { get; }
    public string System { get; }
    public string Generator { get; }
    public string Move { get; }
    public string Processor { get; }

    public DroneModel(string name, string hull, string core, string system,
                      string generator, string move, string processor)
    {
        Name = name;
        Hull = hull;
        Core = core;
        System = system;
        Generator = generator;
        Move = move;
        Processor = processor;
    }

    public string[] GetParts() => [Hull, Core, Generator, Move, Processor];
}

static class DroneData
{
    public static readonly DroneModel[] Drones =
    [
        new DroneModel("DXF-1", "Hull_HF1", "Core_C3D1", "System_S3D1", "Generator_GF1", "Move_MF1",  "Processor_P3D1"),
        new DroneModel("RDL-1", "Hull_HG1", "Core_CG1",  "System_SG1",  "Generator_GG1", "Move_ML1",  "Processor_PG1"),
        new DroneModel("WDS-1", "Hull_HS1", "Core_C3D1", "System_S3D1", "Generator_GS1", "Move_MS1",  "Processor_P3D1"),
        new DroneModel("DYM-1", "Hull_HG1", "Core_CG1",  "System_SG1",  "Generator_GG1", "Move_MM1",  "Processor_PG1"),
    ];

    public static readonly string[] AllParts =
    [
        "Hull_HG1", "Hull_HF1", "Hull_HS1",
        "Core_CG1", "Core_C3D1",
        "Generator_GG1", "Generator_GF1", "Generator_GS1",
        "Move_MF1", "Move_ML1", "Move_MS1", "Move_MM1",
        "Processor_PG1", "Processor_P3D1",
    ];

    public static DroneModel? Find(string name) =>
        Array.Find(Drones, d => d.Name == name);
}
