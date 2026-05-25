namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Language
    {
        public int Id { get; private set; }
        public string Code { get; private set; } = null!; // ISO 639-1
        public string Name { get; private set; } = null!;
        public string? NativeName { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Language() { }

        private Language(int id, string code, string name, string? nativeName, bool isActive)
        {
            Id = id;
            Code = code;
            Name = name;
            NativeName = nativeName;
            IsActive = isActive;
        }

        public static Language CreateSeed(
            int id,
            string code,
            string name,
            string? nativeName,
            bool isActive = true)
        {
            return new Language(id, code, name, nativeName, isActive);
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}