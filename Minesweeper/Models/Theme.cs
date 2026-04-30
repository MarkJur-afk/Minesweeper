namespace Minesweeper.Models;

public class Theme
{
    public string Name { get; set; }
    public Color BackgroundColor { get; set; }
    public Color TextColor { get; set; }
    public Color CellColor { get; set; }
    public Color RevealedColor { get; set; }
    public string FontFamily { get; set; }

    public Theme(string name, Color background, Color text,
                 Color cell, Color revealed, string fontFamily)
    {
        Name = name;
        BackgroundColor = background;
        TextColor = text;
        CellColor = cell;
        RevealedColor = revealed;
        FontFamily = fontFamily;
    }

    public override string ToString() => Name;

    public void Apply(ContentPage page)
    {
        page.BackgroundColor = BackgroundColor;

        Application.Current!.Resources["GlobalLabelStyle"] = new Style(typeof(Label))
        {
            Setters =
            {
                new Setter { Property = Label.TextColorProperty, Value = TextColor },
                new Setter { Property = Label.FontFamilyProperty, Value = FontFamily }
            }
        };

        Application.Current.Resources["GlobalButtonStyle"] = new Style(typeof(Button))
        {
            Setters =
            {
                new Setter { Property = Button.TextColorProperty, Value = TextColor },
                new Setter { Property = Button.FontFamilyProperty, Value = FontFamily }
            }
        };
    }
}