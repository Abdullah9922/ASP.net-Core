using Builder_Pattern;

Card card = new CardBuilder()
    .SetBackgroundColor("red")
    .SetFontFamily("Sans Serif")
    .SetTextColor("blue")
    .AddTextLine("Welcome")
    .Build();
