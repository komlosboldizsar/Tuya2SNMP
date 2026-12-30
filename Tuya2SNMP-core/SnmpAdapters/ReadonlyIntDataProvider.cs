namespace Tuya2SNMP.SnmpAdapters
{
    public class ReadonlyIntDataProvider : IntDataProvider
    {

        public ReadonlyIntDataProvider(int index, int unknown = -1, int? min = null, int? max = null)
            : base(index, unknown, min, max)
        { }

        public override int[] Dependencies => [];

        protected override int? getValue(Device device) => null;
        protected override void setValue(Device device, int intValue) => device.SetDP(Index, intValue);

    }
}
