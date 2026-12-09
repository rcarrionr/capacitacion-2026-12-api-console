static class LocationCatalog
{
    // Datos de ejemplo: provincia -> ciudad -> cantones
    public static readonly Dictionary<string, Dictionary<string, string[]>> Data = new()
    {
        ["Pichincha"] = new()
        {
            ["Quito"] = ["Quito", "Mejía", "Rumiñahui"],
            ["Cayambe"] = ["Cayambe", "Pedro Moncayo"],
        },
        ["Guayas"] = new()
        {
            ["Guayaquil"] = ["Guayaquil", "Durán", "Samborondón"],
            ["Daule"] = ["Daule", "Nobol"],
        },
        ["Azuay"] = new()
        {
            ["Cuenca"] = ["Cuenca", "Gualaceo", "Paute"],
        },
    };
}
