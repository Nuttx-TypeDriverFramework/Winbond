namespace Winbond.Devices.W25qxx;

/// <summary>
/// Chip-independent JEDEC / 4-byte Quad-SPI NOR flash geometry and command specification
/// for Winbond W25Qxx devices. Contains zero SoC dependencies so any SoC QSPI/OSPI host
/// binding can consume the vendor specification cleanly from board.cs.
/// </summary>
public sealed record W25qxxNorSpec(
    string Name,
    uint ExpectedJedecId,
    uint TotalBytes,
    uint EraseSize,
    uint BlockEraseSize,
    uint PageSize,
    byte QuadReadCmd,
    byte QuadReadDummy,
    byte QuadProgCmd,
    byte SectorEraseCmd,
    byte BlockEraseCmd,
    bool VolatileQeWrite,
    uint MaxHz)
{
    public static W25qxxNorSpec W25Q512JV { get; } = new(
        Name: "W25Q512JV",
        ExpectedJedecId: 0x00EF4020u,
        TotalBytes: 64u * 1024u * 1024u,
        EraseSize: 4096u,
        BlockEraseSize: 65536u,
        PageSize: 256u,
        QuadReadCmd: 0x6C,
        QuadReadDummy: 8,
        QuadProgCmd: 0x34,
        SectorEraseCmd: 0x21,
        BlockEraseCmd: 0xDC,
        VolatileQeWrite: true,
        MaxHz: 104_000_000u);
}
