namespace VrGame.Presentation.Crafting
{
    internal sealed class LaboratoryCard
    {
        private static readonly LaboratoryCard Paracetamol = new LaboratoryCard(
            "Фармацевтика • Парацетамол",
            "Действующее вещество обезболивающих и жаропонижающих средств.",
            "C8H9NO2", "C9H8O4", 0);

        private static readonly LaboratoryCard Carbonate = new LaboratoryCard(
            "Химия • Карбонат кальция",
            "Соль кальция. В антацидах нейтрализует избыток кислоты.",
            "NaHCO3", "CaCO3", 1);

        private static readonly LaboratoryCard Mint = new LaboratoryCard(
            "Биология • Ментол",
            "Компонент эфирного масла некоторых видов мяты. Гербарий сохраняет форму листа.",
            "C10H20O", "C10H16", 0);

        private LaboratoryCard(string title, string description, string first, string second, int correct)
        {
            Title = title;
            Description = description;
            First = first;
            Second = second;
            Correct = correct;
        }

        internal string Title { get; }
        internal string Description { get; }
        internal string First { get; }
        internal string Second { get; }
        internal int Correct { get; }
        internal string Formula => Correct == 0 ? First : Second;

        internal static LaboratoryCard For(string id) => id switch
        {
            "recipe.lab.paracetamol" => Paracetamol,
            "recipe.lab.calcium-carbonate" => Carbonate,
            "recipe.lab.mint-herbarium" => Mint,
            _ => null
        };
    }
}
