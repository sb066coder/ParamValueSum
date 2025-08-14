namespace ParamValueSum.Model
{
    class PSumItem
    {
        public string PName { get; set; }
        public double ValueSum { get; set; } = 0.0;
        public string Unit { get; set; }

        public PSumItem(string pName, double valueSum, string unit)
        {
            this.PName = pName;
            this.ValueSum = valueSum;
            this.Unit = unit;
        }
    }
}
