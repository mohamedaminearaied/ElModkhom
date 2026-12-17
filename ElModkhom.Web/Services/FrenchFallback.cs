namespace ElModkhom.Web.Services;

/// <summary>French for the few service messages that are produced in English by the services.</summary>
public static class FrenchFallback
{
    public static readonly Dictionary<string, string> Map = new()
    {
        ["Choose at least 3 different pieces."] = "Choisissez au moins 3 pièces différentes.",
        ["A set can hold up to 8 pieces."] = "Un coffret peut contenir jusqu'à 8 pièces.",
        ["One of the pieces is no longer available."] = "Une des pièces n'est plus disponible.",
        ["One of the pieces is sold out."] = "Une des pièces est épuisée.",
        ["Not enough stock to add one more of a piece."] = "Stock insuffisant pour ajouter une pièce de plus.",
        ["The set could not be created."] = "Le coffret n'a pas pu être créé.",
    };
}
