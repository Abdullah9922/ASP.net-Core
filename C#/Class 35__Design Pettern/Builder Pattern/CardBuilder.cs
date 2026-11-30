using System;
using System.Collections.Generic;
using System.Text;

namespace Builder_Pattern
{
    public class CardBuilder
    {
        private readonly Card _card; // abc

        public CardBuilder()
        {
            _card = new Card();
        }

        

        public CardBuilder   SetBackgroundColor(string color)
        {
            _card.BackgroundColor = color;
            return this;
        }

        public CardBuilder SetTextColor(string color)
        {
            _card.TextColor = color;
            return this;
        }

        public CardBuilder SetFontFamily(string fontFamily)
        {
            _card.FontFamily = fontFamily;
            return this;
        }

        public CardBuilder AddTextLine(string textLine)
        {
            _card.TextLines.Add(textLine);
            return this;
        }

        public Card Build()
        {
            return _card;
        }
    }
}
