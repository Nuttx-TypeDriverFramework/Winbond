using System.Runtime.CompilerServices;
using CSConfig.Hardware;
using CSConfig.NuttX.Families;

namespace Winbond.Devices.W25qxx;

public sealed class W25qxxNode : IDeviceNode
{
    private const string W25qxxHeader = "<w25qxx/w25qxx.h>";

    private static readonly CStruct DriverConfigSchema = new(
        new CType("w25qxx_driver_config_t", W25qxxHeader),
        [
            new CField("cs_id", new CInt(0, CIntKind.U32)),
            new CField("max_hz", new CInt(20_000_000, CIntKind.U32)),
            new CField("spi_mode", new CInt(0, CIntKind.U8)),
            new CField("cs_active_low", new CBool(true)),
            new CField("capacity_bytes", new CInt(0, CIntKind.U32))
        ]);

    public static DriverRef DriverRef { get; } = new(
        Symbol: "w25qxx_driver",
        Compatible: "winbond,w25qxx",
        Header: W25qxxHeader,
        ConfigSymbol: "W25QXX",
        Family: MtdFamily.Ref,
        ConfigSchema: DriverConfigSchema,
        PrivStateType: new CType("w25qxx_priv_storage", W25qxxHeader));

    public W25qxxNode(
        string name,
        ISpiBus bus,
        IPin cs,
        uint maxHz = 20_000_000,
        SpiMode mode = SpiMode.Mode0,
        bool csActiveLow = true,
        uint capacityBytes = 0,
        SourceRef? source = null,
        [CallerFilePath] string callerFile = "",
        [CallerMemberName] string callerMember = "")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(bus);
        ArgumentNullException.ThrowIfNull(cs);

        Name = name;
        Bus = bus;
        Cs = cs;
        MaxHz = maxHz;
        Mode = mode;
        CsActiveLow = csActiveLow;
        CapacityBytes = capacityBytes;
        Source = source ?? new SourceRef(callerFile, callerMember);
    }

    public string Name { get; }
    public ISpiBus Bus { get; }
    public IPin Cs { get; }
    public uint MaxHz { get; }
    public SpiMode Mode { get; }
    public bool CsActiveLow { get; }
    public uint CapacityBytes { get; }

    public IDeviceNode? Parent => Bus;
    public FamilyRef Family => MtdFamily.Ref;
    public DriverRef Driver => DriverRef;
    public SourceRef Source { get; }
    public InitLevel Level => InitLevel.External;

    public IEnumerable<ResourceUse> Resources
    {
        get
        {
            yield return Bus.BuildCsPinResource(Cs, CsActiveLow, Source);
        }
    }

    public IEnumerable<StorageRequest> Storage => [];

    public CValue FamilyConfig => new CStruct(
        MtdFamily.Ref.FamilyConfigType,
        [
            new CField("flags", new CInt(0, CIntKind.U32))
        ]);

    public CValue HwConfig => new CStruct(
        Driver.ConfigType,
        [
            new CField("cs_id", new CInt(Bus.GetCsPinHandle(Cs, CsActiveLow, Source), CIntKind.U32)),
            new CField("max_hz", new CInt(MaxHz, CIntKind.U32)),
            new CField("spi_mode", new CInt((byte)Mode, CIntKind.U8)),
            new CField("cs_active_low", new CBool(CsActiveLow)),
            new CField("capacity_bytes", new CInt(CapacityBytes, CIntKind.U32))
        ]);

    public void Validate(ValidationContext ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);

        Bus.ValidateCsPin(Cs, Source, ctx);

        if (MaxHz == 0u)
        {
            ctx.Error(Source, "OSCFG_CLOCK_CONFLICT",
                $"W25Qxx device '{Name}' MaxHz must be greater than 0.");
        }

        if (Mode is not (SpiMode.Mode0 or SpiMode.Mode3))
        {
            ctx.Error(Source, "OSCFG_CONFIG_MISSING",
                $"W25Qxx device '{Name}' only supports SPI Mode 0 or Mode 3, got {Mode}.");
        }

        if (CapacityBytes != 0u && (CapacityBytes < 4096u || (CapacityBytes & 4095u) != 0u))
        {
            ctx.Error(Source, "OSCFG_CONFIG_MISSING",
                $"W25Qxx device '{Name}' explicit capacityBytes ({CapacityBytes}) must be a multiple of 4096.");
        }
    }
}

public static class W25qxx
{
    public static W25qxxNode Create(
        string name,
        ISpiBus bus,
        IPin cs,
        uint maxHz = 20_000_000,
        SpiMode mode = SpiMode.Mode0,
        bool csActiveLow = true,
        uint capacityBytes = 0,
        SourceRef? source = null,
        [CallerFilePath] string callerFile = "",
        [CallerMemberName] string callerMember = "") =>
        new(
            name,
            bus,
            cs,
            maxHz,
            mode,
            csActiveLow,
            capacityBytes,
            source,
            callerFile,
            callerMember);

    public static DriverSupport Support(
        uint maxDevices = 1,
        [CallerFilePath] string file = "",
        [CallerMemberName] string member = "") =>
        MtdFamily.Support(W25qxxNode.DriverRef, maxDevices, file, member);
}
