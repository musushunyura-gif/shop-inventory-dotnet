namespace ShopInventory.Services
{
    public static class PromptData
    {
        public static string Wrap(string tag, string text) =>
            $"<{tag}>{text.Replace($"</{tag}>", "")}</{tag}>";
    }
}