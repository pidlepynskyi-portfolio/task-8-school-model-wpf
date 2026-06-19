namespace SchoolApp.Service.Report.PDF
{
    internal class PropertiesDrawingList
    {
        public double PaddingX { get; set; } = 120;
        public double PaddingY { get; set; } = 5;
        public double SizeText { get; set; } = 12;
        public double CurrentYposition_text { get; set; } = 150;
        public int NumItem { get; set; } = 0;

        public void SetNextCurrentYPosition()
        {
            CurrentYposition_text += PaddingY + SizeText;
        }
    }
}
