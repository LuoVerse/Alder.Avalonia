using System.Windows.Input;
using Alder.Avalonia.Controls;

namespace AlderScenarioApp.ViewModels;

public sealed record Device(string Id, string Name, string Site, MapCoordinate Location);

public sealed class DeviceMapViewModel : ViewModel
{
    public IReadOnlyList<Device> Devices { get; } =
    [
        new("west", "Air sensor", "West pier", new(31.232, 121.467)),
        new("east", "Tide gauge", "East pier", new(31.236, 121.481))
    ];
    public IReadOnlyList<AlderMapMarker> Markers { get; }
    public Func<object, object> DeviceKey { get; } = item => ((Device)item).Id;
    public ICommand Locate { get; }

    public DeviceMapViewModel()
    {
        Markers = Devices.Select(d => new AlderMapMarker(d.Location, d.Name, d)).ToArray();
        Locate = new SampleCommand(parameter =>
        {
            if (parameter is AlderMapMarker marker)
            {
                Center = marker.Location;
                Zoom = 15;
            }
        });
        SelectedDevice = Devices[0];
    }

    public Device? SelectedDevice
    {
        get;
        set
        {
            if (!Set(ref field, value)) return;
            if (value is not null) Center = value.Location;
            Notify(nameof(SelectedMarker));
            Notify(nameof(SelectedKeys));
        }
    }

    public AlderMapMarker? SelectedMarker
    {
        get => Markers.FirstOrDefault(m => Equals(m.Detail, SelectedDevice));
        set => SelectedDevice = value?.Detail as Device;
    }

    public IReadOnlyCollection<object> SelectedKeys
    {
        get => SelectedDevice is { } device ? [device.Id] : [];
        set => SelectedDevice = Devices.FirstOrDefault(d => value?.Contains(d.Id) == true);
    }

    public MapCoordinate Center { get; set => Set(ref field, value); }
    public double Zoom { get; set => Set(ref field, value); } = 12;
}
