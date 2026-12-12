namespace FoodY.Helpers
{
    /// <summary>
    /// Maps dish/category names to a playful emoji + colour slot so the UI
    /// can render rich artwork even before real photos exist.
    /// </summary>
    public static class FoodArt
    {
        private static readonly (string Keyword, string Emoji)[] KeywordMap =
        {
            ("mo:mo", "🥟"), ("momo", "🥟"), ("dumpling", "🥟"),
            ("chowmein", "🍜"), ("chow mein", "🍜"), ("noodle", "🍜"), ("ramen", "🍜"),
            ("pizza", "🍕"),
            ("burger", "🍔"),
            ("chicken", "🍗"), ("wings", "🍗"),
            ("biryani", "🍛"), ("curry", "🍛"), ("dal", "🍛"), ("thali", "🍛"),
            ("rice", "🍚"),
            ("sandwich", "🥪"),
            ("pasta", "🍝"), ("spaghetti", "🍝"),
            ("fries", "🍟"), ("chips", "🍟"),
            ("salad", "🥗"), ("veg", "🥗"),
            ("cake", "🍰"), ("brownie", "🍫"),
            ("ice cream", "🍨"), ("icecream", "🍨"),
            ("coffee", "☕"), ("latte", "☕"), ("espresso", "☕"),
            ("tea", "🍵"),
            ("juice", "🧃"), ("shake", "🧋"), ("smoothie", "🧋"), ("lassi", "🧋"),
            ("coke", "🥤"), ("pepsi", "🥤"), ("soda", "🥤"), ("cola", "🥤"), ("drink", "🥤"), ("beverage", "🥤"),
            ("soup", "🍲"),
            ("bread", "🍞"), ("toast", "🍞"),
            ("fish", "🍤"), ("shrimp", "🍤"), ("seafood", "🍤"),
            ("egg", "🍳"),
            ("sweet", "🍩"), ("dessert", "🍩"), ("gulab", "🍮"),
            ("kebab", "🥙"), ("sekuwa", "🥙"), ("roll", "🌯"), ("wrap", "🌯"),
            ("tandoor", "🍢"), ("tikka", "🍢"),
        };

        public static string EmojiFor(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "🍽️";
            var n = name.ToLowerInvariant();
            foreach (var (keyword, emoji) in KeywordMap)
            {
                if (n.Contains(keyword, StringComparison.Ordinal)) return emoji;
            }
            return "🍽️";
        }

        /// <summary>Stable 1-6 slot derived from the name, used for artwork hues.</summary>
        public static string ArtClassFor(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "art-1";
            unchecked
            {
                int hash = 17;
                foreach (char c in name) hash = hash * 31 + c;
                return "art-" + (Math.Abs(hash) % 6 + 1);
            }
        }
    }
}
