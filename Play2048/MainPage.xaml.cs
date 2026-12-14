namespace Play2048;

public partial class MainPage : ContentPage
{
    private readonly GameEngine _game = new();
    private readonly Border[,] _cells = new Border[GameEngine.Size, GameEngine.Size];

    public MainPage()
    {
        InitializeComponent();

        for (var row = 0; row < GameEngine.Size; row++)
        {
            GameGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            GameGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (var row = 0; row < GameEngine.Size; row++)
        for (var column = 0; column < GameEngine.Size; column++)
        {
            var valueLabel = new Label
            {
                FontSize = 26,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                TextColor = Color.FromArgb("#776E65")
            };

            var cell = new Border
            {
                StrokeThickness = 0,
                Padding = 0,
                Content = valueLabel,
                BackgroundColor = Color.FromArgb("#CDC1B4"),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 4 }
            };

            _cells[row, column] = cell;
            GameGrid.Add(cell, column, row);
        }

        RenderBoard();
    }

    private void RenderBoard()
    {
        for (var row = 0; row < GameEngine.Size; row++)
        for (var column = 0; column < GameEngine.Size; column++)
        {
            var value = _game.Board[row, column];
            var label = (Label)_cells[row, column].Content;
            label.Text = value == 0 ? string.Empty : value.ToString();
            _cells[row, column].BackgroundColor = value switch
            {
                0 => Color.FromArgb("#CDC1B4"),
                2 => Color.FromArgb("#EEE4DA"),
                4 => Color.FromArgb("#EDE0C8"),
                8 => Color.FromArgb("#F2B179"),
                16 => Color.FromArgb("#F59563"),
                _ => Color.FromArgb("#EDC22E")
            };
        }
    }
}
