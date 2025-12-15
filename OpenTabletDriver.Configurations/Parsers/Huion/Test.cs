using System;
using OpenTabletDriver.Plugin.Tablet;

namespace OpenTabletDriver.Configurations.Parsers.Huion
{
    public class Test : IReportParser<IDeviceReport>
    {
        public IDeviceReport Parse(byte[] data)
        {
            // Console.WriteLine(string.Join(", ", data));
            Console.WriteLine(data[0]);
            Console.WriteLine(BitConverter.ToString(data));
            return data[0] switch
            {
                0x03 => new AuxReport(data),
                0x0A => new TabletReport(data),
                _ => new TabletReport(data)
            };
        }
    }
}
