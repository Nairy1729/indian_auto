using AutoSim.Core.Input;

namespace AutoSim.Input
{
    public interface IVehicleInputProvider
    {
        VehicleInputState GetState();
    }
}
