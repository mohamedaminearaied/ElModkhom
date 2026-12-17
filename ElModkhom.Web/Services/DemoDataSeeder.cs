using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

/// <summary>
/// Idempotent demo catalogue (safe to run at every start): 12 pieces, 3 demo artisans, categories,
/// attributes (materials, colours, styles, uses), collections and multilingual search synonyms.
/// The first six products keep their existing ids/slugs; legacy Unsplash images are replaced by local files.
/// All artisans, texts and prices are DEMO content to be replaced by the real shop data.
/// </summary>
public class DemoDataSeeder(ApplicationDbContext db)
{
    private record Def(string Slug, string Category, string Artisan, decimal Price, int Stock, string Image,
        string NameEn, string DescEn, string NameFr, string DescFr,
        string[] Materials, string[] Colors, string[] Styles, string[] Uses, string Collection);

    private const string Img = "/images/products/";

    private static readonly Def[] Defs =
    {
        new("sahara-morning-cup", "cups", "nabeul", 38m, 18, Img + "product-01-tasse-sahara-du-matin.jpg",
            "Sahara Morning Cup", "A hand-painted mug in cobalt blue with a geometric floral motif, glazed for daily use.",
            "Tasse Sahara du matin", "Une tasse peinte à la main en bleu cobalt, au motif floral géométrique, émaillée pour un usage quotidien.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Traditional"}, new[]{"Drinks"}, "blue-of-nabeul"),
        new("dune-sculptural-vase", "vases", "sejnane", 125m, 7, Img + "product-02-vase-sculptural-dune.jpg",
            "Dune Sculptural Vase", "A ring-shaped vase in raw, sand-coloured clay: a sculptural piece for a shelf or a console.",
            "Vase sculptural Dune", "Un vase en forme d'anneau, en argile brute couleur sable : une pièce sculpturale pour une étagère ou une console.",
            new[]{"Stoneware"}, new[]{"Sand"}, new[]{"Contemporary"}, new[]{"Decoration"}, "earth-and-clay"),
        new("earth-serving-bowl", "tableware", "sejnane", 74m, 12, Img + "product-03-bol-de-service-terre.jpg",
            "Earth Serving Bowl", "A generous terracotta bowl with incised geometric bands, made for shared tables.",
            "Bol de service Terre", "Un grand bol en terre cuite orné de bandes géométriques incisées, pensé pour les tables conviviales.",
            new[]{"Terracotta"}, new[]{"Terracotta"}, new[]{"Traditional"}, new[]{"Serving"}, "earth-and-clay"),
        new("terracotta-espresso-set", "cups", "sejnane", 89m, 9, Img + "product-04-duo-espresso-terre-cuite.jpg",
            "Terracotta Espresso Set", "Two espresso cups with saucers in glazed terracotta, decorated with a carved white pattern.",
            "Duo espresso en terre cuite", "Deux tasses espresso avec soucoupes en terre cuite émaillée, ornées d'un motif blanc gravé.",
            new[]{"Terracotta"}, new[]{"Terracotta","Ivory"}, new[]{"Traditional"}, new[]{"Drinks"}, "earth-and-clay"),
        new("olive-branch-vase", "vases", "guellala", 98m, 5, Img + "product-05-vase-branche-olivier.jpg",
            "Olive Branch Vase", "A cream vase hand-painted with an olive branch: a calm Mediterranean accent for any room.",
            "Vase Branche d'olivier", "Un vase crème peint à la main d'une branche d'olivier : une touche méditerranéenne apaisante.",
            new[]{"Glazed earthenware"}, new[]{"Ivory","Olive green"}, new[]{"Mediterranean"}, new[]{"Decoration"}, "olive-grove"),
        new("coastal-breakfast-plate", "tableware", "nabeul", 46m, 20, Img + "product-06-assiette-petit-dejeuner-cotier.jpg",
            "Coastal Breakfast Plate", "A blue-and-ivory plate painted with a fish above waves, for breakfast or dessert.",
            "Assiette Petit-déjeuner côtier", "Une assiette bleu et ivoire peinte d'un poisson sur les vagues, pour le petit-déjeuner ou le dessert.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Mediterranean"}, new[]{"Serving"}, "blue-of-nabeul"),
        new("southern-sun-tagine", "kitchen", "guellala", 145m, 6, Img + "product-07-tajine-soleil-du-sud.jpg",
            "Southern Sun Tagine", "A terracotta tagine with a hand-painted conical lid, made for serving at the table.",
            "Tajine Soleil du Sud", "Un tajine en terre cuite au couvercle conique peint à la main, pensé pour le service à table.",
            new[]{"Terracotta"}, new[]{"Terracotta","Cobalt blue"}, new[]{"Traditional"}, new[]{"Serving","Decoration"}, "earth-and-clay"),
        new("sidi-bou-mosaic-bowl", "tableware", "nabeul", 68m, 10, Img + "product-08-bol-mosaique-de-sidi-bou.jpg",
            "Sidi Bou Mosaic Bowl", "A deep bowl painted inside and out with a blue floral mosaic.",
            "Bol Mosaïque de Sidi Bou", "Un bol profond peint à l'intérieur comme à l'extérieur d'une mosaïque florale bleue.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Traditional"}, new[]{"Serving"}, "blue-of-nabeul"),
        new("blue-medina-tray", "tableware", "nabeul", 79m, 8, Img + "product-09-plateau-bleu-medina.jpg",
            "Blue Medina Tray", "A rectangular tray with a blue wave pattern, for serving or as a catch-all.",
            "Plateau Bleu Médina", "Un plateau rectangulaire au motif de vagues bleues, pour servir ou pour tout ranger.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Traditional"}, new[]{"Serving","Storage"}, "blue-of-nabeul"),
        new("olive-utensil-holder", "kitchen", "guellala", 42m, 14, Img + "product-10-pot-a-ustensiles-olivier.jpg",
            "Olive Utensil Holder", "A tall holder painted with a repeating olive-leaf motif, for utensils or brushes.",
            "Pot à ustensiles Olivier", "Un pot haut peint d'un motif répété de feuilles d'olivier, pour ustensiles ou pinceaux.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Contemporary"}, new[]{"Storage"}, "olive-grove"),
        new("carthage-flower-plate", "tableware", "guellala", 58m, 6, Img + "product-11-assiette-fleur-de-carthage.jpg",
            "Carthage Flower Plate", "A round plate with a hand-painted flower in terracotta, green and ivory, shown on its stand.",
            "Assiette Fleur de Carthage", "Une assiette ronde ornée d'une fleur peinte à la main en terre cuite, vert et ivoire, présentée sur son support.",
            new[]{"Glazed earthenware"}, new[]{"Terracotta","Olive green","Ivory"}, new[]{"Traditional"}, new[]{"Decoration","Serving"}, "earth-and-clay"),
        new("azure-lidded-jar", "kitchen", "nabeul", 96m, 3, Img + "product-12-pot-a-couvercle-azur.jpg",
            "Azure Lidded Jar", "A lidded jar painted in cobalt blue with an interlaced floral pattern.",
            "Pot à couvercle Azur", "Un pot à couvercle peint en bleu cobalt d'un motif floral entrelacé.",
            new[]{"Glazed earthenware"}, new[]{"Cobalt blue","Ivory"}, new[]{"Traditional"}, new[]{"Storage","Decoration"}, "blue-of-nabeul")
    };

    private static readonly Dictionary<string, (string Name, string Desc)> ProductAr = new()
    {
        ["sahara-morning-cup"] = ("كوب صباح الصحراء", "كوب مرسوم يدويًا بالأزرق الكوبالتي بزخرفة زهرية هندسية، مطلي للاستعمال اليومي."),
        ["dune-sculptural-vase"] = ("مزهرية الكثيب النحتية", "مزهرية على شكل حلقة من الطين الخام بلون الرمل: قطعة نحتية لرف أو طاولة جانبية."),
        ["earth-serving-bowl"] = ("وعاء تقديم الأرض", "وعاء كبير من الطين المشوي بأشرطة هندسية محفورة، مصمم للموائد العائلية."),
        ["terracotta-espresso-set"] = ("طقم إسبريسو من الطين المشوي", "فنجانان للإسبريسو مع صحنين من الطين المشوي المطلي، مزينان بنقش أبيض محفور."),
        ["olive-branch-vase"] = ("مزهرية غصن الزيتون", "مزهرية بلون الكريم مرسوم عليها غصن زيتون يدويًا: لمسة متوسطية هادئة لأي غرفة."),
        ["coastal-breakfast-plate"] = ("صحن فطور الساحل", "صحن أزرق وعاجي مرسوم عليه سمكة فوق الأمواج، للفطور أو الحلوى."),
        ["southern-sun-tagine"] = ("طاجين شمس الجنوب", "طاجين من الطين المشوي بغطاء مخروطي مرسوم يدويًا، مخصص للتقديم على المائدة."),
        ["sidi-bou-mosaic-bowl"] = ("وعاء فسيفساء سيدي بو", "وعاء عميق مرسوم من الداخل والخارج بفسيفساء زهرية زرقاء."),
        ["blue-medina-tray"] = ("صينية المدينة الزرقاء", "صينية مستطيلة بنقش أمواج زرقاء، للتقديم أو لحفظ الأغراض الصغيرة."),
        ["olive-utensil-holder"] = ("حامل أدوات الزيتون", "حامل طويل مرسوم بزخرفة متكررة لأوراق الزيتون، للأدوات أو الفُرَش."),
        ["carthage-flower-plate"] = ("صحن زهرة قرطاج", "صحن دائري بزهرة مرسومة يدويًا بالطين المشوي والأخضر والعاجي، معروض على حامله."),
        ["azure-lidded-jar"] = ("برطمان لازوردي بغطاء", "برطمان بغطاء مرسوم بالأزرق الكوبالتي بنقش زهري متشابك.")
    };

    public async Task SeedAsync()
    {
        // Data fix from an earlier version: Sejnane belongs to the Bizerte governorate.
        var legacy = await db.Artisans.Where(a => a.Region == "Nabeul" && a.Locality == "Sejnane").ToListAsync();
        foreach (var a in legacy) a.Region = "Bizerte";
        if (legacy.Count > 0) await db.SaveChangesAsync();

        var categories = await EnsureCategoriesAsync();
        var artisans = await EnsureArtisansAsync();
        var materials = await EnsureNamedAsync(db.Materials, "Terracotta", "Glazed earthenware", "Stoneware");
        var styles = await EnsureNamedAsync(db.Styles, "Traditional", "Contemporary", "Mediterranean");
        var uses = await EnsureNamedAsync(db.ProductUses, "Serving", "Drinks", "Decoration", "Storage");
        var colors = await EnsureColorsAsync();
        var collections = await EnsureCollectionsAsync();

        foreach (var def in Defs)
            await UpsertProductAsync(def, categories, artisans, materials, colors, styles, uses, collections);

        await EnsureSynonymsAsync();
        await EnsureArabicAsync();
    }

    /// <summary>Adds the Arabic translation rows that are missing (never overwrites existing ones).</summary>
    private async Task EnsureArabicAsync()
    {
        var catAr = new Dictionary<string, string> { ["tableware"] = "أدوات المائدة", ["vases"] = "مزهريات وديكور", ["cups"] = "أكواب وفناجين", ["kitchen"] = "المطبخ والتخزين" };
        foreach (var c in await db.Categories.Include(x => x.Translations).ToListAsync())
            if (catAr.TryGetValue(c.Slug, out var name) && c.Translations.All(t => t.LanguageCode != "ar"))
                c.Translations.Add(new CategoryTranslation { LanguageCode = "ar", Name = name });

        var colAr = new Dictionary<string, (string, string)>
        {
            ["blue-of-nabeul"] = ("أزرق نابل", "قطع بالأزرق الكوبالتي مرسومة يدويًا."),
            ["earth-and-clay"] = ("الأرض والطين", "قطع خام ومن الطين المشوي مشكّلة يدويًا."),
            ["olive-grove"] = ("بستان الزيتون", "قطع مستوحاة من شجرة الزيتون.")
        };
        foreach (var c in await db.Collections.Include(x => x.Translations).ToListAsync())
            if (colAr.TryGetValue(c.Slug, out var v) && c.Translations.All(t => t.LanguageCode != "ar"))
                c.Translations.Add(new CollectionTranslation { LanguageCode = "ar", Name = v.Item1, Description = v.Item2 });

        var artAr = new Dictionary<string, (string, string)>
        {
            ["Sejnane"] = ("ورشة الأرض", "تشكيل يدوي وحرق طبيعي"),
            ["Nabeul"] = ("ورشة أزرق نابل", "رسم وتزجيج يدويان"),
            ["Guellala"] = ("فخار قلالة", "تشكيل ورسم يدويان")
        };
        foreach (var a in await db.Artisans.Include(x => x.Translations).ToListAsync())
            if (a.Locality is not null && artAr.TryGetValue(a.Locality, out var v) && a.Translations.All(t => t.LanguageCode != "ar"))
                a.Translations.Add(new ArtisanTranslation { LanguageCode = "ar", Name = v.Item1, Biography = "ملف تجريبي: يُستبدل بقصة الحرفي الحقيقية.", Techniques = v.Item2 });

        foreach (var p in await db.Products.Include(x => x.Translations).ToListAsync())
            if (ProductAr.TryGetValue(p.Slug, out var v) && p.Translations.All(t => t.LanguageCode != "ar"))
                p.Translations.Add(new ProductTranslation { LanguageCode = "ar", Name = v.Name, Description = v.Desc });

        await db.SaveChangesAsync();
    }

    // ---------------------------------------------------------------- products
    private async Task UpsertProductAsync(Def d, Dictionary<string, Category> categories, Dictionary<string, Artisan> artisans,
        Dictionary<string, Material> materials, Dictionary<string, Color> colors, Dictionary<string, Style> styles,
        Dictionary<string, ProductUse> uses, Dictionary<string, Collection> collections)
    {
        var product = await db.Products
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.ProductMaterials).Include(p => p.ProductColors).Include(p => p.ProductStyles)
            .Include(p => p.ProductUses).Include(p => p.ProductCollections)
            .AsSplitQuery().FirstOrDefaultAsync(p => p.Slug == d.Slug);

        var now = DateTime.UtcNow;
        if (product is null)
        {
            product = new Product
            {
                Slug = d.Slug,
                CategoryId = categories[d.Category].Id,
                ArtisanId = artisans[d.Artisan].Id,
                Price = d.Price,
                StockQuantity = d.Stock,
                IsHandmade = true,
                IsCustomizable = false,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now,
                Translations = new List<ProductTranslation>
                {
                    new() { LanguageCode = "en", Name = d.NameEn, Description = d.DescEn },
                    new() { LanguageCode = "fr", Name = d.NameFr, Description = d.DescFr }
                },
                Images = new List<ProductImage> { new() { ImageUrl = d.Image, IsPrimary = true, DisplayOrder = 1 } },
                ProductMaterials = new List<ProductMaterial>(),
                ProductColors = new List<ProductColor>(),
                ProductStyles = new List<ProductStyle>(),
                ProductUses = new List<ProductUseLink>(),
                ProductCollections = new List<ProductCollection>()
            };
            db.Products.Add(product);
        }
        else
        {
            // One-time upgrade of the first demo catalogue (remote Unsplash images): never touches later admin edits.
            var primary = product.Images.OrderByDescending(i => i.IsPrimary).FirstOrDefault();
            if (primary is null || primary.ImageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                if (primary is null) product.Images.Add(new ProductImage { ImageUrl = d.Image, IsPrimary = true, DisplayOrder = 1 });
                else primary.ImageUrl = d.Image;

                product.ArtisanId = artisans[d.Artisan].Id;
                product.CategoryId = categories[d.Category].Id;
                foreach (var t in product.Translations)
                    t.Description = t.LanguageCode == "fr" ? d.DescFr : d.DescEn;
                product.UpdatedAt = now;
            }
        }

        if (product.ProductMaterials.Count == 0)
            foreach (var n in d.Materials) product.ProductMaterials.Add(new ProductMaterial { Material = materials[n] });
        if (product.ProductColors.Count == 0)
            foreach (var n in d.Colors) product.ProductColors.Add(new ProductColor { Color = colors[n] });
        if (product.ProductStyles.Count == 0)
            foreach (var n in d.Styles) product.ProductStyles.Add(new ProductStyle { Style = styles[n] });
        if (product.ProductUses.Count == 0)
            foreach (var n in d.Uses) product.ProductUses.Add(new ProductUseLink { ProductUse = uses[n] });
        if (product.ProductCollections.Count == 0)
            product.ProductCollections.Add(new ProductCollection { Collection = collections[d.Collection] });

        await db.SaveChangesAsync();
    }

    // ---------------------------------------------------------------- reference data
    private async Task<Dictionary<string, Category>> EnsureCategoriesAsync()
    {
        var defs = new[]
        {
            ("tableware", "Tableware", "Arts de la table"),
            ("vases", "Vases & Decor", "Vases et décoration"),
            ("cups", "Cups & Mugs", "Tasses et mugs"),
            ("kitchen", "Kitchen & Storage", "Cuisine et rangement")
        };
        var order = 0;
        foreach (var (slug, en, fr) in defs)
        {
            order++;
            if (await db.Categories.AnyAsync(c => c.Slug == slug)) continue;
            db.Categories.Add(new Category
            {
                Slug = slug, IsActive = true, DisplayOrder = order, CreatedAt = DateTime.UtcNow,
                Translations = new List<CategoryTranslation>
                {
                    new() { LanguageCode = "en", Name = en }, new() { LanguageCode = "fr", Name = fr }
                }
            });
        }
        await db.SaveChangesAsync();
        return await db.Categories.ToDictionaryAsync(c => c.Slug);
    }

    private async Task<Dictionary<string, Artisan>> EnsureArtisansAsync()
    {
        var result = new Dictionary<string, Artisan>();
        result["sejnane"] = await EnsureArtisanAsync("Sejnane", "Bizerte", "The Earth Studio", "Atelier de la Terre",
            "Demo profile: replace with the real maker's story.", "Profil de démonstration : à remplacer par l'histoire réelle de l'artisan.",
            "Hand shaping and natural firing", "Façonnage à la main et cuisson naturelle");
        result["nabeul"] = await EnsureArtisanAsync("Nabeul", "Nabeul", "Nabeul Blue Workshop", "Atelier Bleu de Nabeul",
            "Demo profile: replace with the real maker's story.", "Profil de démonstration : à remplacer par l'histoire réelle de l'artisan.",
            "Hand painting and glazing", "Peinture à la main et émaillage");
        result["guellala"] = await EnsureArtisanAsync("Guellala", "Médenine", "Guellala Pottery", "Poterie de Guellala",
            "Demo profile: replace with the real maker's story.", "Profil de démonstration : à remplacer par l'histoire réelle de l'artisan.",
            "Hand shaping and painting", "Façonnage et peinture à la main");
        return result;
    }

    private async Task<Artisan> EnsureArtisanAsync(string locality, string region, string nameEn, string nameFr,
        string bioEn, string bioFr, string techEn, string techFr)
    {
        var existing = await db.Artisans.Include(a => a.Translations).FirstOrDefaultAsync(a => a.Locality == locality);
        if (existing is not null) return existing;
        var artisan = new Artisan
        {
            Locality = locality, Region = region, IsActive = true, CreatedAt = DateTime.UtcNow,
            Translations = new List<ArtisanTranslation>
            {
                new() { LanguageCode = "en", Name = nameEn, Biography = bioEn, Techniques = techEn },
                new() { LanguageCode = "fr", Name = nameFr, Biography = bioFr, Techniques = techFr }
            }
        };
        db.Artisans.Add(artisan);
        await db.SaveChangesAsync();
        return artisan;
    }

    private static async Task<Dictionary<string, T>> EnsureNamedAsync<T>(DbSet<T> set, params string[] names) where T : class, new()
    {
        var nameProp = typeof(T).GetProperty("Name")!;
        var existing = await set.ToListAsync();
        var map = existing.ToDictionary(e => (string)nameProp.GetValue(e)!, StringComparer.OrdinalIgnoreCase);
        foreach (var n in names)
        {
            if (map.ContainsKey(n)) continue;
            var entity = new T();
            nameProp.SetValue(entity, n);
            set.Add(entity);
            map[n] = entity;
        }
        return map;
    }

    private async Task<Dictionary<string, Color>> EnsureColorsAsync()
    {
        var defs = new Dictionary<string, string>
        {
            ["Cobalt blue"] = "#0D3B6E", ["Terracotta"] = "#B8602F", ["Sand"] = "#D8C3A0",
            ["Ivory"] = "#F3EAD7", ["Olive green"] = "#6B7A3A"
        };
        var existing = await db.Colors.ToListAsync();
        var map = existing.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var (name, hex) in defs)
        {
            if (map.ContainsKey(name)) continue;
            var color = new Color { Name = name, HexCode = hex };
            db.Colors.Add(color);
            map[name] = color;
        }
        await db.SaveChangesAsync();
        return map;
    }

    private async Task<Dictionary<string, Collection>> EnsureCollectionsAsync()
    {
        var defs = new[]
        {
            ("blue-of-nabeul", "Blue of Nabeul", "Bleu de Nabeul", "Cobalt-blue pieces, painted by hand.", "Des pièces bleu cobalt peintes à la main."),
            ("earth-and-clay", "Earth & Clay", "Terre et argile", "Raw and terracotta pieces shaped by hand.", "Des pièces brutes et en terre cuite façonnées à la main."),
            ("olive-grove", "Olive Grove", "Oliveraie", "Pieces inspired by the olive tree.", "Des pièces inspirées de l'olivier.")
        };
        foreach (var (slug, en, fr, descEn, descFr) in defs)
        {
            if (await db.Collections.AnyAsync(c => c.Slug == slug)) continue;
            db.Collections.Add(new Collection
            {
                Slug = slug, IsActive = true, CreatedAt = DateTime.UtcNow,
                Translations = new List<CollectionTranslation>
                {
                    new() { LanguageCode = "en", Name = en, Description = descEn },
                    new() { LanguageCode = "fr", Name = fr, Description = descFr }
                },
                ProductCollections = new List<ProductCollection>()
            });
        }
        await db.SaveChangesAsync();
        return await db.Collections.ToDictionaryAsync(c => c.Slug);
    }

    private async Task EnsureSynonymsAsync()
    {
        var rows = new (string Lang, string Term, string Canonical)[]
        {
            ("en","cup","cup"), ("en","mug","cup"), ("fr","tasse","cup"), ("fr","mug","cup"), ("ar","فنجان","cup"), ("ar","كوب","cup"),
            ("en","bowl","bowl"), ("fr","bol","bowl"), ("ar","وعاء","bowl"),
            ("en","plate","plate"), ("en","dish","plate"), ("fr","assiette","plate"), ("ar","صحن","plate"), ("ar","طبق","plate"),
            ("en","vase","vase"), ("fr","vase","vase"), ("ar","مزهرية","vase"),
            ("en","tagine","tagine"), ("en","tajine","tagine"), ("fr","tajine","tagine"), ("ar","طاجين","tagine"),
            ("en","tray","tray"), ("fr","plateau","tray"),
            ("en","jar","jar"), ("fr","pot","jar"),
            ("en","olive","olive"), ("fr","olive","olive"), ("fr","olivier","olive"), ("ar","زيتون","olive")
        };
        var existing = await db.SearchSynonyms.Select(s => s.LanguageCode + "|" + s.Term).ToListAsync();
        var known = new HashSet<string>(existing);
        foreach (var (lang, term, canonical) in rows)
            if (known.Add(lang + "|" + term))
                db.SearchSynonyms.Add(new SearchSynonym { LanguageCode = lang, Term = term, NormalizedTerm = canonical });
        await db.SaveChangesAsync();
    }
}
